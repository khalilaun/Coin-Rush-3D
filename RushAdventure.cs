using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;

// One scene supplies the original controller, art and collectible prefabs.
public partial class RushAdventure : MonoBehaviour {
 public static RushAdventure Current;
 public static int queued=-1;
 #if UNITY_EDITOR
 public static bool testing;
 #else
 static bool testing=>false;
 #endif
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
 static void ResetRun(){ queued=-1;Current=null;
 #if UNITY_EDITOR
 testing=false;
 #endif
  }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Setup(){
  SceneManager.sceneLoaded-=Loaded;
  SceneManager.sceneLoaded+=Loaded;
  Loaded(SceneManager.GetActiveScene(),LoadSceneMode.Single);
 }
 static void Loaded(Scene s,LoadSceneMode mode){
  if(s.name!="SampleScene"||Current)return;
  var manager=FindFirstObjectByType<GameManager>();
  if(manager)manager.gameObject.AddComponent<RushAdventure>();
 }
 public readonly string[] names={"Sunberry Meadow","Mushroom Forest","Crystal Caverns","Frozen Peaks","Volcano Valley"};
 readonly string[] tips={"Dodge the berries and climb the grass steps.","Bounce on spots. Ride the moving caps.","Watch the warning rings. Blue bridges blink.","Slide on ice and jump the rolling snowballs.","Jump the sweepers. Stay above the lava!"};
 readonly string[] colors={"A4ED56","FF886E","BCA2FF","6EE6FF","FF9651"};
 readonly string[] outfits={"16868C","E44158","7047BD","316AD3","F79323"};
 public int level,unlocked,stars;
 public string state;
 GameManager gm;
 PlayerMovement player;
 MeadowRunner hero;
 CharacterController motor;
 Camera cam;
 Transform panda;
 AudioSource music,sfx;
 int coat,oldScore;
 float clock,hitUntil,lastBeep;
 bool sound,tunes,changing,hadLock;
 int Best(int i)=>testing?0:PlayerPrefs.GetInt("Pip.Star."+i);
 void Save(string key,int val){if(!testing){PlayerPrefs.SetInt("Pip."+key,val);PlayerPrefs.Save();}}
 void Awake(){
  Current=this;
  gm=GetComponent<GameManager>();hero=FindFirstObjectByType<MeadowRunner>();player=hero.GetComponent<PlayerMovement>();
  motor=hero.GetComponent<CharacterController>();cam=Camera.main;panda=hero.model.transform;
  gm.enabled=false;player.enabled=false;hero.enabled=false;
  var original=FindFirstObjectByType<GameUI>();
  if(original) original.gameObject.SetActive(false);
  unlocked=testing?0:Clamp(PlayerPrefs.GetInt("Pip.Level"),0,4);
  coat=Clamp(PlayerPrefs.GetInt("Pip.Coat"),0,4);
  sound=PlayerPrefs.GetInt("Pip.Sound",1)==1;tunes=PlayerPrefs.GetInt("Pip.Music",1)==1;
  level=Max(0,queued);sfx=GetComponent<AudioSource>();if(!sfx)sfx=gameObject.AddComponent<AudioSource>();
  sfx.mute=!sound;
  music=gameObject.AddComponent<AudioSource>();music.volume=.065f;music.loop=true;music.clip=Theme();music.mute=!tunes;music.Play();
  Paint();InitUI();
  if(queued<0) {Menu();} else Begin();
 }
 void Start(){if(state!="run"){Time.timeScale=0;Free();}}
 void Free(){Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Paint(){
  foreach(var a in hero.body.GetComponentsInChildren<Renderer>())
   if(a.name=="Jacket"||a.name=="Sleeve")a.material.color=C(outfits[coat]);
 }
 void Menu(){
  Time.timeScale=0;Free();state="menu";
  foreach(var a in FindObjectsByType<MovingHazard>(FindObjectsSortMode.None))a.gameObject.SetActive(false);
  panda.localRotation=Quaternion.Euler(0,195,0);
  cam.fieldOfView=46;
  Home();
 }
 public void Go(int i){
  if(changing)return;changing=true;queued=i;
  StartCoroutine(Travel());
 }
 IEnumerator Travel(){
  var curtain=Panel("Curtain",0,0,2300,1800,"12203C",false);
  curtain.raycastTarget=true;
  for(float f=0;f<1;f+=Time.unscaledDeltaTime*4){curtain.color=new Color(.04f,.09f,.18f,f);yield return null;}
  curtain.color=C("101A32");yield return null;
  Time.timeScale=1;SceneManager.LoadScene("SampleScene");
 }
 void Begin(){
  state="run";Time.timeScale=1;
  if(level>0)Course();
  else {foreach(var h in FindObjectsByType<MovingHazard>(FindObjectsSortMode.None)){h.moveSpeed*=.72f;h.timePenalty=5;}}
  gm.enabled=true;gm.timeRemaining=level==0?120:135;gm.totalCoins=10;
  player.enabled=true;hero.enabled=true;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;
  Hud();Notice(tips[level],4);
 }
 public void Pause(){
  if(state!="run"||changing)return;hadLock=false;state="pause";gm.enabled=false;player.enabled=false;hero.enabled=false;Time.timeScale=0;Free();PausePanel();
 }
 public void Resume(){
  state="run";gm.enabled=true;player.enabled=true;hero.enabled=true;Time.timeScale=1;
  Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;Hud();
 }
 void Update(){
  if(changing)return;
  var k=Keyboard.current;
  if(state=="run"){
   if(gm.gameOver){Finish();return;}
   if(Cursor.lockState==CursorLockMode.Locked)hadLock=true;
   if((k!=null&&(k.escapeKey.wasPressedThisFrame||k.pKey.wasPressedThisFrame))||
      (hadLock&&Cursor.lockState!=CursorLockMode.Locked&&Application.isFocused)){Pause();return;}
   clock+=Time.deltaTime;
   if(level>0)Simulate();
   if(oldScore!=gm.coinsCollected){
    oldScore=gm.coinsCollected;lastBeep=clock;
    if(oldScore==5){checkpoint=level==0?0:5;Notice(level>0?"Checkpoint saved  •  5 coins":"Halfway there!  •  5 coins",2);}
   }
   counter.text=gm.coinsCollected+"  /  10";
   counter.transform.localScale=Vector3.one*(1+.14f*Max(0,1-(clock-lastBeep)*4));
   int t=CeilToInt(gm.timeRemaining);timer.text=(t/60)+":"+(t%60).ToString("00");
   timer.color=t<=20?C("FF917C"):Color.white;
   if(hint && clock>hideAt){hint.gameObject.SetActive(false);var tip=screen.Find("Tip");if(tip)tip.gameObject.SetActive(false);}
  }else if(k!=null){
   if(state=="pause"&&k.escapeKey.wasPressedThisFrame)Resume();
   else if(state=="menu"&&k.enterKey.wasPressedThisFrame)Go(unlocked);
   else if(state=="end"&&k.rKey.wasPressedThisFrame)Go(level);
   else if((state=="levels"||state=="settings")&&k.escapeKey.wasPressedThisFrame)Home();
  }
 }
 void LateUpdate(){
  if(queued>=0||changing)return;
  float t=Time.unscaledTime;
  Free();
  hero.body.localPosition=Vector3.up*(.028f*Sin(2.9f*t));
  hero.armL.localRotation=Quaternion.Euler(0,0,-27);
  hero.armR.localRotation=Quaternion.Euler(0,0,126+18*Sin(4*t));
  hero.earL.localRotation=Quaternion.Euler(0,0,22+6*Sin(t*3));hero.earR.localRotation=Quaternion.Euler(0,0,-22);
  hero.sails.Rotate(0,0,Time.unscaledDeltaTime*15);
  hero.tail.localRotation=Quaternion.Euler(-24,40*Sin(3*t),0);
  cam.transform.position=player.transform.position+V(-.97f+.07f*Sin(t),.49f,-3.65f);
  cam.transform.LookAt(player.transform.position+V(-1.34f*cam.aspect/1.78f,.12f,0));
  foreach(var c in coinsMenu)if(c)c.transform.Rotate(Vector3.up,42*Time.unscaledDeltaTime,Space.World);
 }
 CoinCollect[] coinsMenu;
 void Finish(){
  gm.enabled=false;hero.enabled=false;state="end";Free();
  if(gm.playerWon){
   stars=gm.timeRemaining>=65?3:gm.timeRemaining>=30?2:1;
   unlocked=Max(unlocked,Min(4,level+1));
   Save("Level",unlocked);Save("Star."+level,Max(stars,Best(level)));
  }
  Results();if(gm.playerWon)StartCoroutine(Confetti());
 }
 AudioClip Theme(){
  int[] notes={72,76,79,83,81,79,76,0,69,72,76,79,76,72,69,0,65,69,72,76,74,72,69,0,67,71,74,79,77,74,71,0};
  int rate=22050,len=6900;var data=new float[len*notes.Length];
  for(int i=0;i<data.Length;i++){
   int n=notes[i/len];float t=(i%len)/(float)rate;
   float f=440*Pow(2,(n-69)/12f);
   data[i]=n==0?0:Min(1,t*120)*Exp(-10*t)*(.62f*Sin(2*PI*f*t)+.19f*Sin(4*PI*f*t)+.18f*Sin(PI*f*t));
  }
  var clip=AudioClip.Create("Sunberry bells",data.Length,1,rate,false);clip.SetData(data,0);return clip;
 }
 void OnDestroy(){
  if(music&&music.clip)Destroy(music.clip);
  if(round) {Destroy(round.texture);Destroy(round);}
  if(starIcon){Destroy(starIcon.texture);Destroy(starIcon);}
  foreach(var m in palette.Values)Destroy(m);
 }
 static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
}
