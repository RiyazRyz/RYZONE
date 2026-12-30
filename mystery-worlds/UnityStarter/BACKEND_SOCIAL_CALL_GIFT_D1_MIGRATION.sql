-- RIYZONE / MYSTERY WORLDS
-- Additive D1 migration for in-level friend call signalling and promotional gifts.
-- Safe to run more than once. This does not provide media transport or process payments.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS game_call_invites (
  call_id TEXT PRIMARY KEY,
  room_id TEXT NOT NULL UNIQUE,
  caller_uid TEXT NOT NULL,
  recipient_uid TEXT NOT NULL,
  match_id TEXT,
  status TEXT NOT NULL DEFAULT 'pending'
    CHECK (status IN ('pending', 'accepted', 'declined', 'expired', 'ended')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  ended_at INTEGER,
  client_request_id TEXT NOT NULL,
  CHECK (caller_uid <> recipient_uid),
  CHECK (expires_at > created_at),
  UNIQUE (caller_uid, client_request_id)
);

CREATE INDEX IF NOT EXISTS idx_game_call_invites_recipient_status
  ON game_call_invites (recipient_uid, status, expires_at);

CREATE INDEX IF NOT EXISTS idx_game_call_invites_caller_status
  ON game_call_invites (caller_uid, status, created_at);

CREATE TABLE IF NOT EXISTS game_friend_gifts (
  gift_id TEXT PRIMARY KEY,
  sender_uid TEXT NOT NULL,
  recipient_uid TEXT NOT NULL,
  gift_sku TEXT NOT NULL
    CHECK (gift_sku = 'membership_6_months'),
  gift_source TEXT NOT NULL DEFAULT 'approved_promo'
    CHECK (gift_source = 'approved_promo'),
  status TEXT NOT NULL DEFAULT 'pending'
    CHECK (status IN ('pending', 'accepted', 'declined', 'expired', 'cancelled')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  entitlement_id TEXT UNIQUE,
  client_request_id TEXT NOT NULL,
  CHECK (sender_uid <> recipient_uid),
  CHECK (expires_at > created_at),
  UNIQUE (sender_uid, client_request_id)
);

CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_recipient_status
  ON game_friend_gifts (recipient_uid, status, expires_at);

CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_sender_created
  ON game_friend_gifts (sender_uid, created_at);

CREATE TABLE IF NOT EXISTS game_membership_entitlements (
  entitlement_id TEXT PRIMARY KEY,
  user_uid TEXT NOT NULL,
  source_gift_id TEXT NOT NULL UNIQUE,
  membership_sku TEXT NOT NULL
    CHECK (membership_sku = 'membership_6_months'),
  starts_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  status TEXT NOT NULL DEFAULT 'active'
    CHECK (status IN ('active', 'expired', 'revoked')),
  created_at INTEGER NOT NULL,
  CHECK (expires_at > starts_at),
  FOREIGN KEY (source_gift_id) REFERENCES game_friend_gifts(gift_id)
);

CREATE INDEX IF NOT EXISTS idx_game_membership_entitlements_user_status
  ON game_membership_entitlements (user_uid, status, expires_at);
