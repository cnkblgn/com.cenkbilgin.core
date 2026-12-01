using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

namespace Core
{
    [SelectionBase]
    [RequireComponent(typeof(BoxCollider))]
    public sealed class TriggerZone : MonoBehaviour
    {
        public event Action<TriggerContext> OnStateChanged = null;

        [Header("_")]
        [SerializeField] private LayerMask collisionMask = 0;
        [SerializeField] private bool debug = false;
        [SerializeField] private bool onlyOnce = false;
        [Info("Treat multiple colliders as a single trigger! Triggers must not be overlapped!")]
        [SerializeField] private bool mergeColliders = false;

        [Header("_")]
        [SerializeField] private UnityEvent onEnter = null;
        [SerializeField] private UnityEvent onExit = null;

        private BoxCollider[] colliders;
        private HashSet<Collider> colliderSet;
        private bool isVisited = false;

        private void Awake()
        {
            colliders = GetComponents<BoxCollider>();
            colliderSet = new(colliders.Length);

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].isTrigger = true;
                colliders[i].includeLayers = collisionMask;
                colliders[i].excludeLayers = ~collisionMask;
            }

            gameObject.SetLayer(LayerMask.NameToLayer("Trigger"));
        }
        private IEnumerator Start()
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
 
            yield return null;
            yield return null;

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (mergeColliders)
            {
                if (!colliderSet.Add(other))
                {
                    return;
                }

                if (colliderSet.Count > 1)
                {
                    return;
                }
            }

            if (onlyOnce && isVisited)
            {
                return;
            }

            isVisited = true;

            onEnter?.Invoke();
            OnStateChanged?.Invoke(new(TriggerState.ENTERED, other));

            if (debug)
            {
                Debug.Log("TriggerZoneEnter: " + other.gameObject.name, gameObject);
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (mergeColliders)
            {
                if (!colliderSet.Remove(other))
                {
                    return;
                }

                if (colliderSet.Count > 0)
                {
                    return;
                }
            }

            onExit?.Invoke();
            OnStateChanged?.Invoke(new(TriggerState.EXITED, other));

            if (debug)
            {
                Debug.Log("TriggerZoneExit: " + other.gameObject.name, gameObject);
            }
        }

        public bool GetIsVisited() => isVisited;
        public void SetIsVisited(bool value) => isVisited = value;

#if UNITY_EDITOR
        [ContextMenu("Reset Transform (Preserve Colliders)")]
        private void ResetTransform()
        {
            BoxCollider[] boxColliders = GetComponents<BoxCollider>();

            Vector3[] worldPositions = new Vector3[boxColliders.Length];
            Quaternion[] worldRotations = new Quaternion[boxColliders.Length];
            Vector3[] worldSizes = new Vector3[boxColliders.Length];

            for (int i = 0; i < boxColliders.Length; i++)
            {
                BoxCollider collider = boxColliders[i];

                Transform colliderTransform = collider.transform;

                worldPositions[i] = colliderTransform.TransformPoint(collider.center);
                worldRotations[i] = colliderTransform.rotation;
                worldSizes[i] = Vector3.Scale(collider.size, colliderTransform.lossyScale);
            }

            Undo.RecordObjects(new UnityEngine.Object[] { transform }.Concat(boxColliders).ToArray(), "Reset Transform Preserve Colliders");

            transform.SetLocalPositionRotationScale(Vector3.zero, Quaternion.identity, Vector3.one);

            for (int i = 0; i < boxColliders.Length; i++)
            {
                BoxCollider collider = boxColliders[i];

                collider.center = transform.InverseTransformPoint(worldPositions[i]);

                Vector3 scale = transform.lossyScale;

                collider.size = new Vector3(worldSizes[i].x / Mathf.Abs(scale.x), worldSizes[i].y / Mathf.Abs(scale.y), worldSizes[i].z / Mathf.Abs(scale.z) );

                EditorUtility.SetDirty(collider);
            }

            EditorUtility.SetDirty(transform);
        }
        private void OnValidate()
        {
            colliders = GetComponents<BoxCollider>();

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].isTrigger = true;
            }
        }
#endif
    }
}