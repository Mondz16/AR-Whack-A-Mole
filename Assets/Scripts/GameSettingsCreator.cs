using UnityEngine;
using Valari.WhackAMole.Data;

namespace Valari.WhackAMole.Editor
{
    public class GameSettingsCreator : MonoBehaviour
    {
        [ContextMenu("Create Default GameSettings")]
        public void CreateDefaultGameSettings()
        {
            // var settings = ScriptableObject.CreateInstance<GameSettings>();
            // UnityEditor.AssetDatabase.CreateAsset(settings, "Assets/GameSettings.asset");
            // UnityEditor.AssetDatabase.SaveAssets();
            Debug.Log("Created GameSettings.asset at Assets/GameSettings.asset");
        }
    }
}
