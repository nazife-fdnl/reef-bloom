using System;
using MercanBahcesi.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MercanBahcesi.Game
{
    /// <summary>Picture of one item. It reports taps and has no game rules.</summary>
    public sealed class ItemView : MonoBehaviour, IPointerDownHandler
    {
        private const float FillRatio = 0.88f;

        private Image _image;
        private Action<BoardItem> _onClick;
        private BoardItem _item;

        public Vector2 Position
        {
            get => _image.rectTransform.anchoredPosition;
            set => _image.rectTransform.anchoredPosition = value;
        }

        public static ItemView Create(Transform parent, Action<BoardItem> onClick)
        {
            var image = UiFactory.CreateImage("Item", parent, null, Color.white);
            image.raycastTarget = true;

            var view = image.gameObject.AddComponent<ItemView>();
            view._image = image;
            view._onClick = onClick;
            return view;
        }

        public void Bind(BoardItem item, SpriteLibrary sprites, float cellSize)
        {
            _item = item;
            _image.rectTransform.sizeDelta = Vector2.one * (cellSize * FillRatio);
            gameObject.SetActive(true);
            SetScale(1f);
            SetRotation(0f);
            Refresh(sprites);
        }

        public void Refresh(SpriteLibrary sprites)
        {
            var look = sprites.LookOf(_item);
            _image.sprite = look.Sprite;
            _image.color = look.Color;
        }

        public void SetScale(float scale) => transform.localScale = Vector3.one * scale;

        public void SetRotation(float degrees) => transform.localRotation = Quaternion.Euler(0f, 0f, degrees);

        public void OnPointerDown(PointerEventData eventData) => _onClick(_item);
    }
}
