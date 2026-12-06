using Unity.VisualScripting;
using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.

public class TimedDestroy : MonoBehaviour
{
    private float timeLeft;
      public void BeginTimer(float startTime)
    {
        // Inside the method here, set the value of our timer member variable to
        // the countdown start time parameter.

        timeLeft = startTime;

    }
    private void Update()
    {
    // Time.deltaTime is a variable provided to us by Unity that represents
    //      how much time has passed since the last frame.
    // In this method body, use Time.deltaTime to decrease the the value of 
    //      our timer member variable every frame.
        if (IsFinished() == false){
            timeLeft -= Time.deltaTime;
            
        } else {
         Destroy(gameObject);
        }
       
    }
     public float GetTimeLeft()
    {
        // STEP 4 -------------------------------------------------------------
        // REPLACE this line with a new line of code that reutrns the value of
        //      your time member variable.
        return timeLeft;
        // STEP 4 -------------------------------------------------------------
    }
    public bool IsFinished()
    {
        if (timeLeft <= 0.0f)
        {
            
            
            return true;

        } else
        {
            return false;
        }
    }
}
