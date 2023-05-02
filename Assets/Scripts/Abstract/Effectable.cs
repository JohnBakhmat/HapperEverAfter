using System.Collections.Generic;
using UnityEngine;

public abstract class Effectable : MonoBehaviour
{
    public List<StatusEffect> Effects { get; set; }
    public abstract void ApplyEffect(StatusEffect effect);
    public abstract void RemoveEffect(StatusEffect effect);
}