import { createHash, createPrivateKey, createPublicKey, randomBytes, sign, verify } from "node:crypto";
import { createReadStream } from "node:fs";
import { open, readFile, stat } from "node:fs/promises";
import { spawnSync } from "node:child_process";

const [version, installer, keyFile, wrangler] = process.argv.slice(2);
if (!/^\d+\.\d+\.\d+$/.test(version||"") || !installer || !keyFile || !wrangler) {
  throw new Error("Uso: node publish-release.mjs VERSÃO INSTALADOR CHAVE_PRIVADA WRANGLER_JS");
}
const stageOnly=process.argv.includes("--stage-only");
const workerHost = process.env.INFINITYTUBE_PUBLISH_URL;
const endpoint=(await readFile("../Tools/update-feed-url.local.txt","utf8").catch(error=>{
  if(error.code!=="ENOENT")throw error;
  return readFile("../Tools/update-feed-url.txt","utf8");
})).trim();
const channel=new URL(endpoint);
if(channel.protocol!=="https:" || channel.username || channel.password || channel.href!==channel.origin+"/api/update")throw Error("Canal HTTPS inválido.");
if(!process.argv.includes("--prepare") && (!workerHost || new URL(workerHost).protocol!=="https:" || new URL(workerHost).origin!==workerHost || workerHost===channel.origin))throw Error("Use um Worker temporário separado.");
if(version.split(".").some(v=>Number(v)>65534 || String(Number(v))!==v))throw Error("Versão inválida.");
const downloadUrl = new URL("/api/download/"+version+"/InfinityTube-Setup.exe",endpoint).href;
const token = randomBytes(32).toString("hex");
const headers = {authorization: "Bearer " + token};
const config = ["--config", "wrangler.publish.jsonc"];
const partSize = 16 * 1024 * 1024;

function cloudflare(args, input) {
  const result = spawnSync(process.execPath,[wrangler,...args,...config],{input,encoding:"utf8"});
  if (result.error || result.status !== 0) throw new Error(result.stderr || result.error || "Falha no Wrangler.");
}

async function publish(path, body, contentType, retries=5) {
  const response = await fetch(workerHost+path,{
    method:"POST",
    headers:{...headers,...(contentType?{"content-type":contentType}:{})},
    body, signal:AbortSignal.timeout(90000)
  });
  if(response.status===404 && retries>0){
    await new Promise(resolve=>setTimeout(resolve,3000));
    return publish(path,body,contentType,retries-1);
  }
  if (!response.ok) throw new Error("Upload HTTP "+response.status+" em "+path.split("?")[0]);
  return response.json();
}

async function sha256(stream) {
  const hash = createHash("sha256");
  for await (const bytes of stream) hash.update(bytes);
  return hash.digest("hex");
}

const size = (await stat(installer)).size;
if (size <= 0 || size > 1500000000) throw new Error("Tamanho do instalador incompatível.");
const sha = await sha256(createReadStream(installer));
const key = createPrivateKey(await readFile(keyFile));
const xml = await readFile("../ApplicationUpdates.cs","utf8");
const modulus = xml.match(/<Modulus>([^<]+)<\/Modulus>/)?.[1];
const publicKey = createPublicKey(key);
if (Buffer.from(modulus,"base64").toString("base64url") !== publicKey.export({format:"jwk"}).n) {
  throw new Error("A chave de assinatura não corresponde à chave pública do aplicativo.");
}
const notesPath = new URL("./notes/"+version+".json",import.meta.url);
const notes = JSON.parse((await readFile(notesPath,"utf8")).replace(/^\uFEFF/, ""));
const date=notes.date;
if(!/^\d{4}-\d{2}-\d{2}$/.test(date) || !Number.isFinite(Date.parse(date)) ||
  new Date(date).toISOString().slice(0,10)!==date) throw Error("Data de lançamento inválida em "+notesPath.pathname);
for(const lang of ["pt","en","es"]){
  if(typeof notes[lang]!=="string" || !notes[lang].trim() || notes[lang].length>3000)
    throw Error("Informe de 1 a 3000 caracteres para "+lang+" em "+notesPath.pathname);
}
const payload = JSON.stringify({Version:version,DownloadUrl:downloadUrl,Sha256:sha,
  ReleaseDate:date,NotesPt:notes.pt.trim(),NotesEn:notes.en.trim(),NotesEs:notes.es.trim()});
if(JSON.stringify(payload).length>30000)throw Error("As notas excedem o tamanho permitido.");
const signature = sign("sha256",Buffer.from(payload),key);
if (!verify("sha256",Buffer.from(payload),publicKey,signature)) throw new Error("Assinatura inválida.");
const envelope = JSON.stringify({Payload:payload,Signature:signature.toString("base64")});

