using UnityEngine;
using Solaria.Core;

namespace Solaria.UI
{
    public sealed class SolariaHUD : MonoBehaviour
    {
        private static string storyMessage = "Welcome to Solaria! Find the five Sun Crystals.";
        public static void SetStoryMessage(string message) { storyMessage = message; }
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle panelStyle;

        private void OnEnable()
        {
            SolariaProgress.OnCrystalsChanged += OnProgressChanged;
        }

        private void OnDisable()
        {
            SolariaProgress.OnCrystalsChanged -= OnProgressChanged;
        }

        private void OnProgressChanged(int count) { }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, 0.8f, 1.5f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
            GUI.Box(new Rect(18, 18, 330, 112), GUIContent.none, panelStyle);
            GUI.Label(new Rect(34, 27, 300, 38), "SOLARIA  •  THE LOST COLORS", titleStyle);
            string objective = SolariaProgress.StoryComplete ? "Quest: The Lost Colors restored!" : (SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired ? "Quest: Reach the Sun Shrine" : "Quest: Find the five Sun Crystals");
            GUI.Label(new Rect(34, 66, 300, 30), objective, bodyStyle);
            GUI.Label(new Rect(34, 92, 300, 28), $"Crystals: {SolariaProgress.Crystals}/{SolariaProgress.CrystalsRequired}", bodyStyle);
            GUI.Box(new Rect(18, 140, 510, 72), GUIContent.none, panelStyle);
            GUI.Label(new Rect(34, 149, 480, 54), storyMessage, bodyStyle);

            if (SolariaProgress.StoryComplete)
            {
                GUI.Box(new Rect(18, 220, 460, 56), GUIContent.none, panelStyle);
                GUI.Label(new Rect(34, 229, 430, 38), "STORY COMPLETE — SOLARIA RESTORED!", titleStyle);
            }

            GUI.matrix = Matrix4x4.identity;
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 19, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1f, .88f, .42f) } };
            bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, normal = { textColor = Color.white } };
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = MakeTexture(new Color(.08f, .12f, .18f, .82f));
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
