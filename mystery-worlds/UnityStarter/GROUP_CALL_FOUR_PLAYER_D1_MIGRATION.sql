-- RIYZONE / MYSTERY WORLDS
-- Additive schema for accepted-friend group calls (maximum four participants).
-- This migration does not start media, enable camera/microphone, or deploy Worker routes.
-- Worker code must enforce the four-person cap transactionally before inserting invitees.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS game_group_call_rooms (
  room_id TEXT PRIMARY KEY,
  match_id TEXT,
  host_uid TEXT NOT NULL,
  status TEXT NOT NULL DEFAULT 'open'
    CHECK (status IN ('open', 'active', 'ended', 'expired')),
  max_participants INTEGER NOT NULL DEFAULT 4
    CHECK (max_participants = 4),
  created_at INTEGER NOT NULL,
  expires_at INTEGER NOT NULL,
  ended_at INTEGER,
  CHECK (expires_at > created_at)
);

CREATE INDEX IF NOT EXISTS idx_game_group_call_rooms_status_expiry
  ON game_group_call_rooms (status, expires_at);

CREATE TABLE IF NOT EXISTS game_group_call_participants (
  room_id TEXT NOT NULL,
  user_uid TEXT NOT NULL,
  role TEXT NOT NULL DEFAULT 'invitee'
    CHECK (role IN ('host', 'invitee')),
  status TEXT NOT NULL DEFAULT 'invited'
    CHECK (status IN ('invited', 'accepted', 'declined', 'left', 'expired')),
  invited_at INTEGER NOT NULL,
  responded_at INTEGER,
  joined_at INTEGER,
  left_at INTEGER,
  PRIMARY KEY (room_id, user_uid),
  FOREIGN KEY (room_id) REFERENCES game_group_call_rooms(room_id) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_game_group_call_participants_user_status
  ON game_group_call_participants (user_uid, status, invited_at);

CREATE INDEX IF NOT EXISTS idx_game_group_call_participants_room_status
  ON game_group_call_participants (room_id, status);

-- Host and invitee rows are created by the Worker in one transaction.
-- Before each new invite, Worker must count non-declined/non-left/non-expired
-- room participants and reject the invite if accepting it could exceed four.
