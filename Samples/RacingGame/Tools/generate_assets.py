import math
import os
import sys

import bpy
from mathutils import Vector

OUTPUT_DIR = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else os.path.join(os.path.dirname(__file__), "..", "Assets", "Models")
OUTPUT_DIR = os.path.abspath(OUTPUT_DIR)
os.makedirs(OUTPUT_DIR, exist_ok=True)


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_material(name, color, metallic=0.0, roughness=0.5):
    material = bpy.data.materials.new(name=name)
    material.use_nodes = True
    bsdf = material.node_tree.nodes.get("Principled BSDF")
    bsdf.inputs["Base Color"].default_value = (*color, 1.0)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return material


def assign_material(obj, material):
    obj.data.materials.clear()
    obj.data.materials.append(material)


def apply_bevel(obj, width=0.06, segments=2):
    bpy.context.view_layer.objects.active = obj
    obj.select_set(True)
    modifier = obj.modifiers.new(name="Bevel", type="BEVEL")
    modifier.width = width
    modifier.segments = segments
    modifier.limit_method = "ANGLE"
    bpy.ops.object.modifier_apply(modifier=modifier.name)
    obj.select_set(False)


def add_box(name, location, scale, material, bevel=0.0, rotation=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel > 0.0:
        apply_bevel(obj, bevel, 2)
    assign_material(obj, material)
    return obj


def add_cylinder(name, location, radius, depth, material, vertices=24, rotation=(0.0, 0.0, 0.0), bevel=0.0):
    bpy.ops.mesh.primitive_cylinder_add(vertices=vertices, radius=radius, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    if bevel > 0.0:
        apply_bevel(obj, bevel, 2)
    assign_material(obj, material)
    return obj


def add_cone(name, location, radius1, radius2, depth, material, vertices=12, rotation=(0.0, 0.0, 0.0)):
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius1, radius2=radius2, depth=depth, location=location, rotation=rotation)
    obj = bpy.context.active_object
    obj.name = name
    assign_material(obj, material)
    return obj


def add_icosphere(name, location, scale, material, subdivisions=1):
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=subdivisions, radius=1.0, location=location)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    assign_material(obj, material)
    return obj


def add_cone_between(name, start, end, radius_start, radius_end, material, vertices=10):
    start = Vector(start)
    end = Vector(end)
    direction = end - start
    length = direction.length
    midpoint = (start + end) * 0.5
    bpy.ops.mesh.primitive_cone_add(vertices=vertices, radius1=radius_start, radius2=radius_end, depth=length, location=midpoint)
    obj = bpy.context.active_object
    obj.name = name
    obj.rotation_mode = "QUATERNION"
    obj.rotation_quaternion = direction.to_track_quat("Z", "Y")
    assign_material(obj, material)
    return obj


def add_trapezoid(name, bottom, top, material):
    """Creates a tapered cabin from two rectangles (x half width, y back/front, z)."""
    bx, by_back, by_front, bz = bottom
    tx, ty_back, ty_front, tz = top
    vertices = [
        (-bx, by_back, bz), (bx, by_back, bz), (bx, by_front, bz), (-bx, by_front, bz),
        (-tx, ty_back, tz), (tx, ty_back, tz), (tx, ty_front, tz), (-tx, ty_front, tz),
    ]
    faces = [
        (0, 1, 2, 3), (4, 7, 6, 5),
        (0, 4, 5, 1), (1, 5, 6, 2),
        (2, 6, 7, 3), (3, 7, 4, 0),
    ]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    assign_material(obj, material)
    return obj


def select_only(objects):
    bpy.ops.object.select_all(action="DESELECT")
    for obj in objects:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = objects[0]


def join_objects(objects, name):
    select_only(objects)
    bpy.ops.object.join()
    obj = bpy.context.active_object
    obj.name = name
    return obj


