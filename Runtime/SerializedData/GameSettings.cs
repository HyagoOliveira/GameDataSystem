using ActionCode.AudioSystem;

namespace ActionCode.GameDataSystem
{
    [System.Serializable]
    public sealed class GameSettings
    {
        public bool IsGamepadRumble = true;
        public string LanguageCode;
        public AudioData Audio = new();
        //TODO other settings

        private const string defaultLanguageCode = "en";

        public bool HasLanguageCode() => !string.IsNullOrEmpty(LanguageCode);

        public void Validate()
        {
            Audio.Validate();
            if (!HasLanguageCode()) LanguageCode = defaultLanguageCode;
        }

        public string GetValidLanguageCode() => HasLanguageCode() ? LanguageCode : defaultLanguageCode;
    }
}