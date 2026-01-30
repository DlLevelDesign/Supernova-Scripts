using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class PlayerStarCore : MonoBehaviour
{
    [SerializeField] private Slider instabilitySlider;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private TextMeshProUGUI stageText;

    [Header("Star Size Settings")]
    public float currentStarSize = 1f;
    public float maxStarSize = 10f;
    public float startingStarSize = 1f;
    public float minStarSize = 0.5f;

    [Header("Absorption Settings")]
    public float absorbableThreshold = 0.8f;
    public float fixedGrowthAmount = 0.2f;

    [Header("Debug Info")]
    [SerializeField] private int currentStage = 0;
    public int CurrentStage => currentStage;

    [Header("Stage Settings")]
    public float[] stageRanges = { 1f, 2f, 4f, 6f, 8f, 10f };

    [Header("Shrinkage Settings")]
    public bool godMode = false;
    public float[] shrinkagePerStage = { 0.1f, 0.2f, 0.3f, 0.4f, 0.5f };

    [Header("Instability System")]
    public float currentInstability = 0f;
    public float maxInstability = 100f;
    public float instabilityDecayRate = 50f;  //How fast decay happens per second
    public float[] baseInstabilityPerStage = { 0f, 15f, 30f, 45f, 60f, 75f };

    [Header("Absorption Rate Tracking")]
    public float absorptionRateMultiplier = 5f;
    public float absorptionWindow = 1f;
    public List<float> recentAbsorptions = new List<float>(); //Stores mass amounts
    public List<float> absorptionTimestamps = new List<float>(); //Stores when they happened 

    [Header("Scoring System")]
    public float scorePerYPosition = 10f;        //Points per unit of Y distance
    public float manualSupernovaBonus = 300f;   //Flat bonus for manual explosion
    public float scorePerAbsorption = 10;

    [Header("Current Score (Read-Only)")]
    [SerializeField] private float currentScore = 0f;
    public float CurrentScore => currentScore;   //Public getter for UI

    float finalScore;
    

    [Header("Camera Settings")]
    public float cameraZoomSpeed = 2f;
    private float targetZoom = 10f;

    [Header("Visual Settings")]
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>(); 
        currentStarSize = startingStarSize;
        UpdateVisualSize();
        UpdateCurrentStage();

        Debug.Log($"PlayerStarCore initialized - Starting size: {currentStarSize}, Stage: {currentStage}");
    }

    // Update is called once per frame
    void Update()
    {
        // Test keys for manual growth/shrinkage  
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            GrowStar();
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            if (currentStage < shrinkagePerStage.Length)
            {
                float shrinkAmount = shrinkagePerStage[currentStage];
                currentStarSize -= shrinkAmount;
                currentStarSize = Mathf.Max(currentStarSize, minStarSize); // Don't go below min

                UpdateVisualSize();
                UpdateCurrentStage();

                Debug.Log($"Star shrunk! Size: {currentStarSize:F1}, Stage: {currentStage}");
            }
        }

        UpdateInstability();

        instabilitySlider.value = Mathf.Clamp01(currentInstability / maxInstability);

        
        if (Input.GetKeyDown(KeyCode.Space) && currentStage >= 3)
        {
            TriggerSupernova(true);
        }

        UpdateCurrentScore();

        CameraZoom();

        stageText.text = "Stage: " + CurrentStage.ToString();

    }

    void UpdateVisualSize()
    {
        transform.localScale = Vector3.one * currentStarSize;
    }
    void UpdateCurrentStage()
    {
        //Find what stage we're in based on size
        for (int i = stageRanges.Length - 1; i >= 0; i--)
        {
            if (currentStarSize >= stageRanges[i])
            {
                currentStage = i;
                ColorChange();
                break;
            }
        }
    }

    //Check if we can absorb an object based on its size
    public bool CanAbsorb(Transform otherObject)
    {
        // Try collider-based comparison first
        Collider2D otherCollider = otherObject.GetComponent<Collider2D>();
        Collider2D playerCollider = GetComponent<Collider2D>();

        if (otherCollider != null && playerCollider != null)
        {
            float otherSize = GetColliderSize(otherCollider);
            float playerSize = GetColliderSize(playerCollider);

            return otherSize < playerSize * absorbableThreshold;
        }

        // Fallback to current scale system
        float otherScale = otherObject.localScale.x;
        return otherScale < absorbableThreshold;
    }

    private float GetColliderSize(Collider2D collider)
    {
        if (collider is CircleCollider2D circle)
        {
            return circle.radius * 2f * collider.transform.lossyScale.x;
        }
        else
        {
            return collider.bounds.size.magnitude;
        }
    }

    //Grow the star when we absorb something
    public void GrowStar(float massAmount = 0f)
    {
        // Use parameter if provided, otherwise use fixed amount
        float growthAmount = massAmount > 0 ? massAmount : fixedGrowthAmount;

        currentStarSize += growthAmount;
        currentStarSize = Mathf.Min(currentStarSize, maxStarSize); //Don't exceed max

        UpdateVisualSize();
        UpdateCurrentStage();

        Debug.Log($"Star grew! Size: {currentStarSize:F1}, Stage: {currentStage}");
    }

    //Shrink the star when we hit something too big
    public void ShrinkStar()
    {
        if (godMode)
        {
            return;
        }
        else
        {
            if (currentStage < shrinkagePerStage.Length)
            {
                float shrinkAmount = shrinkagePerStage[currentStage];
                currentStarSize -= shrinkAmount;
                currentStarSize = Mathf.Max(currentStarSize, minStarSize); // Don't go below min

                UpdateVisualSize();
                UpdateCurrentStage();

                Debug.Log($"Star shrunk! Size: {currentStarSize:F1}, Stage: {currentStage}");
            }
        }

       
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"TRIGGER detected with: {other.name}"); 

        // Check if it's a neutral object first
        Neutral neutral = other.GetComponent<Neutral>();
        if (neutral != null)
        {
            Debug.Log($"Passed through neutral object {other.name}");
            return; // Exit early - no collision effects
        }

        InstantKill instantKill = other.GetComponent<InstantKill>();
        if (instantKill != null)
        {
            // GameManager.Instance.GameOver("EnergyCore caused auto-Supernova");
            currentInstability = 100 + maxInstability;
        }


        Absorbable absorbable = other.GetComponent<Absorbable>();

        if (absorbable != null) //Has the component
        {
            //Check size threshold (unless object ignores it)
            bool canAbsorbBySize = absorbable.ignoreThreshold || CanAbsorb(other.transform);

            if (canAbsorbBySize)
            {
                GrowStar(absorbable.massValue); //Use the component's mass value
                RecordAbsorption(absorbable.massValue);
                Debug.Log($"Absorbed {other.name}!");
                currentScore += scorePerAbsorption;
                Destroy(other.gameObject);
                
            }
            else
            {
                ShrinkStar();
                currentScore -= scorePerAbsorption;
                Debug.Log($"Hit {other.name} - too big!");
            }
        }
        else //No component = obstacle
        {
            ShrinkStar();
            Debug.Log($"Hit obstacle {other.name}!");
        }
    }

    void UpdateInstability()
    {
        if (godMode)
        {
            currentInstability = 0f;
            return;
        }

        float baseInstability = baseInstabilityPerStage[currentStage];
        float absorptionRate = GetRecentAbsorptionRate();
        float absorptionPenalty = absorptionRate * absorptionRateMultiplier;
        float targetInstability = baseInstability + absorptionPenalty;

        //Adjust base instability 
        //Move currentInstability toward that base value over time
        currentInstability = Mathf.MoveTowards(currentInstability, targetInstability, instabilityDecayRate * Time.deltaTime);

        //Debug.Log to see it working
        //Debug.Log($"Instability: {currentInstability:F1} (Base: {baseInstability:F1} + Penalty: {absorptionPenalty:F1})");

        CheckForSupernova();
    }

    void RecordAbsorption(float massAmount)
    {
        recentAbsorptions.Add(massAmount);  //Add massAmount to recentAbsorptions list
        absorptionTimestamps.Add(Time.time);//Add Time.time to absorptionTimestamps list
    }

    float GetRecentAbsorptionRate()
    {
        //Remove old entries 
        for (int i = absorptionTimestamps.Count - 1; i >= 0; i--)
        {
            if (Time.time - absorptionTimestamps[i] > absorptionWindow)
            {              
                recentAbsorptions.RemoveAt(i);
                absorptionTimestamps.RemoveAt(i);
            }
            
        }
        //Sum recent absorptions
        float totalMass = recentAbsorptions.Sum();
        //Return total mass
        return totalMass;
    }
    void CheckForSupernova()
    {
        if (currentInstability >= maxInstability)
        {
            TriggerSupernova(false);
        }
    }

    void TriggerSupernova(bool isManual = false)
    {
        
        Debug.Log("SUPERNOVA! The star has become too unstable!");

        if(isManual == true)
        {
            //calculate manual supernova score;
            finalScore = manualSupernovaBonus + currentScore;

            Debug.Log($"Manual Supernova! Final Score: {finalScore} (Base: {currentScore} + Bonus: {manualSupernovaBonus})");

            GameManager.Instance.GameOver("Manual Supernova - Perfect Timing!");
        }
        else
        {
            finalScore = currentScore;
            Debug.Log($"Automatic Supernova! Final Score: {currentScore} (No bonus)");
            GameManager.Instance.GameOver("Automatic Supernova - Instability Overload");
        }

        // Call GameManager's existing GameOver method
        

        //Add visual effects here later
        
    }

    void UpdateCurrentScore()
    {
        //OLD SCORE CODE
        ////Live score = Y position × Star size × score multiplier
        //float yPosition = transform.position.y;
        //currentScore = (yPosition * scorePerYPosition) * currentStarSize;

        ////Make sure score doesn't go negative if player goes below starting point
        if (currentScore < 0f)
            currentScore = 0f;



        if (scoreText != null)
        {
            if (GameManager.Instance.CurrentState == GameManager.GameState.GameOver)
            {
                scoreText.text = $"Score: {finalScore:F0}";
            }
            else
            {
                scoreText.text = $"Score: {currentScore:F0}";
            }

        }

    }

    void CameraZoom()
    {
        
        if (currentStage == 0)
        {
           targetZoom = 20;
        }
        if (currentStage == 1)
        {
            targetZoom = 35;
        }
        if (currentStage == 2)
        {
            targetZoom = 61;
        }
        if (currentStage == 3)
        {
            targetZoom = 107;
        }
        if (currentStage == 4)
        {
            targetZoom = 187;
        }

        mainCamera.orthographicSize = Mathf.Lerp(mainCamera.orthographicSize, targetZoom, Time.deltaTime * cameraZoomSpeed);

    }

    void ColorChange()
    {
        if (currentStage < 2)
        {
            spriteRenderer.color = Color.white;
        }
        else if(currentStage == 2)
        {
            spriteRenderer.color = Color.red;
        }
        else
        {
            spriteRenderer.color = Color.blue;
        }
            
        
    }

}
