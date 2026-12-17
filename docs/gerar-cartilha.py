"""Gera a cartilha de uso. Execute com Python e reportlab instalados."""
from pathlib import Path

from reportlab.lib import colors
from reportlab.lib.pagesizes import A4
from reportlab.lib.styles import ParagraphStyle
from reportlab.lib.utils import ImageReader
from reportlab.pdfgen import canvas
from reportlab.platypus import Paragraph

HERE = Path(__file__).resolve().parent
PAGE_WIDTH, PAGE_HEIGHT = A4
MARGIN = 47
CONTENT = PAGE_WIDTH - MARGIN * 2
PURPLE = colors.HexColor("#6227C8")
INK = colors.HexColor("#231B31")
GRAY = colors.HexColor("#51485F")
PALE = colors.HexColor("#F1E9FB")
pdf = canvas.Canvas(str(HERE / "cartilha-infinitytube.pdf"), pagesize=A4, invariant=1)
pdf.setTitle("InfinityTube | Cartilha de uso")
pdf.setAuthor("Projeto InfinityTube")


def paragraph(text, x, y, width=CONTENT, size=12, leading=18, color=INK, bold=False):
    style = ParagraphStyle("body", fontName="Helvetica-Bold" if bold else "Helvetica",
                           fontSize=size, leading=leading, textColor=color)
    content = Paragraph(text, style)
    _, height = content.wrap(width, PAGE_HEIGHT)
    content.drawOn(pdf, x, y - height)
    return y - height


def graphic(path, x, y, width, maximum_height):
    source = ImageReader(str(path))
    iw, ih = source.getSize()
    ratio = min(width / iw, maximum_height / ih)
    w, h = iw * ratio, ih * ratio
    pdf.drawImage(source, x, y - h, width=w, height=h, mask="auto")
    return y - h


def header(label, title, intro):
    pdf.setFillColor(PURPLE)
    pdf.rect(0, PAGE_HEIGHT - 10, PAGE_WIDTH, 10, fill=1, stroke=0)
    graphic(HERE.parent / "Assets/Brand/InfinityTube-icon.png", MARGIN, 793, 50, 45)
    paragraph(label, 112, 779, size=11, leading=14, color=PURPLE, bold=True)
    paragraph(title, MARGIN, 719, size=29, leading=34, bold=True)
    paragraph(intro, MARGIN, 665, size=12, leading=18, color=GRAY)


def footer(number):
    pdf.setStrokeColor(PALE)
    pdf.line(MARGIN, 53, PAGE_WIDTH - MARGIN, 53)
    paragraph("InfinityTube 3.10.37  |  Cartilha de uso", MARGIN, 41, size=9, leading=11, color=GRAY)
    pdf.setFillColor(GRAY)
    pdf.setFont("Helvetica", 9)
    pdf.drawRightString(PAGE_WIDTH - MARGIN, 31, f"{number} / 2")
    pdf.showPage()


def feature(y, label, detail):
    pdf.setFillColor(PALE)
    pdf.roundRect(MARGIN, y - 66, CONTENT, 66, 10, fill=1, stroke=0)
    paragraph(label, MARGIN + 13, y - 9, size=13, leading=16, color=PURPLE, bold=True)
    paragraph(detail, MARGIN + 13, y - 29, width=CONTENT - 26, size=11, leading=15)


header("GUIA RÁPIDO", "Comece pelo InfinityTube",
       "Use a build oficial fornecida pelo mantenedor. O menu da conta abre o login Google no navegador quando você quiser conectar seus dados.")
feature(601, "Encontre e reproduza", "Digite na barra de pesquisa. Use os filtros para refinar e abra um cartão. O player reúne volume, velocidade, legendas e tela cheia.")
feature(521, "Organize sua biblioteca", "Use Favoritar para marcar no PC. Abra o submenu de playlists para adicionar a uma lista da sua conta ou a Assistir mais tarde.")
feature(441, "Controle o histórico", "Em Histórico, escolha entre a conta e o que foi assistido neste PC. Pesquisas recentes ficam na barra de pesquisa.")
feature(361, "Salve ou envie", "Use Salvar neste PC conforme a disponibilidade e as permissões. Use Criar para escolher ou arrastar o vídeo que deseja enviar.")
feature(281, "Converse com o assistente", "Abra a estrela do cabeçalho para ajuda, buscas ou resumo do vídeo. Use a mesma conversa para retomar um assunto.")
paragraph('Veja os fluxos completos no <link href="https://github.com/616CyberGhost/InfinityTube/blob/main/docs/MANUAL.md" color="#6227C8"><b>manual do aplicativo</b></link>.', MARGIN, 176)
paragraph('Quem compila uma versão própria encontra as etapas no <link href="https://github.com/616CyberGhost/InfinityTube/blob/main/docs/BUILD.md" color="#6227C8"><b>guia de compilação</b></link>.', MARGIN, 140, size=11)
footer(1)

header("ATUALIZAÇÕES", "Veja e instale novidades",
       "O app verifica atualizações ao abrir e a cada seis horas. Para consultar na hora, abra Configurações e clique em Verificar atualizações.")
y = graphic(HERE / "img/atualizacao-pronta.png", MARGIN, 593, CONTENT, 182)
paragraph("1. O ponto vermelho indica uma nova versão. O aviso mostra quando o pacote está pronto.", MARGIN, y - 10)
y = graphic(HERE / "img/confirmar-instalacao.png", MARGIN, 350, CONTENT, 177)
paragraph("2. Abra Novidades, confira a versão e clique em Instalar quando quiser. Use Dispensar para fechar o aviso e voltar depois.", MARGIN, y - 10)
paragraph("Se você desligou a verificação em uma versão anterior, use a verificação manual uma vez para chegar à 3.10.37.", MARGIN, 104, size=10, leading=14, color=GRAY)
footer(2)

pdf.save()
