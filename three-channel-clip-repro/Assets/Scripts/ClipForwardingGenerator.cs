using Unity.IntegerTime;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Minimal IAudioGenerator that forwards to <see cref="AudioClip.CreateInstance"/> -
/// the same pattern as ClipPlayerGenerator in this repo's
/// scriptable-processor-seeking example (PR #1). Assigning a bare AudioClip to
/// AudioSource.generator does NOT exercise the generator path: clip, resource and
/// generator are one backing slot, so the engine plays a clip the legacy way
/// regardless of which property assigned it. Only a forwarding generator like
/// this one reaches AudioClip.CreateInstance - where multichannel counts with no
/// speaker mode (3, 7) are refused.
/// </summary>
public class ClipForwardingGenerator : MonoBehaviour, IAudioGenerator
{
    public AudioClip clip;

    public bool isFinite => clip != null && ((IAudioGenerator)clip).isFinite;
    public bool isRealtime => clip != null && ((IAudioGenerator)clip).isRealtime;
    public DiscreteTime? length => clip != null ? ((IAudioGenerator)clip).length : null;

    public GeneratorInstance CreateInstance(
        ControlContext context,
        AudioFormat? nestedFormat,
        ProcessorInstance.CreationParameters parameters
    )
    {
        if (clip == null)
            return default;
        return clip.CreateInstance(context, nestedFormat, parameters);
    }
}
