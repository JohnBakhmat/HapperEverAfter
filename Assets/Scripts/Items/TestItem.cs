using Player;

using UnityEngine;

namespace Items {
    public class TestItem : Item
    {
        protected override void Action(PlayerInventory player)
        {
            Debug.Log("Using TestItem");
        }
    }
}




