"""Original two-handed greatsword combo with the approved step-in footwork.

The weapon is authored (grip point + blade direction); both arms reach it by IK
and both hands copy its orientation, then everything is baked to bone rotations.
Run with Blender in background from the project root (see Test-Step.ps1 -Clip TwoHand).
Blender faces -Y; knob vectors below are (right, forward, up) and converted.
"""
import bpy
import json
from math import pi, radians, sin
from mathutils import Matrix, Vector
from pathlib import Path

assert bpy.app.background
out = Path.cwd() / ".animation-lab" / "twohand"
out.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 30
FIRST, LAST = 1, 73
scene.frame_start, scene.frame_end = FIRST, LAST

# --- Tuning knobs (metres, frames at 30 fps) ---------------------------------
BLADE = 1.15          # sword bone length, grip to tip
GRIP_GAP = .19        # hand centres apart: leading under the guard, trailing near the pommel
WRIST_OFFSET = .055   # wrist to handle axis (half a hand)
ELBOW_POLE_ANGLE = {"Right": 180, "Left": 0}  # mirrored arms; validated by the elbow check
# Torso: frame, chest yaw, forward lean.
torso = [(1,-8,0),(8,16,.25),(13,-20,.6),(18,-28,.7),(26,-6,.3),(39,24,.1),(44,28,.2),
         (51,-22,1.2),(56,-36,1.1),(63,-14,.5),(73,-8,0)]
# Weapon: frame, leading-hand grip relative to the travelling hips, blade direction.
guard = ((.02,.34,1.12), (-.1,.7,.7))
blade = [(1,*guard),
         (8,(.16,.12,1.5),(.35,-.45,.8)),      # light: blade cocked over the right shoulder
         (13,(-.02,.44,1.18),(-.45,.85,-.05)),  # light contact, diagonal cut
         (18,(-.12,.3,.98),(-.55,.35,-.75)),    # follow-through low left
         (26,*guard),
         (39,(.26,.08,1.22),(.75,-.55,.3)),     # heavy: wound back to the right
         (44,(.3,.02,1.25),(.7,-.7,.2)),
         (51,(0,.44,1.2),(-.25,.95,.05)),       # heavy contact, flat sweep
         (56,(-.28,.28,1.15),(-.9,-.2,0)),      # carried through to the left
         (63,(-.1,.3,1.12),(-.4,.6,.5)),
         (73,*guard)]
# Hips travel and ankle keys: same approved footwork as step.py.
hips = [(1,0,-.06),(8,-.03,-.07),(13,.15,-.09),(26,.30,-.06),(44,.26,-.07),
        (51,.52,-.11),(56,.54,-.11),(68,.60,-.065),(73,.60,-.06)]
feet = {"Right": (.14, [(1,.12),(6,.12),(12,.42),(44,.42),(50,.72),(73,.72)]),
        "Left": (-.15, [(1,-.12),(18,-.12),(26,.18),(58,.18),(68,.48),(73,.48)])}
ANKLE_Z, STEP_LIFT, KNEE_POLE_ANGLE = .095, .07, -90
CHEST = (0, 0, 1.40)  # point the wrists sit toward, relative to the hips travel
events = {"Light": 13, "Heavy": 51}
# ------------------------------------------------------------------------------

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
    # Elbow pre-bent 3 cm back: the IK solver cannot pick a bend for a dead-straight chain.
    bone(side+"UpperArm",side+"Shoulder",(.22*s,0,1.45),(.52*s,.03,1.45),.067)
    bone(side+"LowerArm",side+"UpperArm",(.52*s,.03,1.45),(.79*s,0,1.45),.052)
    bone(side+"Hand",side+"LowerArm",(.79*s,0,1.45),(.9*s,0,1.45),.051)
bone("Sword","RightHand",(.845,0,1.45),(.845,0,1.45+BLADE),.026)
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

for name, frame in events.items():
    scene.timeline_markers.new(name, frame=frame)


def bl(v):
    return Vector((v[0], -v[1], v[2]))


def smooth(t):
    return t*t*(3-2*t)


def track(keys, f):
    a, b = next((a, b) for a, b in zip(keys, keys[1:]) if a[0] <= f <= b[0])
    return a, b, (f-a[0])/(b[0]-a[0])


def strike_ease(a, b, t):
    if b[0] in events.values():
        return t*t          # accelerate into contact
    if a[0] in events.values():
        return t*(2-t)      # decelerate out of it
    return smooth(t)


