// SPDX-License-Identifier: GPL-3.0-or-later
#include <amxmodx>
#include <fun>
#include <hamsandwich>
#include <cstrike>
#include <fakemeta>
new mode, level[33], kills[33], bool:muted[33], bool:first
new const weapons[][]={"weapon_glock18","weapon_deagle","weapon_mp5navy","weapon_ak47","weapon_awp","weapon_knife"}
new clips[24][64], events[24][16], owners[24][40], duration[24], total, Float:nextSound
new pending=-1, priority
public plugin_precache(){
    new line[160], seconds[8], path[80]
    new f=fopen("friends-mode.txt","rt")
    if(!f)return
    fgets(f,line,charsmax(line))
    mode=str_to_num(line)
    while(!feof(f) && total<24){
        fgets(f,line,charsmax(line))
        if(parse(line,events[total],15,owners[total],39,clips[total],63,seconds,7)!=4)continue
        formatex(path,charsmax(path),"sound/%s",clips[total])
        if(!file_exists(path))continue
        duration[total]=clamp(str_to_num(seconds),1,12)
        precache_sound(clips[total])
        total++
    }
    fclose(f)
}
public plugin_init(){
    register_plugin("Friends","0.2.0","Friends")
    register_clcmd("say /mute","toggleSound")
    register_event("DeathMsg","death","a")
    register_event("HLTV","roundStart","a","1=0","2=0")
    register_event("SendAudio","winCT","a","2=%!MRAD_ctwin")
    register_event("SendAudio","winT","a","2=%!MRAD_terwin")
    register_logevent("endRound",2,"1=Round_End")
    register_logevent("planted",3,"2=Planted_The_Bomb")
    register_logevent("defused",3,"2=Defused_The_Bomb")
    register_event("30","finish","a")
    RegisterHam(Ham_Spawn,"player","spawned",1)
    RegisterHam(Ham_TakeDamage,"player","damage")
    RegisterHam(Ham_Touch,"weaponbox","pickup")
    RegisterHam(Ham_Touch,"armoury_entity","pickup")
    register_forward(FM_ClientCommand,"command")
    register_cvar("friends_version","0.2.0-rc.2",FCVAR_SERVER)
    new marker=fopen("friends-ready.txt","wt")
    if(marker){fprintf(marker,"rc2 %d",mode);fclose(marker);}
}
public toggleSound(id){
    muted[id]=!muted[id]
    client_print(id,print_chat,"Friends audio: %s",muted[id]?"OFF":"ON")
    return PLUGIN_HANDLED
}
public client_putinserver(id){
    muted[id]=false
    kills[id]=level[id]=0
    set_task(2.0,"joined",id+100)
}
public client_disconnected(id){remove_task(id);remove_task(id+100);}
public joined(task){if(is_user_connected(task-100))cue("join",task-100,1);}
public roundStart(){
    arrayset(kills,0,33)
    first=true
    cue("start",0,1)
}
public winCT(){cue("ct",0,7);}
public winT(){cue("tt",0,7);}
public endRound(){
    cue("end",0,5)
    new best
    for(new i=1;i<=32;i++)if(kills[i]>kills[best])best=i
    if(best)cue("mvp",best,6)
}
public finish(){cue("finish",0,10);}
public planted(){cue("plant",0,4);}
public defused(){cue("defuse",0,8);}
cue(const event[],id,rank){
    if(!total || rank<priority || get_gametime()<nextSound)return
    new auth[40], chosen=-1, count, specific
    if(id)get_user_authid(id,auth,charsmax(auth))
    for(new i=0;i<total;i++){
        if(!equal(event,events[i]))continue
        if(equal(owners[i],auth)){
            if(!specific){specific=1;count=0;}
        }else if(specific || !equal(owners[i],"*"))continue
        if(random_num(1,++count)==1)chosen=i
    }
    if(chosen<0)return
    pending=chosen
    priority=rank
    if(!task_exists(500))set_task(0.25,"playCue",500)
}
public playCue(){
    for(new i=1;i<=32;i++)if(is_user_connected(i)&&!muted[i])client_cmd(i,"spk %s",clips[pending])
    nextSound=get_gametime()+float(duration[pending])+0.5
    priority=0
}
bool:restricted(){return (mode>=4 && mode<=8)||mode==12;}
public command(id){
    if(!restricted())return FMRES_IGNORED
    new cmd[24]
    read_argv(0,cmd,23)
    if(containi(cmd,"buy")!=-1 || equal(cmd,"drop"))return FMRES_SUPERCEDE
    return FMRES_IGNORED
}
public pickup(ent,id){
    if(restricted() && id>=1 && id<=32)return HAM_SUPERCEDE
    return HAM_IGNORED
}
public spawned(id){
    if(!is_user_alive(id))return
    if(mode==9)set_user_hitzones(0,0,2)
    if(restricted())set_task(0.2,"equip",id)
}
public equip(id){
    if(!is_user_alive(id))return
    new bool:bomb=user_has_weapon(id,CSW_C4)!=0
    strip_user_weapons(id)
    give_item(id,"weapon_knife")
    if(bomb){give_item(id,"weapon_c4");cs_set_user_plant(id,1);}
    cs_set_user_money(id,0)
    if(mode==7)return
    new index=mode==4?4:mode==5?1:mode==6?random_num(0,1):mode==12?level[id]:random_num(0,4)
    if(index>=5)return
    give_item(id,weapons[index])
    cs_set_user_bpammo(id,get_weaponid(weapons[index]),90)
}
public damage(victim,inflictor,attacker,Float:amount,bits){
    if(mode==10 && attacker>=1 && attacker<=32 && attacker!=victim && (bits & DMG_BULLET)){
        SetHamParamFloat(4,1000.0)
        return HAM_HANDLED
    }
    return HAM_IGNORED
}
public revive(id){
    if(is_user_connected(id)&&!is_user_alive(id)&&get_user_team(id)>=1&&get_user_team(id)<=2)ExecuteHamB(Ham_CS_RoundRespawn,id)
}
public death(){
    new a=read_data(1),v=read_data(2),w[24]
    if(mode==11||mode==12)set_task(1.5,"revive",v)
    if(!a||a>32||a==v||!is_user_connected(a))return
    if(get_user_team(a)==get_user_team(v)){cue("team",a,3);return;}
    read_data(4,w,23)
    kills[a]++
    if(first){first=false;cue("first",a,4);}
    if(read_data(3))cue("head",a,2)
    if(equal(w,"knife"))cue("knife",a,3)
    if(equal(w,"grenade"))cue("grenade",a,3)
    if(kills[a]==2)cue("double",a,4)
    if(kills[a]==3)cue("triple",a,5)
    if(kills[a]>=4)cue("multi",a,6)
    if(kills[a]==5)cue("five",a,9)
    if(mode==12){
        if(++level[a]>=sizeof weapons){
            client_print(0,print_chat,"GunGame: %n wygrywa!",a)
            arrayset(level,0,33)
            server_cmd("sv_restart 3")
        }else equip(a)
    }
}
