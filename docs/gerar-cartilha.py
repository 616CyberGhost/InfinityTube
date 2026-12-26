"""Execute com Python 3, reportlab e Pillow. A fonte de cada guia é seu Markdown."""
from pathlib import Path
import re
from urllib.parse import urljoin
from xml.sax.saxutils import escape
from PIL import Image
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.colors import HexColor
from reportlab.pdfgen import canvas
from reportlab.platypus import Paragraph
from reportlab.pdfbase.pdfmetrics import stringWidth

ROOT = Path(__file__).resolve().parent
BASE = 'https://github.com/616CyberGhost/InfinityTube/blob/main/docs/'
W,H = A4
L=43
D=W-2*L
INK='#19172F'
BODY='#312F47'
DIM='#625E7C'
VIOLET='#682DC9'
LILAC='#F3EFFF'
B='Helvetica-Bold'
R='Helvetica'
logo=str(ROOT.parent/'Assets/Brand/InfinityTube-icon.png')

def rich(line, base):
    line=escape(line).replace('→','›')
    line=re.sub(r'\*\*(.+?)\*\*',r'<b>\1</b>',line)
    return re.sub(r'\[([^\]]+)\]\(([^)]+)\)',lambda m:
        f'<link href="{urljoin(base,m[2])}" color="{VIOLET}"><u>{m[1]}</u></link>',line)