const {writeFile}=await import("node:fs/promises");
const {join,dirname}=await import("node:path");
let uploadId;
const existing = await fetch(new URL("/api/update",downloadUrl),{cache:"no-store",signal:AbortSignal.timeout(30000)});
if(existing.ok){
  const current=await existing.json();
  if(!verify("sha256",Buffer.from(current.Payload),publicKey,Buffer.from(current.Signature,"base64")))throw new Error("Manifesto atual inválido.");
  const oldVersion=JSON.parse(current.Payload).Version;
  const previous=oldVersion.split(".").map(Number), next=version.split(".").map(Number);
  const difference=next.findIndex((value,index)=>value!==previous[index]);
  if(difference===-1&&JSON.parse(current.Payload).Sha256.toLowerCase()!==sha)throw Error("Use uma versão nova para um pacote diferente.");
  if(difference>=0&&next[difference]<previous[difference]){
    throw new Error("A versão informada é anterior à publicada.");
  }
} else if(existing.status!==404) throw new Error("Não foi possível comparar a versão publicada.");

await writeFile(join(dirname(installer),"latest.json"),envelope);
if(process.argv.includes("--prepare")){
  console.log("Assinatura verificada. Envie "+version+"/InfinityTube-Setup.exe e depois latest.json na raiz.");
  process.exit(0);
}

try {
  // Deploy the version and digest together so edge instances cannot mix two releases.
  const digest=createHash("sha256").update(token).digest("hex");
  cloudflare(["deploy","--var","RELEASE_VERSION:"+version,"--var","PUBLISH_DIGEST:"+digest,"--var","STAGE_ONLY:"+(stageOnly?"1":"0")]);
  if(!stageOnly)console.log("Before",JSON.stringify(await publish("/manifest?action=inventory")));
  try{
    ({id:uploadId} = await publish("/installer?action=init"));
  }catch(error){
    if(!String(error).includes("HTTP 409"))throw error;
  }
  if(uploadId){
    const query = "/installer?id="+encodeURIComponent(uploadId);
    const partCount=Math.ceil(size/partSize);
    const parts=new Array(partCount);
    const file=await open(installer,"r");
    let position=0;
    let sent=0;
    const uploadNext=async()=>{
      while(position<partCount){
        const index=position++;
        const offset=index*partSize;
        const length=Math.min(partSize,size-offset);
        const bytes=Buffer.allocUnsafe(length);
        let read=0;
        while(read<length){
          const result=await file.read(bytes,read,length-read,offset+read);
          if(!result.bytesRead)throw new Error("Instalador encurtado durante o upload.");
          read+=result.bytesRead;
        }
        parts[index]=await publish(query+"&action=part&n="+(index+1),bytes,"application/octet-stream");
        console.log("Partes enviadas: "+(++sent)+"/"+partCount);
      }
    };
    try{
      const settled=await Promise.allSettled(Array.from({length:Math.min(partCount,4)},uploadNext));
      const failure=settled.find(task=>task.status==="rejected");
      if(failure)throw failure.reason;
    }finally{
      await file.close();
    }
    await publish(query+"&action=complete",JSON.stringify(parts),"application/json");
    uploadId = null;
  }
  if(stageOnly){
    const verifyStored=async(kind,expected)=>{
      const result=await fetch(workerHost+"/"+kind+"?action=check",{method:"POST",headers,signal:AbortSignal.timeout(300000)});
      if(!result.ok || await sha256(result.body)!==expected)throw new Error("Objeto diferente: "+kind);
    };
    await verifyStored("installer",sha);
    await publish("/manifest?action=put",envelope,"application/json");
    await verifyStored("manifest",createHash("sha256").update(envelope).digest("hex"));
    console.log("Cópia conferida em staging/"+version+"/. O canal ativo foi preservado.");
  }else{
    const download = await fetch(workerHost+"/installer?action=check",{method:"POST",headers,cache:"no-store",signal:AbortSignal.timeout(300000)});
    if (download.status !== 200 || await sha256(download.body)!==sha) {
      throw new Error("O binário remoto não corresponde ao instalador local.");
    }
    await publish("/manifest?action=put",envelope,"application/json");
    const feed = await fetch(new URL("/api/update",downloadUrl),{cache:"no-store",signal:AbortSignal.timeout(30000)});
    if(!feed.ok)throw new Error("Manifesto indisponível.");
    const remote=await feed.json();
    if(remote.Payload!==payload||!verify("sha256",Buffer.from(remote.Payload),publicKey,Buffer.from(remote.Signature,"base64"))){
      throw new Error("O manifesto do canal público não passou na validação.");
    }
    console.log(JSON.stringify({verified:true,url:downloadUrl,sha256:sha,bytes:size}));
  }
} finally {
  if(uploadId)await publish("/installer?id="+encodeURIComponent(uploadId)+"&action=abort").catch(()=>{});
  try{cloudflare(["delete","--force"]);}
  catch{
    // Some scoped OAuth sessions cannot enumerate KV during Wrangler deletion.
    // Disable all publishing routes with a new deployment.
    cloudflare(["deploy","publish-disabled.mjs"]);
  }
}
