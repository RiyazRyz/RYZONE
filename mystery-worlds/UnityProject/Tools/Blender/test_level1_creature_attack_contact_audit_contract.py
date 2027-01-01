"""Static source-contract checks for creature attack-contact prefab wiring audits."""
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
AUDIT = ROOT / "Assets/Editor/MysteryWorldsLevel1CreatureAnimationAudit.cs"
AI = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAiController.cs"
CONTACT = ROOT / "Assets/Scripts/Combat/MysteryWorldsCreatureAttackContact.cs"


class CreatureAttackContactAuditContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.audit = AUDIT.read_text(encoding="utf-8")
        cls.ai = AI.read_text(encoding="utf-8")
        cls.contact = CONTACT.read_text(encoding="utf-8")

    def test_audit_checks_assigned_attack_collider_and_trigger_flag(self):
        self.assertIn('serializedAi.FindProperty("attackContactTrigger")', self.audit)
        self.assertIn("attackTrigger.isTrigger", self.audit)
        self.assertIn("Assigned attack colliders not marked Trigger:", self.audit)

    def test_audit_requires_contact_component_on_exact_trigger_object(self):
        self.assertIn("attackTrigger.GetComponent<MysteryWorldsCreatureAttackContact>()", self.audit)
        self.assertIn("prefabMissingAttackContactComponentCount++", self.audit)
        self.assertIn("AI controllers whose attack collider lacks the required contact component:", self.audit)

    def test_animation_event_mode_requires_open_and_close_event_pair(self):
        self.assertIn("useAnimationEventsForAttackContact", self.audit)
        self.assertIn("openContactAnimationEvents == 0 || closeContactAnimationEvents == 0", self.audit)
        self.assertIn("Animation Event mode controllers without complete imported event pair:", self.audit)


    def test_audit_requires_exactly_one_ordered_open_close_pair_within_clip(self):
        self.assertIn("AnimationEvent[] openEvents", self.audit)
        self.assertIn("AnimationEvent[] closeEvents", self.audit)
        self.assertIn("openEvents.Length == 1 && closeEvents.Length == 1", self.audit)
        self.assertIn("openEvents[0].time < closeEvents[0].time", self.audit)
        self.assertIn("closeEvents[0].time <= clip.length", self.audit)
        self.assertIn("Invalid attack-contact OPEN/CLOSE clip pairs:", self.audit)

    def test_runtime_animation_events_are_guarded_by_attack_window_and_mode(self):
        self.assertIn("state != AiState.AttackWindow || victoryStopped || !useAnimationEventsForAttackContact", self.ai)
        self.assertIn("state != AiState.AttackWindow || !useAnimationEventsForAttackContact", self.ai)
        self.assertIn("attackContactTrigger.enabled = true", self.ai)
        self.assertIn("attackContactTrigger.enabled = false", self.ai)

    def test_contact_component_tracks_first_contact_and_resets_on_close(self):
        self.assertIn("bool firstContact = colliders.Count == 0", self.contact)
        self.assertIn("lives.IsInvulnerable", self.contact)
        self.assertIn("public void ResetActiveContacts()", self.contact)
        self.assertIn("activeCollidersByPlayer.Clear()", self.contact)

    def test_state_transition_out_of_attack_window_closes_contact(self):
        state_method = self.ai.split("private void SetState(AiState next)", 1)[1].split(
            "private void OnDisable()", 1
        )[0]
        self.assertIn("next != AiState.AttackWindow && attackContactIsOpen", state_method)
        self.assertIn("CloseAttackContact();", state_method)
        self.assertIn("onAttackWindowClosed.Invoke();", state_method)

    def test_victory_closes_open_attack_contact_and_notifies_listeners(self):
        victory_method = self.ai.split("public void StopForVictory()", 1)[1].split(
            "public bool ApplyProfile", 1
        )[0]
        self.assertIn("bool attackContactWasOpen = attackContactIsOpen;", victory_method)
        self.assertIn("CloseAttackContact();", victory_method)
        self.assertIn("if (attackContactWasOpen)", victory_method)
        self.assertIn("onAttackWindowClosed.Invoke();", victory_method)

    def test_disable_closes_open_attack_contact_and_notifies_listeners(self):
        disable_method = self.ai.split("private void OnDisable()", 1)[1].split(
            "private void OnDestroy()", 1
        )[0]
        self.assertIn("bool attackContactWasOpen = attackContactIsOpen;", disable_method)
        self.assertIn("CloseAttackContact();", disable_method)
        self.assertIn("if (attackContactWasOpen)", disable_method)
        self.assertIn("onAttackWindowClosed.Invoke();", disable_method)

    def test_expired_player_cooldowns_are_pruned(self):
        self.assertIn("PruneExpiredCooldowns(now);", self.contact)
        self.assertIn("private void PruneExpiredCooldowns(float now)", self.contact)
        self.assertIn("now >= entry.Value", self.contact)
        self.assertIn("nextHitTimeByPlayer.Remove(expiredCooldownPlayers[i])", self.contact)
        self.assertIn("expiredCooldownPlayers.Clear()", self.contact)

    def test_contact_cooldown_and_player_life_validation_remain_required(self):
        self.assertIn("nextHitTimeByPlayer.TryGetValue", self.contact)
        self.assertIn("lives.CanContinue", self.contact)
        self.assertIn("lives.TryApplyAcceptedHit(hitDamage)", self.contact)
        self.assertIn("MysteryWorlds.Runtime.MysteryWorldsPlayerLives", self.contact)
        self.assertIn("MysteryWorlds.Runtime.MysteryWorldsPlayerLives", (ROOT / "Assets/Scripts/Characters/MysteryWorldsPlayerDodgeAction.cs").read_text(encoding="utf-8"))
        self.assertIn("public bool TryApplyAcceptedHit(float damage)", (ROOT / "Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs").read_text(encoding="utf-8"))


    def test_life_recovery_locks_actions_and_clears_old_invulnerability(self):
        lives = (ROOT / "Assets/Scripts/Runtime/MysteryWorldsPlayerLives.cs").read_text(encoding="utf-8")
        self.assertIn("!handlingDefeat && livesRemaining > 0", lives)
        self.assertIn("handlingDefeat = true;\\n            invulnerableUntil = 0f;", lives)
        self.assertIn("combatant.ResetForRespawn();\\n            invulnerableUntil = 0f;", lives)
        self.assertIn("StopAllCoroutines();\\n            invulnerableUntil = 0f;", lives)

    def test_combatant_rejects_non_finite_damage_and_shield_values(self):
        combatant = (ROOT / "Assets/Scripts/Runtime/MysteryWorldsCombatant.cs").read_text(encoding="utf-8")
        self.assertIn("!IsFinite(amount)", combatant)
        self.assertIn("private static bool IsFinite(float value)", combatant)


    def test_dodge_action_requires_and_invokes_authoritative_movement_controller(self):
        dodge = (ROOT / "Assets/Scripts/Characters/MysteryWorldsPlayerDodgeAction.cs").read_text(encoding="utf-8")
        self.assertIn("private MysteryWorldsThirdPersonController movementController", dodge)
        self.assertIn("movementController == null", dodge)
        self.assertIn("movementController.RequestDodge();", dodge)
        self.assertIn("if (!playerLives.IsInvulnerable)", dodge)

    def test_movement_controller_rejects_dodge_without_valid_life_state(self):
        movement = (ROOT / "Assets/Scripts/Runtime/MysteryWorldsThirdPersonController.cs").read_text(encoding="utf-8")
        self.assertIn("playerLives == null || !playerLives.CanContinue", movement)
        self.assertIn("dodgeDuration <= 0f || dodgeSpeed <= 0f", movement)


    def test_jump_and_dodge_inputs_cannot_queue_or_overlap(self):
        movement = (ROOT / "Assets/Scripts/Runtime/MysteryWorldsThirdPersonController.cs").read_text(encoding="utf-8")
        request_jump = movement.split("public void RequestJump()", 1)[1].split("public void RequestDodge()", 1)[0]
        request_dodge = movement.split("public void RequestDodge()", 1)[1].split("public void SetRunInput", 1)[0]
        self.assertIn("if (dodgeTimeRemaining > 0f) return;", request_jump)
        self.assertIn("dodgeTimeRemaining > 0f)", request_dodge)
        self.assertIn("jumpQueued = false;", request_dodge)
        self.assertIn("jumpQueued && grounded && dodgeTimeRemaining <= 0f", movement)


if __name__ == "__main__":
    unittest.main()
