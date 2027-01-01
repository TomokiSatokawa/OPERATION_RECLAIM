namespace Title
{
    /// <summary>
    /// タイトルで選択できる難易度を表す。
    /// </summary>
    public enum DifficultyLevel
    {
        Easy,
        Normal,
        Hard
    }

    /// <summary>
    /// タイトルを開いている間の確定済み難易度と選択候補を管理する。
    /// </summary>
    public sealed class DifficultySelection
    {
        public DifficultyLevel Confirmed { get; private set; } = DifficultyLevel.Normal;
        public DifficultyLevel Pending { get; private set; } = DifficultyLevel.Normal;

        public void Select(DifficultyLevel level)
        {
            Pending = level;
        }

        public void Confirm()
        {
            Confirmed = Pending;
        }

        public void Cancel()
        {
            Pending = Confirmed;
        }
    }
}
