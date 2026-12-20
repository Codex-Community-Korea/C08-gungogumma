using UnityEngine;
namespace RuneSmash {
    public class Core:MonoBehaviour{
        public System.Action onBreak;
        void OnCollisionEnter(Collision collision){
            if(collision.impulse.magnitude>=Balance.Threshold)onBreak?.Invoke();
        }
    }
    public static class Balance{
        public const int Threshold=9, Mana=100, Spear=20, Cut=15, Bomb=30, Upgrade=15;
        public const float Hold=.5f, Tolerance=8, Fuse=3, Pull=.21f;
        public const float Freeze=.20f, SlashSpeed=3.6f, Board=44, BrickWidth=1.04f, Course=.78f;
    }
}
