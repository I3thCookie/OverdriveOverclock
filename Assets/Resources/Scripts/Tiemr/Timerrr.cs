using TMPro;
using UnityEngine;

public class Timerrr : MonoBehaviour
{
    [SerializeField] private Timer timer;
    private TMP_Text timerText;

    [SerializeField] private GameObject panelthing;
    [SerializeField] private GameObject score;

    private float time => timer.TimeLeft;
    void Start()
    {
        timerText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (timer.TimeLeft <= 0)
        {
            panelthing.SetActive(true);
            score.SetActive(false);
            gameObject.SetActive(false);
        }
        timerText.text = time.ToString("F2");
    }
}
