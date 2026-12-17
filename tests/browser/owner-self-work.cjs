const fs=require('fs'),vm=require('vm'),assert=require('assert/strict'),path=require('path'),{JSDOM}=require('jsdom');
const root=process.env.MPM_TEST_SOURCE||path.resolve(__dirname,'../../source');
const dom=new JSDOM('<div id="app"></div><dialog id="modal"></dialog><div id="toast"></div>',{url:'https://company.test/',runScripts:'outside-only'}),w=dom.window,c=dom.getInternalVMContext(),run=s=>vm.runInContext(s,c),$=s=>w.document.querySelector(s);w.TextEncoder=TextEncoder;w.TextDecoder=TextDecoder;w.Blob=Blob;w.DecompressionStream=DecompressionStream;w.scrollTo=()=>{};w.setInterval=()=>0;w.matchMedia=()=>({matches:false,addListener(){},addEventListener(){}});w.fetch=async()=>({ok:true,json:async()=>({authenticated:false,csrf:'csrf'})});w.HTMLDialogElement.prototype.showModal=function(){this.open=true};w.HTMLDialogElement.prototype.close=function(){this.open=false;this.dispatchEvent(new w.Event('close'));};
const scripts=[...fs.readFileSync(path.join(root,'wwwroot/index.html'),'utf8').matchAll(/<script src="([^"?]+)(?:\?[^"]*)?"/g)].map(m=>m[1]);for(const f of scripts)run(fs.readFileSync(path.join(root,'wwwroot',f),'utf8'));




setTimeout(async()=>{try{
run(`state.role='manager';cloud.active=true;cloud.viewer={isOwner:true,memberId:activeMembers()[0].id};let ownerEmployee=cloud.viewer.memberId;`);
assert.equal(run('actorId()'),run('ownerEmployee'));assert(run('quickWorkAllowed()'));run('quickWorkForm()');assert($('#editForm'));assert($('#modal').textContent.includes('Quick work'));
run(`cloud.viewer={isOwner:true,memberId:null};`);assert.equal(run('actorId()'),'workspace-owner');assert(!run('quickWorkAllowed()'));run('quickWorkForm()');assert($('#modal').textContent.includes('company email matches your sign-in email'));
run(`cloud.config={provider:'mssql',workspace:'owner-profile-test'};quickWorkForm();`);assert($('[data-owner-employee-profile]'));$('[data-owner-employee-profile]').click();assert($('#editForm'));assert($('#modal').textContent.includes('Choose your own employee profile'));
run(`let ownerLinkCall=null;cloud.error='';ensureSharedSaved=async()=>{};save=()=>{};flushShared=async()=>{};prepareModuleMasterSave=async()=>{};sqlRequest=async(path,method,body)=>{ownerLinkCall={path,body};return {memberId:body.memberId}};loadShared=async()=>{cloud.viewer.memberId=ownerEmployee};`);$('#editForm [name=memberId]').value=run('ownerEmployee');$('#editForm').dispatchEvent(new w.Event('submit',{bubbles:true,cancelable:true}));await new Promise(r=>setTimeout(r,40));assert.equal(run('ownerLinkCall.path'),'owner/employee-profile');assert.equal(run('ownerLinkCall.body.memberId'),run('ownerEmployee'));assert.equal(run('actorId()'),run('ownerEmployee'));assert(run('quickWorkAllowed()'));
run(`cloud.viewer={isOwner:false,memberId:ownerEmployee};state.role='consultant';state.consultant=ownerEmployee;let pm=person(ownerEmployee);pm.role='Project manager';data.rolePermissions['Project manager'].createOwnWork=true;data.rolePermissions['Project manager'].updateTasks=true;`);assert.equal(run('actorId()'),run('ownerEmployee'));assert(run('quickWorkAllowed()'));
console.log('PASS Project Manager and linked owner Quick work: server employee identity, visible form, unlinked owner guidance and normal employee role.');
}catch(e){console.error(e);process.exitCode=1;}finally{dom.window.close();}},50);
