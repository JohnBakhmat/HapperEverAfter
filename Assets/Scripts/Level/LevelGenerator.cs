using System.Collections.Generic;
using System.Linq;
using LDtkUnity;

using UnityEngine;

namespace Level {
    public class LevelGenerator : MonoBehaviour {
        [SerializeField] private List<GameObject> rooms = new();
        [SerializeField] private int roomCount = 3;
        [SerializeField] private string seed = "Seed";
        [SerializeField] private Vector3 gap = new(0f, 0f, 0f);
        [SerializeField] private int pivotDirection = -1;

        private Vector3 pivot = Vector3.zero;
        
        private void GenerateLevel() {
            
            //Get rooms info
            var roomData = new List<RoomDto>();
            foreach (var room in rooms) {
                var fields = room.gameObject.GetComponent<LDtkFields>();

                if (!fields) {
                    fields = room.GetComponentInChildren<LDtkFields>();
                }
                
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
            foreach (var room in requiredRooms) {
                SpawnRoom(room);
            }

            var rngGods = new System.Random(seed.GetHashCode());

            var notRequired = roomData
                .Where(r => !r.isRequired).ToList();

            // if (notRequired.Count < roomCount) {
            //     var diff = roomCount - notRequired.Count;
            //     //Pad with non unique rooms
            //     notRequired = notRequired
            //         .SelectMany(t=>
            //             Enumerable.Repeat(t, t.isUnique ? 1 : diff)
            //             )
            //         .ToList();
            // }
            //
            notRequired = notRequired.Shuffle(rngGods).Take(roomCount).ToList();

            foreach (var roomDto in notRequired) {
                SpawnRoom(roomDto);
            }

        }

        private void SpawnRoom(RoomDto roomDto) {
            var size = roomDto.levelComponent.Size;
            var position = pivot;
            var newRoom = Instantiate(roomDto.room, position, Quaternion.identity);
            newRoom.gameObject.tag = "Room";
            pivot += new Vector3(0f, pivotDirection * (size.y+gap.y), 0f);
        }
        
        private void NukeLevel() {
            var rooms = GameObject.FindGameObjectsWithTag("Room");
            foreach (var room in rooms) {
                Destroy(room);
            }
            pivot = Vector3.zero;
        }
        
        private void Start() {
            GenerateLevel();
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.G)) {
                NukeLevel();
                GenerateLevel();
            }
        }
    }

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
