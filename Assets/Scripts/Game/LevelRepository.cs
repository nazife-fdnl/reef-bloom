using System;
using System.Linq;
using MercanBahcesi.Core;
using UnityEngine;

namespace MercanBahcesi.Game
{
    /// <summary>Reads levels from Resources/Levels. A new level only needs a new JSON file.</summary>
    public sealed class LevelRepository
    {
        private readonly TextAsset[] _files;

        public int Count => _files.Length;

        public LevelRepository()
        {
            _files = Resources.LoadAll<TextAsset>("Levels").OrderBy(f => f.name, StringComparer.Ordinal).ToArray();
            if (_files.Length == 0) throw new InvalidOperationException("No level found in Resources/Levels.");
        }

        public LevelData Load(int index) => JsonUtility.FromJson<LevelData>(_files[index].text);
    }
}
