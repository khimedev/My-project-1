using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/TargetSpotted")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "TargetSpotted", message: "[Self] has spotted [Target]", category: "Events", id: "36ea679f678671153562583bead16672")]
public sealed partial class TargetSpotted : EventChannel<GameObject, GameObject> { }

