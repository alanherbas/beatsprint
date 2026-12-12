"""Bunnybot Original reconstruction from the author's frontal specification.
Blender 5.2. Uses the earlier utility functions, not the earlier mesh or poses.
No changes to the author's references or Untitled.blend.
"""
import bpy, math, os, sys, json
from mathutils import Vector, Matrix
ROOT=os.path.abspath(sys.argv[sys.argv.index('--')+1])
utility=open(os.path.join(ROOT,'Tools','Art','build_bunnybot_original.py'),encoding='utf8').read().split('# A designed silhouette:')[0]
exec(compile(utility,'bunnybot_geometry_utilities','exec'))
SOURCE=os.path.join(ROOT,'ArtSource','BunnybotOriginal','Reconstruction')
REPORT=os.path.join(ROOT,'TestResults','Phase12Reconstruction')
for path in (SOURCE,REPORT):os.makedirs(path,exist_ok=True)
parts=[]
# Premium pearl with blue depth towards the ends, authored as vertex colour.
p=pearl.node_tree.nodes.get('Principled BSDF');p.inputs['Roughness'].default_value=.095;p.inputs['Metallic'].default_value=.08;p.inputs['Coat Weight'].default_value=1;p.inputs['Coat Roughness'].default_value=.035
attribute=pearl.node_tree.nodes.new('ShaderNodeVertexColor');attribute.layer_name='PearlDepth'
mix=pearl.node_tree.nodes.new('ShaderNodeMixRGB');mix.inputs[1].default_value=(.94,.98,1,1);mix.inputs[2].default_value=(.008,.20,.95,1)
pearl.node_tree.links.new(attribute.outputs['Color'],mix.inputs[0])
fresnel=pearl.node_tree.nodes.new('ShaderNodeFresnel');fresnel.inputs['IOR'].default_value=1.46
rim=pearl.node_tree.nodes.new('ShaderNodeMixRGB');rim.inputs[2].default_value=(.012,.35,.95,1)
pearl.node_tree.links.new(fresnel.outputs[0],rim.inputs[0]);pearl.node_tree.links.new(mix.outputs[0],rim.inputs[1]);pearl.node_tree.links.new(rim.outputs[0],p.inputs['Base Color'])
for mat,col,rough,metal in ((blue,(.012,.14,.67,1),.10,.28),(cyan,(.005,.50,.95,1),.085,.15),(ink,(.008,.06,.48,1),.105,.20)):
    node=mat.node_tree.nodes.get('Principled BSDF');node.inputs['Base Color'].default_value=col;node.inputs['Roughness'].default_value=rough;node.inputs['Metallic'].default_value=metal;node.inputs['Coat Weight'].default_value=1;node.inputs['Coat Roughness'].default_value=.035;mat.diffuse_color=col
cyan.node_tree.nodes.get('Principled BSDF').inputs['Emission Strength'].default_value=.045

def smooth_shell(name,c,size,mat,bone,power=.94):
    x,y,z=size;rings=[]
    for j in range(19):
        a=-math.pi/2+math.pi*j/18
        radius=max(.015,math.cos(a)**.55)
        rings.append((math.sin(a)*z/2,x/2*radius,y/2*radius))
    return loft(name,c,rings,mat,bone,32,power)

def limb_shell(name,start,end,width,depth,mat,bone):
    # Shell centreline and bone share exactly the same axis and pivot endpoints.
    start,end=Vector(start),Vector(end);axis=end-start;length=axis.length;direction=axis.normalized();start+=direction*.012;end-=direction*.013;axis=end-start;length=axis.length;center=(start+end)*.5
    rings=[]
    for j in range(25):
        t=j/24;radius=max(.012,math.sin(t*math.pi)**.42);taper=1.05-.25*t
        rings.append(((t-.5)*length,width*.5*radius*taper,depth*.5*radius))
    o=loft(name,(0,0,0),rings,mat,bone,40,.9);rotation=Vector((0,0,1)).rotation_difference(axis.normalized())
    for v in o.data.vertices:v.co=center+rotation@v.co
    return o

