using UnityEngine;
using UnityEngine.UI;
using Valari.WhackAMole.Audio;

namespace Valari.WhackAMole.UI
{
    public class AudioSettings : MonoBehaviour
    {
        [Header("Audio Control UI")]
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider bgmVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Toggle bgmToggle;
        [SerializeField] private Toggle sfxToggle;

        private AudioManager audioManager;

        private void Start()
        {
            audioManager = AudioManager.Instance;
            
            if (audioManager == null)
            {
                Debug.LogWarning("AudioSettings: AudioManager not found!");
                return;
            }

            // Initialize UI elements with current values
            InitializeUI();
            
            // Subscribe to UI events
            SubscribeToUIEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeFromUIEvents();
        }

        private void InitializeUI()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.value = AudioListener.volume;
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.value = audioManager.BGMVolume;
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = audioManager.SFXVolume;
            }

            if (bgmToggle != null)
            {
                bgmToggle.isOn = !audioManager.IsBGMMuted;
            }

            if (sfxToggle != null)
            {
                sfxToggle.isOn = !audioManager.IsSFXMuted;
            }
        }

        private void SubscribeToUIEvents()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            }

            if (bgmToggle != null)
            {
                bgmToggle.onValueChanged.AddListener(OnBGMToggleChanged);
            }

            if (sfxToggle != null)
            {
                sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged);
            }
        }

        private void UnsubscribeFromUIEvents()
        {
            if (masterVolumeSlider != null)
            {
                masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            }

            if (bgmVolumeSlider != null)
            {
                bgmVolumeSlider.onValueChanged.RemoveListener(OnBGMVolumeChanged);
            }

            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);
            }

            if (bgmToggle != null)
            {
                bgmToggle.onValueChanged.RemoveListener(OnBGMToggleChanged);
            }

            if (sfxToggle != null)
            {
                sfxToggle.onValueChanged.RemoveListener(OnSFXToggleChanged);
            }
        }

        private void OnMasterVolumeChanged(float value)
        {
            if (audioManager != null)
            {
                audioManager.SetMasterVolume(value);
            }
        }

        private void OnBGMVolumeChanged(float value)
        {
            if (audioManager != null)
            {
                audioManager.SetBGMVolume(value);
            }
        }

        private void OnSFXVolumeChanged(float value)
        {
            if (audioManager != null)
            {
                audioManager.SetSFXVolume(value);
            }
        }

        private void OnBGMToggleChanged(bool isOn)
        {
            if (audioManager != null)
            {
                if (isOn != !audioManager.IsBGMMuted)
                {
                    audioManager.ToggleBGM();
                }
            }
        }

        private void OnSFXToggleChanged(bool isOn)
        {
            if (audioManager != null)
            {
                if (isOn != !audioManager.IsSFXMuted)
                {
                    audioManager.ToggleSFX();
                }
            }
        }

        // Public methods for external calls
        public void ToggleBGM()
        {
            if (audioManager != null)
            {
                audioManager.ToggleBGM();
                if (bgmToggle != null)
                {
                    bgmToggle.isOn = !audioManager.IsBGMMuted;
                }
            }
        }

        public void ToggleSFX()
        {
            if (audioManager != null)
            {
                audioManager.ToggleSFX();
                if (sfxToggle != null)
                {
                    sfxToggle.isOn = !audioManager.IsSFXMuted;
                }
            }
        }
    }
}

