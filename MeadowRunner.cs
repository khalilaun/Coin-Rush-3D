using UnityEngine;
using UnityEngine.InputSystem;

public class MeadowRunner : MonoBehaviour {
    public Transform body, tail, earL, earR, armL, armR, footL, footR, view;
    public GameObject model;
    public Transform[] enemies;
    float phase, stride, distance=5.75f;
    CharacterController motor;
    bool first;
    int score;
    public Material sparkle;
    public Transform sails;
    Renderer[] foliage;
    void OnDisable(){if(foliage!=null)foreach(var item in foliage)if(item)item.forceRenderingOff=false;}
    public Renderer[] canopy;
    void Start(){ motor=GetComponent<CharacterController>(); foliage=canopy; }
    void LateUpdate(){
        if(GameManager.Instance && GameManager.Instance.coinsCollected>score){
            score=GameManager.Instance.coinsCollected;
            StartCoroutine(Burst(transform.position+Vector3.up*.25f));
        }
        float dt=Time.deltaTime,t=Time.time;
        if(Keyboard.current!=null && Keyboard.current.vKey.wasPressedThisFrame) first=!first;
        Vector3 v=Vector3.ProjectOnPlane(motor.velocity,Vector3.up);
        stride=Mathf.MoveTowards(stride,Mathf.Clamp01(v.magnitude/5),dt*7);
        phase+=dt*stride*13;
        float swing=Mathf.Sin(phase)*stride, air=motor.isGrounded?0:1;
        if(v.sqrMagnitude>.1f) model.transform.rotation=Quaternion.Slerp(model.transform.rotation,Quaternion.LookRotation(v),1-Mathf.Exp(-16*dt));
        body.localPosition=Vector3.up*(.014f*Mathf.Sin(3*t)+Mathf.Abs(swing)*.09f+air*.05f);
        body.localRotation=Quaternion.Euler(stride*9,0,-swing*4);
        tail.localRotation=Quaternion.Euler(-20+9*Mathf.Sin(t*4)+stride*18,14*Mathf.Sin(t*3),0);
        armL.localRotation=Quaternion.Euler(swing*52,0,-18-air*56);
        armR.localRotation=Quaternion.Euler(-swing*52,0,18+air*56);
        footL.localRotation=Quaternion.Euler(-swing*54+air*38,0,0);
        footR.localRotation=Quaternion.Euler(swing*54-air*38,0,0);
        earL.localRotation=Quaternion.Euler(0,0,25+4*Mathf.Sin(t*4));
        earR.localRotation=Quaternion.Euler(0,0,-25-4*Mathf.Sin(t*4));
        foreach(var e in enemies) if(e) e.localPosition=Vector3.up*.055f*Mathf.Sin(6*t+e.position.z);
        if(sails)sails.Rotate(0,0,dt*19); if(first){view.localPosition=Vector3.up*.7f;model.SetActive(false);CullNear();return;}
        float pitch=Cursor.lockState!=CursorLockMode.Locked?Mathf.DeltaAngle(0,view.localEulerAngles.x):Mathf.Clamp(Mathf.DeltaAngle(0,view.localEulerAngles.x)+16,-10,60);
        view.localRotation=Quaternion.Euler(pitch,0,0);
        Vector3 focus=transform.position+Vector3.up*.56f;
        float offset=1.12f;
        foreach(var side in Physics.SphereCastAll(focus,.18f,transform.right,offset,~0,QueryTriggerInteraction.Ignore))
            if(side.collider!=motor&&!side.collider.name.StartsWith("Wall"))offset=Mathf.Min(offset,Mathf.Max(0,side.distance-.1f));
        Vector3 target=focus+transform.right*offset;
        float d=5.75f;
        foreach(var hit in Physics.SphereCastAll(target,.18f,-view.forward,d,~0,QueryTriggerInteraction.Ignore)){
            if(hit.collider==motor || hit.collider.name.StartsWith("Wall"))continue;
            d=Mathf.Min(d,Mathf.Max(.25f,hit.distance-.08f));
        }
        distance=d<distance?d:Mathf.MoveTowards(distance,d,dt*10);
        view.position=target-view.forward*distance;
        model.SetActive(distance>1.1f);CullNear();
    }
    void CullNear(){
        if(foliage==null)return;
        Vector3 mid=(view.position+transform.position)*.5f;
        foreach(var leaf in foliage){
            if(!leaf)continue;
            var bounds=leaf.bounds;
            leaf.forceRenderingOff=bounds.SqrDistance(view.position)<.45f || bounds.SqrDistance(mid)<.14f;
        }
    }
    System.Collections.IEnumerator Burst(Vector3 pos){
        Transform[] stars=new Transform[12];
        for(int i=0;i<12;i++){
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.GetComponent<Collider>().enabled=false;
            g.GetComponent<Renderer>().sharedMaterial=sparkle;
            stars[i]=g.transform;
        }
        for(float f=0;f<1;f+=Time.unscaledDeltaTime*1.8f){
            for(int i=0;i<12;i++){
                float a=i*2.4f;
                stars[i].position=pos+new Vector3(Mathf.Sin(a)*f*1.25f, f*(3+i%3*.62f)-2.4f*f*f,Mathf.Cos(a)*f*1.25f);
                stars[i].localScale=new Vector3(.095f,.21f,.095f)*(1-f);
                stars[i].rotation=Quaternion.Euler(20,40,a*50+f*270);
            }
            yield return null;
        }
        foreach(var star in stars)Destroy(star.gameObject);
    }
}
