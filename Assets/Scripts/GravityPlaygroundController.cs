using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class GravityPlaygroundController : MonoBehaviour
{
    [SerializeField] private Transform gravityCore;
    [SerializeField] private Collider arenaFloor;
    [SerializeField] private Camera playgroundCamera;

    private readonly List<Rigidbody> spheres = new List<Rigidbody>();
    private readonly Color[] neonColors =
    {
        new Color(0f, 1f, 1f), new Color(1f, 0.05f, 0.6f),
        new Color(0.5f, 0.1f, 1f), new Color(0.2f, 1f, 0.15f),
        new Color(1f, 0.5f, 0.02f), new Color(0.1f, 0.4f, 1f)
    };

    private Material[] sphereMaterials;
    private Material[] trailMaterials;
    private readonly Vector3 cameraTarget = new Vector3(0f, 1.5f, 0f);
    private float yaw;
    private float pitch;
    private float distance;

    private void Awake()
    {
        if (gravityCore == null || arenaFloor == null || playgroundCamera == null)
        {
            Debug.LogError("Gravity Playground requires a core, floor collider, and camera.", this);
            enabled = false;
            return;
        }

        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
        if (lit == null || unlit == null)
        {
            Debug.LogError("Gravity Playground requires the URP Lit and Unlit shaders.", this);
            enabled = false;
            return;
        }

        sphereMaterials = new Material[neonColors.Length];
        trailMaterials = new Material[neonColors.Length];
        for (int i = 0; i < neonColors.Length; i++)
        {
            var material = new Material(lit);
            material.SetColor("_BaseColor", neonColors[i] * 0.5f);
            material.SetColor("_EmissionColor", neonColors[i] * 5f);
            material.SetFloat("_Smoothness", 0.65f);
            material.EnableKeyword("_EMISSION");
            sphereMaterials[i] = material;

            var trailMaterial = new Material(unlit);
            trailMaterial.SetColor("_BaseColor", neonColors[i] * 3f);
            trailMaterials[i] = trailMaterial;
        }

        Vector3 offset = playgroundCamera.transform.position - cameraTarget;
        distance = offset.magnitude;
        pitch = Mathf.Asin(offset.y / distance) * Mathf.Rad2Deg;
        yaw = Mathf.Atan2(offset.x, -offset.z) * Mathf.Rad2Deg;
    }

    private void Update()
    {
        for (int i = spheres.Count - 1; i >= 0; i--)
        {
            Rigidbody sphere = spheres[i];
            if (sphere == null)
                spheres.RemoveAt(i);
            else if (sphere.position.y < -20f)
            {
                Destroy(sphere.gameObject);
                spheres.RemoveAt(i);
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (mouse.leftButton.wasPressedThisFrame)
            {
                Ray ray = playgroundCamera.ScreenPointToRay(mouse.position.ReadValue());
                if (arenaFloor.Raycast(ray, out RaycastHit hit, 100f) && hit.normal.y > 0.9f)
                    SpawnSphere(hit.point);
            }

            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * 0.18f;
                pitch = Mathf.Clamp(pitch - delta.y * 0.18f, 20f, 80f);
            }

            distance = Mathf.Clamp(distance - mouse.scroll.ReadValue().y * 0.015f, 10f, 30f);
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            playgroundCamera.transform.position = cameraTarget + orbit * Vector3.back * distance;
            playgroundCamera.transform.LookAt(cameraTarget);
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            foreach (Rigidbody sphere in spheres)
            {
                if (sphere != null && sphere.gameObject.activeInHierarchy)
                    sphere.AddExplosionForce(18f, gravityCore.position, 0f, 0.6f, ForceMode.Impulse);
            }
        }
    }

    private void FixedUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.spaceKey.isPressed)
            return;

        foreach (Rigidbody sphere in spheres)
        {
            if (sphere == null || !sphere.gameObject.activeInHierarchy)
                continue;

            Vector3 toCore = gravityCore.position - sphere.position;
            Vector3 radial = toCore.normalized;
            Vector3 tangent = Vector3.Cross(Vector3.up, radial).normalized;
            Vector3 acceleration = toCore * 3f + tangent * 12f - sphere.linearVelocity * 0.8f;
            sphere.AddForce(acceleration, ForceMode.Acceleration);
        }
    }

    private void SpawnSphere(Vector3 point)
    {
        const float radius = 0.3f;
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "NeonSphere";
        sphere.transform.position = point + Vector3.up * (radius + 0.5f);
        sphere.transform.localScale = Vector3.one * radius * 2f;
        sphere.transform.SetParent(transform, true);

        int colorIndex = Random.Range(0, neonColors.Length);
        sphere.GetComponent<Renderer>().sharedMaterial = sphereMaterials[colorIndex];
        Rigidbody body = sphere.AddComponent<Rigidbody>();
        body.mass = 1f;
        body.linearDamping = 0.08f;
        body.angularDamping = 0.1f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        TrailRenderer trail = sphere.AddComponent<TrailRenderer>();
        trail.sharedMaterial = trailMaterials[colorIndex];
        trail.time = 0.65f;
        trail.startWidth = 0.16f;
        trail.endWidth = 0f;
        trail.minVertexDistance = 0.08f;
        trail.startColor = neonColors[colorIndex];
        trail.endColor = new Color(0f, 0f, 0f, 0f);
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows = false;
        spheres.Add(body);
    }

    private void OnDestroy()
    {
        if (sphereMaterials != null)
            foreach (Material material in sphereMaterials)
                if (material != null)
                    Destroy(material);
        if (trailMaterials != null)
            foreach (Material material in trailMaterials)
                if (material != null)
                    Destroy(material);
    }
}
