My Project Management v60 / 60.0.0 — REVIEW CANDIDATE
Prepared 29 November 2026 (Qatar). Production deployment requires approval.

USER MASTER OPTION
Sign in as the workspace owner. Open Administration > User Master > Password policy.
Click Edit password policy, set Minimum password length (for example 6), and Save policy.
Allowed minimum: any whole number from 6 to 128. Default: 15. Maximum password length
remains 128. Saving the application update itself does NOT lower the current policy.
Only the authenticated workspace owner can change it. Other team administrators see
read-only policy information, while their password reset/create forms use that policy.
Company logins in the SQL Server edition are required; browser demo/Supabase screens
cannot change the company's SQL Server policy.

BEHAVIOR
This is a workspace-wide minimum, not a per-user override. New accounts, initial/reset
passwords, voluntary password changes and required first-sign-in password changes use
the saved minimum. Browser fields and the server follow the same setting. Required
password-change screens receive the current minimum from the authenticated session,
before loading workspace records. Existing passwords and hashes are unchanged. Raising
the minimum does not lock out existing shorter passwords; their next password change
must meet the new minimum. Initial owner CLI setup continues to use the default 15.
Hashing, authentication cookies, CSRF, login throttling, account protections, session
revocation on password change and mandatory initial password changes remain enabled.
Blocked/common password checks still apply (including common six-character values).
Fifteen or more characters is recommended for production; shorter passwords are easier
to guess. You can choose 6 if this is your company's approved requirement.

STORAGE / SCOPE
No SQL schema change or new table is required for this option. The minimum is stored
as Workspaces.SettingsJson.passwordPolicy.minimumLength, with updater/time metadata.
An existing WorkspaceRecords activity entry audits changes, without storing passwords.
Updates use existing workspace transactions/revisions; stale saves are rejected.
Older workspace-setting commits preserve the policy; direct generic settings payloads
cannot bypass the owner-only policy endpoint. Existing data/workspace privacy remains.
New passwords still live only as hashes in AppUsers, never in workspace JSON/backups.
The client never saves a policy locally in place of the server; a server-confirmed save
is required. Policy defaults to 15 for existing/unconfigured workspaces.

REVIEW BASE / DEPLOYMENT HOLD
This review build includes the pending v59 configuration/mapping safeguards, plus the
password policy feature. The delta is based on production v58.1 and can also update a
local v59 review installation. The optional v59 SQL metadata migration remains separate,
preview-first and unexecuted; it is not needed to enable password policy. Production
remains v58.1. No main-branch merge, production deploy or SQL execution is authorized.
No hosting, appsettings, web.config, keys or CI/CD configuration changes are included.
Existing header/mobile files receive version-label updates only. No framework/package
upgrade or application regeneration is involved.

VALIDATION / LIMITS
Real application HTTP integration tests cover owner/staff access, CSRF, integer bounds,
revision conflicts, six-character password changes, common-password blocking, restoring
15, existing shorter-password logins, required initial changes and separate workspaces.
Domain tests cover older settings clients, generic-setting bypass denial, audit and
Unicode/password bounds. Browser tests cover the User Master control, reset/change
fields, conflict feedback and a cold required-change session. Existing security,
project/company, allocation, monitoring, delegation and CR regressions remain.
SQL account provisioning/policy persistence still need acceptance testing on your own
IIS/SQL staging copy. Test fixtures use isolated in-memory account/workspace stores;
no production credentials or database have been changed by these tests.

INSTALL ONLY AFTER APPROVAL
Back up the publish folder/database, stop the IIS pool, and copy only the update ZIP's
publish CONTENTS into the existing site. Preserve appsettings*.json, web.config and
protected authentication keys. Restart and hard-refresh; confirm Version 60 / health
60.0.0, then sign in as owner to set the desired minimum. Copy both DLL and browser
files; replacing browser files alone cannot change server password validation.
No SQL script is required for the password policy. For rollback, restore the prior
publish folder. v58.1 returns to its fixed 15 minimum for new/reset passwords; existing
passwords remain valid. The earlier v52 rollback stays paused.