def line(name,points,radius,mat,bone):
    curve=bpy.data.curves.new(name,'CURVE');curve.dimensions='3D';curve.resolution_u=12;curve.bevel_depth=radius;curve.bevel_resolution=3
    s=curve.splines.new('BEZIER');s.bezier_points.add(len(points)-1)
    for p,co in zip(s.bezier_points,points):p.co=co;p.handle_left_type=p.handle_right_type='VECTOR' if 'mouth' in name else 'AUTO'
    o=bpy.data.objects.new(name,curve);bpy.context.collection.objects.link(o);bpy.context.view_layer.objects.active=o;o.select_set(True);bpy.ops.object.convert(target='MESH');o=bpy.context.object;o.select_set(False);return finish(o,name,mat,bone)

# Silhouette follows the frontal sheet: long humanoid trunk/legs, rounded rectangular head.
torso=loft('Sculpted chest',(0,0,0),[(.80,.095,.08),(.82,.115,.105),(.88,.135,.12),(.98,.16,.135),(1.09,.185,.145),(1.19,.19,.135),(1.25,.155,.105),(1.28,.09,.065)],pearl,'Chest',48,.94)
smooth_shell('Waist ring',(0,0,.795),(.265,.23,.055),blue,'Hips')
loft('Rounded pelvis',(0,0,0),[(.70,.045,.06),(.718,.08,.082),(.747,.125,.101),(.778,.142,.105),(.80,.115,.085)],pearl,'Hips',48,.85)
orb('Neck core',(0,0,1.30),(.062,.063,.06),blue,'Neck')
# Many rings, broad cheeks, rounded crown; no cube/chamfer silhouette.
head=loft('Rounded kawaii head',(0,-.008,0),[(1.32,.08,.07),(1.34,.145,.105),(1.38,.192,.139),(1.44,.218,.159),(1.52,.224,.166),(1.61,.218,.158),(1.67,.184,.13),(1.695,.13,.09),(1.70,.06,.045)],pearl,'Head',48,.65)
sub=head.modifiers.new('Polished head curvature','SUBSURF');sub.levels=1;bpy.context.view_layer.objects.active=head;head.select_set(True);bpy.ops.object.modifier_apply(modifier=sub.name);head.select_set(False)
for s,side in ((-1,'L'),(1,'R')):
    # Broad tapered rabbit ears and rounded crowns, not narrow antenna stems.
    for inset in (False,True):
        rings=[]
        for j in range(49):
            t=j/48;u=.10+t*.81 if inset else t;z=1.67+u*.46
            width=(.047+.0165*u/.7) if u<.7 else .085*math.sqrt(max(.0001,1-((u-.82)/.18)**2))
            width*=max(.02,u/.06)**.5 if u<.06 else 1
            if inset:width*=.61*max(.01,math.sin(math.pi*t))**.3
            rings.append((z,width,.008 if inset else .048*min(1,width/.063)))
        o=loft(('Cyan ear inlay ' if inset else 'Sculpted ear ')+side,(s*.118,-.052 if inset else 0,0),rings,cyan if inset else pearl,'Ear_'+side,40,.92)
        for v in o.data.vertices:
            t=(v.co.z-1.67)/.46;v.co.x+=s*(.024*math.sin(t*math.pi*.7));v.co.y+=.012*t*t
        tip=o.vertex_groups.new(name='EarTip_'+side)
        base=o.vertex_groups['Ear_'+side]
        for v in o.data.vertices:
            w=max(0,min(1,(v.co.z-1.82)/.20));base.add([v.index],1-w,'REPLACE');tip.add([v.index],w,'REPLACE')
    # Vertical eyes sit above the mouth, not at the same nose-like level.
    smooth_shell('Eye outline '+side,(s*.090,-.174,1.535),(.052,.025,.108),blue,'Head')
    eye=smooth_shell('Eye '+side,(s*.090,-.188,1.537),(.033,.012,.084),ink,'Head')
    orb('Eye highlight '+side,(s*.093-.006,-.199,1.562),(.006,.004,.013),cyan,'Head')
    line('Cheek chevron '+side,[(s*.166,-.169,1.475),(s*.187,-.171,1.46),(s*.166,-.169,1.447)],.0042,blue,'Head')
    # Rounded jointed humanoid arms, gloves and articulated digits.
    shoulder=(s*.252,0,1.18);elbow_pos=(s*.280,0,.935);wrist=(s*.302857,0,.735)
    orb('Shoulder bearing '+side,shoulder,(.057,.060,.058),blue,'UpperArm_'+side)
    limb_shell('Upper arm shell '+side,shoulder,elbow_pos,.135,.146,pearl,'UpperArm_'+side)
    elbow=orb('Flexible elbow '+side,elbow_pos,(.045,.052,.045),blue,'LowerArm_'+side)
    limb_shell('Forearm shell '+side,elbow_pos,wrist,.126,.133,pearl,'LowerArm_'+side)
    smooth_shell('Cyan glove cuff '+side,(s*.303,-.007,.735),(.112,.123,.039),cyan,'Hand_'+side)
    smooth_shell('Glove palm '+side,(s*.303,-.014,.680),(.119,.096,.105),pearl,'Hand_'+side)
    for f in range(3):
        x=s*.303+(f-1)*.035
        smooth_shell('Glove finger '+side+str(f),(x,-.017,.625),(.031,.070,.075),pearl,'Finger'+str(f)+'_'+side)
    smooth_shell('Glove thumb '+side,(s*.237,-.028,.681),(.043,.073,.071),pearl,'Thumb_'+side)
    orb('Hip joint '+side,(s*.088,0,.715),(.054,.059,.055),blue,'Thigh_'+side)
    smooth_shell('Sculpted thigh '+side,(s*.093,0,.588),(.139,.165,.268),pearl,'Thigh_'+side)
    orb('Flexible knee '+side,(s*.101,-.002,.438),(.049,.055,.046),blue,'Shin_'+side)
    smooth_shell('Sculpted shin '+side,(s*.104,.004,.298),(.127,.142,.265),pearl,'Shin_'+side)
    orb('Ankle core '+side,(s*.106,.001,.155),(.045,.048,.039),blue,'Foot_'+side)
    smooth_shell('Premium rounded boot '+side,(s*.107,-.050,.087),(.185,.278,.158),pearl,'Foot_'+side)
    smooth_shell('Cyan boot welt '+side,(s*.107,-.050,.030),(.188,.280,.034),cyan,'Foot_'+side)
    smooth_shell('Blue sole '+side,(s*.107,-.050,.014),(.186,.275,.019),blue,'Foot_'+side)
    # Puffy four-lobed bow as drawn, no rectangular strips.
    for z in (1.287,1.328):
        o=smooth_shell('Bow lobe '+side+str(z),(s*.067,-.137,z),(.126,.072,.052),blue,'Chest')
        for v in o.data.vertices:v.co.z+=s*(v.co.x-s*.067)*(.25 if z>1.3 else -.25)
