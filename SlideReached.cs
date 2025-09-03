using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class SlideReached : MonoBehaviour
{
    [SerializeField] private Transform slidePoint;
    [SerializeField] private float treshold = 0.02f;
    private bool slidePointReached = false;
    public UnityEvent OnReached;

    private void FixedUpdate()
    {
        SlidePointReached();
    }

    private void SlidePointReached()
    {
        float distance = Vector3.Distance(transform.position, slidePoint.position);

        if (distance < treshold && slidePointReached == false)
        {
            OnReached.Invoke();
            slidePointReached = true;
        }
        else if (distance < treshold)
        {
            slidePointReached = false;
        }
    }
}
