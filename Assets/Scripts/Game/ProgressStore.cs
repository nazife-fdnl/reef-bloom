using UnityEngine;

namespace MercanBahcesi.Game
{
    /// <summary>Remembers the current level between sessions.</summary>
    public sealed class ProgressStore
    {
        private const string Key = "current_level";
        private readonly int _levelCount;

        public int CurrentLevel { get; private set; }
        public bool IsLastLevel => CurrentLevel == _levelCount - 1;

        public ProgressStore(int levelCount)
        {
            _levelCount = levelCount;
            CurrentLevel = Mathf.Clamp(PlayerPrefs.GetInt(Key, 0), 0, levelCount - 1);
        }

        /// <summary>Moves to the next level. After the last one the game starts again.</summary>
        public void CompleteCurrentLevel()
        {
            CurrentLevel = (CurrentLevel + 1) % _levelCount;
            PlayerPrefs.SetInt(Key, CurrentLevel);
            PlayerPrefs.Save();
        }
    }
}
