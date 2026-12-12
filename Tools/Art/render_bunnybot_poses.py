"""Read-only review renders of generated source clips; not the author's model."""
import bpy, os, sys
from mathutils import Vector
root=os.path.abspath(sys.argv[sys.argv.index('--')+1])
bpy.ops.wm.open_mainfile(filepath=os.path.join(root,'ArtSource','BunnybotOriginal','BunnybotOriginal.blend'))
arm=bpy.data.objects['BunnybotOriginal'];scene=bpy.context.scene;camera=scene.camera
camera.location=(2.7,-5,1.8);camera.rotation_euler=(Vector((0,0,1.05))-camera.location).to_track_quat('-Z','Y').to_euler();camera.data.ortho_scale=2.65
for name in ('Walk','Slide','WallRunLeft','Zipline','Victory'):
    arm.animation_data.action=bpy.data.actions[name];scene.frame_set(8)
    scene.render.filepath=os.path.join(root,'TestResults','Phase12','Pose_'+name+'.png')
    bpy.ops.render.render(write_still=True)
