using UnityEngine;

// ── PATRÓN STRATEGY ───────────────────────────────────────────────────────────
// Interfaz que define cómo el demonio se mueve al perseguir al jugador.
// LevelManager selecciona la implementación concreta según el loop activo,
// permitiendo cambiar el comportamiento en runtime sin tocar el código del Manager.
// ─────────────────────────────────────────────────────────────────────────────
public interface IDemonMovementStrategy
{
    void Move(Transform demon, Transform player, float deltaTime);
}
