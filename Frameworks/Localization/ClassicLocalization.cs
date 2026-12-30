using UnityEngine;

public static class ClassicLocalization
{
    public static string GetText(string key)
    {
        switch (key)
        {
            case "PLAY":
                return "دەستپێکردنی یاری";

            case "INVENTORY":
                return "کەلوپەلەکان";

            case "CHARACTER":
                return "کارەکتەر";

            case "SHOP":
                return "دووکان";

            case "CRATES":
                return "سنووقەکان";

            case "RANKING":
                return "پلەبەندی";

            case "FRIENDS":
                return "هاوڕێکان";

            case "SETTINGS":
                return "ڕێکخستنەکان";

            case "EXIT":
                return "دەرچوون";

            case "WELCOME":
                return "بەخێربێن بۆ CLASSIC MOBILE";

            default:
                return key;
        }
    }
}
