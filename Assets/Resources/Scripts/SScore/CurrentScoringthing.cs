using System;
using TMPro;
using UnityEngine;

public class CurrentScoringthing : MonoBehaviour
{
    [SerializeField] private Scoring scoring;
    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();

        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        Timer.TimerEnded += ScoreDisplay;
    }

    private void Unsubscribe()
    {
        Timer.TimerEnded -= ScoreDisplay;
    }
    
    private void ScoreDisplay()
    {
        text.text = scoring.TotalScore.ToString();
    }
}