def reset_origin_to_world(obj):
    bpy.context.scene.cursor.location = (0.0, 0.0, 0.0)
    select_only([obj])
    bpy.ops.object.origin_set(type="ORIGIN_CURSOR")
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)


def export_gltf(objects, filename):
    select_only(objects)
    filepath = os.path.join(OUTPUT_DIR, filename)
    bpy.ops.export_scene.gltf(
        filepath=filepath,
        export_format="GLB",
        use_selection=True,
        export_apply=True,
        export_yup=True,
        export_materials="EXPORT",
    )
    print(f"Exported {filepath}")


def build_car():
    reset_scene()

    red = make_material("CarPaint", (0.72, 0.06, 0.04), metallic=0.35, roughness=0.28)
    red_dark = make_material("CarPaintDark", (0.34, 0.025, 0.025), metallic=0.25, roughness=0.35)
    glass = make_material("CarGlass", (0.025, 0.06, 0.09), metallic=0.1, roughness=0.08)
    rubber = make_material("CarTrim", (0.025, 0.027, 0.03), metallic=0.0, roughness=0.72)
    silver = make_material("CarMetal", (0.55, 0.58, 0.62), metallic=0.85, roughness=0.22)
    headlight = make_material("CarHeadlight", (0.95, 0.9, 0.65), metallic=0.0, roughness=0.2)
    taillight = make_material("CarTaillight", (0.95, 0.08, 0.04), metallic=0.0, roughness=0.25)
    stripe = make_material("CarStripe", (0.94, 0.93, 0.88), metallic=0.1, roughness=0.32)
    tire = make_material("TireRubber", (0.025, 0.025, 0.028), metallic=0.0, roughness=0.9)
    rim = make_material("WheelRim", (0.62, 0.65, 0.69), metallic=0.9, roughness=0.2)
    hub = make_material("WheelHub", (0.12, 0.13, 0.15), metallic=0.5, roughness=0.35)

    parts = []

    # Body geometry is built around the physics box center; ground is local y=-0.65.
    parts.append(add_box("LowerBody", (0.0, 0.0, -0.08), (1.78, 4.05, 0.4), red, bevel=0.13))
    parts.append(add_box("FrontNose", (0.0, 1.82, 0.09), (1.62, 0.58, 0.2), red, bevel=0.08))
    parts.append(add_box("RearDeck", (0.0, -1.65, 0.1), (1.68, 0.76, 0.2), red, bevel=0.08))
    parts.append(add_box("FrontSplitter", (0.0, 2.06, -0.27), (1.86, 0.24, 0.06), rubber, bevel=0.025))
    parts.append(add_box("SideSkirtLeft", (-0.9, 0.0, -0.25), (0.08, 2.3, 0.1), red_dark, bevel=0.02))
    parts.append(add_box("SideSkirtRight", (0.9, 0.0, -0.25), (0.08, 2.3, 0.1), red_dark, bevel=0.02))

    parts.append(add_trapezoid(
        "Cabin",
        (0.76, -0.78, 0.7, 0.1),
        (0.55, -0.42, 0.36, 0.56),
        glass,
    ))
    parts.append(add_box("Roof", (0.0, -0.03, 0.585), (1.06, 0.86, 0.08), red, bevel=0.035))
    parts.append(add_box("HoodStripe", (0.0, 1.08, 0.19), (0.28, 1.35, 0.025), stripe, bevel=0.01))
    parts.append(add_box("RoofStripe", (0.0, -0.03, 0.63), (0.24, 0.84, 0.02), stripe, bevel=0.01))

    parts.append(add_box("SpoilerWing", (0.0, -1.92, 0.5), (1.7, 0.3, 0.07), rubber, bevel=0.025))
    parts.append(add_box("SpoilerSupportLeft", (-0.54, -1.86, 0.35), (0.07, 0.14, 0.32), rubber, bevel=0.02))
    parts.append(add_box("SpoilerSupportRight", (0.54, -1.86, 0.35), (0.07, 0.14, 0.32), rubber, bevel=0.02))

    parts.append(add_box("HeadlightLeft", (-0.58, 2.12, 0.07), (0.36, 0.06, 0.12), headlight, bevel=0.02))
    parts.append(add_box("HeadlightRight", (0.58, 2.12, 0.07), (0.36, 0.06, 0.12), headlight, bevel=0.02))
    parts.append(add_box("TaillightLeft", (-0.58, -2.04, 0.11), (0.38, 0.045, 0.13), taillight, bevel=0.02))
    parts.append(add_box("TaillightRight", (0.58, -2.04, 0.11), (0.38, 0.045, 0.13), taillight, bevel=0.02))

    parts.append(add_box("MirrorLeft", (-1.0, 0.62, 0.28), (0.24, 0.1, 0.09), red_dark, bevel=0.02))
    parts.append(add_box("MirrorRight", (1.0, 0.62, 0.28), (0.24, 0.1, 0.09), red_dark, bevel=0.02))
    parts.append(add_box("ExhaustLeft", (-0.32, -2.06, -0.17), (0.15, 0.15, 0.12), silver, bevel=0.03))
    parts.append(add_box("ExhaustRight", (0.32, -2.06, -0.17), (0.15, 0.15, 0.12), silver, bevel=0.03))

    body = join_objects(parts, "CarBody")
    reset_origin_to_world(body)

    # Wheel mesh is centered on its own origin so rotating the node spins around the axle.
    wheel_parts = [
        add_cylinder("Tire", (0.0, 0.0, 0.0), 0.36, 0.26, tire, vertices=28, rotation=(0.0, math.pi / 2.0, 0.0), bevel=0.045),
        add_cylinder("Rim", (0.0, 0.0, 0.0), 0.23, 0.275, rim, vertices=20, rotation=(0.0, math.pi / 2.0, 0.0), bevel=0.018),
        add_cylinder("HubLeft", (-0.146, 0.0, 0.0), 0.08, 0.02, hub, vertices=16, rotation=(0.0, math.pi / 2.0, 0.0)),
        add_cylinder("HubRight", (0.146, 0.0, 0.0), 0.08, 0.02, hub, vertices=16, rotation=(0.0, math.pi / 2.0, 0.0)),
    ]
    wheel_template = join_objects(wheel_parts, "WheelTemplate")
    reset_origin_to_world(wheel_template)

    wheels = []
    wheel_positions = {
        "WheelFL": (-0.88, 1.32, -0.306),
        "WheelFR": (0.88, 1.32, -0.306),
        "WheelRL": (-0.88, -1.32, -0.306),
        "WheelRR": (0.88, -1.32, -0.306),
    }
    for name, location in wheel_positions.items():
        wheel = wheel_template.copy()
        wheel.data = wheel_template.data.copy()
        wheel.name = name
        wheel.location = location
        bpy.context.collection.objects.link(wheel)
        wheels.append(wheel)

    bpy.data.objects.remove(wheel_template, do_unlink=True)
    export_gltf([body] + wheels, "car.glb")


