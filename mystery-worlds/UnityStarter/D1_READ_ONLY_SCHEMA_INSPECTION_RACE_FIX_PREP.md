# RIYZONE D1 Read-Only Schema Inspection — Race Fix Preparation

**Date:** 2026-12-30  
**Purpose:** Collect exact staging D1 schema evidence before preparing executable SQL for team and friend-message race fixes.

**Safety:** All queries in this document are read-only. Run them only against the intended staging database first. Do not run migrations, INSERT, UPDATE, DELETE, DROP, or CREATE statements as part of this inspection.

## 1. Confirm the database and environment

Before running SQL, verify in Cloudflare Dashboard that the selected database is the intended staging D1 database, not production. Record:

- Worker name and environment:
- D1 database name and ID:
- D1 binding name:
- Inspection date/time (UTC):
- Operator:

Do not paste database credentials, API tokens, Firebase tokens, or secrets into the evidence report.

## 2. Inventory actual tables, indexes and triggers

Run this first. It does not assume any table names.

```sql
SELECT type, name, tbl_name, sql
FROM sqlite_master
WHERE type IN ('table', 'index', 'trigger')
  AND name NOT LIKE 'sqlite_%'
ORDER BY type, tbl_name, name;
```

Save the complete output. This is the source of truth for which tables and triggers exist.

## 3. Inspect friend messaging tables

Earlier repository contracts refer to `friend_message_rooms`, `friend_messages`, `friend_blocks`, and `user_friends`. These names are references from historical source/contracts, not proof that the currently selected D1 database contains them.

After confirming each table exists in section 2, run the matching statements:

```sql
PRAGMA table_info(friend_message_rooms);
PRAGMA index_list(friend_message_rooms);

PRAGMA table_info(friend_messages);
PRAGMA index_list(friend_messages);

PRAGMA table_info(friend_blocks);
PRAGMA index_list(friend_blocks);

PRAGMA table_info(user_friends);
PRAGMA index_list(user_friends);
```

If any table is absent, do not run a guessed replacement query. Record it as absent and stop SQL inspection for that table.

## 4. Inspect team tables only after discovering their exact names

The pasted Worker review discusses team invite, team member and team state operations, but the exact deployed table names and columns are not established by the repository evidence currently available.

Use the section 2 inventory to identify the actual team-related table names. Then run `PRAGMA table_info(EXACT_TABLE_NAME);` and `PRAGMA index_list(EXACT_TABLE_NAME);` for each confirmed table. Replace the placeholder only with a literal table name copied from the inventory. Never send an unverified guessed name to production.

For every relevant team table, capture:
- columns, types, nullability, defaults, primary keys;
- unique indexes and indexed column order;
- partial-index predicates, if any;
- foreign keys, if present;
- triggers that mutate team/invite/member state.

## 5. Inspect foreign keys

For each confirmed relevant table, run:

```sql
PRAGMA foreign_key_list(EXACT_TABLE_NAME);
```

Replace the placeholder with an exact table name from section 2. Record whether foreign-key enforcement is enabled in the deployed D1 environment; do not assume it from the presence of declarations.

## 6. Required evidence record

Copy the results into a separate secure project note:

| Evidence | Result |
|---|---|
| Staging database confirmed | |
| Database ID checked | |
| Table inventory captured | |
| Friend room schema captured | |
| Friend message schema captured | |
| Block schema captured | |
| Friendship schema captured | |
| Team invite schema captured | |
| Team member schema captured | |
| Team state schema captured | |
| Relevant indexes captured | |
| Relevant triggers captured | |
| Foreign keys captured | |

Do not include personal message contents, user DOBs, access tokens, private keys, or unrelated user records. Schema output only is needed.

## 7. Stop conditions

Stop and do not prepare executable migration/patch SQL if:

- the selected database is production or the environment is uncertain;
- table names do not match the source being reviewed;
- the schema inventory is incomplete;
- the active Worker source version is not confirmed;
- a required unique index/trigger has unknown behavior;
- D1 transaction and `changes()` behavior for the proposed guarded statements has not been validated on staging.

## 8. Important correction to the previous generic fix plan

The previous `WORKER_RACE_CONDITION_FIX_PLAN_STAGING_ONLY.md` used illustrative names such as `team_members`, `team_invites`, and `friend_rooms`. Do not treat those names as verified schema identifiers. The historical friend API contract names `friend_message_rooms`, `friend_messages`, `friend_blocks`, and `user_friends`; actual D1 inventory must decide the final names.

## 9. Next engineering gate

Once schema evidence and the exact active Worker source are available:

1. Map each SQL statement in the Worker to the exact table and column definitions.
2. Design conditional state transitions and uniqueness constraints without breaking existing rows.
3. Validate guarded transition semantics using staging D1.
4. Run concurrent accept/decline, leave, and send-vs-block tests.
5. Review frontend request/response compatibility.
6. Prepare a production change plan for explicit approval.

**No D1 schema change or Worker deployment is authorized by this document.**
