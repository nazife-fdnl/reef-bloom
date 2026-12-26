using System.Collections;
using ReefBloom.Core;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>Connects the rules (GameSession) to the screen (BoardView and HudView).</summary>
    public sealed class GameController : MonoBehaviour
    {
        private LevelRepository _levels;
        private ProgressStore _progress;
        private BoardView _boardView;
        private HudView _hud;
        private GameSession _session;
        private bool _isAnimating;

        /// <summary>Starts the game in any scene, so no scene setup is needed.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartGame() => new GameObject("Reef Bloom").AddComponent<GameController>();

        private void Awake()
        {
            Application.targetFrameRate = 60;

            _levels = new LevelRepository();
            _progress = new ProgressStore(_levels.Count);

            var sprites = new SpriteLibrary();
            var root = UiFactory.CreateCanvas(transform);
            _boardView = BoardView.Create(root, sprites);
            _hud = HudView.Create(root, sprites);

            _boardView.ItemTapped += OnItemTapped;
            _hud.ContinuePressed += StartLevel;

            StartLevel();
            _hud.ShowStart();
        }

        private void OnDestroy()
        {
            _boardView.ItemTapped -= OnItemTapped;
            _hud.ContinuePressed -= StartLevel;
            if (_session != null) _session.MovePlayed -= OnMovePlayed;
        }

        private void StartLevel()
        {
            if (_session != null) _session.MovePlayed -= OnMovePlayed;

            var level = _levels.Load(_progress.CurrentLevel);
            _session = new GameSession(level, new SeededRandom(System.Environment.TickCount));
            _session.MovePlayed += OnMovePlayed;

            _isAnimating = false;
            _boardView.Show(_session.Board);
            _hud.ShowLevel(level.number, _session);
        }

        private void OnItemTapped(GridPosition position)
        {
            if (_isAnimating || _session.State != GameState.Playing) return;
            if (!_session.Tap(position)) _boardView.ShakeItem(position);
        }

        private void OnMovePlayed(MoveResult result) => StartCoroutine(PlayMove(result));

        private IEnumerator PlayMove(MoveResult result)
        {
            _isAnimating = true;
            _hud.Refresh(_session);
            yield return _boardView.Play(result);
            _isAnimating = false;

            if (_session.State == GameState.Playing) yield break;

            bool won = _session.State == GameState.Won;
            bool wasLastLevel = _progress.IsLastLevel;
            if (won) _progress.CompleteCurrentLevel();
            _hud.ShowResult(won, wasLastLevel);
        }
    }
}
