using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04CAudio
    {
        public const string Output="Builds/Combat04Task04C";
        public static void Baseline()=>Export("before");
        public static void Revised()=>Export("after");
        static void Export(string prefix)
        {
            Directory.CreateDirectory(Output);
            var s=Frozone03Validation.SetupChamber();
            var bank=s.player.GetComponent<CombatSurvival>().encounter.soundscape;
            bank.Initialize();
            var clips=(AudioClip[,])typeof(WitheredSoundscape).GetField("clips",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(bank);
            foreach(var kind in new[]{WitheredSoundscape.Sound.Twig,WitheredSoundscape.Sound.Fracture,WitheredSoundscape.Sound.Stone,WitheredSoundscape.Sound.Lethal})
            {
                var clip=clips[(int)kind,0];var data=new float[clip.samples];clip.GetData(data,0);
                WriteWave(Output+"/"+prefix+"-"+kind+".wav",data,clip.frequency);
            }
        }
        public static void WriteWave(string path,float[] samples,int rate)
        {
            using(var writer=new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));writer.Write(36+samples.Length*2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);
                writer.Write(rate);writer.Write(rate*2);writer.Write((short)2);writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));writer.Write(samples.Length*2);
                foreach(float sample in samples)writer.Write((short)Math.Round(Mathf.Clamp(sample,-1,1)*32767));
            }
        }
    }
}