def ankle(side, f):
    x, keys = feet[side]
    a, b, t = track(keys, f)
    forward = a[1]+(b[1]-a[1])*smooth(t)
    lift = STEP_LIFT*sin(pi*t) if a[1] != b[1] else 0
    return Vector((x, -forward, ANKLE_Z+lift))


def hips_offset(f):
    a, b, t = track(hips, f)
    u = smooth(t)
    return Vector((0, -(a[1]+(b[1]-a[1])*u), a[2]+(b[2]-a[2])*u))


def weapon(f):
    """Leading grip point (world) and unit blade direction at frame f."""
    a, b, t = track(blade, f)
    u = strike_ease(a, b, t)
    travel = hips_offset(f)
    travel.z = 0
    grip = bl(a[1]).lerp(bl(b[1]), u)+travel
    direction = bl(a[2]).normalized().lerp(bl(b[2]).normalized(), u).normalized()
    return grip, direction


def grip_frame(f):
    """Grip, blade dir h and finger dir n (from the wrists through the handle)."""
    grip, h = weapon(f)
    travel = hips_offset(f)
    travel.z = 0
    toward = grip-(Vector(CHEST)+travel)
    n = (toward-toward.dot(h)*h).normalized()
    return grip, h, n


contacts = {side+"Foot": [[a[0], b[0]] for a, b in zip(keys, keys[1:]) if a[1] == b[1]]
            for side, (_, keys) in feet.items()}

targets, constraints = {}, []
for side in feet:  # legs: IK with knee pole, foot held flat
    target = bpy.data.objects.new(side+"FootTarget", None)
    scene.collection.objects.link(target)
    target.rotation_mode = "QUATERNION"
    target.rotation_quaternion = rig.data.bones[side+"Foot"].matrix_local.to_quaternion()
    pole = bpy.data.objects.new(side+"KneePole", None)
    scene.collection.objects.link(pole)
    pole.parent = target
    pole.location = target.rotation_quaternion.to_matrix().inverted() @ Vector((0, -.5, .45))
    ik = rig.pose.bones[side+"LowerLeg"].constraints.new("IK")
    ik.target, ik.chain_count = target, 2
    ik.pole_target, ik.pole_angle = pole, radians(KNEE_POLE_ANGLE)
    rig.pose.bones[side+"Foot"].constraints.new("COPY_ROTATION").target = target
    targets[side+"Foot"] = target
for side, s in [("Right", 1), ("Left", -1)]:  # arms: IK to the handle, hands copy the weapon
    target = bpy.data.objects.new(side+"WristTarget", None)
    scene.collection.objects.link(target)
    target.rotation_mode = "QUATERNION"
    pole = bpy.data.objects.new(side+"ElbowPole", None)
    scene.collection.objects.link(pole)
    ik = rig.pose.bones[side+"LowerArm"].constraints.new("IK")
    ik.target, ik.chain_count = target, 2
    ik.pole_target, ik.pole_angle = pole, radians(ELBOW_POLE_ANGLE[side])
    rig.pose.bones[side+"Hand"].constraints.new("COPY_ROTATION").target = target
    targets[side+"Wrist"] = target
    targets[side+"Elbow"] = pole


def hand_rotation(side, h, n):
    """World rotation for a hand whose fingers point along n with the blade along h."""
    rest = rig.data.bones[side+"Hand"].matrix_local.to_3x3()
    if side == "Right":  # rest fingers +X, rest blade +Z
        q = Matrix((n, h.cross(n), h)).transposed()
    else:                # left rest fingers point -X
        q = Matrix((-n, -h.cross(n), h)).transposed()
    return (q @ rest).to_quaternion()


def wrist(side, f):
    grip, h, n = grip_frame(f)
    point = grip if side == "Right" else grip-h*GRIP_GAP
    return point-n*WRIST_OFFSET


def rot(axis, degrees):
    return Matrix.Rotation(radians(degrees), 3, axis)


def turn(name, rotation):
    p = rig.pose.bones[name]
    basis = p.bone.matrix_local.to_3x3()
    p.rotation_quaternion = (basis.inverted() @ rotation @ basis).to_quaternion()
    p.keyframe_insert("rotation_quaternion", frame=f)


