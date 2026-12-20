using UnityEngine;
namespace RuneSmash {
    public sealed class BellContact : MonoBehaviour {
        internal System.Action<Rigidbody> onStrike;
        void OnCollisionEnter(Collision collision){onStrike?.Invoke(collision.rigidbody);}
    }
}
