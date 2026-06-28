using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/ScreamEvent")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "ScreamEvent", message: "[Self] screamed", category: "Events", id: "9912e09188e6b258682678d5cdae4164")]
public sealed partial class ScreamEvent : EventChannel<GameObject> { }

