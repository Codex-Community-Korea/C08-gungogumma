using UnityEngine;
namespace RuneSmash {
    public class Core:MonoBehaviour{
        public System.Action onBreak;
        // A mounted jewel may already touch the plaza when it becomes dynamic.
        // Check each solver impulse independently, without adding up resting pressure.
        void OnCollisionStay(Collision collision){
            if(Diorama.level==0)OnCollisionEnter(collision);
        }
        void OnCollisionEnter(Collision collision){
            if(collision.impulse.magnitude>=Balance.Threshold)onBreak?.Invoke();
        }
    }
    public static class Balance{
        public const int Threshold=9, Mana=100, Spear=20, Cut=15, Bomb=30, Upgrade=15;
        public const float Hold=.5f, Tolerance=8, Fuse=3, Pull=.21f;
        public const float Freeze=.50f, Board=62, StoneWidth=1.29f, Course=.95f;
        public const float SplitSpeed=6.55f, WallClearTime=.18f;
        public static float BoreRadius(float power)=>.58f+.24f*Mathf.Clamp01(power);
        public const float DefaultPitch=5.5f, MinPitch=-35, MaxPitch=55, WheelDegrees=2;
    }
}
