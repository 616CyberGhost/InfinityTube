const maxPart = 16 * 1024 * 1024;
export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    const version=env.RELEASE_VERSION;
    if(!["1","0"].includes(env.STAGE_ONLY)||!/^\d+\.\d+\.\d+$/.test(version))return new Response(null,{status:404});
    const prefix=env.STAGE_ONLY==="1"?"staging/"+version+"/":"";
    const key = url.pathname==="/installer" ? (prefix||version+"/")+"InfinityTube-Setup.exe"
      : url.pathname==="/manifest" ? prefix+"latest.json" : undefined;
    const match=/^Bearer ([0-9a-f]{64})$/.exec(request.headers.get("authorization")||"");
    if(!key || request.method!=="POST" || !match || !env.PUBLISH_DIGEST)return new Response(null,{status:404});
    const hash=await crypto.subtle.digest("SHA-256",new TextEncoder().encode(match[1]));
    if(Array.from(new Uint8Array(hash),byte=>byte.toString(16).padStart(2,"0")).join("")!==env.PUBLISH_DIGEST){
      return new Response(null, {status: 404});
    }
    const action = url.searchParams.get("action");
    if(action==="check"){
      const item=await env.RELEASES.get(key);
      return item ? new Response(item.body,{headers:{"Cache-Control":"no-store"}}) : new Response(null,{status:404});
    }
    if(!prefix && url.pathname==="/manifest" && action==="inventory"){
      const page=await env.RELEASES.list({limit:1000});
      return Response.json({objects:page.objects.map(({key,size,etag})=>({key,size,etag})),truncated:page.truncated});
    }
    if (url.pathname === "/manifest" && action === "put") {
      const body = await request.text();
      if (!body.length || body.length > 65536) return new Response(null, {status: 400});
      await env.RELEASES.put(key, body);
      return Response.json({stored: true});
    }
    if (url.pathname !== "/installer") return new Response(null, {status: 400});
    if (action === "init") {
      if (await env.RELEASES.head(key)) return new Response(null, {status: 409});
      const upload = await env.RELEASES.createMultipartUpload(key);
      return Response.json({id:upload.uploadId});
    }
    const id = url.searchParams.get("id");
    if (!id) return new Response(null, {status: 400});
    const upload = env.RELEASES.resumeMultipartUpload(key,id);
    if (action === "part") {
      const n = Number(url.searchParams.get("n"));
      const length = Number(request.headers.get("content-length") || 0);
      if (!Number.isInteger(n) || n < 1 || n > 128 || length <= 0 || length > maxPart) return new Response(null, {status: 400});
      return Response.json(await upload.uploadPart(n,request.body));
    }
    if (action === "complete") {
      const parts = await request.json();
      if (!Array.isArray(parts) || parts.length === 0 || parts.length > 128) return new Response(null, {status: 400});
      await upload.complete(parts);
      return Response.json({stored: true});
    }
    if (action === "abort") {
      await upload.abort();
      return Response.json({aborted: true});
    }
    return new Response(null, {status: 400});
  }
};
