using System;
using System.Collections.Generic;
using CoreKit.UI;
using UnityEngine;

namespace Title
{
    /// <summary>
    /// タイトル画面の画面遷移およびパネルの重ね表示を管理する。
    /// </summary>
    public class TitlePanelNavigator : MonoBehaviour
    {
        [SerializeField] private PanelControl _title;
        [SerializeField] private PanelControl _difficultySelection;
        [SerializeField] private PanelControl _allyNameInput;
        [SerializeField] private PanelControl _loadout;

        // 起動時に表示するパネル
        [SerializeField] private TitlePanelType _initialPanel = TitlePanelType.Title;

        // 現在表示しているメインパネル
        private PanelControl _mainPanel;

        // メインパネルの上に重ねて表示しているパネル
        private readonly Stack<TitlePanelType> _overlayPanels = new();

        private void Start()
        {
            NavigateTo(_initialPanel);
        }

        /// <summary>
        /// 表示中のパネルを閉じ、指定したパネルへ画面遷移する。
        /// </summary>
        public void NavigateTo(TitlePanelType type)
        {
            NavigateTo(GetPanel(type));
        }

        /// <summary>
        /// 現在の画面を維持したまま、指定したパネルを重ねて表示する。
        /// </summary>
        public void PushPanel(TitlePanelType type)
        {
            var panel = GetPanel(type);

            if (!ValidatePanel(panel))
                return;

            // 表示済みパネルの重複登録を防止
            if (panel == _mainPanel || _overlayPanels.Contains(type))
                return;

            _overlayPanels.Push(type);
            panel.OnActive();
        }

        /// <summary>
        /// 指定したパネルが最上位に表示されている場合のみ閉じる。
        /// </summary>
        public void PopPanel(TitlePanelType type)
        {
            // 重ね表示中のパネルが存在しない場合は何もしない
            if (!_overlayPanels.TryPeek(out var topType))
                return;

            // 指定されたパネルが最上位でなければ何もしない
            if (type != topType)
                return;

            _overlayPanels.Pop();

            var panel = GetPanel(topType);

            if (panel != null)
                panel.OnHidden();
        }

        /// <summary>
        /// パネルの種類に対応するPanelControlを取得する。
        /// </summary>
        private PanelControl GetPanel(TitlePanelType type)
        {
            return type switch
            {
                TitlePanelType.Title => _title,
                TitlePanelType.DifficultySelection => _difficultySelection,
                TitlePanelType.AllyNameInput => _allyNameInput,
                TitlePanelType.Loadout => _loadout,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }

        /// <summary>
        /// メインパネルを指定したパネルに切り替える。
        /// </summary>
        private void NavigateTo(PanelControl target)
        {
            if (!ValidatePanel(target))
                return;

            // 重ねて表示しているパネルをすべて閉じる
            ClearOverlayPanels();

            // 同じパネルへの不要な画面遷移を防止
            if (_mainPanel == target)
                return;

            // 現在のメインパネルを非表示にする
            if (_mainPanel != null)
                _mainPanel.OnHidden();

            // 遷移先をメインパネルとして登録し、表示する
            _mainPanel = target;
            _mainPanel.OnActive();
        }

        /// <summary>
        /// 重ねて表示しているパネルを追加順の逆順ですべて閉じる。
        /// メインパネルは非表示にしない。
        /// </summary>
        private void ClearOverlayPanels()
        {
            while (_overlayPanels.TryPop(out var type))
            {
                var panel = GetPanel(type);

                if (panel != null)
                    panel.OnHidden();
            }
        }

        /// <summary>
        /// パネルの参照が有効かを確認する。
        /// 無効な場合はエラーログを出力する。
        /// </summary>
        private bool ValidatePanel(PanelControl panel)
        {
            if (panel != null)
                return true;

            Debug.LogError("PanelControlが設定されていません。", this);
            return false;
        }
    }

    /// <summary>
    /// タイトル画面で使用するパネルの種類。
    /// </summary>
    public enum TitlePanelType
    {
        Title,
        DifficultySelection,
        AllyNameInput,
        Loadout
    }
}