using UnityEngine;

public class Skill_SwordThrow : Skill_Base
{
    private SkillObject_Sword currentSword;
    private float currentThrowPower; // scaler factor for different throw power

    [Header("Trajectory prediction")] [SerializeField]
    private GameObject predictionDot;

    [SerializeField] private int numberOfDots = 20;
    [SerializeField] private float spaceBetweenDots = 0.5f;
    private Vector2 confirmedDirection;
    private float swordGravity; // used to calculate trajectory, value from the sword prefab
    private Transform[] dots;
    
    [Header("Regular Sword Upgrade")] [SerializeField]
    private GameObject swordPrefab; // get sword properties 

    [Range(0, 10)] [SerializeField] private float regularThrowPower = 5; // used to calculate trajectory 


    [Header("Pierce Sword Upgrade")] [SerializeField]
    private GameObject pierceSwordPrefab;

    public int pierceAmount = 2; // number of enemy to pierce through
    [Range(0, 10)] [SerializeField] private float pierceThrowPower = 5; // used to calculate trajectory 

    [Header("Spin Sword Upgrade")] [SerializeField]
    private GameObject spinSwordPrefab;

    public int maxDistance = 5; // max reaching distance 
    public float attackPerSecond = 6;
    public float maxSpinDuration = 3; // spin duration 
    [Range(0, 10)] [SerializeField] private float spinThrowPower = 5; // used to calculate trajectory 

    [Header("Bounce Sword Upgrade")] [SerializeField]
    private GameObject bounceSwordPrefab;

    public int bounceCount = 5;
    public float bounceSpeed = 12;
    [Range(0, 10)] [SerializeField] private float bounceThrowPower = 5; // used to calculate trajectory 

    protected override void Awake()
    {
        base.Awake();
        swordGravity =
            swordPrefab.GetComponent<Rigidbody2D>().gravityScale; // set gravity, used to calculate the sword throw
        dots = GenerateDots(); // create dots array
    }

    // method to create different instance of sword based on upgrade
    private GameObject GetSwordPrefab()
    {
        if (Unlocked(SkillUpgradeType.SwordThrow))
            return swordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Pierce))
            return pierceSwordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Spin))
            return spinSwordPrefab;
        if (Unlocked(SkillUpgradeType.SwordThrow_Bounce))
            return bounceSwordPrefab;
        return null;
    }
    
    // method to adjust throw power
    private void UpdateThrowPower()
    {
        switch (upgradeType)
        {
            case SkillUpgradeType.SwordThrow:
                currentThrowPower = regularThrowPower;
                break;
            case SkillUpgradeType.SwordThrow_Pierce:
                currentThrowPower = pierceThrowPower;
                break;
            case SkillUpgradeType.SwordThrow_Spin:
                currentThrowPower = spinThrowPower;
                break;
            case SkillUpgradeType.SwordThrow_Bounce:
                currentThrowPower = bounceThrowPower;
                break;
        }
    }
    
    // method to prevent fire multiple swords
    public override bool CanUseSkill()
    {
        UpdateThrowPower(); // set throw power depending on upgrade type
        if (currentSword != null)
        {
            currentSword.GetSwordBackToPlayer(); // allowed for fetching sword if sword is thrown
            return false;
        }

        return base.CanUseSkill();
    }

    // method to put dots on trajectory 
    // direction is the mouse direction relative to the player
    public void PredictTrajectory(Vector2 direction)
    {
        // place dots on the line of calculated trajectory 
        for (var i = 0; i < dots.Length; i++) dots[i].position = GetTrajectoryPoint(direction, i * spaceBetweenDots);
    }

    // method to calculate trajectory, need gravity and throw force 
    // t is the time of flying
    // kinematics equation for displacement under constant acceleration:
    // s = v_0 t + \frac{1}{2} * g * t^2
    private Vector2 GetTrajectoryPoint(Vector2 direction, float t)
    {
        var scaledThrowPower = currentThrowPower * 10;

        // This gives us the initial velocity - the starting speed and direction of the throw
        var initialVelocity = direction * scaledThrowPower;

        // Gravity pulls the sword down over time.
        // The longer it's in the air, the more it drops.
        var gravityEffect = 0.5f * Physics2D.gravity * swordGravity * (t * t);

        // We calculate how far the sword will travel after time 't'
        // by combining the initial throw direction with the gravity pull
        // s = v_0 t + \frac{1}{2} * g * t^2
        var predictedPoint = initialVelocity * t + gravityEffect;
        Vector2 playerPosition = transform.root.position; // position of root of all subtrees, which is the player
        return playerPosition + predictedPoint; // return the position of dots relative to player
    }

    public void ConfirmTrajectory(Vector2 direction)
    {
        confirmedDirection = direction;
    }

    public void EnableDots(bool enable)
    {
        // toggle visibility of dots in the dots array
        foreach (var t in dots) t.gameObject.SetActive(enable);
    }

    private Transform[] GenerateDots()
    {
        var newDots = new Transform[numberOfDots]; // initialize dots array

        // populate array of dots with prefabbed dots
        for (var i = 0; i < numberOfDots; i++)
        {
            // Instantiate function takes the prefab, spawn location is the current object with this attached script
            // no rotation and the instantiated object is child of the current object
            // newDots array stores the instantiated object's transform information
            newDots[i] = Instantiate(predictionDot, transform.position, Quaternion.identity, transform).transform;
            newDots[i].gameObject.SetActive(false); // set visibility to false when initialized 
        }

        return newDots;
    }

    // method to throw sword
    // logic is to create an instance of sword by setting its throw force and gravity, 
    // SkillObject_Sword (current sword) handle sword moving properties
    // if canComeback is false do trajectory otherwise moving back to player
    public void ThrowSword()
    {
        // get different type of prefab from unity ui reference 
        var swordPrefab = GetSwordPrefab();
        // throwing sword starts at the 2nd dot 
        // passing prefab sword to create instance 
        var newSword = Instantiate(swordPrefab, dots[1].position, Quaternion.identity);
        // , transform); // the last parameter of instantiate is setting the parent of the current instance which shouldn't be set

        // overwrite the instance of throwing sword by properties below
        currentSword = newSword.GetComponent<SkillObject_Sword>();
        // sword throw is determined by throwing force and gravity, which are set up via method below
        // first param used to get gravity, second one is for throwing force 
        currentSword.SetupSword(this, GetThrowPower()); // actual method throwing sword
        // set cooldown
        SetSkillOnCooldown();
    }

    // method set up initial throwing force 
    private Vector2 GetThrowPower()
    {
        return confirmedDirection * (currentThrowPower * 10);
    }


}