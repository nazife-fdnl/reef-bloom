using System;
using System.Collections.Generic;
using ReefBloom.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ReefBloom.Game
{
    /// <summary>Level number, moves, goals, sound button and the result card.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const float GoalSpacing = 235f;
        private const int LowMoves = 3;

        private readonly List<Text> _goalTexts = new List<Text>();
        private readonly List<Image> _stars = new List<Image>();

        private SpriteLibrary _sprites;
        private Text _title;
        private Text _moves;
        private RectTransform _goalRow;
        private Image _soundIcon;
        private GameObject _overlay;
        private Transform _card;
        private Text _message;
        private Text _buttonText;

        public event Action ContinuePressed;
        public event Action SoundPressed;

        public static HudView Create(Transform parent, SpriteLibrary sprites)
        {
            var root = UiFactory.CreateRect("Hud", parent);
            UiFactory.Stretch(root);

            var hud = root.gameObject.AddComponent<HudView>();
            hud._sprites = sprites;
            hud.BuildTopBar(root);
            hud.BuildCard(root);
            return hud;
        }

        public void ShowLevel(int number, GameSession session)
        {
            _overlay.SetActive(false);
            _title.text = $"Level {number}";
            BuildGoals(session.Goals);
            Refresh(session);
        }

        public void Refresh(GameSession session)
        {
            _moves.text = session.MovesLeft.ToString();
            _moves.color = session.MovesLeft <= LowMoves ? Palette.Button : Color.white;
            for (int i = 0; i < _goalTexts.Count; i++)
                _goalTexts[i].text = session.Goals[i].IsComplete ? "Done" : session.Goals[i].Remaining.ToString();
        }

        public void ShowSound(bool isMuted) => _soundIcon.sprite = isMuted ? _sprites.SoundOff : _sprites.SoundOn;

        public void ShowStart()
        {
            ShowCard("Reef Bloom", "Play");
            for (int i = 0; i < _stars.Count; i++)
            {
                _stars[i].sprite = _sprites.Of(new CoralItem(0, (CoralColor)i));
                _stars[i].color = Color.white;
            }
        }

        public void ShowResult(bool won, bool wasLastLevel, int stars)
        {
            string message = !won ? "Out of moves" : wasLastLevel ? "Reef fully restored!" : "The reef is blooming!";
            string button = !won ? "Try again" : wasLastLevel ? "Play again" : "Next level";
            ShowCard(message, button);
            for (int i = 0; i < _stars.Count; i++)
            {
                _stars[i].sprite = _sprites.Star;
                _stars[i].color = i < stars ? Palette.StarOn : Palette.StarOff;
            }
        }

        private void ShowCard(string message, string button)
        {
            _message.text = message;
            _buttonText.text = button;
            _overlay.SetActive(true);
            StartCoroutine(Tween.Animate(0.3f, t => _card.localScale = Vector3.one * Mathf.LerpUnclamped(0.7f, 1f, Tween.EaseOutBack(t))));
        }

        private void BuildTopBar(RectTransform root)
        {
            _title = UiFactory.CreateText("Title", root, 68, new Vector2(0f, 865f), new Vector2(700f, 100f));

            var button = UiFactory.CreateButton("Sound", root, _sprites.Panel, Palette.Board, new Vector2(445f, 865f), new Vector2(110f, 110f), () => SoundPressed?.Invoke());
            _soundIcon = UiFactory.CreateImage("Icon", button.transform, _sprites.SoundOn, Color.white);
            _soundIcon.rectTransform.sizeDelta = Vector2.one * 70f;

            var bar = UiFactory.CreateImage("Bar", root, _sprites.Panel, Palette.Board);
            bar.type = Image.Type.Sliced;
            bar.rectTransform.anchoredPosition = new Vector2(0f, 690f);
            bar.rectTransform.sizeDelta = new Vector2(1000f, 180f);

            _moves = UiFactory.CreateText("Moves", bar.transform, 88, new Vector2(-385f, 20f), new Vector2(200f, 110f));
            var label = UiFactory.CreateText("Label", bar.transform, 32, new Vector2(-385f, -52f), new Vector2(200f, 50f));
            label.text = "MOVES";
            label.color = Palette.Label;

            _goalRow = UiFactory.CreateRect("Goals", bar.transform);
            _goalRow.anchoredPosition = new Vector2(110f, 0f);
        }

        private void BuildCard(RectTransform root)
        {
            var shade = UiFactory.CreateImage("Result", root, null, Palette.Shade);
            shade.raycastTarget = true;
            UiFactory.Stretch(shade.rectTransform);
            _overlay = shade.gameObject;

            var card = UiFactory.CreateImage("Card", shade.transform, _sprites.Panel, Palette.Card);
            card.type = Image.Type.Sliced;
            card.rectTransform.sizeDelta = new Vector2(880f, 640f);
            _card = card.transform;

            for (int i = 0; i < 3; i++)
            {
                var star = UiFactory.CreateImage("Star", _card, _sprites.Star, Palette.StarOff);
                star.rectTransform.anchoredPosition = new Vector2((i - 1) * 200f, i == 1 ? 195f : 165f);
                star.rectTransform.sizeDelta = Vector2.one * (i == 1 ? 190f : 160f);
                _stars.Add(star);
            }

            _message = UiFactory.CreateText("Message", _card, 72, new Vector2(0f, 0f), new Vector2(840f, 120f));
            var button = UiFactory.CreateButton("Continue", _card, _sprites.Panel, Palette.Button, new Vector2(0f, -185f), new Vector2(540f, 150f), () => ContinuePressed?.Invoke());
            _buttonText = UiFactory.CreateText("Label", button.transform, 58, Vector2.zero, new Vector2(520f, 130f));
        }

        private void BuildGoals(IReadOnlyList<Goal> goals)
        {
            foreach (Transform child in _goalRow) Destroy(child.gameObject);
            _goalTexts.Clear();

            for (int i = 0; i < goals.Count; i++)
            {
                float x = (i - (goals.Count - 1) * 0.5f) * GoalSpacing;
                var icon = UiFactory.CreateImage("Icon", _goalRow, _sprites.Of(goals[i]), Color.white);
                icon.rectTransform.anchoredPosition = new Vector2(x - 60f, 0f);
                icon.rectTransform.sizeDelta = Vector2.one * 100f;

                _goalTexts.Add(UiFactory.CreateText("Count", _goalRow, 42, new Vector2(x + 58f, 0f), new Vector2(125f, 90f)));
            }
        }
    }
}
