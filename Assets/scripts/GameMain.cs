using UnityEngine;
using DG.Tweening;

public class GameMain : MonoBehaviour {

    public static GameMain Instance;

    public GameObject bird;
    public GameObject readyPic;
    public GameObject tipPic;
    public GameObject scoreMgr;
    public GameObject pipeSpawner;

    private bool gameStarted = false;
    private bool gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (gameOver)
        {
            return;
        }

        if (!gameStarted && Input.GetButtonDown("Fire1"))
        {
            gameStarted = true;
            StartGame();
        }
    }

    public static void NotifyGameOver()
    {
        if (Instance != null)
        {
            Instance.OnGameOver();
            return;
        }

        GameObject gameMainObj = GameObject.Find("GameMain");
        if (gameMainObj != null)
        {
            gameMainObj.SendMessage("OnGameOver", SendMessageOptions.DontRequireReceiver);
        }
    }

    private void StartGame()
    {
        BirdControl control = bird.GetComponent<BirdControl>();
        control.inGame = true;
        control.JumpUp();

        readyPic.GetComponent<SpriteRenderer>().material.DOFade(0f, 0.2f);
        tipPic.GetComponent<SpriteRenderer>().material.DOFade(0f, 0.2f);

        scoreMgr.GetComponent<ScoreMgr>().SetScore(0);
        pipeSpawner.GetComponent<PipeSpawner>().StartSpawning();
    }

    public void OnGameOver()
    {
        if (gameOver)
        {
            return;
        }

        gameOver = true;
        GameOverUI.Show();
    }
}
