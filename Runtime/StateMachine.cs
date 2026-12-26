using System;
using System.Collections.Generic;
using UnityEngine;

namespace Hamido.StateMachine
{

    public class StateMachine<TType,TMachine> : MonoBehaviour where TType : Enum
    {
#pragma warning disable UAC1016
        [field: SerializeField] public Dictionary<TType, State<TType,TMachine>> Registry { get; private set; }
#pragma warning restore UAC1016


        [field: SerializeField] private TType defaultState;
        private TType state;

        public State<TType,TMachine> State => Registry[state];


        protected void Awake()
        {
            foreach (var state in Registry)
            {
                state.Value.enabled = false;
            }
        }

        protected void Start()
        {
            state = defaultState;
            State.Enter();
        }

        public void Transition(TType target)
        {
            if (EqualityComparer<TType>.Default.Equals(state, target))
                return;

            OnBeforeTransition(state, target);
            State.Exit();
            TType old = state;
            state = target;
            State.Enter();
            OnAfterTransition(old, target);
        }




        public virtual void OnBeforeTransition(TType old, TType current)
        {
        }

        public virtual void OnAfterTransition(TType old, TType current)
        {
        }
        
#if UNITY_EDITOR

        private void OnValidate()
        {
            foreach (var pair in Registry)
            {
                if (EqualityComparer<TType>.Default.Equals(pair.Key, pair.Value.Type))
                    continue;

                var states = pair.Value.gameObject.GetComponents<State<TType,TMachine>>();
                foreach (var state in states)
                {
                    if (EqualityComparer<TType>.Default.Equals(state.Type, pair.Key))
                    {
                        Registry[pair.Key] = state;
                        break;
                    }
                }
            }
        }

#endif
    }
}