orb('Cyan bow jewel',(0,-.182,1.307),(.027,.024,.031),cyan,'Chest')
smooth_shell('Chest cyan inset',(0,-.145,1.085),(.075,.023,.092),cyan,'Chest')
smooth_shell('Chest pearl core',(0,-.160,1.087),(.027,.010,.048),pearl,'Chest')
# Triangular kawaii mouth uses exactly the same material as the eye interiors.
line('Kawaii mouth outline',[(-.063,-.177,1.430),(0,-.181,1.370),(.063,-.177,1.430),(-.063,-.177,1.430)],.005,blue,'Head')
mesh=bpy.data.meshes.new('Triangular mouth interior');mesh.from_pydata([(-.052,-.180,1.425),(0,-.183,1.379),(.052,-.180,1.425)],[],[(0,1,2)]);o=bpy.data.objects.new('Kawaii mouth interior',mesh);bpy.context.collection.objects.link(o);finish(o,o.name,ink,'Head')
# Each source piece retains a colour attribute, combined into one skinned surface.
for obj in parts:
    colors=obj.data.color_attributes.new(name='PearlDepth',type='FLOAT_COLOR',domain='POINT')
    for v in obj.data.vertices:
        depth=0
        if obj.name.startswith('Sculpted chest'):depth=max(0,min(.78,(1.14-v.co.z)*2.6))
        elif obj.name.startswith('Sculpted thigh'):depth=max(0,min(.78,(v.co.z-.48)*3.9))
        elif obj.name.startswith('Forearm shell'):depth=max(0,min(.42,(.88-v.co.z)*2.1))
        elif obj.name.startswith('Sculpted shin'):depth=max(0,min(.20,(.34-v.co.z)*1.1))
        colors.data[v.index].color=(depth,depth,depth,1)
    # Blend the visible gel joints across neighbouring bones, unlike rigid prototype weights.
    if obj.name.startswith('Flexible'):
        side=obj.name[-1];a,b=('UpperArm_','LowerArm_') if 'elbow' in obj.name else ('Thigh_','Shin_')
        for group in list(obj.vertex_groups):obj.vertex_groups.remove(group)
        ga=obj.vertex_groups.new(name=a+side);gb=obj.vertex_groups.new(name=b+side)
        for v in obj.data.vertices:
            z=.935 if 'elbow' in obj.name else .438;weight=max(.1,min(.9,.5+(v.co.z-z)*7));ga.add([v.index],weight,'REPLACE');gb.add([v.index],1-weight,'REPLACE')

