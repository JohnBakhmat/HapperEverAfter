using UnityEngine;

namespace Level {
    public class EntityIdentity : MonoBehaviour
    {
        public EntityType EntityType;
        public string RoomId;

        public void Setup(EntityType entity_type, string room_id)
        {
            EntityType = entity_type;
            RoomId = room_id;
        }
    }
}
