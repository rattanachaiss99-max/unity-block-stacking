using TMPro;
using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Handles level instantiation, progression, and optional randomization after the last level.
    /// </summary>
    public class LevelSystem : MonoBehaviour
    {
        public static LevelSystem Instance { get; private set; }

        private const string PrefKeyCurrentLevel = "Levels_Levels_System";
        // New: persistent display level number (1-based, shown in UI)
        private const string PrefKeyCurrentLevelNumber = "Levels_Current_Level_Number";
   
        [Header("Level Manager Settings")]
        [Tooltip("After reaching the last level, randomize future levels.")]
        public bool randomizeLevelsAfterLastLevel;

        [Tooltip("Parent transform under which the level prefab will be instantiated.")]
        public Transform instantiateInParent;

        [Header("Level Prefabs")]
        [Space]
        [Tooltip("List of level prefabs.")]
        public GameObject[] levelPrefabs;

        private GameObject instantiatedCurrentLevel;
        [Tooltip("UI text that shows the current level number.")]
        public TMP_Text currentLevelText;

        private int currentLevelIndex;
        // New: 1-based displayed level number that always increases
        private int currentLevelNumber;

        private int lastLevelIndex = -1;

        private void Awake()
        {
            Instance = this;

            // Restore saved prefab index and display number
            currentLevelIndex = PlayerPrefs.GetInt(PrefKeyCurrentLevel, 0);
            currentLevelNumber = PlayerPrefs.GetInt(PrefKeyCurrentLevelNumber, currentLevelIndex + 1);

            // Clamp/fix values and ensure index matches the progression phase
            if (levelPrefabs != null && levelPrefabs.Length > 0)
            {
                if (currentLevelNumber < 1) currentLevelNumber = 1;

                if (currentLevelNumber <= levelPrefabs.Length)
                {
                    // Still in sequential phase -> force index to match the display number
                    currentLevelIndex = Mathf.Clamp(currentLevelNumber - 1, 0, levelPrefabs.Length - 1);
                }
                else
                {
                    // Random phase -> keep the saved random index, but clamp it
                    currentLevelIndex = Mathf.Clamp(currentLevelIndex, 0, levelPrefabs.Length - 1);
                }
            }
            else
            {
                Debug.LogWarning("LevelPrefabs array is empty.");
            }

            lastLevelIndex = currentLevelIndex;
            GenerateNextLevel();
        }

        /// <summary>
        /// Advances to the next level and persists both the display number and prefab index.
        /// </summary>
        public void NextLevel()
        {
            // Increase the global/displayed level number
            currentLevelNumber++;

            if (levelPrefabs == null || levelPrefabs.Length == 0)
            {
                Debug.LogWarning("No level prefabs assigned.");
                return;
            }

            // Decide next prefab index based on phase
            if (randomizeLevelsAfterLastLevel && currentLevelNumber > levelPrefabs.Length)
            {
                // Random phase: pick a random prefab, avoid immediate repeat if possible
                int randomIndex;
                do
                {
                    randomIndex = Random.Range(0, levelPrefabs.Length);
                } while (randomIndex == lastLevelIndex && levelPrefabs.Length > 1);

                currentLevelIndex = randomIndex;
            }
            else
            {
                // Sequential phase (wrap if needed when randomization is disabled)
                currentLevelIndex = (currentLevelNumber - 1) % levelPrefabs.Length;
            }

            // Persist both index and display number
            PlayerPrefs.SetInt(PrefKeyCurrentLevel, currentLevelIndex);
            PlayerPrefs.SetInt(PrefKeyCurrentLevelNumber, currentLevelNumber);
            PlayerPrefs.Save();

            GenerateNextLevel();
        }

        /// <summary>
        /// Instantiates the current level and updates the UI text using the display number.
        /// </summary>
        public void GenerateNextLevel()
        {
            if (levelPrefabs == null || levelPrefabs.Length == 0)
            {
                Debug.LogWarning("No level prefabs assigned.");
                return;
            }

            if (instantiatedCurrentLevel != null)
                Destroy(instantiatedCurrentLevel);

            instantiatedCurrentLevel = Instantiate(levelPrefabs[currentLevelIndex], instantiateInParent);

            if (currentLevelText != null)
                currentLevelText.text = "Level " + currentLevelNumber.ToString();

            lastLevelIndex = currentLevelIndex;
        }

        private void OnApplicationQuit()
        {
            // Persist both index and display number on quit
            PlayerPrefs.SetInt(PrefKeyCurrentLevel, currentLevelIndex);
            PlayerPrefs.SetInt(PrefKeyCurrentLevelNumber, currentLevelNumber);
            PlayerPrefs.Save();
        }
    }
}