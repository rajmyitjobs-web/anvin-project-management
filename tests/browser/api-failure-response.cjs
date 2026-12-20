const fs=require('fs'),vm=require('vm'),assert=require('assert/strict'),path=require('path'),{JSDOM}=require('jsdom');
const root=process.env.MPM_TEST_SOURCE||path.resolve(__dirname,'../../source');
const dom=new JSDOM('<div id="app"></div><dialog id="modal"></dialog><div id="toast"></div>',{url:'https://company.test/',runScripts:'outside-only'}),w=dom.window,c=dom.getInternalVMContext(),run=s=>vm.runInContext(s,c),$=s=>w.document.querySelector(s);w.TextEncoder=TextEncoder;w.TextDecoder=TextDecoder;w.Blob=Blob;w.DecompressionStream=DecompressionStream;w.scrollTo=()=>{};w.setInterval=()=>0;w.matchMedia=()=>({matches:false,addListener(){},addEventListener(){}});w.fetch=async()=>({ok:true,json:async()=>({authenticated:false,csrf:'csrf'})});w.HTMLDialogElement.prototype.showModal=function(){this.open=true};w.HTMLDialogElement.prototype.close=function(){this.open=false;this.dispatchEvent(new w.Event('close'));};
const scripts=[...fs.readFileSync(path.join(root,'wwwroot/index.html'),'utf8').matchAll(/<script src="([^"?]+)(?:\?[^"]*)?"/g)].map(m=>m[1]);for(const f of scripts)run(fs.readFileSync(path.join(root,'wwwroot',f),'utf8'));





(async()=>{
 await new Promise(r=>setTimeout(r,20));let count=0;w.fetch=async()=>{count++;return {status:503,ok:false,json:async()=>{throw Error('private HTML server details')}}};
 let failure;try{await run("sqlRequest('rpc/erp_commit','POST',{changes:{records:[]}})");}catch(e){failure=e;}
 assert(failure);assert.equal(failure.status,503);assert.equal(failure.code,'UNREADABLE_API_RESPONSE');assert.equal(failure.requestPath,'rpc/erp_commit');assert(failure.message.includes('HTTP 503'));assert(!failure.message.includes('Hosting Bundle'));assert(!failure.message.includes('private HTML'));assert.equal(count,1);
 run("cloud.active=true;cloud.error='Temporary API error'");let pending;try{await run('prepareModuleMasterSave()');}catch(e){pending=e;}assert(pending.message.includes('Pending shared changes'));assert(!pending.message.includes('Module not saved'));
 w.fetch=async()=>({status:500,ok:false,json:async()=>({message:'Server error. Reference: test-ref'})});let jsonFailure;try{await run("sqlRequest('employee-calendar/change','POST',{})");}catch(e){jsonFailure=e;}assert.equal(jsonFailure.status,500);assert(jsonFailure.message.includes('test-ref'));
 console.log('PASS API response handling: unreadable HTTP status/code retained, no misleading Hosting Bundle diagnosis or raw HTML, no automatic write replay, shared-save context and JSON server reference.');dom.window.close();
})().catch(e=>{console.error(e);process.exitCode=1;dom.window.close()});
