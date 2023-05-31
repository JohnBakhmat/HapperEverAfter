using LDtkUnity;

using UnityEngine;

namespace Level {
    public class RoomDto {
        public string id;
        public bool isRequired;
        public bool isUnique;
        public bool isItemRoom;
        public GameObject room;
        public LDtkComponentLevel levelComponent;

        public override string ToString() {
            return $"id:{id} isRequired:{isRequired} isUnique:{isUnique} isItemRoom:{isItemRoom}";
        }
    }
}