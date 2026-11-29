using System;
using System.Collections;
using System.Collections.Generic;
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
        [SerializeField] private bool debugMode = false;
        [SerializeField] private bool onlyOnce = false;

        [Header("_")]
        [SerializeField] private UnityEvent onEnter = null;
        [SerializeField] private UnityEvent onExit = null;

        private BoxCollider[] colliders;
        private bool isVisited = false;

        private void Awake()
        {
            colliders = GetComponents<BoxCollider>();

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
            if (onlyOnce)
            {
                if (isVisited)
                {
                    return;
                }
            }

            isVisited = true;

            onEnter?.Invoke();
            OnStateChanged?.Invoke(new(TriggerState.ENTERED, other));

            if (debugMode)
            {
                Debug.Log("TriggerZoneEnter: " + other.gameObject.name, gameObject);
            }
        }
        private void OnTriggerExit(Collider other)
        {
            onExit?.Invoke();
            OnStateChanged?.Invoke(new(TriggerState.EXITED, other));

            if (debugMode)
            {
                Debug.Log("TriggerZoneExit: " + other.gameObject.name, gameObject);
            }
        }

        public bool GetIsVisited() => isVisited;
        public void SetIsVisited(bool value) => isVisited = value;

#if UNITY_EDITOR
        private void OnValidate()
        {
            colliders = GetComponents<BoxCollider>();

            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].isTrigger = true;
            }
        }
        public IReadOnlyList<BoxCollider> GetColliders() => colliders;
#endif
    }
}