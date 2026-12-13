using TMPro;
using UnityEngine;

public class Timerrr : MonoBehaviour
{
    [SerializeField] private Timer timer;
    private TMP_Text timerText;

    private float time => timer.TimeLeft;
    void Start()
    {
        timerText = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (timer.TimeLeft <= 0)
        {
            gameObject.SetActive(false);
        }
        timerText.text = time.ToString("F2");
    }
}
