"""Original Beatsprint character. Blender 5.2; no external assets or add-ons.
Run: blender -b --python Tools/Art/build_bunnybot_original.py -- PROJECT_ROOT
Author references remain read-only. Model faces -Y in Blender, +Z in Unity.
"""
import bpy, math, os, sys, json
from mathutils import Vector
ROOT=os.path.abspath(sys.argv[sys.argv.index('--')+1])
SOURCE=os.path.join(ROOT,'ArtSource','BunnybotOriginal')
EXPORT=os.path.join(ROOT,'Assets','_Beatsprint','Art','BunnybotOriginal','Models')
REPORT=os.path.join(ROOT,'TestResults','Phase12')
for d in (SOURCE,EXPORT,REPORT): os.makedirs(d,exist_ok=True)
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
def material(name,color,metal=0,rough=.24,emit=0):
    m=bpy.data.materials.new(name);m.diffuse_color=(*color,1);m.use_nodes=True
    p=m.node_tree.nodes.get('Principled BSDF');p.inputs['Base Color'].default_value=(*color,1)
    p.inputs['Metallic'].default_value=metal;p.inputs['Roughness'].default_value=rough
    p.inputs['Coat Weight'].default_value=.4;p.inputs['Coat Roughness'].default_value=.15
    p.inputs['Emission Color'].default_value=(*color,1);p.inputs['Emission Strength'].default_value=emit
    return m
pearl=material('Original_Pearl',(0.91,.96,1),.18,.23)
blue=material('Original_Cobalt',(.012,.19,.62),.32,.2)
cyan=material('Original_Cyan',(.01,.66,.96),.18,.2,.25)
ink=material('Original_Face',(.007,.07,.20),.12,.25)
parts=[]
def finish(obj,name,mat,bone):
    obj.name=name;obj.data.materials.append(mat)
    for p in obj.data.polygons:p.use_smooth=True
    g=obj.vertex_groups.new(name=bone);g.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    if name.startswith('Eye '):
        eyes=obj.vertex_groups.new(name='FaceEyes');eyes.add(list(range(len(obj.data.vertices))),1,'REPLACE')
    parts.append(obj);return obj
def signed(v,p):return math.copysign(abs(v)**p,v)
def loft(name,center,rings,mat,bone,segments=32,power=.7):
    # Parametric rounded rectangular cross-sections. Rings are (z, halfwidth, depth).
    vs=[];fs=[]
    for z,w,d in rings:
        for i in range(segments):
            a=math.tau*i/segments
            vs.append((center[0]+w*signed(math.cos(a),power),center[1]+d*signed(math.sin(a),power),center[2]+z))
    for j in range(len(rings)-1):
        for i in range(segments):
            a=j*segments+i;b=j*segments+(i+1)%segments;fs.append((a,b,b+segments,a+segments))
    fs.extend([tuple(reversed(range(segments))),tuple((len(rings)-1)*segments+i for i in range(segments))])
    mesh=bpy.data.meshes.new(name);mesh.from_pydata(vs,[],fs);mesh.update()
    obj=bpy.data.objects.new(name,mesh);bpy.context.collection.objects.link(obj)
    finish(obj,name,mat,bone)
    if name.startswith(('Head shell','Ear shell','Ear inset')):
        bpy.context.view_layer.objects.active=obj;obj.select_set(True)
        modifier=obj.modifiers.new('Soft manufactured shell','SUBSURF');modifier.levels=1
        bpy.ops.object.modifier_apply(modifier=modifier.name);obj.select_set(False)
    return obj
def shell(name,c,size,mat,bone,power=.72):
    x,y,z=size
    return loft(name,c,[(-z/2,.4*x/2,.4*y/2),(-z*.45,.85*x/2,.85*y/2),(-z*.33,x/2,y/2),(z*.33,x/2,y/2),(z*.45,.85*x/2,.85*y/2),(z/2,.4*x/2,.4*y/2)],mat,bone,32,power)
def orb(name,c,scale,mat,bone):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24,ring_count=12,location=c)
    o=bpy.context.object;o.scale=scale;bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    # Bake position to mesh so every piece shares the armature origin.
    bpy.ops.object.transform_apply(location=True,rotation=False,scale=False)
    return finish(o,name,mat,bone)
