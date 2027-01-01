using UnityEngine;
using Solaria.Core;
using Solaria.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class LoreStone : MonoBehaviour
    {
        private string saveKey, heading, inscription;
        private bool nearby, open;
        private GUIStyle panelStyle, titleStyle, textStyle, buttonStyle;
        public void Initialize(int index, string title, string message)
        {
            saveKey = "solaria_lore_" + index;
            heading = title;
            inscription = message;
        }
        private void Awake() { GetComponent<Collider>().isTrigger = true; }
        private void Update()
        {
            if (!nearby || SolariaTitleScreen.IsOpen || SolariaPauseMenu.IsPaused) return;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ReadStone();
#else
            if (Input.GetKeyDown(KeyCode.E)) ReadStone();
#endif
        }
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            nearby = true;
            SolariaHUD.SetStoryMessage("An ancient inscription waits nearby. Press E or tap READ.");
        }
        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            nearby = false; open = false;
        }
        private void ReadStone()
        {
            open = true;
            PlayerPrefs.SetInt(saveKey, 1);
            PlayerPrefs.Save();
            SolariaHUD.SetStoryMessage(heading + ": " + inscription);
        }
        private void OnGUI()
        {
            if (!nearby || SolariaTitleScreen.IsOpen || SolariaPauseMenu.IsPaused) return;
            EnsureStyles();
            float width = Mathf.Min(480f, Screen.width - 32f);
            float x = (Screen.width-width)*.5f, y = Screen.height-154f;
            GUI.Box(new Rect(x,y,width,112f),GUIContent.none,panelStyle);
            GUI.Label(new Rect(x+16f,y+8f,width-32f,28f),heading,titleStyle);
            string body = open ? inscription : "Weathered symbols cover this old stone. Perhaps it holds a memory of Solaria.";
            GUI.Label(new Rect(x+16f,y+38f,width-32f,38f),body,textStyle);
            if (!open && GUI.Button(new Rect(x+width-124f,y+78f,108f,26f),"READ  •  E",buttonStyle)) ReadStone();
        }
        private void EnsureStyles()
        {
            if (panelStyle != null) return;
            panelStyle = new GUIStyle(GUI.skin.box);
            Texture2D tex = new Texture2D(1,1); tex.SetPixel(0,0,new Color(.035f,.075f,.12f,.96f)); tex.Apply(); panelStyle.normal.background = tex;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize=17, fontStyle=FontStyle.Bold, normal={textColor=new Color(1f,.82f,.32f)} };
            textStyle = new GUIStyle(GUI.skin.label) { fontSize=14, wordWrap=true, normal={textColor=Color.white} };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize=13, fontStyle=FontStyle.Bold };
        }
    }
}