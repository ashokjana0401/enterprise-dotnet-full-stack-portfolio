const message=document.querySelector('#message');
async function request(url,body){const response=await fetch(url,body===undefined?{}:{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(body)});if(!response.ok)throw new Error(await response.text()||`HTTP ${response.status}`);return response.json();}
async function refresh(){try{document.querySelector('#records').textContent=JSON.stringify(await request('/api/items'),null,2);}catch(e){message.textContent=e.message;}}
function values(form){return Object.fromEntries([...form.elements].filter(x=>x.name).map(x=>[x.name,x.type==='checkbox'?x.checked:x.type==='number'?Number(x.value):x.value]));}
function bind(id,handler){document.querySelector(id).addEventListener('submit',async e=>{e.preventDefault();try{await handler(values(e.currentTarget));message.textContent='Saved successfully';await refresh();}catch(error){message.textContent=error.message;}});}
bind('#create',data=>request('/api/items',data));
bind('#update',data=>{const id=data.id;delete data.id;const action=data.action||'change-plan';delete data.action;return request(`/api/items/${id}/${action}`,data);});
document.querySelector('#refresh').addEventListener('click',refresh);refresh();
