using UnityEngine;

namespace Player {
    public class PlayerStealth : MonoBehaviour {
        [SerializeField] private bool isHidden;
        [SerializeField] private bool isLoud;

        public bool IsHidden {
            get => isHidden;
            set => isHidden = value;
        }

        public bool IsLoud {
            get => isLoud;
            set => isLoud = value;
        }
    }
}