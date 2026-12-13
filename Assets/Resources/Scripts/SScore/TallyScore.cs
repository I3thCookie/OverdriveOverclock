using System;
using TMPro;
using UnityEngine;

public class TallyScore : MonoBehaviour
{
    [SerializeField] private Scoring scoring;
    private TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        text.text = scoring.PlayerScore.ToString();
    }
}
