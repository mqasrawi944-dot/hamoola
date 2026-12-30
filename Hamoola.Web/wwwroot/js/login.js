{
const p=document.getElementById('pass'),b=document.getElementById('show'),f=document.getElementById('form');
b.onclick=()=>{const h=p.type==='password';p.type=h?'text':'password';b.textContent=h?'إخفاء':'إظهار'};
f.onsubmit=()=>f.querySelector('.go').classList.add('sent');
}