for f in range(FIRST, LAST+1):
    a, b, t = track(torso, f)
    u = strike_ease(a, b, t)
    yaw, lean = [x+(y-x)*u for x, y in zip(a[1:], b[1:])]
    turn("Spine", rot("Z", yaw*.4) @ rot("X", lean*10))
    turn("Chest", rot("Z", yaw*.6))
    turn("Neck", rot("Z", -yaw*.8) @ rot("X", -lean*7))
    p = rig.pose.bones["Hips"]
    p.location = p.bone.matrix_local.to_3x3().inverted() @ hips_offset(f)
    p.keyframe_insert("location", frame=f)
    for side in feet:
        targets[side+"Foot"].location = ankle(side, f)
        targets[side+"Foot"].keyframe_insert("location", frame=f)
    grip, h, n = grip_frame(f)
    travel = hips_offset(f)
    travel.z = 0
    for side, s in [("Right", 1), ("Left", -1)]:
        target = targets[side+"Wrist"]
        target.location = wrist(side, f)
        target.rotation_quaternion = hand_rotation(side, h, n)
        target.keyframe_insert("location", frame=f)
        target.keyframe_insert("rotation_quaternion", frame=f)
        targets[side+"Elbow"].location = travel+Vector((.55*s, .35, .75))
        targets[side+"Elbow"].keyframe_insert("location", frame=f)

bpy.ops.object.select_all(action="DESELECT")
rig.select_set(True)
bpy.context.view_layer.objects.active = rig
bpy.ops.object.mode_set(mode="POSE")
bpy.ops.pose.select_all(action="SELECT")
bpy.ops.nla.bake(frame_start=FIRST, frame_end=LAST, only_selected=True, visual_keying=True,
                 clear_constraints=True, use_current_action=True, bake_types={"POSE"})
bpy.ops.object.mode_set(mode="OBJECT")
for obj in [o for o in scene.objects if o.type == "EMPTY"]:
    bpy.data.objects.remove(obj)

frames, reach, splay, elbow_low, blade_err, worst = [], 0, 0, 1, 0, (0, "", 0)
for f in range(FIRST, LAST+1):
    scene.frame_set(f)
    P = rig.pose.bones
    for side in feet:
        reach = max(reach, (P[side+"LowerLeg"].tail-ankle(side, f)).length)
        hip, knee, foot = P[side+"UpperLeg"].head, P[side+"UpperLeg"].tail, P[side+"LowerLeg"].tail
        k = (knee.z-hip.z)/(foot.z-hip.z)
        if knee.y > hip.y+(foot.y-hip.y)*k+.005:
            raise ValueError(f"{side} knee bends backwards at frame {f}")
        splay = max(splay, abs(knee.x-(hip.x+(foot.x-hip.x)*k)))
        arm_err = (P[side+"LowerArm"].tail-wrist(side, f)).length
        if arm_err > worst[0]:
            worst = (arm_err, side, f)
        reach = max(reach, arm_err)
        shoulder, elbow, hand = P[side+"UpperArm"].head, P[side+"UpperArm"].tail, P[side+"LowerArm"].tail
        mid = shoulder.lerp(hand, (elbow-shoulder).dot(hand-shoulder)/(hand-shoulder).length_squared)
        elbow_low = min(elbow_low, mid.z-elbow.z)  # > 0: elbow hangs below the shoulder-wrist line
    _, h, _ = grip_frame(f)
    blade_err = max(blade_err, ((P["Sword"].tail-P["Sword"].head).normalized()-h).length)
    frames.append({p.name: [list(p.head), list(p.tail)] for p in P})
print("TWOHAND ik_reach_error", reach, "knee_splay", splay, "elbow_drop_min", elbow_low, "blade_dir_error", blade_err, "worst_arm", worst)
if reach > .005:
    raise ValueError("IK target out of reach; move the grip closer or shorten the step")
if splay > .06:
    raise ValueError("Knee swings sideways; check the knee pole")
if elbow_low < -.02:
    raise ValueError("An elbow flips above the shoulder-wrist line; check ELBOW_POLE_ANGLE")
if blade_err > .02:
    raise ValueError("Sword does not follow the authored blade direction")
scene.frame_set(FIRST)
grip = dict(gap=GRIP_GAP, offset=WRIST_OFFSET, blade=BLADE)
(out/"motion.json").write_text(json.dumps(dict(fps=30, events=events, contacts=contacts, grip=grip, frames=frames)))
bpy.ops.wm.save_as_mainfile(filepath=str(out/"TwoHand.blend"))
bpy.ops.export_scene.fbx(filepath=str(out/"TwoHand.fbx"), add_leaf_bones=False,
    bake_anim_use_all_actions=False, bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0,
    axis_forward="-Z", axis_up="Y")
