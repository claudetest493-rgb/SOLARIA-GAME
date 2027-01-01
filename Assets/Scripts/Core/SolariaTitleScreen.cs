using UnityEngine;

namespace Solaria.Core
{
    public sealed class SolariaTitleScreen : MonoBehaviour
    {
        public static bool IsOpen { get; private set; }
        private GUIStyle titleStyle, subtitleStyle, buttonStyle, panelStyle, hintStyle;
        private void Awake() { IsOpen = true; SolariaPauseMenu.Resume(); Time.timeScale = 0f; }
        private void OnGUI()
        {
            if (!IsOpen) return;
            EnsureStyles();
            float width = Mathf.Min(620f, Screen.width - 32f);
            float height = 390f;
            Rect panel = new Rect((Screen.width-width)*.5f, (Screen.height-height)*.5f, width, height);
            GUI.Box(panel, GUIContent.none, panelStyle);
            GUI.Label(new Rect(panel.x+24f, panel.y+36f, width-48f, 76f), "SOLARIA", titleStyle);
            GUI.Label(new Rect(panel.x+24f, panel.y+112f, width-48f, 36f), "THE LOST COLORS", subtitleStyle);
            GUI.Label(new Rect(panel.x+42f, panel.y+166f, width-84f, 62f), "A quiet valley has lost its light. Find five Sun Crystals, meet the Valley Keeper, and awaken the ancient shrine.", hintStyle);
            if (GUI.Button(new Rect(panel.x+width*.2f, panel.y+250f, width*.6f, 62f), "START ADVENTURE", buttonStyle)) { IsOpen = false; Time.timeScale = 1f; }
            string controls = Application.isMobilePlatform ? "Move with the left joystick • Look on the right • Jump and run" : "WASD move • Space jump • Shift run • Right mouse look • Esc pause";
            GUI.Label(new Rect(panel.x+22f, panel.y+326f, width-44f, 34f), controls, hintStyle);
        }
        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 52, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f,.82f,.3f) } };
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(.7f,.88f,1f) } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = true, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            panelStyle = new GUIStyle(GUI.skin.box);
            Texture2D texture = new Texture2D(1,1); texture.SetPixel(0,0,new Color(.035f,.075f,.12f,.96f)); texture.Apply(); panelStyle.normal.background = texture;
        }
        private void OnDestroy() { if (IsOpen) Time.timeScale = 1f; IsOpen = false; }
    }
}