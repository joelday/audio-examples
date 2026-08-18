using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays each assigned multichannel AudioClip through both playback paths -
/// AudioSource.clip (legacy) and AudioSource.generator - and mirrors console
/// errors on screen. Assign every (channel count x Load Type) variant under
/// test; button labels read the clip's own import state, so what you click is
/// what is actually configured.
///
/// Observed asymmetries this scene demonstrates (Unity 6000.6.0b8):
///  - Decompress On Load: 3ch/7ch play via .clip, but .generator refuses them
///    ("cannot be resolved to a valid speaker layout") - counts with no
///    speaker mode cannot instantiate on the generator path at all.
///  - Streaming (PCM): 3ch is silent on BOTH paths, and 7ch plays only one
///    lane (source ch4) on BOTH paths - the streamed route misroutes or drops
///    channels the preloaded route folds correctly.
/// </summary>
public class MultichannelGeneratorRepro : MonoBehaviour
{
    public AudioClip[] clips;

    AudioSource m_Source;
    ClipForwardingGenerator m_Wrapper;
    readonly List<string> m_Log = new();

    void Awake()
    {
        if (FindFirstObjectByType<AudioListener>() == null)
            gameObject.AddComponent<AudioListener>();
        m_Source = gameObject.AddComponent<AudioSource>();
        m_Wrapper = gameObject.AddComponent<ClipForwardingGenerator>();
        Application.logMessageReceived += OnLog;
#if UNITY_EDITOR
        // Route through the repro mixer so channel activity is visible in the
        // Audio Mixer window's master meter lanes - no surround monitoring rig
        // needed to see which lanes carry signal. Bound by path at runtime so the
        // scene has no serialized sub-asset reference to go stale.
        var mixer = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(
            "Assets/ReproMixer.mixer"
        );
        var master = mixer != null ? mixer.FindMatchingGroups("Master") : null;
        if (master != null && master.Length > 0)
            m_Source.outputAudioMixerGroup = master[0];
        else
            m_Log.Add("[Warning] ReproMixer.mixer not found; playing direct to output.");
#endif
    }

    void OnDestroy() => Application.logMessageReceived -= OnLog;

    void OnLog(string condition, string stackTrace, LogType type)
    {
        if (type is LogType.Error or LogType.Exception or LogType.Warning)
            m_Log.Add($"[{type}] {condition}");
    }

    bool m_Spatial3D;

    void PlayVia(AudioClip clip, bool generatorPath)
    {
        m_Source.Stop();
        m_Source.spatialBlend = m_Spatial3D ? 1f : 0f;
        m_Source.clip = null;
        m_Source.generator = null;
        // clip/resource/generator are ONE backing slot on AudioSource, so a bare
        // clip plays the legacy way whichever property assigns it. The generator
        // path is only reached through a forwarding IAudioGenerator (the seeking
        // example's ClipPlayerGenerator pattern), which is where CreateInstance
        // refuses no-layout channel counts.
        if (generatorPath)
        {
            m_Wrapper.clip = clip;
            m_Source.generator = m_Wrapper;
        }
        else
            m_Source.clip = clip;
        m_Source.Play();
        m_Log.Add(
            $"{clip.name} ({clip.channels}ch, {clip.loadType}, "
                + $"{(m_Spatial3D ? "3D" : "2D")}) via "
                + $"{(generatorPath ? "generator" : "clip")}: isPlaying={m_Source.isPlaying}"
        );
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 720, 700), GUI.skin.box);
        GUILayout.Label("Each clip through both paths. Labels read the clip's real import state.");
        GUILayout.Space(4);
        foreach (var clip in clips)
        {
            if (clip == null)
                continue;
            GUILayout.BeginHorizontal();
            GUILayout.Label($"{clip.name}  ({clip.channels}ch, {clip.loadType})", GUILayout.Width(340));
            if (GUILayout.Button("via .clip"))
                PlayVia(clip, generatorPath: false);
            if (GUILayout.Button("via generator wrapper"))
                PlayVia(clip, generatorPath: true);
            GUILayout.EndHorizontal();
        }
        // 2D vs 3D is the discriminator for the legacy-path defect: 2D playback
        // of no-layout counts drops every channel except LFE; 3D plays via the
        // spatialize fold.
        m_Spatial3D = GUILayout.Toggle(m_Spatial3D, " Spatial Blend 3D (off = 2D)");
        if (GUILayout.Button("Stop"))
            m_Source.Stop();
        GUILayout.Space(6);
        foreach (string line in m_Log)
            GUILayout.Label(line);
        GUILayout.EndArea();
    }
}