data=bpy.data.armatures.new('Original_DeformableRig');arm=bpy.data.objects.new('BunnybotOriginal',data);bpy.context.collection.objects.link(arm);bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);bpy.context.view_layer.objects.active=arm;bpy.ops.object.mode_set(mode='EDIT')
def bone(name,h,t,parent=None):
    b=data.edit_bones.new(name);b.head=h;b.tail=t
    if parent:b.parent=data.edit_bones[parent]
bone('Root',(0,0,0),(0,0,.2));bone('Hips',(0,0,.74),(0,0,.82),'Root');bone('Torso',(0,0,.82),(0,0,1.04),'Hips');bone('Chest',(0,0,1.04),(0,0,1.26),'Torso');bone('Neck',(0,0,1.26),(0,0,1.34),'Chest');bone('Head',(0,0,1.34),(0,0,1.66),'Neck')
for s,side in ((-1,'L'),(1,'R')):
    bone('Ear_'+side,(s*.118,0,1.67),(s*.135,0,1.89),'Head');bone('EarTip_'+side,(s*.135,0,1.89),(s*.14,.012,2.13),'Ear_'+side)
    bone('UpperArm_'+side,(s*.252,0,1.18),(s*.280,0,.935),'Chest');bone('LowerArm_'+side,(s*.280,0,.935),(s*.302857,0,.735),'UpperArm_'+side);bone('Hand_'+side,(s*.302857,0,.735),(s*.303,-.01,.66),'LowerArm_'+side)
    for name in ('UpperArm_'+side,'LowerArm_'+side):data.edit_bones[name].align_roll(Vector((0,-1,0)))
    for f in range(3):bone('Finger'+str(f)+'_'+side,(s*.303+(f-1)*.035,-.014,.66),(s*.303+(f-1)*.035,-.017,.59),'Hand_'+side)
    bone('Thumb_'+side,(s*.247,-.028,.70),(s*.233,-.028,.65),'Hand_'+side)
    bone('Thigh_'+side,(s*.088,0,.715),(s*.101,0,.438),'Hips');bone('Shin_'+side,(s*.101,0,.438),(s*.106,.001,.155),'Thigh_'+side);bone('Foot_'+side,(s*.106,.001,.155),(s*.106,-.14,.07),'Shin_'+side)
bpy.ops.object.mode_set(mode='OBJECT');bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0];bpy.ops.object.join();body=bpy.context.object;body.name='BunnybotOriginal_Surface';body.parent=arm;mod=body.modifiers.new('Deformable articulated skin','ARMATURE');mod.object=arm
bpy.ops.object.mode_set(mode='EDIT');bpy.ops.mesh.select_all(action='SELECT');bpy.ops.uv.smart_project(island_margin=.02);bpy.ops.object.mode_set(mode='OBJECT')
body.shape_key_add(name='Basis');blink=body.shape_key_add(name='Blink');blink.value=0
eye=body.vertex_groups.get('FaceEyes')
for v in body.data.vertices:
    if eye and any(g.group==eye.index for g in v.groups):blink.data[v.index].co.z=1.537+(v.co.z-1.537)*.06
scene=bpy.context.scene;scene.render.fps=30;arm.animation_data_create()
def aim(name,direction):
    pb=arm.pose.bones[name];rest=data.bones[name].matrix_local.to_quaternion();delta=(rest@Vector((0,1,0))).rotation_difference(Vector(direction).normalized());pb.matrix=Matrix.Translation(pb.head)@(delta@rest).to_matrix().to_4x4();bpy.context.view_layer.update()
def leg(side,target):
    upper=arm.pose.bones['Thigh_'+side];lower=arm.pose.bones['Shin_'+side];a=upper.head.copy();target=Vector(target);axis=target-a;distance=min(axis.length,upper.length+lower.length-.001);axis.normalize();l1,l2=upper.length,lower.length;along=(l1*l1-l2*l2+distance*distance)/(2*distance);height=math.sqrt(max(0,l1*l1-along*along));pole=Vector((0,-1,0));pole=(pole-axis*pole.dot(axis)).normalized();knee=a+axis*along+pole*height;aim(upper.name,knee-a);aim(lower.name,target-lower.head)

