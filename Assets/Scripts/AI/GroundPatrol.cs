using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "GroundPatrol", menuName = "ScriptableObjects/States/GroundPatrol")]
public class GroundPatrol : States
{
    public float stopDistance = 1f;
    public override States Run(GameObject owner)
    {
        var agent = owner.GetComponent<NavMeshAgent>();
        if (agent == null) return this;

        var points = owner.GetComponent<PatrolPoints>();
        if (points == null || points.PointA == null || points.PointB == null) return this;

        var nem = owner.GetComponent<PatrolABData>();
        if (nem == null) nem = owner.AddComponent<PatrolABData>();

        Vector3 target = nem.goingToB ? points.PointB.position : points.PointA.position;

        if (!agent.hasPath)
        {
            agent.SetDestination(target);
        }
        if (agent.remainingDistance <= stopDistance && !agent.pathPending)
        {
            nem.goingToB = !nem.goingToB;
            target = nem.goingToB ? points.PointB.position : points.PointA.position;
            agent.SetDestination(target);
        }

        if (action != null && action.Length > 0 && action[0] != null && action[0].Check(owner))
        {
            return nextState != null && nextState.Length > 0 ? nextState[0] : this;
        }

        return this;
    }
    
}
