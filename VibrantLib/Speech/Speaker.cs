using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using System.Speech.Synthesis;
using System.Media;
using System.Windows.Forms;
using System.Threading;
using System.IO;

namespace VibrantLib.Speech
{

    public delegate void playcompleteHandler(object sender,PlayEventArgs e);

    public class PlayEventArgs : EventArgs
    {
        private string EventInfo;

        public SoundPlayer PlayingPlayer { get; set; }

        public PlayEventArgs(string Text, SoundPlayer player)
        {
            EventInfo = Text;
            PlayingPlayer = player;
        }
        public PlayEventArgs(string Text)
        {
            EventInfo = Text;
        }
        public string GetInfo()
        {
            return EventInfo;
        }
    }

    public  class Speaker :Comman 
    {
        public event playcompleteHandler OnPlayComplete;
        public event playcompleteHandler OnPlayStarted;
        public Speaker()
        {

        }
        public void Speak(string SoundLoc)
        {
            try
            {
                //SoundPlayer Player = new SoundPlayer();
                //Player.SoundLocation = SoundLoc;
                //Player.Play();
                if (!File.Exists(SoundLoc)) return;
                Thread playthread = new Thread(() => { SpeakSync(SoundLoc); });
                playthread.Start();
                if (OnPlayStarted != null)
                {
                    OnPlayStarted(this, new PlayEventArgs("play Started",null));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            //SpeechSynthesizer Sp = new SpeechSynthesizer();
           
        }
        public void Speak(params string[] SoundLoc)
        {
            try
            {
                //SoundPlayer Player = new SoundPlayer();
                //Player.SoundLocation = SoundLoc;
                //Player.Play();
                
                Thread playthread = new Thread(() => { SpeakSync(SoundLoc); });
                playthread.Start();
                if (OnPlayStarted != null)
                {
                    OnPlayStarted(this, new PlayEventArgs("play Started",null));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            //SpeechSynthesizer Sp = new SpeechSynthesizer();

        }
        public void SpeakSync(string SoundLoc)
        {            
            SoundPlayer Player = new SoundPlayer();
            if (OnPlayStarted != null)
            {
                OnPlayStarted(this, new PlayEventArgs("play Started", Player));
            }
            Player.SoundLocation = SoundLoc;
            Player.PlaySync();
            if(OnPlayComplete!=null)
            {
                OnPlayComplete(this, new PlayEventArgs("play Completed",null));
            }
        }

        public void SpeakSync(params string[] SoundLoc)
        {
            
            SoundPlayer Player = new SoundPlayer();
            if (OnPlayStarted != null)
            {
                OnPlayStarted(this, new PlayEventArgs("play Started", Player));
            }
            foreach (string soundpath in SoundLoc)
            {
                Player.SoundLocation = soundpath;
                Player.PlaySync();
            }            
            if (OnPlayComplete != null)
            {
                OnPlayComplete(this, new PlayEventArgs("play Completed",null));
            }
        }

        
        public static void SpeakLoop(string SoundLoc)
        {
            //SpeechSynthesizer Sp = new SpeechSynthesizer();
            SoundPlayer Player = new SoundPlayer();
            Player.SoundLocation = SoundLoc;
            Player.PlayLooping();
        }

    }
}
