# 2D AudioSource playback of no-layout channel counts drops every channel except LFE

**Version:** 6000.6.0b8

With spatialBlend = 0 (2D), an AudioSource playing a clip whose channel count
maps to no speaker mode plays almost nothing:

Channel presence measured on a virtual audio device's per-channel meters
(Unity outputs discrete 5.1 to the 6-channel device), so the observations are
engine output, independent of any downstream monitoring:

| Clip | 2D (spatialBlend 0) | 3D (spatialBlend 1) | Import preview |
|---|---|---|---|
| 3-channel (L/R/sub) | no signal on any output channel | plays (spatialize fold) | plays, labeled 2.1 |
| 6-channel 5.1 (control) | plays, discrete lanes | plays | plays |
| 7-channel | ONLY the LFE output lane carries signal (source ch4) | plays | plays |

The LFE lane surviving while every other channel is dropped suggests the 2D
path's channel mapping bails partway rather than falling back to the fold the
3D path (and the import preview) uses. No warning or error is logged - channel
data disappears silently, which for music with sub-bass on channel 3 means the
whole asset is silent with no diagnostic.

**Expected:** 2D playback folds no-layout counts the way the import preview
and the 3D path already do - or logs why it cannot.

**Repro:** three-channel-clip-repro/Assets/Scenes/Repro.unity - press Play,
leave the Spatial Blend toggle off (2D), "via .clip" on each row; flip the
toggle to hear the 3D behavior.
