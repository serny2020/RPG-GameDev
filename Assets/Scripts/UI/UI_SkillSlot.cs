using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private UI ui;
    private Image skillIcon;
    private RectTransform rect;
    private Button button;

    private Skill_DataSO skillData;

    public SkillType skillType;
    [SerializeField] private Image cooldownImage;
    [SerializeField] private string inputKeyName;
    [SerializeField] private TextMeshProUGUI inputKeyText;
    [SerializeField] private GameObject conflictSlot;

    private void Awake()
    {
        ui = GetComponentInParent<UI>();
        button = GetComponent<Button>();
        skillIcon = GetComponent<Image>();
        rect = GetComponent<RectTransform>();
    }

    private void OnValidate()
    {
        gameObject.name = "UI_SkillSlot - " + skillType.ToString();
    }

    // set up skill slot when unlock skill
    public void SetupSkillSlot(Skill_DataSO selectedSkill)
    {
        skillData = selectedSkill;

        var color = Color.black;
        color.a = .6f;
        cooldownImage.color = color;

        inputKeyText.text = inputKeyName;
        skillIcon.sprite = selectedSkill.icon;

        // lock conflict node
        if(conflictSlot != null)
            conflictSlot.SetActive(false);
    }

    // cooldown start counting during which skill can't be used
    public void StartCooldown(float cooldown)
    {
        cooldownImage.fillAmount = 1; // complete dark
        StartCoroutine(CooldownCo(cooldown));
    }

    // current cooldown ends
    public void ResetCooldown()
    {
        cooldownImage.fillAmount = 0; // cooldown complete
    }

    // cool down animation
    private IEnumerator CooldownCo(float duration)
    {
        float timePassed = 0;

        while (timePassed < duration)
        {
            timePassed = timePassed + Time.deltaTime;
            cooldownImage.fillAmount = 1f - timePassed / duration; // reveal skill slot by adjusting overlay image fillAmount 
            yield return null;
        }

        cooldownImage.fillAmount = 0; // cooldown complete
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(false, null);
    }

    // show tool tips for skill slot ui
    public void OnPointerEnter(PointerEventData eventData)
    {
        // exit if there is no skill data in the skill slot
        if (skillData == null)
            return;

        // show skill tool tips info, display nothing if skill slot is null
        ui.skillToolTip.ShowToolTip(true, rect, skillData, null); 
    }
}