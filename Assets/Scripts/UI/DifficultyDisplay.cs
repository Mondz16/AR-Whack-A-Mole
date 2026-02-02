using UnityEngine;
using UnityEngine.UI;
using Valari.WhackAMole.Systems;

namespace Valari.WhackAMole.UI
{
    public class DifficultyDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Text difficultyText;
        [SerializeField] private Slider difficultySlider;
        [SerializeField] private string difficultyFormat = "Level {0}";
        
        private void Start()
        {
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnDifficultyLevelChanged += UpdateDifficultyDisplay;
                UpdateDifficultyDisplay(DifficultyManager.Instance.CurrentDifficultyLevel);
            }
        }
        
        private void OnDestroy()
        {
            if (DifficultyManager.Instance != null)
            {
                DifficultyManager.Instance.OnDifficultyLevelChanged -= UpdateDifficultyDisplay;
            }
        }
        
        private void UpdateDifficultyDisplay(int difficultyLevel)
        {
            if (difficultyText != null)
            {
                difficultyText.text = string.Format(difficultyFormat, difficultyLevel);
            }
            
            if (difficultySlider != null)
            {
                // Assuming max difficulty level is 10, adjust as needed
                difficultySlider.value = (float)difficultyLevel / 10f;
            }
        }
    }
}
