using UnityEngine;

/// Hasar alabilen her sey (dusman, test hedefi, ileride boss) bunu uygular.

public interface IDamageable
{
    void TakeDamage(float amount, Vector3 hitDirection);
}