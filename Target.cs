using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    public int pointValue;
    
    public ParticleSystem explosionParticle; 
    private float randomTorque = 2;
    private ObjectManager objectManager;
    private float minStrength = 14;
    private float maxStrength = 17; 
    private float spawnRangeX = 4;
    private float spawnRangeY = -6;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        objectManager = GameObject.Find("Object Manager").GetComponent<ObjectManager>();

        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);

        transform.position =  RandomSpawnPos();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minStrength, maxStrength);
    }

    private void OnMouseDown()
    {
        if (objectManager.isGameActive)
        {
            Destroy(gameObject);
            objectManager.UpdateScore(pointValue);
            Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);

        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        if (gameObject.CompareTag("Bad") != true)
        {
            objectManager.GameOver();
            objectManager.isGameActive = false;
        }
    }

    float RandomTorque()
    {
        return Random.Range(-randomTorque, randomTorque);

    }

    Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-spawnRangeX, spawnRangeX),spawnRangeY);

    }
}
