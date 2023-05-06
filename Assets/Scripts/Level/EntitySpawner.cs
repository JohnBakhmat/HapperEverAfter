using UnityEngine;
using System.Linq;

public class EntitySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject entitiesParent;

    [SerializeField]
    private SerializableDictionary<EntityType, GameObject> prefabs;

    void Start()
    {
        var entities = entitiesParent.transform.GetComponentsInChildren<Transform>().ToList();
        entities.Remove(entitiesParent.transform);

        entities.ForEach(entity =>
        {
            var fields = entity.gameObject.GetComponent<LDtkUnity.LDtkFields>();
            var entity_type = fields.GetEnum<EntityType>("EntityType");
            var instance = SpawnPrefab(prefabs[entity_type], entity.transform.position);
            Destroy(entity.gameObject);
        });
    }

    GameObject SpawnPrefab(GameObject prefab, Vector3 position)
    {
        return Instantiate(prefab, position, Quaternion.identity, entitiesParent.transform);
    }
}
