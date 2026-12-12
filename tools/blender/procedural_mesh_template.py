# Headless Blender → Unity procedural mesh template.
#
#   blender -b --factory-startup --python procedural_mesh_template.py -- --out <folder> [--name Bench]
#
# You write geometry in *Unity space* (x right, y up, z forward, metres). U() converts it to Blender space
# and the FBX export settings convert it back, so the object imports with identity rotation and scale 1.
# ALWAYS verify once per project: import, read the mesh bounds in Unity, and compare with the numbers below.
# If the result is mirrored, fix U() (the sign of x), never the export settings.
import argparse
import math
import os
import sys

import bmesh
import bpy
from mathutils import Vector


def args():
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
    p = argparse.ArgumentParser()
    p.add_argument("--out", required=True, help="output folder (e.g. <project>/Assets/Art/Meshes/Generated)")
    p.add_argument("--name", default="Bench")
    return p.parse_args(argv)


def U(x, y, z):
    """Unity (x, y, z) → Blender. Paired with axis_forward='-Z', axis_up='Y', bake_space_transform=True."""
    return Vector((-x, -z, y))


class MeshBuilder:
    def __init__(self, name, materials):
        self.name, self.materials = name, materials
        self.bm = bmesh.new()

    def box(self, x0, x1, y0, y1, z0, z1, mat=0, bevel=0.0):
        """Axis-aligned box in Unity space, optional edge bevel (cheap, catches light, no textures needed)."""
        v = [self.bm.verts.new(U(x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
        i = lambda a, b, c: v[a * 4 + b * 2 + c]
        quads = [(i(0, 0, 0), i(0, 1, 0), i(0, 1, 1), i(0, 0, 1)), (i(1, 0, 0), i(1, 0, 1), i(1, 1, 1), i(1, 1, 0)),
                 (i(0, 0, 0), i(0, 0, 1), i(1, 0, 1), i(1, 0, 0)), (i(0, 1, 0), i(1, 1, 0), i(1, 1, 1), i(0, 1, 1)),
                 (i(0, 0, 0), i(1, 0, 0), i(1, 1, 0), i(0, 1, 0)), (i(0, 0, 1), i(0, 1, 1), i(1, 1, 1), i(1, 0, 1))]
        faces = []
        for q in quads:
            f = self.bm.faces.new(q)
            f.material_index = mat
            faces.append(f)
        if bevel > 0:
            edges = list({e for f in faces for e in f.edges})
            bmesh.ops.bevel(self.bm, geom=edges, offset=bevel, segments=1, affect='EDGES', profile=0.5)

    def finish(self):
        bmesh.ops.recalc_face_normals(self.bm, faces=self.bm.faces)
        me = bpy.data.meshes.new(self.name)
        self.bm.to_mesh(me)
        self.bm.free()
        for m in self.materials:
            me.materials.append(bpy.data.materials.get(m) or bpy.data.materials.new(m))
        ob = bpy.data.objects.new(self.name, me)
        bpy.context.collection.objects.link(ob)
        # Box-projected UVs (1 unit = 1 m) so tiling materials from the project line up.
        bpy.context.view_layer.objects.active = ob
        ob.select_set(True)
        bpy.ops.object.mode_set(mode='EDIT')
        bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.uv.cube_project(cube_size=1.0)
        bpy.ops.object.mode_set(mode='OBJECT')
        return ob


def build_bench(name):
    """Example: a 1.6 m slatted bench. Replace with your own geometry."""
    mb = MeshBuilder(name, ["Wood", "Metal"])
    for k in range(5):                                   # seat slats
        z0 = -0.20 + k * 0.085
        mb.box(-0.80, 0.80, 0.42, 0.45, z0, z0 + 0.07, mat=0, bevel=0.006)
    for x in (-0.70, 0.70):                              # legs
        mb.box(x - 0.025, x + 0.025, 0.0, 0.42, -0.20, -0.15, mat=1)
        mb.box(x - 0.025, x + 0.025, 0.0, 0.42, 0.15, 0.20, mat=1)
    return mb.finish()


def main():
    a = args()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    ob = build_bench(a.name)
    os.makedirs(a.out, exist_ok=True)
    path = os.path.join(a.out, a.name + ".fbx")
    bpy.ops.object.select_all(action='DESELECT')
    ob.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=True, mesh_smooth_type='FACE',
                             use_mesh_modifiers=True, add_leaf_bones=False)
    tris = sum(len(p.vertices) - 2 for p in ob.data.polygons)
    # Expected Unity bounds for the bench: x [-0.80, 0.80], y [0, 0.45], z [-0.20, 0.20].
    print(f"exported {path}  triangles={tris}")


main()
