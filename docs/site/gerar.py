"""Build the static pages from the texts bundled with the app."""
from pathlib import Path
from shutil import copyfile
from urllib.parse import urljoin
import re
import markdown

here = Path(__file__).resolve().parent
repo = here.parent.parent
d = here / 'dist'
d.mkdir(exist_ok=True)
copyfile(here / 'style.css', d / 'style.css')
copyfile(repo/'Assets/Brand/InfinityTube-logo.png',d/'infinitytube.png')
base='https://github.com/616CyberGhost/InfinityTube/blob/main/'
def html(text):
 def repl(m):
  dest=m[1]
  local={'TERMS.md':'termos.html','PRIVACY.md':'privacidade.html'}
  return 'href="'+local.get(dest,urljoin(base,dest))+'"'
 return re.sub(r'href="([^"]+)"',repl,markdown.markdown(text,extensions=['tables','sane_lists']))
notice=(repo/'PRIVACY.md').read_text(encoding='utf-8-sig')
contact=html(next(line for line in notice.splitlines() if line.startswith('**Controlador ')))
home="""<section class="hero"><span>InfinityTube</span><h1>InfinityTube para Windows</h1>
<p>Pesquise vídeos, organize playlists e acompanhe suas inscrições em um aplicativo independente para Windows x64.</p>
<p class="small">Na tela de autorização do Google, o nome cadastrado do InfinityTube é <strong>InfinityTube</strong>. O aplicativo é independente do Google e do YouTube.</p>
<a class="button" href="privacidade.html">Como seus dados são usados</a></section>
<section class="info"><h2>O que muda ao conectar sua conta</h2>
<div class="columns"><article><h3>No computador</h3><p>Use os controles de reprodução, organize os favoritos e consulte o histórico local. As pesquisas públicas e o conteúdo online fazem consultas pela internet mesmo sem login.</p></article>
<article><h3>Com sua conta Google</h3><p>Consulte seu canal e suas inscrições, gerencie playlists, avalie, comente ou envie vídeos. As ações dependem das permissões aprovadas. A reprodução pode entrar no histórico da conta quando ele está ativo.</p></article></div>
<h2>Autorização e controle</h2><p>A edição oficial pede permissões de gerenciamento do YouTube no navegador do sistema. O Google controla a disponibilidade das permissões. A autorização pode ser recusada ou limitada. É possível <a href="https://security.google.com/settings/security/permissions">revogar o acesso pelo Google</a>. Sair do aplicativo encerra a sessão no computador.</p>
<p>O assistente conectado pode enviar perguntas, trechos da conversa e informações do vídeo a serviços externos. A partir da edição 1.0.0, a política e os termos estão disponíveis antes da primeira utilização e no menu Ajuda. Consulte as <a href="termos.html">condições de uso</a> e os <a href="privacidade.html">controles de privacidade</a> antes de usar as integrações.</p>
<h2>Ajuda e contato</h2><p>O <a href="https://github.com/616CyberGhost/InfinityTube/blob/main/docs/MANUAL.md">manual do aplicativo</a> apresenta os recursos disponíveis. O <a href="https://github.com/616CyberGhost/InfinityTube">repositório público</a> contém os fontes, as licenças e os guias de compilação.</p>
{contact}</section>""".replace("{contact}",contact)
pages=[('index.html','Aplicativo',home),('privacidade.html','Privacidade',html(notice)),('termos.html','Termos',html((repo/'TERMS.md').read_text(encoding='utf-8-sig')))]
for name,label,content in pages:
 nav=''.join('<a href="'+href+'"'+(' aria-current="page"' if name==href else '')+'>'+t+'</a>' for href,t,_ in pages)
 result=f"""<!doctype html>
<html lang="pt-BR">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="referrer" content="no-referrer">
<title>{label} · InfinityTube | InfinityTube</title>
<meta name="description" content="{label} do InfinityTube para Windows. Identidade no Google, serviços, privacidade e contato.">
<link rel="stylesheet" href="style.css">
</head>
<body>
<a class="skip" href="#conteudo">Pular para o conteúdo</a>
<header><a href="index.html"><img src="infinitytube.png" alt="InfinityTube" width="600" height="166"></a><nav aria-label="Principal">{nav}</nav></header>
<main id="conteudo">{content}</main>
<footer><span>InfinityTube · InfinityTube</span><nav aria-label="Rodapé">{nav}</nav></footer>
</body>
</html>"""
 (d/name).write_text(result,encoding='utf8')
print('Páginas geradas em', d)
