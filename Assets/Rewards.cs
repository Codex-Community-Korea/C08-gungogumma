using UnityEngine;
namespace RuneSmash {
public partial class Diorama {
    const int RainCost=40;
    static readonly int[] prices={3000,1800,2400,3500,900};
    static readonly string[] perks={"유성우 해금","마나 확장","운석 강화","연쇄 폭발","마나 회복"};
    static readonly string[] effects={"드래그로 운석 5발 발사","최대·현재 마나 +25","운석 피해 반경 +20%","폭탄 1개당 추가 폭발 +1회","현재 마나 +40"};
    static readonly int[] caps={1,4,2,2,int.MaxValue};
    readonly int[] ranks=new int[5];
    int wallet,score,best,combo,peak,cuts,stars,lastGain;
    float lastBreak=-10;
    bool shop,record;
    int MaxMana=>Balance.Mana+25*ranks[1];
    float BlastScale=>1+.2f*ranks[2];
    static readonly string ledger=Application.isEditor||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-runePreview")>=0||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-hudtour")>=0?"qa.runes.":"runes.";
    static int Read(string key)=>PlayerPrefs.GetInt(ledger+key,0);
    static void Store(string key,int value)=>PlayerPrefs.SetInt(ledger+key,value);
    void InitRewards(){
        wallet=Read("wallet");
        best=Read("best"+level);
        if(FreePlay||!playing){
            for(int i=0;i<4;i++)ranks[i]=Mathf.Clamp(Read("rank"+i),0,caps[i]);
            if(FreePlay)mana=MaxMana;
        }
        if(Workshop&&!FreePlay)return;
        // Newly generated sections and debris never inherit the original's reward.
        foreach(var b in blocks)if(b && !b.shard){
            b.onBreakOnce=Credit;
            if(b.support)b.support.bearing=true;
        }
    }
    void Credit(Block b){
        if(!playing||won||changingScene)return;
        int points=b==stack||b==clockBody?1000:b==barricade?500:b.bearing?300:100;
        combo=Time.time-lastBreak<1.5f?combo+1:1;
        peak=Mathf.Max(combo,peak);
        if(combo==1)lastGain=0;
        lastBreak=Time.time;
        if(combo%10==0)points+=1000;
        lastGain+=points;
        Earn(points);
    }
    void Earn(int points){
        score+=points;
        wallet+=points;
        Store("wallet",wallet);
        if(score>best){
            best=score;record=true;Store("best"+level,best);
        }
    }
    void FinishRewards(){
        Earn(3000);
        if(level<3){
            stars=level==0?(cuts<=1?3:cuts==2?2:1):
                mana>=(level==1?45:70)?3:mana>=(level==1?25:40)?2:1;
            Store("stars"+level,Mathf.Max(stars,Read("stars"+level)));
        }
        PlayerPrefs.Save();
    }
    void Tell(string message){notice=message;expires=Time.time+1.9f;}
    void ToggleShop(){
        CancelCast();StopVolley();mode=Mode.Idle;
        shop=!shop;expires=0;
    }
    void Buy(int i){
        if((!FreePlay&&(playing||i==4))||!shop||ranks[i]>=caps[i])return;
        if(i==4&&mana>=MaxMana){Tell("마나가 가득 찼습니다");return;}
        if(wallet<prices[i]){Tell($"{prices[i]-wallet:N0} P 더 필요합니다");return;}
        wallet-=prices[i];Store("wallet",wallet);
        if(i<4)Store("rank"+i,++ranks[i]);
        if(i==1&&playing)mana+=25;
        if(i==4)mana=Mathf.Min(MaxMana,mana+40);
        PlayerPrefs.Save();
        Tell(perks[i]+" 완료");
        Sound(cutSound,.55f);
    }
}
}
