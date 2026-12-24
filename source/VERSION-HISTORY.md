## v162.0.0 — 24 December 2026

The shared Daily Activity / My Tasks actual editor enables Actual activity performed for ordinary activities as well as General, and adds Actual work mode (Onsite/Offsite). Per-employee actual fields preserve the planned activity/mode and colleagues’ allocations. Users may return an ordinary entry to its planned activity; General still requires a concrete same-type performed activity. Existing employee/correction permissions, closure deadline, work-date restrictions and immutable history apply. Saved choices reload and are captured in actual history. Daily work/calendar show actual classification, reports and timesheets use the performed activity, and AMC actual totals/onsite credit follow actual mode while proposals/schedules retain planned mode. Old records fall back to their existing work mode. This retains the hours-only actual form; no actual start/end clock fields or database migration.

## v161.0.0 — 24 December 2026

AMC monitoring separates Contracts, Cycle fulfillment and Schedules into tabs. Contracts and cycles have top/bottom pagination (10, 20, 50 or All), project/customer search and a project selector. Total actual hours are next to the project, with all remaining figures available through expandable Details. The cycle table now pages through every returned period rather than hiding periods after the first 100. Schedule monitoring uses its existing full pagination. A compact responsive table, sticky headings and mobile cards reduce scrolling; alerts and counting guidance remain accessible below the active table. Calculations, hours storage, permissions, editing/scheduling actions and all-row Excel export are retained. No database migration.

## v160.0.0 — 24 December 2026

Copy for AMC renewal is available from Projects, project details and AMC project plans to users with create-project permission and source-project access, including closed sources. A prefilled new entry retains customer/contact, project management defaults, modules/teams, company/unit setup and AMC settings. Both project code and name must differ from the source, the code must be unique, and both AMC period dates must change. Modules, employees, cycle and visit settings can be amended. The server creates fresh project/contract/company/unit identities, resets go-live state, and records immutable renewal origin. No old work, actuals, calendar bookings, plan rows, cycle credits, closure state or reports are copied; the source is retained unchanged. Relevant source edits require a fresh copy review, unrelated workspace revisions do not block saving, and failed requests make no partial project. No database migration.

## v159.0.0 — 24 December 2026

Project managers can close implementation projects and AMC contracts with a required reason and completion review. Normal permitted new work, edits, cancellations and actual updates remain available for one Qatar calendar month after closing; after the deadline all project mutations are rejected by the server while reports/history remain available. Closure/reopening within the buffer is audited, relevant record changes require a fresh review, and stored actuals and AMC fulfillment are retained. Project lists show closure state/deadline and provide a closure filter. Expanded calendar activity lists grow naturally without a separate inner scrollbar, retaining the two-card default and Show less. The restored hours-only actual update form remains unchanged. No database migration.

## v158.0.0 — 23 December 2026

Evening review & push adds Select all for visible eligible activities, with partial-selection state and shared-visit deduplication. Calendar booking saves and availability checks include explicitly saved unpushed calendar plans, while unallocated baselines, client-confirmation-only proposals and unreviewed AMC plans remain advisory. New bookings suggest a common free interval for selected employees and the current duration within 08:30–18:00; manual time edits and existing bookings are retained unless Next available time is requested. Moves and leave postponement/cover selection also avoid explicitly booked tentative calendar slots. Push retains its final confirmed-booking check. The v156 hours-only actual update form remains restored; v157 actual-clock entry is not reintroduced. No database migration.

## v156.0.0 — 23 December 2026

Implementation project-plan Assigned People inputs display employee names when existing rows contain internal IDs. Employee selection inserts names instead of IDs and avoids duplicate selections. Name/email resolution still links the same employee records; duplicate names use company email when available. Template instructions now request names rather than IDs. No employee identities or stored assignments are rewritten. No database migration.

## v155.0.0 — 22 December 2026

Calendar activity cards show each employee’s saved actual hours and Not updated / In progress / Completed badges, with daily completed/pending counts. Client confirmation colours and independent two-card expansion remain. Shared-work colleagues retain independent status/percentage; the actual editor now saves the selected employee’s percentage and audit entry, with server permission/range/work-date checks. Legacy shared work with no individual percentage shows In progress without borrowing another employee’s/task percentage. Daily allocations grid adds allocated and actual from–to time columns using saved clock values; hours-only actuals show Time not recorded. No inferred times, data backfill or database migration.

## v154.0.0 — 22 December 2026

Daily team image adds Download Word report (.docx), using all accessible employees and saved daily allocations for the selected date, independent of pagination and compact calendar cards. The editable landscape report contains employee, project, full instructions/activity/module, time, planned hours in H.MM, status, leave and no-work rows, total planned employee hours and an excluded unpushed-plan notice. Table headers repeat over pages. Export permission and current signed-in report state are required. Existing PNG export remains. No database migration.

## v153.0.0 — 22 December 2026

New calendar plans save against current server state despite unrelated workspace revision changes. Existing save/postpone forms use an activity version based on the stored calendar item, linked task records and relevant AMC contract, protecting same-work edits while accepting unrelated changes. Save checks latest employee bookings and permits touching time boundaries. Background refresh invalidation no longer rejects these safe open forms. Leave previews, push and destructive action protections remain unchanged; permissions, leave/weekend rules and required fields still apply. No database migration.

## v152.0.0 — 22 December 2026

Employee calendar shows two time-ordered activities per employee/day, with Show more / Show less controls and a bounded scrollable expanded list. Expansion is independent for each cell and retained through view redraws; it resets on workspace logout. Calendar, review, exports and booking actions retain all records. Quick work entries are identified in the calendar, including pending and completed work and actual-date corrections, using the original allocation and existing visibility permissions. No database migration.

## v151.0.0 — 22 December 2026

AMC linking visit choices show visit number, due date, hours and allocated date/time without activity code or name. Mapping behavior is unchanged. No database migration.

## v150 — 22 December 2026

Map direct AMC daily allocations to a contract, cycle and visit from Allocated work or the shared activity-update window. Show visit due date, required hours, saved date/time and activity code/name. Preserve original employees, dates, activity, work mode, actual hours, billing and native visit references. Support audited correction and explicit removal, historical contract terms and source/visit concurrency checks. Recorded-work mapping requires a project manager or authorized delegate.

