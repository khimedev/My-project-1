using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "CalculateNearbyPointAction", story: "[Self] calculates [Nearbypoint] around [point]", category: "Action", id: "14cb7c4afce1e03fd074338abd040105")]
public partial class CalculateNearbyPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Nearbypoint;
    [SerializeReference] public BlackboardVariable<Vector3> Point;
    [SerializeReference] public BlackboardVariable<float> SearchingRadius;

    private const int MaxAttempts = 30;
    private const float SampleDistance = 2f;

    protected override Status OnStart()
    {
        if (SearchingRadius == null || SearchingRadius.Value <= 0f)
        {
            Nearbypoint.Value = Point.Value;
            return Status.Success;
        }

        for (int i = 0; i < MaxAttempts; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * SearchingRadius.Value;
            Vector3 randomPoint = Point.Value + new Vector3(randomOffset.x, 0f, randomOffset.y);

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, SampleDistance, NavMesh.AllAreas))
            {
                // Comunico al arbol el punto encontrado, ajustado al NavMesh.
                Nearbypoint.Value = hit.position;
                return Status.Success;
            }
        }

        if (NavMesh.SamplePosition(Point.Value, out NavMeshHit fallbackHit, SampleDistance, NavMesh.AllAreas))
        {
            Nearbypoint.Value = fallbackHit.position;
            return Status.Success;
        }

        Debug.LogWarning("CalculateNearbyPointAction could not find a valid NavMesh point near the last known location.");
        return Status.Failure;
    }
    
    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}
