using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;

public class TutorialController : MonoBehaviour
{
    [System.Serializable]
    public class Page
    {
        public VideoClip clip;                        // このページで流す動画
        [TextArea(2, 5)] public string description;   // このページの説明文
    }

    [Header("UI")]
    [SerializeField] GameObject tutorialPanel;
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text pageLabel;
    [SerializeField] GameObject prevButton;
    [SerializeField] GameObject nextButton;
    [SerializeField] GameObject startGameButton;

    [Header("ページ")]
    [SerializeField] Page[] pages;

    [Header("遷移先")]
    [SerializeField] string gameSceneName = "GameScene";

    const string SeenKey = "TutorialSeen";
    int index;

    void Start()
    {
        tutorialPanel.SetActive(false);
    }

    void Update()
    {
        if (!tutorialPanel.activeSelf) return;

        // キーボードの ← → キーでもページ送りできるようにする
#if ENABLE_INPUT_SYSTEM
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb == null) return;
        if (kb.rightArrowKey.wasPressedThisFrame) Next();
        if (kb.leftArrowKey.wasPressedThisFrame) Prev();
#else
        if (Input.GetKeyDown(KeyCode.RightArrow)) Next();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) Prev();
#endif
    }

    // タイトル画面の「Start」ボタンに登録
    public void OnStartButton()
    {
        // 既に見たことがあれば、そのままゲーム開始
        if (PlayerPrefs.GetInt(SeenKey, 0) == 1)
        {
            StartGame();
            return;
        }

        index = 0;
        tutorialPanel.SetActive(true);
        ShowPage();
    }

    // タイトル画面の「Quit」ボタンに登録
    public void OnQuitButton()
    {
        Application.Quit();

        // エディタ上で確認したい場合
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // 「→」ボタンに登録
    public void Next()
    {
        if (index < pages.Length - 1)
        {
            index++;
            ShowPage();
        }
    }

    // 「←」ボタンに登録
    public void Prev()
    {
        if (index > 0)
        {
            index--;
            ShowPage();
        }
    }

    // 最終ページの「はじめる」ボタンに登録
    public void FinishTutorial()
    {
        PlayerPrefs.SetInt(SeenKey, 1);
        PlayerPrefs.Save();
        StartGame();
    }

    void ShowPage()
    {
        Page page = pages[index];

        // 動画を差し替えて再生
        videoPlayer.Stop();
        videoPlayer.clip = page.clip;
        videoPlayer.Play();

        descriptionText.text = page.description;
        if (pageLabel != null)
        {
            pageLabel.text = "操作説明" + $"{index + 1} / {pages.Length}";
        }

        // 最初のページは「←」を隠し、最後のページは「→」の代わりに「はじめる」を出す
        bool isLast = index == pages.Length - 1;
        prevButton.SetActive(index > 0);
        nextButton.SetActive(!isLast);
        startGameButton.SetActive(isLast);
    }

    void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    // テスト用：Inspector のコンポーネント右上の︙メニューから実行すると「未読」に戻る
    [ContextMenu("チュートリアル既読をリセット")]
    void ResetSeenFlag()
    {
        PlayerPrefs.DeleteKey(SeenKey);
        Debug.Log("チュートリアル既読フラグをリセットしました");
    }
}