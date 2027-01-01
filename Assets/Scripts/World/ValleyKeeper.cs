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
        private bool playerNearby, dialogueOpen;
        private int dialoguePage;
        private Vector3 homePosition;
        private float idlePhase;
        private GUIStyle panelStyle, nameStyle, textStyle, buttonStyle;
        private void Awake() { GetComponent<Collider>().isTrigger = true; homePosition = transform.position; idlePhase = Random.Range(0f, 6.28f); }
        private void Update()
        {
            transform.position = homePosition + Vector3.up * (Mathf.Sin(Time.time * 1.4f + idlePhase) * .045f);
            if (playerNearby)
            {
                GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject != null)
                {
                    Vector3 look = playerObject.transform.position - transform.position; look.y = 0f;
                    if (look.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(look), Time.deltaTime * 3f);
                }
            }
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
            playerNearby = true; dialogueOpen = false; dialoguePage = 0;
            SolariaHUD.SetStoryMessage("The Valley Keeper has something to tell you. Press E or tap TALK.");
        }
        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            playerNearby = false; dialogueOpen = false;
            SolariaHUD.SetStoryMessage(SolariaProgress.StoryComplete ? "The valley is bright again. Your adventure is complete!" : SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired ? "All five crystals are safe. Follow the golden beacon to the Sun Shrine." : "Explore the valley and follow the golden crystals.");
        }
        private void Interact()
        {
            if (!dialogueOpen) { dialogueOpen = true; dialoguePage = 0; }
            else dialoguePage = (dialoguePage + 1) % 3;
            SolariaHUD.SetStoryMessage("The Valley Keeper: " + GetDialogueText());
        }
        private string GetDialogueText()
        {
            if (SolariaProgress.StoryComplete)
                return dialoguePage == 0 ? "You brought the colors home. Solaria will remember your kindness." : dialoguePage == 1 ? "The river shines, the flowers bloom, and the old paths are bright again." : "Rest here whenever you need. The valley is yours to explore.";
            if (SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired)
                return dialoguePage == 0 ? "The five lights are gathered. Go to the Sun Shrine and awaken its heart." : dialoguePage == 1 ? "Follow the golden beacon beyond the old stone path. The shrine waits for you." : "Stand within the shrine's light. The colors will return when you reach its heart.";
            return dialoguePage == 0 ? "The valley has forgotten its colors. Gather the five Sun Crystals and bring their light to the shrine." : dialoguePage == 1 ? "One crystal rests beside the pond. Another glows near the old arch." : "Listen for their chime and watch for their golden sparkle. Every crystal is important.";
        }
        private void OnGUI()
        {
            if (!playerNearby || SolariaTitleScreen.IsOpen || SolariaPauseMenu.IsPaused) return;
            EnsureStyles();
            float width = Mathf.Min(520f, Screen.width - 32f); float x = (Screen.width-width)*.5f; float y = Screen.height-172f;
            GUI.Box(new Rect(x,y,width,132f),GUIContent.none,panelStyle);
            GUI.Label(new Rect(x+18f,y+10f,width-36f,28f),"THE VALLEY KEEPER",nameStyle);
            GUI.Label(new Rect(x+18f,y+42f,width-36f,48f),GetDialogueText(),textStyle);
            if (GUI.Button(new Rect(x+width-158f,y+94f,140f,30f),dialogueOpen ? "TALK AGAIN" : "TALK  •  E",buttonStyle)) Interact();
        }
        private void EnsureStyles()
        {
            if (panelStyle != null) return;
            panelStyle = new GUIStyle(GUI.skin.box);
            Texture2D panel = new Texture2D(1,1); panel.SetPixel(0,0,new Color(.035f,.075f,.12f,.96f)); panel.Apply(); panelStyle.normal.background = panel;
            nameStyle = new GUIStyle(GUI.skin.label) { fontSize=18, fontStyle=FontStyle.Bold, normal={textColor=new Color(1f,.82f,.32f)} };
            textStyle = new GUIStyle(GUI.skin.label) { fontSize=15, wordWrap=true, normal={textColor=Color.white} };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize=14, fontStyle=FontStyle.Bold };
        }
    }
}