// تفاعلات الداشبورد. الصفحات بتشتغل بدونه، هو بس بيسهّلها.
{
const $=i=>document.getElementById(i);
const latin=s=>s.replace(/[٠-٩]/g,c=>c.charCodeAt(0)-1632);

// الإشعارات
const bell=$('bell'),pop=$('pop');
bell?.addEventListener('click',()=>{
 pop.hidden=!pop.hidden;bell.setAttribute('aria-expanded',!pop.hidden);
 if(!pop.hidden&&$('bell-n')){$('bell-n').remove();fetch('/Home/ReadNotifications',{method:'POST',headers:{RequestVerificationToken:document.querySelector('[name=__RequestVerificationToken]').value}}).catch(()=>{})}
});
document.addEventListener('click',e=>{if(pop&&!e.target.closest('#bell,#pop')){pop.hidden=true;bell.setAttribute('aria-expanded',false)}});

// الرسالة اللي تحت بتختفي لحالها
const toast=$('toast');if(toast&&!toast.classList.contains('bad'))setTimeout(()=>toast.hidden=true,6000);

// الشاحنة بتمشي من المحطة السابقة للحالية
const rig=$('rig');if(rig?.dataset.from){const to=rig.style.right;rig.style.transition='none';rig.style.right=rig.dataset.from;void rig.offsetWidth;rig.style.transition='';rig.classList.add('go-on');rig.style.right=to}

// الفلاتر بتشتغل أول ما تختار
document.querySelectorAll('form[data-auto]').forEach(f=>f.addEventListener('change',e=>{if(e.target.type!=='search')f.requestSubmit()}));

// تفاصيل الحمولة بتنفتح بدون تحديث الصفحة
const side=$('side'),close=()=>side?.classList.remove('open');
const perKm=()=>{const i=$('b-pay');if(!i)return;const v=parseFloat(latin(i.value));$('b-km').textContent=v>0?`يعني ${(v/i.dataset.km).toFixed(2)} د.أ لكل كيلو`:'اختار سعر أو اكتب سعرك'};
document.addEventListener('click',async e=>{
 const a=e.target.closest('a.load[data-id]');
 if(a&&side&&!e.ctrlKey&&!e.metaKey){e.preventDefault();
  try{const r=await fetch('/Driver/Details/'+a.dataset.id);if(!r.ok||r.redirected)throw 0;side.innerHTML=await r.text();document.querySelectorAll('.load').forEach(x=>x.classList.toggle('sel',x===a));side.classList.add('open');side.scrollTop=0;perKm()}
  catch{location.href=a.href}}
 const p=e.target.closest('[data-pay]');if(p){$('b-pay').value=p.dataset.pay;perKm()}
 if(e.target.closest('[data-close],#shade2'))close();
 if(e.target.closest('[data-toast]'))toast.hidden=true;
});
document.addEventListener('input',e=>{if(e.target.id==='b-pay')perKm()});
document.addEventListener('keydown',e=>{if(e.key==='Escape'){close();if(pop)pop.hidden=true}});
perKm();

// اختيار ملف الوثيقة بيرفعها دغري
document.addEventListener('change',e=>{if(e.target.matches('.up input[type=file]')&&e.target.files[0]){
 if(e.target.files[0].size>5*1024*1024){alert('الملف أكبر من 5 ميجا.');e.target.value='';return}
 e.target.closest('.up').firstElementChild.textContent='عم نرفع…';e.target.form.requestSubmit()}});

document.addEventListener('submit',e=>{const f=e.target;
 if(f.dataset.ask&&!confirm(f.dataset.ask)){e.preventDefault();return}
 // الأرقام العربية بتتحوّل لإنجليزية قبل الإرسال
 f.querySelectorAll('input[inputmode]').forEach(i=>i.value=latin(i.value).replace(/[,،\s]/g,''));
 // منع الكبسة المزدوجة
 if(f.method==='post'){if(f.dataset.sent){e.preventDefault();return}f.dataset.sent=1}
});
addEventListener('pageshow',()=>document.querySelectorAll('form[data-sent]').forEach(f=>delete f.dataset.sent));

// النقل الداخلي ما بده معبر
const region=$('Region'),gate=$('BorderCrossing');
if(region&&gate){const s=()=>{const j=region.value==='Jordan';gate.closest('[data-gate]').hidden=j;if(j)gate.value=''};region.addEventListener('change',s);s()}
}
