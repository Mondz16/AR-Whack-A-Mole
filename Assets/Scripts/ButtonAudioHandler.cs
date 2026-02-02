using UnityEngine;
using UnityEngine.UI;
using Valari.WhackAMole.Audio;

namespace Valari.WhackAMole.UI
{
    public class ButtonAudioHandler : MonoBehaviour
    {
        [Header("Button Audio Settings")]
        [SerializeField] private bool playOnClick = true;
        [SerializeField] private bool playOnHover = false;
        
        private Button button;
        private AudioManager audioManager;

        private void Awake()
        {
            button = GetComponent<Button>();
            audioManager = AudioManager.Instance;
            
            if (button != null && playOnClick)
            {
                button.onClick.AddListener(PlayButtonSFX);
            }
        }

        private void OnDestroy()
        {
            if (button != null && playOnClick)
            {
                button.onClick.RemoveListener(PlayButtonSFX);
            }
        }

        public void PlayButtonSFX()
        {
            if (audioManager != null)
            {
                audioManager.PlayButtonSFX();
            }
        }

        // Call this method from UI events if you want to play SFX on hover
        public void OnButtonHover()
        {
            if (playOnHover && audioManager != null)
            {
                audioManager.PlayButtonSFX();
            }
        }
    }
}

