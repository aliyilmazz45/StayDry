"""Original code-native vector/PNG icons; not edits to reference artwork."""
from pathlib import Path
import math,json
from PIL import Image,ImageDraw
OUT=Path(__file__).resolve().parents[1]/'UI_v01';OUT.mkdir(exist_ok=True)
C={'navy':'#26354C','cream':'#F5E7CD','yellow':'#EAAE27','teal':'#35B3BC','red':'#B92940','white':'#FFFFFF'}
class Canvas:
 def __init__(self):self.im=Image.new('RGBA',(512,512));self.d=ImageDraw.Draw(self.im);self.svg=[]
 def ellipse(self,b,fill,stroke=None,width=10):
  self.d.ellipse(b,fill=fill,outline=stroke,width=width);x,y,x2,y2=b;self.svg.append(f'<ellipse cx="{(x+x2)/2}" cy="{(y+y2)/2}" rx="{(x2-x)/2}" ry="{(y2-y)/2}" fill="{fill or "none"}" stroke="{stroke or "none"}" stroke-width="{width}"/>')
 def rect(self,b,fill,r=16,stroke=None,width=10):
  self.d.rounded_rectangle(b,radius=r,fill=fill,outline=stroke,width=width);x,y,x2,y2=b;self.svg.append(f'<rect x="{x}" y="{y}" width="{x2-x}" height="{y2-y}" rx="{r}" fill="{fill or "none"}" stroke="{stroke or "none"}" stroke-width="{width}"/>')
 def poly(self,pts,fill,stroke=None,width=10):
  self.d.polygon(pts,fill=fill)
  if stroke:self.d.line(pts+[pts[0]],fill=stroke,width=width,joint='curve')
  self.svg.append(f'<polygon points="{" ".join(str(x)+","+str(y) for x,y in pts)}" fill="{fill or "none"}" stroke="{stroke or "none"}" stroke-width="{width}" stroke-linejoin="round"/>')
 def line(self,pts,fill,width=12):
  self.d.line(pts,fill=fill,width=width,joint='curve');self.svg.append(f'<polyline points="{" ".join(str(x)+","+str(y) for x,y in pts)}" fill="none" stroke="{fill}" stroke-width="{width}" stroke-linecap="round" stroke-linejoin="round"/>')
 def save(self,n):
  self.im.save(OUT/(n+'.png'));(OUT/(n+'.svg')).write_text('<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 512 512">'+''.join(self.svg)+'</svg>',encoding='utf-8')
def umbrella(c):
 pts=[(70,240)]+[(256+186*math.cos(math.pi+i*math.pi/40),240+160*math.sin(math.pi+i*math.pi/40)) for i in range(41)]+[(442,240)]
 c.poly(pts,C['teal'],C['navy']);c.line([(256,230),(256,383),(277,409),(308,396),(314,370)],C['navy'],18);c.line([(256,78),(256,56)],C['navy'],12)
def raincoat(c):
 c.poly([(170,95),(123,121),(46,263),(108,297),(150,226),(150,427),(363,427),(363,226),(406,297),(468,263),(389,121),(342,95)],C['yellow'],C['navy']);c.line([(256,133),(256,421)],C['cream'],9);c.poly([(170,95),(256,161),(342,95),(308,73),(202,73)],C['yellow'],C['navy'],8)
 for y in [216,279,342]:c.ellipse((272,y,286,y+14),C['cream'])
def boots(c):
 for dx in [0,205]:
  c.poly([(55+dx,118),(173+dx,118),(173+dx,316),(213+dx,347),(218+dx,402),(48+dx,402),(48+dx,348),(55+dx,316)],C['navy']);c.rect((53+dx,112,177+dx,152),C['yellow'],9);c.rect((45+dx,390,221+dx,420),C['cream'],10)
def cap(c):
 c.poly([(109,307),(110,236),(143,161),(203,126),(270,123),(338,160),(365,224),(370,309)],C['navy']);c.ellipse((190,275,465,347),C['navy']);c.line([(110,310),(255,327),(456,325)],C['cream'],9)
def diamond(c):
 c.poly([(136,111),(376,111),(450,223),(256,432),(62,223)],C['teal'],C['navy']);c.line([(62,223),(450,223),(320,111),(256,432),(189,111),(62,223)],C['cream'],8)
