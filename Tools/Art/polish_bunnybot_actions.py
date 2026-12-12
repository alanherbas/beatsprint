"""Edit only crouch/slide actions on the approved Bunnybot. No geometry generation."""
import bpy,os,sys,math,json,hashlib,struct
from mathutils import Vector,Matrix
root=os.path.abspath(sys.argv[sys.argv.index('--')+1]);source=os.path.join(root,'ArtSource/BunnybotOriginal/Reconstruction/BunnybotOriginal_Faithful.blend');bpy.ops.wm.open_mainfile(filepath=source)
arm=bpy.data.objects['BunnybotOriginal'];data=arm.data;body=bpy.data.objects['BunnybotOriginal_Surface'];scene=bpy.context.scene
code=open(os.path.join(root,'Tools/Art/rebuild_bunnybot_faithful.py'),encoding='utf8').read();exec(code[code.index('def aim('):code.index('def key(')])
def grounded_leg(side,target):
 upper=arm.pose.bones['Thigh_'+side];lower=arm.pose.bones['Shin_'+side];a=upper.head.copy();target=Vector(target);axis=target-a;distance=min(axis.length,upper.length+lower.length-.001);axis.normalize();l1,l2=upper.length,lower.length;along=(l1*l1-l2*l2+distance*distance)/(2*distance);height=math.sqrt(max(0,l1*l1-along*along));pole=Vector((0,-1,2));pole=(pole-axis*pole.dot(axis)).normalized();knee=a+axis*along+pole*height;aim(upper.name,knee-a);aim(lower.name,target-lower.head)
mesh_hash=lambda:hashlib.sha256(b''.join(struct.pack('<fff',*v.co) for v in body.data.vertices)).hexdigest()
before=mesh_hash();report={}
for name in ('Crouch','Slide'):
 old=bpy.data.actions.get(name)
 if old: bpy.data.actions.remove(old)
 action=bpy.data.actions.new(name);action.use_fake_user=True;arm.animation_data.action=action
 for frame in range(1,50,4):
  scene.frame_set(frame)
  for pb in arm.pose.bones:pb.rotation_mode='XYZ';pb.rotation_euler=(0,0,0);pb.location=(0,0,0)
  def rot(n,x):arm.pose.bones[n].rotation_euler.x=math.radians(x)
  arm.pose.bones['Root'].location.y=-.60 if name=='Crouch' else -.64;pitch=43 if name=='Crouch' else -35;rot('Torso',pitch);rot('Head',-pitch)
  for side in ('L','R'):rot('Ear_'+side,-87);rot('EarTip_'+side,5)
  bpy.context.view_layer.update()
  for side,s in (('L',-1),('R',1)):
   grounded_leg(side,(s*.14,-.08 if name=='Crouch' else (-.35 if s<0 else -.19),.155));foot=arm.pose.bones['Foot_'+side];foot.matrix=Matrix.Translation(foot.head)@data.bones[foot.name].matrix_local.to_quaternion().to_matrix().to_4x4();bpy.context.view_layer.update()
   arm_target(side,(s*.33,-.27,.38) if name=='Crouch' else (s*.34,-.03,.27))
  for pb in arm.pose.bones:pb.keyframe_insert('rotation_euler',frame=frame);pb.keyframe_insert('location',frame=frame)
 scene.frame_set(1);bpy.context.view_layer.update();evaluated=body.evaluated_get(bpy.context.evaluated_depsgraph_get());mesh=evaluated.to_mesh();feet=[v.index for v in body.data.vertices if any(body.vertex_groups[g.group].name.startswith('Foot_') and g.weight>.5 for g in v.groups)];low=min(mesh.vertices[i].co.z for i in feet);height=max(v.co.z for v in mesh.vertices);report[name]={'foot_min_z_m':low,'height_m':height};evaluated.to_mesh_clear();assert abs(low)<.04,(name,low)
assert mesh_hash()==before
arm.animation_data.action=bpy.data.actions['Idle'];scene.frame_set(1);bpy.ops.wm.save_as_mainfile(filepath=source)
bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);body.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.export_scene.fbx(filepath=os.path.join(root,'Assets/_Beatsprint/Art/BunnybotOriginal/Models/BunnybotOriginal.fbx'),use_selection=True,object_types={'MESH','ARMATURE'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0)
report['mesh_sha256_unchanged']=before;out=os.path.join(root,'TestResults/FinalPolish');os.makedirs(out,exist_ok=True)
with open(os.path.join(out,'PoseSupport.json'),'w') as f:json.dump(report,f,indent=2)
scene.render.resolution_x=760;scene.render.resolution_y=850;scene.cycles.samples=24
for name in ('Crouch','Slide'):
 arm.animation_data.action=bpy.data.actions[name];scene.frame_set(1);scene.render.filepath=os.path.join(out,name+'.png');bpy.ops.render.render(write_still=True)
