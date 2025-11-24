using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public States startingState;
    States current;

    private void Awake()
    {
        current = startingState;
    }

    void Update()
    {
        if (current == null) return;

        States next = current.Run(gameObject);
        if (next!= current)
        {
            current = next;
        }
    }
}
