using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Solaria.Player;
using Solaria.CameraSystem;
using Solaria.Core;

namespace Solaria.UI
{
    public sealed class MobileTouchControls : MonoBehaviour
    {
        private ThirdPersonController player;
        private ThirdPersonCameraFollow cameraFollow;
        private RectTransform stickBase;
        private RectTransform stickKnob;
        private Vector2 stickCenter;
        private int stickPointer = int.MinValue;
        private int lookPointer = int.MinValue;
        private Vector2 lastLookPosition;
        private const float StickRadius = 78f;

        public void Initialize(ThirdPersonController controller, ThirdPersonCameraFollow follow)
        {
            player = controller;
            cameraFollow = follow;
            BuildCanvas();
        }

        private void BuildCanvas()
        {
            var canvasObject = new GameObject("Mobile Controls Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = .5f;

            var lookArea = MakeImage("Look Touch Area", canvasObject.transform, new Vector2(.42f, 0f), new Vector2(1f, 1f), Vector2.zero, new Color(1f, 1f, 1f, .001f));
            var lookHandler = lookArea.gameObject.AddComponent<LookEvents>();
            lookHandler.Setup(this);
            lookArea.rectTransform.offsetMin = Vector2.zero;
            lookArea.rectTransform.offsetMax = Vector2.zero;

            var baseImage = MakeImage("Move Joystick", canvasObject.transform, Vector2.zero, Vector2.zero, new Vector2(190f, 190f), new Color(.05f, .08f, .12f, .38f));
            stickBase = baseImage.rectTransform;
            var knob = MakeImage("Joystick Knob", stickBase, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(78f, 78f), new Color(1f, .83f, .35f, .72f));
            stickKnob = knob.rectTransform;
            var stickHandler = baseImage.gameObject.AddComponent<JoystickEvents>();
            stickHandler.Setup(this);

            var jumpButton = MakeImage("Jump Button", canvasObject.transform, new Vector2(.88f, .2f), new Vector2(.88f, .2f), new Vector2(118f, 118f), new Color(.95f, .72f, .2f, .72f));
            var jumpLabel = new GameObject("JUMP", typeof(RectTransform), typeof(Text));
            jumpLabel.transform.SetParent(jumpButton.transform, false);
            var jumpText = jumpLabel.GetComponent<Text>();
            jumpText.text = "JUMP"; jumpText.alignment = TextAnchor.MiddleCenter; jumpText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); jumpText.fontSize = 24; jumpText.color = Color.white;
            jumpLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(118f, 118f);
            var jumpEvents = jumpButton.gameObject.AddComponent<AbilityEvents>(); jumpEvents.Setup(this, true);

            var sprintButton = MakeImage("Sprint Button", canvasObject.transform, new Vector2(.75f, .12f), new Vector2(.75f, .12f), new Vector2(100f, 76f), new Color(.16f, .52f, .8f, .72f));
            var sprintLabel = new GameObject("RUN", typeof(RectTransform), typeof(Text));
            sprintLabel.transform.SetParent(sprintButton.transform, false);
            var sprintText = sprintLabel.GetComponent<Text>();
            sprintText.text = "RUN"; sprintText.alignment = TextAnchor.MiddleCenter; sprintText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); sprintText.fontSize = 20; sprintText.color = Color.white;
            sprintLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 76f);
            var sprintEvents = sprintButton.gameObject.AddComponent<AbilityEvents>(); sprintEvents.Setup(this, false);

            var pauseButton = MakeImage("Pause Button", canvasObject.transform, new Vector2(.94f, .9f), new Vector2(.94f, .9f), new Vector2(108f, 64f), new Color(.08f, .16f, .24f, .78f));
            var pauseLabel = new GameObject("PAUSE", typeof(RectTransform), typeof(Text));
            pauseLabel.transform.SetParent(pauseButton.transform, false);
            var pauseText = pauseLabel.GetComponent<Text>();
            pauseText.text = "PAUSE"; pauseText.alignment = TextAnchor.MiddleCenter; pauseText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); pauseText.fontSize = 20; pauseText.color = Color.white;
            pauseLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(108f, 64f);
            pauseButton.gameObject.AddComponent<PauseEvents>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var eventObject = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
                eventObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
                eventObject.AddComponent<StandaloneInputModule>();
#endif
            }
        }

        private Image MakeImage(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 size, Color color)
        {
            var go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = size;
            if (anchorMin == Vector2.zero && anchorMax == Vector2.zero)
                rect.anchoredPosition = new Vector2(150f, 150f);
            go.GetComponent<Image>().color = color;
            return go.GetComponent<Image>();
        }

        private void BeginStick(PointerEventData eventData)
        {
            stickPointer = eventData.pointerId;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(stickBase, eventData.position, eventData.pressEventCamera, out stickCenter);
            UpdateStick(eventData);
        }

        private void UpdateStick(PointerEventData eventData)
        {
            if (eventData.pointerId != stickPointer) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(stickBase, eventData.position, eventData.pressEventCamera, out var local);
            Vector2 delta = Vector2.ClampMagnitude(local - stickCenter, StickRadius);
            stickKnob.anchoredPosition = delta;
            player?.SetMoveInput(delta / StickRadius);
        }

        private void EndStick(PointerEventData eventData)
        {
            if (eventData.pointerId != stickPointer) return;
            stickPointer = int.MinValue;
            stickKnob.anchoredPosition = Vector2.zero;
            player?.SetMoveInput(Vector2.zero);
        }

        private void BeginLook(PointerEventData eventData)
        {
            lookPointer = eventData.pointerId;
            lastLookPosition = eventData.position;
        }

        private void UpdateLook(PointerEventData eventData)
        {
            if (eventData.pointerId != lookPointer) return;
            Vector2 delta = eventData.position - lastLookPosition;
            lastLookPosition = eventData.position;
            cameraFollow?.AddLookInput(delta);
        }

        private void EndLook(PointerEventData eventData)
        {
            if (eventData.pointerId == lookPointer) lookPointer = int.MinValue;
        }

        public sealed class PauseEvents : MonoBehaviour, IPointerDownHandler
        {
            public void OnPointerDown(PointerEventData e) { SolariaPauseMenu.Toggle(); }
        }

        public sealed class AbilityEvents : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
        {
            private MobileTouchControls owner;
            private bool jump;
            public void Setup(MobileTouchControls value, bool isJump) { owner = value; jump = isJump; }
            public void OnPointerDown(PointerEventData e) { if (jump) owner.player?.RequestJump(); else owner.player?.SetSprint(true); }
            public void OnPointerUp(PointerEventData e) { if (!jump) owner.player?.SetSprint(false); }
        }

        public sealed class JoystickEvents : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            private MobileTouchControls owner;
            public void Setup(MobileTouchControls value) { owner = value; }
            public void OnPointerDown(PointerEventData e) { owner.BeginStick(e); }
            public void OnDrag(PointerEventData e) { owner.UpdateStick(e); }
            public void OnPointerUp(PointerEventData e) { owner.EndStick(e); }
        }

        public sealed class LookEvents : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
        {
            private MobileTouchControls owner;
            public void Setup(MobileTouchControls value) { owner = value; }
            public void OnPointerDown(PointerEventData e) { owner.BeginLook(e); }
            public void OnDrag(PointerEventData e) { owner.UpdateLook(e); }
            public void OnPointerUp(PointerEventData e) { owner.EndLook(e); }
        }
    }
}
