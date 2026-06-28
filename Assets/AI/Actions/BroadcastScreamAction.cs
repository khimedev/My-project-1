using ScriptableObjects;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Broadcast Scream", story: "[Emitter] broadcast scream on [Channel]", category: "Action", id: "f00bb1a92fbc94777e9580cffea0ed3c")]
public partial class BroadcastScreamAction : Action
{
    [SerializeReference]
    public BlackboardVariable<GameObject> Emitter;

    [SerializeReference]
    public BlackboardVariable<ScreamEventChannel> Channel;

    protected override Status OnStart()
    {
        GameObject emitter = Emitter.Value != null ? Emitter.Value : GameObject;

        if (emitter == null)
        {
            Debug.LogWarning($"{nameof(BroadcastScreamAction)} needs a valid emitter.");
            return Status.Failure;
        }

        if (Channel.Value == null)
        {
            Debug.LogWarning($"{nameof(BroadcastScreamAction)} needs a valid scream event channel.");
            return Status.Failure;
        }

        Channel.Value.Raise(emitter, emitter.transform.position);
        Debug.Log($"{emitter.name} broadcast scream event.", emitter);

        return Status.Success;
    }
}

