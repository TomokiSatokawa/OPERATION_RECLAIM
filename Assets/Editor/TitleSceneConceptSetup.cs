using Common.UI;
using Title;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Title.Editor
{
    /// <summary>
    /// 承認済みのタイトル画像をTitleシーンへ反映するEditor拡張クラス
    /// </summary>
    internal static class TitleSceneConceptSetup
    {
        private const string ScenePath = "Assets/Scenes/Title.unity";
        private const string BackgroundPath = "Assets/Art/Title/TitleScreenBackground.png";
        private const float ReferenceWidth = 1920f;
        private const float ReferenceHeight = 1080f;
        private const float PlayButtonWidth = 580f;
        private const float PlayButtonHeight = 120f;
        private const float PlayButtonY = 0.27f;

        [MenuItem("Tools/Title/Apply Approved Concept")]
        public static void ApplyApprovedConcept()
        {
            Scene titleScene = SceneManager.GetSceneByName("Title");
            if (!titleScene.IsValid() || !titleScene.isLoaded)
            {
                titleScene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Additive);
            }

            AssetDatabase.ImportAsset(BackgroundPath, ImportAssetOptions.ForceSynchronousImport);
            Texture2D backgroundTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(BackgroundPath);
            if (backgroundTexture == null)
            {
                Debug.LogError($"[Title] 背景画像を読み込めません: {BackgroundPath}");
                return;
            }

            SceneManager.SetActiveScene(titleScene);
            RemoveExistingTitleObjects(titleScene);

            Canvas canvas = CreateTitleCanvas(titleScene);
            CreateBackground(canvas, backgroundTexture);
            Button playButton = CreatePlayButton(canvas);
            FadeImageControl fade = CreateFadeOverlay(canvas);
            CreateSceneController(titleScene, playButton, fade);

            EditorSceneManager.MarkSceneDirty(titleScene);
            if (!EditorSceneManager.SaveScene(titleScene, ScenePath))
            {
                Debug.LogError("[Title] Titleシーンを保存できませんでした。");
                return;
            }

        }

        private static void RemoveExistingTitleObjects(Scene scene)
        {
            GameObject[] rootObjects = scene.GetRootGameObjects();
            foreach (GameObject rootObject in rootObjects)
            {
                if (rootObject.GetComponent<Camera>() != null || rootObject.GetComponent<EventSystem>() != null)
                    continue;

                Object.DestroyImmediate(rootObject);
            }
        }

        private static Canvas CreateTitleCanvas(Scene scene)
        {
            GameObject canvasObject = new GameObject(
                "Title Canvas",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(canvasObject, scene);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler canvasScaler = canvasObject.GetComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            canvasScaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        private static void CreateBackground(Canvas canvas, Texture2D backgroundTexture)
        {
            GameObject backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(RawImage));
            backgroundObject.transform.SetParent(canvas.transform, false);
            SetFullScreen(backgroundObject.GetComponent<RectTransform>());

            RawImage backgroundImage = backgroundObject.GetComponent<RawImage>();
            backgroundImage.texture = backgroundTexture;
            backgroundImage.color = Color.white;
            backgroundImage.raycastTarget = false;
        }

        private static Button CreatePlayButton(Canvas canvas)
        {
            GameObject buttonObject = new GameObject("Play Button", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(canvas.transform, false);

            RectTransform buttonTransform = buttonObject.GetComponent<RectTransform>();
            buttonTransform.anchorMin = new Vector2(0.5f, PlayButtonY);
            buttonTransform.anchorMax = new Vector2(0.5f, PlayButtonY);
            buttonTransform.sizeDelta = new Vector2(PlayButtonWidth, PlayButtonHeight);
            buttonTransform.anchoredPosition = Vector2.zero;

            Image buttonImage = buttonObject.GetComponent<Image>();
            buttonImage.color = new Color(1f, 1f, 1f, 0f);
            buttonImage.raycastTarget = true;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = buttonImage;
            button.transition = Selectable.Transition.None;
            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            return button;
        }

        private static FadeImageControl CreateFadeOverlay(Canvas canvas)
        {
            GameObject fadeObject = new GameObject("Fade", typeof(RectTransform), typeof(Image));
            fadeObject.transform.SetParent(canvas.transform, false);
            SetFullScreen(fadeObject.GetComponent<RectTransform>());

            Image fadeImage = fadeObject.GetComponent<Image>();
            fadeImage.color = Color.black;
            fadeImage.raycastTarget = false;

            FadeImageControl fade = fadeObject.AddComponent<FadeImageControl>();
            SerializedObject serializedFade = new SerializedObject(fade);
            serializedFade.FindProperty("_image").objectReferenceValue = fadeImage;
            serializedFade.FindProperty("_duration").floatValue = 1f;
            serializedFade.FindProperty("_isStartFadeIn").boolValue = true;
            serializedFade.ApplyModifiedPropertiesWithoutUndo();
            return fade;
        }

        private static void CreateSceneController(Scene scene, Button playButton, FadeImageControl fade)
        {
            GameObject controllerObject = new GameObject("Title Scene Controller");
            SceneManager.MoveGameObjectToScene(controllerObject, scene);
            TitleSceneController controller = controllerObject.AddComponent<TitleSceneController>();

            SerializedObject serializedController = new SerializedObject(controller);
            serializedController.FindProperty("_playButton").objectReferenceValue = playButton;
            serializedController.FindProperty("_fade").objectReferenceValue = fade;
            serializedController.FindProperty("_inGameSceneName").stringValue = "InGame";
            serializedController.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetFullScreen(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
