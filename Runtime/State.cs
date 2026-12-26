using System;
using UnityEngine;

namespace Hamido.StateMachine
{
    public abstract class State<TType, TMachine> : MonoBehaviour where TType : Enum
    {

        [field: SerializeField] public TMachine Machine { get; private set; }
        public abstract TType Type { get; }

        public void Enter()
        {
            enabled = true;
            OnEnter();
        }

        public void Exit()
        {
            enabled = false;
            OnExit();
        }

        private void Reset()
        {
            Machine = GetComponent<TMachine>();
        }

        public abstract void OnEnter();
        public abstract void OnExit();
    }
}