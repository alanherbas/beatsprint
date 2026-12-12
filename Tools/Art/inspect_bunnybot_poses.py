import bpy, math, os, sys, json
from mathutils import Vector
root=os.path.abspath(sys.argv[sys.argv.index('--')+1]);bpy.ops.wm.open_mainfile(filepath=os.path.join(root,'ArtSource','BunnybotOriginal','BunnybotOriginal.blend'))
arm=bpy.data.objects['BunnybotOriginal'];arm.animation_data_clear()
for p in arm.pose.bones:p.rotation_euler=(0,0,0);p.location=(0,0,0)
result={}
for side,s in [('L',-1),('R',1)]:
    upper=arm.pose.bones['UpperArm_'+side];lower=arm.pose.bones['LowerArm_'+side];hand=arm.pose.bones['Hand_'+side]
    target=Vector((s*.22,-.28,1.57));best=None
    for x in (-180,-170,-160,-150,-140,-130):
        for z in (0,s*15,s*30,s*45):
            for bend in (-90,-45,0,45,90):
                upper.rotation_euler=tuple(math.radians(a) for a in (x,0,z));lower.rotation_euler=(math.radians(bend),0,0);bpy.context.view_layer.update()
                elbow=lower.head;position=hand.head;score=(position-target).length
                if abs(elbow.x)<.29 and elbow.y>-.22 and elbow.z>1.30:score+=1
                if best is None or score<best['error']:best=dict(upper=[x,0,z],lower=[bend,0,0],hand=list(position),elbow=list(elbow),error=score)
    result[side]=best
print('POSE_SEARCH '+json.dumps(result));print('SHAPE_VALUES '+str([(k.name,k.value) for k in bpy.data.objects['BunnybotOriginal_Surface'].data.shape_keys.key_blocks]))
with open(os.path.join(root,'TestResults','Phase12','PoseSearch.json'),'w') as f:json.dump(result,f,indent=2)