def coin(c):c.ellipse((68,68,444,444),C['yellow'],C['navy']);c.ellipse((100,100,412,412),None,C['cream'],11);c.poly([(256,150),(196,255),(206,310),(256,337),(307,310),(317,255)],C['cream'])
def fan(c):
 c.rect((129,426,383,462),C['navy']);c.rect((236,320,277,439),C['teal']);c.ellipse((77,53,435,411),C['cream'],C['navy']);
 for i in range(3):
  a=i*math.tau/3;x=256+75*math.cos(a);y=232+75*math.sin(a);c.ellipse((x-58,y-58,x+58,y+58),C['teal'])
 c.ellipse((227,203,285,261),C['navy']);c.ellipse((104,80,408,384),None,C['navy'],7)
icons={}
for n,fn in [('Boost_Raincoat',raincoat),('Boost_Boots',boots),('Boost_Cap',cap),('Umbrella',umbrella),('Coin',coin),('Diamond',diamond),('Fan',fan)]:c=Canvas();fn(c);c.save(n);icons[n]='original vector and transparent PNG'
for n in ['Boost_Protection','Boost_Cooldown']:
 c=Canvas();umbrella(c)
 if n=='Boost_Protection':c.poly([(334,283),(446,313),(430,402),(389,448),(348,402)],C['yellow'],C['navy'],7)
 else:
  pts=[(390+61*math.cos(a),366+61*math.sin(a)) for a in [i*.15 for i in range(35)]];c.line(pts,C['yellow'],18);c.poly([(404,298),(448,315),(418,345)],C['yellow'])
 c.save(n);icons[n]='original vector and transparent PNG'
for n in ['Pause','Play','Restart','Continue','Sound','Vibration','Shop','Wetness','ControllerBase','ControllerThumb','UmbrellaTrack','UmbrellaThumb','ArrowLeft','ArrowRight','Ready']:
 c=Canvas()
 if n=='Pause':c.rect((145,100,220,412),C['cream']);c.rect((292,100,367,412),C['cream'])
 elif n in ['Play','Continue']:c.poly([(145,92),(406,256),(145,420)],C['cream']);c.rect((405,145,435,367),C['teal']) if n=='Continue' else None
 elif n=='Restart':c.line([(256+150*math.cos(i*.13),256+150*math.sin(i*.13)) for i in range(40)],C['cream'],35);c.poly([(346,92),(420,92),(407,170)],C['teal'])
 elif n=='Sound':c.poly([(95,208),(174,208),(275,120),(275,392),(174,304),(95,304)],C['cream']);c.line([(330,160),(365,205),(376,256),(365,307),(330,352)],C['teal'],22)
 elif n=='Vibration':c.rect((175,98,337,414),C['cream'],25);c.rect((199,140,313,350),C['navy'],9);c.line([(131,156),(108,213),(133,270),(108,327),(131,375)],C['teal'],15);c.line([(381,156),(404,213),(379,270),(404,327),(381,375)],C['teal'],15)
 elif n=='Shop':
  c.rect((111,194,401,414),C['cream']);c.rect((255,275,349,414),C['navy']);c.poly([(103,109),(409,109),(449,222),(63,222)],C['teal']);c.line([(63,222),(449,222)],C['navy'],12)
 elif n=='Wetness':c.poly([(256,58),(101,282),(110,360),(166,422),(256,452),(347,422),(402,360),(411,282)],C['teal'],C['cream'],12)
 elif n=='ControllerBase':
  c.ellipse((30,30,482,482),'#26354C99',C['cream'],9);c.ellipse((115,115,397,397),None,C['teal'],5)
  for a in [0,math.pi/2,math.pi,3*math.pi/2]:
   ux,uy=math.cos(a),math.sin(a);vx,vy=-uy,ux;c.poly([(256+185*ux,256+185*uy),(256+150*ux+18*vx,256+150*uy+18*vy),(256+150*ux-18*vx,256+150*uy-18*vy)],C['cream'])
 elif n in ['ControllerThumb','UmbrellaThumb']:c.ellipse((123,123,389,389),C['teal'],C['cream'],14)
 elif n=='UmbrellaTrack':c.rect((20,193,492,319),'#26354CBB',63,C['cream'],9);c.line([(256,207),(256,305)],C['teal'],9)
 elif n in ['ArrowLeft','ArrowRight']:
  p=[(360,105),(188,256),(360,407)];p=[(512-x,y) for x,y in p] if n=='ArrowRight' else p;c.line(p,C['cream'],42)
 elif n=='Ready':c.line([(101,261),(210,367),(416,143)],C['teal'],43)
 c.save(n);icons[n]='original vector and transparent PNG'
(OUT/'manifest.json').write_text(json.dumps(icons,ensure_ascii=False,indent=2),encoding='utf-8')
print('UI_COMPLETE',len(icons))
