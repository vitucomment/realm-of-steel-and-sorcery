"""Original humanoid step-in combo: weight transfer, foot IK and root travel.

Run with Blender in background from the project root (see Test-Step.ps1).
Keeps the stationary combo.py untouched as the reference rehearsal.
Blender faces -Y; the FBX export maps it to Unity +Z.
"""
import bpy
import json
from math import pi, radians, sin
from mathutils import Matrix, Vector
from pathlib import Path

assert bpy.app.background
out = Path.cwd() / ".animation-lab" / "step"
out.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 30
FIRST, LAST = 1, 73
scene.frame_start, scene.frame_end = FIRST, LAST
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

# --- Tuning knobs (metres, frames at 30 fps) ---------------------------------
# Upper body: frame, chest yaw, arm lift, elbow flexion, wrist pitch, lean.
poses = [(1,-8,23,64,0,0),(8,14,51,70,-12,.22),(13,-19,76,16,-61,.56),
         (18,-27,51,22,-70,.62),(26,5,45,66,-20,.28),(39,26,113,52,-15,.05),
         (44,29,119,48,-12,.18),(51,-23,77,16,-66,1.25),(56,-32,46,21,-71,1.1),
         (63,-16,34,43,-33,.55),(73,-8,23,64,0,0)]
# Hips travel: frame, forward (-Y) offset, height offset. Feet stay planted.
hips = [(1,0,-.06),(8,-.03,-.07),(13,.15,-.09),(26,.30,-.06),(44,.26,-.07),
        (51,.52,-.11),(56,.54,-.11),(68,.60,-.065),(73,.60,-.06)]
# Ankle forward offsets: equal neighbours = planted, different = a step.
feet = {"Right": (.14, [(1,.12),(6,.12),(12,.42),(44,.42),(50,.72),(73,.72)]),
        "Left": (-.15, [(1,-.12),(18,-.12),(26,.18),(58,.18),(68,.48),(73,.48)])}
ANKLE_Z, STEP_LIFT, POLE_ANGLE = .095, .07, -90
events = {"Light": 13, "Heavy": 51}
# ------------------------------------------------------------------------------
for name, frame in events.items():
    scene.timeline_markers.new(name, frame=frame)


def smooth(t):
    return t*t*(3-2*t)


def track(keys, f):
    a, b = next((a, b) for a, b in zip(keys, keys[1:]) if a[0] <= f <= b[0])
    t = (f-a[0])/(b[0]-a[0])
    return a, b, t


def ankle(side, f):
    x, keys = feet[side]
    a, b, t = track(keys, f)
    forward = a[1]+(b[1]-a[1])*smooth(t)
    lift = STEP_LIFT*sin(pi*t) if a[1] != b[1] else 0
    return Vector((x, -forward, ANKLE_Z+lift))


contacts = {side+"Foot": [[a[0], b[0]] for a, b in zip(keys, keys[1:]) if a[1] == b[1]]
            for side, (_, keys) in feet.items()}

# Foot IK: an empty per ankle drives a two-bone chain and holds the foot flat.
targets = {}
for side in feet:
    target = bpy.data.objects.new(side+"FootTarget", None)
    scene.collection.objects.link(target)
    target.rotation_mode = "QUATERNION"
    target.rotation_quaternion = rig.data.bones[side+"Foot"].matrix_local.to_quaternion()
    ik = rig.pose.bones[side+"LowerLeg"].constraints.new("IK")
    ik.target, ik.chain_count = target, 2
    pole = bpy.data.objects.new(side+"KneePole", None)
    scene.collection.objects.link(pole)
    pole.parent = target  # stays half a metre in front of its own foot
    pole.location = target.rotation_quaternion.to_matrix().inverted() @ Vector((0, -.5, .45))
    ik.pole_target, ik.pole_angle = pole, radians(POLE_ANGLE)
    hold = rig.pose.bones[side+"Foot"].constraints.new("COPY_ROTATION")
    hold.target = target
    targets[side] = target


def rot(axis, degrees):
    return Matrix.Rotation(radians(degrees), 3, axis)


def turn(name, rotation):
    p = rig.pose.bones[name]
    basis = p.bone.matrix_local.to_3x3()
    p.rotation_quaternion = (basis.inverted() @ rotation @ basis).to_quaternion()
    p.keyframe_insert("rotation_quaternion", frame=f)


for f in range(FIRST, LAST+1):
    a, b, t = track(poses, f)
    u = smooth(t)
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
    ha, hb, ht = track(hips, f)
    hu = smooth(ht)
    offset = Vector((0, -(ha[1]+(hb[1]-ha[1])*hu), ha[2]+(hb[2]-ha[2])*hu))
    p = rig.pose.bones["Hips"]
    p.location = p.bone.matrix_local.to_3x3().inverted() @ offset
    p.keyframe_insert("location", frame=f)
    for side, target in targets.items():
        target.location = ankle(side, f)
        target.keyframe_insert("location", frame=f)

# Bake IK into plain bone rotations so the FBX needs no constraints.
bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
bpy.context.view_layer.objects.active = rig
bpy.ops.object.mode_set(mode="POSE")
bpy.ops.pose.select_all(action="SELECT")
bpy.ops.nla.bake(frame_start=FIRST, frame_end=LAST, only_selected=True, visual_keying=True,
                 clear_constraints=True, use_current_action=True, bake_types={"POSE"})
bpy.ops.object.mode_set(mode="OBJECT")
for target in targets.values():
    for pole in target.children:
        bpy.data.objects.remove(pole)
    bpy.data.objects.remove(target)

frames, reach, splay = [], 0, 0
for f in range(FIRST, LAST+1):
    scene.frame_set(f)
    for side in feet:
        reach = max(reach, (rig.pose.bones[side+"LowerLeg"].tail-ankle(side, f)).length)
        hip, knee = rig.pose.bones[side+"UpperLeg"].head, rig.pose.bones[side+"UpperLeg"].tail
        foot = rig.pose.bones[side+"LowerLeg"].tail
        k = (knee.z-hip.z)/(foot.z-hip.z)
        if knee.y > hip.y+(foot.y-hip.y)*k+.005:
            raise ValueError(f"{side} knee bends backwards at frame {f}")
        splay = max(splay, abs(knee.x-(hip.x+(foot.x-hip.x)*k)))
    frames.append({p.name:[list(p.head),list(p.tail)] for p in rig.pose.bones})
print("STEP ik_reach_error", reach, "knee_splay", splay)
if reach > .005:
    raise ValueError("Foot IK target out of reach; lower the hips or shorten the step")
if splay > .06:
    raise ValueError("Knee swings sideways; check the pole target")
scene.frame_set(FIRST)
(out/"motion.json").write_text(json.dumps(dict(fps=30,events=events,contacts=contacts,frames=frames)))
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Step.blend"))
bpy.ops.export_scene.fbx(filepath=str(out/"Step.fbx"),add_leaf_bones=False,
    bake_anim_use_all_actions=False,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,
    axis_forward="-Z",axis_up="Y")
