namespace Title
{
    /// <summary>
    /// 持ち込み候補の種類別の個数を合計上限の範囲で管理する。
    /// </summary>
    public sealed class ItemLoadout
    {
        public const int Capacity = 8;
        private const int SmokeCount = 2;
        private const int GrenadeCount = 3;
        private const int CameraCount = 1;
        private const int BombCount = 0;

        private readonly int[] _counts = { SmokeCount, GrenadeCount, CameraCount, BombCount };

        public int ItemTypes => _counts.Length;
        public int Total { get; private set; } = SmokeCount + GrenadeCount + CameraCount + BombCount;
        public int this[int index] => _counts[index];

        public void Increase(int index)
        {
            if (Total >= Capacity)
                return;

            _counts[index]++;
            Total++;
        }

        public void Decrease(int index)
        {
            if (_counts[index] <= 0)
                return;

            _counts[index]--;
            Total--;
        }
    }
}
