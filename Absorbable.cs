using UnityEngine;


//This component just needs to exist - the presence indicates "this can be absorbed"
//The PlayerStarCore will check: GetComponent<Absorbable>() != null
public class Absorbable : MonoBehaviour
{
    [Header("Absorption Properties")]
    public float massValue = 1f;           // How much the star grows
    public bool ignoreThreshold = false;   // Can always be absorbed regardless of size

    [Header("Visual Feedback")]
    public GameObject absorptionEffect;    // Optional particle effect

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
