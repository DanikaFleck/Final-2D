using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Mono.Cecil.Cil;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Analytics;

// Add an enum to represent an item's rarity.
public enum Rarity {Common = 0, Uncommon = 1, Rare = 2};

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.

    private bool _wasKicked = false;
    private GameController _gameController;
    private float _inertia = 8.0f;
    [SerializeField] private TimedDestroy _timer;
    float startTime = 0.4f;
    public Rarity itemRarity;
    [SerializeField] private AudioManager audioManager;
    private int debugIndex = 1;
    


    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
    }

   
    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.
        if (_wasKicked == false){
            _wasKicked = true;
            // Debug.Log("step 2: kick called");
            // Debug.Log(debugIndex);
        
            // Add the input force to the rigidbody to make the item fly.

            _rigidbody.AddForce(force * _inertia, ForceMode2D.Impulse);
        

            // Let the GameController know this object was kicked.
            
            _gameController.Kicked(gameObject, itemRarity);
        } else
        {
            return;
        }
        
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        

        // If this object was kicked, explode.
        if (_wasKicked == true)
        {
           
            Explode();
            
        }
    }

  
    //-----------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        
        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.transform.position = gameObject.transform.position;
        
        
        // Playing sound
        audioManager.PlaySFX();

        explosion.GetComponent<TimedDestroy>().BeginTimer(startTime);

        // Destroy this item.
       if (_timer.IsFinished() == true){
            Destroy(gameObject);
            
            return;
        }  
        
        
    }
}
