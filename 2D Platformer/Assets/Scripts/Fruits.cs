using System;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float scoreValue = 10;

    public static Action<float> OnFruitCollected;

    public void Collect()
    {
        animator.SetTrigger("Collect");
        OnFruitCollected?.Invoke(scoreValue);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Collect();
        }
    }
}
