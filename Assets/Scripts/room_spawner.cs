using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.AI.Navigation;
using UnityEngine;

public class room_spawner : MonoBehaviour
{
    public List<GameObject> rooms;
    public List<GameObject> enemies;
    public int room_number = 0;
    public NavMeshSurface surface;
    private RNG rNG = new RNG();
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < 3; i++)
        {
            spawn_room();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    [ContextMenu("Spawn room")]
    public void spawn_room()
    {
        //TODO Might have to start thinking about where the game goes from here
        GameObject room = null;
        // Pick room
        if (room_number < 3)
        {
            room = rooms[0];
            Debug.Log("Safe; " + room_number.ToString());
        }
        else if (room_number < 39)
        {
            List<int> weights = new() {9, 2, 2, 2, 1, 2};
            room = rNG.WeightedChoice<GameObject>(rooms, weights);
            Debug.Log("Light; " + room_number.ToString());
        }
        else
        {
            List<int> weights = new() {6, 2, 2, 2, 4, 2}; // Yeah I could simplify the weights but I like keeping the raw numbers for the sake of keeping records
            room = rNG.WeightedChoice<GameObject>(rooms, weights);
            Debug.Log("Heavy; " + room_number.ToString());
        }
        // Spawn Enemy1 6 10
        if (room_number < 6)
        {
            
        }
        else if (room_number < 39)
        {
            if (Random.Range(0, 10) == 0)
            {
                enemy1 enemy;
                if (transform.eulerAngles.y == 180)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-1, 0.5F, -7.2F), Quaternion.Euler(new Vector3(0, 180, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F)};
                }
                else if (transform.eulerAngles.y == 270)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-7.2F, 0.5F, 1), Quaternion.Euler(new Vector3(0, 270, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 0)
                {
                    enemy = Instantiate(enemies[0], new Vector3(1, 0.5F, 7.2F), Quaternion.Euler(new Vector3(0, 0, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F)};
                }
                else if (transform.eulerAngles.y == 90)
                {
                    enemy = Instantiate(enemies[0], new Vector3(7.2F, 0.5F, -1), Quaternion.Euler(new Vector3(0, 90, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0)};
                }
                else
                {
                    Debug.LogWarning("room_spawner; cs:82");
                    enemy = new enemy1();
                }
                enemy.surface = surface;
            }
        }
        else if (room_number < int.MaxValue)
        {
            if (Random.Range(0, 5) == 0)
            {
                enemy1 enemy;
                if (transform.eulerAngles.y == 180)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-1, 0.5F, -7.2F), Quaternion.Euler(new Vector3(0, 180, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F)};
                }
                else if (transform.eulerAngles.y == 270)
                {
                    enemy = Instantiate(enemies[0], new Vector3(-7.2F, 0.5F, 1), Quaternion.Euler(new Vector3(0, 270, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0)};
                }
                else if (transform.eulerAngles.y == 0)
                {
                    enemy = Instantiate(enemies[0], new Vector3(1, 0.5F, 7.2F), Quaternion.Euler(new Vector3(0, 0, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(7.2F, 0.5F, 0), new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F)};
                }
                else if (transform.eulerAngles.y == 90)
                {
                    enemy = Instantiate(enemies[0], new Vector3(7.2F, 0.5F, -1), Quaternion.Euler(new Vector3(0, 90, 0))).GetComponent<enemy1>();
                    enemy.targets = new() {new Vector3(0, 0.5F, -7.2F), new Vector3(-7.2F, 0.5F, 0), new Vector3(0, 0.5F, 7.2F), new Vector3(7.2F, 0.5F, 0)};
                }
                else
                {
                    Debug.LogWarning("room_spawner; cs:117");
                    enemy = new enemy1();
                }
                enemy.surface = surface;
            }
        }
        // Spawn room, increase counter, rotate, clean up
        Instantiate(room, new Vector3(0, 0, 0), transform.rotation);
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
            spawn_room();
        }
    }
}
