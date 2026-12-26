using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor;
using UnityEngine.UI;
using System.Runtime.CompilerServices;
using UnityEngine.SceneManagement;
using System.Xml.Serialization;
using UnityEngine.InputSystem;
using System.Linq;
using UnityEngine.Audio;

public class player_script : MonoBehaviour, IConfigs, ISaves //TODO without 1s immunity player sometimes dies on spawn.
{
    public Rigidbody who;
    public Camera cam;
    public float camera_sensitivity = 53;
    public Image Vignette;
    public AudioSource EwICantMusic;
    public Slider energyBar;
    public Slider hungerBar;
    public Transform hand;
    public float voidImmunity = 1;
    public AudioMixer main;
    private float mainVolume = 100;
    private float musicVolume = 100;
    private List<RoomScript> safety = new List<RoomScript>();
    private Item item;
    private float cam_x = 0;
    private bool Alive = true;
    private float timer = 0;
    private float walkSpeed = 4;
    private float runSpeed = 8;
    private float jumpSpeed = 4;
    private bool running = false;
    private float energy = 2;
    private float hunger = 60;
    private float walkCost = 0.5F;
    private float runCost = 1.5F;
    private bool sprintToggle = true;
    private Misc misc = new Misc();

    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Vignette.color = new Color(0, 0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Alive)
        {
            float speed = new float(); // Yes I just made a new float cry about it
            RunEngine(ref speed);
            Movement(speed);
            // Energy usage
            if (running)
            {
                energy -= Time.deltaTime * runCost;
                hunger -= Time.deltaTime * (runSpeed / walkSpeed - 1); // Make hunger go down when you run on top of the normal 1
            }
            else if (InputSystem.actions.FindAction("Move").IsPressed())
            {
                energy -= Time.deltaTime * walkCost;
            }
            energy += Time.deltaTime;
            if (energy > 2)
            {
                energy = 2;
            }
            else if (energy < 0)
            {
                energy = 0;
            }
            energyBar.value = energy / 2;
            // Fade bar when full
            ColorBlock energyColourBlock = energyBar.colors;
            energyColourBlock.disabledColor = new Color(energyColourBlock.disabledColor.r, energyColourBlock.disabledColor.g, energyColourBlock.disabledColor.b, 1 - energy / 2);
            energyBar.colors = energyColourBlock;
            // Hunger
            hunger -= Time.deltaTime;
            hungerBar.value = hunger / 60;
            // Fade E -> F : R -> B
            ColorBlock hungerColourBlock = hungerBar.colors;
            hungerColourBlock.disabledColor = Color.Lerp(new Color(1, 0, 0), new Color(0, 1, 1), hunger / 60);
            hungerBar.colors = hungerColourBlock;
            // Starve
            if (hunger <= 0)
            {
                Alive = false;
            }
            // Holding items
            ItemHandler();
            voidImmunity -= Time.deltaTime;
        }
        else
        {
            timer += Time.deltaTime;
            if (timer > 2)
            {
                timer = 2;
            }
            Vignette.color = new Color(1, 0.5F, 0.5F, timer * 0.5F);
        }
        if (timer == 2)
        {
            SceneManager.LoadScene("MainMenu");
        }
        if (EwICantMusic.isPlaying == false)
        {
            EwICantMusic.Play();
        }
    }

    void LateUpdate()
    {
        if (safety.Count == 0)
        {
            Debug.Log("Oh dear...");
            if (voidImmunity <= 0)
            {
                Alive = false;
            }
        }
    }

    private void ItemHandler()
    {
        if (Time.timeScale != 0)
        {
            if (InputSystem.actions.FindAction("ItemDrop").WasPressedThisFrame())
            {
                DropItem(ref item);
            }
            // Do you want to pick it up?
            if (InputSystem.actions.FindAction("Interact").WasPressedThisFrame())
            {
                // Raycast
                RaycastHit[] hits = Physics.RaycastAll(cam.ScreenPointToRay(Input.mousePosition), 2);
                // Filter and Sort
                int hitIndex = misc.RaycastFilterAndReturnFirstIndex(hits);
                // Did it pass the filter?
                if (hitIndex != -1)
                {
                    // We got 'em >:)
                    RaycastHit hit = hits[hitIndex];
                    if (hit.collider.tag == "is_item")
                    {
                        if (GetItem() != null)
                        {
                            Debug.Log("Droping item"); //TODO remove log? if the console is clogged
                            DropItem(ref item);
                        }
                        // Set Item to it's script
                        SetItem(hit.collider.GetComponent<Item>());
                        // Don't want it bugging physics while it's in us
                        hit.collider.enabled = false;
                        // Also no shadow
                        hit.collider.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        GetItem().player = this; // Item might need ref to player script
                    }
                }
            }
            if (InputSystem.actions.FindAction("ItemUse").WasPressedThisFrame() && GetItem() != null)
            {
                GetItem().Use();
            }
            // If you have an item hold it
            if (GetItem() != null)
            {
                GetItem().transform.position = hand.position;
                GetItem().transform.rotation = hand.rotation;
                GetItem().transform.localScale = hand.localScale;
            }
        }
    }

    public void DropItem(ref Item item)
    {
        if (item != null)
        {
            //TODO better drop mechanic; look at other games
            item.transform.position = transform.position + transform.right * 1 + transform.up * 1;
            item.transform.localScale = new Vector3(1, 1, 1);
            item.transform.parent = null;
            Item itemScript = item.GetComponent<Item>();
            itemScript.safety = new List<RoomScript>();
            itemScript.immunity = 1;
            item.GetComponent<Collider>().enabled = true;
            item.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            Rigidbody itemRigidbody = item.GetComponent<Rigidbody>();
            if (itemRigidbody != null)
            {
                itemRigidbody.velocity = who.velocity;
                itemRigidbody.angularVelocity = new Vector3(0, 0, 0);
            }
            item = null;
        }
    }

    private void Movement(float speed)
    {
        if (IsGrounded() && InputSystem.actions.FindAction("Jump").IsPressed())
        {
            who.velocity = new Vector3(0, jumpSpeed, 0);
        }
        float y = who.velocity.y;
        who.velocity = transform.right * InputSystem.actions.FindAction("Move").ReadValue<Vector2>().y * speed + transform.forward * -1 * InputSystem.actions.FindAction("Move").ReadValue<Vector2>().x * speed;
        who.velocity = new Vector3(who.velocity.x, y, who.velocity.z);
        // Multiply mouse input values by 0.1 since all values are tuned around the old input systems measurements. Can't be bothered to re-tune all the values when I know it's roughly *0.1 and the slider has a pretty wide range
        // Also gotta check for time stop cause these values aren't scaled by Time.deltaTime
        if (Time.timeScale != 0)
        {
            who.transform.Rotate(new Vector3(0, 1, 0), InputSystem.actions.FindAction("Look").ReadValue<Vector2>().x * 0.1F * camera_sensitivity / 10);
            cam_x -= InputSystem.actions.FindAction("Look").ReadValue<Vector2>().y * 0.1F * camera_sensitivity / 10;
            cam_x = Math.Clamp(cam_x, -90, 90);
            cam.transform.localEulerAngles = new Vector3(cam_x, 90, 0);
        }
    }

    private void RunEngine(ref float speed)
    {
        // Can you run (move key down, has energy)? Also means letting go of move key aids in toggle sprint :)
        if (InputSystem.actions.FindAction("Move").ReadValue<Vector2>().magnitude > 0 && (energy > 1 || (running && energy > 0)))
        {
            if (sprintToggle) //TODO toggle sprint toggle
            {
                if (InputSystem.actions.FindAction("Sprint").WasPressedThisFrame())
                {
                    if (running)
                    {
                        running = false;
                    }
                    else
                    {
                        running  = true;
                    }
                }
            }
            else
            {
                if (InputSystem.actions.FindAction("Sprint").IsPressed())
                {
                    running = true;
                }
                else
                {
                    running = false;
                }
            }
        }
        else
        {
            running = false;
        }
        // If running -> speed
        if (running)
        {
            speed = runSpeed;
        }
        else
        {
            speed = walkSpeed;
        }
    }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position + new Vector3(0, -0.8F, 0), new Vector3(0, -0.2F, 0), 0.2F);
    }

    public void Death()
    {
        Alive = false;
    }

    //Configs boi
    public void LoadConfigs(Configs configs)
    {
        this.camera_sensitivity = configs.turnRateConfig;
        this.cam.fieldOfView = configs.fovConfig / this.cam.aspect; // FOV is vertical, div horizontal by width/height or mul by height/width
        this.sprintToggle = configs.sprintToggle;
        this.mainVolume = configs.volume;
        this.musicVolume = configs.volumeMusic;
        main.SetFloat("main", Mathf.Log10(mainVolume / 100) * 100 / 3); // Not entirely sure how but it works
        main.SetFloat("music", Mathf.Log10(musicVolume / 100) * 100 / 3);
    }

    public void SaveConfigs(ref Configs configs)
    {
        configs.turnRateConfig = this.camera_sensitivity;
        configs.fovConfig = this.cam.fieldOfView * this.cam.aspect; // FOV is measured vertically so i multiply by width/height
        configs.sprintToggle = this.sprintToggle;
        configs.volume = this.mainVolume;
        configs.volumeMusic = this.musicVolume;
    }

    public void LoadSave(Saves saves)
    {
        this.transform.position = saves.playerPosition;
        this.transform.rotation = saves.playerRotation;
        this.hunger = saves.playerHunger;
        this.energy = saves.playerStamina;
    }

    public void SaveSave(ref Saves saves)
    {
        saves.playerPosition = this.transform.position;
        saves.playerRotation = this.transform.rotation;
        saves.playerHunger = this.hunger;
        saves.playerStamina = this.energy;
    }

    public List<RoomScript> GetSafety()
    {
        return safety;
    }

    public void SetSafety(List<RoomScript> value)
    {
        safety = value;
    }

    public float GetHunger()
    {
        return hunger;
    }

    public void SetHunger(float value)
    {
        hunger = value;
    }

    public Item GetItem()
    {
        return item;
    }

    public void SetItem(Item value)
    {
        item = value;
    }
}
