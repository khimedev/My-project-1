using System;
using Unity.Behavior;
using UnityEngine;
using Modifier = Unity.Behavior.Modifier;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RepeatXTimes", story: "Repeat [X] times", category: "Flow", id: "2414c0f31990f9e7c7231241af19ec4d")]
public partial class RepeatXTimesModifier : Modifier
{
    [SerializeReference] public BlackboardVariable<int> X;

    private int counter = 0;
    protected override Status OnStart()
    {
        counter = 0;
        StartNode(Child);
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        var status = Child.CurrentStatus;
        if (status == Status.Success)
        {
            counter++;
            if (counter < X.Value)
            {
                StartNode(Child);
            }
            else
            {
                counter = 0; //Se han terminado todas las iteraciones, reseteo counter y comunico success.
                return Status.Success;
            }
            
        }

        if (status == Status.Failure)
        {
            counter = 0;
            return Status.Failure;
        }

        return Status.Running;
    }
}

