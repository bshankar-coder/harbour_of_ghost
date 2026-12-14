using UnityEngine;

namespace Harbour {
    public class ThirdPersonAgent : MonoBehaviour {
        public HarbourGame game;
        public CharacterController body;
        public Transform visual;
        public Camera view;
        public Light torch;
        public float yaw, pitch = 17;
        float vertical, stride, attackUntil;
        Transform leftArm, rightArm, leftLeg, rightLeg;
        public void Configure(HarbourGame g, Transform model, Camera camera) {
            game=g; visual=model; view=camera;
            body=gameObject.AddComponent<CharacterController>();
            body.height=1.8f; body.radius=.3f; body.center=new Vector3(0,.9f,0); body.stepOffset=.28f;
            leftArm=model.Find("LeftArm"); rightArm=model.Find("RightArm");
            leftLeg=model.Find("LeftLeg"); rightLeg=model.Find("RightLeg");
            var lamp = new GameObject("Investigator flashlight"); lamp.transform.SetParent(view.transform, false);
            torch=lamp.AddComponent<Light>(); torch.type=LightType.Spot; torch.range=24;
            torch.spotAngle=52; torch.intensity=3.2f; torch.color=new Color(.8f,.89f,1); torch.shadows=LightShadows.Soft;
        }
        void Update() {
            if (game.mode != HarbourGame.Mode.Play) return;
            yaw += Input.GetAxis("Mouse X") * 2.5f;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y")*1.7f, -18, 65);
            Vector3 axes=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
            axes=Vector3.ClampMagnitude(axes,1);
            Vector3 direction=Quaternion.Euler(0,yaw,0)*axes;
            float speed=Input.GetKey(KeyCode.LeftShift)?5.7f:3.4f;
            if (direction.sqrMagnitude>.01f) {
                visual.rotation=Quaternion.Slerp(visual.rotation,Quaternion.LookRotation(direction),Time.deltaTime*12);
                stride+=Time.deltaTime*speed*2.7f;
            } else stride=Mathf.Lerp(stride,0,Time.deltaTime*10);
            float swing=direction.sqrMagnitude>.01f?Mathf.Sin(stride)*28:0;
            if(leftLeg) leftLeg.localRotation=Quaternion.Euler(swing,0,0);
            if(rightLeg) rightLeg.localRotation=Quaternion.Euler(-swing,0,0);
            if(leftArm) leftArm.localRotation=Quaternion.Euler(-swing*.65f,0,0);
            if(rightArm) rightArm.localRotation=Quaternion.Euler(Time.time<attackUntil?-100:swing*.65f,0,0);
            if(body.isGrounded && vertical<0) vertical=-2;
            vertical+=Physics.gravity.y*Time.deltaTime;
            body.Move((direction*speed+Vector3.up*vertical)*Time.deltaTime);
            if(transform.position.y < -5) Teleport(new Vector3(0,.2f,-19));
            if(Input.GetKeyDown(KeyCode.F)) torch.enabled=!torch.enabled;
            if(Input.GetMouseButtonDown(0) && Time.time>attackUntil) {
                attackUntil=Time.time+.55f;
                game.Strike();
            }
        }
        void LateUpdate() {
            if(game.mode==HarbourGame.Mode.Title) return;
            Quaternion rotation=Quaternion.Euler(pitch,yaw,0);
            Vector3 target=transform.position+Vector3.up*1.55f;
            Vector3 direction=rotation*new Vector3(.5f,.15f,-4.3f);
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
        public void Setup(HarbourGame g, Transform model) { game=g; visual=model; home=transform.position; }
        void Update() {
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
                transform.position=Vector3.MoveTowards(transform.position,home,Time.deltaTime);
                return;
            }
            if(d>.1f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(offset),Time.deltaTime*6);
            if(d>1.75f) transform.position+=offset.normalized*Time.deltaTime*1.65f;
            else if(Time.time>=nextAttack) { winding=true; hitAt=Time.time+.85f; }
        }
    }
}