def build_pine_tree():
    reset_scene()

    bark = make_material("PineBark", (0.18, 0.105, 0.05), metallic=0.0, roughness=0.96)
    needles_dark = make_material("PineNeedlesDark", (0.035, 0.135, 0.052), metallic=0.0, roughness=0.93)
    needles_light = make_material("PineNeedlesLight", (0.07, 0.22, 0.08), metallic=0.0, roughness=0.9)

    parts = []
    parts.append(add_cone_between("Trunk", (0.0, 0.0, 0.0), (0.0, 0.0, 17.8), 0.48, 0.14, bark, vertices=12))
    parts.append(add_cone("RootFlare", (0.0, 0.0, 0.55), 0.82, 0.4, 1.1, bark, vertices=12))

    # A few exposed branches below the crown.
    parts.extend([
        add_cone_between("BranchA", (0.0, 0.0, 5.8), (1.9, 0.7, 6.7), 0.13, 0.035, bark, vertices=8),
        add_cone_between("BranchB", (0.0, 0.0, 7.0), (-1.9, -0.6, 7.8), 0.12, 0.03, bark, vertices=8),
        add_cone_between("BranchC", (0.0, 0.0, 8.3), (0.5, 1.8, 9.1), 0.11, 0.03, bark, vertices=8),
    ])

    tiers = [
        ("TierLow", (0.05, -0.05, 9.3), 4.3, 0.8, 5.7, needles_dark),
        ("TierTwo", (-0.12, 0.10, 11.9), 3.75, 0.6, 5.5, needles_light),
        ("TierThree", (0.10, -0.07, 14.3), 3.15, 0.45, 5.0, needles_dark),
        ("TierFour", (-0.07, 0.06, 16.6), 2.45, 0.34, 4.5, needles_light),
        ("TierFive", (0.04, 0.02, 18.8), 1.75, 0.22, 3.9, needles_dark),
        ("TierTop", (0.0, 0.0, 20.5), 0.95, 0.0, 2.7, needles_light),
    ]
    for name, location, radius_bottom, radius_top, depth, material in tiers:
        parts.append(add_cone(name, location, radius_bottom, radius_top, depth, material, vertices=12))

    # Irregular foliage tufts break up the silhouette of the lower tiers.
    tufts = [
        (-3.2, 0.8, 8.6, (1.5, 1.35, 1.25), needles_dark),
        (2.9, -1.1, 8.9, (1.45, 1.3, 1.2), needles_light),
        (0.6, 3.1, 9.1, (1.35, 1.45, 1.2), needles_dark),
        (-2.6, -2.0, 11.2, (1.35, 1.3, 1.2), needles_light),
        (2.4, 1.7, 11.5, (1.25, 1.25, 1.15), needles_dark),
    ]
    for i, (x, y, z, scale, material) in enumerate(tufts):
        parts.append(add_icosphere(f"Tuft{i}", (x, y, z), scale, material, subdivisions=1))

    tree = join_objects(parts, "TreePine")
    reset_origin_to_world(tree)
    export_gltf([tree], "tree_pine.glb")


