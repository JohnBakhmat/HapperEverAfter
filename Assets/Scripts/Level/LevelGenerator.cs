using System.Collections.Generic;
using System.Linq;
using LDtkUnity;
using Object;
using UnityEngine;

namespace Level {
    public class LevelGenerator : MonoBehaviour {
        [SerializeField] private List<GameObject> rooms = new();
        [SerializeField] private int roomCount = 3;
        [SerializeField] private string seed = "Seed";
        [SerializeField] private bool useRandomSeed = false;
        [SerializeField] private Vector3 gap = new(0f, 0f, 0f);
        [SerializeField] private int pivotDirection = -1;
        private Vector3 pivot = Vector3.zero;


        private void Start() {
            GenerateLevel();
        }


        private void GenerateLevel() {
            if (useRandomSeed) 
                seed = Time.time.ToString();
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
            public bool isFinish;
            public bool isBossRoom;
            public bool isStart;
        }

        private void NukePortals() {
            var portals = GameObject.FindGameObjectsWithTag("Portal").ToList();
            portals.ForEach(p => p.GetComponent<Portal>().Disconnect());
        }
        
        private void ConnectPortals() {
            NukePortals();
            var rngGods = new System.Random(seed.GetHashCode());
            var portals = GameObject.FindGameObjectsWithTag("Portal").ToList();
            var shuffledPortals = portals
                .Select(p => {
                    var portal = p.GetComponent<Portal>();
                    var fields = p.GetComponent<LDtkFields>();
                    return new PortalDto {
                        portal = portal,
                        type = fields.GetEnum<PortalType>("PortalType"),
                        isFinish = fields.GetBool("IsFinish"),
                        isStart = fields.GetBool("IsStart"),
                        isBossRoom = fields.GetBool("IsBossRoom")
                    };
                })
                .ToList();

            //portal with same parent should not be connected
            var inPortals = shuffledPortals
                .Where(p => (p.type == PortalType.In || p.type == PortalType.InOut) && !p.isBossRoom)
                .ToList();
            
            var outPortals = shuffledPortals
                .Where(p => (p.type == PortalType.Out || p.type == PortalType.InOut) && !p.isBossRoom)
                .ToList();


            foreach (var portalDto in inPortals) {
                var portal = portalDto.portal;
                
                if (portal.IsConnected) continue;
                var parent = portal.transform.parent;
                
                var otherPortals = outPortals
                    .Where(p => 
                        p.portal.transform.parent != parent 
                        && !p.portal.IsConnected
                        && !p.isFinish
                    )
                    .Select(p => p.portal)
                    .ToList();
            
                if(otherPortals.Count == 0) continue;
                
                var otherPortalId = rngGods.Next(0, otherPortals.Count-1);
                var otherPortal = otherPortals[otherPortalId];
                portal.Connect(otherPortal);
                otherPortal.Connect(portal);


                var color = Color.HSVToRGB(
                    rngGods.Next(0, 255) / 255f,
                    1,
                    1
                );
                
                Debug.DrawLine(portal.transform.position, otherPortal.transform.position, color,20f);
                
                portal.gameObject.GetComponent<SpriteRenderer>().color = color;
                otherPortal.gameObject.GetComponent<SpriteRenderer>().color = color;
            }
            
            //Connect bossroom to finish
            var bossRoom = shuffledPortals
                .Where(p => p.isBossRoom && p.type == PortalType.In)
                .Select(p => p.portal).First();

            var finishRoom = shuffledPortals
                .Where(p => p.isFinish)
                .Select(p => p.portal)
                .First();
            bossRoom.Connect(finishRoom);
            finishRoom.Connect(bossRoom);

            Debug.DrawLine(bossRoom.transform.position, finishRoom.transform.position, Color.cyan,20f);

            //Connect bossroom to the portal that left.
            var bossRoomPortal = shuffledPortals
                .Where(p => p.isBossRoom && p.type == PortalType.Out)
                .Select(p => p.portal).First();

            var lastPortal = shuffledPortals
                .Where(p => (p.type == PortalType.In || p.type == PortalType.InOut) && !p.portal.IsConnected)
                .Select(p => p.portal).First();
            
            bossRoomPortal.Connect(lastPortal);
            lastPortal.Connect(bossRoomPortal);
            Debug.DrawLine(bossRoomPortal.transform.position, lastPortal.transform.position, Color.red,20f);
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