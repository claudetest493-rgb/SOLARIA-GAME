using UnityEngine;
using Solaria.Core;
using Solaria.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class ValleyKeeper : MonoBehaviour
    {
        private bool playerNearby;
        private bool dialogueOpen;
        private int dialoguePage;
        private GUIStyle panelStyle;
        private GUIStyle nameStyle;
        private GUIStyle textStyle;
        private GUIStyle buttonStyle;

        private void Awake() { GetComponent<Collider>().isTrigger = true; }

        private void Update()
        {
            if (!playerNearby || SolariaTitleScreen.IsOpen || SolariaPauseMenu.IsPaused) return;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) Interact();
#else
            if (Input.GetKeyDown(KeyCode.E)) Interact();
#endif
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            playerNearby = true;
            dialogueOpen = false;
            SolariaHUD.SetStoryMessage("The Valley Keeper has something to tell you. Approach and press E or tap TALK.");
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            playerNearby = false;
            dialogueOpen = false;
            SolariaHUD.SetStoryMessage(SolariaProgress.StoryComplete
                ? "The valley is bright again. Your adventure is complete!"
                : SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired
                    ? "All five crystals are safe. Follow the golden beacon to the Sun Shrine."
                    : "Explore the valley and follow the golden crystals.");
        }

        private void Interact()
        {
            if (!dialogueOpen) { dialogueOpen = true; dialoguePage = 0; }
            else dialoguePage = (dialoguePage + 1) % 3;
            if (SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired)
                SolariaHUD.SetStoryMessage("The Valley Keeper: The shrine is ready. Follow its golden light and restore Solaria!");
            else
                SolariaHUD.SetStoryMessage("The Valley Keeper: Each crystal holds a color the valley has lost. Find all five, then return to the Sun Shrine.");
        }

        private void OnGUI()
        {
            if (!playerNearby || SolariaTitleScreen.IsOpen || SolariaPauseMenu.IsPaused) return;
            EnsureStyles();
            float width = Mathf.Min(520f, Screen.width - 32f);
            float x = (Screen.width - width) * .5f;
            float y = Screen.height - 172f;
            GUI.Box(new Rect(x, y, width, 132f), GUIContent.none, panelStyle);
            GUI.Label(new Rect(x+18f, y+10f, width-36f, 28f), "THE VALLEY KEEPER", nameStyle);
            string message = SolariaProgress.StoryComplete
                ? "You brought the colors home. Solaria will remember your kindness."
                : SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired
                    ? "The five lights are gathered. Go to the Sun Shrine and awaken its heart."
                    : "The valley has forgotten its colors. Gather the five Sun Crystals and bring their light to the shrine.";
            GUI.Label(new Rect(x+18f, y+42f, width-36f, 48f), message, textStyle);
            string button = dialogueOpen ? "TALK AGAIN" : "TALK  •  E";
            if (GUI.Button(new Rect(x+width-158f, y+94f, 140f, 30f), button, buttonStyle)) Interact();
        }

        private void EnsureStyles()
        {
            if (panelStyle != null) return;
            panelStyle = new GUIStyle(GUI.skin.box);
            Texture2D panel = new Texture2D(1,1); panel.SetPixel(0,0,new Color(.035f,.075f,.12f,.96f)); panel.Apply(); panelStyle.normal.background = panel;
            nameStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f,.82f,.32f) } };
            textStyle = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true, normal = { textColor = Color.white } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 14, fontStyle = FontStyle.Bold };
        }
    }
}