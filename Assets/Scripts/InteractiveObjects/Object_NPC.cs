using UnityEngine;

public class Object_NPC : MonoBehaviour
{
    protected Transform player; // flip merchant direction according to player, this get init when player collide 
    protected UI ui; // used to show merchant tooltips, init in awake

    [SerializeField] private Transform npc;
    [SerializeField] private GameObject interactToolTip;
    private bool facingRight = true;

    [Header("Floaty Tooltip")] [SerializeField]
    private float floatSpeed = 8f;

    [SerializeField] private float floatRange = .1f;
    private Vector3 startPosition;

    protected virtual void Awake()
    {
        ui = FindFirstObjectByType<UI>(); // there is only one UI object in the game, search entire scene to get it during initialization
        startPosition = interactToolTip.transform.position; // used to flip facing direction to player
        interactToolTip.SetActive(false); // tooltips by default is hidden, show only when player trigger collider 
    }

    protected virtual void Update()
    {
        HandleNpcFlip(); // check facing direction
        HandleToolTipFloat(); // detect collision to show tooltips
    }
    
    // method to make tooltips of merchant float up down
    private void HandleToolTipFloat()
    {
        if (interactToolTip.activeSelf)
        {
            var yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
            interactToolTip.transform.position = startPosition + new Vector3(0, yOffset);
        }
    }

    // always facing toward player
    private void HandleNpcFlip()
    {
        if (player == null || npc == null)
            return;

        if (npc.position.x > player.position.x && facingRight)
        {
            npc.transform.Rotate(0, 180, 0);
            facingRight = false;
        }
        else if (npc.position.x < player.position.x && facingRight == false)
        {
            npc.transform.Rotate(0, 180, 0);
            facingRight = true;
        }
    }

    // trigger collider when player entered 
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        player = collision.transform; // used to flip merchant facing player
        interactToolTip.SetActive(true); // show tooltips
    }

    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        interactToolTip.SetActive(false);
    }
}