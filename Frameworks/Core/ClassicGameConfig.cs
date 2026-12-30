
using UnityEngine;
using System;

namespace ClassicMobile.Frameworks.Core
{
    public static class ClassicGameConfig
    {
        // =====================================
        // GAME INFORMATION
        // =====================================

        public const string GameName = "CLASSIC MOBILE";
        public const string GameVersion = "1.0.0";
        public const string Developer = "HAMA⚡VIP";
        public const string DeveloperTelegram = "@H4M4xIOS";
        public const string TelegramLabel = "Telegram 👇";

        public const string WelcomeMessage =
            "بەخێربێن بۆ یارییەکە";

        public const string KurdishName =
            "کلاسیک مۆبایل";

        // =====================================
        // GAME PLATFORM
        // =====================================

        public const bool AndroidSupported = true;
        public const bool IOSSupported = true;
        public const bool MobileGame = true;

        public const int TargetFrameRate = 60;
        public const int HighFrameRate = 120;

        // =====================================
        // GRAPHICS SETTINGS
        // =====================================

        public static class Graphics
        {
            public const int FullHDWidth = 1920;
            public const int FullHDHeight = 1080;

            public const int HDWidth = 1280;
            public const int HDHeight = 720;

            public const int UltraWidth = 2560;
            public const int UltraHeight = 1440;

            public const int TextureQuality = 0;

            public const bool AntiAliasing = true;
            public const bool Shadows = true;
            public const bool Bloom = true;
            public const bool AmbientOcclusion = true;
            public const bool VSync = false;

            public const int AnisotropicLevel = 8;
            public const int ShadowResolution = 2048;

            public const float RenderScale = 1.0f;
            public const float ViewDistance = 1.0f;
        }

        // =====================================
        // PLAYER SETTINGS
        // =====================================

        public static class Player
        {
            public const int MaximumPlayers = 250;

            public const float DefaultHealth = 100f;
            public const float MaximumHealth = 100f;

            public const float DefaultSpeed = 5f;
            public const float SprintSpeed = 8f;

            public const float JumpHeight = 2f;

            public const int DefaultLevel = 1;
            public const int StartingMoney = 250000;

            public const bool AllowCustomization = true;
            public const bool AllowHairCustomization = true;
            public const bool AllowFaceCustomization = true;
            public const bool AllowOutfitCustomization = true;
        }

        // =====================================
        // ONLINE SETTINGS
        // =====================================

        public static class Online
        {
            public const bool MultiplayerEnabled = true;
            public const bool FriendsEnabled = true;
            public const bool TeamEnabled = true;

            public const int MaximumTeamPlayers = 4;
            public const int MaximumFriends = 100;

            public const int ConnectionTimeout = 30;
            public const int ReconnectAttempts = 5;

            public const bool RequireServerValidation = true;
            public const bool ServerAuthoritative = true;
        }

        // =====================================
        // INVENTORY SETTINGS
        // =====================================

        public static class Inventory
        {
            public const bool Enabled = true;

            public const int MaximumItems = 500;
            public const int MaximumBackpackCapacity = 250;

            public const bool HelmetEnabled = true;
            public const bool BackpackEnabled = true;
            public const bool VestEnabled = true;
            public const bool WeaponEnabled = true;
            public const bool OutfitEnabled = true;

            public const bool HairEnabled = true;
            public const bool FaceEnabled = true;
        }

        // =====================================
        // LOOT AND CRATES
        // =====================================

        public static class Loot
        {
            public const bool CratesEnabled = true;
            public const bool DeathLootEnabled = true;

            public const int MaximumLootItems = 100;

            public const bool ServerRandomLoot = true;
            public const bool InstantInventorySync = true;

            public const float CommonChance = 60f;
            public const float RareChance = 25f;
            public const float EpicChance = 10f;
            public const float LegendaryChance = 5f;
        }

        // =====================================
        // RANKING SETTINGS
        // =====================================

        public static class Ranking
        {
            public const bool Enabled = true;

            public const int PointsPerStage = 100;
            public const int StagesPerRank = 3;

            public const int TotalStagesBeforeConqueror = 15;

            public const int KillPoints = 10;
            public const int VictoryPoints = 50;
            public const int TopFivePoints = 25;
            public const int TopTenPoints = 10;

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

