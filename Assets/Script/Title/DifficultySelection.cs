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
        public DifficultyData Confirmed { get; private set; } 
        public DifficultyData Pending { get; private set; } 

        public void Select(DifficultyData data)
        {
            Pending = data;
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
