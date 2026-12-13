using System;
using UnityEngine;

public sealed class Timer : MonoBehaviour
{
    public static event Action TimerEnded;

    public float TimeLeft { get; private set; } = Constants.StartingTime;

    void Update()
    {
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0) TimerEnded?.Invoke();
    }
}