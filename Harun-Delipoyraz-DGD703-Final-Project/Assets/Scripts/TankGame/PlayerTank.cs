using UnityEngine;
using UnityEngine.InputSystem;

// Drives straight forward at a fixed speed. Arrow keys turn the turret, 1-4 fire.
public class PlayerTank : MonoBehaviour
{
    public TankGame game;
    public Transform turret;
    public Transform muzzle;

    public float speed = 10f;
    public float turretSpeed = 90f;     // degrees per second
    public float turretLimit = 120f;    // max angle left/right
    public float fireCooldown = 0.35f;

    // Placeholder shell types for keys 1-4 (only the colour differs for now).
    static readonly Color[] ShellColors =
    {
        new Color(1f, 0.9f, 0.2f),
        new Color(1f, 0.5f, 0.1f),
        new Color(0.2f, 0.9f, 1f),
        new Color(1f, 0.3f, 0.9f),
    };

    float turretAngle;
    float nextFireTime;

    void Update()
    {
        if (game.State != TankGame.GameState.Playing || Time.timeScale == 0) return; // ended or paused

        transform.position += Vector3.forward * speed * Time.deltaTime;

        var kb = Keyboard.current;
        if (kb == null) return;

        float turn = 0f;
        if (kb.leftArrowKey.isPressed) turn -= 1f;
        if (kb.rightArrowKey.isPressed) turn += 1f;
        turretAngle = Mathf.Clamp(turretAngle + turn * turretSpeed * Time.deltaTime, -turretLimit, turretLimit);
        turret.localRotation = Quaternion.Euler(0f, turretAngle, 0f);

        if (kb.digit1Key.wasPressedThisFrame) Fire(0);
        if (kb.digit2Key.wasPressedThisFrame) Fire(1);
        if (kb.digit3Key.wasPressedThisFrame) Fire(2);
        if (kb.digit4Key.wasPressedThisFrame) Fire(3);
    }

    void Fire(int type)
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireCooldown;
        Shell.Spawn(game, muzzle.position, muzzle.forward, ShellColors[type]);
    }
}
