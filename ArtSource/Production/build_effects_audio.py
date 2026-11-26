"""Original simple 2D FX motifs and synthesized starter sounds, no source edits."""
from pathlib import Path
import math,json,wave,struct,random
from PIL import Image,ImageDraw
base=Path(__file__).resolve().parents[1];fx=base/'FX_v01';audio=base/'Audio_v01';fx.mkdir(exist_ok=True);audio.mkdir(exist_ok=True)
def graphic(name,fn):
 im=Image.new('RGBA',(256,256));d=ImageDraw.Draw(im);fn(d);im.save(fx/(name+'.png'))
graphic('RainStreak',lambda d:d.rounded_rectangle((120,20,136,236),8,fill=(195,239,255,210)))
graphic('Drop',lambda d:d.polygon([(128,18),(78,139),(80,181),(101,213),(128,224),(155,213),(176,181),(178,139)],fill=(103,224,237,230)))
graphic('Ripple',lambda d:d.ellipse((20,70,236,186),outline=(134,230,243,190),width=8))
def splash(d):
 d.polygon([(25,215),(40,152),(57,202),(75,93),(90,194),(124,42),(142,190),(187,100),(168,207),(226,162),(212,227)],fill=(75,210,226,225))
 for x,y,r in [(45,96,7),(186,51,6),(222,113,8),(105,18,5)]:d.ellipse((x-r,y-r,x+r,y+r),fill=(155,241,247,230))
graphic('Splash',splash)
def wind(d):
 for y in [75,128,181]:d.line([(30,y),(78,y-8),(142,y),(198,y-12),(230,y-5)],fill=(225,246,243,190),width=8)
graphic('Wind',wind)
def sparkle(d):d.polygon([(128,15),(149,106),(241,128),(149,149),(128,241),(107,149),(15,128),(107,106)],fill=(255,232,159,245))
graphic('Sparkle',sparkle)
sample_rate=22050;rng=random.Random(221126);records=[]
def save(name,duration,fn,loop=False):
 samples=[];prev=0
 for i in range(int(duration*sample_rate)):
  t=i/sample_rate;n=rng.uniform(-1,1);prev=.93*prev+.07*n
  samples.append(fn(t,n,prev))
 peak=max(abs(v) for v in samples) or 1;gain=min(.85/peak,1)
 with wave.open(str(audio/(name+'.wav')),'wb') as w:
  w.setnchannels(1);w.setsampwidth(2);w.setframerate(sample_rate);w.writeframes(b''.join(struct.pack('<h',int(max(-1,min(1,v*gain))*32767)) for v in samples))
 records.append({'id':name,'durationSeconds':duration,'sampleRate':sample_rate,'channels':1,'loopCandidate':loop,'source':'Original deterministic synthesis; starter sound, not final field recording'})
save('Rain_Loop',6,lambda t,n,p:.23*n+.55*p,True)
save('Fan_Loop',4,lambda t,n,p:.16*n+.14*math.sin(math.tau*92*t)+.06*math.sin(math.tau*184*t),True)
save('Motorcycle_Pass',3,lambda t,n,p:math.sin(math.pi*t/3)**2*(.23*math.sin(math.tau*(105*t-9*t*t))+.10*n))
save('Car_Pass',3,lambda t,n,p:math.sin(math.pi*t/3)**2*(.1*math.sin(math.tau*72*t)+.35*p+.07*n))
save('Minibus_Pass',3.5,lambda t,n,p:math.sin(math.pi*t/3.5)**2*(.19*math.sin(math.tau*48*t)+.38*p))
save('Footstep',.22,lambda t,n,p:math.exp(-t*27)*(.48*p+.15*n))
save('Splash_Hit',.65,lambda t,n,p:math.exp(-t*6)*(.32*n+.5*p))
save('Umbrella_Open',.6,lambda t,n,p:math.sin(math.pi*t/.6)**2*(.18*n+.30*p))
save('Coin_Pickup',.45,lambda t,n,p:math.exp(-t*9)*(.22*math.sin(math.tau*1174*t)+.12*math.sin(math.tau*1760*t)))
save('UI_Click',.12,lambda t,n,p:math.exp(-t*55)*.30*math.sin(math.tau*660*t))
save('Fan_Complete',.75,lambda t,n,p:math.exp(-t*4)*.18*(math.sin(math.tau*523*t)+math.sin(math.tau*659*t)+math.sin(math.tau*784*t)))
(audio/'manifest.json').write_text(json.dumps(records,indent=2),encoding='utf-8')
print('FX_SPRITES',len(list(fx.glob('*.png'))),'STARTER_SOUNDS',len(records))
