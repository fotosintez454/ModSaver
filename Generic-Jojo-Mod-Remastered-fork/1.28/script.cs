using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;

namespace Mod
{
    public class Mod
    {
        public static AudioClip StandSummon = ModAPI.LoadSound("Audio/StandSummon.wav");
        public static AudioClip StandRetract = ModAPI.LoadSound("Audio/StandRetract.wav");
        public static AudioClip Stop = ModAPI.LoadSound("Audio/TimeStop.wav");
        public static AudioClip Resume = ModAPI.LoadSound("Audio/TimeResume.wav");
        public static AudioClip TheWorldSummon = ModAPI.LoadSound("Audio/TheWorldSummon.wav");
        public static AudioClip Tick = ModAPI.LoadSound("Audio/Tick.wav");
        public static Sprite ClockSprite = ModAPI.LoadSprite("Icons/clock.png");
        public static Sprite drop = ModAPI.LoadSprite("drop.png");
        public static AudioClip eTick = ModAPI.LoadSound("Audio/eTick.wav");
        public static Sprite EpitaphSprite = ModAPI.LoadSprite("Icons/epitapht.png");
        public static Sprite SkipSprite = ModAPI.LoadSprite("Stands/King Crimson/skip.png");
        public static Sprite HairMad = ModAPI.LoadSprite("Users/Josuke/josukemadhair.png");
        public static Sprite NormalHair = ModAPI.LoadSprite("Users/Josuke/josukehair.png");
        public static Sprite RageSprite = ModAPI.LoadSprite("Icons/rage.png");
        public static AudioClip mad = ModAPI.LoadSound("Audio/mad.wav");
        public static AudioClip JosukeMusic = ModAPI.LoadSound("Audio/banger.wav");
        public static Sprite Disk = ModAPI.LoadSprite("Stands/Whitesnake/disk.png");
        public static Sprite tdisk = ModAPI.LoadSprite("Stands/Whitesnake/tiny.png");
        public static Sprite Disk2 = ModAPI.LoadSprite("Stands/Whitesnake/disk2.png");
        public static Sprite UDisk = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/disk.png");
        public static Sprite UDisk2 = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/disk2.png");
        public static Sprite shelf = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/shelf.png");
        public static AudioClip Erase = ModAPI.LoadSound("Audio/Erase.wav");
        public static AudioClip terase = ModAPI.LoadSound("Audio/terase.wav");
        public static AudioClip tres = ModAPI.LoadSound("Audio/tres.wav");
        public static Texture2D trail = ModAPI.LoadTexture("Stands/The Hand/trail.png");
        public static Texture2D atrail = ModAPI.LoadTexture("Stands/Anubis/trail.png");
        public static Texture2D ctrail = ModAPI.LoadTexture("Stands/Cream/trail.png");
        public static AudioClip Convert = ModAPI.LoadSound("Audio/Convert.wav");
        public static Sprite reqarrow2 = ModAPI.LoadSprite("reqarrow2.png");
        public static Sprite carrow = ModAPI.LoadSprite("carrow.png");
        public static Sprite emerald = ModAPI.LoadSprite("Stands/Hierophant Green/emerald.png");
        public static Sprite barrier = ModAPI.LoadSprite("Stands/Hierophant Green/barrier.png");
        public static AudioClip speech = ModAPI.LoadSound("Audio/speech.wav");
        public static Sprite bubble = ModAPI.LoadSprite("Stands/Soft And Wet/bubble.png");
        public static Sprite bloodbubble = ModAPI.LoadSprite("Stands/Soft And Wet/bloodbubble.png");
        public static Sprite wrfrog = ModAPI.LoadSprite("wrfrog.png");
        public static AudioClip SDIOVoice = ModAPI.LoadSound("Audio/suck.wav");
        public static AudioClip drain = ModAPI.LoadSound("Audio/drain.wav");
        public static Sprite BombIcon = ModAPI.LoadSprite("Icons/bombed.png");
        public static Sprite BombIcon8 = ModAPI.LoadSprite("Icons/bombed8.png");
        public static AudioClip btd = ModAPI.LoadSound("Audio/btd.wav");
        public static AudioClip ger = ModAPI.LoadSound("Audio/ger.wav");
        public static Sprite MandomSprite = ModAPI.LoadSprite("Icons/mclock.png");
        public static AudioClip lightning = ModAPI.LoadSound("Audio/lightning.wav");
        public static Sprite range = ModAPI.LoadSprite("range.png");
        public static Sprite grange = ModAPI.LoadSprite("grange.png");
        public static Sprite nrange = ModAPI.LoadSprite("nrange.png");
        public static Sprite wrange = ModAPI.LoadSprite("wrange.png");
        public static AudioClip rErase = ModAPI.LoadSound("Audio/rErase.wav");
        public static Texture2D rtrail = ModAPI.LoadTexture("Stands/The Hand Requiem/trail.png");
        public static Sprite Normal = ModAPI.LoadSprite("Stands/Silver Chariot/rapier.png");
        public static Sprite NoBlade = ModAPI.LoadSprite("Stands/Silver Chariot/rapier2.png");
        public static Sprite Blade = ModAPI.LoadSprite("Stands/Silver Chariot/blade.png");
        public static AudioClip d4c = ModAPI.LoadSound("Audio/d4c.wav");
        public static AudioClip cmoon = ModAPI.LoadSound("Audio/cmoon.wav");
        public static Sprite zipper = ModAPI.LoadSprite("zipper.png");
        public static Sprite book = ModAPI.LoadSprite("book.png");
        public static Sprite nut = ModAPI.LoadSprite("nut.png");
        public static Sprite open = ModAPI.LoadSprite("open.png"); 
        public static Sprite Target = ModAPI.LoadSprite("target.png");
        public static Sprite hamon0 = ModAPI.LoadSprite("Icons/hamon0.png");
        public static Sprite hamon1 = ModAPI.LoadSprite("Icons/hamon1.png");
        public static Sprite hamon2 = ModAPI.LoadSprite("Icons/hamon2.png");
        public static Sprite hamon3 = ModAPI.LoadSprite("Icons/hamon3.png");
        public static Sprite hamon4 = ModAPI.LoadSprite("Icons/hamon4.png");
        public static Sprite hamon5 = ModAPI.LoadSprite("Icons/hamon5.png");
        public static Sprite hamon6 = ModAPI.LoadSprite("Icons/hamon6.png");
        public static AudioClip Breathe = ModAPI.LoadSound("Audio/Breathe.wav");
        public static Sprite cbubble = ModAPI.LoadSprite("cbubble.png");
        public static Sprite bigbubble = ModAPI.LoadSprite("bigbubble.png");
        public static Sprite kqclock = ModAPI.LoadSprite("Icons/kqclock.png");
        public static Sprite spin0 = ModAPI.LoadSprite("Icons/spin0.png");
        public static Sprite spin1 = ModAPI.LoadSprite("Icons/spin1.png");
        public static Sprite spin2 = ModAPI.LoadSprite("Icons/spin2.png");
        public static Sprite spin3 = ModAPI.LoadSprite("Icons/spin3.png");
        public static Sprite spin4 = ModAPI.LoadSprite("Icons/spin4.png");
        public static Sprite spin5 = ModAPI.LoadSprite("Icons/spin5.png");
        public static Sprite Ball = ModAPI.LoadSprite("Ball.png");
        public static Sprite Ball2 = ModAPI.LoadSprite("wball.png");
        public static Sprite weight0 = ModAPI.LoadSprite("Icons/weight0.png");
        public static Sprite weight1 = ModAPI.LoadSprite("Icons/weight1.png");
        public static Sprite weight2 = ModAPI.LoadSprite("Icons/weight2.png");
        public static Sprite weight3 = ModAPI.LoadSprite("Icons/weight3.png");
        public static Sprite weight4 = ModAPI.LoadSprite("Icons/weight4.png");
        public static Sprite weight5 = ModAPI.LoadSprite("Icons/weight5.png");
        public static Sprite TWRClock = ModAPI.LoadSprite("Icons/twrclock.png");
        public static Sprite nailspinthing = ModAPI.LoadSprite("nailspin.png");
        public static Sprite OHClock = ModAPI.LoadSprite("Icons/ohclock.png");
        public static AudioClip diary = ModAPI.LoadSound("Audio/diary.wav");
        public static AudioClip pdiary = ModAPI.LoadSound("Audio/pdiary.wav");
        public static Sprite Anubis = ModAPI.LoadSprite("Stands/Anubis/Anubis.png");
        public static Sprite Sheath = ModAPI.LoadSprite("Stands/Anubis/Sheath.png");
        public static Sprite Sheathed = ModAPI.LoadSprite("Stands/Anubis/Sheathed.png");
        public static Sprite Wsheathe = ModAPI.LoadSprite("wsheathe.png");
        public static Sprite Wsheathe2 = ModAPI.LoadSprite("sheathe.png");
        public static Sprite wou0 = ModAPI.LoadSprite("Icons/wou0.png");
        public static Sprite wou1 = ModAPI.LoadSprite("Icons/wou1.png");
        public static Sprite wou2 = ModAPI.LoadSprite("Icons/wou2.png");
        public static Sprite wou3 = ModAPI.LoadSprite("Icons/wou3.png");
        public static Sprite wou4 = ModAPI.LoadSprite("Icons/wou4.png");
        public static Sprite wou5 = ModAPI.LoadSprite("Icons/wou5.png");
        public static AudioClip ac = ModAPI.LoadSound("Audio/ac.wav");
        public static AudioClip reset = ModAPI.LoadSound("Audio/reset.wav");
        public static Sprite eye = ModAPI.LoadSprite("Stands/Made In Heaven/eye.png");
        public static AudioClip tusk = ModAPI.LoadSound("Audio/tusk.wav");
        public static Sprite sgun = ModAPI.LoadSprite("Stands/The Sheriff/gun.png");
        public static Texture2D chain = ModAPI.LoadTexture("Stands/The Sheriff/chain.png");
        public static Sprite moon = ModAPI.LoadSprite("Stands/C-Moon Requiem/moon.png");
        public static Sprite white = ModAPI.LoadSprite("white.png");
        public static AudioClip geq = ModAPI.LoadSound("Audio/gravequip.wav");
        public static AudioClip guneq = ModAPI.LoadSound("Audio/gravunequip.wav");
        public static AudioClip gstart = ModAPI.LoadSound("Audio/gravstart.wav");
        public static AudioClip sprstart = ModAPI.LoadSound("Audio/sprstart.wav");
        public static AudioClip done = ModAPI.LoadSound("Audio/done.wav");
        public static AudioClip gend = ModAPI.LoadSound("Audio/gravend.wav");
        public static AudioClip hom = ModAPI.LoadSound("Audio/hom.wav");
        public static AudioClip rep = ModAPI.LoadSound("Audio/rep.wav");
        public static AudioClip punch = ModAPI.LoadSound("Audio/punch.wav");
        public static AudioClip scr = ModAPI.LoadSound("Audio/scr.wav");
        public static AudioClip scr2 = ModAPI.LoadSound("Audio/2scr.wav");
        public static Sprite Finger = ModAPI.LoadSprite("Stands/Star Platinum/Finger.png");
        public static Sprite Frog = ModAPI.LoadSprite("Frog.png");
        public static Sprite KissIcon = ModAPI.LoadSprite("sticker.png");
        public static AudioClip rtz = ModAPI.LoadSound("Audio/rtz.wav");
        public static AudioClip stick = ModAPI.LoadSound("Audio/stick.wav");
        public static AudioClip peel = ModAPI.LoadSound("Audio/peel.wav");
        public static Sprite eye2 = ModAPI.LoadSprite("eye.png");
        public static Sprite sball = ModAPI.LoadSprite("sball.png");
        public static Sprite bowe = ModAPI.LoadSprite("bowe.png");
        public static Sprite bowl = ModAPI.LoadSprite("bowl.png");
        public static Sprite heart2 = ModAPI.LoadSprite("heart2.png");
        public static AudioClip lt = ModAPI.LoadSound("Audio/lt.wav");
        public static Sprite ltbarrier = ModAPI.LoadSprite("ltbarrier.png");
        public static AudioClip lta = ModAPI.LoadSound("Audio/lta.wav");
        public static AudioClip loop = ModAPI.LoadSound("Audio/loop.wav");
        public static AudioClip dd = ModAPI.LoadSound("Audio/dd.wav");
        public static Sprite box = ModAPI.LoadSprite("box.png");
        public static AudioClip judge = ModAPI.LoadSound("Audio/judge.wav");
        public static Sprite test = ModAPI.LoadSprite("test.png");
        public static Sprite eyeb = ModAPI.LoadSprite("blind.png");
        public static Sprite emer = ModAPI.LoadSprite("emerald.png");
        public static Sprite emers1 = ModAPI.LoadSprite("s1.png");
        public static Sprite emers2 = ModAPI.LoadSprite("s2.png");
        public static Sprite emers3 = ModAPI.LoadSprite("s3.png");
        public static Texture2D splash = ModAPI.LoadTexture("splash.png");
        public static Texture2D rainbow = ModAPI.LoadTexture("rainbow.png");
        public static Texture2D gbbar = ModAPI.LoadTexture("gbtrail.png");
        public static Sprite mask1 = ModAPI.LoadSprite("mask1.png");
        public static Sprite mask2 = ModAPI.LoadSprite("mask2.png");
        public static Sprite mask3 = ModAPI.LoadSprite("mask3.png");
        public static Sprite mask4 = ModAPI.LoadSprite("mask4.png");
        public static Sprite mask5 = ModAPI.LoadSprite("mask5.png");
        public static AudioClip masks = ModAPI.LoadSound("Audio/mask.wav");
        public static Sprite masks1 = ModAPI.LoadSprite("masks1.png");
        public static Sprite masks2 = ModAPI.LoadSprite("masks2.png");
        public static Sprite masks3 = ModAPI.LoadSprite("masks3.png");
        public static Sprite blood0 = ModAPI.LoadSprite("Icons/blood0.png");
        public static Sprite blood1 = ModAPI.LoadSprite("Icons/blood1.png");
        public static Sprite blood2 = ModAPI.LoadSprite("Icons/blood2.png");
        public static Sprite blood3 = ModAPI.LoadSprite("Icons/blood3.png");
        public static Sprite blood4 = ModAPI.LoadSprite("Icons/blood4.png");
        public static Sprite blood5 = ModAPI.LoadSprite("Icons/blood5.png");
        public static Sprite blood6 = ModAPI.LoadSprite("Icons/blood6.png");
        public static AudioClip freeze = ModAPI.LoadSound("Audio/freeze.wav");
        public static AudioClip shatter = ModAPI.LoadSound("Audio/shatter.wav");
        public static AudioClip sting = ModAPI.LoadSound("Audio/sting.wav");
        public static AudioClip snaileds = ModAPI.LoadSound("Audio/snailed.wav");
        public static Sprite shell = ModAPI.LoadSprite("shell.png");
        public static Sprite iron0 = ModAPI.LoadSprite("Icons/iron0.png");
        public static Sprite iron1 = ModAPI.LoadSprite("Icons/iron1.png");
        public static Sprite iron2 = ModAPI.LoadSprite("Icons/iron2.png");
        public static Sprite iron3 = ModAPI.LoadSprite("Icons/iron3.png");
        public static Sprite iron4 = ModAPI.LoadSprite("Icons/iron4.png");
        public static Sprite iron5 = ModAPI.LoadSprite("Icons/iron5.png");
        public static Sprite iron6 = ModAPI.LoadSprite("Icons/iron6.png");
        public static Sprite iron7 = ModAPI.LoadSprite("Icons/iron7.png");
        public static Sprite razor = ModAPI.LoadSprite("razor.png");
        public static Sprite blade = ModAPI.LoadSprite("blade.png");
        public static Sprite kblade = ModAPI.LoadSprite("bladee.png");
        public static AudioClip blues = ModAPI.LoadSound("Audio/blues.wav");
        public static Sprite ddhand = ModAPI.LoadSprite("ddhand.png");
        public static Texture2D rbind = ModAPI.LoadTexture("rbind.png");
        public static Sprite hur = ModAPI.LoadSprite("hur.png");
        public static Texture2D al = ModAPI.LoadTexture("al.png");
        public static Texture2D al2 = ModAPI.LoadTexture("Stands/Silver Chariot/al.png");
        public static Texture2D spe1 = ModAPI.LoadTexture("Stands/Silver Chariot/al1.png");
        public static Texture2D spe2 = ModAPI.LoadTexture("Stands/Silver Chariot/al2.png");
        public static Texture2D spe3 = ModAPI.LoadTexture("Stands/Silver Chariot/al3.png");
        public static Sprite rapier = ModAPI.LoadSprite("Stands/Silver Chariot/rapier.png");
        public static Sprite babag = ModAPI.LoadSprite("Stands/Silver Chariot/babag.png");
        public static Texture2D stringa = ModAPI.LoadTexture("string.png");
        public static Sprite r1 = ModAPI.LoadSprite("ravel1.png");
        public static Sprite r2 = ModAPI.LoadSprite("ravel2.png");
        public static Sprite strip = ModAPI.LoadSprite("strip.png");
        public static AudioClip doppio = ModAPI.LoadSound("Audio/doppio.wav");
        public static Texture2D sdia = ModAPI.LoadTexture("Users/Diavolo/sdia.png");
        public static Sprite sdiah = ModAPI.LoadSprite("Users/Diavolo/diavolohead.png");
        public static Texture2D dia = ModAPI.LoadTexture("Users/Diavolo/diavolo.png");
        public static Sprite birthmark = ModAPI.LoadSprite("birthmark.png");
        public static Sprite sha = ModAPI.LoadSprite("sha.png");
        public static Sprite sha1 = ModAPI.LoadSprite("sha1.png");
        public static Sprite sha3 = ModAPI.LoadSprite("sha3.png");
        public static AudioClip shaa = ModAPI.LoadSound("Audio/sha.wav");
        public static Sprite pmaska = ModAPI.LoadSprite("pmaska.png");
        public static Sprite pmask1 = ModAPI.LoadSprite("pmask1.png");
        public static Sprite pmask2 = ModAPI.LoadSprite("pmask2.png");
        public static Sprite pmask3 = ModAPI.LoadSprite("pmask3.png");
        public static Sprite pmask4 = ModAPI.LoadSprite("pmask4.png");
        public static Sprite pmask5 = ModAPI.LoadSprite("pmask5.png");
        public static AudioClip pmask = ModAPI.LoadSound("Audio/pmask.wav");
        public static Texture2D uf = ModAPI.LoadTexture("uf.png");
        public static Sprite wing = ModAPI.LoadSprite("wing.png");
        public static Texture2D lava= ModAPI.LoadTexture("lavasuit.png");
        public static Sprite h = ModAPI.LoadSprite("h.png");
        public static Sprite scale = ModAPI.LoadSprite("scale.png");
        public static Texture2D karsuf = ModAPI.LoadTexture("Users/Kars/karsuf.png");
        public static Sprite ufhair = ModAPI.LoadSprite("Users/Kars/ufhair.png");
        public static AudioClip cap = ModAPI.LoadSound("Audio/cap.wav");
        public static Sprite capa = ModAPI.LoadSprite("cap.png");
        public static Sprite ctr = ModAPI.LoadSprite("ctr.png");
        public static Sprite ctr2 = ModAPI.LoadSprite("ctr2.png");
        public static Sprite rp = ModAPI.LoadSprite("rp.png");
        public static Sprite rain = ModAPI.LoadSprite("rdrop.png");
        public static Sprite bar = ModAPI.LoadSprite("bar.png");
        public static Sprite shard = ModAPI.LoadSprite("shard.png");
        public static Sprite woueye = ModAPI.LoadSprite("Stands/Wonder Of U/eye.png");
        public static Sprite BarrageSound = ModAPI.LoadSprite("act2Barrage.png");
        public static Sprite BounceSound = ModAPI.LoadSprite("act2Bounce.png");
        public static Sprite HealSound = ModAPI.LoadSprite("act2Heal.png");
        public static Sprite HeatSound = ModAPI.LoadSprite("act2Heat.png");
        public static Sprite KnockbackSound = ModAPI.LoadSprite("act2Knockback.png");
        public static Sprite WooshSound = ModAPI.LoadSprite("act2Woosh.png");
        public static AudioClip act2 = ModAPI.LoadSound("Audio/act2.wav");
        public static Sprite cdfist = ModAPI.LoadSprite("Stands/Crazy Diamond/fist.png");
        public static Sprite act1 = ModAPI.LoadSprite("Stands/Echoes/shell.png");
        public static Sprite sact2 = ModAPI.LoadSprite("Stands/Echoes/act2shell.png");
        public static Sprite hitbox = ModAPI.LoadSprite("dodge.png");
        public static Sprite spr1 = ModAPI.LoadSprite("Icons/sprnormal.png");
        public static Sprite spr2 = ModAPI.LoadSprite("Icons/sprstop.png");
        public static Sprite spr3 = ModAPI.LoadSprite("Icons/sprrewind.png");
        public static Sprite spr4 = ModAPI.LoadSprite("Icons/spraccel.png");
        public static Sprite spr5 = ModAPI.LoadSprite("Icons/sprerase.png");
        public static Sprite sbubble = ModAPI.LoadSprite("sbubble.png");
        public static Sprite butterfly = ModAPI.LoadSprite("butterfly.png");
        public static Sprite skyhigh = ModAPI.LoadSprite("skyhigh.png");
        public static Sprite rod = ModAPI.LoadSprite("rod.png");
        public static AudioClip skystart = ModAPI.LoadSound("Audio/rodmove.wav");
        public static AudioClip skyloop = ModAPI.LoadSound("Audio/skyloop.wav");
        public static Sprite goop = ModAPI.LoadSprite("eyegoop.png");
        public static Sprite goop2 = ModAPI.LoadSprite("eyegoop2.png");
        public static Sprite goop3 = ModAPI.LoadSprite("eyegoop3.png");
        public static Sprite goop4 = ModAPI.LoadSprite("eyegoop4.png");
        public static Sprite goop5 = ModAPI.LoadSprite("eyegoop5.png");
        public static Texture2D ptrail = ModAPI.LoadTexture("ptrail.png");
        public static AudioClip ffshoot = ModAPI.LoadSound("Audio/ffshoot.wav");
        public static Sprite ffgun = ModAPI.LoadSprite("ffgun.png");
        public static AudioClip ff = ModAPI.LoadSound("Audio/ff.wav");
        public static Sprite cup = ModAPI.LoadSprite("cupfill.png");
        public static Sprite ecup = ModAPI.LoadSprite("cup.png");
        public static Sprite foot = ModAPI.LoadSprite("foot.png");
        public static AudioClip act4 = ModAPI.LoadSound("Audio/act4.wav");
        public static Sprite em1 = ModAPI.LoadSprite("em1.png");
        public static Sprite em2 = ModAPI.LoadSprite("em2.png");
        public static Sprite em3 = ModAPI.LoadSprite("em3.png");
        public static Sprite rem1 = ModAPI.LoadSprite("rem1.png");
        public static Sprite SWHat = ModAPI.LoadSprite("Users/Speedwagon/hat.png");
        public static Sprite SWHair = ModAPI.LoadSprite("Users/Speedwagon/hair.png");
        public static Sprite SWHair2 = ModAPI.LoadSprite("Users/Speedwagon/hair2.png");


