using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HitableObject : MonoBehaviour
{
    [field: SerializeField] public float GivenScore { get; private set; } = Constants.BaseCollisionScore;
    [field: SerializeField] public bool DisappearOnCollision { get; private set; } = true;

    void OnEnable()  => Car.Collision += CheckCollision;
    void OnDisable() => Car.Collision -= CheckCollision;

    public void CheckCollision(Collision c)
    {
        if (c.gameObject == transform.gameObject && DisappearOnCollision)
            StartCoroutine(WaitAndDestroy());
    }

    private IEnumerator WaitAndDestroy()
    {
        yield return new WaitForSeconds(Constants.DestoryWaitTime);
        Destroy(transform.gameObject);
    }
}