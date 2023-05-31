using System;
using System.Collections.Generic;

using Items;

using UnityEngine;

namespace Player {
    public class PlayerInventory : MonoBehaviour
    {
        [Range(0, 10)]
        [SerializeField] private int size;
        [SerializeField] private int itemsInside;
        [SerializeField] private GameObject invGameObject;
        public bool IsFull { get => items.Count >= size; }
        public bool IsEmpty { get => items.Count == 0; }

        public List<Item> items = new();

        public void PickUp(Item item)
        {
            if (IsFull) return;

            items.Add(item);
            itemsInside = items.Count;
            item.transform.parent = invGameObject.transform;
        }

        private void Drop() {
            if (IsEmpty) return;
            var item = items[0];
            items.Remove(item);
            itemsInside = items.Count;
            item.transform.parent = null;
            item.Drop(this);
        }


        private void Update() {
            if (Input.GetKeyDown(KeyCode.G)) {
                Drop();
            }
        }
    }
}