def arm_target(side,target):
    # Elbow stays behind the shoulder-to-wrist line; forearm bends towards the front.
    # Keep the hinge normal consistent with the rest rig, rather than flipping its roll.
    upper=arm.pose.bones['UpperArm_'+side];lower=arm.pose.bones['LowerArm_'+side];a=upper.head.copy();axis=Vector(target)-a;distance=min(axis.length,upper.length+lower.length-.002);axis.normalize();target=a+axis*distance;l1,l2=upper.length,lower.length;along=(l1*l1-l2*l2+distance*distance)/(2*distance);height=math.sqrt(max(0,l1*l1-along*along));pole=Vector((-.35 if side=='L' else .35,1,0));pole=(pole-axis*pole.dot(axis)).normalized();elbow=a+axis*along+pole*height;normal=pole.cross(axis).normalized()
    def orient(pb,direction):
        y=direction.normalized();x=(normal-y*normal.dot(y)).normalized();z=x.cross(y);basis=Matrix((x,y,z)).transposed().to_4x4();pb.matrix=Matrix.Translation(pb.head)@basis;bpy.context.view_layer.update()
    orient(upper,elbow-a);orient(lower,target-lower.head)
def key(frame):
    for pb in arm.pose.bones:pb.keyframe_insert('rotation_euler',frame=frame);pb.keyframe_insert('location',frame=frame)
def create_action(name,length):
    action=bpy.data.actions.new(name);action.use_fake_user=True;arm.animation_data.action=action
    for frame in range(1,length+2,2):
        scene.frame_set(frame);t=(frame-1)/length;wave=math.sin(math.tau*t)
        for pb in arm.pose.bones:pb.rotation_mode='XYZ';pb.rotation_euler=(0,0,0);pb.location=(0,0,0)
        bpy.context.view_layer.update()
        def rot(n,x=0,y=0,z=0):arm.pose.bones[n].rotation_euler=tuple(math.radians(v) for v in (x,y,z))
        rot('Head',math.sin(t*math.tau)*1.5,math.sin(t*math.tau)*2,0);rot('Chest',2,0,wave*1.2)
        for side,s in [('L',-1),('R',1)]:rot('Ear_'+side,math.sin(t*math.tau-.4)*5,0,s*2);rot('EarTip_'+side,math.sin(t*math.tau-.9)*7,0,0)
        if name in ('Walk','Sprint'):
            sprint=name=='Sprint';arm.pose.bones['Root'].location.z=.012*math.cos(t*math.tau*2);rot('Torso',8 if sprint else 3,0,wave*2);rot('Chest',3,0,-wave*4);bpy.context.view_layer.update()
            for side,s in [('L',-1),('R',1)]:
                phase=(t+(0 if s<0 else .5))%1;stride=.19 if sprint else .14
                y=stride*math.cos(phase*math.tau);lift=max(0,math.sin(phase*math.tau))*(.13 if sprint else .075)
                leg(side,(s*.106,y,.155+lift));arm_target(side,(s*.303,-(.19 if sprint else .12)*math.cos(phase*math.tau),(.88 if sprint else .77)+.025*math.sin(phase*math.tau)))
        elif name=='ElbowCheck':
            for side in ('L','R'):rot('LowerArm_'+side,18+(1-math.cos(t*math.tau))*.5*95,0,0)
        elif name=='Slide':
            arm.pose.bones['Root'].location.z=-.31;rot('Torso',-78,0,0);bpy.context.view_layer.update()
            for side,s in [('L',-1),('R',1)]:leg(side,(s*.13,-.24,.155));rot('UpperArm_'+side,18,0,s*10)
        elif name in ('Jump','Air','WallJump'):
            q=math.sin(t*math.pi);rot('Torso',-5+q*7,0,0)
            for side,s in [('L',-1),('R',1)]:rot('UpperArm_'+side,24+q*13,0,s*(22 if name=='WallJump' else 12));rot('LowerArm_'+side,25,0,0);rot('Thigh_'+side,(-20 if s<0 else 15)*(.7+q*.3),0,0);rot('Shin_'+side,35+q*15,0,0)
        elif name=='Land':
            bend=math.exp(-t*7)*math.sin(t*math.pi*3);arm.pose.bones['Root'].location.z=-.08*bend;rot('Torso',bend*12,0,0);bpy.context.view_layer.update()
            for side,s in [('L',-1),('R',1)]:leg(side,(s*.106,0,.155))
        elif name.startswith('WallRun'):
            side='L' if name.endswith('Left') else 'R';s=-1 if side=='L' else 1;rot('Torso',7,0,s*9);rot('UpperArm_'+side,-70,0,s*60)
            for sd,sign in [('L',-1),('R',1)]:rot('Thigh_'+sd,wave*sign*25,0,0);rot('Shin_'+sd,20+max(0,wave*sign)*30,0,0)
        elif name in ('Zipline','Climb'):
            rot('Torso',math.sin(t*math.tau)*2,0,0)
            bpy.context.view_layer.update()
            for side,s in [('L',-1),('R',1)]:arm_target(side,(s*(.34 if name=='Zipline' else .24),-.035 if name=='Zipline' else -.19,1.61 if name=='Zipline' else 1.51));rot('Thigh_'+side,-8+wave*s*5,0,0);rot('Shin_'+side,30,0,0)
        elif name=='Victory':
            arm.pose.bones['Root'].location.z=max(0,wave)*.035;rot('Torso',0,0,wave*6);rot('Head',-3,0,-wave*6)
            bpy.context.view_layer.update()
            for side,s in [('L',-1),('R',1)]:arm_target(side,(s*.43,-.1,1.50+wave*.055))
        elif name=='Defeat':rot('Torso',12+t*8,0,0);rot('Head',10+wave*2,0,0);rot('Ear_L',20,0,15);rot('Ear_R',20,0,-15)
        else:arm.pose.bones['Root'].location.z=.006*wave
        if name in ('Zipline','Climb'):
            for sd in ('L','R'):
                for f in range(3):rot('Finger'+str(f)+'_'+sd,20,0,0)
        bpy.context.view_layer.update();key(frame)
    return action
