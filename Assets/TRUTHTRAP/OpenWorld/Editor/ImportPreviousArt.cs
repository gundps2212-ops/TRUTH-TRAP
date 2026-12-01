#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine;

namespace TruthTrap.OpenWorld.EditorTools {
public static class ImportPreviousArt {
 const string Art="Assets/TRUTHTRAP/OpenWorld/Art";
 [MenuItem("ROBOT APOCALYPSE/Install GLB Importer")]
 static void Install(){Client.Add("com.unity.cloud.gltfast");Debug.Log("Installing glTFast. Check Package Manager for completion before importing GLB assets.");}
 [MenuItem("ROBOT APOCALYPSE/Import Previous Game Art")]
 static void Import(){
  string source=EditorUtility.OpenFolderPanel("Select the Robot-Apocalypse folder","","");if(string.IsNullOrEmpty(source))return;
  string pub=Directory.Exists(Path.Combine(source,"public"))?Path.Combine(source,"public"):source;
  string models=Path.Combine(pub,"models"),textures=Path.Combine(pub,"textures");
  Directory.CreateDirectory(Art+"/Models");Directory.CreateDirectory(Art+"/Textures");
  int count=0,webp=0;
  if(Directory.Exists(models))foreach(var f in Directory.GetFiles(models,"*.glb")){File.Copy(f,Art+"/Models/"+Path.GetFileName(f),true);count++;}
  if(Directory.Exists(textures))foreach(var f in Directory.GetFiles(textures)){
   string ext=Path.GetExtension(f).ToLowerInvariant();if(ext==".webp"){webp++;continue;}
   if(ext!=".jpg"&&ext!=".jpeg"&&ext!=".png"&&ext!=".hdr")continue;
   File.Copy(f,Art+"/Textures/"+Path.GetFileName(f),true);count++;
  }
  string credits=Path.Combine(source,"CREDITS.md");if(File.Exists(credits))File.Copy(credits,Art+"/PreviousGameCredits.txt",true);
  AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
  foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Art+"/Textures"})){
   string p=AssetDatabase.GUIDToAssetPath(guid);if(!Path.GetFileNameWithoutExtension(p).EndsWith("-normal"))continue;
   var ti=AssetImporter.GetAtPath(p) as TextureImporter;if(ti&&ti.textureType!=TextureImporterType.NormalMap){ti.textureType=TextureImporterType.NormalMap;ti.SaveAndReimport();}
  }
  EditorUtility.DisplayDialog("Art import",count+" files copied. "+webp+" WebP files skipped (convert them to PNG if needed). Build the URP Open World after glTFast finishes importing. Check model licensing and performance.","OK");
 }
}
}
#endif
