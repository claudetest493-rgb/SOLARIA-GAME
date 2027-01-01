using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Solaria.Core
{
    public sealed class SolariaPauseMenu : MonoBehaviour
    {
        public static bool IsPaused { get; private set; }
        private GUIStyle titleStyle;
        private GUIStyle buttonStyle;
        private GUIStyle panelStyle;

        public static void Toggle()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
        }

        public static void Resume()
        {
            IsPaused = false;
            Time.timeScale = 1f;
        }

        private void Update()
        {
            if (SolariaTitleScreen.IsOpen) return;
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Toggle();
#else
            if (Input.GetKeyDown(KeyCode.Escape))
                Toggle();
#endif
        }

        private void OnGUI()
        {
            if (!IsPaused) return;
            EnsureStyles();
            float width = 340f;
            float height = 260f;
            Rect panel = new Rect((Screen.width-width)*.5f,(Screen.height-height)*.5f,width,height);
            GUI.Box(panel,GUIContent.none,panelStyle);
            GUI.Label(new Rect(panel.x+20,panel.y+24,width-40,48),"PAUSED",titleStyle);
            if(GUI.Button(new Rect(panel.x+42,panel.y+88,width-84,50),"RESUME",buttonStyle))
                Resume();
            string soundLabel = SolariaAudio.Muted ? "SOUND: OFF" : "SOUND: ON";
            if(GUI.Button(new Rect(panel.x+42,panel.y+148,width-84,44),soundLabel,buttonStyle))
                SolariaAudio.ToggleMute();
            GUI.Label(new Rect(panel.x+24,panel.y+210,width-48,30),"Your adventure is safely paused.",GUI.skin.label);
        }

        private void EnsureStyles()
        {
            if(titleStyle!=null)return;
            titleStyle=new GUIStyle(GUI.skin.label){fontSize=28,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter,normal={textColor=new Color(1f,.82f,.32f)}};
            buttonStyle=new GUIStyle(GUI.skin.button){fontSize=20,fontStyle=FontStyle.Bold};
            panelStyle=new GUIStyle(GUI.skin.box);
            var texture=new Texture2D(1,1);
            texture.SetPixel(0,0,new Color(.04f,.08f,.13f,.96f));
            texture.Apply();
            panelStyle.normal.background=texture;
        }

        private void OnDestroy(){Resume();}
    }
}