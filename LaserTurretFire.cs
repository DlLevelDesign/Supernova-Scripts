using UnityEngine;

public class LaserTurretFire : MonoBehaviour
{
    public GameObject laser;
    public GameObject player;

    private float time = 0;
    private float timeSinceLastShot = 0;
    public float timeTillBurst = 3f;
    public float shotsPerBurst;
    public float secondsBetweenShot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        time = 0;
    }

    // Update is called once per frame
    void Update()
    {

        //transform.right = (player.transform.position - transform.position).normalized;
        //transform. = player.transform.position - transform.position;
        //new Vector3 diff = Vector3()
        //
        SpawnLaser();
    }
    //get it to start the burst after x seconds and then start firing every x seconds for each burst 
    void SpawnLaser()
    {
        time += Time.deltaTime;
        if (time >= timeTillBurst)
        {
            for(int i = 0; i < shotsPerBurst; i++)
            {
                if (timeSinceLastShot >= secondsBetweenShot)
                {
                    Instantiate(laser, this.transform.position, laser.transform.rotation);
                    timeSinceLastShot = 0;
                }
            }

            //laser.transform.rotation = this.gameObject.transform.rotation;
           // Instantiate(laser, this.transform.position, laser.transform.rotation);
            time = 0;
        }


    }
}
