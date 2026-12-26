using System;
using System.Collections.Generic;
using ReefBloom.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ReefBloom.Game
{
    /// <summary>Level number, moves, goals and the result panel.</summary>
    public sealed class HudView : MonoBehaviour
    {
        private const float GoalSpacing = 220f;

        private readonly List<Text> _goalTexts = new List<Text>();

        private SpriteLibrary _sprites;
        private Text _title;
        private Text _moves;
        private RectTransform _goalRow;
        private GameObject _resultPanel;
        private Text _resultText;
        private Text _buttonText;

        public event Action ContinuePressed;

        public static HudView Create(Transform parent, SpriteLibrary sprites)
        {
            var root = UiFactory.CreateRect("Hud", parent);
            UiFactory.Stretch(root);

            var hud = root.gameObject.AddComponent<HudView>();
            hud._sprites = sprites;
            hud.Build(root);
            return hud;
        }

        public void ShowLevel(int number, GameSession session)
        {
            _resultPanel.SetActive(false);
            _title.text = $"Level {number}";
            BuildGoals(session.Goals);
            Refresh(session);
        }

        public void Refresh(GameSession session)
        {
            _moves.text = $"Moves: {session.MovesLeft}";
            for (int i = 0; i < _goalTexts.Count; i++)
                _goalTexts[i].text = session.Goals[i].IsComplete ? "Done" : session.Goals[i].Remaining.ToString();
        }

        public void ShowStart() => ShowPanel("Reef Bloom", "Play");

        public void ShowResult(bool won, bool wasLastLevel)
        {
            string message = !won ? "Out of moves" : wasLastLevel ? "Reef fully restored!" : "The reef is blooming!";
            string button = !won ? "Try again" : wasLastLevel ? "Play again" : "Next level";
            ShowPanel(message, button);
        }

        private void ShowPanel(string message, string button)
        {
            _resultText.text = message;
            _buttonText.text = button;
            _resultPanel.SetActive(true);
        }

        private void Build(RectTransform root)
        {
            _title = UiFactory.CreateText("Title", root, 64, new Vector2(0f, 850f), new Vector2(900f, 90f));
            _moves = UiFactory.CreateText("Moves", root, 48, new Vector2(0f, 770f), new Vector2(900f, 70f));

            _goalRow = UiFactory.CreateRect("Goals", root);
            _goalRow.anchoredPosition = new Vector2(0f, 650f);

            var shade = UiFactory.CreateImage("Result", root, null, Palette.Shade);
            shade.raycastTarget = true;
            UiFactory.Stretch(shade.rectTransform);
            _resultPanel = shade.gameObject;

            var card = UiFactory.CreateImage("Card", shade.transform, _sprites.Panel, Palette.Card);
            card.type = Image.Type.Sliced;
            card.rectTransform.sizeDelta = new Vector2(860f, 480f);
            _resultText = UiFactory.CreateText("Message", card.transform, 64, new Vector2(0f, 95f), new Vector2(800f, 160f));

            var buttonImage = UiFactory.CreateImage("Continue", card.transform, _sprites.Panel, Palette.Button);
            buttonImage.type = Image.Type.Sliced;
            buttonImage.raycastTarget = true;
            buttonImage.rectTransform.anchoredPosition = new Vector2(0f, -110f);
            buttonImage.rectTransform.sizeDelta = new Vector2(520f, 130f);
            buttonImage.gameObject.AddComponent<Button>().onClick.AddListener(() => ContinuePressed?.Invoke());
            _buttonText = UiFactory.CreateText("Label", buttonImage.transform, 48, Vector2.zero, new Vector2(500f, 110f));
        }

        private void BuildGoals(IReadOnlyList<Goal> goals)
        {
            foreach (Transform child in _goalRow) Destroy(child.gameObject);
            _goalTexts.Clear();

            for (int i = 0; i < goals.Count; i++)
            {
                float x = (i - (goals.Count - 1) * 0.5f) * GoalSpacing * 1.4f;
                var look = _sprites.LookOf(goals[i]);

                var icon = UiFactory.CreateImage("Icon", _goalRow, look.Sprite, look.Color);
                icon.rectTransform.anchoredPosition = new Vector2(x - 75f, 0f);
                icon.rectTransform.sizeDelta = Vector2.one * 90f;

                _goalTexts.Add(UiFactory.CreateText("Count", _goalRow, 48, new Vector2(x + 60f, 0f), new Vector2(170f, 90f)));
            }
        }
    }
}
