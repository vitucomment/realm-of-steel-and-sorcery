"""Original rigid mannequin for a Generic FBX round-trip, Blender background only."""
import bpy
import math
from pathlib import Path

assert bpy.app.background
out = Path.cwd() / ".animation-lab"
out.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 30
scene.frame_end = 49


def segment(name, parent, pos, size, offset, color):
    bpy.ops.mesh.primitive_cube_add(size=1)
    obj = bpy.context.object
    obj.name = name
    for vertex in obj.data.vertices:
        for i in range(3):
            vertex.co[i] = vertex.co[i] * size[i] + offset[i]
    obj.parent = parent
    obj.location = pos
    obj.color = (*color, 1)
    return obj


steel = (.19, .34, .48)
gold = (.94, .49, .12)
body = segment("Chest", None, (0,0,.92), (.44,.26,.55), (0,0,.275), steel)
segment("Head", body, (0,0,.58), (.22,.24,.26), (0,0,.13), gold)
for s in (-1,1):
    leg = segment("Leg", None, (s*.14,0,.92), (.17,.19,.84), (0,0,-.42), steel)
    segment("Foot", leg, (0,-.07,-.88), (.19,.32,.08), (0,0,0), gold)
    arm = segment("Upper", body, (s*.30,0,.48), (.13,.14,.33), (0,0,-.165), steel)
    fore = segment("Lower", arm, (0,0,-.33), (.11,.12,.32), (0,0,-.16), gold)
    if s < 0:
        fore.rotation_euler.x = -.51
blade = segment("Blade", fore, (0,0,-.32), (.055,.035,1.04), (0,0,.41), (.7,.85,1))
segment("Guard", blade, (0,0,.12), (.30,.065,.045), (0,0,0), gold)
# Frame, torso yaw, shoulder, elbow, wrist. Forward is -Y.
poses = [(1,-10,-24,-56,164),(16,24,-108,-69,210),(20,26,-114,-63,217),
         (26,-16,-80,-25,195),(31,-29,-51,-25,128),(38,-18,-43,-35,135),(49,-10,-24,-56,164)]
for a,b in zip(poses, poses[1:]):
    for f in range(a[0],b[0]+1):
        u = (f-a[0])/(b[0]-a[0])
        # Preserve velocity through the strike contact.
        v = u if 20 <= a[0] < 31 else u*u*(3-2*u)
        for i,obj in enumerate((body,arm,fore,blade),1):
            obj.rotation_euler[2 if i==1 else 0] = math.radians(a[i]+(b[i]-a[i])*v)
            obj.keyframe_insert(data_path="rotation_euler",frame=f)
for f,name in [(1,"Guard"),(20,"Windup"),(26,"Contact"),(31,"Follow through"),(49,"Return")]:
    scene.timeline_markers.new(name,frame=f)
scene.frame_set(1)
bpy.ops.wm.save_as_mainfile(filepath=str(out/"Strike.blend"))
bpy.ops.export_scene.fbx(filepath=str(out/"Strike.fbx"), bake_anim_use_all_actions=False,
    bake_anim_use_nla_strips=False, bake_anim_simplify_factor=0, axis_forward="-Z", axis_up="Y")

