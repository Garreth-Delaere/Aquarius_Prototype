using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04CEvidence
    {
        const string Output="Builds/Combat04Task04C";
        public static void Before()=>Capture("before");
        public static void After()=>Capture("after");
        static void Pose(FireGhoul g,Vector3 position)
        {
            var cc=g.GetComponent<CharacterController>();cc.enabled=false;
            g.transform.SetPositionAndRotation(position,Quaternion.Euler(0,180,0));cc.enabled=true;
            Physics.SyncTransforms();
        }
        static void Capture(string prefix)
        {
            Directory.CreateDirectory(Output);
            var s=Frozone03Validation.SetupChamber();var e=s.player.GetComponent<CombatSurvival>().encounter;e.Initialize();
            var standard=e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);
            var large=e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large);
            var camera=new GameObject("Temporary identity comparison camera").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=350;
            foreach(var g in new[]{standard,large}){g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();}
            Pose(standard,new Vector3(21.5f,.15f,-18));Pose(large,new Vector3(26,.15f,-18));
            standard.appearance.Animate(.05f);large.appearance.Animate(.05f);
            camera.transform.position=new Vector3(24,2.2f,-25.5f);camera.transform.LookAt(new Vector3(24,1.5f,-18));
            foreach(float night in new[]{0f,1f}){e.atmosphere.Apply(night);Narrative01Evidence.Capture(camera,Output+"/"+prefix+(night==0?"-day":"-night")+".png");}
            e.atmosphere.Apply(0);standard.gameObject.SetActive(false);
            large.ReceiveShove(Vector3.right*7.5f,.65f);large.ReceiveShove(Vector3.right*7.5f,.65f);
            for(int i=0;i<8;i++){large.Simulate(1f/60);large.appearance.Animate(1f/60);}
            camera.transform.position=large.transform.position+new Vector3(1,2.1f,-6);camera.transform.LookAt(large.transform.position+Vector3.right*.8f+Vector3.up*.8f);
            Narrative01Evidence.Capture(camera,Output+"/"+prefix+"-collapse.png");
            Object.DestroyImmediate(camera.gameObject);

            var report=new StringBuilder("variant,time,x,y,z,vx,vy,vz\n");
            foreach(var g in new[]{standard,large})
            {
                g.gameObject.SetActive(true);g.ResetEnemy();Pose(g,new Vector3(24,.15f,-18));g.ReceiveShove(Vector3.right*7.5f,.65f);
                for(int i=0;i<60;i++)
                {
                    g.Simulate(1f/60);g.appearance.Animate(1f/60);
                    var p=g.transform.position;var v=g.KnockbackVelocity;
                    report.AppendLine(System.FormattableString.Invariant($"{g.meleeVariant},{i/60f},{p.x},{p.y},{p.z},{v.x},{v.y},{v.z}"));
                }
                g.gameObject.SetActive(false);
            }
            File.WriteAllText(Output+"/"+prefix+"-physical-recoil.csv",report.ToString());
        }
    }
}

