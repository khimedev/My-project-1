using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI; // Necesario para validar que el punto esté en el NavMesh
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Calculate Far Point", story: "[Self] calculates far [FleePoint] from [Noise]", category: "Action", id: "e27825ae97cbff031cbf907e85bd5c25")]
public partial class CalculateFarPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<Vector3> FleePoint;
    [SerializeReference] public BlackboardVariable<GameObject> Noise;
    
    // Rango de distancia para buscar el punto alejado
    private float minDistance = 15f; 
    private float maxDistance = 40f;

    protected override Status OnStart()
    {
        // Validación de seguridad
        if (Self.Value == null || Noise.Value == null)
        {
            LogFailure("Self o Noise no están asignados en el Blackboard.");
            return Status.Failure;
        }

        // 1. Obtener las posiciones en el mundo
        Vector3 agentPosition = Self.Value.transform.position;
        Vector3 noisePosition = Noise.Value.transform.position;

        // 2. Calcular dirección de huida (opuesta al ruido)
        Vector3 directionAwayFromNoise = (agentPosition - noisePosition).normalized;

        if (directionAwayFromNoise == Vector3.zero)
        {
            directionAwayFromNoise = UnityEngine.Random.insideUnitSphere;
            directionAwayFromNoise.y = 0;
            directionAwayFromNoise.Normalize();
        }

        // 3. Calcular la posición teórica lejana
        float randomDistance = UnityEngine.Random.Range(minDistance, maxDistance);
        Vector3 targetPosition = agentPosition + directionAwayFromNoise * randomDistance;

        // 4. Encontrar el punto real más cercano dentro del NavMesh
        NavMeshHit hit;
        if (NavMesh.SamplePosition(targetPosition, out hit, maxDistance, NavMesh.AllAreas))
        {
            // Se encontró un punto válido en la dirección opuesta
            FleePoint.Value = hit.position;
            return Status.Success;
        }
        else
        {
            // Plan B: Si la dirección opuesta está fuera del NavMesh, buscamos un punto alternativo aleatorio
            Vector3 randomDirection = UnityEngine.Random.insideUnitSphere * randomDistance;
            randomDirection.y = 0;
            Vector3 alternativeTarget = agentPosition + randomDirection;

            if (NavMesh.SamplePosition(alternativeTarget, out hit, randomDistance, NavMesh.AllAreas))
            {
                FleePoint.Value = hit.position;
                return Status.Success;
            }
        }

        // Si no se encuentra ningún punto transitable en el NavMesh, la acción falla
        return Status.Failure;
    }

    protected override Status OnUpdate()
    {
        // Al devolver Success en el OnStart, el OnUpdate rara vez se ejecutará,
        // pero lo dejamos retornando Success por consistencia del Behavior Tree.
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}