using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossCutIn : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] CanvasGroup root;           // カットイン全体（フェードアウト用）
    [SerializeField] Image darkOverlay;          // 画面を暗くする黒い画像
    [SerializeField] RectTransform nameBand;     // ボス名の入った斜めの帯
    [SerializeField] TMP_Text bossNameText;      // ボス名のテキスト
    [SerializeField] Image bossImage;            // ボスの画像

    [Header("滑り込む距離")]
    [SerializeField] float bandSlideDistance = 2800f;  // 帯は止まる位置からこの距離だけ左から来る
    [SerializeField] float bossSlideDistance = 1200f;  // ボスは止まる位置からこの距離だけ右から来る

    [Header("時間（秒）")]
    [SerializeField] float darkenTime = 0.2f;    // 暗転
    [SerializeField] float slideTime = 0.35f;    // 滑り込み
    [SerializeField] float holdTime = 1.0f;      // 止まっている時間
    [SerializeField] float fadeOutTime = 0.3f;   // 消える

    [Header("見た目")]
    [SerializeField, Range(0f, 1f)] float darkAlpha = 0.7f;  // 暗転の濃さ

    [Header("カットイン中はゲームを一時停止する")]
    [SerializeField] bool pauseGame = true;

    public bool IsPlaying { get; private set; }

    float bandEndX;
    float bossEndX;

    void Awake()
    {
        if (root == null) root = GetComponent<CanvasGroup>();

        // 編集中に置いた位置を「止まる位置」として記録しておく
        bandEndX = nameBand.anchoredPosition.x;
        bossEndX = bossImage.rectTransform.anchoredPosition.x;

        // 最初は見えない状態にしておく
        root.alpha = 0f;
        root.blocksRaycasts = false;
    }

    // テスト用：今設定されている名前と画像で再生
    [ContextMenu("テスト再生")]
    public void Play()
    {
        Play(null, null);
    }

    // ボス名と画像を指定して再生する。終わったら onFinished が呼ばれる
    public void Play(string bossName, Sprite bossSprite, Action onFinished = null)
    {
        if (IsPlaying) return;

        if (!string.IsNullOrEmpty(bossName)) bossNameText.text = bossName;
        if (bossSprite != null) bossImage.sprite = bossSprite;

        StartCoroutine(PlayRoutine(onFinished));
    }

    IEnumerator PlayRoutine(Action onFinished)
    {
        IsPlaying = true;

        float prevTimeScale = Time.timeScale;
        if (pauseGame) Time.timeScale = 0f;

        float bandStartX = bandEndX - bandSlideDistance;
        float bossStartX = bossEndX + bossSlideDistance;

        // 初期状態：帯とボスは画面外、暗転なし
        SetX(nameBand, bandStartX);
        SetX(bossImage.rectTransform, bossStartX);
        SetOverlayAlpha(0f);
        root.alpha = 1f;
        root.blocksRaycasts = true;   // カットイン中は後ろのUIを押せないようにする

        // 1. 画面を暗くする
        yield return Tween(darkenTime, t => SetOverlayAlpha(darkAlpha * t));

        // 2. 帯は左から、ボスは右から滑り込む
        yield return Tween(slideTime, t =>
        {
            float e = EaseOutCubic(t);
            SetX(nameBand, Mathf.Lerp(bandStartX, bandEndX, e));
            SetX(bossImage.rectTransform, Mathf.Lerp(bossStartX, bossEndX, e));
        });

        // 3. 一瞬止まる
        yield return new WaitForSecondsRealtime(holdTime);

        // 4. 全体をフェードアウト
        yield return Tween(fadeOutTime, t => root.alpha = 1f - t);

        root.alpha = 0f;
        root.blocksRaycasts = false;
        if (pauseGame) Time.timeScale = prevTimeScale;
        IsPlaying = false;

        onFinished?.Invoke();
    }

    // duration 秒かけて 0→1 の値を apply に渡す（ゲーム停止中でも動くよう unscaled 時間を使用）
    IEnumerator Tween(float duration, Action<float> apply)
    {
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            apply(Mathf.Clamp01(time / duration));
            yield return null;
        }
        apply(1f);
    }

    static void SetX(RectTransform rt, float x)
    {
        Vector2 p = rt.anchoredPosition;
        p.x = x;
        rt.anchoredPosition = p;
    }

    void SetOverlayAlpha(float a)
    {
        Color c = darkOverlay.color;
        c.a = a;
        darkOverlay.color = c;
    }

    // 最初は速く、最後はゆっくり止まる動き
    static float EaseOutCubic(float t)
    {
        return 1f - Mathf.Pow(1f - t, 3f);
    }
}