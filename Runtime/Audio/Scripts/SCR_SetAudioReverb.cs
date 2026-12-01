using UnityEngine;

namespace Core.Audio
{
    [DisallowMultipleComponent]
    public sealed class SetAudioReverb : MonoBehaviour
    {
        [Header("_")]
        [SerializeField] private float fade = 0;
        [SerializeField] private AudioReverbPreset preset = AudioReverbPreset.Off;

        private AudioReverbZone reverbZone = null;

        private void Awake()
        {
            GameObject obj = new("SetAudioReverbZone");
            obj.transform.parent = gameObject.transform;

            reverbZone = obj.AddComponent<AudioReverbZone>();
            reverbZone.reverbPreset = preset;
            reverbZone.gameObject.SetActive(false);
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (reverbZone == null)
            {
                return;
            }

            reverbZone.gameObject.SetActive(true);
            reverbZone.reverbPreset = preset;
            reverbZone.gameObject.SetActive(false);
        }
#endif
        public void Revert()
        {
            ManagerAudio.Instance.RevertReverb(fade);
        }
        public void Fade()
        {
            ManagerAudio.Instance.SetReverb(reverbZone, fade);
        }
    }
}
