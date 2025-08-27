using UnityEngine;

// attached to parent of all UIs for sharing tool tip info and tree node location
public class UI : MonoBehaviour
{
    public UI_SkillToolTip skillToolTip;

    private void Awake()
    {
        skillToolTip =
            GetComponentInChildren<UI_SkillToolTip>(); // used in tree node for calling corresponding location related methods
    }
}