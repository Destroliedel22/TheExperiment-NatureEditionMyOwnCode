using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CenterOfMass : MonoBehaviour
{
    public Vector3 centerOfMass;
    private Rigidbody _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = centerOfMass;
    }

    private void Update()
    {
        //checks if the game is currently running in the unity editor (play mode)
        #if UNITY_EDITOR
            _rb.centerOfMass = centerOfMass;
            _rb.WakeUp();
        #endif
    }

    //draws something in the world and in this situation a sphere
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position + transform.rotation * centerOfMass, 0.1f);
    }
}