def build_broadleaf_tree():
    reset_scene()

    bark = make_material("OakBark", (0.21, 0.13, 0.065), metallic=0.0, roughness=0.96)
    leaves_dark = make_material("OakLeavesDark", (0.045, 0.155, 0.05), metallic=0.0, roughness=0.92)
    leaves_light = make_material("OakLeavesLight", (0.085, 0.255, 0.08), metallic=0.0, roughness=0.9)

    parts = []
    parts.append(add_cone_between("Trunk", (0.0, 0.0, 0.0), (0.0, 0.0, 11.2), 0.6, 0.3, bark, vertices=12))
    parts.append(add_cone("RootFlare", (0.0, 0.0, 0.65), 1.0, 0.46, 1.3, bark, vertices=12))

    branches = [
        ((0.0, 0.0, 8.0), (2.6, 0.5, 12.0), 0.28, 0.1),
        ((0.0, 0.0, 8.5), (-2.5, 0.8, 11.8), 0.27, 0.1),
        ((0.0, 0.0, 8.6), (0.5, -2.5, 11.9), 0.26, 0.09),
        ((0.0, 0.0, 9.0), (-0.5, 2.4, 12.2), 0.25, 0.09),
        ((0.0, 0.0, 9.7), (0.3, 0.2, 14.0), 0.2, 0.07),
    ]
    for i, (start, end, r1, r2) in enumerate(branches):
        parts.append(add_cone_between(f"Branch{i}", start, end, r1, r2, bark, vertices=8))

    clusters = [
        ("CrownCore", (0.0, 0.0, 14.4), (4.1, 4.1, 4.4), leaves_dark),
        ("CrownRight", (2.9, 0.5, 13.3), (3.1, 3.1, 3.2), leaves_light),
        ("CrownLeft", (-2.8, 1.0, 13.5), (3.2, 3.0, 3.3), leaves_dark),
        ("CrownFront", (0.6, -2.8, 13.1), (3.0, 3.0, 3.0), leaves_light),
        ("CrownBack", (-0.6, 2.8, 13.4), (2.9, 3.0, 3.1), leaves_dark),
        ("CrownUpperRight", (1.5, 1.4, 16.5), (3.2, 3.1, 3.2), leaves_light),
        ("CrownUpperLeft", (-1.6, -1.0, 16.9), (3.0, 2.9, 3.2), leaves_dark),
        ("CrownTop", (0.2, 0.2, 18.7), (2.3, 2.3, 2.6), leaves_light),
        ("CrownLowerRight", (3.6, -0.9, 11.4), (2.0, 2.0, 1.9), leaves_dark),
        ("CrownLowerLeft", (-3.4, -0.7, 11.3), (2.0, 2.1, 1.9), leaves_light),
    ]
    for name, location, scale, material in clusters:
        parts.append(add_icosphere(name, location, scale, material, subdivisions=2))

    tree = join_objects(parts, "TreeBroadleaf")
    reset_origin_to_world(tree)
    export_gltf([tree], "tree_broadleaf.glb")


