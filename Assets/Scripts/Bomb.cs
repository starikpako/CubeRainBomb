using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer), typeof(Rigidbody))]
public class Bomb : MonoBehaviour
{
    private const float MinLifeTime = 2f;
    private const float MaxLifeTime = 5f;
    private const float MinAlpha = 0f;
    private const float MaxAlpha = 1f;

    [SerializeField] private float _explosionRadius = 5f;
    [SerializeField] private float _explosionForce = 700f;

    private Renderer _renderer;
    private Rigidbody _rigidbody;

    public event Action<Bomb> Expired;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        SetAlpha(MaxAlpha);
        StartCoroutine(LifeRoutine());
    }

    private IEnumerator LifeRoutine()
    {
        float duration = UnityEngine.Random.Range(MinLifeTime, MaxLifeTime);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(MaxAlpha, MinAlpha, elapsed / duration);
            SetAlpha(currentAlpha);
            yield return null;
        }

        Explode();
        Expired?.Invoke(this);
    }

    private void SetAlpha(float alpha)
    {
        Color color = _renderer.material.color;
        color.a = alpha;
        _renderer.material.color = color;
    }

    private void Explode()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _explosionRadius);

        foreach (Collider hit in colliders)
        {
         
            Rigidbody rigidbody = hit.attachedRigidbody;

            if (rigidbody != null)
            {
               
                rigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius);
            }
        }
    }
}