using UnityEngine;
using WebXR;

public sealed class EnergyBeacon : MonoBehaviour
{
    [SerializeField] private ArchipelagoLocomotion player;
    [SerializeField] private Renderer crystal;
    [SerializeField] private Light beaconLight;
    [SerializeField] private AudioSource chime;
    [SerializeField] private Material activatedMaterial;

    private AudioClip tone;
    public bool IsActivated { get; private set; }

    private void Awake()
    {
        if (player == null || crystal == null || beaconLight == null || chime == null ||
            activatedMaterial == null)
        {
            Debug.LogError("Energy Beacon requires player, crystal, light, chime, and activated material.", this);
            enabled = false;
            return;
        }
        const int sampleRate = 22050;
        float[] samples = new float[sampleRate / 2];
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = Mathf.Min(t * 80f, 1f) * Mathf.Exp(-t * 9f);
            samples[i] = (Mathf.Sin(t * 2f * Mathf.PI * 660f) +
                0.4f * Mathf.Sin(t * 2f * Mathf.PI * 990f)) * envelope * 0.25f;
        }
        tone = AudioClip.Create("Energy Beacon Chime", samples.Length, 1, sampleRate, false);
        tone.SetData(samples, 0);
        chime.clip = tone;
    }

    private void Update()
    {
        if (IsActivated)
            return;
        Vector3 offset = player.PlayerCamera.transform.position - transform.position;
        bool approached = new Vector2(offset.x, offset.z).sqrMagnitude <= 2.5f * 2.5f &&
            Mathf.Abs(offset.y) < 3f;
        if (approached || IsTouching(player.LeftController) || IsTouching(player.RightController))
            Activate();
    }

    private bool IsTouching(WebXRController controller)
    {
        return controller.isControllerActive &&
            (controller.transform.position - crystal.transform.position).sqrMagnitude <= 0.7f * 0.7f;
    }

    private void Activate()
    {
        if (IsActivated)
            return;
        IsActivated = true;
        crystal.sharedMaterial = activatedMaterial;
        beaconLight.enabled = true;
        chime.Play();
    }

    private void OnDestroy()
    {
        if (tone != null)
            Destroy(tone);
    }
}
