using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Unity.AI.Navigation;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class enemy1 : MonoBehaviour, IConfigs
{
    //private int rotations = 0;
    private Rigidbody KnightGetAsgored;
    private float StompCooldown = 0;
    [SerializeField]
    private float wait = 2.47F;
    private Misc misc = new Misc();
    private NavMeshAgent agent;
    private int rotations = 0;
    private int cycle = 0;
    private bool deaf = false;
    private GameObject hUD;
    private GameObject instantiatedDeafOMeter;
    public GameObject DeafOMeter;
    public NavMeshSurface surface;
    public List<Vector3> targets;
    public AudioSource Stomp;
    // Start is called before the first frame update
    void Start() //TODO deaf mode cause no hear = bad. rare but also I'm playing on mute so it'd help me :sob:
    {
        KnightGetAsgored = GameObject.Find("player").GetComponent<Rigidbody>();
        Stomp.Play();
        agent = GetComponent<NavMeshAgent>();
        surface.BuildNavMesh();
        ConfigManager.instance.LoadConfigs();
        hUD = GameObject.Find("HUD");
        instantiatedDeafOMeter = Instantiate(DeafOMeter, hUD.transform);
    }

    // Update is called once per frame
    void Update() // NavMesh note: leave the V-displacement as is. "too far" apparently means out of the 2 d.p range
    {
        if (wait <= 0)
        {
            // Justin Case
            if (agent.isOnNavMesh == false)
            {
                if (rotations == 4)
                {
                    Destroy(gameObject);
                }
                transform.Translate(new Vector3(0, 0, Time.deltaTime * 8));
                if (MathF.Abs(transform.position.x) > 7.2F || MathF.Abs(transform.position.z) > 7.2F)
                {
                    transform.position = new Vector3(transform.position.x / MathF.Abs(transform.position.x) * 7.2F, transform.position.y, transform.position.z / MathF.Abs(transform.position.z) * 7.2F);
                    transform.Rotate(new Vector3(0, 1, 0), 90F);
                    rotations += 1;
                }
                RaycastHit[] rHits = Physics.RaycastAll(transform.position, new Vector3(0, -1, 0), 4);
                int index = misc.RaycastFilterAndReturnFirstIndex(rHits);
                if (index != -1)
                {
                    transform.position -= new Vector3(0, rHits[index].distance - 1, 0);
                }
            }
            else
            {
                CycleAgent();
            }
        }
        else
        {
            wait -= Time.deltaTime; //TODO not sure if or when this is gonna be a problem but Debug.Break doesn't seem to pause deltaTime
        }
        //TODO At least it works but charging at bro would be kool
        // Stomp Sound. Credits to the Bass drum sound from scratch
        Image image = instantiatedDeafOMeter.GetComponentInChildren<Image>();
        StompCooldown -= Time.deltaTime;
        if (StompCooldown <= 0)
        {
            Stomp.Play();
            StompCooldown = 0.5F;
            instantiatedDeafOMeter.transform.LookAt(Camera.main.WorldToScreenPoint(transform.position), new Vector3(0, 0, -1));
        }
        image.color = new Color(image.color.r, image.color.g, image.color.b, StompCooldown * 2);
    }

    private void CycleAgent()
    {
        Debug.Log(cycle);
        Debug.Log(targets.Count);
        Debug.Log(agent.hasPath);
        if (cycle < targets.Count)
        {
            if (agent.hasPath == false)
            {
                agent.SetDestination(targets[cycle]);
            }
            else
            {
                if (agent.remainingDistance < 2)
                {
                    cycle += 1;
                    agent.ResetPath();
                    CycleAgent();
                    return;
                }
            }
        }
        else
        {
            Destroy(instantiatedDeafOMeter);
            Destroy(gameObject);
            return;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "is_player")
        {
            // Raycast to see if player is hidden
            RaycastHit[] hits = Physics.RaycastAll(transform.position, other.transform.position - transform.position, 7.3F);
            int hitIndex = misc.RaycastFilterAndReturnFirstIndex(hits);
            if (hitIndex != -1)
            {
                RaycastHit hit = hits[hitIndex];
                if (hit.collider.tag == "is_player")
                {
                    if(hit.distance <= 0.75)
                    {
                        KnightGetAsgored.constraints = RigidbodyConstraints.None;
                        KnightGetAsgored.AddForceAtPosition(new Vector3(MathF.Cos(MathF.PI * transform.rotation.y / 180) * 10, 0, MathF.Sin(MathF.PI * transform.rotation.y / 180) * 10), transform.position);
                        other.gameObject.GetComponent<player_script>().Death();
                    }
                    else
                    {
                        agent.SetDestination(other.transform.position);
                    }
                }
            }
        }
        else if (other.tag == "is_light")
        {
            Destroy(other.gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "is_player")
        {
            //TODO finish model
            // Raycast to see if player is hidden
            RaycastHit[] hits = Physics.RaycastAll(transform.position, other.transform.position - transform.position, 7.3F);
            int hitIndex = misc.RaycastFilterAndReturnFirstIndex(hits);
            if (hitIndex != -1)
            {
                RaycastHit hit = hits[hitIndex];
                if (hit.collider.tag == "is_player")
                {
                    KnightGetAsgored.constraints = RigidbodyConstraints.None;
                    KnightGetAsgored.AddForceAtPosition(new Vector3(MathF.Cos(MathF.PI * transform.rotation.y / 180) * 10, 0, MathF.Sin(MathF.PI * transform.rotation.y / 180) * 10), transform.position);
                    other.gameObject.GetComponent<player_script>().Death();
                }
            }
        }
        else if (other.tag == "is_light")
        {
            Destroy(other.gameObject);
        }
    }

    public void LoadConfigs(Configs configs)
    {
        this.deaf = configs.deaf;
    }

    public void SaveConfigs(ref Configs configs)
    {
        
    }
}
