"""Convert a Kimodo BVH (SOMA skeleton, centimetres, Y-up) into an FBX Unity can read.

Usage (from the project root):
  blender -b --factory-startup --python-exit-code 1 -P tools/animation/kimodo_to_fbx.py -- <in.bvh> <out_dir>
Writes <out_dir>/Kimodo.fbx, KimodoRest.fbx (T-pose for the Avatar), Kimodo.blend, frames.json
(hips/feet world positions in metres) and contacts.json (heel contact flags from the .npz beside the BVH).
"""
import bpy
import json
from mathutils import Matrix, Vector
import sys
from pathlib import Path

args = sys.argv[sys.argv.index("--")+1:]
src, out = Path(args[0]), Path(args[1])
out.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_anim.bvh(filepath=str(src), global_scale=.01, frame_start=1,
                        update_scene_fps=True, update_scene_duration=True)
src_rig = next(o for o in bpy.context.scene.objects if o.type == "ARMATURE")
src_rig.name = "SomaSource"
scene = bpy.context.scene
first, last = map(int, src_rig.animation_data.action.frame_range)
scene.frame_start, scene.frame_end = first, last

# SOMA's zero pose chains every bone along one axis; Unity needs a T-pose rest.
# Build a twin whose rest is the standing first frame with the arms opened to a T,
# make it copy the source in world space, and bake.
scene.frame_set(first)
posed = {b.name: b.matrix.copy() for b in src_rig.pose.bones}
bpy.ops.object.select_all(action="DESELECT")
src_rig.select_set(True)
bpy.context.view_layer.objects.active = src_rig
bpy.ops.object.duplicate()
rig = bpy.context.object
rig.name = rig.data.name = "Kimodo"
rig.animation_data_clear()
bpy.ops.object.mode_set(mode="EDIT")
eb = rig.data.edit_bones
for b in eb:
    length = b.length
    b.matrix = posed[b.name]
    b.length = length


def subtree(bone):
    return [bone]+[d for c in bone.children for d in subtree(c)]


for side in ("Left", "Right"):
    chest = eb["Chest"].head
    t_dir = Vector((1 if eb[side+"Arm"].head.x > chest.x else -1, 0, 0))
    for name in (side+"Arm", side+"ForeArm", side+"Hand"):
        bone = eb[name]
        turn = (bone.tail-bone.head).normalized().rotation_difference(t_dir).to_matrix().to_4x4()
        pivot = bone.head.copy()
        move = Matrix.Translation(pivot) @ turn @ Matrix.Translation(-pivot)
        for d in subtree(bone):  # carry the rest of the arm (and fingers) rigidly
            d.matrix = move @ d.matrix
bpy.ops.object.mode_set(mode="POSE")
for b in rig.pose.bones:
    b.rotation_mode = "QUATERNION"
    c = b.constraints.new("COPY_TRANSFORMS")
    c.target, c.subtarget = src_rig, b.name
bpy.ops.pose.select_all(action="SELECT")
bpy.ops.nla.bake(frame_start=first, frame_end=last, only_selected=True, visual_keying=True,
                 clear_constraints=True, use_current_action=False, bake_types={"POSE"})
bpy.ops.object.mode_set(mode="OBJECT")
bpy.data.objects.remove(src_rig)
watch = ["Hips", "LeftFoot", "RightFoot", "LeftToeBase", "RightToeBase"]
frames = []
for f in range(first, last+1):
    scene.frame_set(f)
    frames.append({n: list(rig.matrix_world @ rig.pose.bones[n].head) for n in watch})
print("KIMODO frames", len(frames), "fps", scene.render.fps, "hips height", round(frames[0]["Hips"][2], 3))
(out/"frames.json").write_text(json.dumps(frames))
# Heel contact flags from the generator (npz next to the BVH): columns 0 = left, 3 = right.
import numpy as np
flags = np.load(src.with_suffix(".npz"))["foot_contacts"]
assert len(flags) == len(frames), "npz and BVH frame counts differ"
(out/"contacts.json").write_text(json.dumps({"left": flags[:, 0].astype(int).tolist(),
                                              "right": flags[:, 3].astype(int).tolist()}))
# Without a skinned mesh the FBX has no bind pose and Unity builds the Avatar from an
# animated pose. A tiny proxy (one triangle per bone, weighted to it) carries the T-pose.
proxy = bpy.data.meshes.new("BindProxy")
verts, faces = [], []
for bone in rig.data.bones:
    h = bone.head_local
    i = len(verts)
    verts += [h, h+Vector((.005, 0, 0)), h+Vector((0, .005, 0))]
    faces.append((i, i+1, i+2))
proxy.from_pydata(verts, [], faces)
proxy_obj = bpy.data.objects.new("BindProxy", proxy)
scene.collection.objects.link(proxy_obj)
for k, bone in enumerate(rig.data.bones):
    proxy_obj.vertex_groups.new(name=bone.name).add([3*k, 3*k+1, 3*k+2], 1, "REPLACE")
proxy_obj.parent = rig
proxy_obj.modifiers.new("Skin", "ARMATURE").object = rig
scene.frame_set(first)
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Kimodo.blend"))
rig.data.pose_position = "REST"  # T-pose only, for the Unity Avatar
bpy.ops.export_scene.fbx(filepath=str(out/"KimodoRest.fbx"), object_types={"ARMATURE", "MESH"},
    add_leaf_bones=False, bake_anim=False, axis_forward="-Z", axis_up="Y")
rig.data.pose_position = "POSE"
bpy.ops.export_scene.fbx(filepath=str(out/"Kimodo.fbx"), object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
    bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0,
    axis_forward="-Z", axis_up="Y")