for name,n in [('Idle',90),('Walk',30),('Sprint',24),('Jump',24),('Air',40),('Land',24),('Slide',48),('WallRunLeft',30),('WallRunRight',30),('WallJump',24),('Zipline',60),('Climb',36),('Victory',60),('Defeat',60),('ElbowCheck',60)]:create_action(name,n)
arm.animation_data.action=bpy.data.actions['Idle'];scene.frame_set(1)
# Clear product studio, glossy rim illumination; model remains real geometry.
scene.world.color=(.17,.24,.4);scene.world.node_tree.nodes['Background'].inputs['Color'].default_value=(.38,.52,.7,1);scene.world.node_tree.nodes['Background'].inputs['Strength'].default_value=.35;scene.render.engine='CYCLES';scene.cycles.samples=48;scene.render.resolution_x=900;scene.render.resolution_y=1050;scene.render.resolution_percentage=100;scene.render.image_settings.file_format='PNG';scene.view_settings.view_transform='AgX'
def track(o,target):o.rotation_euler=(Vector(target)-o.location).to_track_quat('-Z','Y').to_euler()
for name,location,power,size in [('Key',(-3,-4,5),650,4),('Softbox',(3,-2,3),500,2),('Cyan rim',(0,3,4),700,3),('Top',(-1,0,6),300,2)]:
    light=bpy.data.lights.new(name,'AREA');light.energy=power;light.shape='RECTANGLE';light.size=size*.65;light.size_y=size*1.35;o=bpy.data.objects.new(name,light);bpy.context.collection.objects.link(o);o.location=location;track(o,(0,0,1))