AMC Schedule shows mapped work and planned/actual employee hours separately, with links back to the original activity. Mapping is attribution only: it does not create another task/visit, change qualification or transfer AMC cycle credit. Existing onsite/offsite/travel, billing, cancellation and schedule-allocation rules remain unchanged. Enforce project/company scope, block new mappings to cancelled visits, retain older-client metadata and keep individual mapped actuals scoped to authorized readers. The v149 calendar date fix remains included. No database migration.

## v149 — 22 December 2026

Handle the Completion review date input by name as well as ID, matching the shared date-field helper. Previously a change to 21-Dec could leave the report request on 22-Dec. Share the selected date with Employee calendar, push review and dashboard drilldowns; extend the visible range when required and invalidate reads from the previous range. Preserve existing ranges when they already contain the selected date.

Explain that status filters can hide completed work and offer Clear filters / show all without changing the date. Browser regressions reproduce the old date request and verify previous-day allocated work, both tab directions, previous-workday navigation, desktop/mobile date inputs and no booking writes. Allocation records, hours, permissions and completion calculations are unchanged. No database migration.

## v148 — 22 December 2026

Add Daily completion review to the calendar and summary cards to manager dashboards. Track confirmed per-employee allocations, missing updates, incomplete work and actual hours separately. Count saved allocation actuals once across all projects; exclude plan tags, baseline proposals, legacy aggregate duplication and follow-up reservations. Project filters narrow activity detail while the daily hours target stays across all projects. Preserve employee ordering; exclude CTO/CEO from employee tracking.

Employees receive private daily-target cards and in-app notices after 17:00 Qatar time, plus previous-working-day review and manager-requested reminders. Approved leave, weekends and active public holidays are exempt from the 8-hour target. Manager reminders are audited, private and idempotent per employee/date. These are in-app reminders while connected or on next sign-in; no Teams/email integration or browser push service. Existing actual-update forms remain the update path, with no automatic completion or hours changes. Desktop/mobile filters, details, notification scope and stale-session guards are covered by domain/browser tests. No database migration.

## v147 — 22 December 2026

Daily work in a specific module can link to a shared General project-plan activity within the same project and company. Retain the source module, actuals and original activity; another specific module remains ineligible. Recognize existing Us implementation activity rows even when legacy tasks lack plan flags, while keeping headings, totals and Client dependencies out of link targets.

Identify each choice by Implementation ACTIVITY, surrounding phase, Activity code/name, plan module and dates. Show selected details and the saved plan activity alongside the link. Existing permissions, audit reasons, record concurrency and single-count actuals remain enforced. No database migration.

## v146 — 21 December 2026

Show saved Follow-up reminders in manager and employee calendars on their current meeting date. Include hours-only reservations that move during sick/annual leave, their instructions and duration, and a Review follow-up action opening the original activity. Follow-ups remain reminders and cannot be pushed as duplicate daily allocations. Preserve existing leave and overlap protection.

Keep parent next-session dates aligned when leave moves a reminder. The actual-update form prefers the saved reminder date, so already-postponed reminders with an older summary also display correctly. No database migration or replay of work.

## v145 — 21 December 2026

Link existing daily allocations to a plan activity in the same project/company/module with an audited reason. Preserve original actual activity, dates, hours, billing and timesheet records. Recorded work requires a manager or delegated manager. Show tagged work against the plan without duplicating project actuals or completing the baseline automatically.

Remove one pending employee from shared allocated work while preserving colleagues’ recorded work. Update the central calendar and booking, retain per-visit AMC cancellation behavior, and offer a prefilled replacement allocation with normal availability checks. Record-level version checks protect concurrent edits. No database migration.

## v144 — 21 December 2026

Open the selected daily allocation from Activity status & actual update and add daily work linked to the activity. Remove a selected pending employee from shared Daily Work, Calendar or AMC work with a reason. Keep other attendees, actual hours, billing and completed activity status. No database migration.

## v143 — 21 December 2026

Compact the employee-calendar heading, action buttons, tabs, filters, legend, pagination and activity cards. Keep every control and the complete instructions, activity, project, hours and status text. Expanded desktop layout fits the viewport and gives the matrix one scroll region while preserving sticky date/employee headers. Reduce day-column spacing so a week fits across more desktop screens; use two filter columns and larger touch controls on mobile. Keep white/yellow/green client states and red weekend marking.

Presentation CSS and release metadata only. Calendar load/save/push, allocation, permissions, date/availability rules, drag/drop, leave, holidays and image export logic are unchanged. No database migration.

## v142 — 20 December 2026

Invalidate calendar report requests started before a save or push. Forced refresh supersedes a pending read instead of being skipped, and Refresh remains available during loading. Only the newest matching workspace/date/filter request can update the report; older responses cannot replace saved work or clear a newer request’s loading state. Require report revisions to include the latest confirmed save/shared snapshot. Preserve session-switch isolation and existing activity/overlap rules.

Regression coverage reproduces one displayed item after three were pushed with the previous client, then verifies all three stay visible with the fix, including reversed responses, current push labels and calendar/review parity. Domain tests verify three separate allocations and each employee’s shared attendance survive a fresh report. No database migration or replay of existing allocations.

## v141 — 20 December 2026

Customers can select multiple industries using searchable checkboxes. Preserve existing single tags and retained inactive tags; prevent new assignments to inactive or unknown industries. Customer master and the project list filter by any selected customer industry, including Not tagged. Project industry display and save derive all tags from the customer. Customer spreadsheet imports accept semicolon-separated industry codes/names.

Industry/customer saves apply the confirmed shared snapshot before form completion, updating visible rows and the next save revision immediately. Ordinary polling remains deferred while editing, and stale workspace/session responses are rejected. Existing tags remain compatible; no database migration.

## v140 — 20 December 2026

Defer authentication bootstrap until all renderer/branding scripts are registered. During session verification and workspace loading, render a neutral startup view and suppress premature login calls, including late page renderers. Valid cookie sessions open the authenticated workspace directly without posting credentials. Anonymous sessions wait for the current server-selected login design before rendering sign-in, with bounded design-fetch fallback. Connection failures stay on a retry view rather than implying logout. Preserve forced password changes, cross-tab logout and stale-response protections. No database migration.

## v139 — 20 December 2026

My Tasks Update opens the existing shared Activity status & actual update form with the matching allocation selected from employee and date filters. Prefer pending work and the visible task date when there is one clear match; keep explicit selection when multiple allocations remain. Include year and time in allocation choices. Daily Activity, mobile, actual-hour saves and permissions continue through the same editor and save function. No data or database migration.

