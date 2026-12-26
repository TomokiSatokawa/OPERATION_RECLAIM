#if UNITY_EDITOR_WIN
using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace OperationReclaim.Editor
{
    /// <summary>
    /// Unityのメニューから分割コミットを開始し、進行状況と結果を表示する。
    /// </summary>
    internal static class SplitCommitMenu
    {
        private const string Title = "変更を分割コミット";
        private const string MenuPath = "Tools/Codex/" + Title;
        private static bool _isRunning;

        [MenuItem(MenuPath)]
        private static async void StartCommit()
        {
            if (_isRunning)
                return;

            _isRunning = true;
            int progressId = Progress.Start(Title, "Codex が作業ツリーを確認しています", Progress.Options.Indefinite);
            try
            {
                string projectRoot = Path.GetDirectoryName(Application.dataPath);
                string result = await CodexCommitRunner.RunAsync(projectRoot);
                EditorUtility.DisplayDialog(Title, result, "閉じる");
            }
            catch (Exception exception)
            {
                Debug.LogError($"[SplitCommit] {exception.Message}");
                EditorUtility.DisplayDialog(Title, exception.Message, "閉じる");
            }
            finally
            {
                Progress.Remove(progressId);
                _isRunning = false;
            }
        }

        [MenuItem(MenuPath, true)]
        private static bool CanStartCommit()
        {
            return !_isRunning && !EditorApplication.isCompiling && !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }
}
#endif
