using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundData")]
public class SoundData : ScriptableObject
{
    [SerializeField] private SoundType type;
    [SerializeField] private AudioClip clip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    public SoundType Type => type;
    public AudioClip Clip => clip;
    public float Volume => volume;
}