## v138 — 19 December 2026

Add Remove employee on shared allocated calendar activities, restricted to pending attendance and authorized allocation/rescheduling users. Require a reason, preserve colleagues and recorded actuals, update AMC per-visit roster without changing the contract, retain cancellation audit and clear the selected employee’s calendar/task booking. Allocate another activity opens the normal allocation form with employee, date, hours and start time prefilled.

Resolve move/delete actions from the same current calendar projection shown to the user, so deleted unallocated proposal metadata cannot shadow a later live allocation. Preserve revision, recorded-work and cancellation protections.

Unexpected API/account-store failures return sanitized JSON with a reference; SQL and bad-request statuses are preserved. Client non-JSON errors include HTTP status and retain entries without claiming the Hosting Bundle is missing or replaying writes. Pending shared-save errors are identified accurately. This improves failure handling and diagnostics; it does not establish the cause of a past unobserved Azure failure. No database migration.

## v137 — 19 December 2026

Add a dedicated Date column after Employee in the allocated-work grid, including Other pending work. Display day, month and two-digit year with an overdue label where applicable. Retain the detail date, refresh desktop/mobile assets and update the empty-state column span. No data or database migration.

## v136 — 19 December 2026

Unreviewed AMC contract visit proposals are shown only in AMC Schedule. They no longer appear in employee calendar, evening review or team images, and legacy unallocated AMC calendar drafts are hidden. Cached calendar pushes cannot allocate contract visit proposals: use AMC Schedule Review & allocate. Proposal reads create no work or time reservations. Explicit review rechecks current employee bookings, permitting other work first and rejecting confirmed overlaps in either direction. Existing allocated work, deliberate direct daily activities, cancellations and actuals remain intact. No database migration.

## v135.0.1 — 19 December 2026

Show the current allocation status on split central-booking cards as well as single-booking cards.

## v135 — 19 December 2026

All edits to pushed calendar entries immediately synchronize pending daily allocations through the existing locked, validated save operation. Public calendar reports use current linked allocations for both manager and employee, rather than differing legacy drafts. Independent changes to dates/times, instructions and activity status appear consistently; split bookings remain separate, partial cancellation keeps surviving colleagues, and authorized former employees can see cancelled bookings within their project scope. Unpushed plans remain unallocated; recorded work, cancellation history, access checks and actual-date corrections remain protected. No database migration.

## v134 — 19 December 2026

Employee calendar cards, review rows, daily team images and linked calendar events follow the saved actual work date when it differs from the allocation date. Existing corrections are reflected on read without a data migration. Corrected cards retain links to the actual editor and cannot be repushed; repeated corrections remove prior-date cards, and shared colleagues retain their own dates. Original planned allocation dates and AMC contract credit remain intact. No database migration.

## v133 — 19 December 2026

Display allocation dates with day, month and two-digit year in the daily workspace compact grid, including Other pending work, expanded Details and deletion review. Refresh desktop/mobile assets. No data changes or database migration.

## v132 — 19 December 2026

Shared activity actual/status saves now supply server-issued record versions. When another team has advanced the workspace revision, record-only commits compare every touched task, meeting and activity with the latest locked snapshot and apply the existing authorization and validation rules. Unrelated records remain untouched; a changed/deleted record or colliding creation still rejects the whole transaction. Old clients without versions and stale member/master/project changes retain conservative reload protection. Failed saves keep form values and the unsaved backup; logout clears versions. No database migration.

## v131 — 19 December 2026

AMC preview returns a visit version based on the current project setup, linked visit tasks and cancellation state. Save and cancellation compare this version against the latest locked workspace snapshot, allowing unrelated project changes without forcing refresh. Same-visit changes still require review, and permissions, employee availability, leave, weekends, activity rules and actual/billing protections are checked against current data. Older clients and internal operations retain revision-based checks. No database migration.

## v130 — 19 December 2026

Show nonblocking advisories when a selected employee/date has an initial project-plan activity that has not been allocated. Daily allocations, Quick work, AMC visits and employee-calendar forms/date moves display the warning without disabling Save, requiring acknowledgment or waiting for the lookup. Failed advisory lookups do not block scheduling. Calendar availability remains available for unallocated plans and identifies the plan warning.

Warnings respect employee/project access, hide details of unreadable plans, follow saved unpushed date/employee changes, skip cancelled/completed/allocated proposals and account for partial team allocation. Read-only authenticated/CSRF-protected advisory queries do not create allocations or change baselines. Confirmed allocation conflicts, leave, weekends and existing scheduling permissions remain enforced. No database migration.

## v129 — 19 December 2026

Implement three login layouts: Minimal workspace (Option 3), Unified split (Option 1) and Immersive brand (Option 2). Start with Option 3 during the Qatar week beginning 13 December 2026, then switch to Option 1 on 20 December, Option 2 on 27 December and repeat 3/1/2 continuously. The server determines the active layout using Sunday midnight in Qatar (UTC+3); no device-time-zone or ISO year/week reset dependence. An anonymous no-store endpoint provides the design and next change time without database access. Open/returning login pages refresh the schedule and update styling without replacing fields, losing entered credentials or changing authentication.

Use connected-card, navy/teal brand and minimal white treatments with left artwork/right sign-in and a full-width Sign in action; stack on mobile. Replace prominent upload buttons with a discreet Branding settings chooser that keeps Rajesh-only sign-in and asset permissions. Existing company logo/picture assets and account protections are retained. No database migration or external scheduling service.

## v128 — 19 December 2026

Enlarge login artwork to fill an 8:9 portrait frame with left-aligned cover positioning, removing the padded letterbox area around the uploaded design. The current illustration’s logos and caption remain in its left content area while the mostly empty right area is cropped by the display. Move the upload button into a separate footer below the image so it cannot cover the caption. Balance the page width/gap with the right-side sign-in card; retain the stacked mobile layout. Editor guidance explains portrait sizing and display cropping. No stored image changes, permissions changes or database migration.

## v127 — 19 December 2026

Move Project Tracker and Delivery operations into the workspace block below the main sidebar logo area. Display the uploaded company logo above, using the current workspace’s shared logo. Preserve image proportions with a neutral background across themes; show a Company logo placeholder if none is uploaded. Tighten login-logo spacing and remove SQL Server from the Project Tracker sign-in label. Place the sign-in form on the right of a responsive layout, with a separate full team photo/login-picture area on the left (below the form on small screens). Rajesh can independently upload/replace/remove the picture through the same protected branding flow. Convert it to bounded JPEG, preserve the company logo and account binding, and display the full image without cropping. Existing login-logo upload and Rajesh-only permissions remain unchanged. No data or database changes.

