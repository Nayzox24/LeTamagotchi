using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class CreationScene
{
    const string chemin = "Assets/Tamagotchi.unity";
    static CreationScene() { EditorApplication.delayCall += Initialiser; }
    static void Initialiser() { if (!System.IO.File.Exists(chemin) && !EditorApplication.isPlayingOrWillChangePlaymode) Creer(); }
    static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out Color c); return c; }
    static RectTransform Rect(string nom, Transform parent, float x, float y, float w, float h)
    {
        var r = new GameObject(nom, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false); r.anchorMin = r.anchorMax = new Vector2(.5f,.5f); r.sizeDelta = new Vector2(w,h); r.anchoredPosition = new Vector2(x,y); return r;
    }
    static Image Img(string nom, Transform p, float x,float y,float w,float h, Color c)
    { var i = Rect(nom,p,x,y,w,h).gameObject.AddComponent<Image>(); i.color=c; i.raycastTarget=false; return i; }
    static Text Txt(string nom, Transform p,float x,float y,float w,float h,string s,int taille,Color c)
    { var t=Rect(nom,p,x,y,w,h).gameObject.AddComponent<Text>(); t.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.text=s; t.fontSize=taille; t.color=c; t.alignment=TextAnchor.MiddleCenter; t.raycastTarget=false; return t; }
    static Sprite SpriteAsset(string n)
    { string p="Assets/Resources/"+n+".png"; var imp=(TextureImporter)AssetImporter.GetAtPath(p); imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single; imp.alphaIsTransparency=true; imp.mipmapEnabled=false; imp.filterMode=FilterMode.Point; imp.textureCompression=TextureImporterCompression.Uncompressed; imp.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(p); }
    static Image Barre(Transform p,string nom,float x,Color c)
    { Txt(nom,p,x,135,125,24,nom,19,C("#51384C")); var bg=Img("Fond"+nom,p,x,109,115,13,C("#D8C8D1")); var f=Img("Barre"+nom,bg.transform,0,0,115,13,c); f.rectTransform.anchorMin = new Vector2(0, .5f); f.rectTransform.anchorMax = new Vector2(0, .5f); f.rectTransform.pivot = new Vector2(0, .5f); f.rectTransform.anchoredPosition = Vector2.zero; return f; }
    static void Bouton(Transform p,string nom,float x,float y,float w,float h,UnityAction action,bool visible)
    { var i=Img(nom,p,x,y,w,h,visible?C("#B93671"):new Color(1,1,1,.65f)); i.raycastTarget=true; var b=i.gameObject.AddComponent<Button>(); b.targetGraphic=i; var colors=b.colors; colors.normalColor=Color.white; colors.highlightedColor=C("#FFD0E4"); colors.pressedColor=C("#D84B91"); colors.selectedColor=Color.white; colors.fadeDuration=.08f; b.colors=colors; UnityEventTools.AddPersistentListener(b.onClick,action); if(visible) Txt("Texte",i.transform,0,0,w,h,nom,22,Color.white); }
    [MenuItem("Tamagotchi/Creer la scene")]
    public static void Creer()
    {
        var coque=SpriteAsset("tamgochi"); var joie=SpriteAsset("joie"); var triste=SpriteAsset("triste"); var fatigue=SpriteAsset("fatigue");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var cam=new GameObject("Main Camera",typeof(Camera)); cam.tag="MainCamera"; cam.GetComponent<Camera>().orthographic=true; cam.transform.position=new Vector3(0,0,-10); EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D; cam.GetComponent<Camera>().clearFlags=CameraClearFlags.SolidColor; cam.GetComponent<Camera>().backgroundColor=C("#FCE8F1");
        var canvas=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)); canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay; var scaler=canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1280,900); scaler.matchWidthOrHeight=1;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        var p=canvas.transform; var cadre=Img("Boitier",p,0,0,900,900,Color.white); cadre.sprite=coque; cadre.preserveAspect=true;
        var ecran=Img("Ecran",cadre.transform,5,40,318,330,C("#FFF3F8")); ecran.transform.SetAsFirstSibling(); // screen is a child, visible through transparent opening
        var ep=ecran.transform;
        var g=new GameObject("GestionTamagotchi"); var besoins=g.AddComponent<BesoinsTamagotchi>(); var actions=g.AddComponent<Tamagotchi>(); actions.besoins=besoins;
        var ui=g.AddComponent<TamagotchiUI>(); ui.besoins=besoins;
        // Fit three bars inside the screen.
        ui.barreFaim=Barre(ep,"Faim",-102,C("#E8A33A")); ui.barreEnergie=Barre(ep,"Energie",0,C("#75AC65")); ui.barreHumeur=Barre(ep,"Humeur",102,C("#D65A9D"));
        foreach(var f in new[]{ui.barreFaim,ui.barreEnergie,ui.barreHumeur}) { ((RectTransform)f.transform.parent).sizeDelta=new Vector2(88,13); f.rectTransform.sizeDelta=new Vector2(88,13); }
        ui.texteFaim=Txt("PourcentageFaim",ep,-102,88,95,22,"100%",16,C("#51384C")); ui.texteEnergie=Txt("PourcentageEnergie",ep,0,88,95,22,"100%",16,C("#51384C")); ui.texteHumeur=Txt("PourcentageHumeur",ep,102,88,95,22,"100%",16,C("#51384C")); actions.message=Txt("MessageAction",ep,0,-125,300,35,"",22,C("#A52C68"));
        var animal=Img("Kirby",ep,0,-12,175,175,Color.white); animal.sprite=joie; animal.preserveAspect=true;
        var gi=g.AddComponent<GestionImageTamagotchi>(); gi.besoins=besoins; gi.imageAnimal=animal; gi.joie=joie; gi.triste=triste; gi.fatigue=fatigue;
        Bouton(cadre.transform,"Nourrir",-119,-226,75,75,actions.Nourrir,false); Bouton(cadre.transform,"Dormir",2,-257,75,75,actions.Dormir,false); Bouton(cadre.transform,"Jouer",127,-226,75,75,actions.Jouer,false);
        Txt("LegendeNourrir",cadre.transform,-119,-281,100,26,"Nourrir",18,C("#51384C")); Txt("LegendeDormir",cadre.transform,2,-310,100,26,"Dormir",18,C("#51384C")); Txt("LegendeJouer",cadre.transform,127,-281,100,26,"Jouer",18,C("#51384C"));
        var fin=g.AddComponent<GestionFinPartie>(); fin.besoins=besoins; var panel=Img("EcranGameOver",ep,0,0,318,330,C("#FFF3F8")); panel.raycastTarget=true; fin.ecranGameOver=panel.gameObject;
        Txt("Titre",panel.transform,0,110,300,65,"Ton Tamagotchi\ns'est sauvé !",25,C("#8C2858")); var a=Img("KirbyTriste",panel.transform,0,22,90,90,Color.white); a.sprite=triste; a.preserveAspect=true;
        Txt("Message",panel.transform,0,-54,300,65,"Il est parti chercher une famille\nqui s'occupe mieux de lui.",17,C("#51384C")); Bouton(panel.transform,"Rejouer",0,-120,160,43,fin.Rejouer,true); panel.gameObject.SetActive(false);
        EditorSceneManager.SaveScene(scene,chemin); EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(chemin,true)}; AssetDatabase.SaveAssets();
    }
}
