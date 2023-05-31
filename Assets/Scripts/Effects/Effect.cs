using System.Linq;
using UnityEngine;

using Abstract;

namespace Effects
{
    public abstract class StatusEffect : ScriptableObject
    {
        public Effectable target;
        public float duration;
        public float power;
        public float timeRemaining;

        public bool isPermanent;
        public bool isStackable;
        public bool isUnique;
        public bool isBuff;
        public bool isDebuff;
        public bool isHidden;

        public virtual void Initialize(
            Effectable target,
            float duration,
            float power,
            bool isPermanent = false,
            bool isStackable = false,
            bool isUnique = false,
            bool isBuff = false,
            bool isHidden = false
        )
        {
            this.target = target;
            this.duration = duration;
            this.power = power;
            this.isPermanent = isPermanent;
            this.isStackable = isStackable;
            this.isUnique = isUnique;
            this.isBuff = isBuff;
            this.isHidden = isHidden;
            this.timeRemaining = duration;
        }

        public virtual void ApplyEffect()
        {
            if (!TargetExists())
                return;

            if (isUnique)
                ApplyUnique();
            else if (isStackable)
                ApplyStackable();
            else
                target.ApplyEffect(this);

            OnApply();
        }

        public virtual void RemoveEffect()
        {
            if (!TargetExists())
                return;

            target.RemoveEffect(this);

            OnRemove();
        }

        public virtual void UpdateEffect()
        {
            if (!TargetExists())
                return;

            if (isPermanent)
                return;

            timeRemaining -= Time.deltaTime;
            if (timeRemaining <= 0)
            {
                RemoveEffect();
            }

            OnTick();
        }

        public abstract void OnTick();
        public abstract void OnApply();
        public abstract void OnRemove();

        private void ApplyStackable()
        {
            foreach (var effect in target.Effects.Where(effect => effect.name == this.name))
            {
                effect.timeRemaining += duration;
                effect.power += power;
                return;
            }
            target.ApplyEffect(this);
        }

        private void ApplyUnique()
        {
            foreach (var effect in target.Effects.Where(effect => effect.name == this.name))
            {
                effect.RemoveEffect();
            }
            target.ApplyEffect(this);
        }

        private bool TargetExists()
        {
            if (target == null)
            {
                Debug.Log("No target for effect");
                return false;
            }
            return true;
        }
    }
}
