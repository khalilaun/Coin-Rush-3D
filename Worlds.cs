using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class RushAdventure {
 class Island {
  public Transform root;
  public Vector3 start;
  public bool drift,blink;
  public float phase;
  public Transform trap,signal;
  public int kind;
 }
 List<Island> route=new();
 Dictionary<string,Material> palette=new();
 Transform land,sea;
 readonly List<Transform> flecks=new();
 int checkpoint;
 Vector3 slide;
 float bounce;
 Material ColorMat(string hex){
  if(palette.TryGetValue(hex,out var m))return m;
  m=new Material(hero.sparkle);m.color=C(hex);m.SetFloat("_Smoothness",level==3?.48f:.14f);
  if(hex=="FF6C19"||hex=="70F8FF"||hex=="FFDC4F"){
   m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",C(hex)*.58f);
  }
  return palette[hex]=m;
 }
 Transform Group(Transform parent,string name,Vector3 pos){
  var a=new GameObject(name).transform;a.SetParent(parent,false);a.localPosition=pos;return a;
 }
 Transform Piece(Transform parent,string name,Vector3 pos,Vector3 size,string tint,PrimitiveType type=PrimitiveType.Cube,bool solid=false){
  var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;
  g.transform.localScale=type==PrimitiveType.Cylinder?V(size.x,size.y*.5f,size.z):size;
  var col=g.GetComponent<Collider>();
  if(!solid){col.enabled=false;Destroy(col);}
  g.GetComponent<Renderer>().sharedMaterial=ColorMat(tint);return g.transform;
 }
 Transform Orb(Transform p,Vector3 pos,Vector3 size,string c)=>Piece(p,"Orb",pos,size,c,PrimitiveType.Sphere);
 Transform Disk(Transform p,Vector3 pos,Vector3 size,string c)=>Piece(p,"Disk",pos,size,c,PrimitiveType.Cylinder);
 static readonly int[][] routes={
  new int[0],
  new[]{2,7,6,5,10,15,16,17,12,13,18},
  new[]{2,7,8,9,14,13,12,11,16,21,22},
  new[]{2,7,12,11,10,15,20,21,16,17,18},
  new[]{2,7,6,11,16,17,18,13,8,9,14}
 };
 void Course(){
  var randomState=R.state;R.InitState(534+level);
  foreach(var h in FindObjectsByType<MovingHazard>(FindObjectsSortMode.None))h.gameObject.SetActive(false);
  foreach(var n in new[]{"Ground","WallSouth","WallNorth","WallEast","WallWest","Platform1","Platform2","Platform3","Sunberry Meadow"})GameObject.Find(n).SetActive(false);
  hero.canopy=System.Array.Empty<Renderer>();
  land=Group(null,names[level],Vector3.zero);
  string top=new[]{"","AEE648","7259B4","C6F5FF","5E485B"}[level];
  string baseCol=new[]{"","955237","372754","427FC3","382939"}[level];
  string trim=new[]{"","629730","70F8FF","76D3FE","FF6C19"}[level];
  string water=new[]{"","38C7CF","191941","258DC9","FF5415"}[level];
  string sky=new[]{"","71DFF9","30255C","78CFFF","FF9B6B"}[level];
  cam.backgroundColor=C(sky);cam.nearClipPlane=.08f;
  RenderSettings.fogColor=C(new[]{"","A9F8DA","5542A0","CEEEFF","F48762"}[level]);
  RenderSettings.fogStartDistance=18;RenderSettings.fogEndDistance=65;
  RenderSettings.ambientSkyColor=C(new[]{"","DDFFEB","B3B2FC","F1FCFF","FFD1BD"}[level]);
  GameObject.Find("Directional Light").GetComponent<Light>().intensity=level==2?1.1f:1.55f;
  sea=Piece(land,"Below",V(0,-2.35f,0),V(120,.5f,120),water);
  for(int i=0;i<125;i++){
   var f=Piece(sea.parent,"Ripples",V(R.Range(-25f,25),-2.07f,R.Range(-26f,26)),V(R.Range(.5f,3),.045f,.18f),level==4?"FFCB27":level==2?"473D77":"88F8FF");
   f.localRotation=Quaternion.Euler(0,R.Range(-18,18),0);
  }
  for(int i=0;i<42;i++){
   float a=i*PI/21;float d=R.Range(34f,48f);float x=d*Cos(a),z=d*Sin(a);
   float height=R.Range(8f,25f);
   var mount=Group(land,"Skyline",V(x,-4,z));
   mount.localRotation=Quaternion.Euler(0,i*43,0);
   if(level==1){
    Orb(mount,V(0,0,0),V(15,height,15),i%2==0?"2E9865":"56B754");
    Mushroom(mount,V(0,height*.43f,0),R.Range(1.2f,2.8f));
   } else {
    var p=Piece(mount,"Peak",V(0,height*.5f,0),V(8,height,9),baseCol);
    p.localRotation=Quaternion.Euler(0,0,R.Range(-13f,13f));
    Piece(p,"Crown",V(0,.48f,0),V(1.04f,.07f,1.04f),level==3?"FFFFFF":trim);
    if(level==2)Crystal(mount,V(0,height,0),R.Range(2f,5f));
    if(level==4 && i%3==0)Piece(mount,"Lavafall",V(0,height*.48f,0),V(1.7f,height,10.5f),"FF6C19");
   }
  }
  if(level==2)Piece(land,"Cave roof",V(0,23,0),V(100,1,100),"292044");
  for(int i=0;i<26;i++){
   float a=i*PI/13;float radius=24.6f/Max(Abs(Cos(a)),Abs(Sin(a)));var p=V(radius*Cos(a),-2.3f,radius*Sin(a));
   if(level==1)Mushroom(land,p,R.Range(1.3f,2.9f));
   if(level==2)Crystal(land,p,R.Range(1.6f,3.4f));
   if(level==3)Pine(land,p,R.Range(1.2f,2.6f));
   if(level==4)Orb(land,p,V(6,R.Range(3f,8f),5),"482D3B");
  }
  var coins=FindObjectsByType<CoinCollect>(FindObjectsSortMode.InstanceID);
  for(int i=0;i<=10;i++){
   int cell=routes[level][i];
   float y=i==0?0:level==1?(i>=4&&i<=7?1.85f:.22f):.15f*(i%3);
   if(level==1&&i==8)y=1;
   if(level==2)y=.4f*Min(i%6,6-i%6);
   if(level==4)y=.45f*Min(i%6,6-i%6);
   var start=V((cell%5-2)*6.4f,y,(cell/5-2)*6.4f);
   var pad=Group(land,"Island "+i,start);
   var node=new Island{start=start,root=pad,phase=i*1.71f};
   route.Add(node);
   node.drift=level==1&&(i==2||i==7)||level==4&&i==6;
   node.blink=level==2&&(i==3||i==8)||level==4&&i==8;
   float width=i==0||i==5?5.5f:level==1?5.1f:4.95f;
   Piece(pad,"Landing",V(0,-.19f,0),V(width,.38f,width),node.blink?"54C8FC":top,PrimitiveType.Cube,true);
   Piece(pad,"Border",V(0,-.46f,0),V(width-.07f,.17f,width-.07f),trim);
   Piece(pad,"Cliff",V(0,-1.77f,0),V(width-.36f,2.55f,width-.36f),baseCol);
   for(int j=0;j<4;j++){
    float x=(j%2==0?1:-1)*(width*.5f-.34f),z=(j<2?-1:1)*(width*.5f-.34f);
    if(level==1)Mushroom(pad,V(x,0,z),.18f);
    if(level==2)Crystal(pad,V(x,0,z),.26f);
    if(level==3){Orb(pad,V(x,0,z),V(.66f,.38f,.65f),"FFFFFF");if(j==2&&i%2==0)Pine(pad,V(x,0,z),.38f);}
    if(level==4)Piece(pad,"Hot seam",V(x,.01f,z),V(.48f,.025f,.48f),"FF6C19").localRotation=Quaternion.Euler(0,45,0);
   }
   if(i<10){
    int next=routes[level][i+1];
    var dir=V(next%5-cell%5,0,next/5-cell/5).normalized;
    var arrow=Group(pad,"Trail",dir*1.68f+Vector3.up*.018f);
    arrow.localRotation=Quaternion.LookRotation(dir);
    for(int j=-1;j<=1;j+=2)Piece(arrow,"Chevron",V(.22f*j,0,0),V(.18f,.025f,.72f),level==3?"2672B7":"FFF296").localRotation=Quaternion.Euler(0,-j*45,0);
   }
   if(i>0){
    var token=coins[i-1];token.transform.SetParent(pad,true);token.transform.localPosition=Vector3.up*1.16f+(level==4 && i!=5?Vector3.right*(i%2==0?1.03f:-1.03f):Vector3.zero);
   }
   if(i==5||i==10){
    Piece(pad,"Flagpole",V(-1.75f,1,1.74f),V(.1f,2.1f,.1f),"FFE49D");
    Piece(pad,"Flag",V(-1.22f,1.73f,1.74f),V(1,.56f,.065f),i==5?"19D6AD":"FFB322");
   }
   if(level==1&&(i==3||i==9)){
    node.kind=1;Disk(pad,Vector3.zero,V(2.9f,.19f,2.9f),"F34845");
    for(int j=0;j<7;j++)Disk(pad,V(Cos(j*PI*2/7),.1f,Sin(j*PI*2/7)),V(.34f,.04f,.34f),"FFFBE0");
   }
   if(level==2&&(i==2||i==4||i==7||i==9)){
    node.kind=2;node.trap=Orb(pad,V(0,8,0),Vector3.one*1.65f,"493663");
    node.signal=Disk(pad,V(0,.025f,0),V(2.58f,.045f,2.58f),"FF536B");
   }
   if(level==3&&i!=0&&i!=5&&i!=10){
    node.kind=3;node.trap=Orb(pad,V(-4,.66f,0),Vector3.one*1.34f,"F9FDFF");
    Orb(node.trap,V(.34f,.18f,0),Vector3.one*.37f,"A9DEFF");
    Piece(pad,"Ice track",V(0,.015f,0),V(4.9f,.02f,.68f),"91CEFF");
   }
   if(level==4&&i!=0&&i!=5){
    node.kind=4;node.trap=Group(pad,"Sweeper",V(0,.39f,0));
    Piece(node.trap,"Hot bar",Vector3.zero,V(4.8f,.23f,.25f),"FF6C19");
    Disk(node.trap,Vector3.zero,V(.58f,.58f,.58f),"FFDC4F");
    foreach(int j in new[]{-1,1})Orb(node.trap,V(j*2.26f,0,0),Vector3.one*.48f,"FFDC4F");
   }
  }
  var dust=Group(land,"Drifting "+names[level],Vector3.zero);
  string tint=new[]{"","FFF99A","70F8FF","FFFFFF","FFDC4F"}[level];
  for(int k=0;k<150;k++){
   var mote=Piece(dust,"Mote",V(R.Range(-19f,19f),R.Range(-1f,12f),R.Range(-19f,19f)),Vector3.one*R.Range(.038f,.094f),tint);
   mote.localRotation=R.rotation;
   mote.GetComponent<Renderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   flecks.Add(mote);
  }
  Respawn();R.state=randomState;
 }
 void Mushroom(Transform p,Vector3 at,float size){
  var g=Group(p,"Toadstool",at);g.localScale=Vector3.one*size;
  Disk(g,V(0,1.15f,0),V(.86f,2.3f,.86f),"FFF1C8");
  Orb(g,V(0,2.25f,0),V(3.3f,1.56f,3.3f),"F44A57");
  for(int j=0;j<5;j++)Orb(g,V(Cos(j*1.257f)*1.04f,2.83f,Sin(j*1.257f)*1.04f),V(.53f,.21f,.53f),"FFECD0");
 }
 void Crystal(Transform p,Vector3 at,float size){
  for(int j=-1;j<=1;j++){
   var rock=Piece(p,"Quartz",at+V(j*.84f,1,0)*size,V(.83f,j==0?3.4f:2.52f,.83f)*size,j==0?"70F8FF":"CC82FF");
   rock.localRotation=Quaternion.Euler(5,40,-j*21);
   Piece(rock,"Tip",V(0,.49f,0),V(.68f,.19f,.68f),"DEFDFF").localRotation=Quaternion.Euler(0,0,45);
  }
 }
 void Pine(Transform p,Vector3 at,float size){
  var g=Group(p,"Snow fir",at);g.localScale=Vector3.one*size;
  Disk(g,V(0,1,0),V(.48f,2,.48f),"633E32");
  for(int i=0;i<3;i++){
   float w=2.6f-.55f*i;
   Orb(g,V(0,1.5f+i*.86f,0),V(w,1.86f,w),"147982");
   Orb(g,V(0,1.87f+i*.86f,0),V(w*.96f,1.45f,w*.96f),"F5FCFF");
  }
 }
 void Respawn(){
  motor.enabled=false;player.transform.position=route[checkpoint].start+Vector3.up*1.1f;
  player.transform.rotation=Quaternion.LookRotation(route[checkpoint+1].start-route[checkpoint].start);
  player.ResetFall();motor.enabled=true;slide=Vector3.zero;bounce=0;hitUntil=clock+1.4f;
 }
 void Penalty(float value){
  hitUntil=clock+1.4f;gm.LoseTime(value);
  if(gm.hazardSound)sfx.PlayOneShot(gm.hazardSound);
  Notice("Ouch!    -"+value+" seconds",1.1f);
 }
 void Simulate(){
  var pos=player.transform.position;float dt=Time.deltaTime;
  for(int k=0;k<flecks.Count;k++){
   var m=flecks[k];
   Vector3 v=m.localPosition;
   v.x+=dt*Sin(k+clock)*.56f;
   v.y=Repeat(v.y+1+dt*(level==3?-1.74f:level==4?1.85f:.48f),13)-1;
   m.localPosition=v;
  }
  if(pos.y< -1.22f){
   Penalty(5);Respawn();return;
  }

  for(int i=0;i<route.Count;i++){
   var a=route[i];var p=a.root;Vector3 rel=pos-p.position;
   float r=Max(Abs(rel.x),Abs(rel.z));

   bool stood=r<2.6f&&Abs(rel.y-1)<.18f;
   if(a.drift){
    var last=p.position;
    p.position=a.start+Vector3.right*(.78f*Sin(clock*1.4f+a.phase));
    if(stood)motor.Move(p.position-last+Vector3.down*.005f);
   }
   if(a.blink){
    float f=Repeat(clock+a.phase,4.8f);
    p.gameObject.SetActive(f<3.9f);
    p.localScale=Vector3.one*(f>3.02f&&f<3.9f?.94f+.06f*Sin(clock*32):1);
   }
   if(a.kind==1&&stood&&r<1.37f&&bounce<=0){
    player.SpringJump();bounce=.8f;Notice("Spring cap!  Move toward the next island",1.2f);
   }
   bool hit=false;
   if(a.kind==2){
    float f=Repeat(clock+a.phase,3.8f);
    a.signal.gameObject.SetActive(f<1.5f);
    a.signal.localScale=V(2.6f,.024f,2.6f)*(1+.08f*Sin(clock*20));
    float y=f<1?8:f<1.52f?Lerp(8,.73f,(f-1)/.52f):.73f;
    a.trap.gameObject.SetActive(f<2.1f);
    a.trap.localPosition=V(0,y,0);
    hit=f<2.1f&&(rel-a.trap.localPosition).sqrMagnitude<1.6f;
   }
   if(a.kind==3){
    float x=Sin(clock*1.65f+a.phase)*3.57f;
    a.trap.localPosition=V(x,.66f,0);a.trap.localRotation=Quaternion.Euler(0,0,-x*88);
    hit=(rel-a.trap.localPosition).sqrMagnitude<1.38f;
   }
   if(a.kind==4){
    a.trap.localRotation=Quaternion.Euler(0,clock*(70+4*i)+i*70,0);
    var q=a.trap.InverseTransformPoint(pos);
    hit=Abs(q.z)<.53f&&Abs(q.x)<2.72f&&q.y<1.07f&&q.y>-.8f;
   }
   if(hit&&clock>hitUntil)Penalty(4);
  }
  if(level==3){
   var k=UnityEngine.InputSystem.Keyboard.current;
   if(k!=null){
    Vector3 dir=(player.transform.forward*((k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0))+player.transform.right*((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0))).normalized;
    slide=Vector3.Lerp(slide,dir*2.2f,1-Exp(-dt*3));
    if(slide.sqrMagnitude>.001f)motor.Move(slide*dt+Vector3.down*.002f);
   }
  }
  if(bounce>0)bounce-=dt;
 }
}
