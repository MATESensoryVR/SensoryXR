using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// V14: preserve the apartment geometry. Home alone uses the panoramic lab.
public partial class SensoryXR
{
    bool sxr14Prepared;
    GameObject sxr14PreparedApartment;
    Transform Sxr14Find(string name){
        if(!apartmentRoot)return null;
        foreach(var t in apartmentRoot.GetComponentsInChildren<Transform>(true))
            if(string.Equals(t.name,name,StringComparison.OrdinalIgnoreCase))return t;
        return null;
    }
    bool Sxr14Plant(string n){
        return Regex.IsMatch(n,@"(^|[^a-z])(broadleaf|plant[_ ]?pot|potted[_ ]?plant|house[_ ]?plant|flower[_ ]?pot|plant|ficus|monstera)([^a-z]|$)",RegexOptions.IgnoreCase);
    }
    void Sxr14Hide(Transform t){
        if(!t)return;
        foreach(var r in t.GetComponentsInChildren<Renderer>(true))r.forceRenderingOff=true;
        foreach(var c in t.GetComponentsInChildren<Collider>(true))if(!actions.ContainsKey(c))c.enabled=false;
    }
    Material Sxr14Material(Color color,bool metal=false,bool unlit=false){
        var sh=Shader.Find(unlit?"Universal Render Pipeline/Unlit":"Universal Render Pipeline/Lit");
        if(!sh)sh=Shader.Find("Universal Render Pipeline/Unlit");
        if(!sh)return null;
        var m=new Material(sh);m.color=color;
        if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);
        if(m.HasProperty("_Metallic"))m.SetFloat("_Metallic",metal ? .8f : 0f);
        if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",metal ? .88f : .25f);
        return m;
    }
    GameObject Sxr14Box(Transform p,string name,Vector3 pos,Vector3 size,Material m){
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(p,false);
        g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;
        var c=g.GetComponent<Collider>();c.enabled=false;Destroy(c);return g;
    }
    
    void Sxr20EncloseDiningRoom()
    {
        string[] names = {
            "BlockC_BackWall",
            "BlockC_BackWall (1)",
            "BlockC_BackWall (2)",
            "BlockC_BackWall (3)"
        };

        Transform[] walls = new Transform[4];

        for(int i=0; i<4; i++)
        {
            walls[i] = Sxr14Find(names[i]);
            if(!walls[i] || !walls[i].parent ||
               !walls[i].GetComponent<Renderer>())
            {
                Debug.LogWarning("SXR: Dining wall missing.");
                return;
            }
        }

        Transform parent = walls[0].parent;

        foreach(var wall in walls)
            if(wall.parent != parent) return;

        if(parent.Find("SXR20 Room Extension")) return;

        var group = new GameObject(
            "SXR20 Room Extension"
        ).transform;

        group.SetParent(parent, false);

        float floor = walls[0].localPosition.y
                    - walls[0].localScale.y * .5f;

        float ceilingY = floor + 3.60f;

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minZ = float.MaxValue;
        float maxZ = float.MinValue;

        foreach(var wall in walls)
        {
            Vector3 pos = wall.localPosition;
            Vector3 size = wall.localScale;

            float top = pos.y + size.y * .5f;
            float extension = ceilingY - top;

            if(extension > .001f)
            {
                Sxr14Box(
                    group,
                    wall.name + " Upper Extension",
                    new Vector3(
                        pos.x,
                        top + extension * .5f,
                        pos.z
                    ),
                    new Vector3(
                        size.x,
                        extension,
                        size.z
                    ),
                    wall.GetComponent<Renderer>()
                        .sharedMaterial
                );
            }

            minX = Mathf.Min(minX, pos.x-size.x*.5f);
            maxX = Mathf.Max(maxX, pos.x+size.x*.5f);
            minZ = Mathf.Min(minZ, pos.z-size.z*.5f);
            maxZ = Mathf.Max(maxZ, pos.z+size.z*.5f);
        }

        var ceilingMaterial = Sxr14Material(
            new Color(.93f,.93f,.92f)
        );

        if(ceilingMaterial)
        {
            var ceiling = Sxr14Box(
                group,
                "White Dining Ceiling",
                new Vector3(
                    (minX+maxX)*.5f,
                    ceilingY+.05f,
                    (minZ+maxZ)*.5f
                ),
                new Vector3(
                    maxX-minX,
                    .10f,
                    maxZ-minZ
                ),
                ceilingMaterial
            );

            ceiling.GetComponent<Renderer>()
                .shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        Debug.Log("SXR V20: DINING ROOM ENCLOSED");
    }

void Sxr14Window(){
        // Wall and curtain names match the serialized dining layout.
        var wall=Sxr14Find("BlockC_BackWall (1)");
        if(!wall||!wall.parent){Debug.LogWarning("SXR V14: window wall not found; no wall modified.");return;}
        var wr=wall.GetComponent<Renderer>();var mf=wall.GetComponent<MeshFilter>();
        if(!wr||!mf||!mf.sharedMesh||Quaternion.Angle(wall.localRotation,Quaternion.identity)>1f){Debug.LogWarning("SXR V14: unexpected window wall geometry; retained original.");return;}
        var parent=wall.parent;if(parent.Find("SXR14 Dining Window"))return;
        var c=wall.localPosition;var s=wall.localScale;
        if(s.x<6f||s.y<2.5f||s.z>.3f||!wr.sharedMaterial){Debug.LogWarning("SXR V14: wall dimensions differ; retained original.");return;}
        float left=c.x-s.x*.5f,right=c.x+s.x*.5f,bottom=c.y-s.y*.5f,top=c.y+s.y*.5f;
        // Window occupies former curtain area, clear of the kitchen cabinets.
        float x0=0.25f,x1=3.10f,y0=.90f,y1=2.28f;
        if(x0<=left||x1>=right||y0<=bottom||y1>=top){Debug.LogWarning("SXR V14: window does not fit wall; retained original.");return;}
        var frame=Sxr14Material(new Color(.23f,.27f,.30f));var sky=Sxr14Material(new Color(.65f,.80f,.91f),false,true);
        var building=Sxr14Material(new Color(.76f,.78f,.77f),false,true);var glazing=Sxr14Material(new Color(.32f,.46f,.56f),false,true);
        var ground=Sxr14Material(new Color(.64f,.67f,.66f),false,true);
        if(!frame||!sky||!building||!glazing||!ground){Debug.LogWarning("SXR V14: window material unavailable; retained original.");return;}
        var group=new GameObject("SXR14 Dining Window").transform;group.SetParent(parent,false);
        var wallMat=wr.sharedMaterial;
        Sxr14Box(group,"Wall left",new Vector3((left+x0)*.5f,c.y,c.z),new Vector3(x0-left,s.y,s.z),wallMat);
        Sxr14Box(group,"Wall right",new Vector3((x1+right)*.5f,c.y,c.z),new Vector3(right-x1,s.y,s.z),wallMat);
        Sxr14Box(group,"Wall below window",new Vector3((x0+x1)*.5f,(bottom+y0)*.5f,c.z),new Vector3(x1-x0,y0-bottom,s.z),wallMat);
        Sxr14Box(group,"Wall above window",new Vector3((x0+x1)*.5f,(y1+top)*.5f,c.z),new Vector3(x1-x0,top-y1,s.z),wallMat);
        float mid=(x0+x1)*.5f,cy=(y0+y1)*.5f,z=c.z+.025f;
        foreach(float x in new[]{x0,mid,x1})Sxr14Box(group,"Window mullion",new Vector3(x,cy,z),new Vector3(.055f,y1-y0,.12f),frame);
        foreach(float y in new[]{y0,y1})Sxr14Box(group,"Window frame",new Vector3(mid,y,z),new Vector3(x1-x0+.055f,.055f,.12f),frame);
        Sxr14Box(group,"Window sill",new Vector3(mid,y0-.04f,z+.035f),new Vector3(x1-x0+.15f,.05f,.24f),wallMat);
        // Lightweight exterior view, beyond the real wall opening. No indoor plants.
        Sxr14Box(group,"Daylight sky backdrop",new Vector3(mid,3f,c.z-5f),new Vector3(15,9,.05f),sky);
        Sxr14Box(group,"Exterior ground",new Vector3(mid,-.08f,c.z-2.5f),new Vector3(12,.1f,5),ground);
        Sxr14Box(group,"Campus building",new Vector3(mid+1.25f,.60f,c.z-4f),new Vector3(4.5f,1.20f,.2f),building);
        for(int i=0;i<5;i++)Sxr14Box(group,"Exterior building window",new Vector3(mid-.5f+i*.85f,.60f,c.z-3.88f),new Vector3(.61f,.44f,.03f),glazing);
        // Keep the original wall collider as a safety boundary; only its rendering is replaced.
        wr.forceRenderingOff=true;
        foreach(var t in parent.GetComponentsInChildren<Transform>(true))
            if(t.name.StartsWith("sm_curtain",StringComparison.OrdinalIgnoreCase)||t.name.Equals("sm_rail",StringComparison.OrdinalIgnoreCase))Sxr14Hide(t);
        Debug.Log("SXR V14 WINDOW_READY: framed opening in original dining wall");
    }
    bool Sxr14Bounds(Transform obj,Transform space,out Bounds b){
        b=new Bounds();bool any=false;
        foreach(var r in obj.GetComponentsInChildren<Renderer>(true)){
            var local=r.localBounds;var min=local.min;var max=local.max;
            for(int i=0;i<8;i++){
                var v=new Vector3((i&1)==0?min.x:max.x,(i&2)==0?min.y:max.y,(i&4)==0?min.z:max.z);
                v=space.InverseTransformPoint(r.transform.TransformPoint(v));
                if(!any){b=new Bounds(v,Vector3.zero);any=true;}else b.Encapsulate(v);
            }
        }return any;
    }
    void Sxr14Tube(Transform p,List<Vector3> points,float radius,Material m){
        const int sides=16;var vertices=new List<Vector3>();var indices=new List<int>();
        for(int i=0;i<points.Count;i++){
            Vector3 tangent=(points[Mathf.Min(i+1,points.Count-1)]-points[Mathf.Max(0,i-1)]).normalized;
            Vector3 u=Vector3.forward;Vector3 v=Vector3.Cross(tangent,u).normalized;
            for(int j=0;j<sides;j++){float a=j*Mathf.PI*2/sides;vertices.Add(points[i]+radius*(Mathf.Cos(a)*u+Mathf.Sin(a)*v));}
            if(i==0)continue;
            for(int j=0;j<sides;j++){int a=(i-1)*sides+j,b=(i-1)*sides+(j+1)%sides,c=i*sides+j,d=i*sides+(j+1)%sides;indices.Add(a);indices.Add(b);indices.Add(c);indices.Add(b);indices.Add(d);indices.Add(c);}
        }
        var mesh=new Mesh{name="SXR14 Curved Chrome Pipe"};mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        var g=new GameObject("Curved faucet pipe");g.transform.SetParent(p,false);g.AddComponent<MeshFilter>().sharedMesh=mesh;g.AddComponent<MeshRenderer>().sharedMaterial=m;
    }
    void Sxr14Faucet(){
        var sink=Sxr14Find("sm_sink");var island=Sxr14Find("sm_kitchen_island");
        if(!sink||!sink.parent||!island){Debug.LogWarning("SXR V14: sink/island not found; faucet not added.");return;}
        var p=sink.parent;if(p.Find("SXR14 Sink Faucet"))return;
        // Retain a named existing faucet if the installed prefab already has one.
        foreach(var t in sink.GetComponentsInChildren<Transform>(true)){
            if(Regex.IsMatch(t.name,@"faucet|(^|[_ ])tap([_ .]|$)",RegexOptions.IgnoreCase)&&t.GetComponentsInChildren<Renderer>(true).Length>0){t.gameObject.SetActive(true);foreach(var rend in t.GetComponentsInChildren<Renderer>(true)){rend.enabled=true;rend.forceRenderingOff=false;}Debug.Log("SXR V14 FAUCET_READY: existing fixture");return;}
        }
        if(!Sxr14Bounds(sink,p,out Bounds sb)||!Sxr14Bounds(island,p,out Bounds ib)||sb.size.x<.08f||sb.size.x>1.5f){Debug.LogWarning("SXR V14: unexpected sink bounds; faucet not added.");return;}
        var chrome=Sxr14Material(new Color(.72f,.75f,.78f),true);if(!chrome)return;
        float y=Mathf.Max(sb.max.y,ib.max.y)+.003f;
        // Place on the far-side rim of the existing basin and curve toward its centre.
        
        // Mount faucet on the participant-facing side.
        Vector3 consumer = p.InverseTransformPoint(tablePosition);
        Vector3 toward = consumer - sb.center;

        float x = sb.center.x;
        float z = sb.center.z;

        if(Mathf.Abs(toward.x) >= Mathf.Abs(toward.z))
        {
            x = toward.x >= 0
                ? sb.max.x + .035f
                : sb.min.x - .035f;
        }
        else
        {
            z = toward.z >= 0
                ? sb.max.z + .035f
                : sb.min.z - .035f;
        }

        x = Mathf.Clamp(x, ib.min.x + .045f, ib.max.x - .045f);
        z = Mathf.Clamp(z, ib.min.z + .045f, ib.max.z - .045f);

        Vector3 inward = new Vector3(
            sb.center.x - x, 0f, sb.center.z - z
        ).normalized;

        float originalX = Mathf.Clamp(
            sb.min.x - .035f,
            ib.min.x + .045f,
            ib.max.x - .045f
        );

        float reach = Mathf.Clamp(
            sb.center.x - originalX, .12f, .29f
        );
        float r = reach * .5f;

        var group = new GameObject("SXR14 Sink Faucet").transform;
        group.SetParent(p, false);
        group.localPosition = new Vector3(x, y, z);
        group.localRotation = Quaternion.Euler(
            0f,
            Mathf.Atan2(-inward.z, inward.x) * Mathf.Rad2Deg,
            0f
        );

        var baseObj=GameObject.CreatePrimitive(PrimitiveType.Cylinder);baseObj.name="Chrome mounting flange";baseObj.transform.SetParent(group,false);baseObj.transform.localPosition=new Vector3(0,.009f,0);baseObj.transform.localScale=new Vector3(.065f,.009f,.065f);baseObj.GetComponent<Renderer>().sharedMaterial=chrome;var col=baseObj.GetComponent<Collider>();col.enabled=false;Destroy(col);
        var points=new List<Vector3>{Vector3.zero,new Vector3(0,.19f,0)};
        for(int i=1;i<=24;i++){float a=Mathf.PI*i/24f;points.Add(new Vector3(r*(1-Mathf.Cos(a)),.19f+r*Mathf.Sin(a),0));}
        points.Add(new Vector3(reach,.145f,0));Sxr14Tube(group,points,.012f,chrome);
        Sxr14Box(group,"Mixer lever",new Vector3(0,.075f,.037f),new Vector3(.018f,.018f,.070f),chrome);
        Debug.Log("SXR V14 FAUCET_READY: curved pipe added at original sink");
    }
    void Sxr12UpdateRoom(bool lobby){
        bool dining=mode==Experience.AV||(mode==Experience.VR&&vrExperience!=0);
        if(stableLab&&stableLab.activeSelf!=lobby)stableLab.SetActive(lobby);
        if(!dining||!apartmentRoot)return;
        if(!apartmentRoot.activeSelf)apartmentRoot.SetActive(true);
        if(sxr14Prepared&&sxr14PreparedApartment==apartmentRoot)return;
        sxr14Prepared=true;sxr14PreparedApartment=apartmentRoot;
        int plants=0;foreach(var t in apartmentRoot.GetComponentsInChildren<Transform>(true))if(Sxr14Plant(t.name)){Sxr14Hide(t);plants++;}
        Debug.Log("SXR V14 DINING_RESTORED: plant objects hidden="+plants);
        Sxr14Window();Sxr14Faucet();
        Sxr20EncloseDiningRoom();
    }
}
