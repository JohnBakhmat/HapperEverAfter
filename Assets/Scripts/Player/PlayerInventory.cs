using System;
using System.Collections.Generic;

using Items;

using UnityEngine;

namespace Player {
    public class PlayerInventory : MonoBehaviour
    {
        [Range(0, 10)]
        [SerializeField] private int size;

        [SerializeField] private GameObject invGameObject;
        public bool IsFull => items.Count >= size;
        public bool IsEmpty => items.Count == 0;

        public List<Item> items = new();

        public void PickUp(Item item)
        {
            if (IsFull) return;

            items.Add(item);
            item.transform.parent = invGameObject.transform;
        }

        public void Drop() {
            if (IsEmpty) return;
            var item = items[0];
            items.Remove(item);
            item.transform.parent = null;
            item.Drop(this);
        }

        public void Use() {
            if (IsEmpty) return;
            var item = items[0];
            item.Use(this);
        }
        
        
        private void Update() {
            if (Input.GetKeyDown(KeyCode.G)) {
                Drop();
            }
            if (Input.GetKeyDown(KeyCode.F)) {
                Use();
            }
        }
    }
}