c=bpy.data.cameras.new('Review camera');cam=bpy.data.objects.new('Review camera',c);bpy.context.collection.objects.link(cam);scene.camera=cam;c.type='ORTHO';c.ortho_scale=2.5;cam.location=(2.8,-5,1.8);track(cam,(0,0,1.06))
bpy.ops.object.select_all(action='DESELECT');arm.select_set(True);body.select_set(True);bpy.context.view_layer.objects.active=arm
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SOURCE,'BunnybotOriginal_Faithful.blend'))
bpy.ops.export_scene.fbx(filepath=os.path.join(EXPORT,'BunnybotOriginal.fbx'),use_selection=True,object_types={'MESH','ARMATURE'},axis_forward='-Z',axis_up='Y',add_leaf_bones=False,bake_anim=True,bake_anim_use_all_actions=True,bake_anim_use_nla_strips=False,bake_anim_simplify_factor=0)
max_gap=0;hinge_twist=0;flex_ranges={}
for action in bpy.data.actions:
    arm.animation_data.action=action
    for frame in range(int(action.frame_range.x),int(action.frame_range.y)+1,3):
        scene.frame_set(frame);bpy.context.view_layer.update()
        for side in ('L','R'):
            u=arm.pose.bones['UpperArm_'+side];l=arm.pose.bones['LowerArm_'+side];max_gap=max(max_gap,(u.tail-l.head).length)
            if action.name in ('Walk','Sprint','ElbowCheck','Zipline','Victory'):
                x1=u.matrix.to_quaternion()@Vector((1,0,0));x2=l.matrix.to_quaternion()@Vector((1,0,0));hinge_twist=max(hinge_twist,math.degrees(x1.angle(x2)))
                ud=(u.tail-u.head).normalized();ld=(l.tail-l.head).normalized();angle=math.degrees(math.atan2(x1.dot(ud.cross(ld)),ud.dot(ld)));limits=flex_ranges.setdefault(action.name,[180,-180]);limits[0]=min(limits[0],angle);limits[1]=max(limits[1],angle)
arm.animation_data.action=bpy.data.actions['Idle'];scene.frame_set(1)
import hashlib,struct
body.data.calc_loop_triangles();report=dict(revision=3,bones=len(data.bones),triangles=len(body.data.loop_triangles),vertices=len(body.data.vertices),materials=4,actions=[a.name for a in bpy.data.actions],deformable_joints=True,maximum_elbow_pivot_gap_m=max_gap,maximum_elbow_hinge_axis_difference_degrees=hinge_twist,elbow_signed_flex_degrees=flex_ranges,mesh_sha256=hashlib.sha256(b''.join(struct.pack('<fff',*v.co) for v in body.data.vertices)).hexdigest(),mouth_and_eye_interior_material='Original_Face',reference='author white-blue frontal and original vector sheet; revision 02 shape/materials retained, corrected arm bend direction')
assert max_gap<.0001, 'Elbow pivot separates during an animation'
assert hinge_twist<.1, 'Elbow bends outside its hinge plane'
assert all(0<limits[0]<=limits[1]<135 for limits in flex_ranges.values()), 'Elbow bends backwards or exceeds its anatomical range'
with open(os.path.join(REPORT,'BunnybotReport.json'),'w') as f:json.dump(report,f,indent=2)
for name,location in [('Front',(0,-5,1.06)),('Side',(5,0,1.06)),('ThreeQuarter',(2.8,-5,1.8))]:cam.location=location;track(cam,(0,0,1.06));scene.render.filepath=os.path.join(REPORT,'Bunnybot_'+name+'.png');bpy.ops.render.render(write_still=True)
# Actual animated frames for a human review of gait, not just static import checks.
scene.render.resolution_x=520;scene.render.resolution_y=620;scene.cycles.samples=16;cam.location=(2.8,-5,1.8);track(cam,(0,0,1.06));arm.animation_data.action=bpy.data.actions['Sprint']
for frame in range(1,25,2):scene.frame_set(frame);scene.render.filepath=os.path.join(REPORT,'Sprint_'+str(frame).zfill(3)+'.png');bpy.ops.render.render(write_still=True)
for pose in ('Slide','Zipline','Victory'):
    arm.animation_data.action=bpy.data.actions[pose];scene.frame_set(8);scene.render.filepath=os.path.join(REPORT,'Pose_'+pose+'.png');bpy.ops.render.render(write_still=True)
arm.animation_data.action=bpy.data.actions['ElbowCheck']
for frame in range(1,61,5):
    scene.frame_set(frame);scene.render.filepath=os.path.join(REPORT,'Elbow_'+str(frame).zfill(3)+'.png');bpy.ops.render.render(write_still=True)
cam.location=(5,-1.4,1.5);track(cam,(0,0,1.06));arm.animation_data.action=bpy.data.actions['Sprint']
for frame in range(1,25,4):
    scene.frame_set(frame);scene.render.filepath=os.path.join(REPORT,'ArmSide_'+str(frame).zfill(3)+'.png');bpy.ops.render.render(write_still=True)
