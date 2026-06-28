using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using UnityEngine.AI;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SelfMovesAroundWaypontsAction", story: "[Self] moves around [Waypoints]", category: "Action", id: "7caa9bf2263e3422ebbc34501644139b")]
 public partial class SelfMovesAroundWaypointsAction : Action
    {
        [SerializeReference] public BlackboardVariable<GameObject> Self;
        [SerializeReference] public BlackboardVariable<List<GameObject>> Waypoints;
        [SerializeReference] public BlackboardVariable<float> Speed = new(3f);
        [SerializeReference] public BlackboardVariable<float> WaypointWaitTime = new(1.0f);
        [SerializeReference] public BlackboardVariable<float> DistanceThreshold = new(0.2f);
        [SerializeReference] public BlackboardVariable<string> AnimatorSpeedParam = new("SpeedMagnitude");
        [SerializeReference] public BlackboardVariable<int> StartingWaypointId;
        [Tooltip("Should patrol restart from the latest point?")]
        [SerializeReference] public BlackboardVariable<bool> PreserveLatestPatrolPoint = new(false);

        private NavMeshAgent m_NavMeshAgent;
        private Animator m_Animator;
        [CreateProperty] private Vector3 m_CurrentTarget;
        [CreateProperty] private float m_OriginalStoppingDistance = -1f;
        [CreateProperty] private float m_OriginalSpeed = -1f;
        [CreateProperty] private float m_WaypointWaitTimer;
        private float m_CurrentSpeed;
        [CreateProperty] private int m_CurrentPatrolPoint = 0;
        [CreateProperty] private int m_PreviousPatrolPoint = 0;
        
        [CreateProperty] private bool m_Waiting;
    
        protected override Status OnStart()
        {
            if (Self.Value == null)
            {
                LogFailure("No agent assigned.");
                return Status.Failure;
            }

            if (Waypoints.Value == null || Waypoints.Value.Count == 0)
            {
                LogFailure("No waypoints to patrol assigned.");
                return Status.Failure;
            }

            Initialize();

            m_Waiting = false;
            m_WaypointWaitTimer = 0.0f;
            m_CurrentPatrolPoint = StartingWaypointId;
            MoveToNextWaypoint();
            return Status.Running;
        }
        protected override Status OnUpdate()
        {
            if (Self.Value == null || Waypoints.Value == null)
            {
                return Status.Failure;
            }

            if (m_Waiting)
            {
                if (m_WaypointWaitTimer > 0.0f)
                {
                    m_WaypointWaitTimer -= Time.deltaTime;
                }
                else
                {
                    m_WaypointWaitTimer = 0f;
                    m_Waiting = false;
                    MoveToNextWaypoint();
                }
            }
            else
            {
                float distance = GetDistanceToWaypoint();
                bool destinationReached = distance <= DistanceThreshold;

                // Check if we've reached the waypoint (ensuring NavMeshAgent has completed path calculation if available)
                if (destinationReached && (m_NavMeshAgent == null || !m_NavMeshAgent.pathPending))
                {
                    m_WaypointWaitTimer = WaypointWaitTime.Value;
                    m_Waiting = true;
                    m_CurrentSpeed = 0;
                    
                    var currentData = Waypoints.Value[m_CurrentPatrolPoint].GetComponent<PointsData>();

                    currentData.IsReserved = false;
                    currentData.ReservedBy = -1;
                    currentData.IsOccupied = true;
                    currentData.OccupiedBy = Self.Value.GetInstanceID();
                    
                    Debug.Log("He llegado");

                    return Status.Running;
                }

            }

            UpdateAnimatorSpeed();

            return Status.Running;
        }


        protected override void OnEnd()
        {
            UpdateAnimatorSpeed(0f);

            if (m_NavMeshAgent != null)
            {
                if (m_NavMeshAgent.isOnNavMesh)
                {
                    m_NavMeshAgent.ResetPath();
                }
                m_NavMeshAgent.speed = m_OriginalSpeed;
                m_NavMeshAgent.stoppingDistance = m_OriginalStoppingDistance;
            }
        }
    
        protected override void OnDeserialize()
        {
            // If using a navigation mesh, we need to reset default value before Initialize.
            m_NavMeshAgent = Self.Value.GetComponentInChildren<NavMeshAgent>();
            if (m_NavMeshAgent != null)
            {
                if (m_OriginalSpeed >= 0f)
                    m_NavMeshAgent.speed = m_OriginalSpeed;
                if (m_OriginalStoppingDistance >= 0f)
                    m_NavMeshAgent.stoppingDistance = m_OriginalStoppingDistance;

                m_NavMeshAgent.Warp(Self.Value.transform.position);
            }

            int patrolPoint = m_CurrentPatrolPoint ;
            Initialize();
            // During deserialization, bypass PreserveLatestPatrolPoint.
            m_CurrentPatrolPoint = patrolPoint;
        }
        private void Initialize()
        {
            m_Animator = Self.Value.GetComponentInChildren<Animator>();
            m_NavMeshAgent = Self.Value.GetComponentInChildren<NavMeshAgent>();
            if (m_NavMeshAgent != null)
            {
                if (m_NavMeshAgent.isOnNavMesh)
                {
                    m_NavMeshAgent.ResetPath();
                }

                m_OriginalSpeed = m_NavMeshAgent.speed;
                m_NavMeshAgent.speed = Speed.Value;
                m_OriginalStoppingDistance = m_NavMeshAgent.stoppingDistance;
                m_NavMeshAgent.stoppingDistance = DistanceThreshold;
            }

            m_CurrentPatrolPoint = PreserveLatestPatrolPoint.Value ? m_CurrentPatrolPoint : StartingWaypointId;

            UpdateAnimatorSpeed(0f);
        }

        private float GetDistanceToWaypoint()
        {
            if (m_NavMeshAgent != null)
            {
                return m_NavMeshAgent.remainingDistance;
            }

            Vector3 targetPosition = m_CurrentTarget;
            Vector3 agentPosition = Self.Value.transform.position;
            agentPosition.y = targetPosition.y; // Ignore y for distance check.
            return Vector3.Distance(agentPosition, targetPosition);
        }

        private void MoveToNextWaypoint()
        {
            // Obtener el waypoint en el que estoy
            GameObject actualWaypoint = this.Waypoints.Value[m_CurrentPatrolPoint];
            // recuperar la información
            PointsData data = actualWaypoint.GetComponent<PointsData>();
            // recoger los waypoints validos
            List<GameObject> validWaypoints = this.GetValidWaypoints(data.GetNextPoints());
            // Seleccionar un Waypoint válido
            GameObject targetWaypoint = this.ChooseTargetWaypoint(validWaypoints);
            // Navegar al waypoint
            this.m_NavMeshAgent.SetDestination(targetWaypoint.transform.position);
            // Desocupar el anterior waypoint
            if(m_PreviousPatrolPoint >= 0)
            {
                PointsData prevData = Waypoints.Value[m_PreviousPatrolPoint].GetComponent<PointsData>();
                prevData.IsOccupied = false;
                prevData.OccupiedBy = -1;
            }
        }

        private GameObject ChooseTargetWaypoint(List<GameObject> validWaypoints)
        {
            GameObject targetWaypoint;
            
            // El criterio es coger el válido con mayor id si es posible
            if (validWaypoints.Count > 0)  // si hay al menos 1
            {
                // asignar waypoint
                targetWaypoint = validWaypoints[
                    UnityEngine.Random.Range(0, validWaypoints.Count)
                ]; 
                AdjustInfo(targetWaypoint);
            }
            else
            {
                if (m_PreviousPatrolPoint >= 0)
                {
                    targetWaypoint = this.Waypoints.Value[m_PreviousPatrolPoint];
                    // conseguir información 
                    AdjustInfo(targetWaypoint);
                }
                else
                {
                    targetWaypoint = this.Waypoints.Value[m_CurrentPatrolPoint];
                }
            }
            return targetWaypoint;
        }

        private void AdjustInfo(GameObject targetWaypoint)
        {
            PointsData targetWaypointData = targetWaypoint.GetComponent<PointsData>();
            int targetWaypointID = targetWaypointData.GetWaypointID();
                
            // ajustar información
            targetWaypointData.IsReserved = true;
            targetWaypointData.ReservedBy = Self.Value.GetInstanceID();
            m_PreviousPatrolPoint = m_CurrentPatrolPoint; 
            m_CurrentPatrolPoint = targetWaypointID;
        }

        private void UpdateAnimatorSpeed(float explicitSpeed = -1f)
        {
            if (m_Animator == null)
                return;

            float speed;

            if (explicitSpeed >= 0f)
            {
                speed = explicitSpeed;
            }
            else if (m_NavMeshAgent != null)
            {
                speed = m_NavMeshAgent.velocity.magnitude;
            }
            else
            {
                speed = m_CurrentSpeed;
            }

            m_Animator.SetFloat(AnimatorSpeedParam.Value, speed);
        }

        private List<GameObject> GetValidWaypoints(List<int> waypointIds)
        {
            List<GameObject> validWaypoints = new List<GameObject>();
            foreach (int waypointID in waypointIds)
            {
                GameObject posibleWaypoint = this.Waypoints.Value[waypointID];
                PointsData posibleWaypointData = posibleWaypoint.GetComponent<PointsData>();

                if (!posibleWaypointData.IsReserved && m_PreviousPatrolPoint != posibleWaypointData.GetWaypointID() && !posibleWaypointData.IsOccupied)
                {
                    validWaypoints.Add(this.Waypoints.Value[waypointID]);
                }
            }
            return validWaypoints;
        }
        
    }


