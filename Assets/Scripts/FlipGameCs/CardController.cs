using UnityEngine;

public class CardController : MonoBehaviour
{
    public bool IsFront => transform.up.y > 0.3f;  // ¾Õ¸é
    public bool IsBack => transform.up.y < -0.3f; // µÞ¸é
}