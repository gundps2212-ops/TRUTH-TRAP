using UnityEngine;using UnityEngine.SceneManagement;
namespace TruthTrap {
public class CampaignProgress:MonoBehaviour {
[System.Serializable] public class Chapter {public string title;public string sceneName;}
[SerializeField] private Chapter[] chapters;private const string SaveKey="TRUTHTRAP_LAST_CHAPTER";public int LastUnlockedChapter=>PlayerPrefs.GetInt(SaveKey,0);
public void UnlockNextChapter(){int next=Mathf.Min(LastUnlockedChapter+1,Mathf.Max(0,chapters.Length-1));PlayerPrefs.SetInt(SaveKey,next);PlayerPrefs.Save();}
public void LoadChapter(int index){if(chapters==null||index<0||index>=chapters.Length)return;if(index>LastUnlockedChapter)return;SceneManager.LoadScene(chapters[index].sceneName);}
public void ResetProgress(){PlayerPrefs.DeleteKey(SaveKey);PlayerPrefs.Save();}
}}
