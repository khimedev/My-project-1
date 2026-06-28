using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Clear Scream Metadata", story: "[Self] clears variables", category: "Action", id: "f0f753ff605b735ce7bf10eabe9f2bcf")]
public partial class ClearScreamMetadataAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        NpcScreamReceiver screamReceiver = Self.Value.GetComponent<NpcScreamReceiver>();
        screamReceiver.ClearScream();
        return Status.Success;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

