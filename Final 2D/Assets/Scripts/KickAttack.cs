using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore;

public class KickAttack : MonoBehaviour
{
    [SerializeField] public float _lifetime;
    [SerializeField] private Vector3 _kickAmount = Vector3.up;
    private float _timer;

    // Add a member variable to represent the timer.

    // ------------------------------------------------------------------------
    private void OnEnable()
    {
        gameObject.SetActive(true);
        _timer = _lifetime;
        // Setup timer
    }

    // ------------------------------------------------------------------------
    // Use a built-in Unity method that runs every frame...
    // Disable this GameObject when time runs out

    // ------------------------------------------------------------------------
    // Use a built-in Unity collision detection method...
    // Check if the colliding object has a Kickable component-
    //      if so, Kick it!
    void Update()
    {
        _timer -= Time.deltaTime;
       if (_timer <= 0.0f)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.GetComponent<Kickable>() != null )
        {
            // Debug.Log(" step 1: kick attack called");
            collision.gameObject.GetComponent<Kickable>().Kick(_kickAmount);
            
            
            
        } else
        {
            

        }
    }
}