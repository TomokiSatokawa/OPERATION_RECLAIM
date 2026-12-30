namespace InGame.Player
{
    /// <summary>
    /// 前進入力の二連打を判定し、二回目の入力が続く間ダッシュ状態を保持するクラス。
    /// </summary>
    public sealed class ForwardDoubleTapDash
    {
        private const float ForwardThreshold = 0.9f;
        private const float ReleaseThreshold = 0.1f;
        private const double DoubleTapInterval = 0.3d;

        private bool _wasPressed;
        private bool _hasFirstTap;
        private double _firstTapTime;

        public bool IsDashing { get; private set; }

        public void Update(float forwardInput, double time)
        {
            if (forwardInput <= ReleaseThreshold)
            {
                _wasPressed = false;
                IsDashing = false;
                return;
            }

            if (_wasPressed || forwardInput < ForwardThreshold)
            {
                return;
            }

            _wasPressed = true;
            if (_hasFirstTap && time - _firstTapTime <= DoubleTapInterval)
            {
                IsDashing = true;
                _hasFirstTap = false;
                return;
            }

            _firstTapTime = time;
            _hasFirstTap = true;
        }

        public void Reset()
        {
            _wasPressed = false;
            _hasFirstTap = false;
            IsDashing = false;
        }
    }
}
