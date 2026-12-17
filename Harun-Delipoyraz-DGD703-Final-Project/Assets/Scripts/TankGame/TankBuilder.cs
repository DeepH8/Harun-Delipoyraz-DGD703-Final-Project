using System.Collections.Generic;
using UnityEngine;

// Builds a very simple tank out of primitives. Used for both the player and the enemies.
public static class TankBuilder
{
    public class Parts
    {
        public Transform root;    // whole tank
        public Transform turret;  // rotates around Y
        public Transform muzzle;  // end of the barrel, shells spawn here
        public List<Renderer> renderers = new List<Renderer>();
    }

    static readonly Color TrackColor = new Color(0.15f, 0.15f, 0.15f);

    public static Parts Build(string name, Color bodyColor)
    {
        var p = new Parts();
        p.root = new GameObject(name).transform;

        // Tracks
        Part(p, PrimitiveType.Cube, p.root, new Vector3(-1.7f, 0.45f, 0f), new Vector3(0.8f, 0.9f, 5f), TrackColor);
        Part(p, PrimitiveType.Cube, p.root, new Vector3( 1.7f, 0.45f, 0f), new Vector3(0.8f, 0.9f, 5f), TrackColor);

        // Hull
        Part(p, PrimitiveType.Cube, p.root, new Vector3(0f, 0.9f, 0f), new Vector3(2.6f, 0.8f, 4.6f), bodyColor);

        // Turret pivot + turret block
        p.turret = new GameObject("Turret").transform;
        p.turret.SetParent(p.root, false);
        p.turret.localPosition = new Vector3(0f, 1.3f, 0f);
        Part(p, PrimitiveType.Cube, p.turret, new Vector3(0f, 0.35f, -0.2f), new Vector3(1.9f, 0.7f, 2.2f), bodyColor * 0.85f);

        // Barrel (cylinder is 2 units tall, so scale.y 1.25 = 2.5 long)
        var barrel = Part(p, PrimitiveType.Cylinder, p.turret, new Vector3(0f, 0.4f, 2.1f), new Vector3(0.25f, 1.25f, 0.25f), TrackColor);
        barrel.localRotation = Quaternion.Euler(90f, 0f, 0f);

        p.muzzle = new GameObject("Muzzle").transform;
        p.muzzle.SetParent(p.turret, false);
        p.muzzle.localPosition = new Vector3(0f, 0.4f, 3.4f);

        return p;
    }

    public static void Tint(Parts p, Color c)
    {
        foreach (var r in p.renderers) r.material.color = c;
    }

    // Creates a primitive without a collider (gameplay uses simple distance checks).
    public static Transform Part(Parts p, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color)
    {
        var t = Primitive(type, parent, pos, scale, color);
        if (p != null) p.renderers.Add(t.GetComponent<Renderer>());
        return t;
    }

    public static Transform Primitive(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Color color)
    {
        var go = GameObject.CreatePrimitive(type);
        Object.Destroy(go.GetComponent<Collider>());
        var t = go.transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        t.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        return t;
    }
}
