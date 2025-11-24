//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.AI;

//[CreateAssetMenu(fileName = "ChasePlayer", menuName = "ScriptableObjects/Actions/ChasePlayer")]
//public class ChasePlayer : Action
//{
//    public float repathInterval = 0.1f;
//    public float loseSightDelay = 2.0f;

//    float repathTimer;
//    float lostTimer;
//    bool sawThisFrame;

//    public override States Run(GameObject owner)
//    {
//        var agent = owner.GetComponent<NavMeshAgent>();
//        if (agent == null) return this;
//        var pref = owner.GetComponent<PlayerRef>();
//        if (pref == null || pref.player == null) return this;
//        sawThisFrame = false;

//        if (action != null && action.Length > 0 && action[0] != null && action[0].Check(owner))
//        {
//            sawThisFrame = true;
//            lostTimer = 0f;
//        }
//        else
//        {
//            lostTimer += Time.deltaTime;
//        }

//        repathTimer += Time.deltaTime;
//        if (repathTimer >= repathInterval)
//        {
//            agent.SetDestination(pref.player.transform.position);
//            repathTimer = 0f;
//        }

//        if (!sawThisFrame && loseSightDelay >= loseSightDelay)
//        {
//            return nextState != null && nextState.Length > 0 ? nextState[0] : this;
//        }

//        return this;
//    }
//}
