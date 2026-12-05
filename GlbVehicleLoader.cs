using UnityEngine;
using System;
using System.Collections;
using GLTFast;

public class GlbVehicleLoader : MonoBehaviour {
    public Transform loadedRoot; public bool loaded;
    public IEnumerator Load(string fileName,float targetLength) {
        string path=System.IO.Path.Combine(Application.streamingAssetsPath,"Vehicles",fileName);
        var importer=new GltfImport();
        var uri = new Uri(path);\n        var task=importer.Load(uri);
        while(!task.IsCompleted) yield return null;
        if(task.IsFaulted || !task.Result) { Debug.LogError("GLB load failed: "+path); yield break; }
        loadedRoot=new GameObject(fileName.Replace(".glb","")).transform; loadedRoot.SetParent(transform,false);
        var instantiate=importer.InstantiateMainSceneAsync(loadedRoot);
        while(!instantiate.IsCompleted) yield return null;
        if(instantiate.IsFaulted || !instantiate.Result) { Destroy(loadedRoot.gameObject); yield break; }
        var renderers=loadedRoot.GetComponentsInChildren<Renderer>(true);
        if(renderers.Length==0) yield break;
        Bounds b=renderers[0].bounds;
        foreach(var r in renderers) b.Encapsulate(r.bounds);
        float max=Mathf.Max(b.size.x,Mathf.Max(b.size.y,b.size.z));
        if(max>0.001f) loadedRoot.localScale*=targetLength/max;
        // Center the imported model on the display platform.
        renderers=loadedRoot.GetComponentsInChildren<Renderer>(true);
        b=renderers[0].bounds; foreach(var r in renderers)b.Encapsulate(r.bounds);
        loadedRoot.position-=new Vector3(b.center.x,b.min.y,b.center.z)-transform.position;
        loaded=true;
    }
}
