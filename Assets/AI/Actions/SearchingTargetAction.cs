using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SearchingTargetAction", story: "[Self] is searching for [Target]", category: "Action", id: "8f11740c4f182651b918f56aabdd7f34")]
public partial class SearchingTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<SensorSystem> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<Vector3> LastKnownLocation;
    

    protected override Status OnUpdate()
    {
        GameObject possibleTarget = Self.Value.SearchingTarget();
        
        //Si no tengo ningún objetivo e identifico algo nuevo...
        if (Target.Value == null && possibleTarget != null)
        {
            //Pongo en la variable "Target" del blackboard que este es mi objetivo.
            Target.SetValueWithoutNotify(possibleTarget);
            Target.ObjectValue = possibleTarget;
            Target.Value = possibleTarget;

            return Status.Success;
        }

        if(possibleTarget == null)//Si no identifico nada con el SensorSystem
        {
            if (Target.Value != null) //Tenía un objetivo.
            {
                //Comunico al árbol la última posición conocida del objetivo.
                LastKnownLocation.Value = Target.Value.transform.position;
                Target.Value = null;
                return Status.Failure;
            }
        }

        return Status.Running;
    }
}

