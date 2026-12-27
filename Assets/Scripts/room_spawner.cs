using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;

public class room_spawner : MonoBehaviour, ISaves
{
    public List<GameObject> rooms;
    public List<GameObject> enemies;
    public int room_number = 0;
    public NavMeshSurface surface;
    public UIBehaviourScript uIBehaviourScript;
    public RoomScript roomScript;
    private RNG rNG = new RNG();
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void InitRooms(List<GameObject> rooms, bool fromSave = false, int lastRoomNumber = 0, List<int> roomIndexs = null, List<Quaternion> rotations = null)
    {
        if (fromSave)
        {
            room_number = lastRoomNumber;
            for (int i = 0; i < 3; i += 1)
            {
                GameObject spawnedRoomObject = Instantiate(rooms[roomIndexs[i]], new Vector3(0, 0, 0), rotations[i]); // Not increasing room_number since the last save would've accounted for these rooms
                Debug.Log(i);
                Debug.Log(spawnedRoomObject);
                spawnedRoomObject.GetComponentInChildren<RoomScript>().fromSave = true;
            }
        }
        else
        {
            room_number = lastRoomNumber;
            for (int i = 0; i < 3; i += 1)
            {
                spawn_room();
            }
        }
    }

    [ContextMenu("Spawn room")]
    public void spawn_room(bool fromSave = false)
    {
        //TODO Might have to start thinking about where the game goes from here
        GameObject room = null;
        int roomIndex = 0;
        // Pick room
        if (room_number < 3)
        {
            roomIndex = 0;
            room = rooms[roomIndex];
            Debug.Log("Safe; " + room_number.ToString());
        }
        else if (room_number < 39) // Previous + 36
        {
            List<int> weights = new() {9, 2, 2, 2, 1, 2, 0};
            roomIndex = rNG.WeightedChoiceIndex<GameObject>(rooms, weights);
            room = rooms[roomIndex];
            Debug.Log("Light; " + room_number.ToString());
        }
        else if (room_number < int.MaxValue)
        {
            List<int> weights = new() {7, 2, 2, 2, 4, 2, 2}; // Yeah I could simplify the weights but I like keeping the raw numbers for the sake of keeping records
            roomIndex = rNG.WeightedChoiceIndex<GameObject>(rooms, weights);
            room = rooms[roomIndex];
            Debug.Log("Heavy; " + room_number.ToString());
        }
        // Spawn Enemy1 6 10
        if (room_number < 6)
        {
            
        }
        else if (room_number < 39) // Same as previous (aka Heavy)
        {
            if (UnityEngine.Random.Range(0, 10) == 0)
            {
                enemy1 enemy;
                if (transform.eulerAngles.y == 180)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-1, 0.5F, -7.2F), Quaternion.Euler(new Vector3(0, 270, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 270)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-7.2F, 0.5F, 1), Quaternion.Euler(new Vector3(0, 0, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F)};
                }
                else if (transform.eulerAngles.y == 0)
                {
                    enemy = Instantiate(enemies[0], new Vector3(1, 0.5F, 7.2F), Quaternion.Euler(new Vector3(0, 90, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 90)
                {
                    enemy = Instantiate(enemies[0], new Vector3(7.2F, 0.5F, -1), Quaternion.Euler(new Vector3(0, 280, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F)};
                }
                else
                {
                    Debug.LogWarning("room_spawner; cs:107");
                    enemy = new enemy1();
                }
                enemy.surface = surface;
            }
        }
        else if (room_number < int.MaxValue)
        {
            if (UnityEngine.Random.Range(0, 5) == 0)
            {
                enemy1 enemy;
                if (transform.eulerAngles.y == 180)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-1, 0.5F, -7.2F), Quaternion.Euler(new Vector3(0, 270, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 270)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-7.2F, 0.5F, 1), Quaternion.Euler(new Vector3(0, 0, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F)};
                }
                else if (transform.eulerAngles.y == 0)
                {
                    enemy = Instantiate(enemies[0], new Vector3(1, 0.5F, 7.2F), Quaternion.Euler(new Vector3(0, 90, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 90)
                {
                    enemy = Instantiate(enemies[0], new Vector3(7.2F, 0.5F, -1), Quaternion.Euler(new Vector3(0, 180, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F)};
                }
                else
                {
                    Debug.LogWarning("room_spawner; cs:140");
                    enemy = new enemy1();
                }
                enemy.surface = surface;
            }
        }
        // Spawn room, increase counter, rotate, clean up
        RoomScript spawnedRoom = Instantiate(room, new Vector3(0, 0, 0), transform.rotation).GetComponentInChildren<RoomScript>();
        spawnedRoom.roomPrefab = roomIndex;
        spawnedRoom.fromSave = fromSave;
        room_number += 1;
        transform.Rotate(new Vector3(0, 0, 90));
        List<GameObject> spawned_rooms = GameObject.FindGameObjectsWithTag("is_room").ToList();
        if (spawned_rooms.Count > 3)
        {
            Destroy(spawned_rooms[0]);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "is_player")
        {
            // Save
            if (other.GetComponent<player_script>().GetSafety().Count > 0) //TODO save AFTER spawning everything
            {
                SaveManager.instance.SaveSave();
            }
            // Spawning everything
            spawn_room();
            uIBehaviourScript.SetRoom(room_number);
            roomScript.RotateItems();
        }
    }

    public void LoadSave(Saves saves)
    {
        this.room_number = saves.room;
        this.transform.rotation = saves.centerRotation;
        if (room_number == 0)
        {
            InitRooms(rooms);
        }
        else
        {
            //transform.Rotate(new Vector3(0, 0, -180));
            InitRooms(rooms, true, room_number, saves.roomIndexes, saves.roomRotations);
        }
        uIBehaviourScript.SetRoom(room_number);
    }

    public void SaveSave(ref Saves saves)
    {
        saves.room = this.room_number;
        List<int> indexes = new List<int>();
        List<Quaternion> rotations = new List<Quaternion>();
        GameObject[] rooms = GameObject.FindGameObjectsWithTag("is_room");
        Debug.Log(rooms.Count());
        for (int i = 0; i < rooms.Count(); i += 1)
        {
            int index;
            Quaternion rotation;
            SerialiseRoom(rooms[i], out index, out rotation);
            indexes.Add(index);
            rotations.Add(rotation);
            Debug.Log("Saving Rooms...\nindex: " + index.ToString() + ";\nrotation: " + rotation.ToString() + ";\nrooms[i].name: " + rooms[i].name.ToString());
        }
        saves.roomIndexes = indexes;
        saves.roomRotations = rotations;
        saves.centerRotation = transform.rotation;
    }

    public void SerialiseRoom(GameObject room, out int index, out Quaternion rotation)
    {
        RoomScript script = room.GetComponentInChildren<RoomScript>();
        index = script.roomPrefab;
        rotation = script.transform.rotation;
    }
}
