using UnityEngine;

// Loop 1: el demonio se mueve despacio y rota suavemente (menos agresivo).
public class SlowChaseBehavior : IDemonMovementStrategy
{
    private readonly float speed;

    public SlowChaseBehavior(float speed)
    {
        this.speed = speed;
    }

    public void Move(Transform demon, Transform player, float deltaTime)
    {
        Vector3 direction = (player.position - demon.position).normalized;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            demon.rotation = Quaternion.Slerp(demon.rotation, targetRotation, 2f * deltaTime);
        }

        demon.position = Vector3.MoveTowards(demon.position, player.position, speed * deltaTime);
    }
}
