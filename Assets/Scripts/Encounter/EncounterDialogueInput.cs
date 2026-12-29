using UnityEngine;
using UnityEngine.InputSystem;

namespace FunkyMonkey
{
    /// <summary>Optional: lets the player advance or skip encounter dialogue. Remove it if the UI does this.</summary>
    [RequireComponent(typeof(EncounterDirector))]
    public class EncounterDialogueInput : MonoBehaviour
    {
        public InputAction advance = new InputAction("Advance", InputActionType.Button);
        public InputAction skip = new InputAction("Skip", InputActionType.Button);

        private EncounterDirector director;

        private void Awake()
        {
            director = GetComponent<EncounterDirector>();
            if (advance.bindings.Count == 0)
            {
                advance.AddBinding("<Mouse>/leftButton");
                advance.AddBinding("<Keyboard>/enter");
                advance.AddBinding("<Keyboard>/space");
                advance.AddBinding("<Gamepad>/buttonSouth");
            }
            if (skip.bindings.Count == 0)
            {
                skip.AddBinding("<Keyboard>/backspace");
                skip.AddBinding("<Gamepad>/buttonNorth");
            }
        }

        private void OnEnable() { advance.Enable(); skip.Enable(); }
        private void OnDisable() { advance.Disable(); skip.Disable(); }

        private void Update()
        {
            if (!director.IsDialoguePlaying || Time.timeScale == 0f) return;
            if (skip.WasPressedThisFrame()) director.SkipDialogue();
            else if (advance.WasPressedThisFrame()) director.AdvanceDialogue();
        }
    }
}
