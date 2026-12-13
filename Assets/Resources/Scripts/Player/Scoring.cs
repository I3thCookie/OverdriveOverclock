using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Scoring : MonoBehaviour
{
    private readonly Queue<float> _Scores = new();

    private float TimeSinceScore = 0;
    private float ScoreSinceLast = 0;

    public float TotalScore { get; private set; } = 0;
    public bool Stopped { get; private set; } = false;

    public float PlayerScore => _Scores.Sum() + ScoreSinceLast;

    void Awake() => Car.Collision += ScoreCollision;
    public void Dispose() => Car.Collision -= ScoreCollision;

    public void ActionRegister(GameAction a, Car c)
    {
        float score = a.ActionScore * (Mathf.Abs(c.ForwardSpeed) + 1) / 10f;
        if (!float.IsFinite(score))
        {
            Debug.LogWarning($"Non-finite score {a.Name} : {score}");
            return;
        }
        ScoreSinceLast += score;
    }
    
    public void ScoreCollision(Collision c) => ScoreSinceLast += c.relativeVelocity.magnitude * 10;

    void FixedUpdate()
    {
        if (Stopped) return;

        TimeSinceScore += Time.fixedDeltaTime;
        if (TimeSinceScore < 0.5f) return;

        TimeSinceScore -= 0.5f;
        _Scores.Enqueue(ScoreSinceLast);
        ScoreSinceLast = 0;

        while (_Scores.Count > Constants.NumHalfSeconds)
            TotalScore += _Scores.Dequeue();
    }

    public void StopScoring()
    {
        Stopped = true;
        while (_Scores.Count > 0)
            TotalScore += _Scores.Dequeue();
    }
}