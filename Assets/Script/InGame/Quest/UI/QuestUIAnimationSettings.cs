using System;
using UnityEngine;

namespace InGame.Quest.UI
{
    /// <summary>
    /// クエストUIの演出に使用する調整値を保持するクラス
    /// </summary>
    [Serializable]
    public sealed class QuestUIAnimationSettings
    {
        [Header("クエスト切り替え")]
        [SerializeField, Min(0f), Tooltip("パネルが表示位置に移動しながら現れる時間（秒）")]
        private float _enterDuration = 0.25f;
        [SerializeField, Min(0f), Tooltip("パネルが消えるまでの時間（秒）")]
        private float _exitDuration = 0.15f;
        [SerializeField, Min(0f), Tooltip("前のクエストが消えてから次を表示するまでの間隔（秒）")]
        private float _transitionDelay = 0.05f;
        [SerializeField, Min(0f), Tooltip("本文の表示をタイトルから遅らせる時間（秒）")]
        private float _titleDelay = 0.05f;
        [SerializeField, Min(0f), Tooltip("タイトルと本文のフェード時間（秒）")]
        private float _textFadeDuration = 0.18f;
        [SerializeField, Min(0f), Tooltip("表示開始時に左へずらす距離（UI座標）")]
        private float _slideDistance = 15f;

        [Header("マウス重なり時")]
        [SerializeField, Min(0f), Tooltip("マウスが重なってから消えるまでの時間（秒）")]
        private float _hoverFadeOutDuration = 0.12f;
        [SerializeField, Min(0f), Tooltip("マウスが離れてから再表示を始めるまでの時間（秒）")]
        private float _hoverReturnDelay = 0.06f;
        [SerializeField, Min(0f), Tooltip("再表示のフェード時間（秒）")]
        private float _hoverFadeInDuration = 0.22f;

        [Header("完了演出")]
        [SerializeField, Min(0f), Tooltip("Fillを1まで進める時間（秒）")]
        private float _completeFillDuration = 0.12f;
        [SerializeField, Min(0f), Tooltip("白色への変化とSliderの拡大にかける時間（秒）")]
        private float _highlightDuration = 0.10f;
        [SerializeField, Min(1f), Tooltip("完了時のSliderの最大拡大率")]
        private float _completionScale = 1.06f;

        [Header("カウント・進捗")]
        [SerializeField, Min(1f), Tooltip("カウント更新時の文字の最大拡大率")]
        private float _countScale = 1.08f;
        [SerializeField, Min(0f), Tooltip("カウント文字の拡大または縮小にかける時間（秒）")]
        private float _countPulseDuration = 0.10f;
        [SerializeField, Min(0f), Tooltip("Sliderが現在値に追従する速さ。大きいほど速く追従します")]
        private float _progressSpeed = 12f;
        [SerializeField, Min(0f), Tooltip("Sliderの表示値を目標値に揃える誤差の範囲")]
        private float _progressTolerance = 0.001f;

        public float EnterDuration => _enterDuration;
        public float ExitDuration => _exitDuration;
        public float TransitionDelay => _transitionDelay;
        public float TitleDelay => _titleDelay;
        public float TextFadeDuration => _textFadeDuration;
        public float SlideDistance => _slideDistance;
        public float HoverFadeOutDuration => _hoverFadeOutDuration;
        public float HoverReturnDelay => _hoverReturnDelay;
        public float HoverFadeInDuration => _hoverFadeInDuration;
        public float CompleteFillDuration => _completeFillDuration;
        public float HighlightDuration => _highlightDuration;
        public float CompletionScale => _completionScale;
        public float CountScale => _countScale;
        public float CountPulseDuration => _countPulseDuration;
        public float ProgressSpeed => _progressSpeed;
        public float ProgressTolerance => _progressTolerance;
    }
}
