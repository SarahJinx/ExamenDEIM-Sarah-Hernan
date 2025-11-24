using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class States : ScriptableObject
{
    public Action[] action;
    public States[] nextState;

    public abstract States Run(GameObject owner);
}
