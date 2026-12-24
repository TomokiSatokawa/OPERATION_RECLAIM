using System;
using InGame.Player.Rifle;
using InGame.Quest;
using InGame.Quest.UI;
using R3;
using UnityEngine;

namespace InGame.UI
{

    public class InGameUIPresenter : MonoBehaviour
    {
        [SerializeField] private RifleEquipper _rifleEquipper;
        [SerializeField] private BulletCountView _bulletCountView;
        [SerializeField] private ReloadGageView _reloadGageView;
        [SerializeField] private QuestUIView _questUI;
        [SerializeField] private QuestManager _questManager;

        private IDisposable _bulletCountDisposable;
        private IDisposable _reloadDisposable;

        private void Awake()
        {
            _rifleEquipper.RifleSubject.Subscribe(UpdateRifle).RegisterTo(destroyCancellationToken);
            _questManager.OnNextQuest.Subscribe(_questUI.SetQuest).RegisterTo(destroyCancellationToken);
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
    }
}
