using UI;

using UnityEngine;

namespace Enemy.Eyeball {
    public abstract class Detector : MonoBehaviour {
        [SerializeField] private DetectionUI dUI;
        [SerializeField] private float dAmount;
        [SerializeField] private float dMax;
        [SerializeField] private float dMin;
        [SerializeField] private float dLoss;
        [SerializeField] private DetectionState dState = DetectionState.Lost;

        private void Update() {
            Detect();
            if (dAmount > dMin)
                ForgetDetectionProgress(Time.deltaTime);
            UpdateUI();
        }

        private void UpdateUI() {
            dUI.SetDetectionProgress(dAmount / dMax);
        }
        
        protected bool IsDetectable(PlayerInteraction player) => !player.IsHidden;

        protected void AddDetectionProgress(float amount) {
            if(dAmount < dMax) dAmount += amount;
        }

        private void ForgetDetectionProgress(float amount) {
            dAmount -= amount * dLoss;
            if (dAmount < dMin) dAmount = dMin;
        }
        

        protected abstract void Detect();
    }
}