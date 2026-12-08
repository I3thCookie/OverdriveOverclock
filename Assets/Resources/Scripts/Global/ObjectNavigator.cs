using UnityEngine;

public class ObjectNavigator : MonoBehaviour
{
    [field: SerializeField] public GameObject ObjectRoot { get; private set; }
    [field: SerializeField] public GameObject ObjectHitbox { get; private set; }
    [field: SerializeField] public GameObject ObjectHurtbox { get; private set; }
}