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
            float height = Mathf.Min(390f, Screen.height - 24f);
            Rect panel = new Rect((Screen.width-width)*.5f, (Screen.height-height)*.5f, width, height);
            GUI.Box(panel, GUIContent.none, panelStyle);
            GUI.Label(new Rect(panel.x+24f, panel.y+height*.07f, width-48f, height*.19f), "SOLARIA", titleStyle);
            GUI.Label(new Rect(panel.x+24f, panel.y+height*.28f, width-48f, height*.1f), "THE LOST COLORS", subtitleStyle);
            GUI.Label(new Rect(panel.x+42f, panel.y+height*.41f, width-84f, height*.2f), "A quiet valley has lost its light. Find five Sun Crystals, meet the Valley Keeper, and awaken the ancient shrine.", hintStyle);
            if (GUI.Button(new Rect(panel.x+width*.2f, panel.y+height*.65f, width*.6f, height*.16f), "START ADVENTURE", buttonStyle)) { IsOpen = false; Time.timeScale = 1f; }
            string controls = Application.isMobilePlatform ? "Move with the left joystick • Look on the right • Jump and run" : "WASD move • Space jump • Shift run • Right mouse look • Esc pause";
            GUI.Label(new Rect(panel.x+22f, panel.y+height*.83f, width-44f, height*.12f), controls, hintStyle);
        }
        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.height / 8, 28, 52), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f,.82f,.3f) } };
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.height / 18, 16, 22), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(.7f,.88f,1f) } };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Clamp(Screen.height / 16, 18, 24), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Clamp(Screen.height / 24, 12, 16), wordWrap = true, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            panelStyle = new GUIStyle(GUI.skin.box);
            Texture2D texture = new Texture2D(1,1); texture.SetPixel(0,0,new Color(.035f,.075f,.12f,.96f)); texture.Apply(); panelStyle.normal.background = texture;
        }
        private void OnDestroy() { if (IsOpen) Time.timeScale = 1f; IsOpen = false; }
    }
}