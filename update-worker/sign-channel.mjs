import {createPrivateKey,createPublicKey,sign} from "node:crypto";
import {readFileSync,writeFileSync} from "node:fs";
const [hash,keyPath,output]=process.argv.slice(2);
if(!/^[0-9a-f]{64}$/.test(hash)) throw Error("Invalid source digest");
const key=createPrivateKey(readFileSync(keyPath));
const signature=sign("sha256",Buffer.from("InfinityTube:v4:"+hash),key);
writeFileSync(output,hash+":"+signature.toString("base64")+"\n");
console.log(createPublicKey(key).export({format:"jwk"}).n);
