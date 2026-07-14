using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

namespace ColorConnect3D.UI
{
    [RequireComponent(typeof(UIDocument))]
    public class SceneMenuUIDocument : MonoBehaviour
    {
        [Serializable]
        public struct SceneEntry // Renamed for clarity
        {
            public string Label;
            public string SceneName;
            public Sprite Icon;
        }

        [Header("Menu Configuration")]
        [SerializeField] private string _containerName = "menu-container";
        [SerializeField] private List<SceneEntry> _scenes = new List<SceneEntry>();

        private VisualElement _container;

        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _container = root.Q<VisualElement>(_containerName);

            if (_container != null)
            {
                BuildMenu();
            }
            else
            {
                Debug.LogError($"[SceneMenu] Could not find container: {_containerName}");
            }
        }

        private void BuildMenu()
        {
            _container.Clear();
            ApplyContainerStyles(_container);

            foreach (var scene in _scenes)
            {
                _container.Add(CreateMenuButton(scene));
            }
        }

        private VisualElement CreateMenuButton(SceneEntry data)
        {
            // 1. Wrapper
            var wrapper = new VisualElement();
            ApplyWrapperStyles(wrapper);

            // 2. Icon
            var icon = new Image { sprite = data.Icon, scaleMode = ScaleMode.ScaleToFit };
            ApplyIconStyles(icon);
            wrapper.Add(icon);

            // 3. Label
            var label = new Label(data.Label);
            ApplyLabelStyles(label);
            wrapper.Add(label);

            // 4. Events
            wrapper.RegisterCallback<ClickEvent>(_ => SceneManager.LoadScene(data.SceneName));

            // Hover scale effect
            wrapper.RegisterCallback<MouseEnterEvent>(_ => wrapper.style.scale = new StyleScale(new Vector2(1.1f, 1.1f)));
            wrapper.RegisterCallback<MouseLeaveEvent>(_ => wrapper.style.scale = new StyleScale(Vector2.one));

            return wrapper;
        }

        #region Styling
        // Tip: Moving these to a .uss file is even better refactoring!

        private void ApplyContainerStyles(VisualElement ve)
        {
            var s = ve.style;
            s.flexDirection = FlexDirection.Row;
            s.justifyContent = Justify.Center;
            s.alignItems = Align.Center;
            s.backgroundColor = new Color(0.17f, 0.2f, 0.27f, 0.9f);
            s.borderTopLeftRadius = s.borderTopRightRadius = 25;
            s.borderBottomLeftRadius = s.borderBottomRightRadius = 25;
            s.paddingBottom = s.paddingTop = 15;
        }

        private void ApplyWrapperStyles(VisualElement ve)
        {
            ve.style.alignItems = Align.Center;
            ve.style.marginLeft = ve.style.marginRight = 15;
            ve.style.transitionDuration = new List<TimeValue> { new TimeValue(0.1f) };
        }

        private void ApplyIconStyles(Image img)
        {
            img.style.width = img.style.height = 150;
            img.style.marginBottom = 10;
        }

        private void ApplyLabelStyles(Label lbl)
        {
            lbl.style.color = new Color(0.33f, 0.33f, 0.33f);
            lbl.style.unityFontStyleAndWeight = FontStyle.Bold;
            lbl.style.fontSize = 35;
        }
        #endregion
    }
}