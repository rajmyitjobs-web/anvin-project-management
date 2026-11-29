/* v62: timesheet access is independent of project visibility and report exports. */
Object.assign(permissionLabels,{viewOwnTimesheets:'View own timesheet',viewAllTimesheets:'View all employee timesheets (Project Manager / CTO / CEO only)',exportTimesheets:'Export timesheets to Excel'});
function timesheetAllRole(role){return ['Project manager','CTO','CEO'].includes(role);}
function timesheetDefault(role,key){return key==='viewAllTimesheets'?timesheetAllRole(role):true;}
function syncTimesheetPermissions(){for(const role of roleNames){data.rolePermissions[role]??={};for(const key of ['viewOwnTimesheets','viewAllTimesheets','exportTimesheets'])if(data.rolePermissions[role][key]===undefined)data.rolePermissions[role][key]=timesheetDefault(role,key);}}
const timesheetRoleSync=syncRoleMaster;syncRoleMaster=function(){timesheetRoleSync();syncTimesheetPermissions();};
for(const role of Object.keys(defaultPermissions))for(const key of ['viewOwnTimesheets','viewAllTimesheets','exportTimesheets'])defaultPermissions[role][key]=timesheetDefault(role,key);
function timesheetFlag(key){if(state.role==='manager')return true;if(person(actorId()).active===false||data.roleMaster?.find(r=>r.name===currentRole())?.active===false)return false;return data.rolePermissions[currentRole()]?.[key]??timesheetDefault(currentRole(),key);}
function timesheetAll(){return state.role==='manager'||timesheetAllRole(currentRole())&&timesheetFlag('viewAllTimesheets');}
function timesheetViewAllowed(){return timesheetAll()||timesheetFlag('viewOwnTimesheets');}
function timesheetExportAllowed(){return timesheetViewAllowed()&&timesheetFlag('exportTimesheets');}
employeeTimesheetRows=function(){if(!timesheetViewAllowed()||timesheetState.from>timesheetState.to)return [];let all=timesheetAll(),rows=new Map();
 // The server projection includes only the permitted timesheet scope, including executive-only projects.
 if(cloud.active&&cloud.config?.provider==='mssql')for(const r of data.employeeTimesheets||[])if(all||r.employee===actorId())rows.set(r.t.id+'|'+r.a.id,r);
 // Overlay current local allocations so saved corrections are visible immediately.
 for(const t of data.tasks)for(const a of t.allocations||[]){if(!all&&a.assignee!==actorId())continue;let key=t.id+'|'+a.id;rows.delete(key);if(actualHours(a)>0)rows.set(key,{t,a,p:project(t.project),date:a.actualWorkDate||a.date,employee:a.assignee,hours:actualHours(a),deduct:clientDeductibleHours(a)});}
 return [...rows.values()].filter(r=>(all||r.employee===actorId())&&r.date>=timesheetState.from&&r.date<=timesheetState.to&&(!all||timesheetState.employee==='all'||r.employee===timesheetState.employee)).sort((x,y)=>x.date.localeCompare(y.date)||x.employee.localeCompare(y.employee));};
async function exportEmployeeTimesheets(){if(!timesheetExportAllowed()){toast('Timesheet Excel export permission required.');return;}if(timesheetState.from>timesheetState.to){toast('From date must be on or before To date.');return;}try{let rows;if(cloud.active&&cloud.config?.provider==='mssql'){await ensureSharedSaved();let result=await sqlRequest('rpc/erp_timesheets','POST',{from:timesheetState.from,to:timesheetState.to,employee:timesheetAll()?timesheetState.employee:actorId(),export:true});rows=result.rows;}else rows=employeeTimesheetRows();downloadExcel('Employee-Timesheets-'+timesheetState.from+'-'+timesheetState.to,timesheetExcelSheets(rows));}catch(e){toast('Timesheet export failed: '+e.message);}}
const timesheetPermissionView=timesheetsView;timesheetsView=function(){return timesheetViewAllowed()?timesheetPermissionView():denied();};
const timesheetPermissionMatrix=permissionsView;permissionsView=function(){let html=timesheetPermissionMatrix();for(const [i,role] of roleNames.entries())if(!timesheetAllRole(role))html=html.replace(new RegExp('name="'+i+'_viewAllTimesheets"[^>]*'),m=>m.replace(' checked','')+' disabled title="All-timesheet access is reserved for Project Manager, CTO and CEO"');return html;};