# A designed silhouette: tapered waist, broad cheek/head shell, integrated ear sockets.
loft('Torso pearl shell',(0,0,0),[(.83,.115,.115),(.88,.14,.13),(1.02,.195,.145),(1.17,.205,.14),(1.25,.15,.115),(1.28,.10,.08)],pearl,'Torso')
shell('Pelvis',(0,0,.81),(.29,.24,.17),pearl,'Hips')
shell('Chest lens',(0,-.146,1.08),(.095,.025,.12),cyan,'Torso')
shell('Chest lens core',(0,-.165,1.08),(.032,.014,.06),pearl,'Torso')
orb('Neck bearing',(0,0,1.30),(.078,.08,.065),blue,'Neck')
shell('Head shell',(0,-.012,1.50),(.53,.32,.38),pearl,'Head',.53)
shell('Crown inset',(0,.145,1.50),(.24,.025,.22),blue,'Head')
# The friendly face is geometry, readable without bloom or texture dependencies.
for s in (-1,1):
    shell('Eye '+str(s),(s*.105,-.178,1.52),(.052,.024,.091),ink,'Head')
    shell('Eye cyan glint '+str(s),(s*.104-.009,-.194,1.542),(.011,.008,.020),cyan,'Head')
    for k in range(2):
        o=shell('Cheek '+str(s)+' '+str(k),(s*(.176+k*.031),-.171,1.46),(.012,.018,.044),cyan,'Head')
        # Mesh-space diagonal cheek lines.
        for v in o.data.vertices:
            dz=v.co.z-1.46;v.co.x+=s*dz*.4
mesh=bpy.data.meshes.new('Smile');mesh.from_pydata([(-.043,-.184,1.478),(.043,-.184,1.478),(0,-.196,1.432)],[],[(0,2,1)])
o=bpy.data.objects.new('Smile',mesh);bpy.context.collection.objects.link(o);finish(o,'Smile',blue,'Head')
for s,side in ((-1,'L'),(1,'R')):
    # Curved ear profile, softly bent outward at the tip; inset follows the shell.
    for inset,mat in ((False,pearl),(True,cyan)):
        z0=1.665 if not inset else 1.72
        rings=[]
        for z,w in ((0,.037),(.04,.058),(.17,.071),(.29,.074),(.38,.063),(.43,.039),(.45,.009)):
            rings.append((z0+z if not inset else z0+z*.78,w*(.58 if inset else 1),.018 if inset else .052))
        o=loft(('Ear inset ' if inset else 'Ear shell ')+side,(s*.15,-.055 if inset else 0,0),rings,mat,'Ear_'+side,32,.82)
        for v in o.data.vertices:v.co.x+=s*.15*max(0,v.co.z-1.75)
    orb('Shoulder '+side,(s*.24,0,1.19),(.072,.073,.072),blue,'UpperArm_'+side)
    shell('Upper arm '+side,(s*.285,0,1.08),(.105,.12,.23),pearl,'UpperArm_'+side)
    orb('Elbow '+side,(s*.30,0,.95),(.055,.057,.054),blue,'LowerArm_'+side)
    shell('Forearm '+side,(s*.315,-.007,.85),(.12,.13,.21),pearl,'LowerArm_'+side)
    shell('Wrist cuff '+side,(s*.32,-.01,.75),(.13,.14,.045),cyan,'Hand_'+side)
    shell('Palm '+side,(s*.32,-.02,.69),(.13,.105,.115),pearl,'Hand_'+side)
    for f in range(3):orb('Rounded finger '+side+str(f),(s*.32+(f-1)*.032,-.025,.634),(.019,.044,.039),pearl,'Hand_'+side)
    orb('Thumb '+side,(s*.247,-.035,.69),(.026,.041,.042),pearl,'Hand_'+side)
    orb('Hip '+side,(s*.092,0,.75),(.065,.068,.07),blue,'Thigh_'+side)
    shell('Thigh '+side,(s*.10,0,.61),(.126,.15,.27),pearl,'Thigh_'+side)
    orb('Knee '+side,(s*.105,-.007,.45),(.058,.065,.057),blue,'Shin_'+side)
    shell('Shin '+side,(s*.107,0,.30),(.13,.145,.28),pearl,'Shin_'+side)
    shell('Ankle '+side,(s*.107,0,.16),(.11,.12,.07),cyan,'Foot_'+side)
    shell('Foot '+side,(s*.108,-.065,.09),(.19,.31,.16),pearl,'Foot_'+side)
    shell('Sole '+side,(s*.108,-.065,.034),(.194,.314,.045),blue,'Foot_'+side)
    # Rounded bow lobes modelled as tapered superelliptic shells.
    o=shell('Bow lobe '+side,(s*.082,-.135,1.295),(.15,.08,.10),blue,'Torso')
    for v in o.data.vertices:v.co.z+=s*(v.co.x-s*.082)*.25
