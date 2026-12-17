using UnityEngine;

// Drives in from the side of the road and stops on it, blocking the way.
public class EnemyTank : MonoBehaviour
{
    public TankGame game;
    public Transform turret;
    public float targetX;
    public float speed = 7f;

    void Update()
    {
        if (game.State != TankGame.GameState.Playing) return;

        var pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, speed * Time.deltaTime);
        transform.position = pos;

        // Keep the turret pointed at the player.
        Vector3 toPlayer = game.Player.position - turret.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude > 0.01f) turret.rotation = Quaternion.LookRotation(toPlayer);
    }

    public void Kill()
    {
        game.RemoveEnemy(this);

        // Tiny placeholder explosion.
        var puff = TankBuilder.Primitive(PrimitiveType.Sphere, null, transform.position + Vector3.up, Vector3.one * 4f, new Color(1f, 0.55f, 0.1f));
        Destroy(puff.gameObject, 0.25f);

        Destroy(gameObject);
    }
}
