using UnityEngine;
using UnityEngine.EventSystems;

namespace MysteryWorlds.Characters
{
    public enum MysteryWorldsMobileAction
    {
        Jump,
        Run,
        Dodge
    }

    /// <summary>
    /// Pointer-driven mobile action button.
    /// Jump fires once on press; Run remains active only while the finger is held.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MysteryWorldsMobileActionButton : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        [SerializeField] private MysteryWorldsHeroCharacterMotor characterMotor;
        [SerializeField] private MysteryWorldsMobileAction action = MysteryWorldsMobileAction.Jump;

        private int activePointerId = int.MinValue;

        private void Awake()
        {
            if (characterMotor == null)
                characterMotor = FindFirstObjectByType<MysteryWorldsHeroCharacterMotor>();

            if (characterMotor == null)
            {
                Debug.LogWarning("Mobile action button needs a Hero Character Motor reference.", this);
                enabled = false;
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (activePointerId != int.MinValue)
                return;

            activePointerId = eventData.pointerId;

            if (action == MysteryWorldsMobileAction.Run && characterMotor != null)
                characterMotor.SetRunHeld(true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId || characterMotor == null)
                return;

            if (action == MysteryWorldsMobileAction.Jump)
                characterMotor.RequestJump();
            else if (action == MysteryWorldsMobileAction.Dodge)
                characterMotor.RequestDodge();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId)
                return;

            activePointerId = int.MinValue;
            if (action == MysteryWorldsMobileAction.Run && characterMotor != null)
                characterMotor.SetRunHeld(false);
        }

        private void OnDisable()
        {
            activePointerId = int.MinValue;
            if (action == MysteryWorldsMobileAction.Run && characterMotor != null)
                characterMotor.SetRunHeld(false);
        }
    }
}
