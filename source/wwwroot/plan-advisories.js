/* Initial project-plan dates are advisory. This code never disables or intercepts Save. */
const planAdvisoryForms=new WeakMap();
function planAdvisoryFacts(form){
 if(!cloud.active||!form?.isConnected)return null;
 const value=name=>form.elements.namedItem(name)?.value||'';
 let date=value('date')||value('targetDate'),projectId=value('destinationProjectId')||value('projectId')||value('project')||form.dataset.advisoryProjectId;
 let employees=[...form.querySelectorAll('input[name="employees"]:checked,select[name="employee"],select[name="assignee"]')].map(el=>el.value).filter(Boolean);
 if(form.querySelector('#quickProject'))employees=[actorId()];
 if(!employees.length&&form.dataset.advisoryStaff){try{employees=JSON.parse(form.dataset.advisoryStaff);}catch{}}
 if(!projectId||!/^\d{4}-\d{2}-\d{2}$/.test(date)||!employees.length)return null;
 return {projectId,date,employees:[...new Set(employees)].sort(),exceptTaskId:value('taskId')||form.dataset.advisoryExceptTaskId||''};
}
function planAdvisoryDisplay(form,warnings){
 form.querySelector('[data-plan-advisory]')?.remove();if(!warnings?.length)return;
 let box=document.createElement('aside');box.dataset.planAdvisory='';box.className='plan-advisory field full';box.setAttribute('role','status');box.setAttribute('aria-live','polite');let title=document.createElement('strong');title.textContent='Unallocated project plan — advisory only';let list=document.createElement('ul');for(let warning of warnings.slice(0,8)){let item=document.createElement('li');item.textContent=warning.message;list.append(item);}let note=document.createElement('p');note.textContent='You may continue with this new activity. Initial plan dates do not reserve employee time; confirmed allocations, leave and other scheduling rules still apply.';box.append(title,list,note);let host=form.querySelector('.modalbody')||form;host.prepend(box);
}
function planAdvisoryQueue(form){
 if(!form?.isConnected)return;let state=planAdvisoryForms.get(form);if(!state){state={key:'',token:0,timer:null};planAdvisoryForms.set(form,state);}let facts=planAdvisoryFacts(form),key=JSON.stringify([sqlGeneration,cloud.config?.workspace,facts]);if(state.key===key)return;state.key=key;clearTimeout(state.timer);let token=++state.token;planAdvisoryDisplay(form,[]);if(!facts)return;
 state.timer=setTimeout(async()=>{if(!form.isConnected||state.token!==token)return;let generation=sqlGeneration,workspace=cloud.config?.workspace;try{let result=await sqlRequest('schedule/advisories','POST',facts);if(form.isConnected&&state.token===token&&generation===sqlGeneration&&workspace===cloud.config?.workspace)planAdvisoryDisplay(form,result.warnings);}catch{/* Advisory lookup failure must never prevent normal scheduling validation or saving. */}},250);
}
for(let event of ['input','change'])document.addEventListener(event,e=>{let form=e.target.closest?.('form');if(form)planAdvisoryQueue(form);});
new MutationObserver(records=>{let forms=new Set();for(let record of records)for(let node of record.addedNodes){if(node.nodeType!==1)continue;if(node.matches('form'))forms.add(node);for(let form of node.querySelectorAll('form'))forms.add(form);}for(let form of forms)planAdvisoryQueue(form);}).observe(document.getElementById('modal'),{subtree:true,childList:true});
const planAdvisoryAmcForm=amcScheduleEdit;
amcScheduleEdit=async function(id){let before=$('#amcScheduleForm');await planAdvisoryAmcForm(id);let form=$('#amcScheduleForm'),slot=amcScheduleState.report?.slots.find(s=>s.id===id);if(form&&form!==before&&slot){form.dataset.advisoryProjectId=slot.projectId;planAdvisoryQueue(form);}};
const planAdvisoryMoveForm=employeeCalendarDateForm;
employeeCalendarDateForm=function(id){let before=$('#ecMoveDateForm');planAdvisoryMoveForm(id);let form=$('#ecMoveDateForm'),entry=employeeCalendarEntry(id);if(form&&form!==before&&entry){form.dataset.advisoryProjectId=entry.projectId;form.dataset.advisoryStaff=JSON.stringify(entry.staff);form.dataset.advisoryExceptTaskId=entry.taskId||'';planAdvisoryQueue(form);}};
const planAdvisoryCalendarForm=employeeCalendarForm;
employeeCalendarForm=function(...args){planAdvisoryCalendarForm(...args);let form=$('#employeeCalendarForm'),entry=employeeCalendarEntry(args[0]);if(form){form.dataset.advisoryExceptTaskId=entry?.taskId||'';planAdvisoryQueue(form);}};
