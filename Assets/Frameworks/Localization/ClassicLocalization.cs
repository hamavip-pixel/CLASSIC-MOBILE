
// File: Assets/Frameworks/Localization/ClassicLocalization.cs

using UnityEngine;
using System.Collections.Generic;

public static class ClassicLocalization
{
    public enum Language
    {
        Kurdish,
        English,
        Arabic
    }

    private static Language currentLanguage = Language.Kurdish;

    private static readonly Dictionary<string, string> Kurdish =
        new Dictionary<string, string>()
    {
        { "play", "یاری بکە" },
        { "settings", "ڕێکخستنەکان" },
        { "inventory", "کۆگای شتەکان" },
        { "friends", "هاوڕێکان" },
        { "profile", "پرۆفایل" },
        { "back", "گەڕانەوە" },
        { "exit", "دەرچوون" },
        { "welcome", "بەخێربێن بۆ CLASSIC MOBILE" },
        { "loading", "چاوەڕوان بە..." },
        { "rank", "پلە" },
        { "shop", "فرۆشگا" },
        { "start_match", "دەستپێکردنی یاری" },
        { "graphics", "گرافیک" },
        { "audio", "دەنگ" },
        { "music", "مۆسیقا" },
        { "language", "زمان" },
        { "telegram", "Telegram" },
        { "developer", "گەشەپێدەر" }
    };

    private static readonly Dictionary<string, string> English =
        new Dictionary<string, string>()
    {
        { "play", "PLAY" },
        { "settings", "SETTINGS" },
        { "inventory", "INVENTORY" },
        { "friends", "FRIENDS" },
        { "profile", "PROFILE" },
        { "back", "BACK" },
        { "exit", "EXIT" },
        { "welcome", "WELCOME TO CLASSIC MOBILE" },
        { "loading", "LOADING..." },
        { "rank", "RANK" },
        { "shop", "SHOP" },
        { "start_match", "START MATCH" },
        { "graphics", "GRAPHICS" },
        { "audio", "AUDIO" },
        { "music", "MUSIC" },
        { "language", "LANGUAGE" },
        { "telegram", "Telegram" },
        { "developer", "DEVELOPER" }
    };

    private static readonly Dictionary<string, string> Arabic =
        new Dictionary<string, string>()
    {
        { "play", "العب" },
        { "settings", "الإعدادات" },
        { "inventory", "المخزون" },
        { "friends", "الأصدقاء" },
        { "profile", "الملف الشخصي" },
        { "back", "رجوع" },
        { "exit", "خروج" },
        { "welcome", "مرحباً بك في CLASSIC MOBILE" },
        { "loading", "جار التحميل..." },
        { "rank", "الرتبة" },
        { "shop", "المتجر" },
        { "start_match", "ابدأ المباراة" },
        { "graphics", "الرسومات" },
        { "audio", "الصوت" },
        { "music", "الموسيقى" },
        { "language", "اللغة" },
        { "telegram", "Telegram" },
        { "developer", "المطور" }
    };

    public static Language CurrentLanguage
    {
        get { return currentLanguage; }
    }

    public static void SetLanguage(Language language)
    {
        currentLanguage = language;

        PlayerPrefs.SetInt("ClassicLanguage", (int)language);
        PlayerPrefs.Save();

        Debug.Log("CLASSIC MOBILE: Language changed to " + language);
    }

    public static void LoadLanguage()
    {
        int savedLanguage = PlayerPrefs.GetInt("ClassicLanguage", 0);

        if (savedLanguage >= 0 && savedLanguage <= 2)
            currentLanguage = (Language)savedLanguage;
        else
            currentLanguage = Language.Kurdish;
    }

    public static string Get(string key)
    {
        Dictionary<string, string> selectedDictionary = Kurdish;

        switch (currentLanguage)
        {
            case Language.English:
                selectedDictionary = English;
                break;

            case Language.Arabic:
                selectedDictionary = Arabic;
                break;

            case Language.Kurdish:
                selectedDictionary = Kurdish;
                break;
        }

        if (selectedDictionary.TryGetValue(key, out string value))
            return value;

        return key;
    }
}
