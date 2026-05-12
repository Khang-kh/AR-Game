using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using PinePie.SimpleJoystick;

public class UIController : MonoBehaviour
{
    public static UIController Instance { get; private set; }

    [Header("References")]
    public VuforiaManager vuforiaManager;
    public JoystickController joystick;

    [Header("UI Buttons")]
    public Button skill_1;
    public Button skill_2;
    public Button skill_3;
    public Button skill_4;
    public Button flyUp_btn;
    public Button flyDown_btn;

    private GameObject targetObj;
    private Movement movementScript;
    private Animation animScript;
    private GameObject lastTargetObj;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        UI_Setup(false, false);
    }

    void UI_Setup(bool targetActive, bool isCanFly)
    {
        skill_1.gameObject.SetActive(targetActive);
        skill_2.gameObject.SetActive(targetActive);
        skill_3.gameObject.SetActive(targetActive);
        skill_4.gameObject.SetActive(targetActive);
        flyUp_btn.gameObject.SetActive(isCanFly);
        flyDown_btn.gameObject.SetActive(isCanFly);
    }

    private void Update()
    {
        GameObject currentTarget = vuforiaManager.targetObj;

        if (currentTarget != null)
        {
            if (currentTarget != lastTargetObj)
            {
                SetupNewTarget(currentTarget);
            }
            Vector2 input = joystick.InputDirection;
            if (movementScript != null && input != Vector2.zero)
            {
                movementScript.HandleMovement(input.x, input.y);
                if(input.x != 0 || input.y != 0)
                {
                    animScript.PlayBoolAnim("IsWalking", true);
                }
                else
                {
                    animScript.PlayBoolAnim("IsWalking", false);
                }
            }
        }
        else
        {
            if (lastTargetObj != null)
            {
                UI_Setup(false, false);
                lastTargetObj = null;
                movementScript = null;
            }
        }
    }

    void SetupNewTarget(GameObject newObj)
    {
        lastTargetObj = newObj;
        movementScript = newObj.GetComponent<Movement>();
        animScript = newObj.GetComponent<Animation>();
        RemoveAllListeners();

        // Skill Buttons
        skill_1.onClick.AddListener(() => UseSkill(1));
        skill_2.onClick.AddListener(() => UseSkill(2));
        skill_3.onClick.AddListener(() => UseSkill(3));
        skill_4.onClick.AddListener(() => UseSkill(4));

        // Thiết lập sự kiện GIỮ cho nút Bay
        if (movementScript != null && vuforiaManager.currentActiveMapping.canFly)
        {
            AddEventTrigger(flyUp_btn.gameObject, EventTriggerType.PointerDown, () => movementScript.SetFlyDirection(1));
            AddEventTrigger(flyUp_btn.gameObject, EventTriggerType.PointerUp, () => movementScript.SetFlyDirection(0));

            AddEventTrigger(flyDown_btn.gameObject, EventTriggerType.PointerDown, () => movementScript.SetFlyDirection(-1));
            AddEventTrigger(flyDown_btn.gameObject, EventTriggerType.PointerUp, () => movementScript.SetFlyDirection(0));
        }
    }

    // Hàm bổ trợ để thêm Event Trigger bằng code
    void AddEventTrigger(GameObject obj, EventTriggerType type, UnityEngine.Events.UnityAction action)
    {
        EventTrigger trigger = obj.GetComponent<EventTrigger>() ?? obj.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener((data) => action());
        trigger.triggers.Add(entry);
    }

    void RemoveAllListeners()
    {
        skill_1.onClick.RemoveAllListeners();
        skill_2.onClick.RemoveAllListeners();
        skill_3.onClick.RemoveAllListeners();
        skill_4.onClick.RemoveAllListeners();

        // Xóa EventTrigger cũ để tránh trùng lặp
        if (flyUp_btn.GetComponent<EventTrigger>()) flyUp_btn.GetComponent<EventTrigger>().triggers.Clear();
        if (flyDown_btn.GetComponent<EventTrigger>()) flyDown_btn.GetComponent<EventTrigger>().triggers.Clear();
    }

    void UseSkill(int num) => Debug.Log("Skill " + num);
}