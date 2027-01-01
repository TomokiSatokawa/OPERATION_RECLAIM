using System;
using InGame.Player.Rifle;
using InGame.Quest;
using InGame.Quest.UI;
using InGame.UI.SquadCommand;
using R3;
using UnityEngine;

namespace InGame.UI
{

    /// <summary>
    /// InGameの各UIをデータ変更に合わせて更新するクラス
    /// </summary>
    public class InGameUIPresenter : MonoBehaviour
    {
        [SerializeField] private RifleEquipper _rifleEquipper;
        [SerializeField] private BulletCountView _bulletCountView;
        [SerializeField] private ReloadGageView _reloadGageView;
        [SerializeField] private QuestUIView _questUI;
        [SerializeField] private QuestManager _questManager;
        [SerializeField] private AllySelector _allySelector;

        private IDisposable _bulletCountDisposable;
        private IDisposable _reloadDisposable;

        private void Awake()
        {
            _rifleEquipper.RifleSubject.Subscribe(UpdateRifle).RegisterTo(destroyCancellationToken);

            if (_questManager == null)
            {
                Debug.LogError("[Quest] QuestManagerが設定されていません。", this);
                return;
            }

            if (_questUI == null)
            {
                Debug.LogError("[Quest] Quest UIが設定されていません。", this);
                return;
            }

            _questManager.OnNextQuest.Subscribe(OnQuestChanged).RegisterTo(destroyCancellationToken);
        }

        private void LateUpdate()
        {
            if (_questManager == null || _questUI == null) return;

            _questUI.SetProgress(
                _questManager.ShowProgress,
                _questManager.Progress,
                _questManager.RemainingDistance,
                _questManager.CurrentCount,
                _questManager.RequiredCount);
        }

        private void UpdateRifle(RifleData rifle)
        {
            _bulletCountDisposable?.Dispose();

            _bulletCountDisposable = rifle.RemainingBulletCount
                .Subscribe(_bulletCountView.UpdateRemainingBulletCount)
                .RegisterTo(destroyCancellationToken);

            _reloadDisposable = rifle.Reloading
                   .Subscribe(x => _reloadGageView.SetReloading(x, rifle))
                   .RegisterTo(destroyCancellationToken);
        }

        private void OnQuestChanged(QuestData quest)
        {
            if (_allySelector != null)
                _allySelector.SetQuestVisible(quest != null);

            _questUI.SetQuest(quest);
        }

    }
}
