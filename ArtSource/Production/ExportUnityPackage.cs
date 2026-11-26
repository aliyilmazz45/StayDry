using System;
using System.IO;
using UnityEditor;
var path="C:/Users/LENOVO/Desktop/Stay Dry/Deliverables/KuruKal_ArtPack_v01.unitypackage";
Directory.CreateDirectory(Path.GetDirectoryName(path));
AssetDatabase.ExportPackage("Assets/StayDryArt_v01",path,ExportPackageOptions.Recurse);
return new {file=path,bytes=new FileInfo(path).Length};
