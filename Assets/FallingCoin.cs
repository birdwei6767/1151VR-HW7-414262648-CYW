using System;
using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    [Header("硬幣設定")]
    [SerializeField] private int value = 10;
    [SerializeField] private float fallSpeed = 6f;
    [SerializeField] private float destroyY = -6f;

    public event Action<int, FallingCoin> OnCaught;

    private bool isCollected;

    public void Initialize(float speed, float bottomY)
    {
        fallSpeed = speed;
        destroyY = bottomY;
    }

    private void Update()
    {
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player") || other.GetComponentInParent<SidewaysMover>() != null)
        {
            isCollected = true;
            OnCaught?.Invoke(value, this);
            Destroy(gameObject);
        }
    }
}