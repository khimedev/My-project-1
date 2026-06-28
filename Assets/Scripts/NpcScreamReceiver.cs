using ScriptableObjects;
using Unity.Behavior;
using UnityEngine;

public class NpcScreamReceiver : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScreamEventChannel screamChannel;
    [SerializeField] private BehaviorGraphAgent behaviorAgent;

    [Header("Hearing")]
    [SerializeField] private float hearingRadius = 30f;

    [Header("Blackboard Variables")]
    [SerializeField] private string heardScreamVariable = "HeardScream";
    [SerializeField] private string noiseVariable = "Noise";

    private void Awake()
    {
        CacheBehaviorAgent();
    }

    private void OnEnable()
    {
        CacheBehaviorAgent();

        if (screamChannel == null)
        {
            Debug.LogWarning($"{nameof(NpcScreamReceiver)} on {name} has no scream channel assigned.", this);
            return;
        }

        screamChannel.OnScream += OnScream;
    }

    private void OnDisable()
    {
        if (screamChannel != null)
        {
            screamChannel.OnScream -= OnScream;
        }
    }

    private void OnScream(GameObject source, Vector3 position)
    {
        CacheBehaviorAgent();

        if (behaviorAgent == null)
        {
            Debug.LogWarning($"{nameof(NpcScreamReceiver)} on {name} has no BehaviorGraphAgent.", this);
            return;
        }

        if (source == null)
        {
            Debug.LogWarning($"{nameof(NpcScreamReceiver)} received a scream with no source.", this);
            return;
        }

        if (Vector3.Distance(transform.position, position) > hearingRadius)
        {
            return;
        }

        if (!behaviorAgent.SetVariableValue(noiseVariable, source))
        {
            Debug.LogWarning($"{name} received scream from {source.name}, but blackboard variable '{noiseVariable}' was not found or is not a GameObject.", this);
        }

        if (behaviorAgent.SetVariableValue(heardScreamVariable, true))
        {
            Debug.Log($"{name} received scream from {source.name}; blackboard {heardScreamVariable}=true.", this);
        }
        else
        {
            Debug.LogWarning($"{name} received scream from {source.name}, but blackboard variable '{heardScreamVariable}' was not found or is not a bool.", this);
        }
    }

    public void ClearScream()
    {
        if (behaviorAgent == null)
        {
            return;
        }

        behaviorAgent.SetVariableValue(heardScreamVariable, false);
        behaviorAgent.SetVariableValue<GameObject>(noiseVariable, null);
    }

    private void CacheBehaviorAgent()
    {
        if (behaviorAgent == null)
        {
            TryGetComponent(out behaviorAgent);
        }
    }
}