## v126 — 19 December 2026

Rename the visible application to Project Tracker across desktop/mobile headers, sign-in, page titles, install labels, current report/message branding and offline fallback. Preserve existing account cookies, technical identifiers and calendar event UIDs.

Login offers Upload company logo, followed by the normal company sign-in. Only Rajesh Viswanathan’s existing employee-linked account can initially manage the logo; the first successful change pins its immutable login ID. All other roles, including unrelated owners, cannot upload/replace/remove it. Logos are resized to PNG, structurally checked and limited to 512 KB/2048 pixels, persisted in protected workspace settings, and served publicly as image/png with nosniff/no-store. Shared settings saves cannot override the logo or account binding. Conflicts retain upload edits. No database migration.

Company pages require authenticated identity. Startup and late renders retain sign-in rather than exposing demo profiles; header/sidebar bind to the authenticated employee (including Kareem’s remembered-session reload), demo switching is blocked, and missing profiles require login mapping correction instead of falling back to another employee.

## v125 — 17 December 2026

My tasks list and cards show project name first, instructions second and activity third, matching allocated work. Instructions use visible allocations within employee/date filters, deduplicate repeated text, retain line breaks and escape HTML. Task-level instructions provide the legacy fallback. Project detail tables retain their existing layout. No data or database changes.

## v124 — 17 December 2026

Allocated work rows show project name first, instructions second and activity third. Instructions are visible without expanding Details and preserve line breaks; company/module and dates remain below the activity. The same layout applies to other pending work and responsive screens. Allocation actions, filters, sorting and pagination remain unchanged. No data or database changes.

## v123 — 17 December 2026

Calendar weekend headers and cells show red. New or moved calendar plans, AMC visits, daily allocations and meetings cannot reserve Fridays or second/fourth Saturdays. Weekend cells omit Plan activity and reject drops; date forms explain the rule. First/third/fifth Saturdays remain working days. Existing records, actual updates, leave marking and cancellation remain available. Baseline date ranges are preserved; actual allocation must use a working day. No database migration or automatic weekend backfill.

## v122 — 17 December 2026

Company weekends are every Friday and the second/fourth Saturdays of each month. First/third/fifth Saturdays are working days. Employee calendar headers/cells and team images identify weekends and public holidays. AMC suggestions and leave-driven date searches skip these days. New implementation templates default to Company calendar; existing custom working weeks and baselines remain unchanged.

Add Working calendar under Masters & Setup and Public holidays from Employee calendar. Managers with all-project visibility, allocation and rescheduling rights can mark 1–31 holiday dates, review pending-work moves and confirm an atomic save. Shared visits move together to the next mutually available working day; tasks/calendar allocations retain their IDs, employees, activities, times and instructions. Other leave, public holidays and booked slots are skipped. Recorded/shared recorded work and historical meetings remain unchanged. AMC visits may move across cycles within their contract while preserving the original visit obligation; contract bounds remain enforced. Generic meeting/follow-up dates are synchronized. Deactivation does not restore old schedule dates.

Holiday changes use existing settings JSON, authenticated CSRF-protected endpoints, revision checks, reviewed-plan fingerprints and audit records. No database migration or silent weekend backfill.

## v121.0.1 — 17 December 2026

Set project industry field attributes through the DOM so existing field values are preserved exactly while making the field read-only. Add a regression check for legacy industry names containing the word required. No data or schema changes.

## v121 — 17 December 2026

Project Master industry loads from the selected Customer master industry tag and is read-only. Changing customers updates the field immediately; clearing or selecting an untagged customer clears the prior customer’s industry. Project details/search use the current customer industry. Server-side project saves and imports derive the industry name and ID from the customer, including retained inactive tags and 100-character names, so manual input cannot override the source. Existing legacy text is retained only for an existing project whose unchanged customer remains untagged. No background rewrite or database migration.

## v120 — 17 December 2026

Add Masters & Setup > Industry master with unique codes/names, status and customer reference counts. Customer master includes an optional searchable industry selector and industry column. Inactive industries retain existing customer links and cannot be newly assigned; industries are deactivated rather than deleted. Customer import templates include an optional Industry column and active industry reference sheet, while existing templates remain valid. Maintenance uses Customer master permission, server-side catalog/assignment validation and existing revision-checked saves. Catalogs live in existing workspace settings; tags use stable industry IDs in customer JSON. Older customer/settings saves preserve omitted tags/catalogs. No mandatory backfill or database migration.

## v119 — 17 December 2026

Daily timesheets shows Activity code and Activity name in separate grid columns, matching the existing Excel export. Recorded hours, activity mapping and export data remain unchanged. No database migration.

## v118 — 17 December 2026

Workspace owners can link their own active employee profile from Quick work access, preserving administrator privileges. Existing explicit account links are respected; an exact unique company-email match can also resolve the owner profile. Duplicate, missing and inactive matches fail closed. Client/server identity now agrees for Quick work, actual updates and timesheets. Linking is authenticated, owner-only, revision checked, transactional and audited; it stores an owner-specific link in existing workspace settings, allowing a separate employee login to coexist. Project Manager employee logins retain normal self-work permissions. No database migration or automatic permission grants.

## v117 — 17 December 2026

Show durations as H.MM (hours.minutes): 0.30 = 30 minutes, 1.30 = 90 minutes. Daily allocation, actual updates, follow-up and AMC contract/credit inputs parse minutes strictly; time-derived fields, desktop/mobile calendars, grids, dashboards, PSR, reports and timesheet exports use the same formatter. ERP Excel hour cells are text with H.MM headings so trailing minutes are retained. Totals use recorded whole minutes, including legacy 0.33-hour entries. Existing stored/API decimal hours remain compatible and are converted when read; no destructive rewrite or database migration. Day/session budgets and legacy upload-template schemas keep their units.

## v116 — 16 December 2026

Quick work requires start/finish times and derives hours, so travel and repeated activities on the same project/day reserve only their selected slot. Completed work retains actual start/finish times. Real overlaps remain blocked. Add Daily Work > Quick work for me for Lead/Consultant discovery and show the mobile entry with existing access feedback. No role permissions are granted automatically. No database migration.

## v115 — 16 December 2026

