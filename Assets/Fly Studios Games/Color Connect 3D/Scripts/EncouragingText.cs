using System.Collections;
using UnityEngine.UI;
using UnityEngine;

namespace ColorConnect3D
{
    /// <summary>
    /// Displays encouraging text with color and animation based on a hit/fill value.
    /// </summary>
    [System.Serializable]
    public class TextState
    {
        [Tooltip("Possible text variants for this state.")]
        public string[] texts;
        [Tooltip("Text color for this state.")]
        public Color color;
        [Tooltip("Minimum slider/fill value this state applies to.")]
        public float min;
    }

    public class EncouragingText : MonoBehaviour
    {
        [Tooltip("States used to map the fill amount to text and color.")]
        public TextState[] states;
        [Tooltip("Animator driving show/hide of the encouraging text.")]
        public Animator anim;
        [Tooltip("UI Text label to update.")]
        public Text label;
        [Tooltip("Duration for displaying simple text.")]
        public float simpleTextTimeDuration;
        [Tooltip("Duration for displaying super items text.")]
        public float superItemsTimeDuration;

        /// <summary>
        /// Shows encouraging text based on the provided fill amount (uses array index).
        /// </summary>
        public void ShowText(int fillAmount)
        {
            if (states == null || states.Length == 0 || label == null || anim == null)
                return;

            // Guard against out-of-range index
            if (fillAmount < states.Length)
            {
                StartCoroutine(ShowRoutine(states[fillAmount]));
            }
        }

        private IEnumerator ShowRoutine(TextState state)
        {
            label.color = state.color;
            label.text = state.texts[Random.Range(0, state.texts.Length)];
            anim.SetBool("Show", true);
            yield return new WaitForSeconds(simpleTextTimeDuration);
            anim.SetBool("Show", false);
        }
    }
}