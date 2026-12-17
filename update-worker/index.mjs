const installerRoute = /^\/api\/download\/(\d+\.\d+\.\d+)\/InfinityTube-Setup\.exe$/;

export default {
  async fetch(request, env) {
    if (request.method !== "GET" && request.method !== "HEAD") {
      return new Response(null, {status: 405, headers: {Allow: "GET, HEAD"}});
    }
    const path = new URL(request.url).pathname;
    const isFeed = path === "/api/update";
    const installer = installerRoute.exec(path);
    if (!isFeed && !installer) return new Response(null, {status: 404});
    const key = isFeed ? "latest.json" : installer[1] + "/InfinityTube-Setup.exe";
    const object = request.method === "HEAD" ? await env.RELEASES.head(key) : await env.RELEASES.get(key);
    if (!object) return new Response(null, {status: 404,headers:{"Cache-Control":"no-store"}});
    if(isFeed && request.method==="GET"){
      const json=await object.text();
      try {
        const {Version,DownloadUrl}=JSON.parse(JSON.parse(json).Payload);
        if(!/^\d+\.\d+\.\d+$/.test(Version) || DownloadUrl!==new URL(request.url).origin+"/api/download/"+Version+"/InfinityTube-Setup.exe")throw Error();
        const binary=await env.RELEASES.head(Version+"/InfinityTube-Setup.exe");
        if(!binary || binary.size<1 || binary.size>1500000000)throw Error();
        return new Response(json,{headers:{"Content-Type":"application/json; charset=utf-8","Cache-Control":"no-store","X-Content-Type-Options":"nosniff"}});
      }catch{return new Response(null,{status:503,headers:{"Cache-Control":"no-store","Retry-After":"900"}});}
    }
    const headers = new Headers({
      "Content-Type": isFeed ? "application/json; charset=utf-8" : "application/octet-stream",
      "Content-Length": String(object.size),
      "Cache-Control": isFeed ? "no-store" : "private, no-store",
      "X-Content-Type-Options": "nosniff"
    });

    if (installer) headers.set("Content-Disposition", 'attachment; filename="InfinityTube-Setup.exe"');
    return new Response(request.method === "HEAD" ? null : object.body, {headers});
  }
};
