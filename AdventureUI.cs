using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using static UnityEngine.Mathf;
using R=UnityEngine.Random;
public partial class RushAdventure {
 Transform screen;Sprite round;
 TextMeshProUGUI timer,counter,hint;
 float hideAt;
 const string ink="102440",ice="D8F3FF",gold="FFD348",white="FFFFFF",mint="85F6CD";
 void InitUI(){
  coinsMenu=FindObjectsByType<CoinCollect>(FindObjectsSortMode.None);
  var canvas=new GameObject("Rush UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)).GetComponent<Canvas>();
  canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=50;
  var sc=canvas.GetComponent<CanvasScaler>();sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;sc.referenceResolution=new Vector2(1600,900);sc.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
  screen=canvas.transform;
  var tex=new Texture2D(64,64,TextureFormat.RGBA32,false);tex.wrapMode=TextureWrapMode.Clamp;
  for(int y=0;y<64;y++)for(int x=0;x<64;x++){
   float d=new Vector2(Max(0,Abs(x-31.5f)-9),Max(0,Abs(y-31.5f)-9)).magnitude;
   tex.SetPixel(x,y,new Color(1,1,1,Clamp01(22.2f-d)));
  }
  tex.Apply();round=Sprite.Create(tex,new Rect(0,0,64,64),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(24,24,24,24));
 }
 void Clear(){for(int i=screen.childCount-1;i>=0;i--){var g=screen.GetChild(i).gameObject;g.SetActive(false);Destroy(g);}}
 RectTransform RectAt(string n,float x,float y,float w,float h){
  var r=new GameObject(n,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(screen,false);
  r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,y);return r;
 }
 Image Panel(string name,float x,float y,float w,float h,string col,bool rounded=true,float alpha=1){
  var img=RectAt(name,x,y,w,h).gameObject.AddComponent<Image>();
  if(rounded){img.sprite=round;img.type=Image.Type.Sliced;}
  var c=C(col);c.a=alpha;img.color=c;img.raycastTarget=false;return img;
 }
 TextMeshProUGUI Txt(string str,float x,float y,float size,string col=white,float w=850){
  var t=RectAt(str,x,y,w,size*1.55f).gameObject.AddComponent<TextMeshProUGUI>();
  t.text=str;t.alignment=TextAlignmentOptions.Center;t.fontSize=size;t.fontStyle=FontStyles.Bold;t.color=C(col);
  t.textWrappingMode=TextWrappingModes.NoWrap;t.raycastTarget=false;
  return t;
 }
 void Btn(string label,float x,float y,float w,float h,System.Action fn,string fill="294767",string fg=white,float size=30){
  Panel("Depth",x,y-7,w,h,"061733",true,.85f);
  var face=Panel(label,x,y,w,h,fill);face.raycastTarget=true;
  var b=face.gameObject.AddComponent<Button>();b.targetGraphic=face;
  var cb=b.colors;cb.highlightedColor=new Color(1.15f,1.18f,1.23f);cb.pressedColor=new Color(.78f,.82f,.87f);cb.colorMultiplier=1;b.colors=cb;
  b.navigation=new Navigation{mode=Navigation.Mode.None};b.onClick.AddListener(()=>fn());
  Txt(label,x,y+1,size,fg,w);
 }
 void Shade(){Panel("Shade",0,0,4800,3000,"05142B",false,.65f);}
 void Logo(string msg,float y,float size,string color){
  foreach(var v in new[]{V(0,-11,0),V(5,-5,0),V(-5,-5,0),V(0,4,0),Vector3.zero}){
   var t=Txt(msg,-405+v.x,y+v.y,size,v==Vector3.zero?color:"061932");
   t.fontStyle|=FontStyles.Italic;t.characterSpacing=-5;t.transform.localRotation=Quaternion.Euler(0,0,4);
  }
 }
 void Home(){
  state="menu";Clear();
  Panel("Shade",-405,4,626,760,ink,true,.88f);
  Txt("P I P ' S    A D V E N T U R E",-405,318,22,mint);
  Logo("COIN",220,139,gold);Logo("RUSH",95,148,white);
  Txt("FIVE WORLDS    /    50 COINS",-405,-25,24,ice);
  Btn(unlocked==0?"PLAY":"CONTINUE",-405,-132,462,106,()=>Go(unlocked),gold,ink,54);
  Btn("LEVELS",-526,-257,218,76,Levels,"245273",white,26);
  Btn("SETTINGS",-284,-257,218,76,Settings,"245273",white,26);
  Txt("Press Enter to play",-405,-335,21,ice);
 }
 void Levels(){
  state="levels";Clear();Shade();Txt("CHOOSE A WORLD",0,352,61);
  int total=0;for(int i=0;i<5;i++)total+=Best(i);
  Txt(total+" / 15 STARS    •    Collect all 10 coins to unlock the next world",0,272,27,ice);
  for(int i=0;i<5;i++){
   int n=i;float x=(i-2)*290;bool open=n<=unlocked;
   Panel("Card",x,4,272,375,ink);
   Txt("0"+(i+1),x,110,74,open?colors[i]:"7494A8");
   Txt(names[i],x,27,26);
   Txt(Best(i)>0?Best(i)+" / 3 STARS":open?"NEW":"LOCKED",x,-31,21,open?gold:"9FB4D1");
   if(open)Btn("PLAY",x,-112,212,70,()=>Go(n),colors[i],ink);
  }
  Btn("BACK",0,-302,285,74,Home);
 }
 void Settings(){
  state="settings";Clear();Shade();Panel("Options",0,0,760,726,ink);
  Txt("SETTINGS",0,272,55);
  Btn("Music     "+(tunes?"ON":"OFF"),-150,142,280,78,()=>{tunes=!tunes;music.mute=!tunes;Save("Music",tunes?1:0);Settings();});
  Btn("Sound     "+(sound?"ON":"OFF"),150,142,280,78,()=>{sound=!sound;sfx.mute=!sound;Save("Sound",sound?1:0);Settings();});
  Txt("PIP'S JACKET",0,21,27,ice);
  for(int i=0;i<5;i++){
   int n=i;Btn(coat==i?"ON":"",(i-2)*118,-75,93,85,()=>{coat=n;Save("Coat",coat);Paint();Settings();},outfits[i],white,23);
  }
  Btn("DONE",0,-232,390,87,Home,gold,ink);
 }
 void Hud(){
  Clear();
  Panel("Coins",-632,378,270,87,ink,true,.92f);
  Panel("Coin",-711,379,47,47,gold);
  Panel("Diamond",-711,379,20,20,"E48519",false).transform.localRotation=Quaternion.Euler(0,0,45);
  counter=Txt("0  /  10",-592,378,37,white,165);
  Panel("World",0,378,470,87,ink,true,.92f);
  Txt("0"+(level+1)+"   "+names[level].ToUpperInvariant(),0,378,30,colors[level]);
  Panel("Timer",561,378,196,87,ink,true,.92f);timer=Txt("2:00",561,378,40,white,196);
  Btn("II",722,381,83,79,Pause,ink,white,35);
  Panel("Keys",0,-394,1050,60,ink,true,.83f);
  Txt("WASD  Move    /    Mouse  Look    /    Space  Jump    /    V  View    /    Esc  Pause",0,-394,23);
  Panel("Tip",0,275,840,58,ink,true,.82f);
  hint=Txt("",0,275,25,white);
 }
 void Notice(string s,float duration){
  if(!hint)return;
  hideAt=clock+duration;hint.text=s;hint.gameObject.SetActive(true);
  var obj=screen.Find("Tip");if(obj){obj.gameObject.SetActive(true);}
 }

 void PausePanel(){
  Clear();Shade();Panel("Pause",0,0,690,650,ink);Txt("PAUSED",0,226,64);Txt(names[level],0,135,30,colors[level]);
  Btn("RESUME",0,15,460,93,Resume,gold,ink,39);
  Btn("RESTART",0,-108,460,80,()=>Go(level));Btn("MAIN MENU",0,-220,460,80,()=>Go(-1));
 }
 void Results(){
  Clear();Shade();Panel("Finish",0,0,830,695,ink);
  bool win=gm.playerWon;
  Txt(win?level==4?"ADVENTURE CLEAR!":"WORLD CLEAR!":"TIME'S UP",0,246,62,win?gold:white);
  Txt(names[level]+"     /     "+gm.coinsCollected+" of 10 coins",0,161,29,ice);
  if(win){
   for(int i=0;i<3;i++)Star((i-1)*108,63,i<stars?gold:"385773");
   Txt(CeilToInt(gm.timeRemaining)+"s left    •    30s for two stars, 65s for three",0,-30,23,ice);
  }else Txt("Try another route!",0,36,33,ice);
  Btn(win?(level==4?"MAIN MENU":"NEXT WORLD"):"TRY AGAIN",0,-133,495,94,()=>Go(win?(level<4?level+1:-1):level),gold,ink,38);
  Btn("REPLAY", -137,-253,246,72,()=>Go(level),"254865",white,26);
  Btn("HOME",137,-253,246,72,()=>Go(-1),"254865",white,26);
 }
 Sprite starIcon;
 void Star(float x,float y,string col){
  if(!starIcon){
   var tex=new Texture2D(160,160,TextureFormat.RGBA32,false);
   tex.wrapMode=TextureWrapMode.Clamp;
   Vector2[] pts=new Vector2[10];
   for(int j=0;j<10;j++)pts[j]=new Vector2(Sin(j*PI/5),Cos(j*PI/5))*(j%2==0?78:38);
   for(int iy=0;iy<160;iy++)for(int ix=0;ix<160;ix++){
    float u=ix-79.5f,v=iy-79.5f;bool inside=false;
    for(int j=0;j<10;j++){var a=pts[j];var b=pts[(j+1)%10];
     if((a.y>v)!=(b.y>v)&&u<(b.x-a.x)*(v-a.y)/(b.y-a.y)+a.x)inside=!inside;}
    tex.SetPixel(ix,iy,inside?Color.white:Color.clear);
   }
   tex.Apply();starIcon=Sprite.Create(tex,new Rect(0,0,160,160),Vector2.one*.5f,100);
  }
  Panel("Star",x,y,98,98,col,false).sprite=starIcon;
 }
 IEnumerator Confetti(){
  var pieces=new RectTransform[80];
  for(int i=0;i<pieces.Length;i++)pieces[i]=Panel("Confetti",R.Range(-860,860),R.Range(450,1100),12,26,colors[i%5],false).rectTransform;
  for(float t=0;t<3;t+=Time.unscaledDeltaTime){
   foreach(var p in pieces)if(p){p.anchoredPosition+=new Vector2(Sin(t*5+p.GetSiblingIndex())*130,-588)*Time.unscaledDeltaTime;p.Rotate(0,0,260*Time.unscaledDeltaTime);}yield return null;
  }
  foreach(var p in pieces)if(p)Destroy(p.gameObject);
 }
}