def generate(name,out,title,sub,desc):
    data=(ROOT/(name+'.md')).read_text(encoding='utf-8-sig')
    version=re.search(r'\*\*([\d.]+)\*\*',data)[1]
    pieces=re.split(r'^## (\d\d)\. (.+)$',data,flags=re.M)
    chapters=list(zip(pieces[1::3],pieces[2::3],pieces[3::3]))
    assert chapters and [int(a) for a,b,c in chapters]==list(range(1,len(chapters)+1))
    manual=Path(name).name=='MANUAL'
    base=urljoin(BASE, name+'.md')
    doc=canvas.Canvas(str(ROOT/(out+'.pdf')),pagesize=A4,pageCompression=1,invariant=1)
    doc.setTitle('InfinityTube | '+title+' '+sub+' | '+version)
    doc.setAuthor('InfinityTube')
    def text(x,y,s,f=R,size=11,c=INK):
        doc.setFillColor(HexColor(c))
        doc.setFont(f,size)
        doc.drawString(x,y,s)
    def box(x,y,w,h,r,c):
        doc.setFillColor(HexColor(c))
        doc.roundRect(x,y,w,h,r,stroke=0,fill=1)
    def link(key,x,y,w,h):
        doc.linkRect('',key,(x,y,x+w,y+h),relative=0,thickness=0)
    def footer():
        box(L,47,D,1,0,'#E6E3F0')
        text(L,28,'InfinityTube    /    '+version,R,9,DIM)
        text(W/2-20,28,'Sumário',B,9,VIOLET)
        link('index',W/2-28,18,55,24)
        text(W-L-15,28,'%02d'%doc.getPageNumber(),B,10,INK)
    def top():
        doc.drawImage(logo,L,H-54,24,24,mask='auto')
        text(L+31,H-47,'InfinityTube',B,13)
        text(W-L-stringWidth(sub,B,10),H-46,sub,B,10,VIOLET)
    def index():
        for i,(num,t,_) in enumerate(chapters):
            x=L+(i//15)*262
            y=(H-186-(i%15)*42) if manual else 274-i*48
            width=245 if manual else D
            box(x,y-10,width,33,8,LILAC if i%2==0 else '#F8F8FC')
            text(x+9,y+2,num,B,10,VIOLET)
            text(x+35,y+2,t,R,10.5 if manual else 12)
            text(x+width-25,y+2,'%02d'%(i+(3 if manual else 2)),B,9,DIM)
            link(num,x,y-10,width,33)
    doc.bookmarkPage('cover')
    doc.addOutlineEntry(title,'cover')
    box(0,0,W,H,0,INK)
    for i in range(5):
        doc.setStrokeColor(HexColor(['#302355','#422C74','#523598','#6741BD','#8354EF'][i]))
        doc.setLineWidth(2.2)
        doc.circle(W-45,H-40,238-i*26,stroke=1,fill=0)
    doc.drawImage(logo,L,H-128,72,72,mask='auto')
    text(L,H-165,'InfinityTube',B,25,'#FFFFFF')
    text(L,H-246,title,B,39,'#FFFFFF')
    text(L,H-291,sub,B,32,'#CBAEFF')
    for j,line in enumerate(desc):
        text(L,H-345-j*23,line,R,14,'#EBE8FF')
    if manual:
        box(L,153,D,130,18,'#2D2452')
        for i,(a,b) in enumerate([('01','Primeiros passos'),('08','Player e biblioteca'),('19','Envio de vídeos'),('23','Assistente'),('25','Configurações'),('29','Teclado e ajuda')]):
            x=L+22+i%2*247
            y=245-i//2*33
            text(x,y,a,B,11,'#CBAEFF')
            text(x+29,y,b,R,13,'#FFFFFF')
            link(a,x,y-6,215,26)
        text(L,105,'Abrir o sumário completo   >',B,13,'#E5CFFF')
        link('index',L,95,220,28)
    else:
        doc.bookmarkPage('index')
        text(L,333,'SUMÁRIO',B,11,'#CBAEFF')
        index()
    text(L,44,'VERSÃO  '+version+'     /     WINDOWS X64',B,10,'#CBAEFF')
    text(W-L-86,44,'Site do InfinityTube',B,10,'#E5CFFF')
    doc.linkURL('https://infinitytube.online/',(W-L-91,36,W-L,58),relative=0,thickness=0)
    doc.showPage()
    if manual:
        doc.bookmarkPage('index')
        doc.addOutlineEntry('Sumário','index')
        top()
        text(L,H-109,'Sumário',B,29)
        text(L,H-134,'Selecione um capítulo. O rodapé leva de volta a esta página.',R,11,DIM)
        index()
        footer()
        doc.showPage()
    for num,t,body in chapters:
        doc.bookmarkPage(num)
        doc.addOutlineEntry(num+'   '+t,num)
        top()
        box(L,H-116,41,36,10,VIOLET)
        text(L+10,H-104,num,B,18,'#FFFFFF')
        text(L+55,H-105,t,B,min(24,24*(D-56)/stringWidth(t,B,24)))
        def layout(scale,draw=False):
            y=H-136
            code=False
            for line in body.strip().splitlines():
                if not line.strip(): continue
                if line.startswith('~~~'):
                    code=not code
                    y-=5
                    continue
                img=re.match(r'!\[(.*?)\]\((.+?)\)',line)
                if img:
                    src=str((ROOT/name).parent/img[2])
                    with Image.open(src) as im: w,h=im.size
                    ratio=min((D-18)/w,230*scale**3/h,1)
                    w,h=w*ratio,h*ratio
                    y-=h+21
                    if draw:
                        box(L,y,D,h+18,9,'#F3F2F8')
                        doc.drawImage(src,(W-w)/2,y+9,w,h,mask='auto')
                        text(L+3,y-14,img[1],R,9,DIM)
                    y-=29
                    continue
                if code:
                    size=min(10.3*scale,(D-20)/stringWidth(line,'Courier',1))
                    if size<8: raise ValueError('Comando longo: '+line)
                    y-=22*scale
                    if draw:
                        box(L,y,D,22*scale,0,INK)
                        text(L+10,y+7*scale,line,'Courier',size,'#F3F0FF')
                    continue
                head=line.startswith('### ')
                tip=line.startswith('> ')
                bullet=re.match(r'^(-|\d+\.) (.*)',line)
                if head: line=line[4:]
                if tip: line=line[2:]
                if bullet: line=bullet[2]
                pad=13 if tip else 0
                dx=23 if bullet else 0
                sz=(14 if head else 11 if tip else 12)*scale
                style=ParagraphStyle('p',fontName=B if head else R,fontSize=sz,
                        leading=sz*1.34,textColor=HexColor(VIOLET if head else BODY))
                p=Paragraph(rich(line,base),style)
                _,h=p.wrap(D-dx-pad*2,H)
                y-=h+((6 if head or tip else 0)+pad*2)*scale
                if draw:
                    if tip: box(L,y,D,h+pad*2*scale,10,LILAC)
                    if bullet:
                        text(L+3,y+h-sz,'•' if bullet[1]=='-' else bullet[1],B,sz,VIOLET)
                    p.drawOn(doc,L+dx+pad,y+pad*scale)
                y-=(6 if head else 8)*scale
            return y
        scale=1.04
        while layout(scale)<53: scale-=.01
        if scale<.76: raise ValueError('Divida o capítulo '+num)
        layout(scale,True)
        footer()
        doc.showPage()
    doc.save()
    print(out,len(chapters)+(2 if manual else 1),'páginas')

if __name__=='__main__':
    generate('MANUAL','cartilha-infinitytube','Manual ilustrado','Guia do usuário',
             ['Conheça os controles do aplicativo em 30 capítulos.','As telas de demonstração usam dados fictícios.'])
    generate('MANUAL','cartilha-infinitytube','Manual ilustrado','Edição de teste',
             ['Controles, instalação, ajuda e contato em 30 capítulos.','As telas de demonstração usam dados fictícios.'])
    generate('MANUAL','cartilha-infinitytube','Manual ilustrado','Edição de teste 1.0.0',
             ['Controles, instalação, ajuda e contato em 30 capítulos.','As telas de demonstração usam dados fictícios.'])
    generate('GOOGLE-CLOUD','google-cloud','Conta Google','Permissões e verificação',
             ['Confira o acesso solicitado pelo InfinityTube.','Prepare o Console, a demonstração e a revisão.'])
    generate('PROJETO','compilar-projeto','Compilar o InfinityTube','Compilação local',
             ['Prepare o Windows e compile a partir dos fontes.','Confira a versão, o pacote e a instalação.'])
    generate('INDEPENDENTE','compilar-independente','Compilar o InfinityTube','Versão independente',
             ['Crie uma cópia local e configure o seu próprio cliente.','Escolha os serviços e valide a sua distribuição.'])
