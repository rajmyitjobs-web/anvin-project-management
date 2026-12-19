const fs=require('fs'),vm=require('vm'),assert=require('assert/strict'),path=require('path'),{JSDOM}=require('jsdom');
const root=process.env.MPM_TEST_SOURCE||path.resolve(__dirname,'../../source');
const dom=new JSDOM('<div id="app"></div><dialog id="modal"></dialog><div id="toast"></div>',{url:'https://company.test/',runScripts:'outside-only'}),w=dom.window,c=dom.getInternalVMContext(),run=s=>vm.runInContext(s,c),$=s=>w.document.querySelector(s);w.TextEncoder=TextEncoder;w.TextDecoder=TextDecoder;w.Blob=Blob;w.DecompressionStream=DecompressionStream;w.scrollTo=()=>{};w.setInterval=()=>0;w.matchMedia=()=>({matches:false,addListener(){},addEventListener(){}});w.fetch=async()=>({ok:true,json:async()=>({authenticated:false,csrf:'csrf'})});w.HTMLDialogElement.prototype.showModal=function(){this.open=true};w.HTMLDialogElement.prototype.close=function(){this.open=false;this.dispatchEvent(new w.Event('close'));};
const scripts=[...fs.readFileSync(path.join(root,'wwwroot/index.html'),'utf8').matchAll(/<script src="([^"?]+)(?:\?[^"]*)?"/g)].map(m=>m[1]);for(const f of scripts)run(fs.readFileSync(path.join(root,'wwwroot',f),'utf8'));





(async()=>{
 await new Promise(r=>setTimeout(r,20));
 run(`cloud.active=true;cloud.config={provider:'mssql',workspace:'record-test'};cloud.revision=10;cloud.error='';cloud.saving=false;cloud.recordVersions={'task:one':'original-one','task:two':'original-two'};data={projects:[],tasks:[{id:'one',followupNote:'before'},{id:'two',followupNote:'other team'}],meetings:[],activity:[],members:[]};cloud.base=JSON.parse(JSON.stringify(data));data.tasks[0].followupNote='Actuals saved';let commits132=[];cloudRpc=async(name,args)=>{commits132.push(args);return {revision:12,recordVersions:{'task:one':'updated-one'}}};`);
 await run('flushShared()');
 assert.equal(run('commits132[0].expectedRecordVersions["task:one"]'),'original-one');
 assert.equal(run('commits132[0].expectedRecordVersions["task:two"]'),undefined);
 assert.equal(run('cloud.recordVersions["task:one"]'),'updated-one');
 assert.equal(run('cloud.recordVersions["task:two"]'),'original-two');
 assert.equal(run('cloud.revision'),12);assert.equal(run('cloud.dirty'),false);
 run(`data.tasks[0].followupNote='Correction';data.activity.push({id:'new-a',text:'updated actuals'});`);
 await run('flushShared()');assert.equal(run('commits132[1].expectedRecordVersions["task:one"]'),'updated-one');assert.equal(run('commits132[1].expectedRecordVersions["activity:new-a"]'),'');
 run(`data.tasks[0].followupNote='Must retain this correction';cloudRpc=async()=>{throw Error('CONFLICT: this work record changed')};`);
 await run('flushShared()');assert(run('cloud.error').includes('this work record changed'));assert.equal(run('data.tasks[0].followupNote'),'Must retain this correction');assert(run("sessionStorage.getItem('implement.cloud.pending')").includes('Must retain this correction'));assert.equal(run('cloud.recordVersions["task:one"]'),'updated-one');
 run('sqlClearWorkspace()');assert.equal(run('cloud.recordVersions'),undefined);
 console.log('PASS record concurrency browser: touched-record versions, new record absence, response version refresh, other task versions retained, conflict values/backup retained and sign-out clears tokens.');dom.window.close();
})().catch(e=>{console.error(e);process.exitCode=1;dom.window.close()});
