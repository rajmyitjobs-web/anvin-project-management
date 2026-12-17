const fs=require('fs'),vm=require('vm'),assert=require('assert/strict'),path=require('path'),{JSDOM}=require('jsdom');
const root=process.env.MPM_TEST_SOURCE||path.resolve(__dirname,'../../source');
const dom=new JSDOM('<div id="app"></div><dialog id="modal"></dialog><div id="toast"></div>',{url:'https://company.test/',runScripts:'outside-only'}),w=dom.window,c=dom.getInternalVMContext(),run=s=>vm.runInContext(s,c),$=s=>w.document.querySelector(s);w.TextEncoder=TextEncoder;w.TextDecoder=TextDecoder;w.Blob=Blob;w.DecompressionStream=DecompressionStream;w.scrollTo=()=>{};w.setInterval=()=>0;w.matchMedia=()=>({matches:false,addListener(){},addEventListener(){}});w.fetch=async()=>({ok:true,json:async()=>({authenticated:false,csrf:'csrf'})});w.HTMLDialogElement.prototype.showModal=function(){this.open=true};w.HTMLDialogElement.prototype.close=function(){this.open=false;this.dispatchEvent(new w.Event('close'));};
const scripts=[...fs.readFileSync(path.join(root,'wwwroot/index.html'),'utf8').matchAll(/<script src="([^"?]+)(?:\?[^"]*)?"/g)].map(m=>m[1]);for(const f of scripts)run(fs.readFileSync(path.join(root,'wwwroot',f),'utf8'));



setTimeout(()=>{try{
for(const [value,expected]of [[0,'0.00'],[.5,'0.30'],[1.5,'1.30'],[.75,'0.45'],[.25,'0.15'],[.33,'0.20'],[24,'24.00'],[25.5,'25.30']])assert.equal(run(`formatHours(${value})`),expected);
for(const [value,expected]of [['0.30',.5],['1.30',1.5],['0.45',.75],['0.20',.33],['3',3],['24.00',24]])assert.equal(run(`parseHours('${value}')`),expected);
for(const value of ['0.60','1.99','1.5','-1.30','abc',''])assert(run(`Number.isNaN(parseHours('${value}'))`));
assert.equal(run("formatHours(parseHours('0.45')+parseHours('0.30'))"),'1.15');
run(`let durationRows=[.33,.33,.33].map((hours,i)=>({date:'2026-12-16',employee:members[0].id,t:{id:'duration'+i,title:'Support',typeId:'amc'},p:{code:'TEST',name:'Duration'},a:{id:'d'+i,chargeType:'Client',billableToClient:true,typeId:'amc'},hours,deduct:hours}));`);
assert.equal(run("formatHours(dailyTimesheetTotals(durationRows)[0].hours)"),'1.00');
assert.equal(run("timesheetExcelSheets(durationRows)[0].rows[1][8]"),'0.20');
assert.equal(run("timesheetExcelSheets(durationRows)[1].rows[1][2]"),'1.00');
assert.equal(run("formatHours(actualHours({actualHours:0.5}))"),'0.30');
assert.equal(run("formatHours(plannedHours({plannedHours:1.5}))"),'1.30');
run(`let durationBox=document.createElement('div');durationBox.innerHTML=hoursInput('duration',.5);document.body.append(durationBox);`);let input=$('[name="duration"]');assert.equal(input.value,'0.30');input.value='0.60';assert(!input.checkValidity());input.value='1.30';assert(input.checkValidity());
let xml=Buffer.from(run("excelWorkbook([{name:'ERP',rows:[['Hours'],[1.5],[.5]]}])")).toString('utf8');assert(xml.includes('Hours (H.MM)'));assert(xml.includes('1.30'));assert(xml.includes('0.30'));assert(xml.includes('t="inlineStr"'));
run(`let durationModel={p:{code:'TEST',name:'Duration',companyWiseProjectTrackingRequired:false},planned:1.5,actual:.5,client:.5,internal:0,nonbillable:0,unclassified:0,tasks:[],rows:[]};`);
assert.equal(run("monitoringSheets(durationModel)[0].rows[4][0]"),'1.30');assert.equal(run("monitoringSheets(durationModel)[0].rows[4][1]"),'0.30');
console.log('PASS H.MM: old decimals preserved, strict minutes input, carry totals, 20-minute legacy rounding, timesheet reconciliation and Excel text preservation.');
}catch(e){console.error(e);process.exitCode=1;}finally{dom.window.close();}},50);
