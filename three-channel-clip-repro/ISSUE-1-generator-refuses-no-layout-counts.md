# AudioClip.CreateInstance refuses channel counts the AudioSource clip path plays

**Version:** 6000.6.0b8 (project tracks the audio-examples repo's 6000.7 stream)

A 3-channel AudioClip (L / R / sub-bass - a standard music deliverable) imports,
previews (the inspector labels it 2.1), and plays when assigned to an
AudioSource. The same asset instantiated through the generator pipeline throws:

    ArgumentException: 'audioClip' has a channel count that cannot be converted to a valid speaker mode.
      UnityEngine.Audio.SampleProviderBindings.CreateGeneratorHeader (...)
      UnityEngine.AudioClip.CreateInstance (...)
      ClipForwardingGenerator.CreateInstance (Assets/Scripts/ClipForwardingGenerator.cs:31)
      UnityEngine.Audio.ScriptableGeneratorBindings.InstantiateGeneratorFromObject (...)
      UnityEngine.AudioSource:Play()

followed by "Assigned scriptable generator returned an invalid instance." and
silence. 7-channel clips fail identically.

The forwarding wrapper in the repro is the same pattern as ClipPlayerGenerator
in this repository's scriptable-processor-seeking example (PR #1), which
inherits the failure verbatim: any generator that composes clips as nested
instances cannot host these assets. Note that assigning the clip to
AudioSource.generator does NOT reproduce this - clip/resource/generator share
one backing slot and a bare clip plays the legacy way regardless of property -
so the generator pipeline's own clip instantiation is the only route to the
defect, and also the route every middleware/nested-generator use case takes.

**Expected:** the generator path applies the same channel semantics the clip
path and the import preview already apply (3ch = 2.1).

**Repro:** three-channel-clip-repro/Assets/Scenes/Repro.unity - press Play,
"via generator wrapper" on any Decompress On Load clip row.

**Question:** is the generator path intended to reject channel counts the clip
path accepts? If by design, is extending the speaker-mode mapping planned
before 6000.7 LTS?
