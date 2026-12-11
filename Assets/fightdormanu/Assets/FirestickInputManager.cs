using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FirestickInputManager : MonoBehaviour
{
    private static FirestickInputManager instance;
    private int powerupIndex;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        GameObject go = new GameObject("FirestickInputManager");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<FirestickInputManager>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureEventSystem();
        SelectFirstButtonIfNeeded();
    }

    private void OnDestroy()
    {
        if (instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureEventSystem();
        Invoke(nameof(SelectFirstButtonIfNeeded), 0.1f);
    }

    private void Update()
    {
        EnsureEventSystem();
        HandlePowerupCycle();
        HandleFightButton();
    }

    private void HandlePowerupCycle()
    {
        if (!GetPlayPausePressed()) return;

        // Cycle order per request: speedboost -> autoclick -> forcefield
        for (int tries = 0; tries < 3; tries++)
        {
            int idx = powerupIndex % 3;
            powerupIndex++;
            if (TryTriggerPowerup(idx))
                return;
        }
    }

    private bool TryTriggerPowerup(int idx)
    {
        if (idx == 0)
        {
            SpeedBoostManager speed = FindAnyObjectByTypeCompat<SpeedBoostManager>();
            if (speed != null && speed.boostButton != null && speed.boostButton.gameObject.activeInHierarchy && speed.boostButton.interactable)
            {
                speed.boostButton.onClick.Invoke();
                return true;
            }
        }
        else if (idx == 1)
        {
            AutoClickButtonController auto = FindAnyObjectByTypeCompat<AutoClickButtonController>();
            if (auto != null && auto.button1 != null && auto.button1.gameObject.activeInHierarchy && auto.button1.interactable)
            {
                auto.button1.onClick.Invoke();
                return true;
            }
        }
        else
        {
            FieldButtonController field = FindAnyObjectByTypeCompat<FieldButtonController>();
            if (field != null)
            {
                Button b = field.targetButton != null ? field.targetButton : field.GetComponent<Button>();
                if (b != null && b.gameObject.activeInHierarchy && b.interactable)
                {
                    b.onClick.Invoke();
                    return true;
                }
            }
        }
        return false;
    }

    private void HandleFightButton()
    {
        if (!GetFightPressed()) return;

        // If a UI element is focused, let the EventSystem/module handle submit.
        if (EventSystem.current != null)
        {
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (selected != null)
            {
                // Let StandaloneInputModule/InputSystemUIInputModule process Submit.
                return;
            }
        }

        // No UI focused: treat middle button as fight/action button.
        RandomButtonActivator[] activators = FindObjectsOfTypeCompat<RandomButtonActivator>();
        for (int i = 0; i < activators.Length; i++)
        {
            RandomButtonActivator a = activators[i];
            if (a == null || a.targetButton == null) continue;
            if (!a.targetButton.gameObject.activeInHierarchy) continue;
            if (!a.targetButton.interactable) continue;
            a.targetButton.onClick.Invoke();
            return;
        }
    }

    private static bool GetPlayPausePressed()
    {
        // Fire TV remote play/pause mappings vary; support common joystick buttons + keyboard P for testing.
        return Input.GetKeyDown(KeyCode.JoystickButton7)
            || Input.GetKeyDown(KeyCode.JoystickButton9)
            || Input.GetKeyDown(KeyCode.JoystickButton10)
            || Input.GetKeyDown(KeyCode.JoystickButton11)
            || Input.GetKeyDown(KeyCode.JoystickButton15)
            || Input.GetKeyDown(KeyCode.P)
            || Input.GetKeyDown(KeyCode.Joystick1Button7)
            || Input.GetKeyDown(KeyCode.Joystick1Button9);
    }

    private static bool GetFightPressed()
    {
        // Middle/select on Fire TV remote: joystick button 0 / return. (Space remains jump in platformer.)
        return Input.GetKeyDown(KeyCode.JoystickButton0)
            || Input.GetKeyDown(KeyCode.Return)
            || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.F);
    }

    private static void EnsureEventSystem()
    {
        EventSystem es = EventSystem.current;
        if (es == null)
            es = FindAnyObjectByTypeCompat<EventSystem>();

        if (es == null)
        {
            GameObject go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
            return;
        }

        if (es.GetComponent<BaseInputModule>() == null)
            es.gameObject.AddComponent<StandaloneInputModule>();
    }

    private void SelectFirstButtonIfNeeded()
    {
        if (EventSystem.current == null) return;
        if (EventSystem.current.currentSelectedGameObject != null) return;

        Button best = null;
        Button[] buttons = FindObjectsOfTypeCompat<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            Button b = buttons[i];
            if (b == null || !b.isActiveAndEnabled || !b.interactable) continue;
            // Skip the hidden/random target button; it is triggered by fight button.
            RandomButtonActivator r = b.GetComponentInParent<RandomButtonActivator>();
            if (r != null && r.targetButton == b) continue;

            if (best == null) best = b;
            // Prefer explicit scene switch/menu style buttons.
            if (b.GetComponent<UIButtonSceneSwitcher>() != null) { best = b; break; }
        }

        if (best != null)
            EventSystem.current.SetSelectedGameObject(best.gameObject);
    }

    private static T FindAnyObjectByTypeCompat<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);
#else
        return Object.FindObjectOfType<T>(true);
#endif
    }

    private static T[] FindObjectsOfTypeCompat<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return Object.FindObjectsByType<T>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
#else
        return Object.FindObjectsOfType<T>();
#endif
    }
}
