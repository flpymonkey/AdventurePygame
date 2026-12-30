"""Extract the shipped WaveWorld level from its Unity 5.5 build.

pip install UnityPy==1.26.2 TypeTreeGeneratorAPI==0.0.10
python extract.py <path to WaveWorld clone> <output dir>
"""
import UnityPy, sys, os, json, glob, struct, math
from UnityPy.helpers.TypeTreeGenerator import TypeTreeGenerator
game, out = sys.argv[1], sys.argv[2]
os.makedirs(out + "/audio", exist_ok=True)
env = UnityPy.load(game + "/gameV8_Data")
gen = TypeTreeGenerator("5.5.0f3")
for dll in glob.glob(game + "/gameV8_Data/Managed/*.dll"):
    gen.load_dll(open(dll, "rb").read())
env.typetree_generator = gen
errors = []
files = {o.assets_file.name.lower(): o.assets_file for o in env.objects}
scripts = {(o.assets_file.name.lower(), o.path_id): o.read().m_ClassName
           for o in env.objects if o.type.name == "MonoScript"}
def read_script(o):
    """Resolve the script class by hand, then decode it with a type tree built from the DLL."""
    raw = o.get_raw_data()
    fid, pid = struct.unpack_from("<iq", raw, 16)  # m_Script sits after m_GameObject and m_Enabled
    fname = os.path.basename(o.assets_file.externals[fid - 1].path) if fid else o.assets_file.name
    name = scripts[(fname.lower(), pid)]
    dll = "UnityEngine.UI" if name in ("Image", "Text", "CanvasScaler", "GraphicRaycaster") else "Assembly-CSharp"
    full = "UnityEngine.UI." + name if dll == "UnityEngine.UI" else name
    nodes = gen.get_nodes_up(dll, full)
    return name, o.read_typetree(nodes=nodes)
def plain(v):
    """Turn raw typetree values into JSON-safe ones; keep object refs as ids."""
    if isinstance(v, dict): return {k: plain(x) for k, x in v.items()}
    if isinstance(v, (list, tuple)): return [plain(x) for x in v]
    return v if isinstance(v, (int, float, str, bool, type(None))) else str(v)
level = [o for o in env.objects if o.assets_file.name == "level1"]
objs = {}
for o in level:
    if o.type.name == "GameObject":
        d = o.read()
        objs[o.path_id] = {"id": o.path_id, "name": d.m_Name, "tag": d.m_Tag, "layer": d.m_Layer,
                           "active": bool(d.m_IsActive), "components": {}}
for o in level:
    t = o.type.name
    if t == "GameObject": continue
    try:
        if t == "MonoBehaviour":
            if struct.unpack_from("<iq", o.get_raw_data(), 16) == (0, 0):
                continue  # 72 components whose script was deleted before the build
            t, tree = read_script(o)
        else:
            tree = o.read_typetree()
        go = tree.get("m_GameObject", {}).get("m_PathID")
        if go not in objs: continue
        if t == "SpriteRenderer":
            r = o.read()
            try:
                sp = r.m_Sprite.read()
                tree["spriteName"] = sp.m_Name
                tree["spriteSize"] = [sp.m_Rect.width / sp.m_PixelsToUnits, sp.m_Rect.height / sp.m_PixelsToUnits]
                tree["spritePivot"] = [sp.m_Pivot.x, sp.m_Pivot.y]
            except Exception:
                tree["spriteName"] = None  # no sprite assigned, or a Unity built-in
        if t == "AudioSource":
            try: tree["clipName"] = o.read().m_audioClip.read().m_Name
            except Exception: tree["clipName"] = None
        objs[go]["components"].setdefault(t, []).append({"pathId": o.path_id, **plain(tree)})
    except Exception as e:
        errors.append((t, o.path_id, str(e)[:80]))
# World transforms: compose each Transform with its parents (2D: x, y, z-rotation, scale).
trs = {c["pathId"]: c for obj in objs.values() for k in ("Transform", "RectTransform") for c in obj["components"].get(k, [])}
def world(t):
    q, p, sc = t["m_LocalRotation"], t["m_LocalPosition"], t["m_LocalScale"]
    rot = 2 * math.atan2(q["z"], q["w"])
    parent = trs.get(t["m_Father"]["m_PathID"])
    if not parent: return p["x"], p["y"], rot, sc["x"], sc["y"]
    x, y, a, sx, sy = world(parent)
    lx, ly = p["x"] * sx, p["y"] * sy
    return (x + lx * math.cos(a) - ly * math.sin(a), y + lx * math.sin(a) + ly * math.cos(a),
            a + rot, sx * sc["x"], sy * sc["y"])
for obj in objs.values():
    for k in ("Transform", "RectTransform"):
        for t in obj["components"].get(k, []):
            x, y, a, sx, sy = world(t)
            obj["world"] = {"x": x, "y": y, "rotationDeg": math.degrees(a), "scaleX": sx, "scaleY": sy}
json.dump(list(objs.values()), open(out + "/level1.json", "w"))
meta = {}
for o in env.objects:
    if o.type.name == "Physics2DSettings":
        d = o.read_typetree()
        meta["gravity"], meta["layerCollisionMatrix"] = d["m_Gravity"], d["m_LayerCollisionMatrix"]
    elif o.type.name == "Camera" and o.assets_file.name == "level1":
        meta["orthographicSize"] = o.read_typetree()["orthographic size"]
    elif o.type.name == "TagManager":
        meta["tags"] = o.read_typetree()["tags"]
json.dump(meta, open(out + "/meta.json", "w"))
for o in env.objects:
    if o.type.name == "AudioClip":
        d = o.read()
        for name, data in d.samples.items():
            open(f"{out}/audio/{name}", "wb").write(data)
anims = {o.read().m_Name: plain(o.read_typetree()) for o in env.objects if o.type.name == "AnimationClip"}
json.dump(anims, open(out + "/animations.json", "w"))
print("objects", len(objs), "errors", len(errors), errors[:5])
