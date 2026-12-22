"""Original humanoid test fixture. Run with Blender in background from project root."""
import bpy
import json
from math import radians
from mathutils import Matrix, Vector
from pathlib import Path

assert bpy.app.background
out = Path.cwd() / ".animation-lab" / "combo"
out.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 30
scene.frame_start, scene.frame_end = 1, 73
rig = bpy.data.objects.new("Fencer", bpy.data.armatures.new("Fencer"))
scene.collection.objects.link(rig)
bpy.context.view_layer.objects.active = rig
rig.select_set(True)
bpy.ops.object.mode_set(mode="EDIT")
widths = {}


def bone(name, parent, head, tail, width):
    b = rig.data.edit_bones.new(name)
    b.head, b.tail = head, tail
    if parent:
        b.parent = rig.data.edit_bones[parent]
    widths[name] = width


bone("Hips", None, (0,0,.94), (0,0,1.08), .15)
bone("Spine","Hips",(0,0,1.08),(0,0,1.26),.145)
bone("Chest","Spine",(0,0,1.26),(0,0,1.5),.19)
bone("Neck","Chest",(0,0,1.5),(0,0,1.58),.06)
bone("Head","Neck",(0,0,1.58),(0,0,1.81),.11)
for s, side in [(-1,"Left"),(1,"Right")]:
    bone(side+"UpperLeg","Hips",(.105*s,0,.94),(.125*s,-.025,.52),.093)
    bone(side+"LowerLeg",side+"UpperLeg",(.125*s,-.025,.52),(.14*s,0,.095),.071)
    bone(side+"Foot",side+"LowerLeg",(.14*s,0,.095),(.14*s,-.19,.055),.067)
    bone(side+"Shoulder","Chest",(.04*s,0,1.45),(.22*s,0,1.45),.074)
    bone(side+"UpperArm",side+"Shoulder",(.22*s,0,1.45),(.52*s,0,1.45),.067)
    bone(side+"LowerArm",side+"UpperArm",(.52*s,0,1.45),(.79*s,0,1.45),.052)
    bone(side+"Hand",side+"LowerArm",(.79*s,0,1.45),(.9*s,0,1.45),.051)
bone("Sword","RightHand",(.845,0,1.45),(.845,0,2.31),.026)
bpy.ops.object.mode_set(mode="OBJECT")

# Bind separate rigid volumes to one deforming skeleton.
pieces = []
for name, radius in widths.items():
    b = rig.data.bones[name]
    bpy.ops.mesh.primitive_uv_sphere_add(segments=12, ring_count=8)
    obj = bpy.context.object
    for v in obj.data.vertices:
        v.co = b.matrix_local @ Vector((v.co.x*radius, b.length*(.5+.56*v.co.y), v.co.z*radius))
    obj.vertex_groups.new(name=name).add(list(range(len(obj.data.vertices))), 1, "REPLACE")
    pieces.append(obj)
bpy.ops.object.select_all(action="DESELECT")
for obj in pieces:
    obj.select_set(True)
bpy.context.view_layer.objects.active = pieces[0]
bpy.ops.object.join()
mesh = bpy.context.object
mesh.name = "TrainingArmor"
mesh.parent = rig
mesh.modifiers.new("Skin", "ARMATURE").object = rig

# Frame, chest yaw, arm lift from vertical, elbow flexion, wrist pitch, stance.
poses = [(1,-8,23,64,0,0),(8,14,51,70,-12,.22),(13,-19,76,16,-61,.56),
         (18,-27,51,22,-70,.62),(26,5,45,66,-20,.28),(39,26,113,52,-15,0),
         (44,29,119,48,-12,.12),(51,-23,77,16,-66,1),(56,-32,46,21,-71,.92),
         (63,-16,34,43,-33,.55),(73,-8,23,64,0,0)]
events = {"Light":13,"Heavy":51}
for name, frame in events.items():
    scene.timeline_markers.new(name, frame=frame)
frames = []


def rot(axis, degrees):
    return Matrix.Rotation(radians(degrees), 3, axis)


def turn(name, rotation):
    p = rig.pose.bones[name]
    basis = p.bone.matrix_local.to_3x3()
    p.rotation_quaternion = (basis.inverted() @ rotation @ basis).to_quaternion()
    p.keyframe_insert("rotation_quaternion", frame=f)


for f in range(1,74):
    a,b = next((a,b) for a,b in zip(poses, poses[1:]) if a[0] <= f <= b[0])
    t = (f-a[0])/(b[0]-a[0])
    u = t*t*(3-2*t)
    if b[0] in events.values():
        u = t*t
    if a[0] in events.values():
        u = t*(2-t)
    yaw,lift,flex,wrist,lean = [x+(y-x)*u for x,y in zip(a[1:],b[1:])]
    turn("Spine",rot("Z",yaw*.4) @ rot("X",lean*10))
    turn("Chest",rot("Z",yaw*.6))
    turn("Neck",rot("Z",-yaw*.8) @ rot("X",-lean*7))
    turn("RightUpperArm",rot("X",-lift) @ rot("Y",83))
    turn("RightLowerArm",rot("Y",-83) @ rot("X",-flex) @ rot("Y",83))
    turn("RightHand",rot("Y",-83) @ rot("X",-wrist) @ rot("Y",83))
    turn("Sword",rot("Y",-83) @ rot("X",90))
    turn("LeftUpperArm",rot("X",-25-lean*12) @ rot("Y",-75))
    turn("LeftLowerArm",rot("Y",75) @ rot("X",-74+lean*24) @ rot("Y",-75))
    scene.frame_set(f)
    frames.append({p.name:[list(p.head),list(p.tail)] for p in rig.pose.bones})
scene.frame_set(1)
(out/"motion.json").write_text(json.dumps(dict(fps=30,events=events,frames=frames)))
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Combo.blend"))
bpy.ops.export_scene.fbx(filepath=str(out/"Combo.fbx"),add_leaf_bones=False,
    bake_anim_use_all_actions=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,
    axis_forward="-Z",axis_up="Y")

