using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{   
    bool gameOngoing = false;
    bool matchOngoing = false;

    public float playerScore = 0;
    public float opponentScore = 0;

    public UnityEvent startGame;
    public UnityEvent finishGame;
    public UnityEvent playerWin;
    public UnityEvent opponentWin;

    [SerializeField] PongBall ball;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(ball == null){
            ball = FindFirstObjectByType<PongBall>(FindObjectsInactive.Include);
        }

        if(ball != null){
            ball.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        opponentWin.AddListener(OpponentWin);
        playerWin.AddListener(PlayerWin);
    }

    private void OnDisable()
    {
        opponentWin.RemoveListener(OpponentWin);
        playerWin.RemoveListener(PlayerWin);
        startGame.RemoveAllListeners();
        finishGame.RemoveAllListeners();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && !matchOngoing && !gameOngoing)
        {
            StartNewGame();
        }
    }

    void StartNewGame()
    {
        playerScore = 0;
        opponentScore = 0;

        gameOngoing = true;
        
        startGame.Invoke();

        StartMatch();
    }

    void StartMatch()
    {
        matchOngoing = true;
        Debug.Log("Match Start");

        float yPos = Random.Range(-4.8f, 4.8f);
        ball.transform.position = new Vector3(0, yPos);
        ball.gameObject.SetActive(true);
    }

    void FinishMatch()
    {
        matchOngoing = false;
        ball.gameObject.SetActive(false);
        Debug.Log("Match Finished");

        if(playerScore >= 11 || opponentScore >= 11)
        {
            FinishGame();
        }else{
            StartCoroutine(StartNextMatch());
        }
    }

    IEnumerator StartNextMatch()
    {
        yield return new WaitForSeconds(3);
        StartMatch();
    }

    void FinishGame()
    {
        gameOngoing = false;
        Debug.Log("Game Finished");
        finishGame.Invoke();
    }

    public void PlayerWin()
    {
        playerScore += 1;
        Debug.Log("You win this match");
        FinishMatch();
    }

    public void OpponentWin()
    {
        opponentScore += 1;
        Debug.Log("Opponent win this match");
        FinishMatch();
    }

}
