using System.Collections.Generic;
using System.Linq;

using LDtkUnity;

using Object;

using Unity.VisualScripting;

using UnityEngine;

namespace Level {
    public class LevelGenerator : MonoBehaviour {
        [SerializeField] private List<GameObject> rooms = new();
        [SerializeField] private int roomCount = 3;
        [SerializeField] private string seed = "Seed";
        [SerializeField] private Vector3 gap = new(0f, 0f, 0f);
        [SerializeField] private int pivotDirection = -1;
        private Vector3 pivot = Vector3.zero;


        private void Start() {
            GenerateLevel();
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.G)) GenerateLevel();
        }

        private void GenerateLevel() {
            NukeLevel();
            GenerateRooms();
            ConnectPortals();
        }

        private void SpawnRoom(RoomDto roomDto) {
            var size = roomDto.levelComponent.Size;
            var position = pivot;
            var newRoom = Instantiate(roomDto.room, position, Quaternion.identity);
            newRoom.gameObject.tag = "Room";
            pivot += new Vector3(0f, pivotDirection * (size.y + gap.y), 0f);
        }

        private enum PortalType {
            In,
            Out,
            InOut
        }

        private class PortalDto {
            public Portal portal;
            public PortalType type;
        }
        
        private void ConnectPortals() {
            var portals = GameObject.FindGameObjectsWithTag("Portal").ToList();
            var rngGods = new System.Random(seed.GetHashCode());
            
            var shuffledPortals = portals
                .Select(p => {
                    var portal = p.GetComponent<Portal>();
                    var type = p.GetComponent<LDtkFields>().GetEnum<PortalType>("PortalType");
                    return new PortalDto {
                        portal = portal,
                        type = type
                    };
                })
                .ToList()
                .Shuffle(rngGods)
                .ToList();

            //portal with same parent should not be connected
            var inPortals = shuffledPortals
                .Where(p => p.type == PortalType.In || p.type == PortalType.InOut)
                .ToList();
            
            var outPortals = shuffledPortals
                .Where(p => p.type == PortalType.Out || p.type == PortalType.InOut)
                .ToList();
            
            
            foreach (var portalDto in inPortals) {
                var portal = portalDto.portal;
                
                if (portal.IsConnected) continue;
                var parent = portal.transform.parent;
                
                var otherPortals = outPortals
                    .Where(p => p.portal.transform.parent != parent && !p.portal.IsConnected)
                    .Select(p => p.portal)
                    .ToList();
                
                var otherPortal = otherPortals[rngGods.Next(otherPortals.Count)];
                portal.Connect(otherPortal);
                otherPortal.Connect(portal);
                
                var color = Color.HSVToRGB(
                    rngGods.Next(0, 255)/ 255f, 
                    1,
                    1
                    );
                portal.gameObject.GetComponent<SpriteRenderer>().color = color;
                otherPortal.gameObject.GetComponent<SpriteRenderer>().color = color;
            }
        }


        private void NukeLevel() {
            var rooms = GameObject.FindGameObjectsWithTag("Room");
            foreach (var room in rooms) Destroy(room);
            pivot = Vector3.zero;
        }


        private void GenerateRooms() {
            //Get rooms info
            var roomData = new List<RoomDto>();
            foreach (var room in rooms) {
                var fields = room.gameObject.GetComponent<LDtkFields>();

                if (!fields) fields = room.GetComponentInChildren<LDtkFields>();

                var levelDto = new RoomDto {
                    id = fields.name,
                    isRequired = fields.GetBool("isRequired"),
                    isUnique = fields.GetBool("isUnique"),
                    isItemRoom = fields.GetBool("isItemRoom"),
                    room = room,
                    levelComponent = fields.gameObject.GetComponent<LDtkComponentLevel>()
                };
                roomData.Add(levelDto);
            }

            var requiredRooms = roomData.Where(r => r.isRequired);
            foreach (var room in requiredRooms) SpawnRoom(room);

            var rngGods = new System.Random(seed.GetHashCode());

            var notRequired = roomData
                .Where(r => !r.isRequired).ToList();

            if (notRequired.Count < roomCount) {
                var diff = roomCount - notRequired.Count;
                //Pad with non unique rooms
                notRequired = notRequired
                    .SelectMany(t =>
                        Enumerable.Repeat(t, t.isUnique ? 1 : diff)
                    )
                    .ToList();
            }

            notRequired = notRequired.Shuffle(rngGods).Take(roomCount).ToList();

            foreach (var roomDto in notRequired) SpawnRoom(roomDto);
        }
    }
}