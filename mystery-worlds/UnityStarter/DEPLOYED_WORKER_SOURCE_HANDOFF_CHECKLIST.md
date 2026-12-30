# RIYZONE — Deployed Worker source handoff checklist

Status: evidence collection only. This document does not deploy, edit, or access the live Cloudflare Worker.

## Why this is required

The repository's `worker.js` is a placeholder and is not evidence of the source currently running in Cloudflare. The social call/gift route patches must not be pasted into that placeholder. Integration requires the exact current Worker source and its binding/configuration contract.

## Safe source handoff

1. In the Cloudflare dashboard, open the correct account and the Worker named `ryzon-friends-api`.
2. Confirm the Worker name and deployed environment before opening its code. Do not edit or deploy anything during this handoff.
3. Open the currently deployed source/version. If the dashboard provides version history, identify the version currently receiving production traffic.
4. Copy the source into a local text file for review. Preserve route handlers, helper functions, middleware, and exports exactly.
5. Before sharing or committing any copy, remove only secret values:
   - API keys, bearer tokens, private keys, passwords, and service credentials.
   - Secret environment-variable values.
   - Any real user data or personal information.
6. Keep variable names, binding names, route logic, table/column names, and helper implementations intact. Replace secret values with clear placeholders such as `[REDACTED_SECRET]`; do not remove the code that reads them.
7. Do not share .env files, private keys, Firebase service-account JSON, Cloudflare API tokens, or account credentials.
8. Provide the redacted source for review as a file attachment in the project conversation. Do not deploy it or overwrite repository `worker.js`.

## Required metadata (non-secret)

Record these alongside the source:

| Item | Required evidence |
|---|---|
| Worker name | Confirmed exact name |
| Environment | Production or staging |
| Version/deployment identifier | Current active version identifier, if shown |
| D1 binding | Binding name only; no credentials |
| Other bindings | Names and types only |
| Routes | Full route/method list |
| Authentication | Actual token verification helper and middleware |
| Notification helper | Full helper implementation and call sites |
| Rate limiting | Actual implementation or explicit confirmation that none exists |
| Error handling | Shared error response and database error mapping |

## Review gates after source is supplied

- Compare source against the route and schema audits.
- Confirm all existing routes and response contracts before adding anything.
- Trace Firebase token verification to every protected route.
- Inspect notification persistence, deduplication, push queue, and retry behavior.
- Inspect request-size validation, per-user rate limits, block checks, and age-safety gates.
- Integrate call/gift changes additively into a copy of the exact source.
- Run local syntax/static checks, then staging D1 and Worker integration tests.
- Deploy only after staging passes and the user explicitly approves the production change.

## Do not proceed if

- The source is not confirmed as the currently deployed version.
- Secret values or personal data cannot be safely redacted.
- The D1 binding/schema does not match the audited staging database.
- Existing route behavior cannot be preserved.
- Any test is marked BLOCKED or FAIL.

No live Worker source has been obtained by this checklist. No Worker or D1 changes have been made.
