# 거리 가게 광고에 넣을 음식 사진을 블렌더로 만들어 찍는 스크립트. "음식 사진" 장면을 새로 만들어 찍고, 투명 배경 PNG를 _street_food 폴더에 남긴다
import bpy, math, random, os
OUT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/_street_food/"
R = random.Random(5); TAU = math.tau

def mat(n, c, rough=.5, sss=0, metal=0, noise=None, trans=0):  # noise는 (둘째 색, 크기, 솟음)
    m = bpy.data.materials.new("F_" + n); nt = m.node_tree; b = next(q for q in nt.nodes if q.type == "BSDF_PRINCIPLED"); b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    b.inputs["Subsurface Weight"].default_value = sss; b.inputs["Subsurface Scale"].default_value = .06; b.inputs["Transmission Weight"].default_value = trans
    if noise:
        t = nt.nodes.new("ShaderNodeTexNoise"); t.inputs["Scale"].default_value = noise[1]; t.inputs["Detail"].default_value = 6; r = nt.nodes.new("ShaderNodeValToRGB"); r.color_ramp.elements[0].position = .38; r.color_ramp.elements[1].position = .64; r.color_ramp.elements[0].color = (*c, 1); r.color_ramp.elements[1].color = (*noise[0], 1)
        co = nt.nodes.new("ShaderNodeTexCoord"); nt.links.new(co.outputs["Object"], t.inputs["Vector"]); nt.links.new(t.outputs[0], r.inputs[0]); nt.links.new(r.outputs[0], b.inputs["Base Color"]); u = nt.nodes.new("ShaderNodeBump"); u.inputs["Strength"].default_value = noise[2]; u.inputs["Distance"].default_value = .05; nt.links.new(t.outputs[0], u.inputs["Height"]); nt.links.new(u.outputs[0], b.inputs["Normal"])
    return m
def mesh(n, v, f, m, sub=0, smooth=True):
    me = bpy.data.meshes.new(n); me.from_pydata(v, [], f); me.update(); o = bpy.data.objects.new(n, me); SC.collection.objects.link(o); me.materials.append(m)
    if smooth: me.polygons.foreach_set("use_smooth", [True] * len(f))
    if sub: s = o.modifiers.new("s", "SUBSURF"); s.levels = s.render_levels = sub
    return o
def lathe(n, prof, m, seg=72): v = [(r * math.cos(k * TAU / seg), r * math.sin(k * TAU / seg), z) for r, z in prof for k in range(seg)]; f = [(i * seg + k, i * seg + (k + 1) % seg, (i + 1) * seg + (k + 1) % seg, (i + 1) * seg + k) for i in range(len(prof) - 1) for k in range(seg)]; return mesh(n, v, f, m)
def disc(z, r, m): return lathe("d", [(r, z), (r * .5, z), (.001, z)], m)
def blob(p, s, rot, m, bump=.12, sub=2):  # 울퉁불퉁한 덩어리
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=3, radius=1, location=p, rotation=rot); o = bpy.context.object; sd = R.random() * 50
    for q in o.data.vertices: a = q.co; k = 1 + bump * (math.sin(a.x * 4 + sd) * math.cos(a.y * 5 + sd) + .5 * math.sin(a.z * 9 + sd * 2)); q.co = (a.x * s[0] * k, a.y * s[1] * k, a.z * s[2] * k)
    o.data.materials.append(m); o.data.polygons.foreach_set("use_smooth", [True] * len(o.data.polygons)); return o
def slab(p, w, l, t, yaw, tilt, m, curve=.1):  # 살짝 휜 얇은 조각
    n = 8; v, f = [], []
    for i in range(n + 1):
        a = i / n - .5; z = curve * math.cos(a * math.pi) + R.uniform(-.01, .01); q = w * (1 - .25 * abs(2 * a) ** 3)
        v += [(-q / 2, a * l, z), (q / 2, a * l, z + R.uniform(-.01, .01)), (q / 2, a * l, z - t), (-q / 2, a * l, z - t)]
    for i in range(n): f += [(i * 4 + k, i * 4 + (k + 1) % 4, i * 4 + 4 + (k + 1) % 4, i * 4 + 4 + k) for k in range(4)]
    f += [(3, 2, 1, 0), (n * 4, n * 4 + 1, n * 4 + 2, n * 4 + 3)]; o = mesh("slab", v, f, m, 1); o.location = p; o.rotation_euler = (tilt, R.uniform(-.12, .12), yaw); return o
