using UnityEngine;
using UnityEngine.InputSystem;

public class CC : MonoBehaviour
{
    BoxCollider cube;
    SphereCollider sphere;

    void Start()
    {
        cube = GetComponent<BoxCollider>();
        sphere = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMove(InputValue input)
    {

    }
}
