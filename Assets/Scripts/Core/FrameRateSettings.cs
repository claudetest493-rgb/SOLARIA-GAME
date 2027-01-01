using UnityEngine;

namespace Solaria.Core
{
    public sealed class FrameRateSettings : MonoBehaviour
    {
        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = Application.isMobilePlatform ? 2 : 4;
            QualitySettings.shadowDistance = Application.isMobilePlatform ? 35f : 65f;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.streamingMipmapsActive = true;
        }
    }
}
