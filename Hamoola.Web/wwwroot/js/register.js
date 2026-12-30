{
// ===== افتح حساب جديد =====
const $=i=>document.getElementById(i),lists=JSON.parse($('lists').textContent);
const reg=$('signup'),rmsg=$('rmsg');
const {cities,makes,goods,volumes,trucks,regions}=lists,MAX=5*1024*1024;
const ar=s=>s.replace(/[٠-٩]/g,c=>c.charCodeAt(0)-1632),dig=s=>ar(s).replace(/\D/g,'');
const okPhone=v=>/^7[789]\d{7}$/.test(dig(v).replace(/^(00)?962/,'').replace(/^0/,'')),some=v=>v.trim().length>1;
// field(المعرّف، الاسم، المثال، العرض، خيارات، الفحص، رسالة الخطأ)
const checks={};
const field=(id,l,ph,w,o,ok,er)=>{checks[id]=[ok,er];return `<div class="${w}"><label for="${id}">${l}</label><div class="f">${o.list?`<select id="${id}"><option value="">اختار</option>${o.list.map(x=>`<option>${x}</option>`).join('')}</select>`:`<input id="${id}" type="${o.type||'text'}" placeholder="${ph}" ${o.num?`class="num" inputmode="${o.num}"`:''} autocomplete="${o.auto||'off'}">`}${o.end||''}</div><span class="err" id="${id}-e"></span></div>`};
const phoneF=(id,w)=>field(id,'رقم الهاتف','7X XXX XXXX',w,{type:'tel',num:'tel',auto:'tel-national',end:'<span dir="ltr">+962</span>'},okPhone,'9 أرقام، يبدأ بـ 77 أو 78 أو 79');
const passF=id=>field(id,'كلمة المرور','8 أحرف على الأقل','c6',{type:'password',auto:'new-password',end:`<button type="button" data-eye="${id}">إظهار</button>`},v=>v.length>=8,'لازم تكون 8 أحرف على الأقل');
const terms=id=>`<label class="terms"><input type="checkbox" id="${id}"><span>بوافق على الشروط وسياسة الخصوصية</span></label><span class="err" id="${id}-e"></span>`;
const chips=(n,t,a,c='')=>`<div class="chips ${c}" role="group">${a.map((x,i)=>`<label${c==='seg'?' dir="ltr"':''}><input type="${t}" name="${n}" id="${n}${i}" value="${x[1]?.length>1?x[0]:x}">${x[1]?.length>1?x[1]:x}</label>`).join('')}</div><span class="err" id="${n}-e"></span>`;
const head=(tag,h,p)=>`<div class="top"><span class="tag">${tag}</span><button type="button" class="bk" data-back>رجوع</button></div><h2>${h}</h2><p>${p}</p>`;
const docs=(k,a)=>`<div class="docs">${a.map(([b,s,opt],i)=>`<div class="doc" data-req="${opt?'':1}"><div><b>${b} ${opt?`<em>(${opt})</em>`:''}</b><small data-t="${s}">${s}</small></div><div class="up"><span>+ ارفع</span><input type="file" id="${k}${i}" accept="image/jpeg,image/png,image/webp,application/pdf" aria-label="ارفع ${b}"></div></div>`).join('')}</div>`;
const D_='صاحب شاحنة / سائق',C_='شركة / تاجر';
const flow={
 type:{name:'الخطوة الأولى: نوع الحساب',go:'التالي',html:`<h2>افتح حساب جديد</h2><p>اختار كيف بدك تستخدم المنصّة</p>
 <label class="role"><input type="radio" name="role" id="role0" value="driver" checked><span class="pic"><i></i></span><span><b>${D_}</b><small>بدي ألاقي حمولات وأقدّم أسعاري</small></span></label>
 <label class="role"><input type="radio" name="role" id="role1" value="company"><span class="pic"><svg viewBox="0 0 60 40" width="58" aria-hidden="true"><path fill="#16140f" d="M4 16 30 3l26 13v4H4z"/><path fill="#fff" d="M8 20h44v18H8z"/><path fill="#46433b" d="M15 23h30v15H15z"/><path fill="#dcae72" d="M18 29h11v9H18zM31 29h11v9H31zM24 21h11v8H24z"/><path stroke="#9a6a35" stroke-width="1.4" d="M18 33h11M31 33h11M24 25h11"/></svg></span><span><b>${C_}</b><small>بدي أنزّل حمولاتي وألاقي شاحنة</small></span></label>`},
 d2:{name:'الخطوة الثانية: بياناتك',go:'التالي: بيانات الشاحنة',html:head(D_,'عرّفنا عليك','معلوماتك الأساسية عشان التجار يوثقوا فيك')+`<div class="grid">${field('d-name','الاسم الكامل','مثال: أحمد محمد العلي','c6',{auto:'name'},some,'اكتب اسمك')}${phoneF('d-phone','c3 w')}${field('d-city','المدينة','','c3 w',{list:cities},some,'اختار المدينة')}${field('d-nid','الرقم الوطني','10 أرقام','c6',{num:'numeric'},v=>dig(v).length===10,'لازم يكون 10 أرقام')}${passF('d-pass')}</div>${terms('d-terms')}`},
 d3:{name:'الخطوة الثالثة: الشاحنة',go:'التالي: الوثائق والتحقق',html:head(D_,'عرّفنا على شاحنتك','هاي المعلومات بتظهر للتاجر قبل ما يختارك')+`<div class="lab">نوع الشاحنة</div>${chips('ttype','radio',trucks)}<div class="grid">${field('t-make','الشركة المصنّعة','','c2',{list:makes},some,'اختار الشركة')}${field('t-model','الموديل','مثال: أكتروس','c2',{},some,'اكتب الموديل')}${field('t-year','سنة الصنع','2018','c2 w',{num:'numeric'},v=>{const y=+dig(v);return y>=1980&&y<=new Date().getFullYear()+1},'اكتب سنة صحيحة')}${field('t-load','الحمولة القصوى','25','c3',{num:'decimal',end:'<span>طن</span>'},v=>{const n=parseFloat(ar(v));return n>0&&n<=100},'اكتب الوزن بالطن')}${field('t-plate','رقم اللوحة','10-12345','c3',{num:'text'},v=>dig(v).length>=3,'اكتب رقم اللوحة')}</div>
 <div class="lab">صور الشاحنة <small id="shotn">0 من 4 مرفوعة</small></div><div class="shots">${['اللوحة','من الأمام','من الجنب','من الخلف'].map((x,i)=>`<div class="up"><b>+</b><span>${x}</span><input type="file" id="shot${i}" accept="image/jpeg,image/png,image/webp" aria-label="ارفع صورة: ${x}"></div>`).join('')}</div><span class="err" id="shots-e"></span><p class="hint">الصور لازم تكون واضحة وحديثة، واللوحة مبيّنة</p>`},
 d4:{name:'الخطوة الأخيرة: التحقق',go:'إرسال للتحقق',html:head(D_,'وثّق حسابك','الحسابات الموثّقة بتاخذ حمولات أكثر')+`<p class="note">كل وثيقة بتراجعها فرقتنا يدوياً خلال 24 ساعة. معلوماتك محمية وما بتنشاف لحدا.</p>`+docs('ddoc',[['صورتك الشخصية','صورة سيلفي واضحة للوجه، بنطابقها مع الهوية'],['الهوية الشخصية / الرقم الوطني','الوجهين، وتكون سارية المفعول'],['رخصة القيادة','فئة شاحنات، الوجهين'],['رخصة المركبة','باسمك أو مع تفويض من المالك'],['تصاريح العبور الدولية','تصريح لكل دولة بتسافر عليها (السعودية، العراق...)','إذا بتسافر برّا'],['شهادة الفحص الفني / التأمين','سارية المفعول']])+`<p class="hint">بتقدر تتصفح الحمولات هلأ، وبتقدر تقدّم عروض بس بعد التوثيق</p>`},
 c2:{name:'الخطوة الثانية: بيانات الشركة',go:'التالي: نوع البضاعة',html:head(C_,'عرّفنا على شركتك','عشان أصحاب الشاحنات يعرفوا مع مين شغالين')+`<div class="grid">${field('c-name','اسم الشركة / المؤسسة','مثال: مزارع الغور للتصدير','c6',{auto:'organization'},some,'اكتب اسم الشركة')}${field('c-cr','رقم السجل التجاري','مثال: 123456','c3',{num:'numeric'},v=>dig(v).length>=3,'اكتب رقم السجل')}${field('c-city','المدينة','','c3',{list:cities},some,'اختار المدينة')}${field('c-who','اسم المسؤول','الاسم الكامل','c3 w',{auto:'name'},some,'اكتب اسم المسؤول')}${phoneF('c-phone','c3 w')}${passF('c-pass')}</div>${terms('c-terms')}`},
 c3:{name:'الخطوة الثالثة: البضاعة والشحن',go:'التالي: توثيق الشركة',html:head(C_,'شو بتشحن عادةً؟','عشان نرشّحلك الشاحنات المناسبة لبضاعتك')+`<div class="lab">نوع البضاعة <small>بتقدر تختار أكثر من وحدة</small></div>${chips('goods','checkbox',goods)}<label class="cool"><span>بضاعتي بدها تبريد<small>بنعرضلك الشاحنات البرّادة بس</small></span><input type="checkbox" role="switch" id="c-cool"></label><div class="lab">وين بتصدّر؟</div>${chips('dest','checkbox',regions,'to')}<div class="lab">كم شحنة بالشهر تقريباً؟</div>${chips('vol','radio',volumes,'seg')}<div class="grid">${field('c-loc','موقع التحميل الأساسي','مثال: مستودعات الغور، دير علا','c6',{},some,'اكتب موقع التحميل')}</div><p class="hint">اكتب أقرب منطقة أو مستودع</p>`},
 c4:{name:'الخطوة الأخيرة: توثيق الشركة',go:'إرسال للتحقق',html:head(C_,'وثّق شركتك','أصحاب الشاحنات بيفضّلوا يشتغلوا مع شركات موثّقة')+`<p class="note">بنراجع الوثائق يدوياً خلال يوم عمل. بعد التوثيق بتطلع شارة "شركة موثّقة" على حمولاتك.</p>`+docs('cdoc',[['شهادة السجل التجاري','صادرة من وزارة الصناعة والتجارة وسارية'],['رخصة المهن','من البلدية أو أمانة عمّان'],['هوية المفوّض بالتوقيع','الوجهين، ولازم يطابق اسم المسؤول'],['كتاب تفويض','إذا المسؤول مش هو صاحب الشركة','عند الحاجة'],['الرقم الضريبي','شهادة التسجيل بضريبة الدخل والمبيعات'],['شعار الشركة','بيظهر على حمولاتك','اختياري']])+`<p class="hint">بتقدر تنزّل حمولتك الأولى هلأ، وبتنشر بعد التوثيق</p>`},
 done:{name:'خلصنا',go:'افتح حسابي',html:`<div class="fin"><svg viewBox="0 0 92 92" aria-hidden="true"><circle cx="46" cy="46" r="44" fill="#0e6b3f"/><path d="M27 47l13 13 26-28" fill="none" stroke="#fff" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"/></svg><h2>تمام، وثائقك قيد المراجعة</h2><p>حسابك انعمل. أول ما نخلص المراجعة بيوصلك إشعار جوا الموقع.</p></div>`}
};
$('panes').innerHTML=Object.entries(flow).map(([k,s])=>`<div class="pane" id="p-${k}" hidden>${s.html}</div>`).join('');
reg.querySelectorAll(':scope>*').forEach((e,i)=>e.style.setProperty('--i',i));
let at=0,tooBig=false;
const role=()=>$('role1').checked?'company':'driver',steps=()=>role()==='driver'?['type','d2','d3','d4','done']:['type','c2','c3','c4','done'];
function show(n,back){at=n;const k=steps()[n],s=flow[k];reg.classList.toggle('back',!!back);
 for(const x in flow)$('p-'+x).hidden=x!==k;
 $('pname').textContent=s.name;$('pnum').textContent=n<4?`${n+1} من 4`:'';$('pbar').style.width=Math.min(100,(n+1)*25)+'%';
 $('next').textContent=s.go;$('haveacc').hidden=n>0;rmsg.textContent=''}
const setErr=(id,m)=>{$(id+'-e').textContent=m;const f=$(id)?.closest('.f');if(f){f.classList.toggle('bad',!!m);$(id).setAttribute('aria-invalid',!!m);$(id).setAttribute('aria-describedby',id+'-e')}};
const one=id=>{const [ok,er]=checks[id],good=ok($(id).value);setErr(id,good?'':er);return good};
function valid(){const p=$('p-'+steps()[at]);let bad=null;const no=e=>{bad=bad||e};
 p.querySelectorAll('.f input,.f select').forEach(e=>{if(!one(e.id))no(e)});
 p.querySelectorAll('.terms input').forEach(e=>{setErr(e.id,e.checked?'':'لازم توافق عشان نكمّل');if(!e.checked)no(e)});
 new Set([...p.querySelectorAll('.chips input')].map(e=>e.name)).forEach(n=>{const on=p.querySelector(`[name=${n}]:checked`);setErr(n,on?'':'اختار وحدة على الأقل');if(!on)no($(n+'0'))});
 if(at===2&&role()==='driver'){const e=[...p.querySelectorAll('.shots input')].find(x=>!x.files.length);setErr('shots',e?'ارفع الأربع صور':'');if(e)no(e)}
 p.querySelectorAll('.doc[data-req="1"]').forEach(d=>{const e=d.querySelector('input'),m=!e.files.length;d.classList.toggle('need',m);if(m)no(e)});
 if(bad){rmsg.textContent=at===3?'ضايل وثائق مطلوبة، معلّمة بالأحمر':'في خانات بدها تعبئة، معلّمة بالأحمر';bad.focus({preventScroll:true});bad.scrollIntoView({block:'center',behavior:'smooth'})}
 return !bad}
const toTop=()=>scrollTo({top:0,behavior:'smooth'});
// اسم كل خانة بالسيرفر (نفس أسماء الـ ViewModel) مقابل المعرّف بالصفحة
const names={
 driver:{'d-name':'FullName','d-phone':'Phone','d-city':'City','d-nid':'NationalId','d-pass':'Password','d-terms':'AcceptTerms',ttype:'TruckType','t-make':'Make','t-model':'TruckModel','t-year':'Year','t-load':'MaxTons','t-plate':'Plate',
  shot0:'PhotoPlate',shot1:'PhotoFront',shot2:'PhotoSide',shot3:'PhotoBack',ddoc0:'Selfie',ddoc1:'IdCard',ddoc2:'DrivingLicense',ddoc3:'VehicleLicense',ddoc4:'BorderPermit',ddoc5:'Inspection'},
 company:{'c-name':'CompanyName','c-cr':'CommercialReg','c-city':'City','c-who':'ContactName','c-phone':'Phone','c-pass':'Password','c-terms':'AcceptTerms',goods:'Goods','c-cool':'NeedsCooling',dest:'Destinations',vol:'MonthlyVolume','c-loc':'LoadingLocation',
  cdoc0:'CommercialRegister',cdoc1:'TradeLicense',cdoc2:'SignatoryId',cdoc3:'Authorization',cdoc4:'TaxNumber',cdoc5:'Logo'}
};
let home='/';
async function send(){
 const btn=$('next'),fd=new FormData(),map=names[role()];
 fd.append('__RequestVerificationToken',reg.querySelector('[name=__RequestVerificationToken]').value);
 for(const [id,name] of Object.entries(map)){const e=$(id);
  if(!e)reg.querySelectorAll(`[name=${id}]:checked`).forEach(x=>fd.append(name,x.value));
  else if(e.type==='file'){if(e.files[0])fd.append(name,e.files[0])}
  else if(e.type==='checkbox')fd.append(name,e.checked);
  else fd.append(name,e.type==='password'?e.value:ar(e.value.trim()))}
 btn.disabled=true;btn.textContent='عم نرفع وثائقك…';
 try{
  const r=await fetch(role()==='driver'?'/Account/RegisterDriver':'/Account/RegisterCompany',{method:'POST',body:fd});
  if(r.ok){home=(await r.json()).url;show(4);toTop();return}
  const j=r.status===400&&(r.headers.get('content-type')||'').includes('json')?await r.json():null;
  if(j)serverErrors(j.errors,map);else rmsg.textContent=r.status===413?'حجم الملفات كبير. صغّر الصور وجرّب.':'ما زبط الإرسال. حدّث الصفحة وجرّب مرة ثانية.';
 }catch{rmsg.textContent='ما في اتصال. تأكد من الإنترنت وجرّب مرة ثانية.'}
 finally{btn.disabled=false;btn.textContent=flow[steps()[at]].go}
}
function serverErrors(errors,map){
 let first=9;const back=Object.fromEntries(Object.entries(map).map(([k,v])=>[v,k]));
 for(const [n,m] of Object.entries(errors)){const id=back[n],e=id&&($(id)||$(id+'0'));if(!e)continue;
  first=Math.min(first,steps().indexOf(e.closest('.pane').id.slice(2)));
  const d=e.closest('.doc');if(d){d.classList.add('need');d.querySelector('small').textContent=m}else setErr(id.startsWith('shot')?'shots':id,m)}
 if(first<9)show(first,true);rmsg.textContent=errors['']||Object.values(errors)[0]||'في خانات بدها تصحيح';toTop()
}
reg.onsubmit=e=>{e.preventDefault();if(at===4){location.href=home;return}if(!valid())return;if(at===3){send();return}show(at+1);toTop()};
reg.addEventListener('click',e=>{if(e.target.closest('[data-back]')){show(at-1,true);toTop()}
 const y=e.target.closest('[data-eye]');if(y){const i=$(y.dataset.eye),h=i.type==='password';i.type=h?'text':'password';y.textContent=h?'إخفاء':'إظهار'}});
reg.addEventListener('focusout',e=>{if(checks[e.target.id]&&e.target.value)one(e.target.id)});
reg.addEventListener('change',e=>{const i=e.target;
 if(checks[i.id]){if($(i.id+'-e').textContent)one(i.id)}
 else if(i.type==='file'){tooBig=i.files[0]?.size>MAX;if(tooBig)i.value='';const f=i.files[0],u=i.closest('.up'),d=i.closest('.doc');u.classList.toggle('on',!!f);
  if(d){d.classList.remove('need');u.firstChild.textContent=f?'تغيير':'+ ارفع';const s=d.querySelector('small');s.textContent=f?'جاهزة: '+f.name:s.dataset.t}
  else{if(u.dataset.u)URL.revokeObjectURL(u.dataset.u);u.dataset.u=f?URL.createObjectURL(f):'';u.style.backgroundImage=f?`url(${u.dataset.u})`:'';u.firstChild.textContent=f?'✓':'+';const n=reg.querySelectorAll('.shots .on').length;$('shotn').textContent=n+' من 4 مرفوعة';if(n===4)setErr('shots','')}}
 else if(i.name&&i.name!=='role')setErr(i.name,'');else if(i.id.endsWith('terms'))setErr(i.id,'');
 rmsg.textContent=tooBig?'الملف أكبر من 5 ميجا، اختار صورة أصغر':'';tooBig=false});
show(0);
}