        public static string ModTag = "<color=#d9caf2>GJMR <color=white>";

        public static bool TimeStopped = false;

        public static bool EpitaphTime = false;

        public static bool TimeSkipped = false;

        public static bool SoulSwapped = false;

        public static bool TimeAccelerated = false;

        public static bool MapFlipped1 = false;

        public static bool MapFlipped2 = false;

        public static bool Reseting = false;

        public static bool AurasEnabled = true;

        public static bool AuraGlowEnabled = true;

        public static Sprite a1 = ModAPI.LoadSprite("1.png");
        public static Sprite a2 = ModAPI.LoadSprite("2.png");
        public static Sprite a3 = ModAPI.LoadSprite("3.png");
        public static Sprite a4 = ModAPI.LoadSprite("4.png");

        public static Sprite time1 = ModAPI.LoadSprite("timestop/1.png");
        public static Sprite time2 = ModAPI.LoadSprite("timestop/2.png");
        public static Sprite time3 = ModAPI.LoadSprite("timestop/3.png");
        public static Sprite time4 = ModAPI.LoadSprite("timestop/4.png");
        public static Sprite time5 = ModAPI.LoadSprite("timestop/5.png");
        public static Sprite time6 = ModAPI.LoadSprite("timestop/6.png");
        public static Sprite time7 = ModAPI.LoadSprite("timestop/7.png");
        public static Sprite time8 = ModAPI.LoadSprite("timestop/8.png");
        public static Sprite time9 = ModAPI.LoadSprite("timestop/9.png");
        public static Sprite time10 = ModAPI.LoadSprite("timestop/10.png");
        public static Sprite time11 = ModAPI.LoadSprite("timestop/11.png");
        public static Sprite time12 = ModAPI.LoadSprite("timestop/12.png");
        public static Sprite time13 = ModAPI.LoadSprite("timestop/13.png");
        public static Sprite time14 = ModAPI.LoadSprite("timestop/14.png");
        public static Sprite time15 = ModAPI.LoadSprite("timestop/15.png");
        public static Sprite time16 = ModAPI.LoadSprite("timestop/16.png");



        public static void Main()
        {
            Mod.TimeAccelerated = false;
             ModAPI.OnItemSpawned += (sender, obj) =>
            {
                GameObject gameObject = obj.Instance;

                if (Mod.TimeAccelerated)
                {
                  if (gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>())
                {
                    foreach (var limbs in gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                  limbs.gameObject.AddComponent<Jojojopjojojojojojojojojojojojoj>();
                        }
                }
                else
                {
                  gameObject.AddComponent<Jojojopjojojojojojojojojojojojoj>();
                }
                }

                if (Mod.Reseting)
                {
                  if (gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>())
                {
                  gameObject.transform.root.gameObject.AddComponent<UniDie>();
                }
                }



                if (Mod.TimeStopped)
                {
                  foreach (var item in GameObject.FindObjectsOfType<Timestop>())
                    {
                      if (item.gameObject.GetComponent<Timestop>().Enabled)
                      {
                        if (gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>())
                {
                    foreach (var limbs in gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<Timestopped>();
                          limbs.gameObject.GetComponent<Timestopped>().Length = item.gameObject.GetComponent<Timestop>().LengthInRealTime;
                        }
                }
                else
                {
                  gameObject.AddComponent<Timestopped>();
                  gameObject.GetComponent<Timestopped>().Length = item.gameObject.GetComponent<Timestop>().LengthInRealTime;
                }
                      }
                    }
                }
            };

            		CategoryBuilder.Create("GJJMR", "Contains all items from Generic Jojo Mod Remastered", ModAPI.LoadSprite("thumb.png"));
                ModAPI.RegisterLiquid("REGENJUICE", new Regenjuice());
                ModAPI.RegisterLiquid("FFREGENJUICE", new FFRegenjuice());
                ModAPI.RegisterLiquid("ACIDJUICE", new Acidjuice());
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "diavolo",
        DescriptionOverride = "'In order to grow, we must defeat the mistakes of our past.'\n Interact with chest to spawn King Crimson",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Diavolo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Diavolo/diavolo.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>king crimson");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.red;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Diavolo/Manga.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Manga";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.3f, 0f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Diavolo/blue_diavolo.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Diavolo/diavoloheadblue.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 1f, 0.002f);
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Diavolo/diavolohead.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "king crimson",
        DescriptionOverride = "Stand of Diavolo\n Interact with head to Erase Time \n Interact with chest to Skip Time",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/King Crimson/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/King Crimson/kingcrimson.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            upper.gameObject.AddComponent<Skip>();

