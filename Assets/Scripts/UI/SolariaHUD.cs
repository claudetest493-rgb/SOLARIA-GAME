using UnityEngine;
using Solaria.Core;

namespace Solaria.UI
{
    public sealed class SolariaHUD : MonoBehaviour
    {
        private static string storyMessage = "Welcome to Solaria! Find the five Sun Crystals.";
        private static Transform playerTarget;
        private static Transform shrineTarget;
        public static void SetStoryMessage(string message) { storyMessage = message; }
        public static void SetQuestTargets(Transform player, Transform shrine)
        {
            playerTarget = player;
            shrineTarget = shrine;
        }

        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle panelStyle;
        private GUIStyle smallStyle;

        private void OnEnable() { SolariaProgress.OnCrystalsChanged += OnProgressChanged; }
        private void OnDisable() { SolariaProgress.OnCrystalsChanged -= OnProgressChanged; }
        private void OnProgressChanged(int count)
        {
            if (SolariaProgress.StoryComplete) return;
            storyMessage = count >= SolariaProgress.CrystalsRequired
                ? "All five Sun Crystals are gathered. Follow the glowing beacon to the Sun Shrine!"
                : $"Sun Crystal found! {count} of {SolariaProgress.CrystalsRequired} collected. Keep exploring the valley.";
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.width / 900f, .8f, 1.35f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
            GUI.Box(new Rect(18, 18, 350, 120), GUIContent.none, panelStyle);
            GUI.Label(new Rect(34, 25, 320, 34), "SOLARIA  •  THE LOST COLORS", titleStyle);
            string objective = SolariaProgress.StoryComplete
                ? "Quest: The Lost Colors restored!"
                : (SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired
                    ? "Quest: Reach the Sun Shrine"
                    : "Quest: Find the five Sun Crystals");
            GUI.Label(new Rect(34, 62, 320, 27), objective, bodyStyle);
            GUI.Label(new Rect(34, 91, 320, 27), $"Sun Crystals: {SolariaProgress.Crystals}/{SolariaProgress.CrystalsRequired}", bodyStyle);
            int memories = PlayerPrefs.GetInt("solaria_lore_0", 0) + PlayerPrefs.GetInt("solaria_lore_1", 0) + PlayerPrefs.GetInt("solaria_lore_2", 0);
            GUI.Label(new Rect(34, 116, 320, 22), $"Ancient memories discovered: {memories}/3", smallStyle);

            GUI.Box(new Rect(18, 148, 520, 82), GUIContent.none, panelStyle);
            GUI.Label(new Rect(34, 157, 488, 64), storyMessage, bodyStyle);

            if (!SolariaProgress.StoryComplete &&
                SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired &&
                playerTarget != null && shrineTarget != null)
            {
                float distance = Vector3.Distance(playerTarget.position, shrineTarget.position);
                Vector3 direction = shrineTarget.position - playerTarget.position;
                float angle = Vector3.SignedAngle(playerTarget.forward, direction, Vector3.up);
                string guide = angle > 25f ? "TURN RIGHT" : angle < -25f ? "TURN LEFT" : "AHEAD";
                GUI.Label(new Rect(34, 236, 460, 28), $"Sun Shrine: {guide}  •  {distance:0} m", smallStyle);
            }

            if (SolariaProgress.StoryComplete)
            {
                GUI.Box(new Rect(18, 238, 480, 62), GUIContent.none, panelStyle);
                GUI.Label(new Rect(34, 248, 448, 42), "STORY COMPLETE — SOLARIA RESTORED!", titleStyle);
            }

            string controls = Application.isMobilePlatform
                ? "LEFT JOYSTICK: MOVE     RIGHT SIDE: LOOK     JUMP / RUN     PAUSE"
                : "WASD: MOVE     SPACE: JUMP     SHIFT: RUN     RIGHT MOUSE: LOOK     ESC: PAUSE";
            float logicalHeight = Screen.height / scale;
            GUI.Label(new Rect(20, logicalHeight - 38, 1000, 28), controls, smallStyle);
            GUI.matrix = Matrix4x4.identity;
        }

        private void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(1f, .88f, .42f) }
            };
            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16, wordWrap = true,
                normal = { textColor = Color.white }
            };
            smallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14, fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(.7f, .9f, 1f) }
            };
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = MakeTexture(new Color(.08f, .12f, .18f, .84f));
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