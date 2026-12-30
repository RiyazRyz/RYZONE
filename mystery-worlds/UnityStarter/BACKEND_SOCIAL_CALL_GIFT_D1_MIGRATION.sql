-- RIYZONE / MYSTERY WORLDS
-- Additive D1 migration for in-level friend call signalling and membership gifts.
-- Safe to run more than once. This migration does NOT enable media transport,
-- charge coins, process payments, or activate gifts before recipient acceptance.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS game_call_invites (
  call_id TEXT PRIMARY KEY,
  room_id TEXT NOT NULL UNIQUE,
  caller_uid TEXT NOT NULL,
  invitee_uid TEXT NOT NULL,
  status TEXT NOT NULL DEFAULT 'pending'
    CHECK (status IN ('pending', 'accepted', 'declined', 'ended', 'expired')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  ended_at INTEGER,
  CHECK (caller_uid <> invitee_uid),
  CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS idx_game_call_invites_caller_status
  ON game_call_invites (caller_uid, status, created_at);

CREATE INDEX IF NOT EXISTS idx_game_call_invites_invitee_status
  ON game_call_invites (invitee_uid, status, created_at);

CREATE TABLE IF NOT EXISTS game_friend_gifts (
  gift_id TEXT PRIMARY KEY,
  sender_uid TEXT NOT NULL,
  recipient_uid TEXT NOT NULL,
  gift_type TEXT NOT NULL
    CHECK (gift_type = 'membership_6_months'),
  gift_source TEXT NOT NULL DEFAULT 'approved_promo'
    CHECK (gift_source = 'approved_promo'),
  status TEXT NOT NULL DEFAULT 'pending'
    CHECK (status IN ('pending', 'accepted', 'declined', 'expired', 'activated')),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  responded_at INTEGER,
  entitlement_id TEXT,
  CHECK (sender_uid <> recipient_uid),
  CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_recipient_status
  ON game_friend_gifts (recipient_uid, status, created_at);

CREATE INDEX IF NOT EXISTS idx_game_friend_gifts_sender_status
  ON game_friend_gifts (sender_uid, status, created_at);

CREATE TABLE IF NOT EXISTS game_membership_entitlements (
  entitlement_id TEXT PRIMARY KEY,
  user_uid TEXT NOT NULL,
  source_gift_id TEXT NOT NULL UNIQUE,
  plan_name TEXT NOT NULL DEFAULT 'membership_gift_6_months'
    CHECK (plan_name = 'membership_gift_6_months'),
  started_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  status TEXT NOT NULL DEFAULT 'active'
    CHECK (status IN ('active', 'expired', 'revoked')),
  created_at INTEGER NOT NULL,
  CHECK (expires_at > started_at),
  FOREIGN KEY (source_gift_id) REFERENCES game_friend_gifts(gift_id)
);

CREATE INDEX IF NOT EXISTS idx_game_membership_entitlements_user_status
  ON game_membership_entitlements (user_uid, status, expires_at);