                                GameObject tank = GameObject.Instantiate(ModAPI.FindSpawnable("Rod").Prefab);
                        tank.transform.SetParent(head.gameObject.transform);
            tank.GetComponent<SpriteRenderer>().sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            tank.GetComponent<SpriteRenderer>().sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            tank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/King Crimson/epitaph.png");
                        tank.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        tank.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            tank.FixColliders();
                    tank.transform.position = head.gameObject.transform.position;
                    tank.transform.eulerAngles = head.gameObject.transform.eulerAngles;
                    tank.gameObject.AddComponent<FixedJoint2D>();
                    tank.gameObject.GetComponent<FixedJoint2D>().connectedBody = head.gameObject.gameObject.GetComponent<Rigidbody2D>();
                    head.gameObject.AddComponent<Epitaph>();
                    tank.gameObject.AddComponent<IgnoreTimeSkip>(); 
                            tank.transform.localPosition = new Vector3(-0.1f, 0f);
                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = tank.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/King Crimson/kingcrimsonpurple.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Stands/King Crimson/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.6f, 0f, 1f, 0.002f); 
                        }
                        if (Instance.transform.root.transform.localScale.x < 0)
                            {
                            tank.transform.localScale = new Vector3(-tank.transform.localScale.x, tank.transform.localScale.y, tank.transform.localScale.z);
                            }

                            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/King Crimson/neck.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "dio",
        DescriptionOverride = "'Oh? You're approaching me?'\n Interact with chest to spawn The World",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Dio/dio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the world");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;
            
            arm2.gameObject.AddComponent<Vampire>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<VampRegen>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Dio/p6.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Part 6";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Dio/oh.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Light Novel"; 
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(1f, 1f, 0.4f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/Dio/z.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat4 = ModAPI.LoadSprite("Users/Dio/zh.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Zarythe"; 
                          limbs.gameObject.GetComponent<SkinChanger>().color3 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin4 = ModAPI.LoadTexture("Users/Dio/toy_dio.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat5 = ModAPI.LoadSprite("Users/Dio/toy_diohair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin4Name = "Alt Palette"; 
                          limbs.gameObject.GetComponent<SkinChanger>().color4 = new Color(1f, 0.7f, 0f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Dio/diohair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "straitzo",
        DescriptionOverride = "'I, Straizo will show no mercy.'\n Interact with back hand to toggle blood sucking and stab someone, then activate the hand to suck their blood and increase the blood bar. Abilities are unlocked as the blood bar levels up, such as freezing, stingy eyes, zombie creation and head seperation.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Straitzo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Straitzo/st.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            arm2.gameObject.AddComponent<Vampire>();


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Straitzo/hair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "heaven ascension dio",
        DescriptionOverride = "'Reality itself, bend to my will'\n Interact with chest to spawn The World Over Heaven",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Heaven Ascension Dio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Heaven Ascension Dio/had.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the world over heaven");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                          limbs.gameObject.AddComponent<UPillarmenRegen>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Heaven Ascension Dio/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Heaven Ascension Dio/h2.png");
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Heaven Ascension Dio/hair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "heaven ascension Jotaro",
        DescriptionOverride = "'So, this is Heaven?'\n Interact with chest to spawn Star Platinum Over Heaven",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Heaven Ascension Jotaro/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Heaven Ascension Jotaro/haj.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum over heaven");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                          limbs.gameObject.AddComponent<UPillarmenRegen>();
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Heaven Ascension Jotaro/hat.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "diego",
        DescriptionOverride = "'I will stand above that flock of pigeons and I will control them!'\n Interact with chest to spawn The World Alternate Universe",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Diego/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Diego/diego.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Diego/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.7f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Diego/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Diego/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Diego/h3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/Diego/toy_diego.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Alt Palette 3";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat4 = ModAPI.LoadSprite("Users/Diego/toy_diego_hat.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color3 = new Color(0.4f, 1f, 0.4f, 0.002f); 
                        }

                        upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the world: alternate universe");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Diego/hat.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "diego (scary monsters)",
        DescriptionOverride = "'The one who was victorious was… me!'\n Interact with chest to spawn Scary Monsters",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Diego/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Diego/sm.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>scary monsters");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.cyan;


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Diego/hat.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Users/Diego/tail.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "shadow dio",
        DescriptionOverride = "'This might be called fate... a fate I must be rid of, a destiny I must erase.'\n Interact with chest to spawn Shadow The World",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dio/sthumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Dio/sdio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            
            arm2.gameObject.AddComponent<Vampire>();

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>shadow the world");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<VampRegen>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Dio/sdio2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "HFTF";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.7f, 0f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Dio/sdiohair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "dio (part 1)",
        DescriptionOverride = "'I reject my humanity, Jojo!'\n Interact with back hand to toggle blood sucking and stab someone, then activate the hand to suck their blood and increase the blood bar. Abilities are unlocked as the blood bar levels up, such as freezing, stingy eyes, zombie creation and head seperation.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dio/1thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Dio/p1.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            
            arm2.gameObject.AddComponent<Vampire>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<VampRegen>();
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Dio/p1hair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "young dio",
        DescriptionOverride = "'It was I, Dio!'",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dio/ythumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Dio/yd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Dio/p1hair.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the world",
        DescriptionOverride = "Stand of Dio\n Interact with chest to Stop Time, interact with hands to launch knifes (ability can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The World/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var skin = ModAPI.LoadTexture("Stands/The World/theworld.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            upper.gameObject.AddComponent<Timestop>();
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<TWabilities>();
            arm2.gameObject.AddComponent<TWabilities>();


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/The World/z.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Zarythe";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/The World/zh.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The World/theworldhead.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/The World/tank.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = middle.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/The World/mid.png");
            breaSprite3.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/The World/low.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

             foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }
            


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "shadow the world",
        DescriptionOverride = "Stand of Shadow Dio\n Interact with chest to Stop Time",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The World/sthumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The World/stw.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.AddComponent<Mandom2>();
            arm1.gameObject.AddComponent<TWabilities>();
            arm2.gameObject.AddComponent<TWabilities>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.transform.root.localScale *= 0.992f;
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("LowerBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The World/head.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;                         
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1; 


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the world over heaven",
        DescriptionOverride = "Stand of Heaven Ascension Dio\n Interact with chest to Stop Time\n Interact with front hand to change an object you are pointing at to an alternate universe varient (ability can be changed in context menu)\n Interact back hand to smite whatever object you are pointing at",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The World OH/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The World OH/twoh.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            upper.gameObject.AddComponent<OHTimestop>();
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm2.gameObject.AddComponent<OHLightning>();
            arm1.gameObject.AddComponent<Ohabilities>();


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                        }

                  var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The World OH/helm.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/The World OH/tank.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = middle.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/The World OH/mid.png");
            breaSprite3.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/The World OH/low.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "star platinum over heaven",
        DescriptionOverride = "Stand of Heaven Ascension Jotaro\n Interact with chest to Stop Time\n Interact with front hand to change an object you are pointing at to an alternate universe varient (ability can be changed in context menu)\n Interact back hand to smite whatever object you are pointing at",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Star Platinum OH/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Star Platinum OH/spoh.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");


            upper.gameObject.AddComponent<OHTimestop>();
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm2.gameObject.AddComponent<OHLightning>();
            arm1.gameObject.AddComponent<Ohabilities>();


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<IgnoreOHTimestop>();
                        }

                  var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum OH/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Star Platinum/scarf.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = fl2.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot.png");
            breaSprite3.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = l2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot.png");
            breaSprite4.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder + 1;


            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Star Platinum OH/robe.png");
            breaSprite5.sortingLayerName = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = ar1.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Star Platinum OH/arm.png");
            breaSprite6.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = ar2.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Star Platinum OH/arm.png");
            breaSprite7.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("FrontArm").Find("LowerArmFront"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = ar1.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm2.png");
            breaSprite8.sortingLayerName = arm1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = arm1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea9 = new GameObject("brea9");
                        brea9.transform.SetParent(Instance.transform.Find("BackArm").Find("LowerArm"));
                        brea9.transform.localPosition = new Vector3(0f, 0f);
                        brea9.transform.localScale = ar2.transform.localScale;
                        var breaSprite9 = brea9.AddComponent<SpriteRenderer>();
                        breaSprite9.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm2.png");
            breaSprite9.sortingLayerName = arm2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite9.sortingOrder = arm2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the world: alternate universe",
        DescriptionOverride = "Stand of Diego\n Interact with chest to Stop Time, interact with hands to launch knifes (ability can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The World Alternate Universe/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The World Alternate Universe/twau.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.GetComponent<Timestop>().Length = 5;
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<TWabilities>();
            arm2.gameObject.AddComponent<TWabilities>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/The World Alternate Universe/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/The World Alternate Universe/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.4f, 0.7f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Stands/The World Alternate Universe/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Stands/The World Alternate Universe/h3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.3f, 0.2f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The World Alternate Universe/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/The World Alternate Universe/tank.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = middle.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/The World Alternate Universe/mid.png");
            breaSprite3.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/The World Alternate Universe/low.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "josuke",
        DescriptionOverride = "'What did you just say about my hair?'\n Interact with chest to spawn Crazy Diamond\n Activate head while Crazy Diamond is summoned to enter Rage Mode",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Josuke/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Josuke/josuke.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>crazy diamond");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0f, 0.7f, 1f);

            head.gameObject.AddComponent<Hair>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Josuke/josukehair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            head.gameObject.GetComponent<Hair>().MadHairObject = brea;

                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Josuke/josukemanga.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Josuke/josukehairmanga.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Manga";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.7f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Josuke/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Part 6";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.7f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/Josuke/4.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Damaged";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(1f, 0f, 0.4f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "crazy diamond",
        DescriptionOverride = "Stand of Josuke\n Punch someone to heal them (powers toggleable in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Crazy Diamond/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Crazy Diamond/crazydiamond.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<DiamondChanger>();
                          limbs.gameObject.GetComponent<DiamondChanger>().Skin = ModAPI.LoadTexture("Stands/Crazy Diamond/2.png");
                          limbs.gameObject.GetComponent<DiamondChanger>().Arms2 = ModAPI.LoadSprite("Stands/Crazy Diamond/arm2.png");
                          limbs.gameObject.GetComponent<DiamondChanger>().Balls2 = ModAPI.LoadSprite("Stands/Crazy Diamond/balls2.png");
                          limbs.gameObject.GetComponent<DiamondChanger>().Hat2 = ModAPI.LoadSprite("Stands/Crazy Diamond/head2.png");
                          limbs.gameObject.GetComponent<DiamondChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<DiamondChanger>().color1 = new Color(1f, 1f, 0f, 0.002f); 
                        }

            head.gameObject.AddComponent<cdclock>();

            arm1.gameObject.AddComponent<CD>();
            arm2.gameObject.AddComponent<CD>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Crazy Diamond/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Crazy Diamond/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Crazy Diamond/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;


            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Crazy Diamond/myballs.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "pucci",
        DescriptionOverride = "'In the name of God, I will smite you!'\n Interact with chest to spawn Whitesnake",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Pucci/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Pucci/pucci.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>whitesnake");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;
            

                       var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Pucci/puccirobe.png");
            breaSprite.sortingLayerName = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<PucciSkinChanger>();
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin = ModAPI.LoadTexture("Users/Pucci/2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Pucci/robe2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().SkinName = "Anime";
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Pucci/3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Pucci/robe3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2Name = "Alt Pallete";
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "pucci (c-moon)",
        DescriptionOverride = "'Our Father, who art in Heaven. I beseech you to lead and guide me! I ask you to watch over me, so I may not walk down the wrong path! It is to your very will that I shall dedicate myself!'\n Interact with chest to spawn C-Moon",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Pucci/thumb3.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Pucci/pucci.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>c-moon");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 0f, 1f);
            

                       var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Pucci/puccirobe.png");
            breaSprite.sortingLayerName = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<PucciSkinChanger>();
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin = ModAPI.LoadTexture("Users/Pucci/2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Pucci/robe2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().SkinName = "Anime";
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Pucci/3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Pucci/robe3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2Name = "Alt Pallete";
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "pucci (made in heaven)",
        DescriptionOverride = "'The time for Heaven has finally arrived..'\n Interact with chest to spawn Made In Heaven",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Pucci/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Pucci/pucci.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>made in heaven");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 1f, 0.8f, 1f);

                    var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Pucci/puccirobe.png");
            breaSprite.sortingLayerName = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<PucciSkinChanger>();
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin = ModAPI.LoadTexture("Users/Pucci/2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Pucci/robe2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().SkinName = "Anime";
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Pucci/3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Pucci/robe3.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin2Name = "Alt Pallete";
                        }
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "pocoloco",
        DescriptionOverride = "'I proclaim, once I pass you, you will never be able to take the lead from me, Pocoloco.'\n Interact with chest to spawn Hey Ya",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Pocoloco/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Pocoloco/pocoloco.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>hey ya");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                   var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Pocoloco/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "hey ya",
        DescriptionOverride = "Stand of Pocoloco. Activate head to grant the user luck, making them automatically dodge oncoming hits and objects.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Hey Ya/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Hey Ya/heyya.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            upper.gameObject.AddComponent<Mandom3>();

            head.gameObject.AddComponent<Luck>();

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.transform.root.localScale *= 0.94f;
                          if (limbs.gameObject.name.Contains("LowerLeg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Hey Ya/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "whitesnake",
        DescriptionOverride = "Stand of Pucci\n Interact with front hand to Spawn a disc, which can store memories or stands depending on if their inserted into the head or chest.\nActivate head to shoot acid.\nActivate back hand to spawn a Control Disc, which can have a command written into it via the context menu.\nActivate the chest to transform into the nearest person.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Whitesnake/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Whitesnake/whitesnake.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            head.gameObject.AddComponent<Spit>();
            arm1.gameObject.AddComponent<StandDisk>();
            arm2.gameObject.AddComponent<WsAbilities>();
            upper.gameObject.AddComponent<Illusion>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Whitesnake/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Whitesnake/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallet";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.8f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Whitesnake/whitesnakehelm.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Whitesnake/lower.png");
            breaSprite2.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "whitesnake ultimate",
        DescriptionOverride = "Stand of Kars\nActivate hands to spawn an Ultimate Stand Disc, which acts as a normal stand disc but will make ultimate stands, granting them extra powers(can be changed to normal stand disc in power menu)\nTouch any disc with its back hand to transport it in and out of the Disc Dimension\nActivate chest to go in an out of the Disc Dimension.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Whitesnake Ultimate/wu.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<WsUAbilities>();
            arm2.gameObject.AddComponent<DiscTake>();
            upper.gameObject.AddComponent<DiscDimension>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Whitesnake Ultimate/lower.png");
            breaSprite2.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "giorno",
        DescriptionOverride = "'I, Giorno Giovanna, have a dream'\n Interact with chest to spawn Golden Experience",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Giorno/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Giorno/giorno.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>golden experience");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Giorno/giornohair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Giorno/bossgiorno.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Mob Boss";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Giorno/gogo_giorno.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Giorno/gogo_giorno_hair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.3f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/Giorno/young.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Young";
                          limbs.gameObject.GetComponent<SkinChanger>().color3 = new Color(1f, 0f, 1f, 0.002f); 
                        }
                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "golden experience",
        DescriptionOverride = "Stand of Giorno\n Punch someone to heal them (abilities can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Golden Experience/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Golden Experience/golden experience.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Golden Experience/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Golden Experience/chest_beetle.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Golden Experience/wing_shoulder.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Golden Experience/wing_shoulder.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = ar2.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Golden Experience/lower.png");
            breaSprite5.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            arm1.gameObject.AddComponent<GeHeal>();
            arm2.gameObject.AddComponent<GeHeal>();

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 

    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the hand",
        DescriptionOverride = "Stand of Okuyasu\n touch something with your back hand to erase it",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The Hand/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The Hand/the hand.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm2.gameObject.AddComponent<Erasure>();

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "requiem arrow",
                    DescriptionOverride = "Evolves worthy stands",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("req.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.01f, true, false),
                        };
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("reqarrow.png");
        Instance.AddComponent<RequiemArrow>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "jesusvideo",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("req.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("reqarrow.png");
        Instance.AddComponent<jesusvideo>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "heavenvideo",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("req.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("reqarrow.png");
        Instance.AddComponent<heavenvideo>();
        Instance.layer = 0;
        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = "wouvideo",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("req.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("reqarrow.png");
        Instance.AddComponent<wouvideo>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Soap"),
                    NameOverride = ModTag + "golden rectangle",
                    DescriptionOverride = "Evolves Tusk Act 1 into Act 2, Soft And Wet into Soft And Wet: Go Beyond and is 1 of the items needed to evolve Tusk Act 3 into Act 4.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("recthumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("goldrec.png");
        Instance.AddComponent<GoldRect>();
        Instance.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("VeryBright");
        Instance.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.1f);
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "saints corpse eye",
                    DescriptionOverride = "Grants spin users SCAN and grants non spin users Dark Determination by inserting it into their head.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("eyet.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Human");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("eye.png");
        Instance.AddComponent<CorpseEye>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "saints corpse heart",
                    DescriptionOverride = "Evolves D4C into D4C: Love Train by inserting it into the users chest, and is 1 of the needed items to evolve Tusk: Act 3 into Act 4.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("heartt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Human");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("heart.png");
        Instance.AddComponent<Heart>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "locacaca",
                    DescriptionOverride = "After hitting 2 stand users, activating the fruit will create a fusion of both the humans and stands. Works with anyone who has a stand!",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("roka.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Soft");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("loca.png");
        Instance.AddComponent<Loca>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = ModTag + "stone mask",
                    DescriptionOverride = "Makes the wearer become a vampire",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("maskt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("mask.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<Mask>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = ModTag + "Global Aura Modifier",
                    NameToOrderByOverride = "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!",
                    DescriptionOverride = "Modifies auras from the Generic Jojo Mod Remastered mod",
                    CategoryOverride = ModAPI.FindCategory("Entities"),
                    ThumbnailOverride = ModAPI.LoadSprite("gm.png"),
                    AfterSpawn = (Instance) =>
                    {
                      Instance.AddComponent<auramod>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "red stone of aja",
                    DescriptionOverride = "Needs to be inserted into the Pillarmen Mask for it to function.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("ajat.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("aja.png");
        Instance.AddComponent<AjaStone>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Soap"),
                    NameOverride = ModTag + "water cup",
                    DescriptionOverride = "Can be inserted into a pool of water and then given to a host of FF to heal them.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("watert.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("cup.png");
        Instance.AddComponent<cupbehaviour>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = ModTag + "pillarmen mask",
                    DescriptionOverride = "Will turn the user of it into the Ultimate Lifeform. Requires the Red Stone of Aja to function.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("pmaskt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("pmask.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<UltMask>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Mirror"),
                    NameOverride = ModTag + "stand disc",
                    DescriptionOverride = "Can store stands",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("disc.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Whitesnake/disk.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<standisk>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "dios diary",
                    DescriptionOverride = "Makes worthy stands achieve Heaven by having the user hold it and using the book",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("diarythumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                      var properties = ModAPI.FindPhysicalProperties("Plastic");
        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("diary.png");
        Instance.AddComponent<Diary>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = ModTag + "twrknife",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("knife.png");
        Instance.AddComponent<IgnoreTimestop>();
        Instance.AddComponent<Knife>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Knife"),
                    NameOverride = ModTag + "otwrknife",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ohknife.png");
        Instance.AddComponent<IgnoreTimestop>();
        Instance.AddComponent<Knife>();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "caesars headband",
                    DescriptionOverride = "Makes the wearer learn Bubble Hamon",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Users/Caesar/hthumb.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("headband.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<Headband>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "gyros hat",
                    DescriptionOverride = "Makes the wearer learn Gyro's Spin",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Users/Gyro/thumb2.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("gyrohat.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<GyroHat>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "mikitakas hair",
                    DescriptionOverride = "Makes the wearer become an Alien",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Users/Mikitaka/hairthumb.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Plastic");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("mhair.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<sillyalienhair>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "johnnys hat",
                    DescriptionOverride = "Makes the wearer learn Nail Spin",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Users/Johnny/thumb2.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("johnnyhat.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<JohnnyHat>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "zeppelis hat",
                    DescriptionOverride = "Makes the wearer learn Ripple Hamon",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Users/Will/hatt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("hat.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.AddComponent<Hat>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "stand arrow",
                    DescriptionOverride = "Gives the person a random stand if they are worthy (stand can be changed in the context menu)",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("arrowt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.01f, true, false),
                        };
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("arrow.png");
        Instance.AddComponent<Arrow>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Rod"),
                    NameOverride = ModTag + "deedeedeedeedeeznuts",
                    DescriptionOverride = "FOR BOW WOOOOOOOOAAAAAAAAAAAAAW",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("arrowt.png"),
                    AfterSpawn = (Instance) =>
                    {
     var properties = ModAPI.FindPhysicalProperties("Weapon");
                        properties.Sharp = true;
                        properties.SharpAxes = new SharpAxis[]
                        {
                            new SharpAxis(Vector2.right, 0f, 0.01f, true, false),
                        };
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("arrow2.png");
        Instance.AddComponent<Arrow>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crossbow"),
                    NameOverride = ModTag + "bow and arrow",
                    DescriptionOverride = "Shoots stand arrows, has to be loaded",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("bawt.png"),
                    AfterSpawn = (Instance) =>
                    {
              Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("bowe.png");
              Instance.AddComponent<Bow>();
              Instance.GetComponent<ProjectileLauncherBehaviour>().projectileAsset = ModAPI.FindSpawnable("this item does not exist the projectile is empty until loaded!!!");
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Sword"),
                    NameOverride = ModTag + "anubis",
                    DescriptionOverride = "When picked up by a person, they become the user of Anubis\n move quickly with Anubis and hit someone to dismember the victim's limbs",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Stands/Anubis/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Anubis/Sheathed.png");
        Instance.AddComponent<Anubis>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Lance"),
                    NameOverride = ModTag + "anubis2",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory("     "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Anubis/Anubis.png");
        Instance.GetComponent<PhysicalBehaviour>().MakeWeightless();
        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
        Instance.AddComponent<anubiscut>();
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "dios bone",
        DescriptionOverride = "If healed, will become Green Baby",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dio/boner.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("dbone.png");
            var flesh = ModAPI.LoadTexture("dbone.png");
            var bone = ModAPI.LoadTexture("dbone.png");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (!limbs.gameObject.name.Contains("LowerLegFront"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          limbs.Health = -100f;
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[1];
                          limbs.gameObject.AddComponent<Bone>();
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Insulator"),
                    NameOverride = ModTag + "flag",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory("   "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/D4C/flag1.png");
        Instance.transform.localScale *= 3f;
        GameObject tank = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                        tank.transform.SetParent(Instance.transform);
                        tank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/D4C/flag2.png");
                        Instance.FixColliders();
                        tank.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        tank.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            tank.FixColliders();
                    tank.transform.position = Instance.transform.position;
                    tank.transform.eulerAngles = Instance.transform.eulerAngles;
                    tank.gameObject.layer = 0;
                    tank.gameObject.AddComponent<HingeJoint2D>();
                    tank.gameObject.GetComponent<HingeJoint2D>().connectedBody = Instance.gameObject.GetComponent<Rigidbody2D>();
                            tank.transform.localPosition = new Vector3(0.18f, 0f);
                            tank.gameObject.GetComponent<HingeJoint2D>().anchor = new Vector3(0.03f, 0f);
                        var Poop = Instance.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = tank.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = Instance.gameObject.GetComponentsInChildren<Collider2D>();
                        if (Instance.transform.root.transform.localScale.x < 0)
                            {
                            tank.transform.localScale = new Vector3(-tank.transform.localScale.x, tank.transform.localScale.y, tank.transform.localScale.z);
                            }
                            GameObject tank2 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                        tank2.transform.SetParent(Instance.transform);
                        tank2.gameObject.layer = 0;
                        tank2.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/D4C/flag3.png");
                        tank2.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        tank2.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                            tank2.FixColliders();
                    tank2.transform.position = Instance.transform.position;
                    tank2.transform.eulerAngles = tank.transform.eulerAngles;
                    tank2.gameObject.AddComponent<HingeJoint2D>();
                    tank2.gameObject.GetComponent<HingeJoint2D>().connectedBody = tank.gameObject.GetComponent<Rigidbody2D>();
                            tank2.transform.localPosition = new Vector3(0.29f, 0f);
                            tank2.gameObject.GetComponent<HingeJoint2D>().anchor = new Vector3(0.06f, 0f);
                        var Poop2 = Instance.gameObject.AddComponent<NoCollide>();
                        Poop2.NoCollideSetA = tank2.GetComponentsInChildren<Collider2D>();
                        Poop2.NoCollideSetB = Instance.gameObject.GetComponentsInChildren<Collider2D>();
                        if (Instance.transform.root.transform.localScale.x < 0)
                            {
                            tank2.transform.localScale = new Vector3(-tank2.transform.localScale.x, tank2.transform.localScale.y, tank2.transform.localScale.z);
                            }
                            tank2.transform.localScale *= 3f;
                            tank.transform.localScale *= 3f;
                    }
                }
            );
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "golden experience requiem",
        DescriptionOverride = "Stand of Giorno\nAbilites can be changed in the context menu for both the chest and arms.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Golden Experience Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Golden Experience Requiem/golden experience requiem.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");



            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<GERARMS>();
            arm2.gameObject.AddComponent<GERARMS>();
            upper.gameObject.AddComponent<GERCHEST>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Golden Experience Requiem/head.png");
                        breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
                        breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Golden Experience Requiem/golden_experience_requiem_white.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Golden Experience Requiem/ger_white_head.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.8f, 1f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "kakyoin",
        DescriptionOverride = "'No one can just deflect the emerald splash?'\n Interact with chest to spawn Hierophant Green",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Kakyoin/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Kakyoin/kakyoin.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>hierophant green");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.green;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Kakyoin/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Kakyoin/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Dream World";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Kakyoin/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Kakyoin/4.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Part 4";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Kakyoin/4h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 1f, 0.002f); 
                        }
                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "sale",
        DescriptionOverride = "'If I go all-out with my Stand, Kraft Work, it ain't a challenge for me to swat your bullets down.'\n Interact with chest to spawn Kraft Work",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Sale/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Sale/sale.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>kraft work");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.red;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Sale/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Sale/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Sale/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0.8f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Sale/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Pallete 2";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Sale/3h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 0.6f, 0.002f); 
                        }

                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "melone",
        DescriptionOverride = "'DI MOLTO!'\n Interact with chest to spawn Baby Face",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Melone/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Melone/melone.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>baby face");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Melone/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
     ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "rai",
        DescriptionOverride = "'The priorities here are protecting me is first... then your own life comes second.'\n Interact with chest to Doggy Style",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Rai/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Rai/rai.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>doggy style");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Rai/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "doggy style",
        DescriptionOverride = "Stand Of Rai\nActivate hands to shoot out a string anchor, which can latch onto objects or be free standing. If the anchor hits an object, pointing at another object will tie it to that object.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Doggy Style/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Doggy Style/ds.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
             var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<StringShoot>();
            arm2.gameObject.AddComponent<StringShoot>();
            arm1.gameObject.GetComponent<StringShoot>().doggy = true;
            arm2.gameObject.GetComponent<StringShoot>().doggy = true;

            middle.gameObject.AddComponent<Barrage>();



                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                             limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                             limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("UpperArm"))
                          {
                            limbs.transform.localScale = new Vector3(1.1f, 1.4f);
                          }
                          if (limbs.gameObject.name.Contains("LowerArm"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y - 0.18f, limbs.transform.position.z);
                            limbs.transform.localScale = new Vector3(1.2f, 1.4f);
                          }
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "baby face",
        DescriptionOverride = "Stand Of Melone\n Touch someone and activate its hands to make a Junior from them. Junior can dismember limbs by touching them and activating his hands.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Baby Face/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Baby Face/climbs.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");

            head.gameObject.AddComponent<BabyFace>();

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = middle.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Baby Face/computer.png");
            breaSprite7.sortingLayerName = middle.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = middle.GetComponent<SpriteRenderer>().sortingOrder + 1;


            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.96f;
                        }

                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y + 0.4f, limbs.transform.position.z);
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y + 0.4f, limbs.transform.position.z);
                          }
                          if (limbs.gameObject.name.Contains("Arm"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y - 0.21f, limbs.transform.position.z);
                          }
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "junior",
        DescriptionOverride = "Can dismember things by touching them and activating its hand",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Baby Face/jrthumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Baby Face/bf.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
             var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<CubeTouch>();
            arm2.gameObject.AddComponent<CubeTouch>();

            middle.gameObject.AddComponent<Barrage>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.97f;
                        }

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Baby Face/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Baby Face/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Baby Face/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "speedwagon",
        DescriptionOverride = "'I was raised in squalor, and I've seen a lot of lowlifes. My nose knows the difference between good and bad.'\n Activate head to toss his hat, and activate his back hand to shoot a barrage of bullets.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Speedwagon/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Speedwagon/sw.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            head.gameObject.AddComponent<HatShoot>();
            person.Limbs[13].gameObject.AddComponent<POWPOW>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Speedwagon/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Slider"),
                    NameOverride = "emeraldsplashbar",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                      Instance.transform.Find("Bottom connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Instance.transform.Find("Bottom connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Instance.transform.Find("Bottom connector").gameObject.layer = 0;
                      Instance.transform.Find("Top connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Instance.transform.Find("Top connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Instance.transform.Find("Top connector").gameObject.layer = 0;
                      var trailrenderer = Instance.GetComponent<LineRenderer>();
                      trailrenderer.startColor = new Color32(255, 255, 255, 255);
                      trailrenderer.endColor = new Color32(255, 255, 255, 255);
                      Material material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            material.mainTexture = Mod.splash;
                            material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                            trailrenderer.material = material;
                      trailrenderer.sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Slider"),
                    NameOverride = "gbbar",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                      Instance.transform.Find("Bottom connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Instance.transform.Find("Bottom connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Instance.transform.Find("Bottom connector").gameObject.layer = 0;
                      Instance.transform.Find("Top connector").gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                      Instance.transform.Find("Top connector").gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                      Instance.transform.Find("Top connector").gameObject.layer = 0;
                      var trailrenderer = Instance.GetComponent<LineRenderer>();
                      trailrenderer.startColor = new Color32(255, 255, 255, 255);
                      trailrenderer.endColor = new Color32(255, 255, 255, 255);
                      Material material = new Material(ModAPI.FindMaterial("Sprites-Default"));
                            material.mainTexture = Mod.gbbar;
                            material.mainTexture.wrapMode = TextureWrapMode.Repeat;
                            trailrenderer.material = material;
                      trailrenderer.sortingOrder = Instance.GetComponent<SpriteRenderer>().sortingOrder = 1;
                    }
                }
            );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "hierophant green",
        DescriptionOverride = "Stand of Kakyoin\n Interact with hands to use the Emerald Splash\n interact with head to summon an Emerald Barrier",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Hierophant Green/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Hierophant Green/hierophant green.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            head.gameObject.AddComponent<barrier>();
            arm1.gameObject.AddComponent<Emerald>();
            arm2.gameObject.AddComponent<Emerald>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Hierophant Green/hierophant_Purple.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Hierophant Green/b.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Part 4";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 1f, 1f, 0.002f); 
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "kraft work",
        DescriptionOverride = "Stand of Sale\n Interact with hands to use the Emerald Splash\n Touch something and activate its hands to lock it, punch any locked object to add energy to it and touch and activate its hands on a locked object to unlock it.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Kraft Work/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Kraft Work/kw.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<KraftTouch>();
            arm2.gameObject.AddComponent<KraftTouch>();
            GameObject.Destroy(arm1.gameObject.GetComponent<GripBehaviour>());
            GameObject.Destroy(arm2.gameObject.GetComponent<GripBehaviour>());
            

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Kraft Work/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.7f, 0.7f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Stands/Kraft Work/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(1f, 0f, 1f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "king crimson requiem",
        DescriptionOverride = "Stand of Diavolo\n Interact with head to Erase Time\n Interact with hand whilst pointing at someone to put them in a cutscene",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/King Crimson Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/King Crimson Requiem/king crimson requiem.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<Epitaph>(); 
            head.gameObject.GetComponent<Epitaph>().Length = 30f;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                        }

            arm1.gameObject.AddComponent<KCR>();
            arm2.gameObject.AddComponent<KCR>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/King Crimson Requiem/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "soft and wet",
        DescriptionOverride = "Stand of Josuke\n Interact with hands to shoot bubbles (Can change what aspect they take/affect they have in the context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Soft And Wet/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Soft And Wet/softandwet.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var upper = Instance.transform.Find("Body").Find("UpperBody");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<Bubble>();
            arm2.gameObject.AddComponent<Bubble>();

              

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/lower.png");
            breaSprite.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = fl2.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/leg.png");
            breaSprite2.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = l2.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/leg.png");
            breaSprite5.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = upper.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/upper.png");
            breaSprite6.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = middle.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/middle.png");
            breaSprite7.sortingLayerName = middle.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = middle.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("Head"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = head.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/head.png");
            breaSprite8.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "soft and wet: go beyond",
        DescriptionOverride = "Stand of Josuke\n Interact with hands to shoot bubbles (Can change what aspect they take/affect they have in the context menu). Activate chest to summon a bubble from the users birthmark, that can then be attatched to a target by pointing at something with the users back hand and activating it. Activating it again will make the bubble pursue the target.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Soft And Wet/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Soft And Wet/softandwet.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

              upper.gameObject.AddComponent<GoBeyond>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<Bubble>();
            arm2.gameObject.AddComponent<Bubble>();

              

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/lower.png");
            breaSprite.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = fl2.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/leg.png");
            breaSprite2.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = l2.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/leg.png");
            breaSprite5.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = upper.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/upper.png");
            breaSprite6.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = middle.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/middle.png");
            breaSprite7.sortingLayerName = middle.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = middle.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("Head"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = head.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Soft And Wet/head.png");
            breaSprite8.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "red hot chilli pepper",
        DescriptionOverride = "Stand of Akira\n While touching a power source with its front hand, activating the hand will draw power from it and add it to the total charge.\n Punching something with its back hand will apply the total charge to it, and activating its hands while pointing at something will blitz behind it and also apply the current energy level.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/RHCP/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/RHCP/rhcp.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<RHCP>();
            arm2.gameObject.AddComponent<RHCPA>();

               var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/RHCP/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/RHCP/DICK.png");
            breaSprite2.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.97f;
                                                    Limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }
                        


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "star platinum",
        DescriptionOverride = "Stand of Jotaro\n Interact with chest to Stop Time\nActivate hands to use Star Finger (ability can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Star Platinum/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Star Platinum/starplatinum.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.GetComponent<Timestop>().Length = 5;
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<SPabilities>();
            arm2.gameObject.AddComponent<SPabilities>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Star Platinum/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Star Platinum/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "OVA";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.6f, 1f, 0.4f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Star Platinum/scarf.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = fl2.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot.png");
            breaSprite3.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = l2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot.png");
            breaSprite4.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder + 1;


            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Star Platinum/robe.png");
                        breaSprite5.sortingLayerName = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = ar1.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm.png");
            breaSprite6.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = ar2.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm.png");
            breaSprite7.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("FrontArm").Find("LowerArmFront"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = ar1.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm2.png");
            breaSprite8.sortingLayerName = arm1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = arm1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea9 = new GameObject("brea9");
                        brea9.transform.SetParent(Instance.transform.Find("BackArm").Find("LowerArm"));
                        brea9.transform.localPosition = new Vector3(0f, 0f);
                        brea9.transform.localScale = ar2.transform.localScale;
                        var breaSprite9 = brea9.AddComponent<SpriteRenderer>();
                        breaSprite9.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm2.png");
            breaSprite9.sortingLayerName = arm2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite9.sortingOrder = arm2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "star platinum: the world",
        DescriptionOverride = "Stand of Jotaro\n Interact with chest to Stop Time\nActivate hands to use Star Finger (ability can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Star Platinum/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Star Platinum/sptw.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
             var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.GetComponent<Timestop>().Length = 2;
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<SPabilities>();
            arm2.gameObject.AddComponent<SPabilities>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Star Platinum/sptw.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Star Platinum/head.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Yellow Aura";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 1f, 0f, 0.002f); 
                        }

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }

                     var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Star Platinum/scarf2.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = fl2.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot2.png");
            breaSprite3.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = l2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot2.png");
            breaSprite4.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder + 1;


            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Star Platinum/robe2.png");
            breaSprite5.sortingLayerName = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = ar1.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm.png");
            breaSprite6.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = ar2.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm.png");
            breaSprite7.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("FrontArm").Find("LowerArmFront"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = ar1.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm3.png");
            breaSprite8.sortingLayerName = arm1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = arm1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea9 = new GameObject("brea9");
                        brea9.transform.SetParent(Instance.transform.Find("BackArm").Find("LowerArm"));
                        brea9.transform.localPosition = new Vector3(0f, 0f);
                        brea9.transform.localScale = ar2.transform.localScale;
                        var breaSprite9 = brea9.AddComponent<SpriteRenderer>();
                        breaSprite9.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm3.png");
            breaSprite9.sortingLayerName = arm2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite9.sortingOrder = arm2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "star platinum (part 6)",
        DescriptionOverride = "Stand of Jotaro\n Interact with chest to Stop Time\nActivate hands to use Star Finger (ability can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Star Platinum/thumb3.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Star Platinum/6.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.GetComponent<Timestop>().Length = 5;
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<SPabilities>();
            arm2.gameObject.AddComponent<SPabilities>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        }

                    var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum/head2.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Star Platinum/scarf3.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = fl2.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot3.png");
            breaSprite3.sortingLayerName = fl2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = fl2.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = l2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Star Platinum/foot3.png");
            breaSprite4.sortingLayerName = l2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = l2.GetComponent<SpriteRenderer>().sortingOrder + 1;


            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Star Platinum/robe3.png");
            breaSprite5.sortingLayerName = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = ar1.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm4.png");
            breaSprite6.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea7 = new GameObject("brea7");
                        brea7.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea7.transform.localPosition = new Vector3(0f, 0f);
                        brea7.transform.localScale = ar2.transform.localScale;
                        var breaSprite7 = brea7.AddComponent<SpriteRenderer>();
                        breaSprite7.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm4.png");
            breaSprite7.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite7.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea8 = new GameObject("brea8");
                        brea8.transform.SetParent(Instance.transform.Find("FrontArm").Find("LowerArmFront"));
                        brea8.transform.localPosition = new Vector3(0f, 0f);
                        brea8.transform.localScale = ar1.transform.localScale;
                        var breaSprite8 = brea8.AddComponent<SpriteRenderer>();
                        breaSprite8.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm5.png");
            breaSprite8.sortingLayerName = arm1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite8.sortingOrder = arm1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea9 = new GameObject("brea9");
                        brea9.transform.SetParent(Instance.transform.Find("BackArm").Find("LowerArm"));
                        brea9.transform.localPosition = new Vector3(0f, 0f);
                        brea9.transform.localScale = ar2.transform.localScale;
                        var breaSprite9 = brea9.AddComponent<SpriteRenderer>();
                        breaSprite9.sprite = ModAPI.LoadSprite("Stands/Star Platinum/arm5.png");
            breaSprite9.sortingLayerName = arm2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite9.sortingOrder = arm2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "wonder of u",
        DescriptionOverride = "Stand of Tooru. \n Activate head to toggle Total Nullification, undoing any time-related abilites done. \n Activate chest to toggle Calamity, affecting people who come close to WOU with a scale of events ranging on how close they are.\n Point at someone and activate the hands to toggle Automatic Calamities (stage can be changed in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Wonder Of U/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Wonder Of U/wou.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

             var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Wonder Of U/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

          var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Wonder Of U/scarf.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Wonder Of U/wou2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Wonder Of U/head2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.7f, 0f, 1f, 0.002f); 
                        }

                        upper.gameObject.AddComponent<Pursuit>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "cream",
        DescriptionOverride = "Stand of Vanilla Ice\n Activate chest to transform into a void ball, and activate that to transform back",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Cream/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Cream/cream.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<BallErasure>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "mandom",
        DescriptionOverride = "Stand of Ringo\n Interact with head to Rewind Time",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Mandom/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Mandom/mandom.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            head.gameObject.AddComponent<Rewindd>();

            upper.gameObject.AddComponent<Mandom>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("MiddleBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("LowerBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "hermit purple (jojolion)",
        DescriptionOverride = "Stand of Joseph (Jojolion)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Hermit Purple/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Hermit Purple/8.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Mandom>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("MiddleBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("LowerBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "kira",
        DescriptionOverride = "'You must die. I can't leave witnesses alive.'\n Interact with chest to spawn Killer Queen",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Kira/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Kira/kira.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>killer queen");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Kira/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Kira/ko.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Kosaku Kawajiri";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Kira/khair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.7f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Kira/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Matured Kira";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Kira/waves.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/Kira/dmq.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Dead Mans Questions";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat4 = ModAPI.LoadSprite("Users/Kira/dmqh.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color3 = new Color(0f, 1f, 0.3f, 0.002f); 
                        }
                        
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "tooru",
        DescriptionOverride = "'When everything's over, all that will remain...are dreams and memories. That's all.'\n Interact with chest to spawn Wonder Of U",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Tooru/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Tooru/tooru.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>wonder of u");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Tooru/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "avdol",
        DescriptionOverride = "' I am not bound by the laws of nature. I can control fire as I wish.'\n Interact with chest to spawn Magicians Red",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Avdol/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Avdol/avdol.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>magicians red");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.red;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Avdol/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "magicians red",
        DescriptionOverride = "Stand of Avdol\nActivate hands to shoot out Red Bind (can be changed to Cross Fire Hurricane in context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Magicians Red/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Magicians Red/magicians_red.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<Fireshoot>();
            arm2.gameObject.AddComponent<Fireshoot>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Magicians Red/beak.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jobin",
        DescriptionOverride = "'The one that wins is the one in the right.'\n Interact with chest to spawn Speed King",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jobin/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jobin/jobin.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>speed king");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.red;
                        

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "joshu",
        DescriptionOverride = "'But I... don't even have that kind of talent, do I...? Even if it's just a little... I have something, right?'\n Interact with chest to spawn Nut King Call",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Joshu/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Joshu/joshu.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>nut king call");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
                        

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "nut king call",
        DescriptionOverride = "Stand of Joshu\n Interact with hands whilst pointing at someone to set a bolt on them, and Interact with the hand again to dismember the limb",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Nut King Call/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Nut King Call/nkc.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<Nut>();
            arm2.gameObject.AddComponent<Nut>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Nut King Call/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "kira (jojolion)",
        DescriptionOverride = "'Im going to steal one... one of those fruits...'\n Interact with chest to spawn Killer Queen (Jojolion)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Kira8/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Kira8/kira.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>killer queen (jojolion)");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Kira8/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "vanilla ice",
        DescriptionOverride = "'One by one, each of you shall fall in line, as I scatter your atomic fragments across the deepest recesses of the void.'\n Interact with chest to spawn Cream",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Vanilla/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Vanilla/vanilla.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>cream");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Vanilla/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jolyne",
        DescriptionOverride = "'Yare Yare Dawa'\n Interact with chest to spawn Stone Free",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jolyne/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jolyne/Jolyne.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>stone free");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Jolyne/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Jolyne/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.6f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Jolyne/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Jolyne/h3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Anime";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jolyne/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "anasui",
        DescriptionOverride = "'FUCK'S SAKE! IF THERE'S NO MICKEY, THIS SHIT AIN'T DISNEY!!'\n Interact with chest to spawn Diver Down",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Anasui/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Anasui/Anasui.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>diver down");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Anasui/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Anasui/toy_Anasui.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Anasui/toy_anasui_hair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 1f, 1f, 0.002f); 
                        }
                        
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "akira",
        DescriptionOverride = "'My dream is to be like Jimi Hendrix or Jeff Beck. To be an ultra super guitarist and live life hard and fast!'\n Interact with chest to spawn Red Hot Chilli Pepper",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Akira/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Akira/akira.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>red hot chilli pepper");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Akira/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "stone free",
        DescriptionOverride = "Stand of Joylne\nActivate hands to shoot out a string anchor, which can latch onto objects or be free standing. If the anchor hits an object, pointing at another object will tie it to that object.\nActivating the lower body on the user will turn their chest into a mobius strip, negating the effects of map flips.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Stone Free/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Stone Free/sf.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            person.SetBodyTextures(skin, flesh, bone, 1);

             arm1.gameObject.AddComponent<StringShoot>();
            arm2.gameObject.AddComponent<StringShoot>();
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "highway star",
        DescriptionOverride = "Stand of Yuya\nPoint at something with its back hands to place a target on the object\nActivate chest to turn into feet that will go after the target, activating one of the feet will revert the stand back to normal.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Highway Star/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Highway Star/hs.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<foottarget>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Highway Star/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "speed king",
        DescriptionOverride = "Stand of Jobin\n Touch someone to increase their temperature\n Interact with hand to make people combust if you have touched them",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Speed King/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Speed King/speedking.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<HeatTouch>();
            arm2.gameObject.AddComponent<HeatTouch>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Speed King/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "killer queen",
        DescriptionOverride = "Stand of Kira\n touch an object to set a bomb\n Interact with hand to explode all bombs (you can remove bombs by selecting the item and going down in the context menu)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Killer Queen/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Killer Queen/killer queen.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<Explode>();
            arm2.gameObject.AddComponent<Explode>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Killer Queen/ear.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "killer queen (jojolion)",
        DescriptionOverride = "Stand of Kira (Jojolion)\n Interact with hands to shoot Explosive Bubbles ",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Killer Queen/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Killer Queen/p8.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<Explode8>();
            arm2.gameObject.AddComponent<Explode8>();
            arm1.gameObject.AddComponent<Bubble>();
            arm2.gameObject.AddComponent<Bubble>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Killer Queen/ear2.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "killer queen bites the dust",
        DescriptionOverride = "Stand of Kira\n touch an object to set a bomb\n Interact with hand to explode all bombs\n Activate torso to shoot Explosive Bubbles\n activate chest to start a countdown for a cutscene\nyou can remove bombs by selecting the item and going down in the context menu",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Killer Queen/thumb3.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Killer Queen/btd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<Explode>();
            arm2.gameObject.AddComponent<Explode>();
            upper.gameObject.AddComponent<kqRewind>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            var lower = Instance.transform.Find("Body").Find("LowerBody");
            lower.gameObject.AddComponent<CatBubble>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Killer Queen/ear.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "20th century boy",
        DescriptionOverride = "Stand of Magent\n When summoned, it makes the user invincible, but also frozen",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/20th Century Boy/humb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/20th Century Boy/2cb.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        }

              
                        var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/20th Century Boy/arm.png");
                        brea3.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

                        var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/20th Century Boy/arm.png");
                        brea4.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

                        var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Head"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = head.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/20th Century Boy/head.png");
                        brea2.GetComponent<SpriteRenderer>().sortingLayerName = "Top";

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "tusk",
        DescriptionOverride = "Stand of Johnny\n Point at someone and activate hand to do a cutscene barrage",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Tusk/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Tusk/tusk.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            Instance.AddComponent<IgnoreLT>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<TBeatdown>();
            arm2.gameObject.AddComponent<TBeatdown>();

  

                        var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Tusk/head.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;






            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 1.01f;
                        }

                        

            person.SetBodyTextures(skin, flesh, bone, 1);

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Bottom";
                          }
                          limbs.gameObject.AddComponent<TuskChanger>();
                          limbs.gameObject.GetComponent<TuskChanger>().Skin = ModAPI.LoadTexture("Stands/Tusk/adasd.png");
                          limbs.gameObject.GetComponent<TuskChanger>().Hat2 = ModAPI.LoadSprite("Stands/Tusk/asddsa.png");
                          limbs.gameObject.GetComponent<TuskChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<TuskChanger>().Dress2 = ModAPI.LoadSprite("Stands/Tusk/asdasddd.png");
                          limbs.gameObject.GetComponent<TuskChanger>().Skin2 = ModAPI.LoadTexture("Stands/Tusk/3.png");
                          limbs.gameObject.GetComponent<TuskChanger>().Hat3 = ModAPI.LoadSprite("Stands/Tusk/3h.png");
                          limbs.gameObject.GetComponent<TuskChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<TuskChanger>().Dress3 = ModAPI.LoadSprite("Stands/Tusk/3d.png");
                        }

                        var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = lower.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Tusk/dress.png");
            breaSprite3.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

        }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "tusk: act 3",
        DescriptionOverride = "Stand of Johnny\n Boosts nail spin, can be evolved into Act 4 by achieving a level 5 nail spin, and by putting the Golden Rectangle and Saints Corpse Heart into the users chest.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Tusk/3thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Tusk/act3.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


  

                        var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = middle.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Tusk/body.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("LowerArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = middle.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Tusk/arm3.png");
            breaSprite3.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("LowerArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = middle.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Tusk/arm3.png");
            breaSprite4.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;


             var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("FrontLeg").Find("LowerLegFront"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = middle.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Tusk/foot.png");
            breaSprite5.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea6 = new GameObject("brea6");
                        brea6.transform.SetParent(Instance.transform.Find("BackLeg").Find("LowerLeg"));
                        brea6.transform.localPosition = new Vector3(0f, 0f);
                        brea6.transform.localScale = middle.transform.localScale;
                        var breaSprite6 = brea6.AddComponent<SpriteRenderer>();
                        breaSprite6.sprite = ModAPI.LoadSprite("Stands/Tusk/foot.png");
            breaSprite6.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite6.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
        }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "weather report",
        DescriptionOverride = "Stand of Weather Report\n Interact with front hand while pointing at something to strike it with lightning, interact with back hand to give the person pointed at a cloud suit.\n Activate chest to concentrate oxygen in a nearby area, suffocating anyone in it.\n Activate head to start making it rain dart frogs.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Weather Report/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Weather Report/weatherreport.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


            head.gameObject.AddComponent<FrogRain>();
            

            arm1.gameObject.AddComponent<Weather>();
            arm2.gameObject.AddComponent<CloudGiver>();
            upper.gameObject.AddComponent<OxygenDrain>();

foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Weather Report/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.4f, 0.4f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Weather Report/h2.png");
                        }


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Weather Report/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "weather report: heavy weather",
        DescriptionOverride = "Stand of Weather Report\n Interact with front hand while pointing at something to strike it with lightning, interact with back hand to give the person pointed at a cloud suit.\n Activate chest to concentrate oxygen in a nearby area, suffocating anyone in it.\n Activate head to start making it rain dart frogs.\n Shoots out rainbows automatically that bounce around and turn anything they hit into a snail, making them slower and weaker.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Weather Report/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Weather Report/hw.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


            head.gameObject.AddComponent<FrogRain>();
            middle.gameObject.AddComponent<HeavyWeather>();
            

            arm1.gameObject.AddComponent<Weather>();
            arm2.gameObject.AddComponent<CloudGiver>();
            upper.gameObject.AddComponent<OxygenDrain>();

foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = true;
                        }


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Weather Report/hwh.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the hand requiem",
        DescriptionOverride = "Stand of Okuyasu\n Touch someone with back hand to send them to a Different Dimension\n Interact with front hand to teleport to the Different Dimension",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The Hand Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The Hand Requiem/thehandreq.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limbs.gameObject.AddComponent<IgnoreVoid>();
                        }

            arm2.gameObject.AddComponent<rErasure>();
            arm1.gameObject.AddComponent<VoidSwitcher>();

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "d4c",
        DescriptionOverride = "Stand of Valentine\n Interact with chest to travel to an alternate universe\n Interact with hands whilst pointing at someone to summon a clone of them that will explode in 10 seconds",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/D4C/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/D4C/d4c.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<D4C>();
            arm2.gameObject.AddComponent<D4C>();
            arm1.gameObject.AddComponent<Remover>();
            arm2.gameObject.AddComponent<Remover>();

            upper.gameObject.AddComponent<DimensionSwitcher>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/D4C/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "d4c: love train",
        DescriptionOverride = "Stand of Valentine\nInteract with head to toggle Love Train, repulsing anything that tries to enter it and sends any damage taken to the user to the nearest person.\n Interact with chest to travel to an alternate universe\n Interact with hands whilst pointing at someone to summon a clone of them that will explode in 10 seconds",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/D4C/ltthumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/D4C/LT.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<LTBarrier>();

            arm1.gameObject.AddComponent<D4C>();
            arm2.gameObject.AddComponent<D4C>();
            arm1.gameObject.AddComponent<Remover>();
            arm2.gameObject.AddComponent<Remover>();

            upper.gameObject.AddComponent<DimensionSwitcher>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                Limbs.gameObject.AddComponent<IgnoreDimension>();
                        }
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/D4C/things.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "c-moon",
        DescriptionOverride = "Stand of Pucci\n Interact with head to rotate the map and gravty direction by 90 degrees\n Interact with chest to create a gravitational field the repells anything that gets close\n Interact with hans and touch someone to set a gravity punch, and interact with the hand again to set it off",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/C-Moon/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/C-Moon/cmoon.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Repulse>();
            arm1.gameObject.AddComponent<SurfaceInversion>();
            arm2.gameObject.AddComponent<SurfaceInversion>();
            head.gameObject.AddComponent<Rotate>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/C-Moon/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/C-Moon/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                        }
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/C-Moon/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "c-moon requiem",
        DescriptionOverride = "Stand of Pucci\n Interact with chest to summon a gravity dome, anything inside the gravity dome can be moved by pointing at it and activating the hand to move it. Activating the head in the gravity dome will release gravity for a few seconds, and using a barrage in the gravity dome will make it lock onto the nearest person. Outside the gravity dome, activating the head will rotate the map 180 degrees, and punching something will knock it back farther and apply skin damage to it.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/C-Moon Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/C-Moon Requiem/req.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<GravityField>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                        limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/C-Moon Requiem/hb.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/C-Moon Requiem/h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Hell Bound";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Stands/C-Moon Requiem/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Stands/C-Moon Requiem/do.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Analog II";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.8f, 0f, 1f, 0.002f); 
                        }
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/C-Moon Requiem/do.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "silver chariot",
        DescriptionOverride = "Stand of Polnareff\n Interact with rapier to make it shoot off\nActivate chest to take off armour, while the armour is off activating the chest again will make afterimages of the stand, and using a barrage will result in a faster and stronger sword barrage.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Silver Chariot/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Silver Chariot/silverchariot.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Armourless>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            GameObject tank = GameObject.Instantiate(ModAPI.FindSpawnable("Sword").Prefab);
                        tank.transform.SetParent(arm2.gameObject.transform);
                        tank.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        tank.gameObject.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Silver Chariot/rapier.png");
                        tank.gameObject.GetComponent<SpriteRenderer>().sharedMaterial = ModAPI.FindMaterial("Sprites-Default");
                        tank.gameObject.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
                    tank.transform.position = arm2.gameObject.transform.position;
                    tank.transform.eulerAngles = arm2.gameObject.transform.eulerAngles;
                    tank.transform.eulerAngles += new Vector3(0, 0, 180);
                    tank.gameObject.AddComponent<FixedJoint2D>();
                    tank.gameObject.GetComponent<FixedJoint2D>().connectedBody = arm2.gameObject.gameObject.GetComponent<Rigidbody2D>();
                    tank.gameObject.AddComponent<SwordShooter>();
                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = limbs.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = tank.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = limbs.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        if (Instance.transform.root.transform.localScale.x < 0)
                            {
                            tank.transform.localScale = new Vector3(-tank.transform.localScale.x, tank.transform.localScale.y, tank.transform.localScale.z);
                            }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "green baby",
        DescriptionOverride = "Makes worthy stands one step closer to achieving Heaven",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("babythumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("dababy.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            head.gameObject.AddComponent<dababy>();


            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("LowerArm"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "johnny",
        DescriptionOverride = "'It's truly, truly been a very long roundabout path'\n Interact with chest to spawn Tusk\n hold down hands to charge spin\n re-interact with the hands to shoot nail shots. Activate head to toggle Dark Determination.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Johnny/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Johnny/johnny.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<Spin>();
            head.gameObject.AddComponent<DarkDetermination>();
            arm1.gameObject.AddComponent<NailSpin>();
            arm2.gameObject.AddComponent<NailSpin>();

            upper.gameObject.AddComponent<Act1Summon>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Johnny/johnnyasdsa.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.6f, 0f, 0.002f); 
                        }

                        var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Johnny/HAT.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "okuyasu",
        DescriptionOverride = "OI JOSUKE!'\n Interact with chest to spawn The Hand",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Okuyasu/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Okuyasu/okuyasu.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the hand");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Okuyasu/okuhair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "valentine",
        DescriptionOverride = "'Power! Glory! Happiness! Culture! Law! Money! Food! The hearts of people! I have taken the first napkin!'\n Interact with chest to spawn D4C",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Valentine/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Valentine/valentine.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>d4c");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Valentine/valentinehair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "sticky fingers",
        DescriptionOverride = "Stand of Bruno\n Interact with hands whilst pointing at an object to create a portal, and use it on another object to link the two portals together",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Sticky Fingers/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Sticky Fingers/stickyfingers.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<Zipper>();
            arm2.gameObject.AddComponent<Zipper>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Sticky Fingers/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "bruno",
        DescriptionOverride = "'Arrivederci!'\n Interact with chest to spawn Sticky Fingers",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Bruno/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Bruno/bruno.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>sticky fingers");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f); 

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Bruno/bruno_black.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.8f, 1f, 0.002f); 
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Magnum Revolver"),
                    NameOverride = ModTag + "emperor",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Emperor/emperor.png");
        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 0;
        Instance.transform.localScale *= 0.3f;
        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Magnum Revolver"),
                    NameOverride = ModTag + "sex pistols",
                    DescriptionOverride = "",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Sex Pistols/gun.png");
        Instance.GetComponent<FirearmBehaviour>().BulletsPerShot = 0;
        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "polnareff",
        DescriptionOverride = "'I'm gonna turn you into a pincushion!!'\n Interact with chest to spawn Silver Chariot",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Polnareff/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Polnareff/polnareff.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>silver chariot");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Polnareff/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Polnareff/4.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 0f, 1f, 0.002f);
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "weather report (user)",
        DescriptionOverride = "'I'm going to be the one to kill Pucci'\n Interact with chest to spawn Weather Report",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Weather Report/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Weather Report/weather.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>weather report");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Weather Report/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
 
               foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
            limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Weather Report/young.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Young";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Weather Report/yhair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.8f, 1f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "hol horse",
        DescriptionOverride = "'Why be number one when you can be number two?'\n Interact with hand to spawn Emperor\n Interact with back hand whilst pointing at someone to set a target on them\n interact with Emperor whilst a target is set to shoot a homing shot that will hit the target",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Hol/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Hol/hol.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            Instance.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<GunSummon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Hol/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "joseph",
        DescriptionOverride = "'OH, NO!'\n Interact Hands to summon Hermit Purple\n Interact with head to Charge Hamon\n Interact with middle body to Heal Wounds(3 hamon)\n Interact with hermit purple whilst hamon is charged to imbue the vine with hamon(1 hamon)\n Interact with chest whilst hamon is charged to imbue the protective vines with hamon(2 hamon) ",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Joseph/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Joseph/joseph.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

            arm1.gameObject.AddComponent<HermitSummon>();
            arm2.gameObject.AddComponent<HermitSummon>();
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Joseph/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.05f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.05f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Crystal"),
                    NameOverride = ModTag + "hermitpurple",
                    DescriptionOverride = " ",
                    CategoryOverride = ModAPI.FindCategory(" "),
                    ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Hermit Purple/hermitpurple.png");
        Instance.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
        Instance.GetComponent<PhysicalBehaviour>().HoldingPositions = new Vector3[0];
              Instance.FixColliders();
                    }
                }
            );
            ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "hermitarmour",
        DescriptionOverride = "she needs him",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("hermitarmour.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                          limbs.gameObject.layer = 0;
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "electrcc",
        DescriptionOverride = "she needs him",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("electrcc.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.gameObject.GetComponent<PhysicalBehaviour>().ConductOverride = false;
                Limbs.gameObject.GetComponent<PhysicalBehaviour>().ForceNoCharge = false;
                Limbs.gameObject.layer = 0;
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "will",
        DescriptionOverride = "'Courage is knowing fear and making that fear your own!'\n Interact with head to Charge Hamon\n Interact hands to use Zoom Punch(3 hamon)\n Interact chest to use Sunlight Yellow Overdrive(5 hamon)\n Interact middle body to Heal Wounds(3 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Will/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Will/will.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Will/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );  
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "caesar",
        DescriptionOverride = "'Let me show you the fruits of my training!'\n Interact with head to Charge Hamon\n interact with hands to shoot bubbles(1 hamon) whilst hamon is charged, any attacker who touches him will be trapped in a bubble(2 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Caesar/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Caesar/caesar.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();
            head.gameObject.GetComponent<Hamon>().Style = "Bubble";

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Caesar/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Jojonium";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Caesar/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.7f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Caesar/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "young joseph",
        DescriptionOverride = "'Your next line is...'\n Interact with head to Charge Hamon\n Interact with hands to use Zoom Punch(3 hamon)\n Interact with chest to use Sunlight Yellow Overdrive(5 hamon)\n Interact with middle body to Heal Wounds(3 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Joseph/ythumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Joseph/youngjoseph.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Joseph/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                        foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "dire",
        DescriptionOverride = "'I, Dire, will sink you into the depths of Hell!'\nInteract with head to Charge Hamon\n Interact with hands to use Zoom Punch(3 hamon)\n Interact with chest to use Sunlight Yellow Overdrive(5 hamon)\n Interact with middle body to Heal Wounds(3 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Dire/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Dire/dire.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Dire/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jodio",
        DescriptionOverride = "'I'm becoming rich no matter what it takes! '\n Interact with chest to spawn November Rain",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jodio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jodio/jodio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>november rain");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jodio/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Users/Jodio/upper.png");
            breaSprite2.sortingLayerName = "Top";



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "november rain",
        DescriptionOverride = "Stand of Jodio\nActivate body to start making it rain heavy rain drops",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/November Rain/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/November Rain/nr.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");


            middle.gameObject.AddComponent<WaterRain>();
            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = middle.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/November Rain/upper.png");
             breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
             breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            Instance.transform.localScale *= 2f;

             foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("MiddleBody"))
                          {
                           limbs.transform.localScale = new Vector3(0.9f, 1.2f);
                          }
                          if (limbs.gameObject.name.Contains("LowerBody"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("UpperArm"))
                          {
                            limbs.transform.localScale = new Vector3(1.1f, 2f);
                          }
                          if (limbs.gameObject.name.Contains("LowerArm"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y - 1f, limbs.transform.position.z);
                            limbs.transform.localScale = new Vector3(1.2f, 2f);
                            limbs.gameObject.GetComponent<HingeJoint2D>().useLimits = false;
                          }
                        }

                        

                        GameObject croon2 = GameObject.Instantiate(ModAPI.FindSpawnable("Android").Prefab);
                        croon2.gameObject.name = "bru";

                        croon2.transform.position = Instance.transform.position;
                        var person0 = croon2.gameObject.GetComponent<PersonBehaviour>();

                        croon2.transform.localScale = Instance.transform.localScale;

                        person0.SetBodyTextures(skin, flesh, bone, 1);

                        foreach (var limbs in croon2.gameObject.transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                            if (limbs.gameObject.name.Contains("Head"))
                        {
                           limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                        }
                        if (limbs.gameObject.name.Contains("MiddleBody"))
                        {
                           limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                        }
                        if (limbs.gameObject.name.Contains("LowerBody"))
                        {
                           limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                        }
                        if (limbs.gameObject.name.Contains("Leg"))
                        {
                           limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                        }
                        if (limbs.gameObject.name.Contains("Foot"))
                        {
                           limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                        }
                        if (limbs.gameObject.name.Contains("UpperArm"))
                          {
                            limbs.transform.localScale = new Vector3(1.1f, 2f);
                          }
                          if (limbs.gameObject.name.Contains("LowerArm"))
                          {
                            limbs.transform.position = new Vector3(limbs.transform.position.x, limbs.transform.position.y - 1f, limbs.transform.position.z);
                            limbs.transform.localScale = new Vector3(1.2f, 2f);
                            limbs.gameObject.GetComponent<HingeJoint2D>().useLimits = false;
                          }
                        else
                        {
                            if (limbs.gameObject.name.Contains("UpperBody"))
                        {
                            GameObject tank = limbs.gameObject;
                    tank.transform.position = upper.gameObject.transform.position;
                          croon2.transform.SetParent(Instance.transform);
                    tank.transform.eulerAngles = upper.gameObject.transform.eulerAngles;
                    tank.gameObject.AddComponent<FixedJoint2D>();
                    tank.gameObject.layer = 10;
                    tank.transform.root.gameObject.GetComponent<PersonBehaviour>().RandomisedSize = false;
                    tank.gameObject.GetComponent<SpriteRenderer>().color = Color.clear;
                    tank.gameObject.GetComponent<FixedJoint2D>().connectedBody = upper.gameObject.gameObject.GetComponent<Rigidbody2D>();
                    tank.gameObject.GetComponent<FixedJoint2D>().frequency = 10f;
                        foreach (var limbs2 in croon2.gameObject.GetComponent<PersonBehaviour>().Limbs)
                        {
                        var Poop = Instance.gameObject.AddComponent<NoCollide>();
                        Poop.NoCollideSetA = limbs2.GetComponentsInChildren<Collider2D>();
                        Poop.NoCollideSetB = Instance.gameObject.GetComponentsInChildren<Collider2D>();
                        }
                        }
                        }
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "joseph (jojolion)",
        DescriptionOverride = "'All the living things I know, aren’t as hard or dry as that! '\n Interact with chest to spawn Hermit Purple (Jojolion)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Joseph/thumb8.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Joseph/8.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>hermit purple (jojolion)");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jonathan",
        DescriptionOverride = "'My heart resonates... Heat enough to burn... My blood is razor sharp! SUNLIGHT YELLOW OVERDRIVE!\nInteract with head to Charge Hamon\n Interact with hands to use Zoom Punch(3 hamon)\n Interact with chest to use Sunlight Yellow Overdrive(5 hamon)\n Interact with middle body to Heal Wounds(3 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jonathan/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jonathan/jonathan.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jonathan/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

           foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Jonathan/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "OVA";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Jonathan/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.5f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Jonathan/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Old Jonathan";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Jonathan/h3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(1f, 0f, 1f, 0.002f); 
                        }

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "young jonathan",
        DescriptionOverride = "'I can afford to lose a few fingers. I'm fighting to protect my family! That's far more than you can say!'",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jonathan/ythumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jonathan/yd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
          

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jonathan/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "ringo",
        DescriptionOverride = "'Welcome...to a real man's world...?'\n Interact with chest to spawn Mandom",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Ringo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Ringo/ringo.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>mandom");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Ringo/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "mista",
        DescriptionOverride = "'We'll end it right here, right now. Time to bust a cap in his mouth!'\n Interact with hand to spawn Sex Pistols\n Interact with back hand whilst pointing at someone to set a target on them\n interact with Sex Pistols whilst a target is set to shoot a homing shot that will hit the target",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Mista/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Mista/mista.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            Instance.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<SexGunSummon>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Mista/end_of_p5_mista.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Mista/young.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Young";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(1f, 0.5f, 0f, 0.002f); 
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "magent",
        DescriptionOverride = "'Once I decide to take revenge, I always take revenge.'\n Interact with chest to spawn 20th Century Boy",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Magent/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Magent/magent.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>20th century boy");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
            upper.gameObject.GetComponent<Summon>().Wearable = true;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Magent/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "silver chariot requiem",
        DescriptionOverride = "Stand of Polnareff\nActivate chest to swap the souls of anyone near the stand.\nAny barrages that hit the stand will be deflected.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Silver Chariot Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Silver Chariot Requiem/silver_chariot_requiem.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            middle.gameObject.AddComponent<ReverseBarrage>();

            upper.gameObject.AddComponent<StandSwap>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Silver Chariot Requiem/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Silver Chariot Requiem/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Silver Chariot Requiem/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Silver Chariot Requiem/belt.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "foo fighters (stand)",
        DescriptionOverride = "Can turn others into a host of FF by touching a dead body with its hands and activating them.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/F.F/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/F.F/ff.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            middle.gameObject.AddComponent<Barrage>();
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<FFInvade>();
            arm2.gameObject.AddComponent<FFInvade>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/F.F/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "gyro",
        DescriptionOverride = "'Nyo-ho ho ho'\n hold down hands to charge spin\n re-interact with the hands to shoot the steel ball. Activate head to toggle Dark Determination.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Gyro/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Gyro/gyro.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<Spin>();
            head.gameObject.AddComponent<DarkDetermination>();
            arm1.gameObject.AddComponent<BallSpin>();
            arm2.gameObject.AddComponent<BallSpin>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Gyro/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Gyro/gyro_Ultra_Jump.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.8f, 1f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "ghostgyro",
        DescriptionOverride = "'Nyo-ho ho ho'\n hold down hands to charge spin\n re-interact with the hands to shoot the steel ball",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Gyro/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Gyro/ghost.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Gyro/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.layer = 0;
                          limbs.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "wekapipo",
        DescriptionOverride = "'One step! It seems that I am one step ahead of you.'\n hold down hands to charge spin\n re-interact with the hands to shoot the steel ball",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Wekapipo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Wekapipo/wekapipo.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<Spin>();
            arm1.gameObject.AddComponent<WBallSpin>();
            arm2.gameObject.AddComponent<WBallSpin>();


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "chaka",
        DescriptionOverride = "'And now, I think I'll cut you in half too.'\n Interact with hands to spawn Anubis",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Chaka/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Chaka/chaka.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            Instance.GetComponent<PersonBehaviour>().Limbs[3].gameObject.AddComponent<AnubisSheathe>();
            Instance.GetComponent<PersonBehaviour>().Limbs[13].gameObject.AddComponent<AnubisSummon>();
            Instance.GetComponent<PersonBehaviour>().Limbs[11].gameObject.AddComponent<AnubisSummon>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Chaka/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "koichi",
        DescriptionOverride = "'In case you're wondering, my name is Koichi Hirose'\n Interact with chest to spawn Echoes",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Koichi/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Koichi/koichi.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<EchoesAct1Summon>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.99f;
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Koichi/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "echoes act 3",
        DescriptionOverride = "Stand Of Koichi\n Anything echoes touches has a massive increase in downwards pressure, that weakens the funther away echoes is from the target\n you can remove the pressure by interacting with the hand that touched the target",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Echoes/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Echoes/echoes.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.99f;
                        }

            arm1.gameObject.AddComponent<Echoes>();
            arm2.gameObject.AddComponent<Echoes>();

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "echoes act 2",
        DescriptionOverride = "Stand Of Koichi\n Open the context menu in its tail to select a sound effect to shoot out, and activate the tail to shoot the sound effect that will apply its effect to whatever it hits. \n Activate its body to evolve into Act 3.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Echoes/act2t.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Echoes/act2.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            upper.gameObject.AddComponent<Act2>();

            person.Limbs[5].gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            person.Limbs[6].gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            person.Limbs[8].gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
            person.Limbs[9].gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();

            person.Limbs[4].gameObject.transform.position = new Vector3(person.Limbs[4].gameObject.transform.position.x, person.Limbs[4].gameObject.transform.position.y + 1f, person.Limbs[4].gameObject.transform.position.z);
            person.Limbs[7].gameObject.transform.position = new Vector3(person.Limbs[7].gameObject.transform.position.x, person.Limbs[7].gameObject.transform.position.y + 1f, person.Limbs[7].gameObject.transform.position.z);


            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.98f;
                          if (Limbs.gameObject.GetComponent<GripBehaviour>())
                          {
                            Limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                        }

                         var chain = new GameObject("chain");
                              chain = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                          chain.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                              SpriteRenderer chainRenderer = chain.GetComponent<SpriteRenderer>();
                                          chainRenderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                          chainRenderer.sortingLayerName = "Middle";
                                          foreach (var c in chain.GetComponents<Collider2D>())
                                          {
                                              GameObject.Destroy(c);
                                          }
                                          chain.AddComponent<CircleCollider2D>();
			    chain.transform.SetParent(Instance.transform);
                                          chain.transform.localScale = new Vector3(1f, 1f);


                                   HingeJoint2D hingeJoint = chain.GetOrAddComponent<HingeJoint2D>();
                                   hingeJoint.connectedBody = upper.GetComponent<Rigidbody2D>();
                                   hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D limits = hingeJoint.limits;
                                   limits.min = 700;
                                   limits.max = -700;
                                   hingeJoint.limits = limits;
                                   hingeJoint.useLimits = false;

                            chain.gameObject.layer = 10;
                            chain.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                                   chain.transform.localPosition = new Vector3(0f, 0f);


                       var chain2 = new GameObject("chain2");
                       chain2 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain2.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain2Renderer = chain2.GetComponent<SpriteRenderer>();
                                   chain2Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain2Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain2.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain2.GetComponent<Rigidbody2D>();
                                   chain2.AddComponent<BoxCollider2D>();
			    chain2.transform.SetParent(chain.gameObject.transform);
                                   chain2.transform.localPosition = chain.transform.localPosition;
                                   chain2.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain2hingeJoint = chain2.GetOrAddComponent<HingeJoint2D>();
                                   chain2hingeJoint.connectedBody = chain.gameObject.GetComponent<Rigidbody2D>();
                                   chain2hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain2limits = hingeJoint.limits;
                                   chain2limits.min = 700;
                                   chain2limits.max = -700;
                                   chain2hingeJoint.limits = chain2limits;
                                   chain2hingeJoint.useLimits = false;

                                   chain2.transform.localPosition = new Vector3(0f, 0.1f);

                            chain2.gameObject.layer = 10;
                            chain2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain3 = new GameObject("chain3");
                       chain3 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain3.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain3Renderer = chain3.GetComponent<SpriteRenderer>();
                                   chain3Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain3Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain3.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain3.GetComponent<Rigidbody2D>();
                                   chain3.AddComponent<BoxCollider2D>();
			    chain3.transform.SetParent(chain2.gameObject.transform);
                                   chain3.transform.localPosition = chain2.transform.localPosition;
                                   chain3.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain3hingeJoint = chain3.GetOrAddComponent<HingeJoint2D>();
                                   chain3hingeJoint.connectedBody = chain2.gameObject.GetComponent<Rigidbody2D>();
                                   chain3hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain3limits = hingeJoint.limits;
                                   chain3limits.min = 700;
                                   chain3limits.max = -700;
                                   chain3hingeJoint.limits = chain3limits;
                                   chain3hingeJoint.useLimits = false;

                                   chain3.transform.localPosition = new Vector3(0f, 0.1f);

                            chain3.gameObject.layer = 10;
                            chain3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain4 = new GameObject("chain4");
                       chain4 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain4.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain4Renderer = chain4.GetComponent<SpriteRenderer>();
                                   chain4Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain4Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain4.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain4.GetComponent<Rigidbody2D>();
                                   chain4.AddComponent<BoxCollider2D>();
			    chain4.transform.SetParent(chain3.gameObject.transform);
                                   chain4.transform.localPosition = chain3.transform.localPosition;
                                   chain4.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain4hingeJoint = chain4.GetOrAddComponent<HingeJoint2D>();
                                   chain4hingeJoint.connectedBody = chain3.gameObject.GetComponent<Rigidbody2D>();
                                   chain4hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain4limits = hingeJoint.limits;
                                   chain4limits.min = 700;
                                   chain4limits.max = -700;
                                   chain4hingeJoint.limits = chain4limits;
                                   chain4hingeJoint.useLimits = false;

                                   chain4.transform.localPosition = new Vector3(0f, 0.1f);

                            chain4.gameObject.layer = 10;
                            chain4.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain5 = new GameObject("chain5");
                       chain5 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain5.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain5Renderer = chain5.GetComponent<SpriteRenderer>();
                                   chain5Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain5Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain5.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain5.GetComponent<Rigidbody2D>();
                                   chain5.AddComponent<BoxCollider2D>();
			    chain5.transform.SetParent(chain4.gameObject.transform);
                                   chain5.transform.localPosition = chain4.transform.localPosition;
                                   chain5.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain5hingeJoint = chain5.GetOrAddComponent<HingeJoint2D>();
                                   chain5hingeJoint.connectedBody = chain4.gameObject.GetComponent<Rigidbody2D>();
                                   chain5hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain5limits = hingeJoint.limits;
                                   chain5limits.min = 700;
                                   chain5limits.max = -700;
                                   chain5hingeJoint.limits = chain5limits;
                                   chain5hingeJoint.useLimits = false;

                                   chain5.transform.localPosition = new Vector3(0f, 0.1f);

                            chain5.gameObject.layer = 10;
                            chain5.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain6 = new GameObject("chain6");
                       chain6 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain6.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain6Renderer = chain6.GetComponent<SpriteRenderer>();
                                   chain6Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain6Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain6.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain6.GetComponent<Rigidbody2D>();
                                   chain6.AddComponent<BoxCollider2D>();
			    chain6.transform.SetParent(chain5.gameObject.transform);
                                   chain6.transform.localPosition = chain5.transform.localPosition;
                                   chain6.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain6hingeJoint = chain6.GetOrAddComponent<HingeJoint2D>();
                                   chain6hingeJoint.connectedBody = chain5.gameObject.GetComponent<Rigidbody2D>();
                                   chain6hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain6limits = hingeJoint.limits;
                                   chain6limits.min = 700;
                                   chain6limits.max = -700;
                                   chain6hingeJoint.limits = chain5limits;
                                   chain6hingeJoint.useLimits = false;

                                   chain6.transform.localPosition = new Vector3(0f, 0.1f);

                            chain6.gameObject.layer = 10;
                            chain6.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain7 = new GameObject("chain7");
                       chain7 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain7.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain7Renderer = chain7.GetComponent<SpriteRenderer>();
                                   chain7Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain7Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain7.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain7.GetComponent<Rigidbody2D>();
                                   chain7.AddComponent<BoxCollider2D>();
			    chain7.transform.SetParent(chain6.gameObject.transform);
                                   chain7.transform.localPosition = chain6.transform.localPosition;
                                   chain7.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain7hingeJoint = chain7.GetOrAddComponent<HingeJoint2D>();
                                   chain7hingeJoint.connectedBody = chain6.gameObject.GetComponent<Rigidbody2D>();
                                   chain7hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain7limits = hingeJoint.limits;
                                   chain7limits.min = 700;
                                   chain7limits.max = -700;
                                   chain7hingeJoint.limits = chain5limits;
                                   chain7hingeJoint.useLimits = false;

                                   chain7.transform.localPosition = new Vector3(0f, 0.1f);

                            chain7.gameObject.layer = 10;
                            chain7.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain8 = new GameObject("chain8");
                       chain8 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain8.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain8Renderer = chain8.GetComponent<SpriteRenderer>();
                                   chain8Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tailend.png", 1f);
                                   chain8Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain8.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain8.GetComponent<Rigidbody2D>();
                                   chain8.AddComponent<BoxCollider2D>();
			    chain8.transform.SetParent(chain7.gameObject.transform);
                                   chain8.transform.localPosition = chain7.transform.localPosition;
                                   chain8.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain8hingeJoint = chain8.GetOrAddComponent<HingeJoint2D>();
                                   chain8hingeJoint.connectedBody = chain7.gameObject.GetComponent<Rigidbody2D>();
                                   chain8hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain8limits = hingeJoint.limits;
                                   chain8limits.min = 700;
                                   chain8limits.max = -700;
                                   chain8hingeJoint.limits = chain5limits;
                                   chain8hingeJoint.useLimits = false;

                                   chain8.transform.localPosition = new Vector3(0f, 0.1f);

                            chain8.gameObject.layer = 10;
                            chain8.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                            chain8.gameObject.AddComponent<SoundShooter>();


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Rod"),
        NameOverride = ModTag + "echoes",
        DescriptionOverride = "Stand Of Koichi\n Can evolve into Act 2 by activating its body.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Echoes/act1t.png"),
        AfterSpawn = (Instance) =>
        {

              Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Echoes/act1.png");
              Instance.FixColliders();
              Instance.AddComponent<Shell>();

                         var chain = new GameObject("chain");
                              chain = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                          chain.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                              SpriteRenderer chainRenderer = chain.GetComponent<SpriteRenderer>();
                                          chainRenderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                          chainRenderer.sortingLayerName = "Middle";
                                          foreach (var c in chain.GetComponents<Collider2D>())
                                          {
                                              GameObject.Destroy(c);
                                          }
                                          chain.AddComponent<CircleCollider2D>();
			    chain.transform.SetParent(Instance.transform);
                                          chain.transform.localScale = new Vector3(1f, 1f);


                                   HingeJoint2D hingeJoint = chain.GetOrAddComponent<HingeJoint2D>();
                                   hingeJoint.connectedBody = Instance.GetComponent<Rigidbody2D>();
                                   hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D limits = hingeJoint.limits;
                                   limits.min = 700;
                                   limits.max = -700;
                                   hingeJoint.limits = limits;
                                   hingeJoint.useLimits = false;

                            chain.gameObject.layer = 10;
                            chain.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                                   chain.transform.localPosition = new Vector3(0f, 0f);
                                   chain.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();


                       var chain2 = new GameObject("chain2");
                       chain2 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain2.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain2Renderer = chain2.GetComponent<SpriteRenderer>();
                                   chain2Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain2Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain2.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain2.GetComponent<Rigidbody2D>();
                                   chain2.AddComponent<BoxCollider2D>();
			    chain2.transform.SetParent(chain.gameObject.transform);
                                   chain2.transform.localPosition = chain.transform.localPosition;
                                   chain2.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain2hingeJoint = chain2.GetOrAddComponent<HingeJoint2D>();
                                   chain2hingeJoint.connectedBody = chain.gameObject.GetComponent<Rigidbody2D>();
                                   chain2hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain2limits = hingeJoint.limits;
                                   chain2limits.min = 700;
                                   chain2limits.max = -700;
                                   chain2hingeJoint.limits = chain2limits;
                                   chain2hingeJoint.useLimits = false;

                                   chain2.transform.localPosition = new Vector3(0f, 0.1f);

                            chain2.gameObject.layer = 10;
                            chain2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                            chain2.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain3 = new GameObject("chain3");
                       chain3 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain3.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain3Renderer = chain3.GetComponent<SpriteRenderer>();
                                   chain3Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain3Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain3.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain3.GetComponent<Rigidbody2D>();
                                   chain3.AddComponent<BoxCollider2D>();
			    chain3.transform.SetParent(chain2.gameObject.transform);
                                   chain3.transform.localPosition = chain2.transform.localPosition;
                                   chain3.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain3hingeJoint = chain3.GetOrAddComponent<HingeJoint2D>();
                                   chain3hingeJoint.connectedBody = chain2.gameObject.GetComponent<Rigidbody2D>();
                                   chain3hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain3limits = hingeJoint.limits;
                                   chain3limits.min = 700;
                                   chain3limits.max = -700;
                                   chain3hingeJoint.limits = chain3limits;
                                   chain3hingeJoint.useLimits = false;

                                   chain3.transform.localPosition = new Vector3(0f, 0.1f);

                            chain3.gameObject.layer = 10;
                            chain3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
                            chain3.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain4 = new GameObject("chain4");
                       chain4 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain4.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain4Renderer = chain4.GetComponent<SpriteRenderer>();
                                   chain4Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain4Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain4.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain4.GetComponent<Rigidbody2D>();
                                   chain4.AddComponent<BoxCollider2D>();
			    chain4.transform.SetParent(chain3.gameObject.transform);
                                   chain4.transform.localPosition = chain3.transform.localPosition;
                                   chain4.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain4hingeJoint = chain4.GetOrAddComponent<HingeJoint2D>();
                                   chain4hingeJoint.connectedBody = chain3.gameObject.GetComponent<Rigidbody2D>();
                                   chain4hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain4limits = hingeJoint.limits;
                                   chain4limits.min = 700;
                                   chain4limits.max = -700;
                                   chain4hingeJoint.limits = chain4limits;
                                   chain4hingeJoint.useLimits = false;

                                   chain4.transform.localPosition = new Vector3(0f, 0.1f);

                            chain4.gameObject.layer = 10;
                            chain4.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();

                       var chain5 = new GameObject("chain5");
                       chain5 = GameObject.Instantiate(ModAPI.FindSpawnable("Insulator").Prefab);
                                   chain5.GetComponent<PhysicalBehaviour>().Properties = ModAPI.FindPhysicalProperties("Human");

                                   SpriteRenderer chain5Renderer = chain5.GetComponent<SpriteRenderer>();
                                   chain5Renderer.sprite = ModAPI.LoadSprite("Stands/Echoes/tail.png", 1f);
                                   chain5Renderer.sortingLayerName = "Bottom";
                                   foreach (var c in chain5.GetComponents<Collider2D>())
                                   {
                                       GameObject.Destroy(c);
                                   }
chain5.GetComponent<Rigidbody2D>();
                                   chain5.AddComponent<BoxCollider2D>();
			    chain5.transform.SetParent(chain4.gameObject.transform);
                                   chain5.transform.localPosition = chain4.transform.localPosition;
                                   chain5.transform.localScale = new Vector3(1f, 1f);

                                   HingeJoint2D chain5hingeJoint = chain5.GetOrAddComponent<HingeJoint2D>();
                                   chain5hingeJoint.connectedBody = chain4.gameObject.GetComponent<Rigidbody2D>();
                                   chain5hingeJoint.anchor = new Vector3(0f, 0f);

                                   JointAngleLimits2D chain5limits = hingeJoint.limits;
                                   chain5limits.min = 700;
                                   chain5limits.max = -700;
                                   chain5hingeJoint.limits = chain5limits;
                                   chain5hingeJoint.useLimits = false;

                                   chain5.transform.localPosition = new Vector3(0f, 0.1f);

                            chain5.gameObject.layer = 10;
                            chain5.gameObject.GetComponent<PhysicalBehaviour>().MakeWeightless();
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "heavens door",
        DescriptionOverride = "Stand of Rohan\n Interact with hands whilst touching someones head to make them turn into a book\n In the context menu of the book, you can type in commands that will happen to the victim when their book is returned to their head" +
        "",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Heavens Door/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Heavens Door/heavensdoor.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.98f;
                        }

            arm1.gameObject.AddComponent<Book>();
            arm2.gameObject.AddComponent<Book>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Heavens Door/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "ball breaker",
        DescriptionOverride = "Rotation Energy\nActivate hands to launch a perfect Steel Ball\nIgnores Love Train's Barriers",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Ball Breaker/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Ball Breaker/ballbreaker.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<BBallSpin>();
            arm2.gameObject.AddComponent<BBallSpin>();

            Instance.AddComponent<IgnoreLT>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.97f;
                        }

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Ball Breaker/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "purple haze",
        DescriptionOverride = "Stand of Fugo\nPunch something with its hands to break a capsule on it, and activate hands to automatically break a capsule, affecting anyone within the range with a deadly virus.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Purple Haze/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Purple Haze/purplehaze.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
            arm1.gameObject.AddComponent<PoisonPunch>();
            arm2.gameObject.AddComponent<PoisonPunch>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Purple Haze/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "purple haze distortion",
        DescriptionOverride = "Evolved Stand of Fugo\nPunch something with its front hand to break a capsule on it, and activate its front hand to automatically break a capsule, affecting anyone within the range with a deadlier virus.\nActivate back hand to shoot out capsules.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Purple Haze/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Purple Haze/phd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            arm1.gameObject.AddComponent<DPoisonPunch>();
            arm2.gameObject.AddComponent<CapShoot>();
            middle.gameObject.AddComponent<Barrage>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Purple Haze/phdg.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the world requiem",
        DescriptionOverride = "Stand of Dio\n Interact with chest to stop time\n interact with front hand to shoot a knife that will freeze in midair 2 seconds after being fired\n Press r when the knife is frozen to make it shoot wherever the mouse is pointing",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The World Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/The World Requiem/twr.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            upper.gameObject.AddComponent<Timestop>();
            upper.gameObject.GetComponent<Timestop>().ClockSprite = Mod.TWRClock;
            upper.gameObject.GetComponent<Timestop>().Length = 30f;
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<KnifeShooter>();
            arm2.gameObject.AddComponent<KnifeShooter>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<TWChanger>();
                          limbs.gameObject.GetComponent<TWChanger>().Skin = ModAPI.LoadTexture("Stands/The World Requiem/stw.png");
                          limbs.gameObject.GetComponent<TWChanger>().SkinName = "Shadow The World Requiem";
                          limbs.gameObject.GetComponent<TWChanger>().Hat2 = ModAPI.LoadSprite("Stands/The World Requiem/stwh.png");
                          limbs.gameObject.GetComponent<TWChanger>().color1 = new Color(0.6f, 0.4f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<TWChanger>().Upper2 = ModAPI.LoadSprite("Stands/The World Requiem/b.png");
                          limbs.gameObject.GetComponent<TWChanger>().Middle2 = ModAPI.LoadSprite("Stands/The World Requiem/b.png");
                          limbs.gameObject.GetComponent<TWChanger>().Lower2 = ModAPI.LoadSprite("Stands/The World Requiem/b.png");
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The World Requiem/helm.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/The World Requiem/tank.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = middle.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/The World Requiem/mid.png");
            breaSprite3.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/The World Requiem/low.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "star platinum requiem",
        DescriptionOverride = "Stand of Jotaro\n Interact with chest to create a time bubble, which has 4 different modes.\nActivate front hand to switch between modes, and activate head to use the modes (except the first one which uses the back hand)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Star Platinum Requiem/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Star Platinum Requiem/2.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<SprTimestop>();
            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimestop>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Star Platinum Requiem/spr.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Stands/Star Platinum Requiem/sprhair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.6f, 0f, 1f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum Requiem/sprhair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            GameObject alsoEye = new GameObject();
                        alsoEye.transform.parent = head;
                        alsoEye.transform.localPosition = new Vector3(0f, 0f);
                        alsoEye.transform.localScale = new Vector3(1f, 1f);
                        var eyeSprite = alsoEye.AddComponent<SpriteRenderer>();
                        eyeSprite.sprite = ModAPI.LoadSprite("Stands/Star Platinum Requiem/spreye.png");
                        eyeSprite.material = ModAPI.FindMaterial("VeryBright");
                        eyeSprite.color = new Color(1f, 1f, 1f, 0.50f);
            eyeSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            eyeSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            var eye = ModAPI.CreateLight(head, Color.white, 2.5f, 2.5f);
                        eye.transform.localPosition = new Vector3(0.04f, 0.1f, 0f);


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jotaro",
        DescriptionOverride = "'Yare Yare Daze'\n Interact with chest to spawn Star Platinum",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jotaro/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jotaro/jotaro.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jotaro/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Jotaro/adssaas.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Jotaro/asdasa.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Manga";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.8f, 0.002f); 
                        }

                        foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.05f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.05f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jotaro (part 4)",
        DescriptionOverride = "'You truly are a reliable guy'\n Interact with chest to spawn Star Platinum: The World",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jotaro/thumb2.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jotaro/jotaro4.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum: the world");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Jotaro/jotaro4.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Jotaro/jotaro4hair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Yellow Aura";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Jotaro/p5.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Jotaro/5h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Part 5";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 1f, 0.002f); 
                        }
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jotaro/jotaro4hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jotaro (part 6)",
        DescriptionOverride = "' '\n Interact with chest to spawn Star Platinum (part 6)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jotaro/thumb3.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Jotaro/p6.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>star platinum (part 6)");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jotaro/j6hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "prosciutto",
        DescriptionOverride = "'When we truly think “I'll kill you!” from the bottom of our hearts … by that time, our target's already dead and the deed has already been done!'\n Interact with chest to spawn The Grateful Dead",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Prosciutto/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Prosciutto/prosciutto.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Prosciutto/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>the grateful dead");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "the grateful dead",
        DescriptionOverride = "Stand of Prosciutto\n Touch something and activate its hands to rapidly age it (the user can also use this power)\nActivate its chest to make anything nearby age, aging is relitave to the persons temperature",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/The Grateful Dead/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/The Grateful Dead/tgd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var upper = Instance.transform.Find("Body").Find("UpperBody");

            arm1.gameObject.AddComponent<RotGrab>();
            arm2.gameObject.AddComponent<RotGrab>();
            upper.gameObject.AddComponent<AgeAccel>();


            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          if (limbs.gameObject.name.Contains("Leg"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Foot"))
                          {
                            limbs.gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                          }
                          if (limbs.gameObject.name.Contains("Arm"))
                          {
                            limbs.transform.localScale *= 1.06f;
                          }
                        }
              
            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/The Grateful Dead/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/The Grateful Dead/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/The Grateful Dead/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = upper.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/The Grateful Dead/upper.png");
            breaSprite2.sortingLayerName = upper.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = upper.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("MiddleBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = middle.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/The Grateful Dead/mid.png");
            breaSprite5.sortingLayerName = middle.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = middle.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "lisa",
        DescriptionOverride = "'I'm not teaching you the Ripple to save your life. I'm teaching you to become warriors'\n Interact with head to Charge Hamon\n Interact with hands to use Zoom Punch(3 hamon)\n Interact with chest to use Sunlight Yellow Overdrive(5 hamon)\n Interact with middle body to Heal Wounds(3 hamon)",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Lisa/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Lisa/lisa.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            
            head.gameObject.AddComponent<Hamon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Lisa/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "doppio",
        DescriptionOverride = "'Tururururururu'\n Interact with head to erase time\n Interact with arms to use King Crimsons arms\nInteract with chest to turn into Diavolo",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Doppio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Doppio/doppio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            upper.gameObject.AddComponent<DoppioDiavolo>();
            
            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeSkip>();
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Doppio/blue_doppio.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Doppio/blue_doppio_hair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Doppio/young.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Young";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Doppio/yhair.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 1f, 1f, 0.002f); 
                        }

            head.gameObject.AddComponent<Epitaph>();
            arm1.gameObject.AddComponent<DArmSummon>();
            arm2.gameObject.AddComponent<DArmSummon>();
            arm1.gameObject.GetComponent<DArmSummon>().StandName = ("<color=#d9caf2>GJMR <color=white>king crimson");
            arm2.gameObject.GetComponent<DArmSummon>().StandName = ("<color=#d9caf2>GJMR <color=white>king crimson");

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Doppio/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "kars",
        DescriptionOverride = "'Do you not wish to conquer the sun?! Do you not wish to rule over all? Do you not wish to be afraid of nothing?!'\n Activate hands to use the Brilliant Bone Blade.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Kars/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Kars/kars.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            arm1.gameObject.AddComponent<BoneBlade>();
            arm2.gameObject.AddComponent<BoneBlade>();

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 1.001f;
                          Limbs.Vitality *= 0.5f;
            Limbs.RegenerationSpeed += 250f;
            Limbs.ImpactPainMultiplier *= 0.5f;
            Limbs.InitialHealth += 750f;
            Limbs.Health = Limbs.InitialHealth;
            Limbs.BreakingThreshold += 500f;
            Limbs.BaseStrength += 20f;
            Limbs.ShotDamageMultiplier = Math.Max(0.0f, Limbs.ShotDamageMultiplier - 5f);
            Limbs.Wince(10f);
            Limbs.gameObject.AddComponent<PillarmenRegen>();
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }
          
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "esidisi",
        DescriptionOverride = "'Men with a look like that in their eyes die quickly when they run into me.'\nActivate head to enter Flame Mode, while in flame mode punching anything will transfer heat to them and activating his hands will fire his own blood vesels, which will heat up whatever they hit.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Esidisi/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Esidisi/esidisi.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<FlameMode>();
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Esidisi/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 1.001f;
                          Limbs.Vitality *= 0.5f;
            Limbs.RegenerationSpeed += 250f;
            Limbs.ImpactPainMultiplier *= 0.5f;
            Limbs.InitialHealth += 750f;
            Limbs.Health = Limbs.InitialHealth;
            Limbs.BreakingThreshold += 500f;
            Limbs.BaseStrength += 20f;
            Limbs.ShotDamageMultiplier = Math.Max(0.0f, Limbs.ShotDamageMultiplier - 5f);
            Limbs.Wince(10f);
            Limbs.gameObject.AddComponent<PillarmenRegen>();
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "wamuu",
        DescriptionOverride = "'I have no regrets... from the bottom of my heart, I am grateful to have witnessed your growth.'\nActivate head to shoot the Atmospheric Rift.\nPoint at something with hands and use them to use the Divine Sandstorm.\nActivate chest to use the Wind Suit move.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Wamuu/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Wamuu/wamuu.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            head.gameObject.AddComponent<AtmoRift>();
            arm1.gameObject.AddComponent<DivineSandstorm>();
            arm2.gameObject.AddComponent<DivineSandstorm>();
            upper.gameObject.AddComponent<WindSuit>();
            

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Wamuu/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 1.001f;
                          Limbs.Vitality *= 0.5f;
            Limbs.RegenerationSpeed += 250f;
            Limbs.ImpactPainMultiplier *= 0.5f;
            Limbs.InitialHealth += 750f;
            Limbs.Health = Limbs.InitialHealth;
            Limbs.BreakingThreshold += 500f;
            Limbs.BaseStrength += 20f;
            Limbs.ShotDamageMultiplier = Math.Max(0.0f, Limbs.ShotDamageMultiplier - 5f);
            Limbs.Wince(10f);
            Limbs.gameObject.AddComponent<PillarmenRegen>();
                if(Limbs.gameObject.name.Contains("Head")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1f);
            }
            if(Limbs.gameObject.name.Contains("MiddleBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerBody")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperLeg")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("LowerLeg")) 
            { 
                Limbs.gameObject.transform.localScale = new Vector3(1.0f, 1f);
            }
            if(Limbs.gameObject.name.Contains("Foot")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1f, 1f);
            }
            if(Limbs.gameObject.name.Contains("UpperArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.2f, 1.1f);
            }
            if(Limbs.gameObject.name.Contains("LowerArm")) 
            {
                Limbs.gameObject.transform.localScale = new Vector3(1.1f, 1f);
            }
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    );
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "josuke (jojolion)",
        DescriptionOverride = "'Who the hell am I?'\n Interact with chest to spawn Soft & Wet",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Josuk8/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Josuk8/josuk8.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>soft and wet");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
                      
                       foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Josuk8/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Josuk8/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.5f, 0f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Josuk8/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "josefumi",
        DescriptionOverride = "'If I can be even a little help to Holy...... That's my precious image of happiness.'\n Interact with chest to spawn Soft & Wet",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Josefumi/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Josefumi/josefumi.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>soft and wet");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Josefumi/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "fugo",
        DescriptionOverride = "'You stupid delinquent! Are you messing with me!?'\n Interact with chest to spawn Purple Haze",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Fugo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Fugo/fugo.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Fugo/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>purple haze");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Fugo/m2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Manga";
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Fugo/m.png");
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.7f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "narancia",
        DescriptionOverride = "'If I can't find your breath all because the fire's too big... then I'll just have to make it bigger!'\n Interact with chest to spawn Aerosmith",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Narancia/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Narancia/narancia.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<PlaneSummon>();

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Narancia/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Narancia/young.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Young";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0.5f, 0f, 0.002f); 
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("PPSH"),
                    NameOverride = "<color=#d9caf2>GJMR <color=white>aerosmith",
                    DescriptionOverride = "Stand of Narancia\n Use to shoot",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Stands/Aerosmith/thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Aerosmith/aerosmith.png");
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
					}
				}
			);
      ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = "<color=#d9caf2>GJMR <color=white>tusk: act 1",
                    DescriptionOverride = "Stand of Johnny.\nBoosts nail spin. Can be evolved into Act 2 by putting the Golden Rectangle into the users chest.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Stands/Tusk/1thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Tusk/act1.png");
                        var properties = ModAPI.FindPhysicalProperties("Human");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
					}
				}
			);
      ModAPI.Register(
                new Modification()
                {
                    OriginalItem = ModAPI.FindSpawnable("Brick"),
                    NameOverride = "<color=#d9caf2>GJMR <color=white>tusk: act 2",
                    DescriptionOverride = "Stand of Johnny\nBoosts nail spin. Can be evolved into Act 3 by touching Jesus' hands to the users chest.",
                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                    ThumbnailOverride = ModAPI.LoadSprite("Stands/Tusk/2thumb.png"),
                    AfterSpawn = (Instance) =>
                    {
                        Instance.GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("Stands/Tusk/act2.png");
                        var properties = ModAPI.FindPhysicalProperties("Human");
                        Instance.GetComponent<PhysicalBehaviour>().Properties = properties;
                        Instance.FixColliders();
                        Instance.GetComponent<PhysicalBehaviour>().rigidbody.gravityScale = 0f;
					}
				}
			);
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "abbacchio",
        DescriptionOverride = "'I'll use my Stand to solve the mystery!'\n Interact with chest to spawn Moody Blues",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Abbacchio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Abbacchio/abbacchio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>moody blues");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Abbacchio/abbacchio_manga.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Manga";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.7f, 0.002f); 
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Abbacchio/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "rohan",
        DescriptionOverride = "'I refuse.'\n Interact with chest to spawn Heaven's Door",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Rohan/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Rohan/rohan.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>heavens door");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.yellow;

             foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                         limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Rohan/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Bites The Dust";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.7f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Rohan/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Rohan/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 1f, 0f, 0.002f); 
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Rohan/3h.png");
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Rohan/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "mikitaka",
        DescriptionOverride = "'Alien? Yes, that is the term. I'm an Alien!'\n Open the context menu on Mikitaka to be able to make him transform into any object",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Mikitaka/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Mikitaka/mikitaka.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<Alien>();
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Mikitaka/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "made in heaven",
        DescriptionOverride = "Stand of Pucci\n interact with chest to gradually accelerate time.\nAt the peak of Time Acceleration, activating MIH's glowing head will reset the universe.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Made In Heaven/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Made In Heaven/mih.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<Blitz>();
            arm2.gameObject.AddComponent<TWabilities>();

              upper.gameObject.AddComponent<TimeAccelerate>();

              foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<IgnoreTimeFastThing>();
                          limbs.gameObject.AddComponent<TuskChanger>();
                          limbs.gameObject.GetComponent<TuskChanger>().Skin = ModAPI.LoadTexture("Stands/Made In Heaven/2.png");
                          limbs.gameObject.GetComponent<TuskChanger>().Hat2 = ModAPI.LoadSprite("Stands/Made In Heaven/f2.png");
                          limbs.gameObject.GetComponent<TuskChanger>().SkinName = "Made In Galaxy";
                          limbs.gameObject.GetComponent<TuskChanger>().Dress2 = ModAPI.LoadSprite("Stands/Made In Heaven/h2.png");
                        }

            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = lower.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Made In Heaven/horse.png");
            breaSprite3.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Made In Heaven/flower.png");
            breaSprite2.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;




            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "diver down",
        DescriptionOverride = "Stand of Anasui\nInteract with head to be able to enter in and out of objects.\nPoint at someone with the back hand and activate it to put Diver Down inside of them, granting them more protection.\nPunch an object with the front hand to store a barrage in it and activate the front hand to unleash all stored barrages.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Diver Down/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Diver Down/diverdown.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            head.gameObject.AddComponent<Dive>();
            arm1.gameObject.AddComponent<PunchStorage>();
            arm2.gameObject.AddComponent<ArmourGiver>();


            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Diver Down/head.png");
            breaSprite.sortingLayerName = "Top";
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


                        var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("UpperBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Stands/Diver Down/tank.png");
            breaSprite2.sortingLayerName = "Top";




            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "moody blues",
        DescriptionOverride = "Stand of Abbachio\nPoint at an object and activate its hands to transform into that object temporarily.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Moody Blues/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Moody Blues/mb.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

            arm1.gameObject.AddComponent<MoodyBlues>();
            arm2.gameObject.AddComponent<MoodyBlues>();


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "risotto",
        DescriptionOverride = "'I can't wait to see the look on your face as you die! I win! I'll send your head flying!'\n Interact with chest to summon Metallica.\nWhile the stand is active, pointing at someone and activating the front hand will draw blood from them and increase the iron metre.\nActivating the head will make the user invisible, activating the back hand while not pointing at a limb will create throwable scissors, and activating the back hand while pointing at a limb will create razors inside of the limb.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Risotto/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Risotto/risotto.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            upper.gameObject.AddComponent<MetallicaSummon>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Risotto/hair.png");
            breaSprite.sortingLayerName = "Top";
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Users/Risotto/waist.png");
            breaSprite.sortingLayerName = "Top";
            breaSprite.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "cioccolata",
        DescriptionOverride = "'Show me your despair as you fall!'\n Interact with chest to spawn Green Day",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Cioccolata/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Cioccolata/cioccolata.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>green day");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.green;
            

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Head"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = head.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Users/Cioccolata/hair.png");
            breaSprite2.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite2.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

                       var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Cioccolata/robe.png");
            breaSprite.sortingLayerName = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = Instance.GetComponent<PersonBehaviour>().Limbs[4].gameObject.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<PucciSkinChanger>();
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Skin = ModAPI.LoadTexture("Users/Cioccolata/2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Cioccolata/robe2.png");
                          limbs.gameObject.GetComponent<PucciSkinChanger>().SkinName = "Doctor";
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "green day",
        DescriptionOverride = "Stand of Cioccolata\n Activate chest to toggle it's ability, displaying numbers above everybodys head indicating their current height. The lower the height, the more damage their skin will take, and if they are above Green Day, their skin will start to heal.\nActivate the head of the user to fill their wounds with mold.\nActivate the hands of the user to launch them off like a boomerang, stabbing anything on it's way back.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Green Day/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Green Day/gd.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var upper = Instance.transform.Find("Body").Find("UpperBody");

              upper.gameObject.AddComponent<DistanceVirus>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();
              
            var brea3 = new GameObject("brea3");
                        brea3.transform.SetParent(Instance.transform.Find("FrontArm").Find("UpperArmFront"));
                        brea3.transform.localPosition = new Vector3(0f, 0f);
                        brea3.transform.localScale = ar1.transform.localScale;
                        var breaSprite3 = brea3.AddComponent<SpriteRenderer>();
                        breaSprite3.sprite = ModAPI.LoadSprite("Stands/Green Day/arm.png");
            breaSprite3.sortingLayerName = ar1.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite3.sortingOrder = ar1.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea4 = new GameObject("brea4");
                        brea4.transform.SetParent(Instance.transform.Find("BackArm").Find("UpperArm"));
                        brea4.transform.localPosition = new Vector3(0f, 0f);
                        brea4.transform.localScale = ar2.transform.localScale;
                        var breaSprite4 = brea4.AddComponent<SpriteRenderer>();
                        breaSprite4.sprite = ModAPI.LoadSprite("Stands/Green Day/arm.png");
            breaSprite4.sortingLayerName = ar2.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite4.sortingOrder = ar2.GetComponent<SpriteRenderer>().sortingOrder - 1;

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Green Day/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;



            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "jesus",
        DescriptionOverride = "Evolves users of Tusk Act 2 into Tusk Act 3 by touching their chest.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Jesus/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Jesus/jesus.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            arm1.gameObject.AddComponent<jesustouch>();
            arm2.gameObject.AddComponent<jesustouch>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Jesus/hair.png");
            breaSprite.sortingLayerName = "Top";
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea2 = new GameObject("brea2");
                        brea2.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea2.transform.localPosition = new Vector3(0f, 0f);
                        brea2.transform.localScale = lower.transform.localScale;
                        var breaSprite2 = brea2.AddComponent<SpriteRenderer>();
                        breaSprite2.sprite = ModAPI.LoadSprite("Users/Jesus/lower.png");
            breaSprite.sortingLayerName = "Top";
            breaSprite.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;




            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "kiss",
        DescriptionOverride = "Stand of Ermes\nPunch an object and activate its hands to place a sticker on the object, making a duplicate of it. Activate the same hand again to send the objects flying together, making an explosion when they hit eachother.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Kiss/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Kiss/kiss.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

              arm1.gameObject.AddComponent<Kiss>();
              arm2.gameObject.AddComponent<Kiss>();

              var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();

              var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Kiss/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "blackmore",
        DescriptionOverride = "'All of you will repent for your collective sins! All of you, in the other world.\n Interact with chest to summon Catch The Rainbow\nWhile the stand is active, activating his lower legs will allow him to walk on rain, activating his back hand will fire rain barriers, activating his front hand will fire rain shards and activating his head will entangle him in the rain.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Blackmore/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Blackmore/blackmore.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            upper.gameObject.AddComponent<CtrSummon>();

            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Blackmore/mask.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
            limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Blackmore/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 1f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Blackmore/h2.png");
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "ghiaccio",
        DescriptionOverride = "'You know Paris, France? In English they pronounce it 'Pari-IS', but everyone else pronounces it as the French do, without the S. But with Venezia, everybody pronounces it the English way, 'Ven-ICE'. There's 'The Merchant of Venice', 'Death in Venice'... WHY, though? Why isn't the title 'The Merchant of Venezia'? Are you shitting me? This takes place in Italy, so use the Italian name, dammit! That shit pisses me off! Bunch of dumbasses!'\n interact with chest to summon White Album",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Ghiaccio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Ghiaccio/ghiaccio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>white album");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(0f, 1f, 1f, 1f);
            upper.gameObject.GetComponent<Summon>().Wearable = true;
            

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
  ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "white album",
        DescriptionOverride = "Stand of Ghiaccio\n When summoned,  ",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/White Album/wa.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        }

                        var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/White Album/hat.png");
                        breaSprite.color = new Color(1f, 1f, 1f, 0.6f);
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = "cloud suit",
        DescriptionOverride = " ",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("cloudsuit.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        }

                        var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = lower.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("cmask.png");
                        breaSprite.color = new Color(1f, 1f, 1f, 0.5f);
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "oasis",
        DescriptionOverride = "",
        CategoryOverride = ModAPI.FindCategory(" "),
        ThumbnailOverride = ModAPI.LoadSprite("thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Oasis/oasis.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.GetComponent<SpriteRenderer>().sortingLayerName = "Top";
                        }

            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "secco",
        DescriptionOverride = "'You're nothing to me now that you've lost!'\nSpawns with oasis activated. Activating the head while the stand is active will let Secco dive into the ground.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Oasis/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Stands/Oasis/secco.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var ar1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
            var ar2 = Instance.transform.Find("BackArm").Find("UpperArm");
              var fl2 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
              var l2 = Instance.transform.Find("BackLeg").Find("LowerLeg");
              var upper = Instance.transform.Find("Body").Find("UpperBody");

              upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>oasis");
            upper.gameObject.GetComponent<Summon>().GeneralColour = new Color(1f, 0.6f, 0f, 1f);
            upper.gameObject.GetComponent<Summon>().s = true;
            upper.gameObject.GetComponent<Summon>().Wearable = true;

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Stands/Oasis/doctor.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Doctor";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0f, 0.3f, 1f, 0.002f);
                        }


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "ermes",
        DescriptionOverride = "'Revenge is for settling a score with your own fate!'\n interact with chest to summon Kiss",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Ermes/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Ermes/ermes.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>kiss");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.magenta;
            
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "emporio",
        DescriptionOverride = "'My name... My name is Emporio.'",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Emporio/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/Emporio/emporio.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            foreach (var Limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          Limbs.transform.root.localScale *= 0.99f;
                        }

                        foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Emporio/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(0.8f, 0f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Emporio/h2.png");
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Emporio/hat.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "foo fighters",
        DescriptionOverride = "'I'll put an FF bullet into that brain!'\n Spawns as a host of FF. Activate their back hand to shoot a barrage of bullets, activate their front hand while touching a limb to heal it, and activate their head to eject the plankton. Can be healed by consuming water from the water cup.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/F.F/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Users/F.F/ff.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");

            head.gameObject.AddComponent<FFHost>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/F.F/1.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/F.F/1h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Ghost";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 1f, 0.7f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/F.F/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/F.F/2h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Pallete";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0f, 0.5f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3 = ModAPI.LoadTexture("Users/F.F/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat4 = ModAPI.LoadSprite("Users/F.F/3h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin3Name = "Guard";
                          limbs.gameObject.GetComponent<SkinChanger>().color3 = new Color(0f, 0f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin4 = ModAPI.LoadTexture("Users/F.F/4.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat5 = ModAPI.LoadSprite("Users/F.F/4h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin4Name = "Alt Pallete 2";
                          limbs.gameObject.GetComponent<SkinChanger>().color4 = new Color(1f, 1f, 0f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin5 = ModAPI.LoadTexture("Users/F.F/5.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat6 = ModAPI.LoadSprite("Users/F.F/5h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin5Name = "Half Stand";
                          limbs.gameObject.GetComponent<SkinChanger>().color5 = new Color(0f, 1f, 0f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin6 = ModAPI.LoadTexture("Users/F.F/6.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat7 = ModAPI.LoadSprite("Users/F.F/6h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin6Name = "Alt Pallete 3";
                          limbs.gameObject.GetComponent<SkinChanger>().color6 = new Color(1f, 0f, 0f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Skin7 = ModAPI.LoadTexture("Users/F.F/7.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Hat8 = ModAPI.LoadSprite("Users/F.F/7h.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin7Name = "Alt Pallete 4";
                          limbs.gameObject.GetComponent<SkinChanger>().color7 = new Color(1f, 0f, 0.6f, 0.002f);
                        }

                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/F.F/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Android"),
        NameOverride = ModTag + "underworld",
        DescriptionOverride = "Stand of Donatello.\n Activate hands while touching the ground to unearth the memorys of random objects.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Stands/Underworld/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var upper = Instance.transform.Find("Body").Find("UpperBody");
            var skin = ModAPI.LoadTexture("Stands/Underworld/underworld.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");

            arm1.gameObject.AddComponent<Unearth>();
            arm2.gameObject.AddComponent<Unearth>();

            var middle = Instance.transform.Find("Body").Find("MiddleBody");
            middle.gameObject.AddComponent<Barrage>();


                      var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Stands/Underworld/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;

            var brea5 = new GameObject("brea5");
                        brea5.transform.SetParent(Instance.transform.Find("Body").Find("LowerBody"));
                        brea5.transform.localPosition = new Vector3(0f, 0f);
                        brea5.transform.localScale = lower.transform.localScale;
                        var breaSprite5 = brea5.AddComponent<SpriteRenderer>();
                        breaSprite5.sprite = ModAPI.LoadSprite("Stands/Underworld/waist.png");
            breaSprite5.sortingLayerName = lower.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite5.sortingOrder = lower.GetComponent<SpriteRenderer>().sortingOrder + 1;


            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "donatello",
        DescriptionOverride = "'I can't die here! I have a right to be happy!'\n Interact with chest to spawn Underworld",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Donatello/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Donatello/d.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            upper.gameObject.AddComponent<Summon>();
            upper.gameObject.GetComponent<Summon>().StandName = ("<color=#d9caf2>GJMR <color=white>underworld");
            upper.gameObject.GetComponent<Summon>().GeneralColour = Color.white;
            
            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Donatello/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "rikiel",
        DescriptionOverride = "'I'm going to reclaim my life, with my hands! I'm Apollo 11!!\n Activate front hand to summon Sky High, and activate Sky High to direct rods towards whatever direction Rikiel's front hand is pointing.",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Rikiel/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Rikiel/rikiel.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");

            arm1.gameObject.AddComponent<SkySummon>();

            foreach (var limbs in Instance.GetComponent<PersonBehaviour>().Limbs)
                        {
                          limbs.gameObject.AddComponent<SkinChanger>();
                          limbs.gameObject.GetComponent<SkinChanger>().Skin = ModAPI.LoadTexture("Users/Rikiel/2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().SkinName = "Alt Palette";
                          limbs.gameObject.GetComponent<SkinChanger>().color1 = new Color(1f, 0f, 0.3f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Hat2 = ModAPI.LoadSprite("Users/Rikiel/h2.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2 = ModAPI.LoadTexture("Users/Rikiel/3.png");
                          limbs.gameObject.GetComponent<SkinChanger>().Skin2Name = "Alt Palette 2";
                          limbs.gameObject.GetComponent<SkinChanger>().color2 = new Color(0.7f, 0f, 1f, 0.002f);
                          limbs.gameObject.GetComponent<SkinChanger>().Hat3 = ModAPI.LoadSprite("Users/Rikiel/h3.png");
                        }
            
            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Rikiel/hair.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
    new Modification()
    {
        OriginalItem = ModAPI.FindSpawnable("Human"),
        NameOverride = ModTag + "ungalo",
        DescriptionOverride = "'All I've done up 'till now is wander around aimlessly, just sinking lower and lower, without knowing why... but now, I get it! I existed for this 'ability'!'",
        CategoryOverride = ModAPI.FindCategory("GJJMR"),
        ThumbnailOverride = ModAPI.LoadSprite("Users/Ungalo/thumb.png"),
        AfterSpawn = (Instance) =>
        {
          var person = Instance.GetComponent<PersonBehaviour>();

            var head = Instance.transform.Find("Head");
            var skin = ModAPI.LoadTexture("Users/Ungalo/ungalo.png");
            var flesh = ModAPI.LoadTexture("flesh layer.png");
            var bone = ModAPI.LoadTexture("bone layer.png");
            var arm1 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
            var arm2 = Instance.transform.Find("BackArm").Find("LowerArm");
            var lower = Instance.transform.Find("Body").Find("LowerBody");
            var upper = Instance.transform.Find("Body").Find("UpperBody");


            
            var brea = new GameObject("brea");
                        brea.transform.SetParent(Instance.transform.Find("Head"));
                        brea.transform.localPosition = new Vector3(0f, 0f);
                        brea.transform.localScale = head.transform.localScale;
                        var breaSprite = brea.AddComponent<SpriteRenderer>();
                        breaSprite.sprite = ModAPI.LoadSprite("Users/Ungalo/head.png");
            breaSprite.sortingLayerName = head.GetComponent<SpriteRenderer>().sortingLayerName;
            breaSprite.sortingOrder = head.GetComponent<SpriteRenderer>().sortingOrder + 1;
            
            person.SetBodyTextures(skin, flesh, bone, 1);
         }
      }
    ); 
    ModAPI.Register(
                                new Modification()
                                {
                                    OriginalItem = ModAPI.FindSpawnable("Human"),
                                    NameOverride = ModTag + "scary monsters",
                                    DescriptionOverride = "Stand of Diego (Scary Monsters)",
                                    CategoryOverride = ModAPI.FindCategory("GJJMR"),
                                    ThumbnailOverride = ModAPI.LoadSprite("smthumb.png"),
                                    AfterSpawn = (Instance) =>
                                    {

                                      var person = Instance.GetComponent<PersonBehaviour>();

                                        Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("scleg.png");
  
                                        Instance.transform.Find("BackLeg").Find("UpperLeg").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("scleg.png");

                                        Instance.transform.Find("FrontLeg").Find("LowerLegFront").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("scll.png");

                                        Instance.transform.Find("BackLeg").Find("LowerLeg").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("scll.png");

                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("body.png");

                                        Instance.transform.Find("Head").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("head.png");

                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ua.png");


                                        Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("ua.png");

                                        Instance.AddComponent<MonsterSummon>();


                                        Instance.transform.Find("FrontArm").Find("LowerArmFront").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("la.png");


                                        Instance.transform.Find("BackArm").Find("LowerArm").GetComponent<SpriteRenderer>().sprite = ModAPI.LoadSprite("la.png");

                                         var body1 = Instance.transform.Find("Body").Find("LowerBody");

                                        var hand1 = Instance.transform.Find("FrontArm").Find("UpperArmFront");
                                        hand1.localPosition = new Vector2(0.7f, -0.53f);

                                        var hand2 = Instance.transform.Find("BackArm").Find("UpperArm");
                                        hand2.localPosition = new Vector2(0.7f, -0.53f);

                                        var hand3 = Instance.transform.Find("FrontArm").Find("LowerArmFront");
                                        hand3.localPosition = new Vector2(0.7f, -0.91f);

                                        var hand4 = Instance.transform.Find("BackArm").Find("LowerArm");
                                        hand4.localPosition = new Vector2(0.7f, -0.91f);

                                         var headyss = Instance.transform.Find("Head");
                                                 var phys12 = headyss.GetComponent<PhysicalBehaviour>();
                                                 var prop12 = ModAPI.FindPhysicalProperties("Human");
                                                 prop12.Sharp = true;
                                                 prop12.SharpAxes = new[]
                                                 {
                                                     new SharpAxis(Vector2.right, 0f, 0.15f, true, true),
                                                 };
                                                 phys12.Properties = prop12;


                                        var phys1 = hand4.GetComponent<PhysicalBehaviour>();
                                            var prop = ModAPI.FindPhysicalProperties("Human");
                                            prop.Sharp = true;
                                            prop.SharpAxes = new[]
                                            {
                                                new SharpAxis(Vector2.left, 0f, 0f, false, true),
                                            };
                                            phys1.Properties = prop;
                                            var phys2 = hand3.GetComponent<PhysicalBehaviour>();
                                            phys2.Properties = prop;

                                        var leg1 = Instance.transform.Find("FrontLeg").Find("UpperLegFront");
                                        leg1.localPosition = new Vector2(-0.25f, -0.30f);

                                        var leg2 = Instance.transform.Find("BackLeg").Find("UpperLeg");
                                        leg2.localPosition = new Vector2(-0.25f, -0.30f);

                                        var leg3 = Instance.transform.Find("FrontLeg").Find("LowerLegFront");
                                        leg3.localPosition = new Vector2(-0.25f, -0.75f);

                                        var leg4 = Instance.transform.Find("BackLeg").Find("LowerLeg");
                                        leg4.localPosition = new Vector2(-0.25f, -0.75f);

                                        var headys = Instance.transform.Find("Head");
                                        headys.localPosition = new Vector2(1.3f, 0.35f);
                                        

                                        JointAngleLimits2D limits = Instance.transform.Find("Head").GetComponent<HingeJoint2D>().limits;
                                        limits.min = -15;
                                        limits.max = 5;
                                        Instance.transform.Find("Head").GetComponent<HingeJoint2D>().limits = limits;

                                        Instance.transform.Find("Body").Find("MiddleBody").GetComponent<PhysicalBehaviour>().Disintegrate();
                                        Instance.transform.Find("Body").Find("UpperBody").GetComponent<PhysicalBehaviour>().Disintegrate();
                                        Instance.transform.Find("BackLeg").Find("Foot").gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                                        Instance.transform.Find("FrontLeg").Find("FootFront").gameObject.GetComponent<PhysicalBehaviour>().Disintegrate();
                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().HasBrain = true;

                                        if (Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().FakeUprightForce != 0.025f)
                                        {
                                            Instance.transform.Find("Body").Find("LowerBody").localPosition = new Vector3(-0.35f, -0.08f);
                                        }

                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().FakeUprightForce = 0.025f;
                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<Rigidbody2D>().mass = 5f;

                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;


                                        Instance.transform.Find("Body").Find("LowerBody").gameObject.AddComponent<BoxCollider2D>();

                                        Instance.transform.Find("BackLeg").Find("LowerLeg").gameObject.AddComponent<BoxCollider2D>();

                                        Instance.transform.Find("FrontLeg").Find("LowerLegFront").gameObject.AddComponent<BoxCollider2D>();

                                        Instance.transform.Find("Head").gameObject.AddComponent<BoxCollider2D>();
                                        Instance.transform.Find("Head").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("Head").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;

                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").gameObject.AddComponent<BoxCollider2D>();
                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;

                                        Instance.transform.Find("FrontArm").Find("LowerArmFront").gameObject.AddComponent<BoxCollider2D>();
                                        Instance.transform.Find("FrontArm").Find("LowerArmFront").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("FrontArm").Find("LowerArmFront").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;

                                        Instance.transform.Find("BackArm").Find("UpperArm").gameObject.AddComponent<BoxCollider2D>();
                                        Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;

                                        Instance.transform.Find("BackArm").Find("LowerArm").gameObject.AddComponent<BoxCollider2D>();
                                        Instance.transform.Find("BackArm").Find("LowerArm").GetComponent<LimbBehaviour>().CirculationBehaviour.IsPump = true;
                                        Instance.transform.Find("BackArm").Find("LowerArm").GetComponent<LimbBehaviour>().CirculationBehaviour.WasInitiallyPumping = true;

                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<HingeJoint2D>().connectedBody = Instance.transform.Find("Body").Find("LowerBody").GetComponent<Rigidbody2D>();
                                        Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<HingeJoint2D>().connectedBody = Instance.transform.Find("Body").Find("LowerBody").GetComponent<Rigidbody2D>();
                                        Instance.transform.Find("Head").GetComponent<HingeJoint2D>().connectedBody = Instance.transform.Find("Body").Find("LowerBody").GetComponent<Rigidbody2D>();
                                        Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<LimbBehaviour>().ConnectedLimbs.Add(Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>());
                                        Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<LimbBehaviour>().ConnectedLimbs.Add(Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>());

                                        Instance.transform.Find("Head").GetComponent<LimbBehaviour>().ConnectedLimbs.Add(Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>());

                                        Instance.transform.Find("Body").Find("LowerBody").GetComponent<LimbBehaviour>().CirculationBehaviour.PushesTo = new CirculationBehaviour[]{
                                                Instance.transform.Find("BackArm").Find("UpperArm").GetComponent<CirculationBehaviour>(),
                                                Instance.transform.Find("FrontArm").Find("UpperArmFront").GetComponent<CirculationBehaviour>(),
                                                Instance.transform.Find("Head").GetComponent<CirculationBehaviour>(),
                                                Instance.transform.Find("BackLeg").Find("UpperLeg").GetComponent<CirculationBehaviour>(),
                                                Instance.transform.Find("FrontLeg").Find("UpperLegFront").GetComponent<CirculationBehaviour>()
                                            };

                                        var allColliders = Instance.GetComponentsInChildren<Collider2D>();
                                        foreach (var a in allColliders)
                                            foreach (var b in allColliders)
                                                Physics2D.IgnoreCollision(a, b);


                                         foreach (var body in person.Limbs)
                                            {
                                                 body.BaseStrength *= 3f;
                                                 body.Health *= 500f;
                                                 body.BreakingThreshold *= 12f;
                                    } }
                                });
    }
    public class Regenjuice : LifeSyringe.LifeSerumLiquid
{
    public Regenjuice()
    {
       Color = Liquid.GetLiquid("BLOOD").Color;
    }
}
public class FFRegenjuice : LifeSyringe.LifeSerumLiquid
{
    public FFRegenjuice()
    {
       Color = new Color(0.1f, 1f, 0.5f);
    }
}
public class Acidjuice : AcidSyringe.AcidLiquid
{
    public Acidjuice()
    {
        Color = new Color(0.7f, 0f, 1f);
    }
}
    }
}