Calendar and evening review use the same calendar-window snapshot and filters. Review filters that snapshot to its chosen day instead of regenerating AMC proposals for a one-day window. AMC requirements without a valid proposed date/time remain on AMC Schedule rather than becoming fallback due-date calendar cards. No database migration.

## v114 — 16 December 2026

AMC Schedule adds Allocation status: All, Allocated, Not allocated and Cancelled. Status combines with project/date/employee filters, applies before the server row limit and client pagination, resets pagination and is preserved by Back navigation. Not allocated shows proposals; cancelled visits remain separate. No database migration.

## v113 — 16 December 2026

Keep Quick work for me visible on desktop dashboards and Daily allocations. Authorized users open the existing self-work form; accounts missing self-work permission, status-update permission or an active employee profile receive specific access guidance instead of a silently hidden button. No permissions are granted automatically. No database migration.

## v112 — 16 December 2026

Restore Quick work for me in the desktop Daily allocations layout and add a My dashboard shortcut. Existing self-work, update-status and active-profile permission checks apply; assigning work to other people is not required. No database migration.

## v111 — 16 December 2026

Employee calendar defaults to today in Qatar time. Evening review applies the review date, project, employee and name search, with enabled filter controls and visible-selection push. Daily team image retains the full-team view. No database migration.

## v110 — 16 December 2026

Calendar activity cards show instructions directly, preserving line breaks and wrapping long text. General activities already displaying their instructions avoid duplicate text. Saved daily booking cards receive their own saved instructions. No database migration.

## v109 — 16 December 2026

Calendar review shows availability for active employees at the chosen date/time, including booking and leave conflicts. Saving an employee replacement immediately updates existing linked tasks, allocations, AMC visit roster and calendar bookings with stable IDs. AMC replacements can use available active staff beyond contract defaults; shared colleagues retain their IDs, contract defaults stay intact and actuals remain protected. Draft plans still require explicit daily-work push. No database migration.

## v108 — 15 December 2026

Fix annual-leave AMC automatic adjustment when leave spans multiple cycles. Leave-driven moves and secondary cover can use later available dates within the same contract, retaining original obligations and stable allocation IDs. Manager preview remains required; recorded work, contract end, availability and normal adjacent-cycle credit controls remain protected. No database migration.

## v107 — 15 December 2026

AMC leave review can assign available secondary project staff or move single-person visits into an adjacent contract cycle. Shared visits withdraw only the absent employee. Managers can assign completed onsite visit/hour credits to the original, previous or next cycle with a reason, capacity checks and audit history. Physical actuals, additional work and employee timesheets retain their original work dates. No database migration.

## v106 — 14 December 2026

Add Annual Leave / Sick Leave in Employee calendar with date ranges, read-only preview and atomic revision-checked confirmation. Leave cells/review/team images display only leave type. Shared visits remove only the absent employee, preserving colleagues’ allocation IDs, times and actuals; use per-visit AMC roster adjustment while keeping contract/future requirements. Move single-person work and meetings after the leave range, skipping Friday/Saturday, other leave and confirmed conflicts. Keep moved allocation IDs, planned data and actual history. Guard actuals, AMC cycle boundaries, scope and protected leave records; remove leave without automatically restoring schedules. Date-only drag and a Move date form preserve activity/staff/times/instructions without activity revalidation or a mandatory reason. No schema migration. Prepared, not deployed.

## v105 — 14 December 2026

Treat the existing exact General activity (not the General module) as flexible planning across project types. Require instructions for new/changed General plans and allocations, render instructions as calendar activity text, and require an active non-General activity of the saved type when reporting/correcting actuals. Store performed activity on each employee allocation and append to its actual history; preserve task/plan identity, shared attendees and other employees’ work. Timesheets and work reports use performed activity names. Retain unchanged legacy actuals. Apply server-side guards, UI required fields and import validation. No schema migration. Prepared, not deployed.

## v104 — 14 December 2026

Use requested Employee calendar order: Rajesh, Manoj, Kareem, Faheem, Ayoob, Akshay, Shessy, Joshuva, Athira, Eric, Hasif, Mazher; preserve full names and recognize Joshua spelling. Other employees follow alphabetically. Exclude CTO/CEO by role key, label or code in the calendar employee list, filter, review, allocation choices and daily image. Preserve existing bookings/attendees, actuals, authorization and all-employee conflict validation. No migration. Prepared, not deployed.

## v103 — 14 December 2026

Add On call to project stages for existing and new workspaces without changing custom/deactivated types. Configure customer, modules and teams without project dates, implementation budget or AMC contract fields. Creation/import generates no activities or calendar visits. Reuse direct-work views with module details, optional later daily activity and no baseline plan/import; keep historical work and configuration intact. Include stage in filters/import references and classify monitoring/mobile as direct work. Blank project dates display as absent. No database migration. Prepared, not deployed.

## v102 — 14 December 2026

Enable project changes in calendar review with destination-dependent company/module/activity choices and required reason. Pending bookings are replaced atomically through existing validators; failed changes preserve original work. Add reasoned deletion through existing daily/AMC cancellation workflows, suppress removed proposals without deleting baselines or contracts. Show project names on calendar cards. Drag to another employee/date to review and save a reasoned move; shared attendee selection, actuals, client reconfirmation and overlap checks remain enforced. No database migration. Prepared, not deployed.

## v101 — 13 December 2026

Add Expand page / Restore view to Employee calendar without reloading or changing filters or transactions. Escape restores the page when no dialog is open; navigation and logout clean up expansion. No database migration.

## v100 — 10 December 2026

Integrate Employee calendar across desktop/mobile. Client confirmation defaults white with manual yellow/green status, separate from allocation. Review all employees for a date and push missing/changed work through existing daily/AMC validators with stable links and allocation IDs; skip unchanged bookings. Support reasoned postponement, protected actuals/cancellations, stale-draft detection/adopt and transactional final-state overlap checks. Share a dated PNG of saved daily bookings for all accessible staff. Reuse existing project JSON/tables and permissions; optional read-only SQL view, no mandatory migration, no outbound messages or hosting/pipeline changes. Prepared, not deployed.

## v99 — 9 December 2026

