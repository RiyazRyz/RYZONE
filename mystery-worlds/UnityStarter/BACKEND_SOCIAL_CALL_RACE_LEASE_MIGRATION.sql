-- RIYZONE / MYSTERY WORLDS
-- Additive migration: race-safe one-active-call guard + server lease.
-- STAGING FIRST. Run once after BACKEND_SOCIAL_CALL_GIFT_D1_MIGRATION.sql.
-- This does not deploy Worker code or provide audio/video transport.

PRAGMA foreign_keys = ON;

-- SQLite/D1 does not support ADD COLUMN IF NOT EXISTS. Run this migration once.
ALTER TABLE game_call_invites ADD COLUMN last_activity_at INTEGER;
ALTER TABLE game_call_invites ADD COLUMN lease_expires_at INTEGER;

-- Existing accepted rows receive a staging lease. The proposed lease is 90 seconds.
-- Do not run in production until the timeout policy has been approved.
UPDATE game_call_invites
SET last_activity_at = unixepoch(),
    lease_expires_at = unixepoch() + 90
WHERE status = 'accepted'
  AND lease_expires_at IS NULL;

CREATE INDEX IF NOT EXISTS idx_game_call_invites_lease
  ON game_call_invites (status, lease_expires_at);

-- Replace the earlier guards with lease-aware guards.
-- A pending invitation is active only until its response expiry.
-- An accepted call is active only while its server-owned lease remains valid.
-- Both caller and recipient positions are checked for both NEW participants.
CREATE TRIGGER IF NOT EXISTS trg_game_call_invites_one_active_insert_lease
BEFORE INSERT ON game_call_invites
WHEN NEW.status IN ('pending', 'accepted')
 AND EXISTS (
   SELECT 1
   FROM game_call_invites existing
   WHERE (
     (existing.status = 'pending' AND existing.expires_at > unixepoch())
     OR
     (existing.status = 'accepted'
       AND existing.lease_expires_at IS NOT NULL
       AND existing.lease_expires_at > unixepoch())
   )
   AND (
     existing.caller_uid IN (NEW.caller_uid, NEW.recipient_uid)
     OR existing.recipient_uid IN (NEW.caller_uid, NEW.recipient_uid)
   )
 )
BEGIN
  SELECT RAISE(ABORT, 'call_participant_already_active');
END;

CREATE TRIGGER IF NOT EXISTS trg_game_call_invites_one_active_update_lease
BEFORE UPDATE OF status, caller_uid, recipient_uid, expires_at, lease_expires_at
ON game_call_invites
WHEN NEW.status IN ('pending', 'accepted')
 AND EXISTS (
   SELECT 1
   FROM game_call_invites existing
   WHERE existing.call_id <> NEW.call_id
     AND (
       (existing.status = 'pending' AND existing.expires_at > unixepoch())
       OR
       (existing.status = 'accepted'
         AND existing.lease_expires_at IS NOT NULL
         AND existing.lease_expires_at > unixepoch())
     )
     AND (
       existing.caller_uid IN (NEW.caller_uid, NEW.recipient_uid)
       OR existing.recipient_uid IN (NEW.caller_uid, NEW.recipient_uid)
     )
 )
BEGIN
  SELECT RAISE(ABORT, 'call_participant_already_active');
END;

-- Remove the earlier non-lease-aware guards only after the new guards exist.
DROP TRIGGER IF EXISTS trg_game_call_invites_one_active_insert;
DROP TRIGGER IF EXISTS trg_game_call_invites_one_active_update;

-- Helpful staging inspection:
-- SELECT call_id, caller_uid, recipient_uid, status, expires_at,
--        last_activity_at, lease_expires_at
-- FROM game_call_invites ORDER BY created_at DESC;
