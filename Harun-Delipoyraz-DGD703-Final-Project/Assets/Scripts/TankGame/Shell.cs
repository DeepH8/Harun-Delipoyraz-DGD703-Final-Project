using UnityEngine;

public class Shell : MonoBehaviour
{
    const float Speed = 70f;
    const float Lifetime = 2.5f;
    const float HitRadius = 2.6f;

    TankGame game;
    Vector3 direction;
    float dieTime;

    public static void Spawn(TankGame game, Vector3 position, Vector3 direction, Color color)
    {
        var t = TankBuilder.Primitive(PrimitiveType.Sphere, null, position, Vector3.one * 0.4f, color);
        t.name = "Shell";
        var s = t.gameObject.AddComponent<Shell>();
        s.game = game;
        s.direction = new Vector3(direction.x, 0f, direction.z).normalized;
        s.dieTime = Time.time + Lifetime;
    }

    void Update()
    {
        // Move in small steps so a fast shell can't skip over a tank.
        float distance = Speed * Time.deltaTime;
        int steps = Mathf.CeilToInt(distance / 1f);
        for (int i = 0; i < steps; i++)
        {
            transform.position += direction * (distance / steps);
            var enemy = game.FindEnemyNear(transform.position, HitRadius);
            if (enemy != null)
            {
                enemy.Kill();
                Destroy(gameObject);
                return;
            }
        }

        if (Time.time > dieTime) Destroy(gameObject);
    }
}
