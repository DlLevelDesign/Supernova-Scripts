using System;
using System.Collections.Generic;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;


//activates and deactivates stages when the player reaches and leaves them 
public class StageCoordinator : MonoBehaviour
{
    [SerializeField] private PlayerStarCore player;
    int currentstage = 0;
    int previousStage;
    int newStage;

    //[SerializeField] private GameObject stageS0;
    //[SerializeField] private GameObject stageS1;
    //[SerializeField] private GameObject stageS2;
    //[SerializeField] private GameObject stageS3;
    //[SerializeField] private GameObject stageS4;

    [SerializeField] private List<GameObject> _stages = new List<GameObject>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player != null)
        {
            currentstage = player.CurrentStage;
        }
        previousStage = -1;
        deactivateStage();
        activateStage();
    }


    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            newStage = player.CurrentStage;

            if (newStage != currentstage)
            {
                previousStage = currentstage;
                currentstage = newStage;
                activateStage();
                deactivateStage();
            }

        }
    }

    //starts fade in and turns on colliders 
    //have seperate fade in asteroids and then have the real ones with colliders pop in 
    //as the other ones disappear and are replaced with the real ones
    //maybe have the fade in logic on those asteroids?
    void fadein(float duration)
    {

    }

    void fadeout(float duration)
    {

    }
    
//have it loop and then return once its done
//go through loop dont do anything till this one?
//be carefull with logic could be going through and deactivating things that are already deactivated which i gues is fine
//maye i only need one function for this 

    void activateStage()
    {
        for (int index = 0; index < _stages.Count; index++)
        {
            if(index == currentstage)
            {
                _stages[index].SetActive(true);
            }
        }
    }
    void deactivateStage()
    {
        //if index is not equal to stage or previous stage setactive(False)
        for (int index = 0; index < _stages.Count; index++)
        {
            if (index != currentstage && index != previousStage) //shouldnt have to do this for actiavte stage but who knows
            {
                _stages[index].SetActive(false);
            }
        }
    }

}
