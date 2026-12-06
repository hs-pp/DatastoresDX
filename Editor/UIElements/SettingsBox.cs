using DatastoresDX.Runtime.DataCollections;
using UnityEngine;
using UnityEngine.UIElements;

namespace DatastoresDX.Editor
{
    /// <summary>
    /// Editor settings for Datastores, shown over the faded details panel when no datastore is open.
    /// </summary>
    [UxmlElement]
    public partial class SettingsBox : VisualElement
    {
        private const string VIEW_UXML = "DatastoresDX/SettingsBox";
        private const string DELAY_SLIDER_TAG = "delay-slider";
        private const string DELAY_LABEL_TAG = "delay-label";
        private const float DELAY_STEP = 0.05f;

        private MinMaxSlider m_delaySlider;
        private Label m_delayLabel;

        public SettingsBox()
        {
            Resources.Load<VisualTreeAsset>(VIEW_UXML).CloneTree(this);
            m_delaySlider = this.Q<MinMaxSlider>(DELAY_SLIDER_TAG);
            m_delayLabel = this.Q<Label>(DELAY_LABEL_TAG);

            m_delaySlider.RegisterValueChangedCallback(evt =>
            {
                SoftRefSimulation.MinDelay = Snap(evt.newValue.x);
                SoftRefSimulation.MaxDelay = Snap(evt.newValue.y);
                Refresh();
            });

            Refresh();
        }

        // Rereads EditorPrefs in case another Datastores window changed them.
        public void Refresh()
        {
            float min = SoftRefSimulation.MinDelay;
            float max = SoftRefSimulation.MaxDelay;
            m_delaySlider.SetValueWithoutNotify(new Vector2(min, max));
            m_delayLabel.text = $"{min:0.00} – {max:0.00} s";
        }

        private static float Snap(float value)
        {
            return Mathf.Round(value / DELAY_STEP) * DELAY_STEP;
        }
    }
}
