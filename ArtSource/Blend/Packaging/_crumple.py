import math
from mathutils import Vector, noise

def crumple_mesh(me, R, squash=0.72, seed=3, tmax=0.82, sep=0.25):
    xs=[v.co.x for v in me.vertices]; ys=[v.co.y for v in me.vertices]; zs=[v.co.z for v in me.vertices]
    cx=(max(xs)+min(xs))/2; cy=(max(ys)+min(ys))/2; hx=(max(xs)-min(xs))/2; hy=(max(ys)-min(ys))/2; zm=(max(zs)+min(zs))/2
    th=(max(zs)-min(zs)); off=Vector((seed*1.7,seed*3.1,seed*0.7))
    for v in me.vertices:
        x=(v.co.x-cx)/hx; y=(v.co.y-cy)/hy
        r=min(max(abs(x),abs(y)),1.0)
        phi=math.atan2(y,x)+0.35*noise.noise(Vector((x,y,0))*2+off)
        theta=r*math.pi*tmax
        p=Vector((x*1.3,y*1.3,0))+off
        crease=0.0
        for s,a in ((2.5,0.7),(5.5,0.45),(11.0,0.25),(20.0,0.1)):
            crease+=a*(1-abs(noise.noise(p*s)))**3
        lump=noise.noise(p*1.1+Vector((5,5,5)))
        rad=R*(1+0.3*lump+0.45*(crease-0.4)) + (v.co.z-zm)/th*R*sep
        d=Vector((math.sin(theta)*math.cos(phi), math.sin(theta)*math.sin(phi), math.cos(theta)))
        v.co=d*rad
    for v in me.vertices: v.co.z*=squash
    zmin=min(v.co.z for v in me.vertices)
    xs=[v.co.x for v in me.vertices]; ys=[v.co.y for v in me.vertices]
    cx=(max(xs)+min(xs))/2; cy=(max(ys)+min(ys))/2
    for v in me.vertices: v.co.x-=cx; v.co.y-=cy; v.co.z-=zmin
    for p in me.polygons: p.use_smooth=False
    me.update()

from mathutils import Vector
from mathutils.bvhtree import BVHTree
def _pit(p,a,b,c,n):
    return ((b-a).cross(p-a)).dot(n)>=-1e-9 and ((c-b).cross(p-b)).dot(n)>=-1e-9 and ((a-c).cross(p-c)).dot(n)>=-1e-9
def zfight_pairs(me, eps=0.0012):
    import bmesh
    bm=bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces[:])
    bm.verts.ensure_lookup_table(); bm.faces.ensure_lookup_table(); bm.normal_update()
    verts=[v.co.copy() for v in bm.verts]
    tris=[tuple(v.index for v in f.verts) for f in bm.faces]
    ns=[f.normal.copy() for f in bm.faces]; bm.free()
    bvh=BVHTree.FromPolygons(verts,tris,epsilon=0.0)
    sets=[set(t) for t in tris]; pairs=set()
    for ti,t in enumerate(tris):
        a,b,c=(verts[i] for i in t); n=ns[ti]
        if n.length<0.5: continue
        cen=(a+b+c)/3
        for p in (cen,cen.lerp(a,.6),cen.lerp(b,.6),cen.lerp(c,.6)):
            for _,_,tj,_ in bvh.find_nearest_range(p,eps):
                if tj is None or tj==ti or sets[ti]&sets[tj]: continue
                n2=ns[tj]
                if abs(n.dot(n2))<0.999: continue
                a2,b2,c2=(verts[i] for i in tris[tj]); q=p-n2*n2.dot(p-a2)
                if _pit(q,a2,b2,c2,n2): pairs.add((min(ti,tj),max(ti,tj)))
    return pairs,tris,ns
def fix_zfight(me, push=0.0025, rounds=6):
    for k in range(rounds):
        pairs,tris,ns=zfight_pairs(me)
        if not pairs: return k
        moved=set()
        for i,j in pairs:
            t=j
            for vi in tris[t]:
                if vi in moved: continue
                me.vertices[vi].co+=ns[t]*push; moved.add(vi)
        me.update()
    return -len(zfight_pairs(me)[0])
