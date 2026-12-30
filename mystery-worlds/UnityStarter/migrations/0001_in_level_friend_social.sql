-- MYSTERY WORLDS: in-level friend call invitations and six-month gifts
-- Additive migration draft. Review before applying to production D1.
-- Timestamps are Unix seconds (UTC). No existing tables are altered.

CREATE TABLE IF NOT EXISTS game_call_invites (
  call_id TEXT PRIMARY KEY,
  caller_uid TEXT NOT NULL,
  recipient_uid TEXT NOT NULL,
  match_id TEXT,
  status TEXT NOT NULL CHECK (status IN ('pending','accepted','declined','expired','ended')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  client_request_id TEXT NOT NULL,
  UNIQUE (caller_uid, client_request_id),
  CHECK (caller_uid <> recipient_uid),
  CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS idx_game_call_invites_recipient_status_expiry
  ON game_call_invites (recipient_uid, status, expires_at);
CREATE INDEX IF NOT EXISTS idx_game_call_invites_caller_status
  ON game_call_invites (caller_uid, status);

CREATE TABLE IF NOT EXISTS game_friend_gifts (
  gift_id TEXT PRIMARY KEY,
  sender_uid TEXT NOT NULL,
  recipient_uid TEXT NOT NULL,
  gift_sku TEXT NOT NULL,
  status TEXT NOT NULL CHECK (status IN ('pending','accepted','declined','expired','cancelled')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  entitlement_id TEXT UNIQUE,
  client_request_id TEXT NOT NULL,
  UNIQUE (sender_uid, client_request_id),
  CHECK (sender_uid <> recipient_uid),
  CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_recipient_status_expiry
  ON game_friend_gifts (recipient_uid, status, expires_at);
CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_sender_created
  ON game_friend_gifts (sender_uid, created_at);

CREATE TABLE IF NOT EXISTS game_membership_entitlements (
  entitlement_id TEXT PRIMARY KEY,
  user_uid TEXT NOT NULL,
  source_gift_id TEXT UNIQUE,
  membership_sku TEXT NOT NULL,
  starts_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  status TEXT NOT NULL CHECK (status IN ('active','expired','revoked')),
  created_at INTEGER NOT NULL,
  CHECK (expires_at > starts_at)
);

CREATE INDEX IF NOT EXISTS idx_game_membership_entitlements_user_status_expiry
  ON game_membership_entitlements (user_uid, status, expires_at);

-- Required Worker behavior (not implemented by SQL alone):
-- 1. Verify Firebase ID token and derive caller UID from verified claims.
-- 2. Check accepted friendship and block status in both directions.
-- 3. Accept a gift and insert its entitlement atomically in one D1 batch/transaction.
-- 4. Use conditional status updates and check affected-row counts for one-time claims.
-- 5. Calculate six calendar months on the server in UTC; never trust client expiry.
-- 6. Enforce call room capacity and invitation expiry server-side.
