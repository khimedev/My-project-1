using ScriptableObjects;
using Unity.Behavior;
using UnityEngine;

public class EnemyScreamBroadcaster : MonoBehaviour
{
    [SerializeField] private ScreamEventChannel screamEventChannel;
    private BehaviorGraphAgent behaviorAgent;

    private void Awake()
    {
        behaviorAgent = GetComponent<BehaviorGraphAgent>();
    }

    private void Start()
    {
        if (behaviorAgent == null)
        {
            Debug.LogWarning($"{nameof(EnemyScreamBroadcaster)} on {name} has no BehaviorGraphAgent.", this);
            return;
        }

        if (screamEventChannel == null)
        {
            Debug.LogWarning($"{nameof(EnemyScreamBroadcaster)} on {name} has no scream event channel assigned.", this);
            return;
        }

        if (!behaviorAgent.SetVariableValue("Scream Event Channel", screamEventChannel))
        {
            Debug.LogWarning($"{nameof(EnemyScreamBroadcaster)} could not set blackboard variable 'Scream Event Channel' on {name}.", this);
        }
    }
}
