using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    static readonly Color Gold=new Color(1,.8f,.37f), Cream=new Color(1,.97f,.85f),
        Ink=new Color(.045f,.095f,.15f,.96f), Mint=new Color(.35f,.96f,.86f);
    static Font korean;
    Texture2D royalCard,cityCard;
    static readonly string[] Captions={"탑 붕괴  /  베기 무제한","잠금핀과 종  /  지렛대","낙석과 성문   /   마나 100"};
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
        if(changingScene||!cam)return;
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
        string Stars(int count)=>new string('★',count)+new string('☆',3-count);
        void DrawShop(){
                float x=w/2-280,y=h/2-256;
                Panel(new Rect(0,0,w,h),new Color(0,.02f,.05f,.46f));
                Panel(new Rect(x,y,560,512),Ink);
                Panel(new Rect(x,y,560,3),Gold);
                Label("자유 파괴 강화",x+24,y+40,275,26,Cream,false,true);
                Label($"{wallet:N0} P",x+300,y+40,227,24,Gold,true,true);
                Label(playing?$"마나 {mana} / {MaxMana}    ·    두 도시에서 강화를 공유합니다.":$"최대 마나 {MaxMana}    ·    두 도시에서 강화를 공유합니다.",x+24,y+80,516,15,Mint);
                for(int i=0;i<5;i++){
                    float row=y+105+i*65;
                    Panel(new Rect(x+22,row,516,61),new Color(.1f,.18f,.24f));
                    string rank=i>0&&i<4?$"   {ranks[i]} / {caps[i]}":"";
                    Label(perks[i]+rank,x+37,row+18,311,17,Cream,false,true);
                    Label(effects[i],x+37,row+43,319,14,Mint);
                    bool full=ranks[i]>=caps[i]||i==4&&mana>=MaxMana;
                    if(!playing&&i==4)Label("플레이 중 사용",x+379,row+30,145,15,Cream,true);
                    else if(full)Label(i==4?"가득 참":"완료",x+379,row+30,145,16,Mint,true,true);
                    else if(Button($"{prices[i]:N0} P",x+379,row+10,145,wallet>=prices[i]))Buy(i);
                }
                Label(Time.time<expires?notice:"건물을 부수면 포인트를 얻습니다.",x+23,y+468,351,16,Gold);
                if(Button("닫기  B",x+379,y+447,158))ToggleShop();

        }
        if(!playing&&shop)DrawShop();
        else if(!playing){
            float x=48,y=(h-656)/2;
            Panel(new Rect(0,0,446,h),Ink);
            Panel(new Rect(445,0,2,h),Gold);
            Label("R U N E    /    S M A S H     3 D",x,y+24,360,16,Gold,false,true);
            Label("룬 스매시",x-4,y+85,367,56,Cream,false,true);
            Label($"파괴 포인트   {wallet:N0} P    ·    ★ {Read("stars0")+Read("stars1")+Read("stars2")} / 9",x,y+146,365,18,Gold);
            if(Button("[B]   자유 파괴 강화 상점",x,y+170,352,true))ToggleShop();
            if(!royalCard)royalCard=Resources.Load<Texture2D>("RoyalCard");
            if(!cityCard)cityCard=Resources.Load<Texture2D>("CityCard");
            float left=(w+446)/2-376,top=h-407;
            Panel(new Rect(left,top,752,386),Ink);
            Label("자유 파괴",left+17,top+25,160,20,Gold,false,true);
            Label("코어 없이 도시를 부수고 포인트를 모으세요",left+328,top+25,408,15,Cream,true);
            void City(int id,float offset,Texture2D card,string title){
                float px=left+offset;
                Rect area=new Rect(px,top+49,354,222);
                bool over=area.Contains(cursor);
                Panel(area,over?Gold:new Color(.115f,.2f,.27f));
                if(card)GUI.DrawTexture(new Rect(px+2,top+51,350,174),card,ScaleMode.ScaleAndCrop);
                Label(title,px+10,top+248,226,17,over?Ink:Cream,false,true);
                Label($"최고 {Read("best"+id):N0}",px+224,top+248,125,14,over?Ink:Mint,true);
                if(GUI.Button(area,GUIContent.none,GUIStyle.none))ResetStage(id);
            }
            City(RoyalId,16,royalCard,"[K]  별이 지는 왕도");
            City(CityId,382,cityCard,"[C]  황혼의 운하 도시");
            Label("장치 모형    /    E 키로 시연",left+17,top+296,510,16,Mint,false,true);
            if(Button("F6   침묵의 등대",left+16,top+322,234))ResetStage(5);
            if(Button("F7   살아남아야 하는 다리",left+259,top+322,234))ResetStage(6);
            if(Button("F8   두 번의 일식",left+502,top+322,234))ResetStage(7);
            Label("캠페인",x,y+235,335,17,Mint,false,true);
            for(int i=0;i<3;i++){
                var r=new Rect(x,y+259+101*i,352,87);
                bool on=r.Contains(cursor);
                Color fg=on?Ink:Cream;
                Panel(r,on?Gold:new Color(.115f,.2f,.27f));
                Panel(new Rect(x,r.y,4,87),i==level?Gold:Mint);
                Label($"0{i+1}",x+17,r.y+41,63,28,on?Ink:Gold,false,true);
                Label(Names[i],x+75,r.y+28,180,21,fg,false,true);
                Label(Stars(Read("stars"+i)),x+241,r.y+26,106,19,on?Ink:Gold,true);
                Label($"{Read("best"+i):N0} 점",x+238,r.y+57,110,14,fg,true);
                Label(Captions[i],x+75,r.y+58,166,13,on?Ink:new Color(.76f,.83f,.86f));
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))ResetStage(i);
            }
            if(Button("[4] 연습 · 등대 항구",x,y+557,173))ResetStage(3);
            if(Button("[5] 연습 · 설산 협곡",x+179,y+557,173))ResetStage(4);
            if(Button(muted?"소리 켜기":"소리 끄기",x,y+612,119))ToggleMute();
            Label("V 1.2   ·   두 도시",x+118,y+632,121,13,Mint,true);
            if(Button("종료",x+239,y+612,112))Application.Quit();
        }else if(Workshop){
            if(!shop){
            if(Button("메뉴 M",w-94,14,80))ResetStage(0,false);
            if(Button("복원 R",w-185,14,84))ResetStage(level);
            if(Button("전체 보기",w-286,14,94))ShowAll();
            if(Button(muted?"소리 켜기":"소리 끄기",w-387,14,94))ToggleMute();
            if(FreePlay){
                if(Button(useSpells?"기본 마법 Q":"운석 Q",14,14,134,true))SwitchTools();
                if(Button("대운석 20",155,14,96,heavyMode))SelectMeteor(false);
                if(Button(ranks[0]==0?"유성우 잠김":"유성우 40",258,14,112,shower))SelectMeteor(true);
                if(Button("강화 B",377,14,96,wallet>=900))ToggleShop();
                Panel(new Rect(480,14,395,42),Ink);
                Label($"마나  {mana} / {MaxMana}",492,34,159,16,Mint,false,true);
                Label($"보유  {wallet:N0} P",657,34,211,17,Gold,true,true);
                Panel(new Rect(482,53,391f*mana/MaxMana,3),Mint);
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
            }
            if(shop)DrawShop();
            else if(FreePlay&&Time.time<expires){
                Panel(new Rect(w/2-178,h-104,356,40),Ink);
                Label(notice,w/2-178,h-85,356,16,Gold,true);
            }
        }else if(won){
            if(Time.unscaledTime-winTime>1){
                Panel(new Rect(w/2-265,h-222,530,199),Ink);
                Label("코어 파괴    "+(level<3?Stars(stars):"연습 완료"),w/2-255,h-188,510,24,Gold,true,true);
                Label($"{(record?"신기록":"이번 점수")}  {score:N0}    ·    최고  {best:N0}    ·    최대 {peak}연쇄",w/2-257,h-152,514,17,Cream,true);
                string tip=stars==3?"별 3개 달성":level==0?$"다음 별은 베기 {3-stars}회 이내":level<3?$"다음 별은 마나 {(level==1?(stars==1?25:45):(stars==1?40:70))} 이상 남기기":"";
                Label((level==0?$"베기 {cuts}회":$"남은 마나 {mana}")+"    "+tip,w/2-252,h-119,504,16,Mint,true);
                if(level==2){
                    if(Button("별이 지는 왕도",w/2-265,h-272,260))ResetStage(RoyalId);
                    if(Button("황혼의 운하 도시",w/2+5,h-272,260))ResetStage(CityId);
                }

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
        if(playing&&!won&&!shop&&(!Workshop||FreePlay)){
            float y=FreePlay?62:107,x=FreePlay?14:22;
            Panel(new Rect(x,y,258,42),Ink);
            Label($"파괴  {score:N0}",x+10,y+20,124,16,Gold,false,true);
            Label(FreePlay?(heavyMode?"대운석 20":useSpells?"마법":shower?"유성우 40":"운석 5"):$"보유 {wallet:N0} P",x+127,y+20,128,14,Cream,true);
            if(Time.time-lastBreak<1.5f){
                Panel(new Rect(x,y+44,258,39),Ink);
                Panel(new Rect(x,y+81,258*(1-(Time.time-lastBreak)/1.5f),2),Mint);
                Label($"{(combo>=10?"대붕괴! ":combo>=5?"연쇄! ":"")}{combo}회   +{lastGain:N0} P",x,y+63,258,16,Mint,true,true);
            }
        }
        GUI.matrix=old;
    }
    void ToggleMute(){
        muted=!muted; PlayerPrefs.SetInt("mute",muted?1:0);
    }
}
}
