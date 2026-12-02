using Unity.VisualScripting;
using UnityEngine;

// Add an enum to represent an item's rarity.

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    // Add a member variable to represent this item's rarity.

    private bool _wasKicked;
    private GameController _gameController;
    private float _inertia = 8.0f;
    private TimedDestroy _timer;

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
        _wasKicked = true;
        Debug.Log("step 2: kick called");
        
        // Add the input force to the rigidbody to make the item fly.

        _rigidbody.AddForce(force * _inertia, ForceMode2D.Impulse);
          

        // Let the GameController know this object was kicked.
        _gameController.Kicked(gameObject);
        
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If this object was kicked, explode.
        if (_wasKicked == true)
        {
            float beginTime = 2.0f;
            _timer.BeginTimer(beginTime);
            while ( _timer.IsFinished() == false)
            {
                Debug.Log(_timer.GetTimeLeft());
            }
            Explode();
        }
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.
        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.transform.SetParent(gameObject.transform);


        // Destroy this item.
        Destroy(gameObject);
    }
}
