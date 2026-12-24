# 팩 모델을 읽어 크기, 원점, 방향을 맞추고 삼각형을 줄여 모양과 UV만 json으로 뽑는다
import bpy,os,io,json,glob,math,contextlib
from mathutils import Vector
R="C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; F=R+"Assets/Furniture Mega Pack/"; P=R+"Assets/09. ThirdParty/PSX Mega Pack/Models/GLB (recommended)/"
idx={os.path.basename(f)[:-4]:f for f in glob.glob(P+"**/*.glb",recursive=True)}
# 이름: (삼각형 한도, 앞면이 +Y인가)
FU={"Chair/Chair05":(1600,1),"Chair/Chair22":(900,0),"Chair/Chair23":(900,0),"Chair/Chair27":(2200,1),"Chair/Chair28":(2600,1),"Chair/Chair31":(2200,0),"Chair/Chair38":(2600,0),"Chair/Chair41":(1600,1),"Chair/Chair39":(2600,1),"Table/Table03":(500,0),"Table/Table06":(500,0),"Table/Table43":(1500,0),"Table/Table48":(500,0),"Drawer/Drawer11":(1600,0),"Drawer/Drawer21":(1200,0),"Drawer/Drawer23":(1000,0),"Drawer/Drawer26":(1200,0),"Closet/Closet31":(600,0),"Kitchen/MicrowaveOven01":(900,0),"Kitchen/Refrigerator01":(1000,0)}
PS="planter_pot_mp_1_full potted_cactus_mp_1 cardboard_box_1 cardboard_box_2 cardboard_box_2_1 book_mp_1 book_mp_2 book_mp_3 book_mp_4 book_mp_5 book_mp_6 book_mp_7 book_mp_9 book_mp_10 open_book_mp_1 shelf_mp_5 shelf_mp_7 display_cabinet_mp_1 pc_monitor_mp_1 pc_mp_1 pc_keyboard_mp_1 tv_mp_1 wooden_crate_1 wooden_crate_3 clock_1 notebook_1 pen_mp_1 pencil_mp_1 padlock_1 vent_mp_1 electrical_outlet_1 light_switch_1 jerrycan_1 pc_speaker_1_left toy_brick_1 toy_brick_1_1 toy_brick_1_2 toy_brick_1_3 sponge_mp_1 glass_bottle_1 hand_saw_1 screwdriver_mp_1".split()
sc=bpy.data.scenes.get("PropView") or bpy.data.scenes.new("PropView"); bpy.context.window.scene=sc
for o in list(sc.collection.all_objects): bpy.data.objects.remove(o)
out={}; log=[]
def take(name,path,cap,flip,folder):
    before=set(bpy.data.objects)
    with contextlib.redirect_stdout(io.StringIO()): (bpy.ops.import_scene.fbx if path.endswith("fbx") else bpy.ops.import_scene.gltf)(filepath=path)
    new=[o for o in bpy.data.objects if o not in before]; bpy.context.view_layer.update(); ms=[o for o in new if o.type=="MESH"]; T0=sum(len(p.vertices)-2 for o in ms for p in o.data.polygons)
    parts=[]
    for o in ms:
        if T0>cap: md=o.modifiers.new("d","DECIMATE"); md.ratio=cap/T0
    dg=bpy.context.evaluated_depsgraph_get(); vs=[]; fs=[]
    for o in ms:
        e=o.evaluated_get(dg); me=e.to_mesh(); base=len(vs); mw=o.matrix_world; vs+=[mw@v.co for v in me.vertices]; ul=me.uv_layers.active.data; neg=mw.determinant()<0
        for p in me.polygons:
            m=o.material_slots[p.material_index].material if o.material_slots else None; im=next((n.image for n in m.node_tree.nodes if n.type=="TEX_IMAGE" and n.image and any(l.to_socket.name=="Base Color" for l in n.outputs[0].links)),None) if m else None
            tx=(m.name.split(".")[0] if folder else (im.name if im else "")); li=list(p.loop_indices); li=li[::-1] if neg else li
            fs.append([[me.loops[i].vertex_index+base for i in li],[[ul[i].uv[0],ul[i].uv[1]] for i in li],tx])
        e.to_mesh_clear()
    lo=Vector(min(v[k] for v in vs) for k in range(3)); hi=Vector(max(v[k] for v in vs) for k in range(3)); c=Vector(((lo.x+hi.x)/2,(lo.y+hi.y)/2,lo.z)); k=-1 if flip else 1
    out[name]=dict(size=[hi.x-lo.x,hi.z-lo.z,hi.y-lo.y],v=[[round((v.x-c.x)*k,4),round(v.z-c.z,4),round(-(v.y-c.y)*k,4)] for v in vs],f=fs)
    log.append("%s %d>%d %s %s"%(name,T0,sum(len(f[0])-2 for f in fs),[round(q,2) for q in out[name]["size"]],sorted({f[2] for f in fs})))
    for o in new: bpy.data.objects.remove(o)
for n,(cap,fl) in FU.items(): take(n.split("/")[1],F+"FBX/"+n+".fbx",cap,fl,True)
for n in PS: take(n,idx[n],99999,0,False)
json.dump(out,open(os.environ.get("TEMP","C:/Temp")+"/assets_raw.json","w"))
print("\n".join(log))
