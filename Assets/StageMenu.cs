using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    static readonly Color Gold=new Color(1,.8f,.37f), Cream=new Color(1,.97f,.85f),
        Ink=new Color(.045f,.095f,.15f,.96f), Mint=new Color(.35f,.96f,.86f);
    static Font korean;
    static readonly string[] Captions={"탑 쓰러뜨리기   /   베기 무제한","잠금핀과 종   /   지렛대 퍼즐","낙석과 성문   /   마나 100"};
    static readonly string[] Names={"마법사의 탑","폭포의 종탑","바위 고개"};
    float Unit=>Mathf.Min(Screen.width/1280f,Screen.height/760f);
    void MenuView(){
        var q=Quaternion.Euler(level==0?24:31,26+Mathf.Sin(Time.unscaledTime*.18f)*10,0);
        cam.transform.SetPositionAndRotation(Vector3.up*(level==0?9.6f:3)-q*Vector3.forward*65-q*Vector3.right*10,q);
    }
    bool OverButtons(Vector2 point){
        if(Workshop)return point.y>Screen.height-72*Unit || point.y<58*Unit;
        return point.x>Screen.width-302*Unit && point.y>Screen.height-69*Unit;
    }
    void OnGUI(){
        if(preview && (Event.current.isMouse || Event.current.isKey || Event.current.type==EventType.ScrollWheel))return;
        if(!korean)korean=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","맑은 고딕","Arial"},28);
        float u=Unit, w=Screen.width/u,h=Screen.height/u;
        var old=GUI.matrix;
        GUI.matrix=Matrix4x4.Scale(new Vector3(u,u,1));
        var cursor=Event.current.mousePosition;
        void Panel(Rect r,Color background){
            GUI.color=background;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;
        }
        void Label(string text,float x,float y,float width,int size,Color color,bool center=false,bool bold=false){
            var style=new GUIStyle(GUI.skin.label){font=korean,fontSize=size,fontStyle=bold?FontStyle.Bold:FontStyle.Normal,
                alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,wordWrap=false};
            style.normal.textColor=color;
            GUI.Label(new Rect(x,y-size,width,size*2),text,style);
        }
        bool Button(string text,float x,float y,float width,bool accent=false){
            var r=new Rect(x,y,width,42);
            bool bright=r.Contains(cursor)||accent;
            Panel(r,bright?Gold:Ink);Label(text,x,y+20,width,16,bright?Ink:Cream,true,true);
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        if(!playing){
            float x=48,y=(h-656)/2;
            Panel(new Rect(0,0,446,h),Ink);
            Panel(new Rect(445,0,2,h),Gold);
            Label("R U N E    /    S M A S H     3 D",x,y+24,360,16,Gold,false,true);
            Label("룬 스매시",x-4,y+85,367,56,Cream,false,true);
            Label("성채를 무너뜨려 코어를 깨세요.",x,y+148,365,19,Cream);
            if(Button("[C]  자유 파괴    ·    황혼의 운하 도시",x,y+170,352,true))ResetStage(CityId);
            Label("스테이지 선택",x,y+235,335,17,Mint,false,true);
            for(int i=0;i<3;i++){
                var r=new Rect(x,y+259+101*i,352,87);
                bool on=r.Contains(cursor);
                Color fg=on?Ink:Cream;
                Panel(r,on?Gold:new Color(.115f,.2f,.27f));
                Panel(new Rect(x,r.y,4,87),i==level?Gold:Mint);
                Label($"0{i+1}",x+17,r.y+41,63,28,on?Ink:Gold,false,true);
                Label(Names[i],x+85,r.y+28,253,21,fg,false,true);
                Label(Captions[i],x+85,r.y+58,260,15,on?Ink:new Color(.76f,.83f,.86f));
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))ResetStage(i);
            }
            if(Button("[4]  등대 항구",x,y+557,173))ResetStage(3);
            if(Button("[5]  설산 협곡",x+179,y+557,173))ResetStage(4);
            if(Button(muted?"소리 켜기":"소리 끄기",x,y+612,119))ToggleMute();
            if(Button("종료",x+239,y+612,112))Application.Quit();
        }else if(Workshop){
            if(Button("메뉴 M",w-94,14,80))ResetStage(0,false);
            if(Button("복원 R",w-185,14,84))ResetStage(level);
            if(Button("전체 보기",w-286,14,94))ShowAll();
            if(Button(muted?"소리 켜기":"소리 끄기",w-387,14,94))ToggleMute();
            if(Canal){
                if(Button(useSpells?"기본 마법 Q":"운석 Q",14,14,134,true))SwitchTools();
                if(Button("대운석",155,14,96,heavyMode))SelectMeteor(false);
                if(Button("유성우",258,14,96,shower))SelectMeteor(true);
            }else{
                Panel(new Rect(14,14,272,42),Ink);
                Label("모형    /    "+exhibitName,28,34,250,17,Gold,true,true);
                if(Button("장치 시연   E",296,14,152,true))RunModel();
            }
            string help=ExhibitHelp();
            if(help!=""){
                Panel(new Rect(w/2-430,h-54,860,41),Ink);
                Label(help,w/2-425,h-34,850,16,Cream,true);
            }
        }else if(won){
            if(Time.unscaledTime-winTime>1){
                Panel(new Rect(w/2-214,h-165,428,141),Ink);
                if(level==2 && Button("자유 파괴   ·   황혼의 운하 도시",w/2-194,h-216,388))ResetStage(CityId);
                Label("코어 파괴 성공",w/2-209,h-128,418,26,Gold,true,true);
                if(Button("메뉴",w/2-194,h-91,89))ResetStage(level,false);
                if(Button("재시작",w/2-97,h-91,99))ResetStage(level);
                if(Button(level>=2?"처음부터":"다음 스테이지",w/2+11,h-91,182,true))ResetStage(level>=2?0:level+1);
            }
        }else{
            Panel(new Rect(22,18,258,83),Ink);
            Label(level>=3?"연습    "+stage.name:$"0{level+1}    {stage.name}",37,42,230,20,Cream,false,true);
            Label(level==0?"베기 무제한":$"마나   {mana} / 100",37,74,230,16,Mint);
            Panel(new Rect(37,90,222*(level==0?1:mana/100f),3),Mint);
            if(Button(muted?"소리 켜기":"소리 끄기",w-292,18,91))ToggleMute();
            if(Button("재시작 R",w-195,18,92))ResetStage(level);
            if(Button("메뉴 M",w-97,18,78))ResetStage(level,false);
            if(mode==Mode.Aim){
                Vector3 anchor=cam.WorldToScreenPoint(sling.rig.Mouth)/u;
                bool left=anchor.x>184 && (anchor.x>w-184 || Vector3.Dot(sling.direction,cam.transform.right)>=0);
                float x=Mathf.Clamp(anchor.x+(left?-176:62),14,w-130);
                float y=Mathf.Clamp(h-anchor.y-69,110,h-211);
                Panel(new Rect(x,y,114,130),Ink);
                float Tick(float angle)=>y+113-96*Mathf.InverseLerp(Balance.MinPitch,Balance.MaxPitch,angle);
                Panel(new Rect(x+19,y+17,2,96),Cream);
                for(int k=-30;k<=50;k+=10)Panel(new Rect(x+19,Tick(k),k==0?17:9,2),k==0?Gold:Cream);
                Panel(new Rect(x+10,Tick(sling.pitch)-2,24,5),Mint);
                Label("발사각",x+33,y+25,76,14,Cream,true);
                Label($"{sling.pitch:+0.0;-0.0;0}°",x+33,y+57,76,20,Mint,true,true);
                Label("휠  ↑ ↓",x+33,y+88,76,15,Gold,true);
                Label("W / S",x+33,y+108,76,13,Cream,true);
            }
            string controls=mode==Mode.Aim?$"휠 또는 W / S   각도 조절      ·      위력 {sling.power:P0}      ·      놓아서 발사 20      ·      우클릭 취소":
                level==0?(toppling?"탑이 무너집니다    ·    코어가 떨어지는 곳을 지켜보세요":"탑 아래 금빛 띠 사이를 가로로 드래그하세요     ·     우클릭 회전 / 취소     ·     휠 확대"):"드래그  베기 15     ·     길게 눌러 새총 20 (휠로 각도)     ·     클릭  폭탄 30     ·     우클릭  회전 / 취소";
            if(level==2 && mode==Mode.Idle)
                controls="보라색 룬 클릭  폭탄 30    ·    바위를 굴려 성문 옆 나무 받침을 부수세요";
            if(level==1 && mode==Mode.Idle && !sling.busy){
                controls=tipped?"종이 지렛대를 눌렀습니다":!unlocked && mana<Balance.Spear?"투창에 20마나가 필요합니다    ·    R 재시작":
                    unlocked && !loaded && mana<Balance.Cut?"베기에 15마나가 필요합니다    ·    R 재시작":
                    unlocked && !loaded?"잠금이 풀렸습니다    ·    종 위의 붉은 밧줄을 가로로 베세요":
                    loaded && !unlocked?"종이 걸렸습니다    ·    투창으로 지렛대의 금빛 잠금핀을 빼세요":
                    unlocked?"지렛대가 움직입니다":Breached?"금빛 잠금핀은 창으로만 빠집니다    ·    붉은 밧줄은 베기로 끊을 수 있습니다":
                    "다리 끝 성문을 뚫어 숨겨진 장치를 찾으세요    ·    새총을 오른쪽으로 당겨 발사";
            }
            Panel(new Rect(w/2-406,h-66,812,48),Ink);
            Label(controls,w/2-401,h-43,802,17,Cream,true);
            if(Time.time<expires){
                Panel(new Rect(w/2-150,h-120,300,40),Ink);
                Label(notice,w/2-150,h-101,300,17,Gold,true);
            }
            if(Physics.Linecast(cam.transform.position,goal,out var cover,1)&&cover.collider.gameObject!=core.gameObject){
                Vector3 sc=cam.WorldToScreenPoint(goal)/u;
                if(sc.z>0){
                    Label("◆",sc.x-25,h-sc.y-12,50,25,Ink,true);
                    Label("◆",sc.x-25,h-sc.y-12,50,17,Mint,true);
                }
            }
        }
        GUI.matrix=old;
    }
    void ToggleMute(){
        muted=!muted; PlayerPrefs.SetInt("mute",muted?1:0);
    }
}
}
