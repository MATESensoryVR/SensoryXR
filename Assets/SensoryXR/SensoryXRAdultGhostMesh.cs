using UnityEngine;
using UnityEngine.XR.Hands;
using System.Collections.Generic;

// A lightweight, anatomically proportioned procedural hand surface.
// All positions are read from XR Hands; no animation or fake joint motion.
public sealed class SensoryXRAdultGhostMesh
{
    const int Sides=16;
    const int Steps=4;
    readonly Mesh mesh;
    readonly GameObject obj;
    readonly List<Vector3> vertices=new List<Vector3>(1300);
    static readonly float[] palmT={0f,.22f,.53f,.80f};
    static readonly float[] palmW={.63f,.78f,.94f,1f};
    static readonly float[] palmH={.010f,.014f,.015f,.012f};
    readonly List<int> indices=new List<int>(10000);
    List<int>[] sxr6Neighbours;
    Vector3[] sxr6Scratch;
    void Sxr6Connect(int a,int b){if(a==b)return;if(!sxr6Neighbours[a].Contains(b))sxr6Neighbours[a].Add(b);if(!sxr6Neighbours[b].Contains(a))sxr6Neighbours[b].Add(a);}
    void Sxr6Smooth(float amount){
        for(int i=0;i<vertices.Count;i++){
            var ns=sxr6Neighbours[i];Vector3 v=vertices[i];if(ns.Count==0){sxr6Scratch[i]=v;continue;}
            Vector3 avg=Vector3.zero;for(int j=0;j<ns.Count;j++)avg+=vertices[ns[j]];avg/=ns.Count;
            sxr6Scratch[i]=v+(avg-v)*amount;
        }
        for(int i=0;i<vertices.Count;i++)vertices[i]=sxr6Scratch[i];
    }
    void Sxr6SmoothSurface(){
        if(sxr6Neighbours==null||sxr6Neighbours.Length!=vertices.Count){
            sxr6Neighbours=new List<int>[vertices.Count];sxr6Scratch=new Vector3[vertices.Count];
            for(int i=0;i<vertices.Count;i++)sxr6Neighbours[i]=new List<int>(8);
            for(int i=0;i+2<indices.Count;i+=3){Sxr6Connect(indices[i],indices[i+1]);Sxr6Connect(indices[i+1],indices[i+2]);Sxr6Connect(indices[i+2],indices[i]);}
        }
        Sxr6Smooth(.32f);Sxr6Smooth(-.33f);
    }
    readonly int[,] roots=new int[4,Sides];
    readonly List<int> outline=new List<int>(60);
    readonly Vector3[,] points=new Vector3[5,4];
    readonly Vector3[] curve=new Vector3[6];
    readonly float[] radii=new float[6];
    static readonly XRHandJointID[,] joints={
        {XRHandJointID.ThumbMetacarpal,XRHandJointID.ThumbProximal,XRHandJointID.ThumbDistal,XRHandJointID.ThumbTip},
        {XRHandJointID.IndexProximal,XRHandJointID.IndexIntermediate,XRHandJointID.IndexDistal,XRHandJointID.IndexTip},
        {XRHandJointID.MiddleProximal,XRHandJointID.MiddleIntermediate,XRHandJointID.MiddleDistal,XRHandJointID.MiddleTip},
        {XRHandJointID.RingProximal,XRHandJointID.RingIntermediate,XRHandJointID.RingDistal,XRHandJointID.RingTip},
        {XRHandJointID.LittleProximal,XRHandJointID.LittleIntermediate,XRHandJointID.LittleDistal,XRHandJointID.LittleTip}
    };
    public SensoryXRAdultGhostMesh(Transform parent,Material material,string name){
        obj=new GameObject(name);obj.transform.SetParent(parent,false);
        mesh=new Mesh{name=name+" surface"};mesh.MarkDynamic();
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=material;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;
        obj.SetActive(false);
    }
    public void Hide(){if(obj)obj.SetActive(false);}
    bool Read(XRHand hand,XRHandJointID id,Transform space,out Vector3 p){
        p=Vector3.zero;if(!hand.GetJoint(id).TryGetPose(out Pose pose))return false;
        p=obj.transform.InverseTransformPoint(space.TransformPoint(pose.position));return true;
    }
    int Add(Vector3 p){int i=vertices.Count;vertices.Add(p);return i;}
    Vector3 World(int i){return vertices[i];}
    void Tri(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
    void Bridge(int a,int b,int count){for(int j=0;j<count;j++){int k=(j+1)%count;Tri(a+j,a+k,b+j);Tri(a+k,b+k,b+j);}}
    void BridgeOutline(int a,List<int> b){for(int j=0;j<b.Count;j++){int k=(j+1)%b.Count;Tri(a+j,a+k,b[j]);Tri(a+k,b[k],b[j]);}}
    static Vector3 Cat(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){
        return .5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t);
    }
    int Ring(Vector3 center,Vector3 tangent,Vector3 width,float radius,float thickness){
        Vector3 u=Vector3.ProjectOnPlane(width,tangent).normalized;
        if(u.sqrMagnitude<.5f)u=Vector3.Cross(tangent,Vector3.up).normalized;
        if(u.sqrMagnitude<.5f)u=Vector3.Cross(tangent,Vector3.right).normalized;
        Vector3 v=Vector3.Cross(tangent,u).normalized;
        int start=vertices.Count;
        for(int i=0;i<Sides;i++){
            float a=2*Mathf.PI*i/Sides;
            Add(center+u*(Mathf.Cos(a)*radius)+v*(Mathf.Sin(a)*radius*thickness));
        }return start;
    }
    void Finger(int f,Vector3 width,Vector3 palmDir,float size){
        Vector3 dir=(points[f,1]-points[f,0]).normalized;
        float r=(f==0?.011f:f==4?.0076f:f==3?.0088f:.0095f)*size;
        // Start slightly inside the palm; the four long fingers share this root ring with the palm.
        curve[0]=points[f,0]-(f==0?dir:palmDir)*(f==0?.012f:.007f)*size;
        curve[1]=points[f,0];curve[2]=points[f,1];curve[3]=points[f,2];curve[4]=points[f,3];
        Vector3 tipDir=(curve[4]-curve[3]).normalized;
        curve[5]=curve[4]+tipDir*(.0038f*size);
        radii[0]=r*.98f;radii[1]=r;radii[2]=r*.86f;radii[3]=r*.70f;radii[4]=r*.54f;radii[5]=r*.045f;
        int prev=Ring(curve[0],f==0?dir:palmDir,width,radii[0],.85f);
        if(f>0)for(int j=0;j<Sides;j++)roots[f-1,j]=prev+j;
        else{int cap=Add(curve[0]);for(int j=0;j<Sides;j++)Tri(cap,prev+(j+1)%Sides,prev+j);}
        for(int k=0;k<5;k++)for(int s=1;s<=Steps;s++){
            float t=(float)s/Steps;
            Vector3 a=curve[Mathf.Max(0,k-1)],b=curve[k],c=curve[k+1],d=curve[Mathf.Min(5,k+2)];
            Vector3 center=Cat(a,b,c,d,t);
            Vector3 tangent=(Cat(a,b,c,d,Mathf.Min(1,t+.02f))-Cat(a,b,c,d,Mathf.Max(0,t-.02f))).normalized;
            if(tangent.sqrMagnitude<.5f)tangent=(c-b).normalized;
            if(tangent.sqrMagnitude<.5f)tangent=dir;
            int next=Ring(center,tangent,width,Mathf.Lerp(radii[k],radii[k+1],Mathf.SmoothStep(0f,1f,t)),.85f);
            Bridge(prev,next,Sides);prev=next;
        }
        int tip=Add(curve[5]+tipDir*.0005f);for(int j=0;j<Sides;j++)Tri(tip,prev+j,prev+(j+1)%Sides);
    }
    void Palm(Vector3 wrist,Vector3 knuckles,Vector3 width,Vector3 dir,float size){
        // Each long finger's base is part of the same palm mesh. Adjacent root
        // rings meet through webbing rather than separate floating capsules.
        outline.Clear();
        for(int f=0;f<4;f++)for(int j=0;j<=Sides/2;j++)outline.Add(roots[f,j]);
        for(int f=3;f>=0;f--)for(int j=Sides/2;j<=Sides;j++){
            if(f==3&&j==Sides/2||f==0&&j==Sides)continue;
            outline.Add(roots[f,j%Sides]);
        }
        Vector3 normal=Vector3.Cross(dir,width).normalized;
        float half=0f;foreach(int i in outline)half=Mathf.Max(half,Mathf.Abs(Vector3.Dot(World(i)-knuckles,width)));
        half=Mathf.Max(.030f*size,half);
        int count=outline.Count;int previous=-1;
        for(int ring=0;ring<4;ring++){
            float t=palmT[ring];
            float w=palmW[ring]*half;
            float thick=palmH[ring]*size;
            Vector3 center=Vector3.Lerp(wrist-dir*.013f*size,knuckles,t);
            int current=vertices.Count;
            for(int j=0;j<count;j++){
                float u=Mathf.Clamp(Vector3.Dot(World(outline[j])-knuckles,width)/half,-1f,1f);
                bool upper=j<4*(Sides/2+1);
                float height=Mathf.Sqrt(Mathf.Max(0f,1f-u*u))*thick*(upper?1f:-1f);
                Add(center+width*(u*w)+normal*height);
            }
            if(previous>=0)Bridge(previous,current,count);
            else {int cap=Add(center-dir*.002f);for(int j=0;j<count;j++)Tri(cap,current+(j+1)%count,current+j);}
            previous=current;
        }
        BridgeOutline(previous,outline);
    }
    public void Draw(XRHand hand,Transform space){
        if(!obj||!space||!hand.isTracked||!Read(hand,XRHandJointID.Wrist,space,out Vector3 wrist)){Hide();return;}
        for(int f=0;f<5;f++)for(int j=0;j<4;j++)if(!Read(hand,joints[f,j],space,out points[f,j])){Hide();return;}
        for(int f=0;f<5;f++)for(int j=0;j<3;j++)if((points[f,j+1]-points[f,j]).sqrMagnitude<.00000025f){Hide();return;}
        Vector3 knuckles=(points[1,0]+points[2,0]+points[3,0]+points[4,0])*.25f;
        Vector3 dir=(knuckles-wrist).normalized;
        Vector3 width=Vector3.ProjectOnPlane(points[1,0]-points[4,0],dir).normalized;
        if(dir.sqrMagnitude<.5f||width.sqrMagnitude<.5f){Hide();return;}
        float size=Mathf.Clamp(Vector3.Distance(points[1,0],points[4,0])/.062f,.68f,1.35f);
        vertices.Clear();indices.Clear();
        for(int f=0;f<5;f++)Finger(f,width,dir,size);
        Palm(wrist,knuckles,width,dir,size);
        Sxr6SmoothSurface();
        mesh.Clear();mesh.SetVertices(vertices);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();
        obj.SetActive(true);
    }
}