def strand(pts, r, m):
    c = bpy.data.curves.new("n", "CURVE"); c.dimensions = "3D"; c.bevel_depth = r; c.bevel_resolution = 2; s = c.splines.new("NURBS"); s.points.add(len(pts) - 1); [setattr(s.points[i], "co", (*p, 1)) for i, p in enumerate(pts)]; s.use_endpoint_u = True; s.order_u = 4; c.materials.append(m); o = bpy.data.objects.new("n", c); SC.collection.objects.link(o)
def noodles(z, r, n, m, th=.022, h=.16):  # 돌돌 말아 담은 면
    for k in range(n):
        cx, cy, q = R.uniform(-.1, .1), R.uniform(-.1, .1), r * math.sqrt(R.uniform(.04, 1)); a = R.uniform(0, TAU); L = R.uniform(1.5, 4.5); w = R.uniform(.02, .05)
        strand([(cx + (q + w * math.sin(i * 1.7)) * math.cos(a + L * i / 11), cy + (q + w * math.sin(i * 1.7)) * math.sin(a + L * i / 11) * .92, z + h * (1 - (q / r) ** 2) + R.uniform(-.015, .03)) for i in range(12)], th, m)
def rings(n, z, r, m, big=1):  # 송송 썬 파
    for _ in range(n): a, q = R.uniform(0, TAU), r * math.sqrt(R.random()); bpy.ops.mesh.primitive_torus_add(major_radius=.045 * big * R.uniform(.7, 1.2), minor_radius=.016 * big, major_segments=14, minor_segments=6, location=(q * math.cos(a), q * math.sin(a), z(q) if callable(z) else z), rotation=(R.uniform(-.5, .5), R.uniform(-.5, .5), 0)); bpy.context.object.data.materials.append(m)
def sticks(n, p, spread, L, m, th=.018, z=.02):
    for _ in range(n): a = R.uniform(-.5, .5); x, y = p[0] + R.gauss(0, spread), p[1] + R.gauss(0, spread); q = p[2] + R.uniform(0, z); strand([(x + L * (i / 4 - .5) * math.cos(a), y + L * (i / 4 - .5) * math.sin(a), q + .02 * math.sin(i)) for i in range(5)], th, m)
def bowl(m, r=1, h=.62, t=.06): return lathe("bowl", [(.001, -.02), (r * .5, -.02), (r * .56, .02), (r * .86, h * .5), (r, h), (r - t * .5, h + .025), (r - t, h), (r * .8, h * .5), (r * .5, .1), (.001, .08)], m)
def plate(m, r=1.05): return lathe("plate", [(.001, 0), (r * .6, 0), (r * .95, .1), (r, .12), (r * .97, .14), (r * .62, .05), (.001, .05)], m)

def setup():
    global SC
    old = bpy.data.scenes.get("음식 사진")
    if old: clean()
    SC = bpy.data.scenes.new("음식 사진"); bpy.context.window.scene = SC; w = bpy.data.worlds.new("F_world"); SC.world = w; b = next(n for n in w.node_tree.nodes if n.type == "BACKGROUND"); b.inputs[0].default_value = (1, .96, .9, 1); b.inputs[1].default_value = .55
    c = bpy.data.objects.new("F_cam", bpy.data.cameras.new("F_cam")); SC.collection.objects.link(c); SC.camera = c; c.data.lens = 85; e = math.radians(44); c.location = (0, -6.2 * math.cos(e), 6.2 * math.sin(e) + .3); c.rotation_euler = (math.pi / 2 - e, 0, 0)
    for n, p, s, e in (("F_key", (-2.6, 2.2, 3.4), 1.6, 260), ("F_fill", (3, -2, 2.6), 2.5, 60)):
        l = bpy.data.lights.new(n, "AREA"); l.energy = e; l.size = s; o = bpy.data.objects.new(n, l); SC.collection.objects.link(o); o.location = p; o.rotation_euler = ((-o.location).to_track_quat("-Z", "Y")).to_euler()
    r = SC.render; r.engine = "CYCLES"; SC.cycles.samples = 48; SC.cycles.use_denoising = True; r.film_transparent = True; r.resolution_x = r.resolution_y = 512; r.image_settings.file_format = "PNG"; r.image_settings.color_mode = "RGBA"; SC.view_settings.view_transform = "Standard"; SC.view_settings.exposure = -.2
    try: SC.cycles.device = "GPU"
    except TypeError: pass
def wipe():
    for o in list(SC.collection.objects):
        if o.name.startswith("F_"): continue
        d = o.data; bpy.data.objects.remove(o); (bpy.data.meshes if isinstance(d, bpy.types.Mesh) else bpy.data.curves).remove(d)
