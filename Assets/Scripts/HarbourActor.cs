using UnityEngine;

namespace Harbour {
    // Locomotion uses retargeted authored clips; a short additive pose supplies the prototype strike.
    public class HarbourActor : MonoBehaviour {
        public Animator animator;
        public float speed;
        public bool faceVisitor;
        float strikeAt=-10;
        Transform upperArm,forearm,hand,spine;
        HarbourGame game;
        void Awake() {
            animator=GetComponentInChildren<Animator>();
            game=FindAnyObjectByType<HarbourGame>();
            if(animator && animator.isHuman) {
                upperArm=animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
                forearm=animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
                hand=animator.GetBoneTransform(HumanBodyBones.RightHand);
                spine=animator.GetBoneTransform(HumanBodyBones.Chest);
            }
        }
        public void Move(float metresPerSecond) { speed=metresPerSecond; }
        public void Strike() { strikeAt=Time.time; }
        void Update() {
            if(!animator) return;
            if(faceVisitor && game && game.player) {
                Vector3 direction=game.player.transform.position-transform.position; direction.y=0;
                if(direction.sqrMagnitude>.16f && direction.sqrMagnitude<36)
                    transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(direction),Time.deltaTime*3);
            }
            bool paused=game && game.mode!=HarbourGame.Mode.Play && game.mode!=HarbourGame.Mode.Title;
            animator.speed=paused?0:1;
            animator.SetFloat("Speed",speed,.12f,Time.deltaTime);
        }
        void LateUpdate() {
            if(!upperArm || (game && game.mode!=HarbourGame.Mode.Play)) return;
            float t=(Time.time-strikeAt)/.55f;
            if(t<0 || t>1) return;
            float weight=Mathf.Sin(t*Mathf.PI);
            if(spine) spine.localRotation*=Quaternion.Euler(0,-18*weight,0);
            // Align the actual bone segments rather than assuming a source rig's local bone axis.
            if(forearm) {
                Vector3 aim=(transform.forward+Vector3.up*.12f).normalized;
                Quaternion target=Quaternion.FromToRotation(forearm.position-upperArm.position,aim)*upperArm.rotation;
                upperArm.rotation=Quaternion.Slerp(upperArm.rotation,target,weight);
            }
            if(forearm && hand) {
                Quaternion target=Quaternion.FromToRotation(hand.position-forearm.position,transform.forward)*forearm.rotation;
                forearm.rotation=Quaternion.Slerp(forearm.rotation,target,weight);
            }
        }
    }
}
