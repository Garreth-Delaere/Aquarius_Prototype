using System.IO;
using System.Linq;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04BEvidence
    {
        // Arranged contact/initial position; subsequent root motion and poses use the real controller.
        public static void Capture()
        {
            Directory.CreateDirectory(Combat04Task04B.Output);
            var story=Frozone03Validation.SetupChamber();
            var encounter=story.player.GetComponent<CombatSurvival>().encounter;encounter.Initialize();
            encounter.atmosphere.Apply(0);
            var camera=new GameObject("Temporary knockdown evidence camera").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=350;
            foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large})
            {
                var g=encounter.population.First(x=>x.meleeVariant==kind);
                g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();
                var cc=g.GetComponent<CharacterController>();cc.enabled=false;
                g.transform.SetPositionAndRotation(new Vector3(24,.15f,-18),Quaternion.Euler(0,180,0));cc.enabled=true;
                void Step(float duration)
                {
                    for(int i=0;i<Mathf.CeilToInt(duration*60);i++){g.Simulate(1f/60);g.appearance.Animate(1f/60);}
                }
                void Shot(string name)
                {
                    camera.transform.position=g.transform.position+new Vector3(1,2.1f,-6.5f);
                    camera.transform.LookAt(g.transform.position+Vector3.right*.8f+Vector3.up*.65f);
                    Narrative01Evidence.Capture(camera,Combat04Task04B.Output+"/"+kind+"-"+name+".png");
                }
                g.ReceiveShove(Vector3.right*7.5f,.65f);Step(.1f);Shot("destabilized");
                g.ReceiveShove(Vector3.right*7.5f,.65f);Step(.4f);Shot("down");
                Step(g.knockdownDownTime+g.knockdownGetUpTime*.35f);Shot("getting-up");
                Step(1);Shot("recovered");
                g.gameObject.SetActive(false);
            }
            Object.DestroyImmediate(camera.gameObject);
            File.WriteAllText(Combat04Task04B.Output+"/evidence-notes.txt","Arranged initial positions and contacts, real character-controller recoil and animated recovery. These captures demonstrate poses, not human freehand input or frame-rate performance.\n");
        }
    }
}

