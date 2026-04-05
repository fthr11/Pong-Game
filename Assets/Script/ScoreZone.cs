using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    GameManager manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Make sure it is the ball and not something else triggering the zone
        if (other.GetComponent<PongBall>() != null)
        {
            if (manager == null)
            {
                manager = FindFirstObjectByType<GameManager>();
            }

            if (manager != null)
            {
                if (CompareTag("PlayerZone"))
                {
                    Debug.Log("Ball hit PlayerZone, Opponent scores!");
                    manager.opponentWin.Invoke();
                }
                else if (CompareTag("OpponentZone"))
                {
                    Debug.Log("Ball hit OpponentZone, Player scores!");
                    manager.playerWin.Invoke();
                }
                else
                {
                    Debug.LogWarning($"ScoreZone '{gameObject.name}' is triggered but has no valid tag (actual tag: '{tag}')");
                }
            }
            else
            {
                Debug.LogError("ScoreZone: GameManager not found!");
            }
        }
    }
}
