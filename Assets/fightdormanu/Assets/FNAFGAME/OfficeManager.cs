using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OfficeManager : MonoBehaviour
{
    [Header("POWER")]
    [SerializeField] private float maxPower = 100f;
    [SerializeField] private float power;
    [SerializeField] private Text powerText;

    [Header("POWER USAGE")]
    [SerializeField] private float idleDrain = 0.6f;
    [SerializeField] private float doorDrain = 1.5f;
    [SerializeField] private float lightDrain = 1.0f;
    [SerializeField] private float cameraDrain = 1.0f;

    public bool CamerasOpen { get; set; }

    public float Power => power;

    [Header("LEFT DOOR")]
    [SerializeField] private Transform leftDoor;
    [SerializeField] private Vector3 leftDoorOpenPos;
    [SerializeField] private Vector3 leftDoorClosedPos;

    [Header("RIGHT DOOR")]
    [SerializeField] private Transform rightDoor;
    [SerializeField] private Vector3 rightDoorOpenPos;
    [SerializeField] private Vector3 rightDoorClosedPos;

    [Header("DOOR SETTINGS")]
    [SerializeField] private float doorMoveSpeed = 6f;

    [Header("LIGHT OBJECTS")]
    [SerializeField] private GameObject leftLightObject;
    [SerializeField] private GameObject rightLightObject;

    [Header("BUTTONS")]
    [SerializeField] private Button leftDoorButton;
    [SerializeField] private Button rightDoorButton;
    [SerializeField] private Button leftLightButton;
    [SerializeField] private Button rightLightButton;

    [Header("BUTTON SOUNDS")]
    [SerializeField] private AudioSource doorAudioSource;
    [SerializeField] private AudioClip doorClip;
    [SerializeField] private AudioSource lightAudioSource;
    [SerializeField] private AudioClip lightClip;

    [Header("BLACKOUT")]
    [SerializeField] private GameObject blackoutScreen;
    [SerializeField] private string loseSceneName = "Lose";

    private bool leftDoorClosed;
    private bool rightDoorClosed;
    private bool leftLightOn;
    private bool rightLightOn;
    private bool powerOut;

    public bool LeftDoorClosed => leftDoorClosed;
    public bool RightDoorClosed => rightDoorClosed;
    public bool LeftLightOn => leftLightOn;
    public bool RightLightOn => rightLightOn;

    public bool PhysicalLeftLightOn
    {
        get
        {
            if (leftLightObject == null || rightLightObject == null)
                return leftLightOn;

            return leftLightObject.transform.position.x <= rightLightObject.transform.position.x
                ? leftLightOn
                : rightLightOn;
        }
    }

    public bool PhysicalRightLightOn
    {
        get
        {
            if (leftLightObject == null || rightLightObject == null)
                return rightLightOn;

            return leftLightObject.transform.position.x <= rightLightObject.transform.position.x
                ? rightLightOn
                : leftLightOn;
        }
    }

    void Awake()
    {
        if (leftDoorButton != null) leftDoorButton.onClick.AddListener(ToggleLeftDoor);
        if (rightDoorButton != null) rightDoorButton.onClick.AddListener(ToggleRightDoor);
        if (leftLightButton != null) leftLightButton.onClick.AddListener(ToggleLeftLight);
        if (rightLightButton != null) rightLightButton.onClick.AddListener(ToggleRightLight);
    }

    void Start()
    {
        power = maxPower;
        blackoutScreen.SetActive(false);

        leftDoor.position = leftDoorOpenPos;
        rightDoor.position = rightDoorOpenPos;

        leftLightObject.SetActive(false);
        rightLightObject.SetActive(false);

        UpdatePowerUI();
    }

    void Update()
    {
        if (powerOut) return;

        DrainPower();
        UpdatePowerUI();
        MoveDoors();

        if (power <= 0f)
            TriggerBlackout();
    }

    void DrainPower()
    {
        float usage = idleDrain;

        if (leftDoorClosed) usage += doorDrain;
        if (rightDoorClosed) usage += doorDrain;
        if (leftLightOn) usage += lightDrain;
        if (rightLightOn) usage += lightDrain;
        if (CamerasOpen) usage += cameraDrain;

        power -= usage * Time.deltaTime;
        power = Mathf.Clamp(power, 0f, maxPower);
    }

    void UpdatePowerUI()
    {
        if (powerText != null)
            powerText.text = "Power: " + Mathf.FloorToInt(power) + "%";
    }

    void MoveDoors()
    {
        Vector3 leftTarget = leftDoorClosed ? leftDoorClosedPos : leftDoorOpenPos;
        Vector3 rightTarget = rightDoorClosed ? rightDoorClosedPos : rightDoorOpenPos;

        leftDoor.position = Vector3.MoveTowards(leftDoor.position, leftTarget, doorMoveSpeed * Time.deltaTime);
        rightDoor.position = Vector3.MoveTowards(rightDoor.position, rightTarget, doorMoveSpeed * Time.deltaTime);
    }

    public void ToggleLeftDoor()
    {
        if (powerOut) return;

        leftDoorClosed = !leftDoorClosed;
        PlayDoorSound();
    }

    public void ToggleRightDoor()
    {
        if (powerOut) return;

        rightDoorClosed = !rightDoorClosed;
        PlayDoorSound();
    }

    public void ToggleLeftLight()
    {
        if (powerOut) return;

        leftLightOn = !leftLightOn;
        rightLightOn = false;

        leftLightObject.SetActive(leftLightOn);
        rightLightObject.SetActive(false);

        ToggleAudio(lightAudioSource, lightClip, leftLightOn);
    }

    public void ToggleRightLight()
    {
        if (powerOut) return;

        rightLightOn = !rightLightOn;
        leftLightOn = false;

        rightLightObject.SetActive(rightLightOn);
        leftLightObject.SetActive(false);

        ToggleAudio(lightAudioSource, lightClip, rightLightOn);
    }

    // Plays the door sound once per toggle so it does not loop while closed
    void PlayDoorSound()
    {
        if (!doorAudioSource || !doorClip) return;

        doorAudioSource.loop = false;
        doorAudioSource.Stop();
        doorAudioSource.PlayOneShot(doorClip);
    }

    // Plays sound when turned on, stops when turned off
    void ToggleAudio(AudioSource source, AudioClip clip, bool on)
    {
        if (!source || !clip) return;

        if (on)
        {
            source.clip = clip;
            source.loop = true;
            source.Play();
        }
        else
        {
            source.Stop();
            source.loop = false;
        }
    }

    void TriggerBlackout()
    {
        powerOut = true;
        power = 0f;

        leftDoorClosed = false;
        rightDoorClosed = false;
        leftLightOn = false;
        rightLightOn = false;

        leftLightObject.SetActive(false);
        rightLightObject.SetActive(false);

        if (doorAudioSource) doorAudioSource.Stop();
        if (lightAudioSource) lightAudioSource.Stop();

        blackoutScreen.SetActive(true);

        SceneManager.LoadScene(loseSceneName);
    }
}
