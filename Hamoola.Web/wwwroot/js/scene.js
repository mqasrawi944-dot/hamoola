// مشهد الشاحنة بصفحات الدخول والتسجيل
{
const $=i=>document.getElementById(i),scene=$('scene'),truck=$('truck'),body=$('body'),wh=$('wh'),worker=$('worker'),say=$('say');
// مراكز العجلات داخل صورة الشاحنة (1100×296)
const wheels=[[87,254],[361.5,254],[452,254],[926,254],[1018,254]].map(([x,y])=>{const e=document.createElement('div');e.className='wheel';body.append(e);return{e,x,y}});
const R=30,crates=['#e2452f','#5da13a','#f2c230','#ef8a24','#5da13a'].map(c=>{const e=document.createElement('div');e.className='crate';e.style.setProperty('--c',c);scene.append(e);return e});
const puffs=Array.from({length:12},()=>{const e=document.createElement('div');e.className='puff';scene.append(e);return{e,a:9}});
let X=0,W,H,T,Th,D,L,G,size=0;
function layout(){
 W=scene.clientWidth;H=scene.clientHeight;
 // بصفحة التسجيل الكرت أعرض، فالمشهد بيتزبّط بالمساحة اللي جنبه
 X=W>=900&&document.querySelector('main.reg')?$('signup').offsetLeft+$('signup').offsetWidth+10:0;const V=W-X,m=V<900;
 T=m?V*.53:Math.min(W*.42,640);Th=T*296/1100;
 const w=m?V*.47:Math.min(W*.3,430);L=W-w-W*(m?.01:.04);D=L+w*.13;G=w;
 wh.style.cssText=`left:${L}px;width:${w}px;bottom:84px`;
 const p=w*.27,h=p*608/260;worker.style.width=p+'px';worker.style.left=Math.min(L+w*.72,W-p-10)+'px';
 say.style.left=Math.min(L+w*.72+p/2,W-80)+'px';say.style.bottom=34+h+'px';
 truck.style.width=T+'px';$('name').style.fontSize=T*.1+'px';
 const k=T/1100;for(const o of wheels)o.e.style.cssText=`left:${(o.x-R)*k}px;top:${(o.y-R)*k}px;width:${2*R*k}px;background-size:${T}px auto;background-position:${-(o.x-R)*k}px ${-(o.y-R)*k}px`;
 for(const c of crates){c.style.width=w*.085+'px';c.style.height=w*.06+'px'}
}
// المشهد بالثواني: دخول، وقفة، رجوع، تحميل، موافقة، طلعة
const IN=4.6,STOP=5.2,BACK=9.2,LOAD=9.8,EACH=.85,DONE=LOAD+5*EACH+.3,GO=DONE+2,OUT=GO+3.6,END=OUT+1.2;
const cl=(v)=>Math.max(0,Math.min(1,v)),io=p=>p<.5?2*p*p:1-2*(1-p)**2,mix=(a,b,p)=>a+(b-a)*p;
function pos(t){const dock=D-T,far=Math.min(X+W*.015,dock-W*.12),start=W+T*.25;
 if(t<IN)return mix(start,far,1-(1-t/IN)**2);
 if(t<STOP)return far;
 if(t<BACK)return mix(far,dock,io((t-STOP)/(BACK-STOP)));
 if(t<GO)return dock;
 return mix(dock,-T*1.25,cl((t-GO)/(OUT-GO))**2)}
function text(s,ok){if(say.textContent!==s&&s)say.textContent=s;say.style.opacity=s?1:0;say.classList.toggle('ok',!!ok)}
let pi=0,last=0;
function draw(t,dt){
 const x=pos(t),v=dt?(x-pos(Math.max(0,t-dt)))/dt:0;
 let hit=0;crates.forEach((c,i)=>{const p=(t-LOAD-i*EACH)/EACH;if(p>0&&p<1){const q=io(p),cx=mix(L+G*.45,D-T*.07,q),cy=mix(84+G*.17,38+Th*.45,q)+Math.sin(q*Math.PI)*G*.13;c.style.opacity=1;c.style.transform=`translate(${cx}px,${-cy}px) rotate(${-14*Math.sin(q*Math.PI)}deg)`}else c.style.opacity=0;
  const h=t-LOAD-(i+1)*EACH;if(h>0&&h<.5)hit=Math.sin(h*18)*Math.exp(-h*7)});
 const bump=Math.abs(v)>8?Math.sin(t*23)*.0022:0;
 truck.style.transform=`translate3d(${x}px,0,0)`;body.style.transform=`scaleY(${1-hit*.02+bump})`;
 const a=x/(43*T/1100)*57.2958;for(const o of wheels)o.e.style.transform=`rotate(${a}deg)`;
 $('rev').style.opacity=t>STOP-.3&&t<BACK?1:0;$('brake').style.opacity=(t>IN-1.6&&t<STOP-.3)||(t>=BACK-.8&&t<GO)?1:0;
 const n=Math.floor(cl((t-LOAD)/(5*EACH))*5);
 text(t<STOP?'':t<BACK?'ارجع… ارجع…':t<DONE?`تحميل ${n} من 5`:t<GO+1.4?'تمام، خلص التحميل':'',t>=DONE);
 const wave=t>STOP&&t<BACK?Math.sin(t*7)*4:0,j=cl((t-DONE)/.6),hop=t>DONE&&j<1?Math.sin(j*Math.PI)*14:0;
 worker.style.transform=`translateY(${-hop}px) rotate(${wave}deg) scale(${1+Math.sin(t*2.4)*.006})`;
 // دخان خفيف من العادم وقت الحركة
 if(dt&&t-last>.13&&((t>GO&&t<OUT)||(t>STOP&&t<BACK)||t<IN)){last=t;const p=puffs[pi++%12];p.a=0;p.x=x+T*.27;p.y=38+Th*.97}
 for(const p of puffs){p.a+=dt;const q=p.a/1.3;p.e.style.opacity=q<1?.32*(1-q):0;if(q<1)p.e.style.transform=`translate(${p.x+q*26}px,${-p.y-q*34}px) scale(${.4+q*1.3})`}
}
document.querySelectorAll('.card>*').forEach((e,i)=>e.style.setProperty('--i',i));
let t=document.body.classList.contains('quick')?0:-2.6,prev=0,run=!matchMedia('(prefers-reduced-motion:reduce)').matches;
function frame(n){if(!run)return;const dt=Math.min(.05,(n-prev)/1000||0);prev=n;t+=dt;if(t>END){t=0;last=0}draw(t,dt);requestAnimationFrame(frame)}
function label(){document.body.classList.toggle('still',!run);$('pause').textContent=run?'وقّف الحركة':'شغّل الحركة'}
let mx=0;addEventListener('pointermove',e=>{if(run&&e.pointerType==='mouse'){mx=e.clientX/innerWidth*2-1;scene.style.setProperty('--mx',mx.toFixed(3))}});
const start=()=>{prev=performance.now();requestAnimationFrame(frame)};
$('again').onclick=()=>{scrollTo(0,0);const b=document.body.classList;b.remove('quick');b.add('re');void document.body.offsetWidth;b.remove('re');t=-2.6;last=-9;if(!run){run=true;label();start()}};
$('pause').onclick=()=>{run=!run;label();if(run)start()};
const ro=new ResizeObserver(()=>{layout();draw(t,0)});
if(!run)t=DONE+.8;layout();draw(t,0);ro.observe(scene);label();if(run)start();
}
