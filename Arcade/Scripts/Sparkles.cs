using Kans;
namespace Arcade;

public sealed class Sparkles : Script
{
    public AudioClipAsset Chime, Touch, Drop, Gate, Finale;
    public Chase Camera = null!;
    const uint touchCount = 6;
    const float touchKickMetres = .04f, touchVolume = 1f;
    const uint chimeCount = 18;
    const float chimeKickMetres = .055f, chimeVolume = .687f;
    const uint dropCount = 28;
    const float dropKickMetres = .24f, dropVolume = .622f;
    const uint gateCount = 32;
    const float gateKickMetres = .12f, gateVolume = .697f;
    const uint finaleCount = 64;
    const float finaleKickMetres = .18f, finaleVolume = .652f;
    ParticleSystem particles = null!;
    AudioSource sound = null!;
    public const string Bus = "SFX";

    protected override void Start()
    {
        particles = GetComponent<ParticleSystem>()!;
        sound = AddComponent<AudioSource>();
        sound.Spatial = false;
        sound.Bus = Bus;
        AudioBus.SetMuted(Bus, Services.Get<Records>().Silent);
    }

    protected override void OnCollisionEnter(Collision hit)
    {
        if (System.Math.Abs(hit.RelativeVelocity.Y) > .7f) Play(Touch, touchCount, touchKickMetres, touchVolume);
    }

    public void Collect() => Play(Chime, chimeCount, chimeKickMetres, chimeVolume);
    public void Fall() => Play(Drop, dropCount, dropKickMetres, dropVolume);
    public void Save() => Play(Gate, gateCount, gateKickMetres, gateVolume);
    public void Finish() => Play(Finale, finaleCount, finaleKickMetres, finaleVolume);

    void Play(AudioClipAsset clip, uint count, float kick, float volume)
    {
        Camera.Pulse(kick);
        particles.Emit("Glints", count);
        sound.Volume = volume;
        sound.Clip = clip.Handle;
        sound.Play();
    }
}
