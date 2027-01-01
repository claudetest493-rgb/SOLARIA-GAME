using System;
using UnityEngine;

namespace Solaria.Core
{
    public static class SolariaProgress
    {
        public const int CrystalsRequired = 5;
        public static int Crystals { get; private set; }
        public static bool StoryComplete { get; private set; }
        public static event Action<int> OnCrystalsChanged;

        public static void AddCrystal()
        {
            Crystals = Mathf.Min(Crystals + 1, CrystalsRequired);
            Save();
            OnCrystalsChanged?.Invoke(Crystals);
        }

        public static void Load()
        {
            Crystals = PlayerPrefs.GetInt("solaria_crystals", 0);
            StoryComplete = PlayerPrefs.GetInt("solaria_story_complete", 0) == 1;
            OnCrystalsChanged?.Invoke(Crystals);
        }

        public static void CompleteStory()
        {
            StoryComplete = true;
            PlayerPrefs.SetInt("solaria_story_complete", 1);
            Save();
        }

        private static void Save()
        {
            PlayerPrefs.SetInt("solaria_crystals", Crystals);
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            Crystals = 0;
            StoryComplete = false;
            PlayerPrefs.SetInt("solaria_story_complete", 0);
            Save();
            OnCrystalsChanged?.Invoke(Crystals);
        }
    }
}
