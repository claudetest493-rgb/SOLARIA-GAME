using System;
using UnityEngine;

namespace Solaria.Core
{
    public static class SolariaProgress
    {
        public const int CrystalsRequired = 5;
        private const string CrystalMaskKey = "solaria_crystal_mask";
        private static int crystalMask;
        public static int Crystals { get; private set; }
        public static bool StoryComplete { get; private set; }
        public static event Action<int> OnCrystalsChanged;

        public static bool IsCrystalCollected(int index)
        {
            return index >= 0 && index < CrystalsRequired && (crystalMask & (1 << index)) != 0;
        }

        public static bool AddCrystal(int index)
        {
            if (index < 0 || index >= CrystalsRequired || IsCrystalCollected(index))
                return false;

            crystalMask |= 1 << index;
            Crystals = Mathf.Min(Crystals + 1, CrystalsRequired);
            Save();
            OnCrystalsChanged?.Invoke(Crystals);
            return true;
        }

        public static void Load()
        {
            Crystals = Mathf.Clamp(PlayerPrefs.GetInt("solaria_crystals", 0), 0, CrystalsRequired);
            StoryComplete = PlayerPrefs.GetInt("solaria_story_complete", 0) == 1;
            crystalMask = PlayerPrefs.GetInt(CrystalMaskKey, 0) & ((1 << CrystalsRequired) - 1);
            if (Crystals >= CrystalsRequired)
                crystalMask = (1 << CrystalsRequired) - 1;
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
            PlayerPrefs.SetInt(CrystalMaskKey, crystalMask);
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            Crystals = 0;
            crystalMask = 0;
            StoryComplete = false;
            PlayerPrefs.SetInt("solaria_story_complete", 0);
            Save();
            OnCrystalsChanged?.Invoke(Crystals);
        }
    }
}