def build_start_marker():
    reset_scene()

    white = make_material("StartWhite", (0.93, 0.93, 0.90), metallic=0.0, roughness=0.45)
    black = make_material("StartBlack", (0.03, 0.035, 0.04), metallic=0.0, roughness=0.55)
    frame = make_material("StartFrame", (0.66, 0.10, 0.07), metallic=0.35, roughness=0.3)

    parts = []

    line_columns = 16
    line_rows = 2
    line_tile_width = 1.0
    line_tile_depth = 1.15
    line_tile_height = 0.04
    line_tile_z = 0.05
    for row in range(line_rows):
        for column in range(line_columns):
            x = (column - (line_columns - 1) * 0.5) * line_tile_width
            y = (row - (line_rows - 1) * 0.5) * line_tile_depth
            material = white if ((column + row) % 2 == 0) else black
            parts.append(add_box(
                f"Line{column}_{row}",
                (x, y, line_tile_z),
                (line_tile_width, line_tile_depth, line_tile_height),
                material,
            ))

    post_offset = 9.1
    post_width = 0.5
    gantry_height = 6.0
    for side in (-1.0, 1.0):
        parts.append(add_box(
            f"Post{'L' if side < 0 else 'R'}",
            (side * post_offset, 0.0, gantry_height * 0.5),
            (post_width, post_width, gantry_height),
            frame,
            bevel=0.04,
        ))

    banner_y = 5.0
    parts.append(add_box(
        "BannerFrame",
        (0.0, 0.0, banner_y),
        (18.2, 0.16, 1.4),
        frame,
        bevel=0.04,
    ))

    banner_columns = 16
    banner_rows = 2
    banner_tile_width = 1.1
    banner_tile_height = 0.6
    banner_tile_depth = 0.22
    for row in range(banner_rows):
        for column in range(banner_columns):
            x = (column - (banner_columns - 1) * 0.5) * banner_tile_width
            z = banner_y + (row - (banner_rows - 1) * 0.5) * banner_tile_height
            material = white if ((column + row) % 2 == 0) else black
            parts.append(add_box(
                f"Banner{column}_{row}",
                (x, 0.0, z),
                (banner_tile_width, banner_tile_depth, banner_tile_height),
                material,
            ))

    marker = join_objects(parts, "StartMarker")
    reset_origin_to_world(marker)
    export_gltf([marker], "start_marker.glb")


if __name__ == "__main__":
    build_car()
    build_pine_tree()
    build_broadleaf_tree()
    build_start_marker()
    print("Done generating racing game assets.")
