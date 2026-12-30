using System;
using System.Collections.Generic;

namespace Common
{
    /// <summary>
    /// Object‚ğƒg[ƒNƒ“‚Æ‚µ‚ÄFlag“o˜^‚ğŠÇ—‚µA1‚Â‚Å‚à“o˜^‚ª‚ ‚ê‚ÎFlag‚ğtrue‚É‚·‚é
    /// </summary>
    public class ObjectFlagRegistry
    {
        private readonly HashSet<object> _owners = new HashSet<object>();

        // RemoveWhere‚Å–ˆ‰ñƒfƒŠƒQ[ƒg‚ğ¶¬‚µ‚È‚¢‚æ‚¤‚ÉƒLƒƒƒbƒVƒ…‚·‚é
        private static readonly Predicate<object> _isDestroyed =
            owner => owner is UnityEngine.Object unityObject && unityObject == null;

        /// <summary>
        /// “o˜^‚ª1‚ÂˆÈã‚ ‚ê‚ÎtrueBDestroyÏ‚İ‚ÌUnityEngine.Object‚Í©“®‚ÅœŠO‚·‚é
        /// </summary>
        public bool Flag
        {
            get
            {
                _owners.RemoveWhere(_isDestroyed);
                return _owners.Count > 0;
            }
        }

        /// <summary>
        /// “o˜^‚³‚ê‚Ä‚¢‚é‚·‚×‚Ä‚ÌŠ—LÒ‚ğ‰ğœ‚µ‚Ü‚·B
        /// </summary>
        public void Reset()
        {
            _owners.Clear();
        }

        /// <summary>
        /// owner‚ğƒg[ƒNƒ“‚Æ‚µ‚ÄFlag‚ğ“o˜^‚·‚éB“¯‚¶owner‚Ì“o˜^‚Í1‚Â‚É‚Ü‚Æ‚ß‚é
        /// </summary>
        public void RegisterFlag(object owner)
        {
            if (owner == null || _isDestroyed(owner))
            {
                UnityEngine.Debug.LogError("[ObjectFlagRegistry] null‚Ü‚½‚ÍDestroyÏ‚İ‚ÌObject‚Í“o˜^‚Å‚«‚Ü‚¹‚ñ");
                return;
            }

            _owners.Add(owner);
        }

        /// <summary>
        /// “o˜^‚Ìowner‚ğ“n‚µ‚ÄFlag‚Ì“o˜^‚ğ‰ğœ‚·‚é
        /// </summary>
        public void UnregisterFlag(object owner)
        {
            if (owner == null || !_owners.Remove(owner))
            {
                UnityEngine.Debug.LogError($"[ObjectFlagRegistry] –¢“o˜^‚ÌObject‚ğ‰ğœ‚µ‚æ‚¤‚Æ‚µ‚Ü‚µ‚½: {owner ?? "null"}");
            }
        }
    }
}