def clean():
    s = bpy.data.scenes.get("음식 사진")
    if not s: return
    for o in list(s.collection.objects):
        d = o.data; bpy.data.objects.remove(o)
        for col in (bpy.data.meshes, bpy.data.curves, bpy.data.cameras, bpy.data.lights):
            if d.name in col and col[d.name] == d: col.remove(d); break
    w = s.world; bpy.data.scenes.remove(s); bpy.data.worlds.remove(w); [bpy.data.materials.remove(m) for m in list(bpy.data.materials) if m.name.startswith("F_")]

def dishes():
    white = mat("white", (.85, .84, .8), .2); black = mat("black", (.025, .022, .02), .35, noise=((.05, .045, .04), 9, .3)); steel = mat("steel", (.75, .75, .76), .22, metal=1); scal = mat("scal", (.2, .5, .08), .4, .1); scalw = mat("scalw", (.72, .85, .5), .4, .2); egg = mat("egg", (.95, .68, .12), .45, .2); red = mat("red", (.55, .05, .012), .22, noise=((.3, .02, .008), 7, .3)); beef = mat("beef", (.32, .17, .1), .45, .1, noise=((.55, .36, .25), 10, .4)); sesame = mat("sesame", (.85, .7, .45), .5)
    def soup():
        bowl(black); disc(.5, .87, mat("broth", (.8, .74, .62), .12, .3)); [slab((R.uniform(-.38, .38), R.uniform(-.34, .34), .5 + .02 * i), .34, .62, .05, R.uniform(-.7, .7), R.uniform(-.1, .1), beef, .08) for i in range(7)]; rings(60, .56, .55, scal); rings(25, .57, .4, scalw); sticks(14, (.1, .05, .62), .08, .4, egg)
    def noodle():
        bowl(white); disc(.46, .85, mat("clear", (.72, .52, .26), .08, .2)); noodles(.43, .74, 120, mat("somyeon", (.9, .82, .66), .35, .3)); sticks(26, (-.25, .15, .66), .1, .45, egg); sticks(20, (.3, .2, .64), .09, .4, scal, .02); sticks(18, (0, -.28, .64), .09, .4, mat("nori", (.02, .03, .02), .6), .016); rings(22, .64, .35, scal)
    def cold():
        bowl(steel, h=.55); disc(.4, .84, mat("cold", (.5, .3, .14), .06, .1)); noodles(.38, .6, 120, mat("memil", (.36, .25, .17), .3, .2), .018, .3)
        for s in (-1, 1): blob((.34, -.1, .62), (.17, .22, .11), (.3, 0, .4), mat("eggw", (.93, .92, .88), .3, .3), 0) if s < 0 else blob((.34, -.13, .68), (.1, .11, .07), (.3, 0, .4), egg, 0)
        [slab((-.3 + .06 * i, .12 + .03 * i, .68), .16, .4, .02, 1.2 + .1 * i, .2, mat("cuc%d" % i, (.55, .75, .35), .3, .2), .04) for i in range(5)]; [slab((-.05 + .1 * i, -.3, .62), .18, .3, .05, .5 * i, .1, beef, .05) for i in range(3)]; rings(30, .66, .4, sesame, .4)
    def redsoup():
        bowl(black); disc(.5, .87, mat("spicy", (.42, .05, .012), .1, .1, noise=((.62, .15, .03), 5, .1))); [slab((R.uniform(-.4, .4), R.uniform(-.35, .35), .52), .22, .6, .04, R.uniform(0, 3), .1, mat("cab%d" % i, (.62, .5, .22), .4, .2), .07) for i in range(6)]; [blob((R.uniform(-.35, .35), R.uniform(-.3, .3), .56), (.18, .13, .1), (0, 0, R.uniform(0, 3)), beef) for _ in range(5)]; rings(70, .62, .5, scal)
    def pork():
        plate(black); [slab((-.62 + i * .115, .02 * (i % 3) - .02, .13 + .012 * i), .2, 1.1 - .1 * abs(i - 5) / 5, .06, R.uniform(-.05, .05), 0, mat("pork%d" % i, (.72, .2, .18), .3, .2) if i % 2 else mat("fat%d" % i, (.9, .78, .7), .3, .3), .1) for i in range(11)]
        [blob((.55 + R.uniform(-.1, .15), R.uniform(-.45, .5), .2), (.26, .2, .06), (R.uniform(-.5, .5), R.uniform(-.5, .5), R.uniform(0, 3)), mat("let%d" % i, (.12, .36, .04), .45, .2, noise=((.35, .6, .15), 4, .4)), .3) for i in range(7)]
    def galbi():
        lathe("pan", [(.001, 0), (.95, 0), (1.08, .16), (1.02, .17), (.92, .05), (.001, .05)], black); [blob((q * math.cos(a), q * math.sin(a), .16 + .1 * (1 - q)), (.17, .13, .1), (R.random(), R.random(), R.uniform(0, 3)), red, .2) for q, a in ((.86 * math.sqrt(R.random()), R.uniform(0, TAU)) for _ in range(46))]
        [slab((.7 * math.cos(a), .7 * math.sin(a), .22), .2, .32, .03, R.uniform(0, 3), .3, mat("cabbage%d" % i, (.75, .72, .4), .4, .2), .06) for i, a in enumerate([.3, 1.5, 2.6, 3.7, 4.6, 5.6])]; [strand([(x, y, .3), (x + .12 * math.cos(a), y + .12 * math.sin(a), .33), (x + .26 * math.cos(a), y + .26 * math.sin(a), .3)], .05, mat("tteok%d" % i, (.85, .5, .3), .25, .3)) for i, (x, y, a) in enumerate((R.uniform(-.5, .4), R.uniform(-.5, .5), R.uniform(0, 6)) for _ in range(8))]; rings(40, .34, .6, scal); rings(40, .33, .7, sesame, .4)
    def fry():
        plate(white); gold = mat("gold", (.78, .4, .08), .5, .1, noise=((.95, .68, .28), 14, 1.0)); tail = mat("tail", (.75, .15, .04), .3)
        for i in range(8):
            x = -.63 + .18 * i; z = .2 + .1 * (i % 2); blob((x, .02, z), (.12, .5, .11), (0, 0, R.uniform(-.14, .14)), gold, .22); blob((x, .56, z), (.05, .12, .02), (.3, 0, .35), tail, 0); blob((x + .04, .56, z), (.05, .12, .02), (.3, 0, -.35), tail, 0)
        [blob((R.uniform(-.4, .4), R.uniform(-.75, -.5), .2), (.15, .13, .1), (R.random(), 0, R.random() * 3), gold, .25) for _ in range(6)]; [blob((.75, -.4 + .1 * k, .18), (.12, .1, .03), (R.random(), R.random(), k), scal, .3) for k in range(3)]
    def bread():
        plate(mat("wood", (.32, .17, .07), .5, noise=((.42, .24, .11), 5, .2)), 1.1); crust = mat("crust", (.5, .2, .045), .35, .1, noise=((.72, .38, .12), 2.5, .06)); top = mat("soboro", (.8, .56, .24), .7, noise=((.62, .36, .12), 18, 1.0))
        for i, (x, y, z, r) in enumerate(((-.5, .3, .3, .36), (.35, .42, .3, .36), (-.1, -.3, .3, .38), (.62, -.22, .28, .33), (-.72, -.25, .27, .3), (.02, .12, .62, .35))): blob((x, y, z), (r, r, r * .66), (0, 0, i), top if i % 3 == 1 else crust, .03 if i % 3 != 1 else .1); i % 3 == 0 and rings(16, lambda q, X=x: z + .23, .001, sesame, .5)
        [bpy.data.objects.remove(o) for o in list(SC.collection.objects) if o.name.startswith("Torus")]
    def coffee():
        plate(white, .95); lathe("cup", [(.001, .1), (.34, .1), (.52, .3), (.6, .62), (.57, .64), (.54, .6), (.001, .56)], white); disc(.585, .555, mat("latte", (.3, .13, .045), .25)); foam = mat("foam", (.9, .8, .66), .4, .2)
        for a in range(-2, 3): blob((.0 + .075 * a, .1 - .06 * abs(a), .59), (.05, .17, .008), (0, 0, -.3 * a), foam, 0)
        blob((0, -.12, .59), (.17, .1, .008), (0, 0, 0), foam, 0); bpy.ops.mesh.primitive_torus_add(major_radius=.17, minor_radius=.045, location=(.68, 0, .4), rotation=(math.pi / 2, 0, 0)); bpy.context.object.data.materials.append(white); [blob((.62 + .1 * k, -.55 + .05 * k, .15), (.07, .1, .045), (0, 0, k), mat("bean%d" % k, (.09, .035, .012), .35), 0) for k in range(3)]
    return dict(soup=soup, noodle=noodle, cold=cold, redsoup=redsoup, pork=pork, galbi=galbi, fry=fry, bread=bread, coffee=coffee)
def run(only=None):
    setup(); D = dishes()
    for k, f in D.items():
        if only and k not in only: continue
        wipe(); f(); [setattr(o, "name", "x") for o in ()]; SC.render.filepath = OUT + k + ".png"; bpy.ops.render.render(write_still=True, scene=SC.name)
    return [k for k in D if os.path.exists(OUT + k + ".png")]
