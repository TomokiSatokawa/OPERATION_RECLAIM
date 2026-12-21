using CoreKit.DynamicEnum;
using CoreKit.Sound;
using InGame.Bot;
using InGame.Bot.Perception;
using UnityEngine;

namespace InGame.Player
{
    public class FootSound : MonoBehaviour
    {
        [SerializeField] private MovementStateProvider _movementState;
        [SerializeField] private FootSoundData _soundData;
        [SerializeField] private TeamType _myTeam;
        [SerializeField] private string _groundTag;
        [SerializeField] private DynamicEnumValue _groundSound;
        [SerializeField] private float _distance;
        [SerializeField] private float _radius;

        private Sound3DSetting _setting;
        private Transform _ownerTransform;

        private void Start()
        {
            _setting = new Sound3DSetting()
            {
                MaxDistance = _distance,
                RolloffMode = AudioRolloffMode.Logarithmic,
            };

            if (_movementState == null)
                _movementState = transform.root.GetComponentInChildren<MovementStateProvider>();

            _ownerTransform = _movementState != null ? _movementState.transform : transform.root;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag(_groundTag))
                PlayFootstep();
        }


        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag(_groundTag))
                PlayFootstep();
        }

        private void PlayFootstep()
        {
            if (_soundData == null || _movementState == null)
                return;

            var soundSetting = _soundData.GetFootSoundSetting(_movementState.GetState());
            if (soundSetting == null)
                return;

            Vector3 footPosition = transform.position;
            Vector3 ownerPosition = _ownerTransform.position;

            // Keep the 3D sound at the foot, but report the actor's position once
            // so both feet do not create markers at two different points.
            Sound3DPlayer.Play3D(_groundSound, footPosition, _setting);
            TargetPerceptionManager.HearNoise(_ownerTransform, ownerPosition);
            SoundSensor.AddSoundData(ownerPosition, soundSetting.HearingRange, _myTeam, _ownerTransform.root.GetInstanceID());
        }
    }
}
