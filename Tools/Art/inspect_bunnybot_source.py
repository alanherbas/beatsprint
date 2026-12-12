"""Read-only inspection of the author's Blender attempt. Never saves the input."""
import bpy, json, os, sys
root = os.path.abspath(sys.argv[sys.argv.index('--') + 1])
source = os.path.join(root, 'CONTEXTO IA', 'REFERENCIA VISUAL BUNNYBOT', 'Untitled.blend')
bpy.ops.wm.open_mainfile(filepath=source)
objects = []
for o in bpy.data.objects:
    objects.append(dict(name=o.name, type=o.type, vertices=len(o.data.vertices) if o.type=='MESH' else 0,
                        dimensions=list(o.dimensions), modifiers=[m.type for m in o.modifiers]))
with open(os.path.join(root,'TestResults','Phase12','AuthorSourceInspection.json'),'w',encoding='utf8') as f:
    json.dump(dict(objects=objects, actions=[a.name for a in bpy.data.actions]), f, indent=2)
