using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class GameBootstrap : MonoBehaviour
{
    public static GameBootstrap I;
    public enum Mode { Garage, Driving }
    public Mode mode = Mode.Garage;
    public string[] vehicleNames = { "BUGATTI CHIRON", "BMW 330i" };
    public string[] vehicleFiles = { "Bugatti_Chiron.glb", "BMW_330i.glb" };
    public int selectedVehicle = 0;
    public Transform vehicleRoot;
    public Camera mainCamera;
    public CarController carController;
    public GarageOrbitCamera orbitCamera;
    public Text vehicleTitle, statusText;
    public GameObject garageUI, driveUI;
    public bool modelReady;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate() {
        if (FindObjectOfType<GameBootstrap>() == null) {
            var boot = new GameObject("Yigit Simulasyon - Game Bootstrap");
            boot.AddComponent<GameBootstrap>();
        }
    }
    void Awake() {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this; Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
    }
    void Start() { BuildScene(); BuildUI(); StartCoroutine(LoadSelectedVehicle()); }

    void BuildScene() {
        RenderSettings.ambientLight = new Color(.42f,.48f,.58f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.20f,.28f,.40f); RenderSettings.fogDensity=.0025f;
        var sun = new GameObject("Showroom Sun").AddComponent<Light>();
        sun.type=LightType.Directional; sun.intensity=1.25f; sun.transform.rotation=Quaternion.Euler(42,-28,0);
        RenderSettings.sun=sun;

        var floor=Cube("Mirror-polished showroom floor",new Vector3(0,-.18f,0),new Vector3(70,.35f,54),new Color(.12f,.16f,.22f),null);
        var stage=GameObject.CreatePrimitive(PrimitiveType.Cylinder); stage.name="Vehicle display platform";
        stage.transform.position=new Vector3(0,.02f,1); stage.transform.localScale=new Vector3(13,.22f,9);
        stage.GetComponent<Renderer>().material=Mat(new Color(.035f,.10f,.18f),.82f,.72f);
        // Back wall, glass-like panoramic windows, pillars and blue light bands.
        Cube("Rear architectural wall",new Vector3(0,5,19),new Vector3(70,10,.6f),new Color(.045f,.065f,.095f),null);
        for(int x=-30;x<=30;x+=10) {
            Cube("Window mullion",new Vector3(x,5,18.55f),new Vector3(.22f,9,.35f),new Color(.12f,.22f,.34f),null);
            Cube("Window glass",new Vector3(x+5,5,18.8f),new Vector3(9.7f,8.7f,.08f),new Color(.12f,.23f,.39f),null);
        }
        Cube("Ceiling",new Vector3(0,10,0),new Vector3(70,.35f,54),new Color(.055f,.07f,.10f),null);
        for(int x=-28;x<=28;x+=14) {
            Cube("Ceiling light",new Vector3(x,9.78f,1),new Vector3(7,.06f,1.2f),new Color(.60f,.82f,1f),null);
            var l=new GameObject("Showroom spotlight").AddComponent<Light>(); l.type=LightType.Spot;l.spotAngle=58;l.range=24;l.intensity=5;l.color=new Color(.55f,.76f,1f);l.transform.position=new Vector3(x,9,0);l.transform.rotation=Quaternion.Euler(90,0,0);
        }
        // City skyline beyond the glass: stylised 3D buildings, not a flat background.
        for(int i=0;i<22;i++) {
            float x=-32+i*3f; float h=Random.Range(5f,16f);
            var b=Cube("Distant city tower",new Vector3(x,h*.5f,22.5f),new Vector3(Random.Range(1.5f,2.8f),h,1.5f),new Color(.10f,.18f,.30f),null);
            for(float y=1;y<h-1;y+=1.5f) Cube("Tower window",new Vector3(x,y,21.72f),new Vector3(.42f,.32f,.04f),new Color(.25f,.68f,1f),null);
        }
        for(int x=-31;x<=31;x+=15) {
            Cube("Front showroom pillar",new Vector3(x,4.5f,-13),new Vector3(1.2f,9,.9f),new Color(.07f,.10f,.15f),null);
            Cube("Pillar blue trim",new Vector3(x,4.5f,-12.48f),new Vector3(.08f,8.5f,.08f),new Color(.02f,.48f,1f),null);
        }
        vehicleRoot=new GameObject("Selected 3D Vehicle").transform;
        vehicleRoot.position=new Vector3(0,.25f,0);
        var camGo=new GameObject("Main Camera"); mainCamera=camGo.AddComponent<Camera>(); camGo.tag="MainCamera"; mainCamera.fieldOfView=52;
        camGo.AddComponent<AudioListener>(); camGo.transform.position=new Vector3(7,4,-8); camGo.transform.LookAt(new Vector3(0,1,0));
        orbitCamera=camGo.AddComponent<GarageOrbitCamera>(); orbitCamera.target=vehicleRoot;
        CreateDriveWorld();
    }

    void CreateDriveWorld() {
        var root=new GameObject("Driving city");
        Cube("Long asphalt road",new Vector3(0,-.35f,450),new Vector3(18,.35f,1100),new Color(.075f,.085f,.10f),root.transform);
        Cube("Left sidewalk",new Vector3(-10,.0f,450),new Vector3(2,.45f,1100),new Color(.35f,.38f,.40f),root.transform);
        Cube("Right sidewalk",new Vector3(10,.0f,450),new Vector3(2,.45f,1100),new Color(.35f,.38f,.40f),root.transform);
        for(int z=-70;z<1000;z+=13) Cube("Lane marking",new Vector3(0,-.15f,z),new Vector3(.18f,.04f,6),new Color(.9f,.9f,.84f),root.transform);
        for(int side=-1;side<=1;side+=2) for(int z=-50;z<1000;z+=38) {
            float h=Random.Range(9f,27f), x=side*Random.Range(17f,25f);
            Cube("Roadside building",new Vector3(x,h/2,z),new Vector3(Random.Range(7,12),h,Random.Range(10,18)),new Color(.18f,.22f,.29f),root.transform);
        }
        root.SetActive(false);
        driveWorld=root;
    }
    GameObject driveWorld;

    IEnumerator LoadSelectedVehicle() {
        modelReady=false; SetStatus("3D araç yükleniyor...");
        if(vehicleRoot.childCount>0) for(int i=vehicleRoot.childCount-1;i>=0;i--) Destroy(vehicleRoot.GetChild(i).gameObject);
        var loader=vehicleRoot.gameObject.AddComponent<GlbVehicleLoader>();
        yield return loader.Load(vehicleFiles[selectedVehicle], 4.8f);
        modelReady=loader.loaded;
        if(!modelReady) SetStatus("Model yüklenemedi. StreamingAssets/Vehicles dosyalarını kontrol et.");
        else { AddWheelSpin(loader.loadedRoot); SetStatus("Araç hazır • Kamerayı sürükleyerek incele"); }
        if(vehicleTitle) vehicleTitle.text=vehicleNames[selectedVehicle];
    }
    void AddWheelSpin(Transform root) {
        foreach(Transform t in root.GetComponentsInChildren<Transform>(true)) {
            string n=t.name.ToLower();
            if(n.Contains("wheel")||n.Contains("tire")||n.Contains("tyre")||n.Contains("rim"))
                if(!t.GetComponent<WheelSpin>()) t.gameObject.AddComponent<WheelSpin>();
        }
    }
    public void SelectVehicle(int i) { if(mode!=Mode.Garage)return; selectedVehicle=Mathf.Clamp(i,0,1); Destroy(vehicleRoot.GetComponent<GlbVehicleLoader>()); StartCoroutine(LoadSelectedVehicle()); }
    public void StartDriving() {
        if(!modelReady){SetStatus("Araç henüz yüklenmedi.");return;}
        mode=Mode.Driving; garageUI.SetActive(false); driveUI.SetActive(true); driveWorld.SetActive(true);
        vehicleRoot.position=new Vector3(0,.05f,0); vehicleRoot.rotation=Quaternion.identity;
        if(!vehicleRoot.GetComponent<Collider>()) {
            var box=vehicleRoot.gameObject.AddComponent<BoxCollider>();
            box.center=new Vector3(0,.55f,0); box.size=new Vector3(2.1f,1.25f,4.7f);
        }
        carController=vehicleRoot.gameObject.GetComponent<CarController>();
        if(!carController) carController=vehicleRoot.gameObject.AddComponent<CarController>();
        carController.enabled=true; orbitCamera.enabled=true; orbitCamera.SetDriving(true);
        SetStatus("Sürüş başladı • Gaz, fren ve direksiyon kullan");
    }
    public void BackToGarage() {
        mode=Mode.Garage; driveUI.SetActive(false); garageUI.SetActive(true); driveWorld.SetActive(false);
        if(carController) { Destroy(carController); carController=null; }
        vehicleRoot.position=new Vector3(0,.25f,0); vehicleRoot.rotation=Quaternion.identity;
        orbitCamera.SetDriving(false); SetStatus("Garaj • Aracını seç ve incele");
    }
    public void SetCameraMode(int m) { if(orbitCamera) orbitCamera.SetView(m); }
    public void SetStatus(string s){if(statusText)statusText.text=s;}
    GameObject Cube(string n,Vector3 p,Vector3 s,Color c,Transform parent) {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.position=p;g.transform.localScale=s;
        if(parent)g.transform.SetParent(parent,true);g.GetComponent<Renderer>().material=Mat(c,.35f,.25f);return g;
    }
    Material Mat(Color c,float metallic,float smooth) {
        var m=new Material(Shader.Find("Standard"));m.color=c;m.SetFloat("_Metallic",metallic);m.SetFloat("_Glossiness",smooth);return m;
    }
    void BuildUI() {
        var es=new GameObject("EventSystem");es.AddComponent<EventSystem>();es.AddComponent<StandaloneInputModule>();
        var cgo=new GameObject("Garage and driving UI");var canvas=cgo.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=cgo.AddComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1536,864);cgo.AddComponent<GraphicRaycaster>();
        garageUI=new GameObject("Garage UI");garageUI.transform.SetParent(canvas.transform,false);
        driveUI=new GameObject("Driving UI");driveUI.transform.SetParent(canvas.transform,false);
        vehicleTitle=Label(garageUI.transform,"BUGATTI CHIRON",new Vector2(.82f,.83f),new Vector2(.32f,.09f),27,TextAnchor.MiddleCenter);
        Label(garageUI.transform,"YİĞİT ŞEHİR SÜRÜŞÜ 3D",new Vector2(.5f,.95f),new Vector2(.62f,.08f),34,TextAnchor.MiddleCenter);
        Label(garageUI.transform,"12.500  ◉",new Vector2(.15f,.95f),new Vector2(.18f,.07f),23,TextAnchor.MiddleCenter);
        Button(garageUI.transform,"⚙",new Vector2(.045f,.94f),new Vector2(.065f,.09f),()=>SetStatus("Ayarlar • Ses ve grafik seçenekleri yakında"));
        Button(garageUI.transform,"GARAJ",new Vector2(.09f,.72f),new Vector2(.14f,.11f),()=>SetStatus("Garaj seçimi"));
        Button(garageUI.transform,"ARAÇLAR",new Vector2(.09f,.59f),new Vector2(.14f,.11f),()=>SelectVehicle((selectedVehicle+1)%2));
        Button(garageUI.transform,"ÖZELLEŞTİR",new Vector2(.09f,.46f),new Vector2(.14f,.11f),()=>SetStatus("Araç rengi: varsayılan model kaplaması"));
        Button(garageUI.transform,"BUGATTI",new Vector2(.18f,.16f),new Vector2(.16f,.12f),()=>SelectVehicle(0));
        Button(garageUI.transform,"BMW",new Vector2(.36f,.16f),new Vector2(.16f,.12f),()=>SelectVehicle(1));
        Button(garageUI.transform,"−",new Vector2(.72f,.16f),new Vector2(.07f,.10f),()=>orbitCamera.Zoom(1.5f));
        Button(garageUI.transform,"+",new Vector2(.80f,.16f),new Vector2(.07f,.10f),()=>orbitCamera.Zoom(-1.5f));
        Button(garageUI.transform,"SÜRÜŞE BAŞLA  ▶",new Vector2(.55f,.075f),new Vector2(.40f,.13f),StartDriving);
        statusText=Label(garageUI.transform,"3D araç yükleniyor...",new Vector2(.5f,.29f),new Vector2(.6f,.05f),18,TextAnchor.MiddleCenter);
        Button(driveUI.transform,"GAR AJA DÖN",new Vector2(.10f,.92f),new Vector2(.17f,.09f),BackToGarage);
        Button(driveUI.transform,"TAMPON",new Vector2(.79f,.92f),new Vector2(.13f,.08f),()=>SetCameraMode(0));
        Button(driveUI.transform,"İÇ",new Vector2(.90f,.92f),new Vector2(.08f,.08f),()=>SetCameraMode(1));
        Button(driveUI.transform,"DIŞ",new Vector2(.68f,.92f),new Vector2(.10f,.08f),()=>SetCameraMode(2));
        Hold(driveUI.transform,"◀",new Vector2(.10f,.20f),new Vector2(.12f,.17f),2);
        Hold(driveUI.transform,"▶",new Vector2(.25f,.20f),new Vector2(.12f,.17f),3);
        Hold(driveUI.transform,"FREN",new Vector2(.72f,.20f),new Vector2(.13f,.15f),1);
        Hold(driveUI.transform,"GAZ",new Vector2(.88f,.22f),new Vector2(.14f,.20f),0);
        driveUI.SetActive(false);
    }
    Text Label(Transform parent,string value,Vector2 a,Vector2 size,int fs,TextAnchor align) {
        var g=new GameObject("Text "+value);g.transform.SetParent(parent,false);var r=g.AddComponent<RectTransform>();r.anchorMin=r.anchorMax=a;r.sizeDelta=new Vector2(size.x*1536,size.y*864);
        var t=g.AddComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.text=value;t.fontSize=fs;t.fontStyle=FontStyle.Bold;t.alignment=align;t.color=Color.white;return t;
    }
    void Button(Transform parent,string value,Vector2 a,Vector2 size,UnityEngine.Events.UnityAction action) {
        var g=new GameObject("Button "+value);g.transform.SetParent(parent,false);var r=g.AddComponent<RectTransform>();r.anchorMin=r.anchorMax=a;r.sizeDelta=new Vector2(size.x*1536,size.y*864);
        var im=g.AddComponent<Image>();im.color=new Color(.015f,.12f,.28f,.90f);var b=g.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(action);
        var t=Label(g.transform,value,new Vector2(.5f,.5f),new Vector2(1,1),22,TextAnchor.MiddleCenter);var tr=t.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.sizeDelta=Vector2.zero;
    }
    void Hold(Transform p,string txt,Vector2 a,Vector2 size,int control) {
        var g=new GameObject("Hold "+txt);g.transform.SetParent(p,false);var r=g.AddComponent<RectTransform>();r.anchorMin=r.anchorMax=a;r.sizeDelta=new Vector2(size.x*1536,size.y*864);
        var im=g.AddComponent<Image>();im.color=new Color(.02f,.16f,.32f,.82f);var h=g.AddComponent<HoldDriveButton>();h.control=control;
        var t=Label(g.transform,txt,new Vector2(.5f,.5f),new Vector2(1,1),26,TextAnchor.MiddleCenter);var tr=t.GetComponent<RectTransform>();tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;tr.sizeDelta=Vector2.zero;
    }
}
