using System;
using Modules.PetHomeModule.Shared.Enums;
using UnityEngine;

namespace Modules.PetHomeModule.Shared.Data.ValueObjects
{
    /// <summary>One thing the pet home sells: a bowl, a bed, a toy, a decoration or a whole room.</summary>
    [Serializable]
    public sealed class PetHomeItemCVO
    {
        public string Id;
        public PetHomeCategory Category;
        public Sprite Sprite;
        [Min(0)] public int Price;
        [Tooltip("How tall it stands in the room, as a share of the floor's height. Rooms ignore it.")]
        [Range(0.05f, 1f)] public float Height = 0.25f;
        [Tooltip("Where it is put when bought, on the floor from 0,0 (front left) to 1,1 (back right).")]
        public Vector2 Spot = new(0.5f, 0.5f);
        [Tooltip("A bowl: how it looks once the pet has eaten it empty.")]
        public Sprite EmptySprite;
        [Tooltip("A room: where its painted floor is, as a share of the room picture - x, y from the bottom left, width, height. Items and the pet stay inside it.")]
        public Rect Floor = new(0.3f, 0.08f, 0.4f, 0.42f);
        [Tooltip("A room: the colour and strength of the soft shadow under everything standing in it.")]
        public Color Shadow = new(0.22f, 0.1f, 0.32f, 0.3f);
        [Tooltip("A seasonal item: the first day it is sold, as MM-dd (12-15). Empty: always on sale.")]
        public string OnSaleFrom;
        [Tooltip("A seasonal item: the last day it is sold, as MM-dd (01-10). A season may run over the new year.")]
        public string OnSaleUntil;

        /// <summary>A seasonal item, sold only for part of the year.</summary>
        public bool Seasonal => !string.IsNullOrEmpty(OnSaleFrom) && !string.IsNullOrEmpty(OnSaleUntil);

        /// <summary>Whether the shop sells it on this day. Bought once, it stays the player's whatever the date.</summary>
        public bool OnSale(DateTime day)
        {
            if (!Seasonal) return true;
            if (!TryDay(OnSaleFrom, out int from) || !TryDay(OnSaleUntil, out int until)) return true;
            int today = day.Month * 100 + day.Day;
            // 12-15 to 01-10 runs over the new year: on sale from the first day to the year's end, and from its start to the last.
            return from <= until ? today >= from && today <= until : today >= from || today <= until;
        }

        private static bool TryDay(string text, out int day)
        {
            day = 0;
            var parts = text.Split('-');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int month) || !int.TryParse(parts[1], out int date)) return false;
            day = month * 100 + date;
            return true;
        }
    }
}