Separate project-plan baselines from confirmed daily allocation. Imports/manual plans/templates remain unallocated until employee/date/start time are reviewed using Allocate work. Preserve baseline effort, actuals, billing and changed schedules; retain untouched generated legacy rows as protected proposals. Shared transactional schedule checks reject overlapping confirmed work across AMC/direct/project-plan allocations with employee, project, work, date and Qatar time details. Pending plans do not appear as employee tasks or calendar bookings. Optional read-only SQL reporting view; no mandatory schema migration. Prepared, not deployed.

## v98 — 9 December 2026

Display AMC dates with a two-digit year on both range endpoints across monitoring, Plan vs Actual, contract periods, schedule grids and review/reschedule/cancellation dialogs. Input values, stored dates and calculations are unchanged. No SQL migration.

## v97 — 9 December 2026

Allow the exact planned-finish due alias on older AMC schedule tasks during authorized outcome updates. Persist and synchronize due on new/rescheduled AMC tasks. Keep planned dates, assignments and other planning fields protected; retain existing allocation/actual validations. Regression covers assigned consultant saves and denial of changed due/planned dates. No SQL migration.

## v96 — 9 December 2026

Complete the additional-work display on AMC Plan vs Actual: separate additional onsite visits, onsite hours, offsite hours and total actual hours in the cycle grid/export, with top cards for additional work. Compute all recorded onsite session hours plus offsite employee hours through actual dates/current contract once, including both scheduled and direct entries; do not add descriptive additional onsite a second time. Monitoring/Excel expose the same totals. Retain contract-credit/qualifying-visit/gap rules, actuals, timesheets and deductions. No SQL migration. Review only, not deployed.

## v95 — 8 December 2026

AMC Schedule Cancel schedule requires remarks and retains Cancelled status, date/time/staff and actor/time from immutable cancellation audit. Offer cancellation in Reschedule; preserve whole-visit cleanup/protected actuals and require explicit reallocation/reason. Historical cancellations are recognized. Additional direct actual work appears at project/cycle level and Excel: onsite visits/session hours (deduplicated team sessions using longest attendee), offsite employee hours only. Exclude linked contract slots, zero/future/out-of-contract records from additional figures. Preserve existing contract-credit and timesheet/deduction calculations; additional onsite is descriptive, not additive to existing credited hours. No SQL migration. Review only, not deployed.

## v94 — 8 December 2026

Fix permission saves failing after unrelated workspace changes. Publish a canonical role/permission fingerprint through snapshot/settings reads and bind it to the displayed matrix. The owner-only transactional save validates that scope instead of the global revision for updated clients; legacy revision requests stay strict. Real permission/catalog changes conflict safely with edits retained; no blind retry or overwriting newer settings. Reload stays settings-only. Preserve audit, CSRF, reserved timesheet bounds and unrelated pending work. No SQL migration. Review only, not deployed.

## v93 — 8 December 2026

Add searchable Allocated to filter to task operations and scheduled/actual hour columns/cards. Scope employee choices, task matching, displayed employees, dates and totals to authorized allocations. Scheduled hours use allocation date, actuals use recorded work date; legacy sessions count only without daily rows to avoid double counting. No scheduled row shows —. Date reset retains selected employee; sign-in/logout reset clears it, Back retains it. Preserve cancelled-work suppression and project-detail table structure. No database changes. Review only, not deployed.

## v92 — 8 December 2026

Freeze permission names on the left and role headers at the top inside one bounded two-axis matrix scroll area. Keep corner header above both layers, opaque backgrounds, readable group captions, narrow-screen column sizes and keyboard focus. Preserve all role/permission controls, names, keys, mappings and save behavior. No database changes. Review only, not deployed.

## v91 — 8 December 2026

Enhance project module/team setup using existing modules and moduleTeams mappings. Consolidate create-form module selection into selected rows; Add modules reveals available catalog modules. Required single module lead, searchable additional-member checkboxes, selected tags/removal, retained inactive assignments and live summary. Show module lead/team avatar/status previews in detail. Mobile editor uses cards. Preserve company overrides, transaction mappings and server ownership/configuration validation. No SQL migration. Review only, not deployed.

## v90 — 7 December 2026

Retained project-plan activities no longer regenerate cancelled employee work through primary-assignee fallback. Record immutable allocation cancellation metadata, enforce it in server contribution/scope/update validation and client work lists/dashboard, reject stale allocation IDs, retain active peers and permit explicit new allocations. Recover proven v88/v86 deletions from existing immutable audit before-images; reserve cancellation audit actions to server APIs. No inferred cancellation of ordinary empty plans, no removal of baseline/actuals. Shared calendar remains derived from live allocations. Includes v89 pagination; cumulative review from deployed v88, not deployed. No SQL migration.

## v89 — 7 December 2026

Add 15/20/50/All pagination to filtered AMC Schedule visits with top and bottom controls. Keep actions visible during horizontal scrolling and return paging to the grid. Filter/page-size changes reset to page one, report shrink clamps the page, refresh retains page, Back restores presentation state. Compact monitoring preview stays capped at 12. No schedule mutations or database changes. Review only, not deployed.

## v88 — 7 December 2026

Simplify Daily allocations to a compact responsive five-column list with date-first filters, newest/project/employee sorting before pagination, 15/20/50/All rows and expandable secondary sections. Preserve shared create/edit/actual/report flows. Add authenticated scoped allocation cancellation with mandatory reason and confirmation, actual/status/billing guards, revision checks, retained baseline/audit and calendar cleanup. AMC cancellation reuses the existing all-attendee operation and warning. No migration; review only, not deployed.

## v87 — 7 December 2026

Hide Weekly Site Visit Plan navigation and AMC Open weekly visits shortcut, including mobile Visits tab/page. Old desktop routes fall back to Daily allocations; mobile routes fall back to Daily activity. Back history skips hidden pages. Existing saved allocations, calendar events, AMC Schedule, permissions and server APIs remain intact. No database migration. Review only, not deployed.

## v86 — 6 December 2026

AMC Schedule filters allocated/proposed employees with substring-search selection. Cancel an entire saved visit before any activity/actual/billing update; remove linked allocations/weekly/calendar events, preserve unrelated records, contract requirements and audit before-images. Recheck scope, planning/allocation/reschedule permissions, revision, contract and reason on the server. Includes v85 PSR/Back work; cumulative review from v84, not deployed. No SQL migration.

## v85 — 6 December 2026

PSR explicitly shows Project Master implementation days, budget hours, used/remaining days and consumption percentage in report/print/export. Preserve cumulative client-deducted actuals and separate current activity completion. Add desktop/mobile Back buttons with page/project/filter history, home fallback, modal close/discard guards and logout cleanup. Never snapshot records or authorization. No SQL migration.

