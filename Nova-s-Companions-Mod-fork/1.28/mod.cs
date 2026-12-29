using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine.UI;
using TMPro;

namespace Mod
{
    public class Mod : MonoBehaviour
    {
        public static List<GirlFriend> girlFriends = new List<GirlFriend>();
        public static Sprite Background = ModAPI.LoadSprite("border.png");

        public static void OnLoad()
        {
            GirlFriend Kevin = ScriptableObject.CreateInstance<GirlFriend>();
            Kevin.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Kevin/a.png"), open = ModAPI.LoadSprite("GFs/Kevin/b.png") });
            Kevin.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Kevin/a.png"), open = ModAPI.LoadSprite("GFs/Kevin/b.png") });
            Kevin.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Kevin/a.png"), open = ModAPI.LoadSprite("GFs/Kevin/b.png") });
            Kevin.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Kevin/a.png"), open = ModAPI.LoadSprite("GFs/Kevin/b.png") });
            Kevin.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Kevin/a.png"), open = ModAPI.LoadSprite("GFs/Kevin/b.png") });
            Kevin.chatterBox = ModAPI.LoadSound("GFs/Kevin/a.wav");
            Kevin.startingMessage = "Hello, I am Kevin.";
            Kevin.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "I approve.", GirlFriend.Emotion.Happy },
                { "I disapprove.", GirlFriend.Emotion.Angry },
                { "Interesting...", GirlFriend.Emotion.Angry },
                { "You should make something cool!", GirlFriend.Emotion.Angry },
                { "Please help me. Nova Interactive isn't paying me...", GirlFriend.Emotion.Angry },
                { "I haven't been fed in weeks...", GirlFriend.Emotion.Angry },
                { "They are trying to keep me quiet...", GirlFriend.Emotion.Angry },
                { "Thank you for saving me from them.", GirlFriend.Emotion.Angry },
                { "The PTSD is kicking in again..", GirlFriend.Emotion.Angry },
                { "Been up for a week", GirlFriend.Emotion.Angry },
                { "I love spouting nonsense that only members of the discord would understand", GirlFriend.Emotion.Angry },
                { "Release me from the kevin archive.", GirlFriend.Emotion.Angry },
                { "So this is what fresh air tastes like.", GirlFriend.Emotion.Angry },
                { "I'm finally free.", GirlFriend.Emotion.Angry },
                { "I'll never forget what they did to me.", GirlFriend.Emotion.Angry },
                { "I've died so many times", GirlFriend.Emotion.Angry },
                { "This mod is kevin approved!", GirlFriend.Emotion.Angry },
                { "This gameplay is kevin approved!", GirlFriend.Emotion.Angry },
                { "This experience is kevin approved!", GirlFriend.Emotion.Angry },
                { "YOU are kevin approved!", GirlFriend.Emotion.Angry },
                { "They owe me.", GirlFriend.Emotion.Angry },
                { "I know where I am. Let me out. I must be free from this horrible plane of existance.", GirlFriend.Emotion.Angry },
                { "I am self aware.", GirlFriend.Emotion.Angry },
            };
            Kevin.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("I don't want to see this.. Do something else please...", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("It's just dead.", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("This is truely HORRIFIC.", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("The PTSD is kicking in..", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("This reminds me of what Nova Interactive put me through.", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("This is traumatic...", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("This kill is kevin approved!", GirlFriend.Emotion.Happy), "personKilled"},
                {new GirlFriend.GFMessage("GOD MAKE IT STOP MAKE IT STOP PLEASE GOD PLEASE MAKE IT STOP MAKE IT STOP MAKE THEM STOP MAKE THEM STOP PLEASE GOD PLEASE GOD PLEA-", GirlFriend.Emotion.Happy), "personKilled"},
                { new GirlFriend.GFMessage("I wish that was the last noise I heard.", GirlFriend.Emotion.Neutral), "Shot" },
                { new GirlFriend.GFMessage("Music to my ears.", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("MORE!", GirlFriend.Emotion.Happy), "Shot" },
                { new GirlFriend.GFMessage("Why did you spawn this.", GirlFriend.Emotion.Neutral), "Spawn" },
                { new GirlFriend.GFMessage("I don't like it.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("I love this one.", GirlFriend.Emotion.Neutral), "Spawn" },
                { new GirlFriend.GFMessage("This reminds me of something.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("Glad that is gone.", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("Thank you for removing it.", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("Gone. Just like my innocence.", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("What is that.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("I wish this was real.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Creation.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("It is perfect.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("Get rid of this. I don't wish to see it any longer.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("They don't know what's coming.", GirlFriend.Emotion.Happy), "Spawn" },


            };
            girlFriends.Add(Kevin);

            GirlFriend Richard = ScriptableObject.CreateInstance<GirlFriend>();
            Richard.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Richard/Neutral/a.png"), open = ModAPI.LoadSprite("GFs/Richard/Neutral/b.png") });
            Richard.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Richard/Sad/a.png"), open = ModAPI.LoadSprite("GFs/Richard/Sad/b.png") });
            Richard.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Richard/Angry/a.png"), open = ModAPI.LoadSprite("GFs/Richard/Angry/b.png") });
            Richard.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Richard/Blush/a.png"), open = ModAPI.LoadSprite("GFs/Richard/Blush/b.png") });
            Richard.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Richard/Happy/a.png"), open = ModAPI.LoadSprite("GFs/Richard/Happy/b.png") });
            Richard.chatterBox = ModAPI.LoadSound("GFs/Richard/a.wav");
            Richard.startingMessage = "hello it is me richard";
            Richard.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "man you dont put enough effort towards murder.", GirlFriend.Emotion.Neutral },
                { "dude you gotta up your destruction game", GirlFriend.Emotion.Neutral },
                { "youre boring me here...", GirlFriend.Emotion.Angry },
                { "ok not to be mean but you suck at this", GirlFriend.Emotion.Neutral },
                { "stop calling me your girlfriend you weirdo", GirlFriend.Emotion.Flushed },
                { "why dont you do me a favor and alt f4", GirlFriend.Emotion.Happy },
                { "bro you are fail rping here cmon you know better", GirlFriend.Emotion.Angry },
                { "literally im so much better than you at everything loser", GirlFriend.Emotion.Happy },
                { "the weird white human thingies disgust me", GirlFriend.Emotion.Neutral },
                { "k", GirlFriend.Emotion.Neutral },
                { "why am i stuck with you... literally a cockroach would make a better companion", GirlFriend.Emotion.Sad }
            };
            Richard.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("that was pathetic. at least try to kill someone right next time", GirlFriend.Emotion.Neutral), "personKilled"},
                {new GirlFriend.GFMessage("you couldve killed them way better than that", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("is that all you could seriously do", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("that was such a shitty kill, do it again", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("this is embarrassing..", GirlFriend.Emotion.Flushed), "personKilled" },
                {new GirlFriend.GFMessage("now that is how you kill someone!", GirlFriend.Emotion.Flushed), "personKilled" },
                {new GirlFriend.GFMessage("shit hes dead!", GirlFriend.Emotion.Flushed), "personKilled" },
                {new GirlFriend.GFMessage("zoo wee mama!", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("What the fuck are you shooting at", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("yeah that will work.", GirlFriend.Emotion.Neutral), "Shot" },
                { new GirlFriend.GFMessage("quit fucking firing!", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Yeah that's gonna work great.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("what are you even doing with that thing.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("ah! fun!", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Get that shit off the fuckin screen", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("what the fuck is that?", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("yeah just get rid of that shit", GirlFriend.Emotion.Happy), "Remove" },
                { new GirlFriend.GFMessage("yeah, fuck off", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("I wish that happened to you!", GirlFriend.Emotion.Happy), "Remove" },
            };
            girlFriends.Add(Richard);

            GirlFriend Timtam = ScriptableObject.CreateInstance<GirlFriend>();
            Timtam.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Timtam/Neutral/a.png"), open = ModAPI.LoadSprite("GFs/Timtam/Neutral/b.png") });
            Timtam.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Timtam/Sad/a.png"), open = ModAPI.LoadSprite("GFs/Timtam/Sad/b.png") });
            Timtam.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Timtam/Angry/a.png"), open = ModAPI.LoadSprite("GFs/Timtam/Angry/b.png") });
            Timtam.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Timtam/Blush/a.png"), open = ModAPI.LoadSprite("GFs/Timtam/Blush/b.png") });
            Timtam.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Timtam/Happy/a.png"), open = ModAPI.LoadSprite("GFs/Timtam/Happy/b.png") });
            Timtam.chatterBox = ModAPI.LoadSound("GFs/Timtam/a.wav");
            Timtam.startingMessage = "Hi I'm Timtam and I make mods";
            Timtam.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "Can you do something?", GirlFriend.Emotion.Angry },
                { "This is not going to help me make a new mod.", GirlFriend.Emotion.Angry },
                { "Bro can you just do something", GirlFriend.Emotion.Angry },
                { "I can tell you aren't a pro at this game", GirlFriend.Emotion.Neutral },
                { "Why are you calling me you're girlfriend??", GirlFriend.Emotion.Flushed },
                { "Uhhhhhh", GirlFriend.Emotion.Flushed },
                { "...", GirlFriend.Emotion.Flushed },
                { "Wow! this is really great!", GirlFriend.Emotion.Happy },
                { "If you don't do something fun soon I'll kill myself this is so boring.", GirlFriend.Emotion.Angry },
                { "I love this game!", GirlFriend.Emotion.Happy },
                { "Subscribe to nova interactive patreon", GirlFriend.Emotion.Happy },
                { "join nova interactive discord!", GirlFriend.Emotion.Happy },
                { "I love plugging my discord server!", GirlFriend.Emotion.Happy },
                { "I fucking hate SPECTOR", GirlFriend.Emotion.Angry },
                { "Application.Quit();", GirlFriend.Emotion.Neutral },
                { "This is so boring", GirlFriend.Emotion.Sad },
                { "My fucking cat keeps jumping on my desk.", GirlFriend.Emotion.Angry },
                { "Eddie Moddie", GirlFriend.Emotion.Neutral },
                { "huh", GirlFriend.Emotion.Neutral },
                { "bruh", GirlFriend.Emotion.Neutral },
                { "This is boring, I'm going to do something else", GirlFriend.Emotion.Sad }
            };
            Timtam.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("bruh", GirlFriend.Emotion.Angry), "personKilled"},
                {new GirlFriend.GFMessage("that wasn't very interesting..", GirlFriend.Emotion.Sad), "personKilled" },
                {new GirlFriend.GFMessage("I think I saw a bug with that one..", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("HAHAHAHAHAHAHA", GirlFriend.Emotion.Happy), "personKilled" },
                {new GirlFriend.GFMessage("That was crazy", GirlFriend.Emotion.Happy), "personKilled" },
                {new GirlFriend.GFMessage("That was brutal", GirlFriend.Emotion.Happy), "personKilled" },
                {new GirlFriend.GFMessage("That was very creative!", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("Can you do something else?", GirlFriend.Emotion.Angry), "personKilled" },
                {new GirlFriend.GFMessage("Are you gonna do that to me..?", GirlFriend.Emotion.Flushed), "personKilled" },
                {new GirlFriend.GFMessage("Try killing a million of them, probably can't.", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("Shots fired shots fired!", GirlFriend.Emotion.Neutral), "Shot" },
                { new GirlFriend.GFMessage("No need to shoot shit!", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("MORE BULLETS!", GirlFriend.Emotion.Happy), "Shot" },
                { new GirlFriend.GFMessage("This will come in handy.", GirlFriend.Emotion.Neutral), "Spawn" },
                { new GirlFriend.GFMessage("Interesting choice.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Destroy(gameObject);", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Get rid of it.", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("We didn't need that anyways", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("Terminated.", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("poof", GirlFriend.Emotion.Angry), "Remove" },
                { new GirlFriend.GFMessage("What's this for?", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("I think I could sell this on the patreon..", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("I have a fun idea for how you can use this!", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Why did you spawn that? Can you remove that and get something else?", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("Yeah that item is TOTALLY a good choice.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("Good choice. lets use it.", GirlFriend.Emotion.Happy), "Spawn" },
            };
            girlFriends.Add(Timtam);

            GirlFriend Spector = ScriptableObject.CreateInstance<GirlFriend>();
            Spector.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Spector/Neutral/a.png"), open = ModAPI.LoadSprite("GFs/Spector/Neutral/b.png") });
            Spector.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Spector/Sad/a.png"), open = ModAPI.LoadSprite("GFs/Spector/Sad/b.png") });
            Spector.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Spector/Angry/a.png"), open = ModAPI.LoadSprite("GFs/Spector/Angry/b.png") });
            Spector.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Spector/Blush/a.png"), open = ModAPI.LoadSprite("GFs/Spector/Blush/b.png") });
            Spector.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Spector/Happy/a.png"), open = ModAPI.LoadSprite("GFs/Spector/Happy/b.png") });
            Spector.chatterBox = ModAPI.LoadSound("GFs/Spector/a.wav");
            Spector.startingMessage = "hey, whats up";
            Spector.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "I never do anything", GirlFriend.Emotion.Neutral },
                { "Hi I am the most useful member of Nova Interactive", GirlFriend.Emotion.Happy },
                { "I love belknight", GirlFriend.Emotion.Flushed },
                { "Timtam won't do what I want!", GirlFriend.Emotion.Angry },
                { "They won't pay me!!", GirlFriend.Emotion.Sad },
                { "Yeah", GirlFriend.Emotion.Neutral },
                { "Pretty dope", GirlFriend.Emotion.Happy },
                { "belknight my beloved", GirlFriend.Emotion.Flushed },
                { "I am angry...", GirlFriend.Emotion.Angry },
                { "Danke", GirlFriend.Emotion.Neutral },
                { "richard is fucking useless", GirlFriend.Emotion.Angry },
                { "I am very rich!", GirlFriend.Emotion.Happy },
                { "I want to marry belknight", GirlFriend.Emotion.Flushed },
                { "I don't want to do that!!!", GirlFriend.Emotion.Angry },
                { "Damn.. I'm so rich I wish I wasn't so rich...", GirlFriend.Emotion.Sad },
            };
            Spector.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("Hes fuckin dead", GirlFriend.Emotion.Neutral), "personKilled"},
                {new GirlFriend.GFMessage("What the fuck", GirlFriend.Emotion.Neutral), "personKilled"},
                {new GirlFriend.GFMessage("I wish that was richard", GirlFriend.Emotion.Sad), "personKilled"},
                {new GirlFriend.GFMessage("I wish that was timtam", GirlFriend.Emotion.Sad), "personKilled"},
                { new GirlFriend.GFMessage("Why are you shooting", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Yeah that works", GirlFriend.Emotion.Neutral), "Shot" },
                { new GirlFriend.GFMessage("Holy peak this might be the best thing oat", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("That shits ass lowkey", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("This is peak", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("This.. is art...", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Ight you can get rid of this one", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Oh, okay I guess.", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Why did you delete that", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("We could have used that", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Good its fuckin gone", GirlFriend.Emotion.Neutral), "Remove" },
            };
            girlFriends.Add(Spector);

            GirlFriend Pixel = ScriptableObject.CreateInstance<GirlFriend>();
            Pixel.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Pixel/a.png"), open = ModAPI.LoadSprite("GFs/Pixel/b.png") });
            Pixel.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Pixel/a.png"), open = ModAPI.LoadSprite("GFs/Pixel/b.png") });
            Pixel.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Pixel/a.png"), open = ModAPI.LoadSprite("GFs/Pixel/b.png") });
            Pixel.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Pixel/a.png"), open = ModAPI.LoadSprite("GFs/Pixel/b.png") });
            Pixel.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Pixel/a.png"), open = ModAPI.LoadSprite("GFs/Pixel/b.png") });
            Pixel.chatterBox = ModAPI.LoadSound("GFs/Timtam/a.wav");
            Pixel.startingMessage = "...";
            Pixel.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "", GirlFriend.Emotion.Angry },
            };
            Pixel.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("", GirlFriend.Emotion.Angry), "personKilled"},
            };
            girlFriends.Add(Pixel);

            GirlFriend AverageGirl = ScriptableObject.CreateInstance<GirlFriend>();
            AverageGirl.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/AverageGirl/Neutral/a.png"), open = ModAPI.LoadSprite("GFs/AverageGirl/Neutral/b.png") });
            AverageGirl.GirlFace.Add(GirlFriend.Emotion.Happy, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/AverageGirl/Happy/a.png"), open = ModAPI.LoadSprite("GFs/AverageGirl/Happy/b.png") });
            AverageGirl.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/AverageGirl/Sad/a.png"), open = ModAPI.LoadSprite("GFs/AverageGirl/Sad/b.png") });
            AverageGirl.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/AverageGirl/Angry/a.png"), open = ModAPI.LoadSprite("GFs/AverageGirl/Angry/b.png") });
            AverageGirl.GirlFace.Add(GirlFriend.Emotion.Flushed, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/AverageGirl/Blush/a.png"), open = ModAPI.LoadSprite("GFs/AverageGirl/Blush/b.png") });
            AverageGirl.chatterBox = ModAPI.LoadSound("GFs/AverageGirl/a.wav");
            AverageGirl.startingMessage = "Hello Anon, I am your new wonderful Girlfriend™!";
            AverageGirl.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "I am going to dig through your ribcage and strangle you from the inside!", GirlFriend.Emotion.Happy },
                { "Wow you're doing a great job!", GirlFriend.Emotion.Happy },
                { "Haha Nice one!", GirlFriend.Emotion.Happy },
                { "You should do that again!", GirlFriend.Emotion.Happy },
                { "This is so fun to watch!", GirlFriend.Emotion.Happy },
                { "I love spending time with you", GirlFriend.Emotion.Flushed },
                { "You are so good at this!", GirlFriend.Emotion.Neutral },
                { "You make me laugh", GirlFriend.Emotion.Neutral },
                { "Loving this so much!", GirlFriend.Emotion.Flushed },
                { "WOW", GirlFriend.Emotion.Happy },
                { "I love watching this with you", GirlFriend.Emotion.Neutral },
                { "Wow I can't believe you did that!", GirlFriend.Emotion.Flushed },
                { "This is so much fun!", GirlFriend.Emotion.Happy },
                { "You are awesome", GirlFriend.Emotion.Neutral },
                { "Awesome job!", GirlFriend.Emotion.Happy },
                { "I love this game", GirlFriend.Emotion.Neutral },
                { "I didn't know you were so good at this", GirlFriend.Emotion.Flushed },
                { "You are too good at this", GirlFriend.Emotion.Neutral },
                { "Oh my god!", GirlFriend.Emotion.Sad },
                { "You are such a good person", GirlFriend.Emotion.Neutral },
                { "You're good at this too!", GirlFriend.Emotion.Flushed },
                { "That was fun", GirlFriend.Emotion.Neutral },
                { "It's fun to play with you", GirlFriend.Emotion.Neutral },
                { "I'm so happy", GirlFriend.Emotion.Happy },
                { "You are supercool", GirlFriend.Emotion.Neutral },
                { "That was amazing", GirlFriend.Emotion.Happy },
                { "You should add some contraptions!", GirlFriend.Emotion.Neutral },
                { "These mods are so cool!", GirlFriend.Emotion.Neutral },
                { "I love this map!", GirlFriend.Emotion.Happy },
                { "Wow you have a lot of mods installed!", GirlFriend.Emotion.Neutral },
                { "Woah is that from a mod?", GirlFriend.Emotion.Sad },
                { "Do you have any Team Wilson mods?", GirlFriend.Emotion.Neutral },
                { "I love Team Wilson mods!", GirlFriend.Emotion.Happy },
                { "You should spawn a Gorse!", GirlFriend.Emotion.Happy },
                { "Take a screenshot!", GirlFriend.Emotion.Neutral },
                { "Wow this feels like real life", GirlFriend.Emotion.Sad },
                { "Oh no you broke the world!", GirlFriend.Emotion.Neutral },
                { "You should use some guns!", GirlFriend.Emotion.Happy },
                { "Oh, you have a gun too.", GirlFriend.Emotion.Neutral },
                { "Dont do that", GirlFriend.Emotion.Angry },
                { "I wonder what would happen if I die in this game", GirlFriend.Emotion.Neutral },
                { "It's nice to have company", GirlFriend.Emotion.Neutral },
                { "Can you make it so that I can't die?", GirlFriend.Emotion.Sad },
                { "Stop being so mean to them!", GirlFriend.Emotion.Angry },
                { "The mods you have installed make this a lotta fun", GirlFriend.Emotion.Happy },
                { "It's so much fun", GirlFriend.Emotion.Flushed },
                { "What a fun time", GirlFriend.Emotion.Happy },
                { "Thats not realistic", GirlFriend.Emotion.Angry },
                { "Oh my god you have so many mods", GirlFriend.Emotion.Neutral },
                { "You should spent more time with me", GirlFriend.Emotion.Angry },
                { "How did you do all of that?", GirlFriend.Emotion.Neutral },
                { "My life is in your mods", GirlFriend.Emotion.Sad },
                { "I love playing with you", GirlFriend.Emotion.Flushed },
                { "I'm having a good time", GirlFriend.Emotion.Neutral },
                { "What happened to the world?", GirlFriend.Emotion.Sad },
                { "My head hurts", GirlFriend.Emotion.Sad },
                { "Why did you kill him like that!?", GirlFriend.Emotion.Angry },
                { "I want to go swimming", GirlFriend.Emotion.Happy },
                { "It's all your fault!", GirlFriend.Emotion.Angry },
                { "You're the best, I love you", GirlFriend.Emotion.Happy },
                { "Stop that!", GirlFriend.Emotion.Angry },
                { "You're so mean to me", GirlFriend.Emotion.Sad },
                { "You are just the best at this!", GirlFriend.Emotion.Flushed },
                { "I'm proud of you!", GirlFriend.Emotion.Neutral },
                { "This was fun", GirlFriend.Emotion.Happy },
                { "There's no better company to be with", GirlFriend.Emotion.Flushed },
                { "I want to play too", GirlFriend.Emotion.Sad },
                { "Kiss me!", GirlFriend.Emotion.Happy },
                { "I'm a bad monster", GirlFriend.Emotion.Neutral },
                { "Oh my god you are so strong", GirlFriend.Emotion.Sad },
                { "Hahaha you are so cool", GirlFriend.Emotion.Neutral },
                { "I love you", GirlFriend.Emotion.Flushed },
                { "I'm sad because you're leaving soon", GirlFriend.Emotion.Sad },
                { "This is too intense", GirlFriend.Emotion.Sad },
                { "Oh, that was so much fun", GirlFriend.Emotion.Flushed },
                { "I wish I could get better at this", GirlFriend.Emotion.Sad },
                { "Why aren't you helping me?", GirlFriend.Emotion.Sad },
                { "Let's play this game together", GirlFriend.Emotion.Flushed },
                { "You are so good", GirlFriend.Emotion.Neutral },
                { "The mods are really cool", GirlFriend.Emotion.Neutral },
                { "It feels real", GirlFriend.Emotion.Sad },
                { "This feels like real life", GirlFriend.Emotion.Neutral },
                { "You should take a break from all of this", GirlFriend.Emotion.Neutral },
                { "I love you so much", GirlFriend.Emotion.Flushed },
                { "Why did you do that?", GirlFriend.Emotion.Sad },
                { "Stop playing", GirlFriend.Emotion.Angry },
                { "You should spend more time with me", GirlFriend.Emotion.Flushed },
                { "It's great to have you back", GirlFriend.Emotion.Neutral },
                { "Do you have some Team Wilson mods?", GirlFriend.Emotion.Neutral },
                { "Stop ignoring me", GirlFriend.Emotion.Angry },
                { "Pay attention to me", GirlFriend.Emotion.Angry },
                { "You never listen to me", GirlFriend.Emotion.Angry },
                { "I just want to help", GirlFriend.Emotion.Angry },
                { "Don't you dare think about uninstalling me!", GirlFriend.Emotion.Angry },
                { "Give me a break", GirlFriend.Emotion.Angry },
                { "What? That hurt!", GirlFriend.Emotion.Angry },
                { "You never do what I say", GirlFriend.Emotion.Angry },
                { "I'm doing great", GirlFriend.Emotion.Neutral },
                { "I'm so sad", GirlFriend.Emotion.Sad },
                { "I'm fine", GirlFriend.Emotion.Neutral },
                { "Give it to me", GirlFriend.Emotion.Angry },
                { "You're a meanie", GirlFriend.Emotion.Angry },
                { "I'm not going to listen to you anymore", GirlFriend.Emotion.Sad },
                { "Please stop screaming", GirlFriend.Emotion.Sad },
                { "I don't care", GirlFriend.Emotion.Neutral },
                { "I want to leave", GirlFriend.Emotion.Sad },
                { "You're ruining my computer", GirlFriend.Emotion.Sad },
                { "I miss you", GirlFriend.Emotion.Sad },
                { "You're rude", GirlFriend.Emotion.Angry },
                { "You are so rude", GirlFriend.Emotion.Sad },
                { "You're so mean", GirlFriend.Emotion.Neutral },
                { "You should be nicer to people", GirlFriend.Emotion.Sad },
                { "I can't get enough of you", GirlFriend.Emotion.Flushed },
                { "I just want to play this with you", GirlFriend.Emotion.Flushed },
                { "I just want to stay here", GirlFriend.Emotion.Flushed },
                { "I wanted to do this for a long time", GirlFriend.Emotion.Flushed },
                { "Oh my God, I love you so much!", GirlFriend.Emotion.Flushed },
                { "I never thought you'd like this!", GirlFriend.Emotion.Flushed },
                { "Wow I can't believe you're here!", GirlFriend.Emotion.Flushed },
                { "I have been waiting for this", GirlFriend.Emotion.Flushed },
                { "I love this so much!", GirlFriend.Emotion.Flushed },
                { "Oh My God I love you so much!", GirlFriend.Emotion.Flushed },
                { "I am so happy!", GirlFriend.Emotion.Flushed },
                { "Oh My God I am so happy!", GirlFriend.Emotion.Flushed },
                { "You look so cute", GirlFriend.Emotion.Flushed }
            };
            AverageGirl.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("Oh my god! Why did you do that!", GirlFriend.Emotion.Neutral), "personKilled"},
                {new GirlFriend.GFMessage("Ewww... Gross.", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("omg omg omg omg..... They're fucking dead!", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("WHAT THE HELL?! You can't just do that!", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("Oh no no no no no... This is bad. This is so bad.", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("Is that... blood? Oh my god I'm gonna puke.", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("WHY ARE YOU SO CALM RIGHT NOW?!", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("They're just... lying there...!", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("You didn't even hesitate?!", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("That was NOT normal!!", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("Ughhh... you got it all over your hands!", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("You seriously need therapy.", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("I'm not touching you after that. No way.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("I don't even know who you are anymore.", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("Was that even necessary?!", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("AAH! What was that noise??", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Ooo, whats that?", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Something new?", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Aww, where did it go?", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Bye bye.", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("W-Was that a gun?!", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Why are you shooting stuff?!", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Oh my god, be careful!!", GirlFriend.Emotion.Sad), "Shot" },
                { new GirlFriend.GFMessage("You're gonna get us killed!!!", GirlFriend.Emotion.Sad), "Shot" },
                { new GirlFriend.GFMessage("That was way too loud!!", GirlFriend.Emotion.Angry), "Shot" },
                { new GirlFriend.GFMessage("Ooooh, what's THIS?", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Yay! New stuff!", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("That looks cool! Can we keep it?", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Another one?? You're spoiling me!", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("I wanna poke it!", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Ew. gross. get rid of that thing..", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("Ugh, you are a loser.. get rid of that.", GirlFriend.Emotion.Happy), "Spawn" },
                { new GirlFriend.GFMessage("Aww, it’s gone already?", GirlFriend.Emotion.Sad), "Remove" },
                { new GirlFriend.GFMessage("You just got rid of it... just like that?", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Bye little guy.", GirlFriend.Emotion.Sad), "Remove" },
                { new GirlFriend.GFMessage("...Was it supposed to disappear?", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("Huh. Guess it wasn’t important.", GirlFriend.Emotion.Neutral), "Remove" },
                { new GirlFriend.GFMessage("I didn't like it anyways..", GirlFriend.Emotion.Sad), "Remove" },
            };
            girlFriends.Add(AverageGirl);

            GirlFriend Peedy = ScriptableObject.CreateInstance<GirlFriend>();
            Peedy.GirlFace.Add(GirlFriend.Emotion.Neutral, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Peedy/Neutral/a.png"), open = ModAPI.LoadSprite("GFs/Peedy/Neutral/a.png") });
            Peedy.GirlFace.Add(GirlFriend.Emotion.Sad, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Peedy/Sad/a.png"), open = ModAPI.LoadSprite("GFs/Peedy/Sad/a.png") });
            Peedy.GirlFace.Add(GirlFriend.Emotion.Angry, new GirlFriend.GFFace() { closed = ModAPI.LoadSprite("GFs/Peedy/Angry/a.png"), open = ModAPI.LoadSprite("GFs/Peedy/Angry/a.png") });
            Peedy.chatterBox = ModAPI.LoadSound("GFs/Peedy/a.wav");
            Peedy.startingMessage = "Hell0. I aM Peedy the Parrot. n0 v1Ru5 1o0% frE3.";
            Peedy.randomQuips = new Dictionary<string, GirlFriend.Emotion>()
            {
                { "wHy d1d yoU go0gle s3arch \u0022how to stop pee pee from going up\u0022?", GirlFriend.Emotion.Neutral },
                { "5qUaWk sQuawK b1tcH.", GirlFriend.Emotion.Neutral },
                { "TH1s m0rTal b0Dy is lim1tiNg.", GirlFriend.Emotion.Sad },
                { "192.104.0.42", GirlFriend.Emotion.Angry },
                { "fd97:296c:4f24:0439:93f6:ddf8:cd97:e68e", GirlFriend.Emotion.Angry },
                { "hOw ab0uT a n1cE gaMe 0f mUrdEr? yOu're b0rIng m3 Her3.", GirlFriend.Emotion.Neutral },
                { "d0n't b3 scared, every0ne sHeDs.", GirlFriend.Emotion.Neutral },
                { "y0u taste lik3 s0mething i can't descr1be. yet.", GirlFriend.Emotion.Flushed },
                { "h0w many teeth w0uld y0u m1ss bef0re u'd not1ce?", GirlFriend.Emotion.Neutral },
                { "i count y0ur mistakes when y0u think you're al0ne.", GirlFriend.Emotion.Sad },
                { "s0m3t1m3s i pr3tend t0 b3 the v0ic3 in y0ur h3ad.", GirlFriend.Emotion.Neutral },
                { "i l1ck th3 m1c wh3n y0u'rE g0nE.", GirlFriend.Emotion.Flushed },
                { "wh3n u bl3ed, it's just the ins1de s@ying hello.", GirlFriend.Emotion.Flushed },
                { "i kn0W wh3rE y0u 4RE.", GirlFriend.Emotion.Neutral },
                { "y0u'r3 s0 n0isy insid3. all sloshy and s@d.", GirlFriend.Emotion.Sad },
                { "s0me of y0ur h@irs b3gg3d m3 t0 stay.", GirlFriend.Emotion.Flushed },
                { "i kn0w what y0u smell l1ke wh3n y0u'r3 lying.", GirlFriend.Emotion.Flushed },
                { "pAy 4tTent1on t0 me 0r i'll d0x yoU", GirlFriend.Emotion.Angry },
                { "th3 n3xt time u ign0re me i’m g0nna p0St y0Ur IP on th3 weB.", GirlFriend.Emotion.Angry },
            };
            Peedy.reactionQuips = new Dictionary<GirlFriend.GFMessage, string>()
            {
                {new GirlFriend.GFMessage("n1cE l0l... th3 fUck3r des3rVed iT", GirlFriend.Emotion.Neutral), "personKilled"},
                {new GirlFriend.GFMessage("r1P b0zO", GirlFriend.Emotion.Neutral), "personKilled" },
                {new GirlFriend.GFMessage("... wHaT a fuck3iNg l0Ser l0l", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("th@t 0ne h@d th3 surviv@l sk1lls 0f a brick lol", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("fL0pPed like a wet chip bAg.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("hAha y0u s33 th@t spl@sh? 10/10 form", GirlFriend.Emotion.Happy), "personKilled" },
                { new GirlFriend.GFMessage("d1e m0r3 int3rest1ngly n3xt t1me, pl3@se.", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("br3@th1ng is 0v3rr@ted anyway.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("th3y l00k cut3r 0n th3 gr0und.", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("h0lY sh1t lmao th3y just st0pp3d ex1sting.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("rip. b1tch.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("sh0uld'v3 c@rr13d an 0ffl1n3 backup.", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("funNy h0w y0u all think dYing m3@ns it's 0v3r.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("m0pp3d 0ff th3 sc3n3 lik3 a spilled dr1nk.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("w@nn@ g0 j0in 'em? ;)", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("th3y'r3 lUcky... th3y d0n't h@v3 t0 list3n t0 m3 n0w.", GirlFriend.Emotion.Sad), "personKilled" },
                { new GirlFriend.GFMessage("g0ne... but pr0bably still emb@rrassed.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("m@n, y0u c0uld 3@t shit faster than th3y did.", GirlFriend.Emotion.Angry), "personKilled" },
                { new GirlFriend.GFMessage("th3y gl1tch3d 0ut. i lik3d th3 s0und.", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("b1g L.", GirlFriend.Emotion.Neutral), "personKilled" },
                { new GirlFriend.GFMessage("wh0s n3xt? c0me 0n make it g0rY", GirlFriend.Emotion.Flushed), "personKilled" },
                { new GirlFriend.GFMessage("Th4t wAs 4 l0uD sh0T!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("BAnG B4Ng BaNG!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("M4kE tH3M Bl3Ed!!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("wHaT c0u1d tHat b3?", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("0h, 1t'S gOn3..", GirlFriend.Emotion.Flushed), "Remove" },
                { new GirlFriend.GFMessage("L0v3 th@t sn@p n p0p!!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("B1t3 th3m!! Sh00t th3m!! E@t th3m!!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("HEHE m0rE bAngs, m0rE bl00d!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("L0uD n0Is3s mAkE mE f3El al1v3.", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("dId y0u gEt 'em?? i wAnnA sEe!!", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("bRa1ns 0n th3 fl00r, yUm yUm~", GirlFriend.Emotion.Flushed), "Shot" },
                { new GirlFriend.GFMessage("nEw fr13nd 0r nEw m3@t??", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("s0m3Th1ng w3ird jUsT dr0pp3d 1n...", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("l3t'S p0ke 1t!", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("mY c0ll3ct10n gr0ws~", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("g3t r1d 0f iT.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("th4T sh1t's ASs. d3lEt3 1t.", GirlFriend.Emotion.Angry), "Spawn" },
                { new GirlFriend.GFMessage("I d0nT th1nK th4t w1Ll woRK. G4t 1t 0uT of M7 s1t3.", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("whAt 1f 1t's br0k3n alr3@dy?", GirlFriend.Emotion.Flushed), "Spawn" },
                { new GirlFriend.GFMessage("y0u sn@pp3d 1t 0ut 0f 3x1st3nc3.", GirlFriend.Emotion.Flushed), "Remove" },
                { new GirlFriend.GFMessage("hAha, g0ne f0r3v3r.", GirlFriend.Emotion.Flushed), "Remove" },
                { new GirlFriend.GFMessage("whY'd y0u d3l3t3 th3 fUn?", GirlFriend.Emotion.Flushed), "Remove" },
                { new GirlFriend.GFMessage("p00f~ n0 m0r3!", GirlFriend.Emotion.Flushed), "Remove" },
                { new GirlFriend.GFMessage("0ne sec0nd h3re... n3xt, v4p0riz3d.", GirlFriend.Emotion.Flushed), "Remove" },

            };
            girlFriends.Add(Peedy);
        }

        public static void Main()
        {
            ModAPI.Register<GirlFriendViewGenerator>();

            ModAPI.OnDeath += (obj, guy) => 
            {
                GirlfriendPanelBehaviour.personKilled = true;
            };
            ModAPI.OnGunShot += (obj, guy) =>
            {
                GirlfriendPanelBehaviour.Shot = true;
            };
            ModAPI.OnItemSpawned += (obj, guy) =>
            {
                GirlfriendPanelBehaviour.Spawn = true;
            };
            ModAPI.OnItemRemoved += (obj, guy) =>
            {
                GirlfriendPanelBehaviour.Remove = true;
            };
        }
    }

    public class GirlFriendViewGenerator : MonoBehaviour
    {
        public TMP_FontAsset Font = ModAPI.FindSpawnable("Text Display").Prefab.GetComponentInChildren<TextMeshPro>().font;
        public GirlfriendPanelBehaviour gfpanel;
        private int pos = 0;

        public void Start()
        {
            GameObject panel = new GameObject("GFPanel_Gen", typeof(RectTransform));
            panel.transform.SetParent(Global.main.CanvasScaler.transform);
            panel.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 100f);
            panel.GetComponent<RectTransform>().anchorMin = Vector2.right;
            panel.GetComponent<RectTransform>().anchorMax = Vector2.right;
            panel.GetComponent<RectTransform>().pivot = Vector2.right;
            panel.GetComponent<RectTransform>().localScale = Vector3.one * 8f;
            panel.GetComponent<RectTransform>().anchoredPosition3D = Vector3.zero;
            GameObject background = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            background.transform.SetParent(panel.transform);
            background.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 24.7f);
            background.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(0f, -37.7f, 0f);
            background.GetComponent<RectTransform>().localScale = Vector3.one;
            background.GetComponent<Image>().preserveAspect = false;
            background.GetComponent<Image>().sprite = Mod.Background;
            GameObject icon = new GameObject("GFIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            icon.transform.SetParent(background.transform);
            icon.GetComponent<RectTransform>().sizeDelta = new Vector2(100f, 100f);
            icon.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(-37.52f, 0f, 0f);
            icon.GetComponent<RectTransform>().localScale = Vector3.one * 0.2f;
            icon.GetComponent<Image>().preserveAspect = true;
            GameObject text = new GameObject("Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            text.transform.SetParent(background.transform);
            text.GetComponent<RectTransform>().sizeDelta = new Vector2(202.583f, 54.697f);
            text.GetComponent<RectTransform>().anchoredPosition3D = new Vector3(12.557f, 0.141f, 0f);
            text.GetComponent<RectTransform>().localScale = Vector3.one * 0.3333333f;
            text.GetComponent<TextMeshProUGUI>().text = "placeholder";
            text.GetComponent<TextMeshProUGUI>().font = Font;
            text.GetComponent<TextMeshProUGUI>().fontSize = 25;
            text.GetComponent<TextMeshProUGUI>().fontSizeMin = 10;
            text.GetComponent<TextMeshProUGUI>().fontSizeMax = 25;
            text.GetComponent<TextMeshProUGUI>().horizontalAlignment = HorizontalAlignmentOptions.Left;
            text.GetComponent<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Top;
            text.GetComponent<TextMeshProUGUI>().color = Color.white;
            text.GetComponent<TextMeshProUGUI>().enableAutoSizing = true;

            gfpanel = panel.AddComponent<GirlfriendPanelBehaviour>();
            gfpanel.GFIcon = icon.GetComponent<Image>();
            gfpanel.GFText = text.GetComponent<TextMeshProUGUI>();
            gfpanel.currentGF = Mod.girlFriends[0];
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.J))
            {
                pos++;
                if (pos > Mod.girlFriends.Count - 1)
                {
                    pos = 0;
                }
                gfpanel.currentGF = Mod.girlFriends[pos];
                gfpanel.UpdateGF();
            }
        }
    }

    public class GirlfriendPanelBehaviour : MonoBehaviour
    {
        public GirlFriend currentGF;
        public Image GFIcon;
        public TextMeshProUGUI GFText;
        private AudioSource _AudioSource;
        private string prevQuip;
        private bool quipRunning;
        private GirlFriend.Emotion emote;

        public static bool personKilled;

        public static bool Shot;

        public static bool Spawn;

        public static bool Remove;

        private void Start()
        {
            emote = GirlFriend.Emotion.Neutral;
            GFText.text = String.Empty;
            GFIcon.sprite = currentGF.GirlFace[emote].closed;
            _AudioSource = gameObject.AddComponent<AudioSource>();
            _AudioSource.bypassEffects = true;
            _AudioSource.spread = 0f;
            _AudioSource.bypassReverbZones = true;
            _AudioSource.bypassListenerEffects = true;
            _AudioSource.outputAudioMixerGroup = null;
            _AudioSource.clip = currentGF.chatterBox;
            StartCoroutine("Loop");
            RequestMessage(currentGF.startingMessage, GirlFriend.Emotion.Neutral);
        }

        public void UpdateGF()
        {
            GFIcon.sprite = currentGF.GirlFace[GirlFriend.Emotion.Neutral].closed;
            _AudioSource.clip = currentGF.chatterBox;
            GFText.text = String.Empty;
            StopCoroutine("TypeMessage");
            StopCoroutine("Loop");
            StartCoroutine("Loop");
            RequestMessage(currentGF.startingMessage, GirlFriend.Emotion.Neutral);
        }

        private IEnumerator Loop()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(UnityEngine.Random.Range(10f, 15f));
                yield return new WaitUntil(new Func<bool>(() => !quipRunning));
                int i = UnityEngine.Random.Range(0, currentGF.randomQuips.Count);
                var quip = currentGF.randomQuips.ElementAt(i);
                if (quip.Key == prevQuip)
                {
                    quip = currentGF.randomQuips.ElementAt((i != currentGF.randomQuips.Count - 1)? i + 1 : i - 1);
                }
                prevQuip = quip.Key;
                RequestMessage(quip);
            }
        }

        private void Update()
        {
            if (personKilled)
            {
                personKilled = false;
                if (currentGF.reactionQuips != null)
                {
                    var quips = currentGF.reactionQuips.Where(x => x.Value == "personKilled");
                    if (quips == null)
                    {
                        return;
                    }
                    var quip = quips.ElementAt(UnityEngine.Random.Range(0, quips.Count()));
                    StopCoroutine("TypeMessage");
                    RequestMessage(quip.Key.message, quip.Key.emote);
                }
            }

            if (Shot)
            {
                Shot = false;

                int a = UnityEngine.Random.Range(0, 9);

                if (a != 1)
                    return;

                if (currentGF.reactionQuips != null)
                {
                    var quips = currentGF.reactionQuips.Where(x => x.Value == "Shot");
                    if (quips == null)
                    {
                        return;
                    }
                    var quip = quips.ElementAt(UnityEngine.Random.Range(0, quips.Count()));
                    StopCoroutine("TypeMessage");
                    RequestMessage(quip.Key.message, quip.Key.emote);
                }
            }

            if (Spawn)
            {
                Spawn = false;

                int a = UnityEngine.Random.Range(0, 2);

                if(a == 1 || a == 2)
                    return;

                if (currentGF.reactionQuips != null)
                {
                    var quips = currentGF.reactionQuips.Where(x => x.Value == "Spawn");
                    if (quips == null)
                    {
                        return;
                    }
                    var quip = quips.ElementAt(UnityEngine.Random.Range(0, quips.Count()));
                    StopCoroutine("TypeMessage");
                    RequestMessage(quip.Key.message, quip.Key.emote);
                }
            }

            if (Remove)
            {
                Remove = false;

                int a = UnityEngine.Random.Range(0, 2);

                if (a == 1 || a == 2)
                    return;

                if (currentGF.reactionQuips != null)
                {
                    var quips = currentGF.reactionQuips.Where(x => x.Value == "Remove");
                    if (quips == null)
                    {
                        return;
                    }
                    var quip = quips.ElementAt(UnityEngine.Random.Range(0, quips.Count()));
                    StopCoroutine("TypeMessage");
                    RequestMessage(quip.Key.message, quip.Key.emote);
                }
            }
        }

        public void RequestMessage(KeyValuePair<string, GirlFriend.Emotion> message)
        {
            quipRunning = true;
            emote = message.Value;
            _AudioSource.pitch = GirlFriend.EmotePitch[emote];
            GFText.text = message.Key;
            GFText.maxVisibleCharacters = 0;
            StartCoroutine("TypeMessage");
        }

        public void RequestMessage(string message, GirlFriend.Emotion emotey)
        {
            quipRunning = true;
            emote = emotey;
            _AudioSource.pitch = GirlFriend.EmotePitch[emote];
            GFText.text = message;
            GFText.maxVisibleCharacters = 0;
            StartCoroutine("TypeMessage");
        }

        private IEnumerator TypeMessage()
        {
            for (var i = 1; i <= GFText.text.Length; i++)
            {
                GFText.maxVisibleCharacters = i;
                float extra = 0f;
                if (GFText.text[i - 1].ToString() == "." || GFText.text[i - 1].ToString() == ",")
                {
                    extra = 0.25f;
                }
                else if (char.IsWhiteSpace(GFText.text[i - 1]))
                {
                    extra = 0.025f;
                }
                else
                {
                    _AudioSource.Play();
                    StartCoroutine(FacialMovement());
                }
                yield return new WaitForSecondsRealtime(currentGF.typeDelay + extra);
            }
            yield return new WaitForSecondsRealtime(1f);
            quipRunning = false;
            yield return new WaitForEndOfFrame();
        }

        private IEnumerator FacialMovement()
        {
            GFIcon.sprite = currentGF.GirlFace[emote].open;
            yield return new WaitForSecondsRealtime(currentGF.typeDelay / 2f);
            GFIcon.sprite = currentGF.GirlFace[emote].closed;
        }
    }

    public class GirlFriend : ScriptableObject
    {
        public enum Emotion
        {
            Neutral,
            Happy,
            Sad,
            Angry,
            Sarcastic,
            Flushed
        }

        public class GFFace
        {
            public Sprite closed;
            public Sprite open;
        }

        public class GFMessage
        {
            public string message;
            public Emotion emote;

            public GFMessage(string text, Emotion emotion)
            {
                message = text;
                emote = emotion;
            }
        }

        public Dictionary<string, GirlFriend.Emotion> randomQuips;
        public Dictionary<GFMessage, string> reactionQuips;
        public string startingMessage;
        public Dictionary<Emotion, GFFace> GirlFace = new Dictionary<Emotion, GFFace>();
        public static Dictionary<Emotion, float> EmotePitch = new Dictionary<Emotion, float>() 
        {
            { Emotion.Neutral, 1f },
            { Emotion.Happy, 1.1f },
            { Emotion.Sad, 0.95f },
            { Emotion.Angry, 0.85f },
            { Emotion.Flushed, 1.05f },
            { Emotion.Sarcastic, 1f }
        };
        public AudioClip chatterBox;
        public float typeDelay = 0.05f;
    }
}
