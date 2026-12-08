/* v63: group existing permission controls without changing role mappings or form keys. */
const permissionGroups=[
 {id:'visibility',title:'Visibility & dashboards',keys:['viewAllProjects','viewExecutiveDashboard']},
 {id:'masters',title:'Masters & setup',keys:['manageCustomers','manageModuleMaster','manageActivityMaster']},
 {id:'planning',title:'Projects & planning',keys:['createProjects','managePlans','manageModules','manageWeeklyPlans']},
 {id:'daily',title:'Daily work & actual updates',keys:['assignTasks','createOwnWork','updateTasks','rescheduleAllocations','correctActualTimes','manageClientHours']},
 {id:'timesheets',title:'Timesheets',keys:['viewOwnTimesheets','viewAllTimesheets','exportTimesheets']},
 {id:'calendar',title:'Meetings & calendar',keys:['scheduleMeetings']},
 {id:'approvals',title:'Change requests & approvals',keys:['createChangeRequests','reviewChangeRequestsPM','reviewChangeRequestsCTO','viewAllChangeRequests']},
 {id:'reports',title:'Reports & AMC monitoring',keys:['exportReports','viewAmcCompliance']},
 {id:'administration',title:'Users & administration',keys:['manageTeam']},
 {id:'deletion',title:'Delete records',keys:['deleteTasks','deleteProjects','deleteMeetings']}
];
const ungroupedPermissionsView=permissionsView;
permissionsView=function(){let html=ungroupedPermissionsView();if(state.role!=='manager')return html;let template=document.createElement('template');template.innerHTML=html;let form=template.content.querySelector('#permissionForm'),table=form?.querySelector('table');if(!table)return html;
 table.classList.add('permissiontable');let scroll=table.closest('.tablewrap');if(scroll){scroll.classList.add('permission-matrix-scroll');scroll.tabIndex=0;scroll.setAttribute('role','region');scroll.setAttribute('aria-label','Role permission matrix — scroll to review roles and permissions');}table.querySelectorAll('thead th').forEach(cell=>cell.scope='col');let originalRows=[...table.querySelectorAll('tbody tr')],byKey=new Map();for(const row of originalRows){let input=row.querySelector('input[name]'),key=input?.name.replace(/^\d+_/,'');if(!key)continue;byKey.set(key,row);row.dataset.permissionKey=key;row.cells[0]?.setAttribute('data-permission-name','');}
 table.querySelectorAll('tbody').forEach(b=>b.remove());let seen=new Set(),groups=[...permissionGroups],remaining=[...byKey.keys()].filter(k=>!groups.some(g=>g.keys.includes(k)));if(remaining.length)groups.push({id:'other',title:'Other permissions',keys:remaining});
 for(const group of groups){let rows=group.keys.filter(k=>byKey.has(k)&&!seen.has(k));if(!rows.length)continue;let body=document.createElement('tbody');body.dataset.permissionGroup=group.id;let header=document.createElement('tr');header.className='permission-group-heading';let cell=document.createElement('th');cell.colSpan=roleNames.length+1;cell.scope='rowgroup';let caption=document.createElement('span');caption.className='permission-group-caption';caption.textContent=group.title;cell.append(caption);cell.style.background='var(--bg, #eef2f8)';cell.style.textAlign='left';header.append(cell);body.append(header);for(const key of rows){body.append(byKey.get(key));seen.add(key);}table.append(body);}
 let note=document.createElement('div');note.className='notice';note.textContent='Permissions apply to everyone assigned to the selected role. For one consultant only, create a separate role with Consultant base scope and assign it in User master. Activity Master access does not require View all projects; it maintains the shared activity list.';form.before(note);
 return template.innerHTML;};
