using System.Linq;

using LDtkUnity;

using UnityEngine;
using UnityEngine.Events;

namespace Level {
    public class EntitySpawner : MonoBehaviour
    {
        [SerializeField]
        private GameObject entitiesParent;

        [SerializeField]
        private SerializableDictionary<EntityType, GameObject> prefabs;

        // A variable to hold function that will be called when the level is loaded
        public UnityEvent OnPhaseComplete;

        void Start()
        {
            var entities = entitiesParent.transform.GetComponentsInChildren<Transform>().ToList();
            entities.Remove(entitiesParent.transform);

            var roomId = entitiesParent.GetComponentInParent<LDtkComponentLevel>().Identifier;

            var i = 0;
            entities.ForEach(entity =>
            {
                i++;
                var fields = entity.gameObject.GetComponent<LDtkFields>();
                var entity_type = fields.GetEnum<EntityType>("EntityType");
                var instance = SpawnPrefab(prefabs[entity_type], entity.transform.position);

                var identity = instance.AddComponent<EntityIdentity>();

                identity.Setup(entity_type, i != 2 ? roomId : "Room2");

                Destroy(entity.gameObject);
            });

            if (OnPhaseComplete != null)
            {
                OnPhaseComplete.Invoke();
            }
        }

        GameObject SpawnPrefab(GameObject prefab, Vector3 position)
        {
            var instance = Instantiate(prefab, position, Quaternion.identity, entitiesParent.transform);
            instance.name = prefab.name + " " + position.ToString();
            return instance;
        }
    }
}
