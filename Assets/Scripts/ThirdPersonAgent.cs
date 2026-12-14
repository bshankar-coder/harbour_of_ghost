using UnityEngine;

namespace Harbour {
    public class ThirdPersonAgent : MonoBehaviour {
        public HarbourGame game;
        public CharacterController body;
        public Transform visual;
        public Camera view;
        public Light torch;
        public float yaw, pitch = 17;
        float vertical, attackUntil;
        HarbourActor actor;
        public void Configure(HarbourGame g, Transform model, Camera camera) {
            game=g; visual=model; view=camera;
            body=gameObject.AddComponent<CharacterController>();
            body.height=1.8f; body.radius=.3f; body.center=new Vector3(0,.9f,0); body.stepOffset=.28f;
            actor=model.GetComponent<HarbourActor>();
            var lamp = new GameObject("Investigator flashlight"); lamp.transform.SetParent(view.transform, false);
            torch=lamp.AddComponent<Light>(); torch.type=LightType.Spot; torch.range=24;
            torch.spotAngle=52; torch.intensity=3.2f; torch.color=new Color(.8f,.89f,1); torch.shadows=LightShadows.Soft;
        }
        void Update() {
            if (game.mode != HarbourGame.Mode.Play) { actor.Move(0); return; }
            yaw += Input.GetAxis("Mouse X") * 2.5f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y")*1.7f, -18, 65);
            Vector3 axes=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
            axes=Vector3.ClampMagnitude(axes,1);
            Vector3 direction=Quaternion.Euler(0,yaw,0)*axes;
            float speed=Input.GetKey(KeyCode.LeftShift)?5.7f:3.4f;
            if (direction.sqrMagnitude>.01f) {
                visual.rotation=Quaternion.Slerp(visual.rotation,Quaternion.LookRotation(direction),Time.deltaTime*12);
            }
            if(body.isGrounded && vertical<0) vertical=-2;
            vertical+=Physics.gravity.y*Time.deltaTime;
            body.Move((direction*speed+Vector3.up*vertical)*Time.deltaTime);
            actor.Move(new Vector2(body.velocity.x,body.velocity.z).magnitude);
            if(transform.position.y < -5) Teleport(new Vector3(0,.2f,-19));
            if(Input.GetKeyDown(KeyCode.F)) torch.enabled=!torch.enabled;
            if(Input.GetMouseButtonDown(0) && Time.time>attackUntil) {
                attackUntil=Time.time+.55f;
                actor.Strike();
                game.Strike();
            }
        }
        void LateUpdate() {
            if(game.mode==HarbourGame.Mode.Title) return;
            Quaternion rotation=Quaternion.Euler(pitch,yaw,0);
            Vector3 target=transform.position+Vector3.up*1.55f;
            Vector3 direction=rotation*new Vector3(.45f,.1f,-2.25f);
            bool conversation=game.mode==HarbourGame.Mode.Dialogue && game.conversationTarget;
            if(conversation) {
                var npc=game.conversationTarget;
                var animator=npc.GetComponentInChildren<Animator>();
                var head=animator && animator.isHuman?animator.GetBoneTransform(HumanBodyBones.Head):null;
                target=head?head.position:npc.position+Vector3.up*1.6f;
                Vector3 towardPlayer=Vector3.ProjectOnPlane(transform.position-npc.position,Vector3.up).normalized;
                if(towardPlayer.sqrMagnitude<.01f) towardPlayer=-npc.forward;
                Vector3 side=Vector3.Cross(Vector3.up,towardPlayer);
                direction=towardPlayer*1.65f+side*.55f+Vector3.up*.1f;
                // Frame the face above the conversation panel.
                rotation=Quaternion.LookRotation(-direction-Vector3.up*.35f);
            }
            view.fieldOfView=conversation?45:60;
            torch.intensity=conversation?.55f:3.2f;
            float distance=direction.magnitude;
            RaycastHit hit;
            if(Physics.SphereCast(target,.22f,direction.normalized,out hit,distance,~(1<<2),QueryTriggerInteraction.Ignore))
                distance=Mathf.Max(.35f,hit.distance-.12f);
            view.transform.position=target+direction.normalized*distance;
            view.transform.rotation=rotation;
        }
        public void Teleport(Vector3 p) { body.enabled=false; transform.position=p; body.enabled=true; vertical=0; }
    }

    public class Enforcer : MonoBehaviour {
        public HarbourGame game;
        public Transform visual;
        public bool winding;
        float nextAttack, hitAt;
        Vector3 home;
        HarbourActor actor;
        public void Setup(HarbourGame g, Transform model) { game=g; visual=model; home=transform.position; actor=model.GetComponent<HarbourActor>(); }
        void Update() {
            if(actor) actor.Move(0);
            if(game.mode!=HarbourGame.Mode.Play || game.state.guardResolved) { winding=false; return; }
            Vector3 offset=game.player.transform.position-transform.position; offset.y=0;
            float d=offset.magnitude;
            bool active=game.state.gateOpen && game.player.transform.position.z>11 && d<8;
            if(winding) {
                visual.localRotation=Quaternion.Euler(-12,0,0);
                if(Time.time>=hitAt) {
                    if(d<2.3f) game.Damage(20);
                    winding=false; nextAttack=Time.time+1.65f; visual.localRotation=Quaternion.identity;
                }
                return;
            }
            visual.localRotation=Quaternion.identity;
            if(!active) {
                if(actor) actor.Move(Vector3.Distance(transform.position,home)>.05f?1:0);
                transform.position=Vector3.MoveTowards(transform.position,home,Time.deltaTime);
                return;
            }
            if(d>.1f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(offset),Time.deltaTime*6);
            if(d>1.75f) { transform.position+=offset.normalized*Time.deltaTime*1.65f; if(actor) actor.Move(1.65f); }
            else if(Time.time>=nextAttack) { winding=true; hitAt=Time.time+.85f; if(actor) actor.Strike(); }
        }
    }
}
