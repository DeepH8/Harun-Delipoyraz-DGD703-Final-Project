using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Placeholder gameplay scene. Builds the whole level at runtime:
// a straight road, the player tank, a follow camera and the enemy spawns.
// Win: reach the end of the road. Lose: run into an enemy tank blocking the road.
// No UI: the result is shown by the tank stopping (and turning dark on a loss), then the level restarts.
public class TankGame : MonoBehaviour
{
    public enum GameState { Playing, Won, Lost }

    [Header("Level")]
    public float roadLength = 400f;
    public float roadWidth = 10f;
    public float firstEnemyZ = 60f;
    public Vector2 enemyGap = new Vector2(25f, 45f);   // distance between spawns (min, max)
    public float spawnAhead = 70f;                       // spawn when the player is this close
    public float enemyStartX = 35f;
    public float restartDelay = 3f;

    [Header("Camera")]
    public Vector3 cameraOffset = new Vector3(0f, 9f, -14f);
    public float cameraPitch = 22f;

    public GameState State { get; private set; } = GameState.Playing;
    public Transform Player { get; private set; }

    static readonly Color PlayerColor = new Color(0.33f, 0.42f, 0.22f);
    static readonly Color EnemyColor = new Color(0.55f, 0.18f, 0.15f);

    readonly List<EnemyTank> enemies = new List<EnemyTank>();
    readonly List<float> spawnPoints = new List<float>();
    TankBuilder.Parts playerParts;

    void Start()
    {
        BuildWorld();
        BuildPlayer();

        for (float z = firstEnemyZ; z < roadLength - 30f; z += Random.Range(enemyGap.x, enemyGap.y))
            spawnPoints.Add(z);
    }

    void Update()
    {
        if (State != GameState.Playing) return;

        float playerZ = Player.position.z;

        // Spawn enemies as the player approaches their spawn point.
        while (spawnPoints.Count > 0 && spawnPoints[0] - playerZ <= spawnAhead)
        {
            SpawnEnemy(spawnPoints[0]);
            spawnPoints.RemoveAt(0);
        }

        // Ran into an enemy?
        foreach (var e in enemies)
        {
            Vector3 d = e.transform.position - Player.position;
            if (Mathf.Abs(d.x) < 4.5f && Mathf.Abs(d.z) < 4.6f)
            {
                End(GameState.Lost);
                return;
            }
        }

        if (playerZ >= roadLength) End(GameState.Won);
    }

    void End(GameState result)
    {
        State = result;
        Debug.Log(result == GameState.Won ? "TankGame: reached the end, you win!" : "TankGame: road blocked, you lose!");
        if (result == GameState.Lost) TankBuilder.Tint(playerParts, new Color(0.12f, 0.12f, 0.12f));
        Invoke(nameof(Restart), restartDelay);
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    public EnemyTank FindEnemyNear(Vector3 pos, float radius)
    {
        foreach (var e in enemies)
        {
            Vector3 d = e.transform.position - pos;
            d.y = 0f;
            if (d.sqrMagnitude < radius * radius) return e;
        }
        return null;
    }

    public void RemoveEnemy(EnemyTank e) => enemies.Remove(e);

    void SpawnEnemy(float z)
    {
        float side = Random.value < 0.5f ? -1f : 1f;
        var parts = TankBuilder.Build("EnemyTank", EnemyColor);
        parts.root.position = new Vector3(side * enemyStartX, 0f, z);
        parts.root.rotation = Quaternion.Euler(0f, side > 0 ? -90f : 90f, 0f); // face the road

        var enemy = parts.root.gameObject.AddComponent<EnemyTank>();
        enemy.game = this;
        enemy.turret = parts.turret;
        enemy.targetX = Random.Range(-1.5f, 1.5f);
        enemies.Add(enemy);
    }

    void BuildPlayer()
    {
        playerParts = TankBuilder.Build("PlayerTank", PlayerColor);
        Player = playerParts.root;
        Player.position = Vector3.zero;

        var player = Player.gameObject.AddComponent<PlayerTank>();
        player.game = this;
        player.turret = playerParts.turret;
        player.muzzle = playerParts.muzzle;

        // Fixed camera behind and above the tank, moves with it.
        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
        cam.tag = "MainCamera";
        cam.farClipPlane = 500f;
        cam.transform.SetParent(Player, false);
        cam.transform.localPosition = cameraOffset;
        cam.transform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void BuildWorld()
    {
        var world = new GameObject("World").transform;

        var light = new GameObject("Sun", typeof(Light)).GetComponent<Light>();
        light.type = LightType.Directional;
        light.shadows = LightShadows.Soft;
        light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        light.transform.SetParent(world, true);

        float mid = roadLength * 0.5f;

        // Ground
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(0f, -0.1f, mid), new Vector3(300f, 0.1f, roadLength + 200f), new Color(0.35f, 0.45f, 0.25f)).name = "Ground";

        // Road
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(0f, -0.04f, mid), new Vector3(roadWidth, 0.1f, roadLength + 20f), new Color(0.3f, 0.3f, 0.3f)).name = "Road";

        // Centre dashes
        for (float z = 0f; z < roadLength; z += 8f)
            TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(0f, 0.02f, z), new Vector3(0.25f, 0.02f, 3f), new Color(0.85f, 0.85f, 0.85f)).name = "Dash";

        // Finish line + posts
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(0f, 0.03f, roadLength), new Vector3(roadWidth, 0.03f, 1.5f), Color.white).name = "FinishLine";
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(-roadWidth * 0.5f - 1f, 3f, roadLength), new Vector3(0.6f, 6f, 0.6f), Color.white).name = "FinishPost";
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3( roadWidth * 0.5f + 1f, 3f, roadLength), new Vector3(0.6f, 6f, 0.6f), Color.white).name = "FinishPost";
        TankBuilder.Primitive(PrimitiveType.Cube, world, new Vector3(0f, 6f, roadLength), new Vector3(roadWidth + 2.6f, 0.8f, 0.6f), Color.white).name = "FinishBanner";
    }
}
