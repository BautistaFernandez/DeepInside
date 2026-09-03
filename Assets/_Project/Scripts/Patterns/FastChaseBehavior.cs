using UnityEngine;

// Loop 2+: el demonio se mueve más rápido y gira instantáneamente (más agresivo).
public class FastChaseBehavior : IDemonMovementStrategy
{
    private readonly float speed;

    public FastChaseBehavior(float speed)
    {
        this.speed = speed;
    }

    public void Move(Transform demon, Transform player, float deltaTime)
    {
        Vector3 direction = (player.position - demon.position).normalized;
        direction.y = 0f;

        if (direction != Vector3.zero)
            demon.rotation = Quaternion.LookRotation(direction); // giro instantáneo

        demon.position = Vector3.MoveTowards(demon.position, player.position, speed * deltaTime);
    }
}
