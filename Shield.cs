using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : MonoBehaviour
{
    public void OnLetGo()
    {
        gameObject.transform.position = gameObject.transform.parent.position;
        gameObject.transform.rotation = gameObject.transform.parent.rotation;
    }
}
