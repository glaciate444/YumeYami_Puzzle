/* ===========================================================
 * Script Name : GameController.cs
 * ゲーム制御スクリプト
 * Update : 2025/01/23
 * Ver 0.00a : 作成
 * ==============================================================*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class GameController : MonoBehaviour{

    [Header("システム関連")]
    [SerializeField] private PuzzleManager pm;
    public StageManager[] stageManager = new StageManager[9]; // **ScriptableObject のリスト**
    //public TorstSprite torstsSprite;
    //public SoundEffects soundEffects;
    //public BGMManager bgm;
    public GameObject torstObj;
    public GameObject pauseObj;
    public GameObject pazzleObj; // ポーズ時に非表示にする
    public GameObject stageClearObj; // ステージクリアパネルオブジェクト
    public GameObject failureObj; // タイムアップ時のコンティニューするかのオブジェクト
    public int widthSetting;
    //public RankingManager rankingManager; // ランキング更新
    [Header("変数関連")]
    private float remainingTime; // タイマー
    public int currentStageIndex = 0; // ステージ
    public int gameScore; // スコア
    public string diffiName;
    public string type;
    private int diffnum; //難易度とタイプ管理番号
    private float elapsedTime = 0f; // プレイ中のトータルタイム経過
    private float elapsedStageTime = 0f; // ステージ毎のタイム
    private int continueCnt = 0;
    private bool isTiming = false; // タイムが動いている
    [Header("UI関連")]
    public Text timeAttackText; // **時間を表示する UI**
    public Slider[] timerSliders; // **40秒ごとのゲージ（5つ）**
    public Image[] fillImages; // **各ゲージの色を変更**
    public Text timerText;      // タイマー表示
    public Text stageText;
    public Text diffiText;
    public Text typeText;
    public Text scoreText;
    [Header("ステージクリア関連")]
    public GameObject[] bonus = new GameObject[3];
    public GameObject nextButtonObj;
    public Text clearBonusText;
    public Text timeBonusText;
    public Text totalScoreText;
    [Header("リザルト関連")]
    public GameObject resultPanel;
    public Text resultScore;
    public Text resultTime;
    public Text resultStage;
    [Header("そのほか")]
    public bool isAction = false; // アクションフラグ
    public bool isTimeUp = false; // 時間切れフラグ
    public bool isPause = false; // ポーズフラグ

    private void Awake()
    {
        //オブジェクト管理
        //stageClearObj.SetActive(false);
        //pauseObj.gameObject.SetActive(false);
        //ランキングオブジェクト
        //rankingManager = FindObjectOfType<RankingManager>(); // **明示的に取得**
        //if (rankingManager == null)
        //{
        //    Debug.LogError("RankingManager がシーン内に見つかりません！");
        //}
    }

    private void Start()
    {
        /*
        //難易度表示
        switch (GameValues.gameLevel)
        {
            case 1: diffiName = "かんたん"; break;
            case 2: diffiName = "ふつう"; break;
            case 3: diffiName = "むずかしい"; break;
            default: diffiName = "？？？"; break;
        }
        diffiText.text = diffiName;
        //タイプ表示
        switch (GameValues.gameType)
        {
            case 1: type = "A"; break;
            case 2: type = "B"; break;
            case 3: type = "C"; break;
            default: type = "Z"; break;
        }
        typeText.text = type;
        stageText.text = (currentStageIndex + 1).ToString();
        scoreText.text = gameScore.ToString("0");
        
        // **難易度毎でstageManagerをわける**
        if (GameValues.gameLevel == 1 && GameValues.gameType == 1) diffnum = 0; // 0番はかんたん・タイプA
        else if (GameValues.gameLevel == 1 && GameValues.gameType == 2) diffnum = 1; // 1番はかんたん・タイプB
        else if (GameValues.gameLevel == 1 && GameValues.gameType == 3) diffnum = 2; // 2番はかんたん・タイプC
        else if (GameValues.gameLevel == 2 && GameValues.gameType == 1) diffnum = 3; // 3番はふつう・タイプA
        else if (GameValues.gameLevel == 2 && GameValues.gameType == 2) diffnum = 4; // 4番はふつう・タイプB
        else if (GameValues.gameLevel == 2 && GameValues.gameType == 3) diffnum = 5; // 5番はふつう・タイプC
        else if (GameValues.gameLevel == 3 && GameValues.gameType == 1) diffnum = 6; // 6番はむずかしい・タイプA
        else if (GameValues.gameLevel == 3 && GameValues.gameType == 2) diffnum = 7; // 7番はむずかしい・タイプB
        else if (GameValues.gameLevel == 3 && GameValues.gameType == 3) diffnum = 8; // 8番はむずかしい・タイプC
        else { diffnum = 0; } // どれも合致しない場合はかんたん・タイプAを定義
        */
        // **次のステージ情報を取得**
        PuzzleData nextPuzzle = stageManager[diffnum].GetPuzzleData(currentStageIndex);
        int nextColumns = stageManager[diffnum].stageColumns[currentStageIndex]; // **列数を取得**
        int nextRows = nextColumns - 1; // **行数は「列数 - 1」**
        float nextTimeLimit = stageManager[diffnum].stageTimes[currentStageIndex];

        for (int i = 0; i < timerSliders.Length; i++)
        {
            timerSliders[i].maxValue = 40f; // **各ゲージの最大値は40秒**
            //timerSliders[i].value = stageManager[diffnum].stageTimes[currentStageIndex]; // **最初は満タン**
        }

        // **ステージ更新**
        pm.NextStage(nextPuzzle, nextRows, nextColumns, nextTimeLimit);
        // ★ テスト用に追加：開始時に操作可能にする
        isAction = true;
    }

    private void Update()
    {
        // スタートしていない場合はカウントダウン・経過時間を行わない
        if (!isAction || isPause) return;
        //タイムアタック用
        if (isTiming)
        {
            elapsedTime += Time.deltaTime;
            elapsedStageTime += Time.deltaTime;
            UpdateTimeAttackUI();
        }
        //カウントダウン用
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            UpdateTimerUI();
            GaugeUpdateTimerUI();
            if (remainingTime <= 0)
            {
                Debug.Log("Time's up!");
                OnTimeUp();
            }
        }
    }
    public void SetTimeLimit(float time)
    {
        remainingTime = time;
        UpdateTimerUI();
        GaugeUpdateTimerUI();
    }
    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"{Mathf.Ceil(remainingTime)}";
        }
    }
    public void StartTimer()
    {
        //ステージ1のみ初期化する
        if (currentStageIndex == 0)
        {
            elapsedTime = 0f;
        }
        elapsedStageTime = 0f;
        isTiming = true;
    }
    /// **タイマーを停止**
    public void StopTimer()
    {
        isTiming = false;
    }
    private void GaugeUpdateTimerUI()
    {
        float remainingTime = this.remainingTime;

        for (int i = 0; i < timerSliders.Length; i++)
        {
            float segmentStart = i * 40f;
            float segmentEnd = segmentStart + 40f;

            if (remainingTime > segmentEnd)
            {
                timerSliders[i].value = 40f;
            }
            else if (remainingTime > segmentStart)
            {
                timerSliders[i].value = remainingTime - segmentStart;
            }
            else
            {
                timerSliders[i].value = 0f;
            }
        }
    }
    /// **UI を更新（分、秒、10ミリ秒単位）**
    private void UpdateTimeAttackUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100) % 100); // **10ミリ秒単位**

        int minutesSub = Mathf.FloorToInt(elapsedStageTime / 60);
        int secondsSub = Mathf.FloorToInt(elapsedStageTime % 60);
        int millisecondsSub = Mathf.FloorToInt((elapsedStageTime * 100) % 100); // **10ミリ秒単位**

        timeAttackText.text = $"{minutes:00}:{seconds:00}.{milliseconds:00}";
    }

    private void OnTimeUp()
    {
        // **制限時間終了時の処理（ピース操作不可など）**
        Debug.Log("Game Over");
        isAction = false;
        ///torstsSprite.Failure();
        torstObj.gameObject.SetActive(true);
        StartCoroutine(FailureCoroutine());
    }
    private IEnumerator FailureCoroutine()
    {
        yield return new WaitForSeconds(3.0f); // **1秒待つ**
        failureObj.gameObject.SetActive(true);
    }
    //スコアの加算
    public void AddScore(int score)
    {
        //gameScore += score;
        //scoreText.text = gameScore.ToString();
    }
    //タイマー加算
    public void AddTimer()
    {
        /*
        int addtimeCut = stageManager[diffnum].stageColumns[currentStageIndex] - 1;
        remainingTime += addtimeCut;
        UpdateTimerUI();
        */
    }

    // **ステージクリア処理**
    public void OnStageClear()
    {
        if (!isAction || isTimeUp) return; // すでにクリア or 時間切れなら処理しない

        isAction = false;
        //soundEffects.PlaySound(5);
        Debug.Log("Stage Cleared! Moving to Next Scene...");
        torstObj.gameObject.SetActive(true); // completeのUIを表示
        //torstsSprite.Complete();

        StartCoroutine(StageClearCoroutine());
    }
    private IEnumerator StageClearCoroutine()
    {
        //ボーナス計算
        //int clearBonus = stageManager[diffnum].stageClearBonus[currentStageIndex];
        int timeBonus = (int)(remainingTime + 1) * 20;
        int clearScore = gameScore;

        //ステージクリア演出

        yield return new WaitForSeconds(2.0f); // **1秒待つ**
        //UIを表示し、ボーナススコア加算
        torstObj.gameObject.SetActive(false);

        yield return null;

        //ボーナススコア加算
        stageClearObj.SetActive(true);
        nextButtonObj.gameObject.SetActive(false);
        for (int i = 0; i < bonus.Length; i++)
        {
            bonus[i].gameObject.SetActive(false);
        }
        clearBonusText.text = "0";
        timeBonusText.text = "0";
        totalScoreText.text = "0";
        /*
        yield return new WaitForSeconds(1.0f); // **1秒待つ**
        soundEffects.PlaySound(0);
        bonus[0].gameObject.SetActive(true);
        clearBonusText.text = clearBonus.ToString();
        yield return new WaitForSeconds(0.4f); // **1秒待つ**
        soundEffects.PlaySound(0);
        bonus[1].gameObject.SetActive(true);
        timeBonusText.text = timeBonus.ToString();
        yield return new WaitForSeconds(0.4f); // **1秒待つ**
        soundEffects.PlaySound(0);
        bonus[2].gameObject.SetActive(true);
        totalScoreText.text = clearScore.ToString();
        yield return new WaitForSeconds(1.0f); // **1秒待つ**
        soundEffects.PlaySound(5);
        gameScore += clearBonus + timeBonus;
        totalScoreText.text = gameScore.ToString();
        scoreText.text = gameScore.ToString();
        yield return new WaitForSeconds(1.0f); // **1秒待つ**
        nextButtonObj.gameObject.SetActive(true);
        */
    }
    //ボタンを押したら次のステージへ
    public void NextButton()
    {
        //soundEffects.PlaySound(0);
        stageClearObj.SetActive(false);
        currentStageIndex++;
        stageText.text = (currentStageIndex + 1).ToString(); // ステージ番号 + 1で表示
        
        if (currentStageIndex >= stageManager[diffnum].puzzles.Length)
        {
            Debug.Log("All stages cleared!");
            Result();
            return;
        }

        // **次のステージ情報を取得**
        PuzzleData nextPuzzle = stageManager[diffnum].GetPuzzleData(currentStageIndex);
        int nextColumns = stageManager[diffnum].stageColumns[currentStageIndex]; // **列数を取得**
        int nextRows = nextColumns - 1; // **行数は「列数 - 1」**
        float nextTimeLimit = stageManager[diffnum].stageTimes[currentStageIndex];
        
        // **ステージ更新**
        pm.NextStage(nextPuzzle, nextRows, nextColumns, nextTimeLimit);
        
    }
    public void StageBGM()
    {
        if (currentStageIndex >= 0 && currentStageIndex <= 2)
        {
            //bgm.PlayBGM(0); // ステージ1～3まではBGM0
        }
        else if (currentStageIndex >= 3 && currentStageIndex <= 7)
        {
            if (currentStageIndex == 7 && (diffnum == 3 || diffnum == 4 || diffnum == 6 || diffnum == 7))
            {
                //bgm.PlayBGM(2); // ステージ8はタイプA,BはBGM2、タイプCはBGM1
            }
            else
            {
                //bgm.PlayBGM(1); // ステージ4～7及びタイプCのステージ8はBGM1
            }
        }
        else if (currentStageIndex >= 8)
        {
            //bgm.PlayBGM(2); // ステージ9以降はBGM2
        }
    }
    public void PauseButton()
    {
        if (!isAction) return;
        if (!isPause)
        {
            isPause = true;
        }
        pauseObj.gameObject.SetActive(true);
        pazzleObj.gameObject.SetActive(false);
    }
    public void FromPauseToPlay()
    {
        isPause = false;
        pauseObj.gameObject.SetActive(false);
        pazzleObj.gameObject.SetActive(true);
    }
    public void ContinueButton()
    {
        torstObj.gameObject.SetActive(false);
        failureObj.gameObject.SetActive(false);

        continueCnt++;
        gameScore = continueCnt; // スコアを0にし、下一桁を1加算する
        scoreText.text = gameScore.ToString();

        // **コンティニュー時のステージ情報を再度取得**
        //PuzzleData nextPuzzle = stageManager[diffnum].GetPuzzleData(currentStageIndex);
        //int nextColumns = stageManager[diffnum].stageColumns[currentStageIndex]; // **列数を取得**
        //int nextRows = nextColumns - 1; // **行数は「列数 - 1」**
        //float nextTimeLimit = stageManager[diffnum].stageTimes[currentStageIndex];

        // **ステージ更新**
        //pm.NextStage(nextPuzzle, nextRows, nextColumns, nextTimeLimit);
    }
    public void ToTitle()
    {
        SceneManager.LoadScene("TitleScene");
    }
    public void GameEndResult()
    {
        Result();
    }
    public void Result()
    {
        //タイムアップ時のパネル非表示
        failureObj.gameObject.SetActive(false);
        torstObj.gameObject.SetActive(false);
        //パネル表示
        resultPanel.SetActive(true);
        //経過時間を定義する
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100) % 100); // **10ミリ秒単位**

        resultScore.text = gameScore.ToString();
        resultTime.text = $"{minutes:00}'{seconds:00}''{milliseconds:00}";
        resultStage.text = currentStageIndex.ToString();

        RankingSend();
    }
    //ランキングを送信する
    private void RankingSend()
    {
        // **ランキングに登録**
        //rankingManager.AddRanking(diffnum + 1, elapsedTime, gameScore, currentStageIndex + 1);
    }
}
