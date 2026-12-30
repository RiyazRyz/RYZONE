-- RIYZONE / MYSTERY WORLDS
-- Read-only post-migration verification for the social call and gift tables.
-- Run only AFTER BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql.
-- These queries do not insert, update, or delete user data.

PRAGMA foreign_key_check;

-- Expected call table columns.
PRAGMA table_info(game_call_invites);

-- Expected gift table columns.
PRAGMA table_info(game_friend_gifts);

-- Expected entitlement table columns.
PRAGMA table_info(game_membership_entitlements);

-- Expected indexes.
PRAGMA index_list(game_call_invites);
PRAGMA index_list(game_friend_gifts);
PRAGMA index_list(game_membership_entitlements);

-- Quick table availability and row counts.
SELECT 'game_call_invites' AS table_name, COUNT(*) AS row_count
FROM game_call_invites
UNION ALL
SELECT 'game_friend_gifts', COUNT(*) FROM game_friend_gifts
UNION ALL
SELECT 'game_membership_entitlements', COUNT(*) FROM game_membership_entitlements;

-- Detect invalid or expired active entitlements.
-- Expected result: zero rows.
SELECT entitlement_id, user_uid, starts_at, expires_at, status
FROM game_membership_entitlements
WHERE status = 'active'
  AND (expires_at <= starts_at OR expires_at <= unixepoch());

-- Detect accepted gifts that do not have a matching entitlement.
-- Expected result: zero rows once all accepted gifts have been processed.
SELECT g.gift_id, g.recipient_uid, g.status, g.entitlement_id
FROM game_friend_gifts AS g
LEFT JOIN game_membership_entitlements AS e
  ON e.source_gift_id = g.gift_id
WHERE g.status = 'accepted'
  AND (g.entitlement_id IS NULL OR e.entitlement_id IS NULL);

-- Detect entitlements whose source gift is not accepted.
-- Expected result: zero rows.
SELECT e.entitlement_id, e.source_gift_id, g.status AS gift_status
FROM game_membership_entitlements AS e
LEFT JOIN game_friend_gifts AS g ON g.gift_id = e.source_gift_id
WHERE g.gift_id IS NULL OR g.status <> 'accepted';

-- Detect malformed pending call invitations.
-- Expected result: zero rows.
SELECT call_id, caller_uid, recipient_uid, created_at, expires_at
FROM game_call_invites
WHERE caller_uid = recipient_uid OR expires_at <= created_at;

-- Detect malformed pending gifts.
-- Expected result: zero rows.
SELECT gift_id, sender_uid, recipient_uid, created_at, expires_at
FROM game_friend_gifts
WHERE sender_uid = recipient_uid OR expires_at <= created_at;

-- Four-player group-call tables (run after GROUP_CALL_FOUR_PLAYER_D1_MIGRATION.sql).
PRAGMA table_info(game_group_call_rooms);
PRAGMA table_info(game_group_call_participants);
PRAGMA index_list(game_group_call_rooms);
PRAGMA index_list(game_group_call_participants);

-- Detect rooms exceeding their four-person capacity.
-- Expected result: zero rows. Count host + invited + accepted participants.
SELECT room_id, COUNT(*) AS reserved_slots
FROM game_group_call_participants
WHERE status IN ('invited', 'accepted')
GROUP BY room_id
HAVING COUNT(*) > 4;

-- Group-call capacity triggers (run after GROUP_CALL_FOUR_PLAYER_CAPACITY_TRIGGERS.sql).
SELECT name, tbl_name
FROM sqlite_master
WHERE type = 'trigger'
  AND name IN (
    'trg_group_call_capacity_before_insert',
    'trg_group_call_capacity_before_update'
  )
ORDER BY name;
