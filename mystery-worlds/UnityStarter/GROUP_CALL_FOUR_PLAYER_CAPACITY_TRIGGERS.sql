-- RIYZONE / MYSTERY WORLDS
-- Run AFTER GROUP_CALL_FOUR_PLAYER_D1_MIGRATION.sql.
-- Reserve a slot for both invited and accepted participants, so a room can
-- never contain more than four reserved/accepted users, including the host.
-- Idempotent: CREATE TRIGGER IF NOT EXISTS.

CREATE TRIGGER IF NOT EXISTS trg_group_call_capacity_before_insert
BEFORE INSERT ON game_group_call_participants
WHEN NEW.status IN ('invited', 'accepted')
BEGIN
  SELECT CASE WHEN (
    SELECT COUNT(*) FROM game_group_call_participants
    WHERE room_id = NEW.room_id
      AND status IN ('invited', 'accepted')
  ) >= 4
  THEN RAISE(ABORT, 'group_call_room_full') END;
END;

CREATE TRIGGER IF NOT EXISTS trg_group_call_capacity_before_update
BEFORE UPDATE OF status ON game_group_call_participants
WHEN NEW.status IN ('invited', 'accepted')
 AND OLD.status NOT IN ('invited', 'accepted')
BEGIN
  SELECT CASE WHEN (
    SELECT COUNT(*) FROM game_group_call_participants
    WHERE room_id = NEW.room_id
      AND status IN ('invited', 'accepted')
  ) >= 4
  THEN RAISE(ABORT, 'group_call_room_full') END;
END;
