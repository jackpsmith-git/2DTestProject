using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField] private int maximumNumber;

    // Awake is called when loading an instance of the script component
    void Awake()
    {
        for (int i = 0; i <= maximumNumber; i++)
        {
            Debug.Log(i);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // FixedUpdate is a frame-rate independent update loop for physics calculations and is called at a fixed interval
    // that does not coincide with Update()
    void FixedUpdate()
    {
        
    }
}
