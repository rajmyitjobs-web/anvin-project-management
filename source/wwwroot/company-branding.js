/* Login logo management is authorized on the server for Rajesh's pinned account. */
let companyLogoRequested=false;
function companyLogoUrl(workspace=''){return new URL('company-logo'+(workspace?'?workspace='+encodeURIComponent(workspace):''),sqlApi).href;}
function companyLogoImage(img){img.onload=()=>{img.hidden=false;};img.onerror=()=>{img.hidden=true;};}
const companyBrandLogin=showCloudLogin;
showCloudLogin=function(error=''){
 companyBrandLogin(error);let panel=document.querySelector('.loginpanel');if(!panel)return;
 let img=document.createElement('img');img.className='company-login-logo';img.alt='Company logo';img.hidden=true;companyLogoImage(img);img.src=companyLogoUrl();panel.prepend(img);
 let button=document.createElement('button');button.type='button';button.className='textlink company-logo-login-action';button.textContent='Upload company logo';panel.append(button);
 let note=document.createElement('p');note.className='helper';note.hidden=!companyLogoRequested;note.textContent='Sign in using Rajesh Viswanathan’s account to upload or replace the company logo.';panel.append(note);
 button.onclick=()=>{companyLogoRequested=true;note.hidden=false;panel.querySelector('[name=email]')?.focus();};
};
const companyBrandEnter=sqlEnter;
sqlEnter=async function(session){await companyBrandEnter(session);if(!companyLogoRequested||sqlMustChange||!cloud.active)return;companyLogoRequested=false;await companyLogoForm();};
function companyLogoClientAllowed(){return cloud.active&&String(person(cloud.viewer?.memberId)?.name||'').trim().toLowerCase()==='rajesh viswanathan';}
async function companyLogoPng(file){
 if(!file||!['image/png','image/jpeg','image/webp'].includes(file.type)||file.size>5*1024*1024)throw Error('Choose a PNG, JPG or WebP logo up to 5 MB.');
 let url=URL.createObjectURL(file);try{let img=await new Promise((resolve,reject)=>{let image=new Image();image.onload=()=>resolve(image);image.onerror=()=>reject(Error('This image could not be opened. Choose another logo.'));image.src=url;});
  if(!img.width||!img.height||img.width*img.height>25000000)throw Error('Choose a logo smaller than 25 megapixels.');
  let scale=Math.min(1,1000/img.width,400/img.height),canvas=document.createElement('canvas');canvas.width=Math.max(1,Math.round(img.width*scale));canvas.height=Math.max(1,Math.round(img.height*scale));canvas.getContext('2d').drawImage(img,0,0,canvas.width,canvas.height);let png=canvas.toDataURL('image/png').split(',')[1];if(!png||png.length>699052)throw Error('The resized logo is too large. Choose a simpler or smaller image.');return png;
 }finally{URL.revokeObjectURL(url);}
}
async function companyLogoForm(){
 if(cloud.dirty||cloud.saving){toast('Finish saving workspace changes before updating the company logo.');return;}
 let generation=sqlGeneration,workspace=cloud.config?.workspace,info;try{info=await sqlRequest('company-logo/manage');}catch(error){toast(error.message);return;}
 if(generation!==sqlGeneration||workspace!==cloud.config?.workspace)return;
 modal('Company logo',`<form id="companyLogoForm"><div class="modalbody"><p>Only Rajesh Viswanathan’s login can upload, replace or remove this logo. It will appear on the company sign-in page.</p><img id="companyLogoPreview" class="company-login-logo" alt="Company logo preview" ${info.hasLogo?'':'hidden'}><label class="field">Choose company logo<input type="file" name="logo" accept="image/png,image/jpeg,image/webp"></label><p class="helper">PNG, JPG or WebP, up to 5 MB. The logo is resized for the login page.</p><div id="companyLogoError" class="notice" role="alert" hidden></div></div><div class="modalfoot">${info.hasLogo?'<button type="button" class="btn" id="companyLogoRemove">Remove logo</button>':''}<button type="button" class="btn" data-close>Cancel</button><button type="submit" class="btn primary" id="companyLogoSave" disabled>Save logo</button></div></form>`);
 let form=$('#companyLogoForm'),preview=$('#companyLogoPreview'),save=$('#companyLogoSave'),remove=$('#companyLogoRemove'),busy=false,png='',selection=0;companyLogoImage(preview);if(info.hasLogo)preview.src=companyLogoUrl(info.workspace)+'&v='+info.revision;
 function error(message){$('#companyLogoError').hidden=false;$('#companyLogoError').textContent=message;}
 form.elements.logo.onchange=async()=>{let current=++selection;png='';save.disabled=true;$('#companyLogoError').hidden=true;try{let result=await companyLogoPng(form.elements.logo.files[0]);if(current!==selection||!form.isConnected)return;png=result;preview.src='data:image/png;base64,'+png;save.disabled=false;}catch(e){if(current===selection&&form.isConnected)error(e.message);}};
 async function submit(removing){if(busy||(!removing&&!png))return;busy=true;let controls=[...form.querySelectorAll('button,input')].map(el=>({el,disabled:el.disabled}));controls.forEach(x=>x.el.disabled=true);try{let result=await sqlRequest('company-logo','POST',{expectedRevision:info.revision,...(removing?{remove:true}:{png})});if(generation!==sqlGeneration||workspace!==cloud.config?.workspace)return;cloud.revision=result.revision;$('#modal').close();await loadShared();toast(removing?'Company logo removed.':'Company logo saved.');}catch(e){if(generation===sqlGeneration&&form.isConnected)error(e.message);}finally{busy=false;controls.forEach(x=>{if(x.el.isConnected)x.el.disabled=x.disabled;});}}
 form.onsubmit=e=>{e.preventDefault();return submit(false);};if(remove)remove.onclick=()=>submit(true);
}
function companySidebarLogo(){let img=$('.company-sidebar-logo');if(!img||img.dataset.logoBound)return;img.dataset.logoBound='true';let placeholder=$('.company-sidebar-placeholder');img.onload=()=>{img.hidden=false;if(placeholder)placeholder.hidden=true;};img.onerror=()=>{img.hidden=true;if(placeholder)placeholder.hidden=false;};if(img.complete&&img.naturalWidth>0)img.onload();}
const companyBrandRender=renderView;
renderView=function(){companyBrandRender();companySidebarLogo();if(!companyLogoClientAllowed())$('#companyLogoManage')?.remove();if(companyLogoClientAllowed()&&!$('#companyLogoManage')){let host=$('.topright')||$('.m-toolbar');if(host){let button=document.createElement('button');button.type='button';button.id='companyLogoManage';button.className='btn small';button.textContent='Company logo';button.onclick=companyLogoForm;host.append(button);}}};
// mssql.js may already have displayed sign-in before this script loaded.
if($('#sqlLogin'))showCloudLogin();