        // =====================================
        // MATCH SETTINGS
        // =====================================

        public static class Match
        {
            public const int MaximumPlayers = 250;

            public const int MinimumPlayers = 2;

            public const int DefaultMatchDuration = 1800;

            public const bool SafeZoneEnabled = true;
            public const bool AirDropEnabled = true;
            public const bool SpectatorEnabled = true;

            public const bool MatchRewardsEnabled = true;
        }

        // =====================================
        // MONEY SETTINGS
        // =====================================

        public static class Money
        {
            public const string CurrencySymbol = "$";

            public const int InitialBalance = 250000;

            public const bool ServerControlled = true;
            public const bool SaveTransactions = true;
        }

        // =====================================
        // AUDIO SETTINGS
        // =====================================

        public static class Audio
        {
            public const bool MusicEnabled = true;
            public const bool SoundEffectsEnabled = true;
            public const bool VoiceChatEnabled = true;

            public const float DefaultMusicVolume = 0.7f;
            public const float DefaultSoundVolume = 0.8f;
            public const float DefaultVoiceVolume = 1.0f;
        }

        // =====================================
        // LANGUAGE SETTINGS
        // =====================================

        public static class Language
        {
            public const string DefaultLanguage = "ku";

            public const bool KurdishSupported = true;
            public const bool EnglishSupported = true;
            public const bool ArabicSupported = true;

            public const bool RightToLeft = true;
        }

        // =====================================
        // SECURITY SETTINGS
        // =====================================

        public static class Security
        {
            public const bool ServerValidation = true;
            public const bool ValidatePurchases = true;
            public const bool ValidateRewards = true;
            public const bool ValidateRankPoints = true;

            public const bool PreventDuplicateRewards = true;
            public const bool PreventClientMoneyChanges = true;
        }

        // =====================================
        // APPLICATION SETTINGS
        // =====================================

        public static class Application
        {
            public const bool AutoSave = true;
            public const bool CloudSave = true;

            public const bool ShowStartupScreen = true;
            public const bool ShowDeveloperInfo = true;

            public const float StartupDuration = 4f;
        }

        // =====================================
        // DEVICE SETTINGS
        // =====================================

        public static class Device
        {
            public const bool MobileOptimization = true;
            public const bool AdaptiveGraphics = true;

            public const int LowMemoryThresholdMB = 2048;
            public const int HighMemoryThresholdMB = 6144;
        }

        // =====================================
        // DEBUG SETTINGS
        // =====================================

        public static class Debug
        {
            public const bool DebugMode = false;
            public const bool ShowFPS = false;
            public const bool ShowNetworkInfo = false;
            public const bool ShowPlayerCoordinates = false;
        }

        // =====================================
        // INITIALIZATION
        // =====================================

        public static void Initialize()
        {
            Application.targetFrameRate = TargetFrameRate;

            QualitySettings.vSyncCount =
                Graphics.VSync ? 1 : 0;

            QualitySettings.antiAliasing =
                Graphics.AntiAliasing ? 4 : 0;

            Debug.Log(
                GameName + " " +
                GameVersion + " Initialized"
            );
        }

        // =====================================
        // GRAPHICS PRESETS
        // =====================================

        public static void SetLowGraphics()
        {
            QualitySettings.SetQualityLevel(0);
            Application.targetFrameRate = 30;
        }

        public static void SetMediumGraphics()
        {
            QualitySettings.SetQualityLevel(2);
            Application.targetFrameRate = 60;
        }

        public static void SetHighGraphics()
        {
            QualitySettings.SetQualityLevel(4);
            Application.targetFrameRate = 60;
        }

        public static void SetUltraGraphics()
        {
            QualitySettings.SetQualityLevel(5);
            Application.targetFrameRate = 120;
        }

        // =====================================
        // GAME INFORMATION
        // =====================================

        public static string GetGameInformation()
        {
            return
                GameName + "\n" +
                "Version: " + GameVersion + "\n" +
                "Developer: " + Developer + "\n" +
                "Telegram: " + DeveloperTelegram;
        }

        public static bool IsSupportedPlatform()
        {
            return
                Application.platform ==
                    RuntimePlatform.Android ||
                Application.platform ==
                    RuntimePlatform.IPhonePlayer ||
                Application.isEditor;
        }
    }
}