## v84 — 6 December 2026

Implementation days is required only for New Implementation in Project Master and Project Master Excel imports. Warranty optional; AMC/Office retain stored values while the field is hidden. Show conditional asterisk and top validation. Preserve unrelated legacy transactions when the old budget is unset; require it when creating/converting/editing implementation master details. Cumulative review update from v82; supersedes v83. No SQL migration.

## v83 — 6 December 2026

Add optional Implementation days to Project Master create/edit for New Implementation and Warranty. Reuse clientMandays so existing budget/PSR reporting stays consistent; 1 day = 8 hours. Preserve AMC/Office values when hidden, permit clearing, validate new values 0–100000 with two decimals, and preserve unchanged legacy budgets. No SQL migration.

## v82 — 6 December 2026

Add Project Coordinator (PCOORD), based on Project lead, for all-project data entry/planning/allocation and reporting. Allow project/customer/activity/module maintenance, weekly/AMC plans, meeting entry, actual entry/corrections and CR initiation/oversight. Deny default user administration, deletion, billing decisions, PM/CTO reviews and all-employee timesheets. Idempotent seeding preserves existing custom roles, owner permission edits/deactivation and retired keys; avoid code collisions. No SQL migration.

## v81 — 6 December 2026

Record listings default to newest creation first and offer alphabetical A–Z/Z–A per page. Project sorting occurs before pagination; edits preserve creation dates. Store server-controlled creation dates in existing record/catalog JSON, including nested allocations/companies. Historical rows without dates retain relative order. Preserve permissions, data array order, calendar/phase/matrix/report structures. No SQL schema migration.

## v80 — 5 December 2026

Hide the separate AMC contract periods grid on Project Master. Retain Edit project, AMC contract editing, stored dates/history and schedules. Presentation-only change; no SQL migration.

## v79 — 5 December 2026

Add substring search to native single-select dropdowns across forms, filters and import previews. Search labels, codes/values and option groups; select explicitly, with keyboard navigation and mobile popup support. Preserve native values, change handlers, disabled options and required validation. Existing customer search remains in place; list boxes/multi-selects remain native. No SQL migration.

## v78 — 5 December 2026

New Implementation template is header-only: Implementation ACTIVITY, Activity, Responsible, Planned Consumption days/sessions, Planned start/Finish, Assigned People; Company only for company-tracked projects. PLAN START removed from new downloads. Explicit dates define the working-date window; half-day sessions spread within it for every selected employee. Preserve legacy offset templates, stored plans, permissions, atomic validation and existing daily/weekly links. No SQL migration.

## v77 — 5 December 2026

All implementations: 15 rows by default, editable 1–1000 rows per page or All, Previous/Next and row totals above/below the grid. Filter application resets to page one; changed record counts clamp page. Move authorized Edit/Monitor controls beside each project name to avoid horizontal scrolling for these actions. Preserve metrics, access and other actions. No SQL migration.

## v76 — 5 December 2026

Project Master: All implementations before AMC contract periods. Add project/customer search, stage, project in charge and date range filters, explicit stage column, dated staff planned/actual days and AMC required/actual visits/hours. Office metrics blank. Read-only presentation; preserve authorization and transaction data. No SQL migration.

## v75 — 5 December 2026

Keep mandatory asterisks on the same line as field label text, including flex-column form labels and upload fields. Preserve conditional markers and existing validation. Cumulative review update from v73, superseding v74. No SQL migration.

## v74 — 3 December 2026

Shared form validation: required asterisks, linked top error summaries, inline field highlights and retained entries. Include conditional fields and Excel previews. Wait for shared save confirmation; rejected transactions retain edits and safely restore records for corrected retry. Unknown save outcomes require backup/reload before retry. No SQL schema migration.

## v73 — 3 December 2026

Move AMC project to the first filter row, above Schedule from/to. Position-only UI change; scheduling and date-policy behavior retained from v72. Cumulative review package for installed v71 or local v72.

## v72 — 3 December 2026

Selecting an AMC project loads its start/end dates into the editable schedule range, including multi-year contracts. Add owner-only Work date settings in User Master: Allow backdated work allocations and activity updates. Disabled by default; enabled dates pass existing permissions/cycle/conflict validation. Preserve stored history and block future actual work. Client forms/import previews and server saves enforce policy; independent configuration save retains pending work. No schema migration.

## v71 — 3 December 2026

Default sign-in landing is the individual/team dashboard. Default work tracker shows today’s allocations and earlier pending items, with labeled red overdue alerts. My tasks defaults to pending as of today. Both pages have date ranges and reset actions; future/completed work remains available through filters. Preserve own/team authorization, task links, background navigation, actual editing and logout reset. No schema migration.

## v70 — 2 December 2026

Hide customer result list after selection and initially on project edit. Show the selected customer once in the search field; click/focus or Arrow Down reopens results. Outside click/Escape closes results without changing customer ID. Retain required ID selection and accessible validation. Includes previous review updates; production base v66. No schema migration.

## v69 — 2 December 2026

Project Master create/edit forms support case-insensitive customer name/code substring search with explicit customer ID selection. Inactive current mappings remain editable, other inactive customers excluded. Existing saving and SQL schema unchanged. Includes v67/v68 AMC Schedule review updates; production base v66.

## v68 — 2 December 2026

Move AMC suggestion preparation exclusively to the AMC Schedule page. Remove AMC worksheet check and Add missing AMC suggestions from the normal weekly visit worksheet; retain ordinary manual planning and saved allocations. Supersedes v67 review; installed base remains v66. No schema migration.

## v67 — 2 December 2026

Separate AMC Schedule page on desktop/mobile with contract-derived proposals, full-workspace conflict checks, AMC employee selection, explicit daily/weekly/calendar push and audited date/time/employee rescheduling. Monitoring shows AMC Schedule before cycle fulfillment. Recorded work and existing transaction IDs are preserved. No SQL schema migration.

## v66 — 1 December 2026

Deterministic legacy role code/label repair preserves permanent keys and assigned access. Owner-only permission endpoint avoids unrelated workspace validation. Reviewed Team Lead to Lead replacement migrates members, retains history and disabled access, audits changes and prevents role recreation. No schema migration.

## v49 — 24 November 2026