orb('Bow knot',(0,-.18,1.292),(.037,.035,.039),cyan,'Torso')
# Actual armature, with stable names shared by all future material variants.
arm_data=bpy.data.armatures.new('BunnybotOriginalSkeleton');arm=bpy.data.objects.new('BunnybotOriginal',arm_data)
bpy.context.collection.objects.link(arm);bpy.context.view_layer.objects.active=arm;arm.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
def bone(name,head,tail,parent=None):
    b=arm_data.edit_bones.new(name);b.head=head;b.tail=tail
    if parent:b.parent=arm_data.edit_bones[parent]
bone('Root',(0,0,0),(0,0,.2));bone('Hips',(0,0,.77),(0,0,.89),'Root')
bone('Torso',(0,0,.89),(0,0,1.25),'Hips');bone('Neck',(0,0,1.25),(0,0,1.34),'Torso');bone('Head',(0,0,1.34),(0,0,1.66),'Neck')
for s,side in ((-1,'L'),(1,'R')):
    bone('Ear_'+side,(s*.15,0,1.66),(s*.20,0,2.11),'Head')
    bone('UpperArm_'+side,(s*.23,0,1.20),(s*.30,0,.95),'Torso')
    bone('LowerArm_'+side,(s*.30,0,.95),(s*.32,0,.75),'UpperArm_'+side)
    bone('Hand_'+side,(s*.32,0,.75),(s*.32,0,.63),'LowerArm_'+side)
    bone('Thigh_'+side,(s*.095,0,.77),(s*.105,0,.45),'Hips')
    bone('Shin_'+side,(s*.105,0,.45),(s*.107,0,.16),'Thigh_'+side)
    bone('Foot_'+side,(s*.107,0,.16),(s*.107,-.17,.08),'Shin_'+side)
bpy.ops.object.mode_set(mode='OBJECT');bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0];bpy.ops.object.join();body=bpy.context.object;body.name='BunnybotOriginal_Surface'
mod=body.modifiers.new('Robot articulated skin','ARMATURE');mod.object=arm;body.parent=arm
body.shape_key_add(name='Basis');blink=body.shape_key_add(name='Blink');blink.value=0
eye_group=body.vertex_groups.get('FaceEyes')
for v in body.data.vertices:
    if eye_group and any(g.group==eye_group.index for g in v.groups):blink.data[v.index].co.z=1.52+(v.co.z-1.52)*.08
bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.015);bpy.ops.object.mode_set(mode='OBJECT')
# Independent clips; robot shells use rigid weights intentionally (no rubber elbows).
scene=bpy.context.scene;scene.render.fps=30;arm.animation_data_create()
def pose(fr,values,root_z=0):
    scene.frame_set(fr)
    for p in arm.pose.bones:
        p.rotation_mode='XYZ';p.rotation_euler=tuple(math.radians(v) for v in values.get(p.name,(0,0,0)))
        p.location=(0,0,root_z if p.name=='Root' else 0)
        p.keyframe_insert('rotation_euler',frame=fr);p.keyframe_insert('location',frame=fr)
def action(name,frames):
    a=bpy.data.actions.new(name);a.use_fake_user=True;arm.animation_data.action=a
    for fr,v,z in frames:pose(fr,v,z)
    return a
for name,angle,n in (('Idle',0,60),('Walk',24,30),('Sprint',42,22)):
    frames=[]
    for f in range(0,n+1,2):
        t=math.tau*f/n;s=math.sin(t);v={'Head':(math.sin(t)*1.5,0,0),'Ear_L':(math.sin(t)*3,0,-2),'Ear_R':(math.sin(t+.7)*3,0,2)}
        if angle:
            v.update({'Thigh_L':(s*angle,0,0),'Thigh_R':(-s*angle,0,0),'Shin_L':(-max(0,-s)*angle*.85,0,0),'Shin_R':(-max(0,s)*angle*.85,0,0),'UpperArm_L':(-s*angle*.8,0,-5),'UpperArm_R':(s*angle*.8,0,5),'LowerArm_L':(-25 if name=='Sprint' else -10,0,0),'LowerArm_R':(-25 if name=='Sprint' else -10,0,0),'Torso':(6 if name=='Sprint' else 2,0,0)})
        frames.append((f+1,v,.012*math.sin(t*2) if angle else .006*math.sin(t)))
    action(name,frames)
