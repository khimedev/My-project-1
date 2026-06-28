using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

namespace AI.Actions
{
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "PlayAnimAndWaitAction", story: "[Self] plays animation in param [paramName]", category: "Action/Animation", id: "60c4baf192004ed915822f3b61b7cbd2")]
    public partial class PlayAnimAndWaitAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<string> ParamName;

        private float timer;
        private Animator anim;
        private NavMeshAgent agent;

        protected override Status OnStart()
        {
            timer = 0f;

            if (Self?.Value == null)
            {
                Debug.LogWarning("PlayAnimAndWaitAction needs a valid Self GameObject.");
                return Status.Failure;
            }

            anim = Self.Value.GetComponentInChildren<Animator>();
            agent = Self.Value.GetComponent<NavMeshAgent>();

            if (anim == null)
            {
                Debug.LogWarning($"PlayAnimAndWaitAction could not find an Animator in {Self.Value.name}.");
                return Status.Failure;
            }

            if (string.IsNullOrWhiteSpace(ParamName?.Value))
            {
                Debug.LogWarning("PlayAnimAndWaitAction needs a valid animator trigger parameter.");
                return Status.Failure;
            }

            PauseAgent();
            anim.SetTrigger(ParamName.Value);

            return Status.Running;
        }

        protected override Status OnUpdate()
        {
            if (anim == null)
            {
                ResumeAgent();
                return Status.Failure;
            }

            timer += Time.deltaTime;
            AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(0);

            if (timer >= currentAnimatorStateInfo.length)
            {
                ResumeAgent();
                return Status.Success;
            }

            return Status.Running;
        }

        protected override void OnEnd()
        {
            ResumeAgent();
        }

        private void PauseAgent()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }
        }

        private void ResumeAgent()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }
        }
    }
}