Word CR format: Client, Date, Project, Requested by and CR number; module/form changes and remarks. Imports and mapped edits produce synchronized Word versions while retaining originals. Side-by-side preview, customer/project number validation, stable form IDs, amendment responses and previous-comment acknowledgment in sequential PM/CTO approvals. Existing v35 CR tables and v48 login security retained. Added Word, workflow and UI tests.

## v48 — 23 November 2026

Selected login security controls: 15–128-character new/reset passphrases with an extensible local common-password blocklist; successful-login upgrade of older hashes; sliding-window IP login limiter and clear 429 responses; secure cookies, HTTPS/HSTS, CSRF and browser headers; logout revokes existing sessions for the user and clears desktop/mobile browser state. Existing passwords remain valid until changed/reset. Added isolated HTTP integration tests and browser logout tests. No schema changes. MFA and other unselected checklist items remain pending.

## v47 — 23 November 2026

New Implementation project plan template matching the supplied activity/day/session structure. Client/Us responsibility, multiple employees, automatic weekly/daily/calendar links, display-only phase totals, editable import validation and duplicate protection. Existing JSON schema retained; optional read-only plan view. Previous version: v46.

# My Project Management release history

| Version | Main change | Package type |
| --- | --- | --- |
| v46 / 46.0.0 | Separate New Implementation project template without AMC fields, prefilled type, reference sheets and simplified preview | Complete update; template also works with v45; no SQL change |
| v45 / 45.0.0 | Explicit AMC starting/ending period update from Project Master and AMC view; end extensions retain links, new start creates term/history; master imports retained | Complete update + optional AMC period SQL view; no new tables |
| v44 / 44.0.0 | Customer/Project Master templates and add-only imports; grouped companies/modules, active references, editable preview and AMC contract validation | Complete update; no new schema change over v43 |
| v43 / 43.0.0 | Installable mobile companion, scoped quick self-work with actual/timesheet flow, manager allocation, pending tasks across dates and completion-only sign-offs | Complete desktop + mobile update; no new schema change over v42 |
| v42 / 42.0.0 | Office projects use direct daily allocations/actual updates, without baseline planning/comparison or baseline imports | Complete update; no new schema change over v41 |
| v41 / 41.0.0 | AMC projects use contract Plan vs Actual for cycle visits/hours and qualifying actual delivery, with AMC-specific details and export | Complete update; no new schema change over v40 |
| v40 / 40.0.0 | Project chooser and project-specific plan/status, fixed project on activity entry, scoped import validation/templates and project-only exports | Complete update; no new schema change over v39 |
| v39 / 39.0.0 | Import progress/error feedback beside action buttons; row error summary across pages, fresh pre-save validation and explicit stopped-import reasons | Complete update; no new schema change over v38 |
| v38 / 38.0.0 | Editable Activity Master, Project Plan and Weekly Visit import previews; dependent system master dropdowns and mandatory revalidation | Complete update; no new schema change over v37 |
| v37 / 37.0.0 | Weekly Site Visits Excel/CSV upload, week validation, multi-consultant sessions, schedule conflict checks and automatic daily/calendar creation | Complete update; no new schema change over v36 |
| v36 / 36.0.0 | Project Plan/Activity Master Excel and CSV uploads, templates/reference sheets, row preview, duplicate prevention and atomic imports | Complete update; no new schema change over v35 |
| v35 / 35.0.0 | Change Request register, locked revisions, PM/CTO feasibility decisions, point/paragraph comments, private Word uploads and new-revision client feedback | Complete update + REQUIRED CR/Word SQL tables and role seed |
| v34 / 34.0.0 | Enterprise workspace redesign, KPI ribbon/register, three browser-selectable themes and table density; grouped menus retained | Complete update; no new schema change |
| v33 / 33.0.0 | Collapsible menu groups by form purpose; automatic active section, empty-group hiding, preserved role filtering; updated manual | Complete update; no new schema change |
| v32 / 32.0.0 | In-app manual/process flow, 11-page PDF + editable Word guide, dashboard/report loading sources and formulas | Complete update + standalone documentation; no new schema change |
| v31 / 31.0.0 | Daily allocation/actual entry use one activity date and hours; current new dates; untimed calendars; legacy timed hours retained | Complete app + required numeric-hours SQL reporting patch |
| v30 / 30.0.0 | Actual entry defaults from daily allocation dates/times/break; editable hours preview, preserved saved actuals and status-only shortcut | Complete app update; no schema change |
| v29 / 29.0.0 | Project module checkboxes and company count/name entry; add modules and companies at any stage, preserve IDs/overrides/history | Complete update; optional scope summary SQL view |
| v28 / 28.0.0 | Date-range PSR with editable period notes, status, client-deducted man-days, recent activities, issues, planned milestones, PDF and Excel | Complete update; optional SQL PSR procedure |
| v27 / 27.0.0 | Separate Project Manager, Project In-charge and multi-person module teams; scoped access and primary-owner compatibility | Complete app update; optional multi-person reporting SQL |
| v26 / 26.0.0 | Required project and module consultant/in-charge; preserve company overrides | Complete app update; optional module ownership SQL reporting view |
| v25 (SQL only; app v24) | Fix JSON-key/reporting collation conflicts and recreate missing dependent views; live SQL Server 2022 tested | SQL repair / corrected upgrade and full setup |
| v24 / 24.0.0 | AMC contract cycles, visit/hour compliance, staff scheduling suggestions and alerts; explicit versioning | Complete application update + cumulative SQL |
| v23 | Customer master, multi-person allocations, weekly visits, modal refresh protection, employee Excel timesheets and client-deduction audit | Complete application update + cumulative SQL; archived for rollback |
| v22 | Activity types, project stages and date-range project/timesheet reports | Complete application update + cumulative SQL |
| v21 | User and role masters; project code 50 and activity code/name 140 characters | Complete application update + SQL |
| v20 | Individual dashboards and pending work tracking | Frontend patch; requires matching base application |
| v19 | Save fix 2 for module master | Frontend patch; requires matching base application |

Every new release receives a versioned application and SQL filename. v24 is visible
in the app, `/api/health`, `release.json`, `VERSION.txt`, and the .NET file version.
Older releases before v24 may show their original feature labels rather than a
numeric in-app version; use the version manifest and package checksum to identify them.

To request a rollback, name the release (for example v23). Forward migration scripts
are not rollback scripts. Keep a paired site/database backup before upgrading. A full
rollback restores that pair while preserving connection settings and authentication
keys. Restoring a database backup discards work entered after the backup time.