poses={
 'Jump':{'UpperArm_L':(-35,0,-12),'UpperArm_R':(-35,0,12),'Thigh_L':(-25,0,0),'Shin_R':(-35,0,0)},
 'Air':{'UpperArm_L':(-20,0,-20),'UpperArm_R':(-20,0,20),'Thigh_L':(-12,0,0),'Thigh_R':(12,0,0),'Shin_L':(-25,0,0),'Shin_R':(-20,0,0)},
 'Land':{'Thigh_L':(-25,0,0),'Thigh_R':(-25,0,0),'Shin_L':(-45,0,0),'Shin_R':(-45,0,0),'Torso':(10,0,0)},
 'Slide':{'Thigh_L':(-65,0,-8),'Thigh_R':(-65,0,8),'Shin_L':(65,0,0),'Shin_R':(65,0,0),'Torso':(-15,0,0),'UpperArm_L':(20,0,-8),'UpperArm_R':(20,0,8)},
 'WallRunLeft':{'UpperArm_L':(0,0,-55),'UpperArm_R':(-25,0,18),'Thigh_L':(-20,0,0),'Shin_R':(-55,0,0),'Torso':(0,0,-10)},
 'WallRunRight':{'UpperArm_R':(0,0,55),'UpperArm_L':(-25,0,-18),'Thigh_R':(-20,0,0),'Shin_L':(-55,0,0),'Torso':(0,0,10)},
 'WallJump':{'UpperArm_L':(-30,0,-45),'UpperArm_R':(-30,0,45),'Thigh_L':(-35,0,-15),'Shin_R':(-45,0,0)},
 'Zipline':{'UpperArm_L':(-160,0,-45),'UpperArm_R':(-160,0,45),'LowerArm_L':(45,0,0),'LowerArm_R':(45,0,0),'Thigh_L':(15,0,0),'Shin_L':(-35,0,0),'Shin_R':(-35,0,0)},
 'Climb':{'UpperArm_L':(-145,0,-15),'UpperArm_R':(-145,0,15),'Thigh_L':(-60,0,0),'Shin_L':(-60,0,0)},
 'Victory':{'UpperArm_L':(0,0,-130),'UpperArm_R':(0,0,130),'Head':(0,0,7),'Ear_L':(0,0,-10),'Ear_R':(0,0,10)},
 'Defeat':{'Torso':(18,0,0),'Head':(18,0,0),'Ear_L':(15,0,14),'Ear_R':(15,0,-14),'UpperArm_L':(12,0,0),'UpperArm_R':(12,0,0)}}
for name,v in poses.items():
    offset=-.195 if name=='Slide' else 0
    action(name,[(1,v,offset),(16,v,offset),(31,v,offset)])
arm.animation_data.action=bpy.data.actions['Idle'];scene.frame_set(1)
# Clean source file contains model, skeleton, clips and a studio for reproducible review.
scene.world.color=(.18,.22,.28);scene.render.engine='CYCLES';scene.cycles.samples=32
def track(o,p):o.rotation_euler=(Vector(p)-o.location).to_track_quat('-Z','Y').to_euler()
for name,loc,energy,size in [('Key',(-3,-4,5),500,4),('Fill',(3,-2,3),350,3),('Rim',(0,3,4),600,3)]:
    d=bpy.data.lights.new(name,'AREA');d.energy=energy;d.shape='DISK';d.size=size;o=bpy.data.objects.new(name,d);bpy.context.collection.objects.link(o);o.location=loc;track(o,(0,0,1))
d=bpy.data.cameras.new('Review camera');cam=bpy.data.objects.new('Review camera',d);bpy.context.collection.objects.link(cam);scene.camera=cam;d.type='ORTHO';d.ortho_scale=2.55
scene.render.resolution_x=760;scene.render.resolution_y=900;scene.render.resolution_percentage=100
scene.render.image_settings.file_format='PNG';scene.render.film_transparent=False
cam.location=(3,-5,2);track(cam,(0,0,1.08))
scene.view_settings.view_transform='AgX'
bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);body.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SOURCE,'BunnybotOriginal.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(EXPORT,'BunnybotOriginal.fbx'),use_selection=True,object_types={'ARMATURE','MESH'},apply_unit_scale=True,axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0,path_mode='AUTO')
body.data.calc_loop_triangles()
with open(os.path.join(REPORT,'BlenderModelReport.json'),'w') as f:json.dump(dict(vertices=len(body.data.vertices),triangles=len(body.data.loop_triangles),bones=len(arm.data.bones),materials=len(body.data.materials),actions=[a.name for a in bpy.data.actions],blendshapes=['Blink'],unweighted=sum(not v.groups for v in body.data.vertices),dimensions=list(body.dimensions),rig='Generic; rigid mechanical shell weights; no root motion'),f,indent=2)
for name,loc in [('Front',(0,-5,1.12)),('Side',(5,0,1.12)),('ThreeQuarter',(3,-5,2.0))]:
    cam.location=loc;track(cam,(0,0,1.08));scene.render.filepath=os.path.join(REPORT,'Bunnybot_'+name+'.png');bpy.ops.render.render(write_still=True)
