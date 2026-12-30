
using UnityEngine;

namespace ClassicMobile.Frameworks.Core
{
    public static class ClassicGameConfig
    {
        public const string GameName = "CLASSIC MOBILE";
        public const string GameVersion = "1.0.0";
        public const string Developer = "HAMA⚡VIP";
        public const string DeveloperTelegram = "@H4M4xIOS";

        public const int TargetFrameRate = 60;
        public const int HighFrameRate = 120;

        public static class Graphics
        {
            public const int FullHDWidth = 1920;
            public const int FullHDHeight = 1080;
            public const int HDWidth = 1280;
            public const int HDHeight = 720;

            public const bool AntiAliasing = true;
            public const bool Shadows = true;
            public const bool VSync = false;
            public const int AnisotropicLevel = 8;
        }

        public static class Player
        {
            public const int MaximumPlayers = 250;
            public const float DefaultHealth = 100f;
            public const float DefaultSpeed = 5f;
            public const float SprintSpeed = 8f;
            public const int DefaultLevel = 1;
            public const int StartingMoney = 250000;
        }

        public static class Online
        {
            public const bool MultiplayerEnabled = true;
            public const bool FriendsEnabled = true;
            public const int MaximumTeamPlayers = 4;
            public const int MaximumFriends = 100;
            public const bool ServerAuthoritative = true;
        }

        public static class Inventory
        {
            public const int MaximumItems = 500;
            public const int MaximumBackpackCapacity = 250;
            public const bool HelmetEnabled = true;
            public const bool BackpackEnabled = true;
            public const bool VestEnabled = true;
            public const bool WeaponEnabled = true;
        }

        public static class Ranking
        {
            public const int PointsPerStage = 100;
            public const int StagesPerRank = 3;
            public const int TotalStagesBeforeConqueror = 15;

            public static readonly string[] RankNames =
            {
                "Bronze",
                "Gold",
                "Platinum",
                "Diamond",
                "Crown",
                "Ace",
                "Ace Master",
                "Ace Dominator",
                "Conqueror"
            };
        }

        public static class Audio
        {
            public const bool MusicEnabled = true;
            public const float DefaultMusicVolume = 0.5f;
            public const float DefaultSoundVolume = 0.8f;
        }

        public static class Language
        {
            public const string DefaultLanguage = "ku";
            public const bool KurdishSupported = true;
            public const bool EnglishSupported = true;
            public const bool ArabicSupported = true;
        }

        public static class Money
        {
            public const string CurrencySymbol = "$";
            public const int InitialBalance = 250000;
            public const bool ServerControlled = true;
        }

        public static void Initialize()
        {
            UnityEngine.Application.targetFrameRate = TargetFrameRate;

            QualitySettings.vSyncCount = Graphics.VSync ? 1 : 0;

            QualitySettings.antiAliasing =
                Graphics.AntiAliasing ? 4 : 0;

            QualitySettings.anisotropicFiltering =
                AnisotropicFiltering.Enable;

            UnityEngine.Debug.Log(
                GameName + " " + GameVersion + " Initialized"
            );
        }

        public static void SetLowGraphics()
        {
            QualitySettings.SetQualityLevel(0);
            UnityEngine.Application.targetFrameRate = 30;
        }

        public static void SetMediumGraphics()
        {
            QualitySettings.SetQualityLevel(2);
            UnityEngine.Application.targetFrameRate = 60;
        }

        public static void SetHighGraphics()
        {
            QualitySettings.SetQualityLevel(4);
            UnityEngine.Application.targetFrameRate = 60;
        }

        public static void SetUltraGraphics()
        {
            QualitySettings.SetQualityLevel(5);
            UnityEngine.Application.targetFrameRate = 120;
        }

        public static string GetGameInformation()
        {
            return GameName + "\n" +
                   "Version: " + GameVersion + "\n" +
                   "Developer: " + Developer + "\n" +
                   "Telegram: " + DeveloperTelegram;
        }

        public static bool IsSupportedPlatform()
        {
            return
                UnityEngine.Application.platform ==
                    RuntimePlatform.Android ||

                UnityEngine.Application.platform ==
                    RuntimePlatform.IPhonePlayer ||

                UnityEngine.Application.isEditor;
        }
    }
}
