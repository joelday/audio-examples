# three-channel-clip-repro

The same multichannel `AudioClip` behaves differently on the two playback paths:

With **Load Type: Decompress On Load** (PCM in memory):

| Path | 3-channel clip (L / R / sub-bass) | 7-channel clip |
|---|---|---|
| `AudioSource.clip` (legacy) | plays - the import preview labels it 2.1 | plays |
| `AudioSource.generator` | instance creation refused: *cannot be resolved to a valid speaker layout*; no audio | same refusal |

With **Load Type: Streaming** (PCM, uncompressed) the failure spreads to BOTH paths:

| Path | 3-channel clip | 7-channel clip |
|---|---|---|
| `AudioSource.clip` | silent | only source channel 4 audible; every other channel dropped |
| `AudioSource.generator` | silent | only source channel 4 audible |

A 6-channel (5.1) control clip is included in both import variants: its count
HAS a speaker mode, and it plays correctly on every path - the defects are
specific to counts without one.

The scene carries all import variants; button labels read each clip's
actual channel count and Load Type at runtime.

The generator path maps the clip's own channel count to an `AudioSpeakerMode` at
instance creation and rejects counts without one (3, 7) - the *requested* nested
`AudioFormat` doesn't enter into it. The same refusal reaches any
`IAudioGenerator` that forwards to `AudioClip.CreateInstance`, including
`ClipPlayerGenerator` in this repo's `scriptable-processor-seeking` example.

Channel 3 carrying sub-bass is a standard music deliverable, which is how this
was found (building middleware on the generator pipeline).

## Repro

Playback routes through `Assets/ReproMixer.mixer`: open **Window > Audio >
Audio Mixer** and watch the Master meter lanes to see which channels carry
signal - no multichannel monitoring hardware needed.

1. Open `Assets/Scenes/Repro.unity` (project targets 6000.6.0b8; also occurs on
   the 6000.7 alpha stream this repo tracks).
2. Press Play.
3. Click the four buttons. Expected: all four play. Actual: both
   `AudioSource.generator` paths log the speaker-layout refusal and stay silent,
   while both `AudioSource.clip` paths play the identical assets.

Both WAVs are synthesized sine tones (no licensed audio).
