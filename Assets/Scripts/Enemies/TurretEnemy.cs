using System;
using UnityEngine;

[RequireComponent(typeof(Shoot))]
public class TurretEnemy : BaseEnemy
{
    [SerializeField] private float fireRate = 1.0f; // Time in seconds between shots
    [SerializeField] private float detectionRange = 3f; 
    private float timeSinceLastShot = 0.0f;

    private Shoot shoot;

    private PlayerController playerInstance;

    private void Awake()
    {
        GameManager.Instance.OnPlayerSpawned += (player) => playerInstance = player;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Start()
    {
        base.Start();

        shoot = GetComponent<Shoot>();

        if (fireRate <= 0)
        {
            fireRate = 1.0f; // Default fire rate if not set
            Debug.LogWarning("TurretEnemy: Fire rate not defined - setting to a default of 1 second");
        }

        shoot.OnShotFired += (velocity) => timeSinceLastShot = 0.0f;// Subscribe to the OnShotFired event
    }

    // Update is called once per frame
    void Update()
    {
        if (!playerInstance)
        {
            Debug.LogWarning("TurretEnemy: player instance is null. ensure event is subscribed correctly");
            return; //exit if playerInstance is null
        }

        sr.flipX = (playerInstance.transform.position.x < transform.position.x);

        if(!CheckDistance())
        {
            sr.color = Color.red; //change colour to red when player is in range
            return;
        }



        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

        if (stateInfo.IsName("Idle"))
        {
            timeSinceLastShot += Time.deltaTime;
            if (timeSinceLastShot >= fireRate)
            {
                anim.SetTrigger("Fire");
            }
        }
    }
    bool CheckDistance()
    {
        float disrtanceToPlayer = Mathf.Abs(playerInstance.transform.position.x - transform.position.x);
        return disrtanceToPlayer <= detectionRange;
    }

}
