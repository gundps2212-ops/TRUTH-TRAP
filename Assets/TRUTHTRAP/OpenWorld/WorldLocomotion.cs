using UnityEngine;
namespace TruthTrap.OpenWorld {
public sealed class WorldLocomotion:MonoBehaviour{
 public Animation legacy;public string idleName,moveName;
 public Animator animator;
 bool previous,initialized;
 public void SetMoving(bool moving){
  if(legacy){
   string name=moving?moveName:idleName;if(string.IsNullOrEmpty(name))return;
   if(!initialized||moving!=previous||!legacy.IsPlaying(name)){legacy.CrossFade(name,.12f);}
  }else if(animator&&animator.runtimeAnimatorController){animator.SetBool("Moving",moving);}
  initialized=true;previous=moving;
 }
 void Start(){SetMoving(false);}
}
}