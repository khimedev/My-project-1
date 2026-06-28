using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Check Distance Action", story: "[Self] checks [Target] distance", category: "Action", id: "a944b2d2dff74252047c1044a67dcd31")]
public partial class CheckDistanceAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Distance = new(10f);

    private float debugTimer;

    protected override Status OnStart()
    {
        Debug.Log($"{nameof(CheckDistanceAction)} started.", Self?.Value);

        if (Self.Value == null)
        {
            LogFailure("Check distance needs a Self GameObject.");
            return Status.Failure;
        }

        if (Target.Value == null)
        {
            LogFailure("Check distance needs a Target GameObject.");
            return Status.Failure;
        }

        debugTimer = 0f;

        return CheckStatus();
    }

    protected override Status OnUpdate()
    {
        if (Self.Value == null || Target.Value == null)
        {
            return Status.Failure;
        }

        return CheckStatus();
    }

    protected override void OnEnd()
    {
    }

    private Status CheckStatus()
    {
        float currentDistance = GetDistance();
        bool isNear = currentDistance <= Mathf.Max(0f, Distance.Value);

        debugTimer -= Time.deltaTime;
        if (debugTimer <= 0f || isNear)
        {
            Debug.Log(
                $"{nameof(CheckDistanceAction)} {Self.Value.name}->{Target.Value.name}: distance={currentDistance:0.00}, threshold={Distance.Value:0.00}, near={isNear}",
                Self.Value);
            debugTimer = 0.5f;
        }

        return isNear ? Status.Success : Status.Failure;
    }

    private float GetDistance()
    {
        Vector3 selfPosition = Self.Value.transform.position;
        Vector3 targetPosition = Target.Value.transform.position;
        targetPosition.y = selfPosition.y;
        return Vector3.Distance(selfPosition, targetPosition);
    }
}

