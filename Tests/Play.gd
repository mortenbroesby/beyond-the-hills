extends SceneTree

var output = OS.get_environment("HILLS_CAPTURES")
var errors = 0

func _initialize():
    call_deferred("exercise")

func check(ok, description):
    print("PASS " if ok else "FAIL ", description)
    if not ok:
        errors += 1

func click(pos, button = MOUSE_BUTTON_LEFT):
    for down in [true, false]:
        var event = InputEventMouseButton.new()
        event.position = pos
        event.button_index = button
        event.pressed = down
        root.push_input(event, true)

func shot(title):
    await RenderingServer.frame_post_draw
    if output != "":
        var result = root.get_texture().get_image().save_png(output + "/" + title + ".png")
        check(result == OK, title)

func check_projection(camera):
    var origin = camera.unproject_position(Vector3.ZERO)
    var x = camera.unproject_position(Vector3.RIGHT) - origin
    var z = camera.unproject_position(Vector3.BACK) - origin
    var up = camera.unproject_position(Vector3.UP) - origin
    var corner = camera.unproject_position(Vector3.RIGHT + Vector3.BACK) - origin
    check(abs(x.length() - z.length()) < .01 and abs(rad_to_deg(x.angle()) - 30) < .01
        and abs(rad_to_deg(z.angle()) - 150) < .01 and abs(up.x) < .01 and up.y < 0
        and (corner - x - z).length() < .01, "Isometric diamond at size " + str(camera.size))

func tap(control):
    click(control.get_global_rect().get_center())
    await RenderingServer.frame_post_draw

func drag(start, delta):
    var button = InputEventMouseButton.new()
    button.position = start
    button.button_index = MOUSE_BUTTON_LEFT
    button.pressed = true
    root.push_input(button, true)
    var motion = InputEventMouseMotion.new()
    motion.position = start + delta
    motion.relative = delta
    motion.button_mask = MOUSE_BUTTON_MASK_LEFT
    root.push_input(motion, true)
    button = button.duplicate()
    button.position = start + delta
    button.pressed = false
    root.push_input(button, true)
    await RenderingServer.frame_post_draw

func keypress(code):
    for down in [true,false]:
        var event = InputEventKey.new()
        event.keycode = code
        event.pressed = down
        root.push_input(event,true)
    await RenderingServer.frame_post_draw

# Stress only the real list layout. No simulated goods or orders are added.
func check_overflow(dialog, description):
    var scroll = dialog.find_children("*","ScrollContainer",true,false)[0]
    var rows = scroll.get_child(0)
    var count = rows.get_child_count()
    for i in range(18):
        rows.add_child(rows.get_child(0).duplicate(0))
    await RenderingServer.frame_post_draw
    await RenderingServer.frame_post_draw
    scroll.scroll_vertical = 5000
    await RenderingServer.frame_post_draw
    var last = rows.get_child(-1).get_global_rect()
    check(scroll.scroll_vertical > 0 and scroll.get_global_rect().encloses(last.grow(-1))
        and scroll.get_global_rect().end.y < dialog.find_child("Back",true,false).get_global_rect().position.y,
        description + " scrolls to last row without covering Back")
    scroll.scroll_vertical = 0
    while rows.get_child_count() > count:
        rows.get_child(-1).free()
    await RenderingServer.frame_post_draw

func exercise():
    change_scene_to_file("res://Valley.tscn")
    await scene_changed
    await process_frame
    var hud = current_scene.get_node("CanvasLayer")
    var title = hud.get_node("Title")
    var game = hud.get_node("Game")
    var worker = current_scene.get_node("Marta")
    check(current_scene.has_node("Liv/Walk") and current_scene.has_node("Erik/Walk"), "Three visible workers")
    check(current_scene.has_node("MillSpray"), "Animated mill water")
    if errors:
        quit(1)
        return
    var workers = [worker,current_scene.get_node("Liv"),current_scene.get_node("Erik")]
    var start = worker.position
    var spray = current_scene.get_node("MillSpray").multimesh
    var tree = current_scene.find_children("*","Sprite3D",true,false).filter(func(s): return s.region_enabled and s.region_rect.position.y == 516)[0]
    var sprite = worker.get_node("Walk")
    var camera = root.get_camera_3d()
    check(title.visible and not game.visible, "Start at title")
    await shot("Title")
    await keypress(KEY_DOWN)
    check(root.gui_get_focus_owner() == title.get_node("Settings"), "Menu keyboard navigation")
    await keypress(KEY_ENTER)
    await shot("Settings")
    var modal = hud.get_node("Dialog")
    var reverse = modal.find_child("reverse",true,false)
    var initial = reverse.text
    await tap(reverse)
    var saved = ConfigFile.new()
    check(reverse.text != initial and saved.load("user://preferences.cfg") == OK
        and saved.get_value("view","reverse") == (initial == "Off"), "Saved preference")
    await tap(reverse)
    var motion = modal.find_child("reduceMotion",true,false)
    var restore_motion = motion.text == "On"
    if restore_motion: await tap(motion)
    await tap(modal.find_child("Back",true,false))
    check(root.gui_get_focus_owner() == title.get_node("Settings"), "Restore title focus")
    check(worker.position == start, "No work behind title")
    await tap(title.get_node("Play"))
    if hud.has_node("Dialog"):
        await shot("Tip")
        await tap(hud.get_node("Dialog").find_child("Back",true,false))
    check(game.visible and not title.visible, "Play enters valley")
    var follow = game.find_child("Follow",true,false)
    var order = game.find_child("Order",true,false)
    var pause = game.find_child("Pause",true,false)
    var settings = game.find_child("Settings",true,false)
    var zoom_in = MOUSE_BUTTON_WHEEL_UP if initial == "Off" else MOUSE_BUTTON_WHEEL_DOWN
    var zoom_out = MOUSE_BUTTON_WHEEL_DOWN if initial == "Off" else MOUSE_BUTTON_WHEEL_UP
    var site1 = current_scene.get_node("Bakery1")
    var site2 = current_scene.get_node("Bakery2")
    var anchor = site2.position
    check(sprite.hframes == 4 and sprite.vframes == 3, "Three cargo rows")
    for i in range(120):
        await RenderingServer.frame_post_draw
        if worker.position.x < -.15 and sprite.frame_coords.x != 1: break
    var splash = spray.get_instance_transform(1)
    var bough = tree.basis
    await create_timer(.14).timeout
    check(spray.get_instance_transform(1) != splash and tree.basis != bough, "Wind and mill spray move")
    await tap(pause)
    splash = spray.get_instance_transform(1)
    bough = tree.basis
    await create_timer(.14).timeout
    check(spray.get_instance_transform(1) == splash and tree.basis == bough, "Paused ambient motion")
    var pose = sprite.frame_coords
    var stopped = worker.position
    await tap(settings)
    await shot("Options")
    await tap(hud.get_node("Dialog").find_child("Reset",true,false))
    await tap(hud.get_node("Dialog").find_child("Back",true,false))
    check(worker.position == stopped and sprite.frame_coords == pose and pause.text == "Resume", "Paused reset cancellation")
    check(sprite.flip_h and sprite.texture.resource_path.ends_with("MartaAway.png"), "Northwest from mill")
    await shot("Settlement")
    for person in workers:
        var row = game.find_child("Crew" + str(person.name),true,false)
        await tap(row)
        await create_timer(.4).timeout
        check(follow.text == "Release" and camera.unproject_position(person.position + Vector3.UP).distance_to(Vector2(640,360)) < 8, "Follow " + str(person.name))
    await tap(game.find_child("Centre",true,false))
    check(game.find_child("Buildings",true,false) != null, "Building directory")
    if errors:
        quit(1)
        return
    await keypress(KEY_B)
    await shot("Buildings")
    await check_overflow(hud.get_node("Dialog"), "Buildings")
    await tap(hud.get_node("Dialog").find_child("Woodcutter",true,false))
    var logging = game.find_child("Logging",true,false)
    check(logging.is_visible_in_tree() and not order.is_visible_in_tree(), "Woodcutter actions")
    await tap(logging)
    check(logging.text == "Resume logging", "Stop logging")
    await tap(logging)
    await tap(game.find_child("Buildings",true,false))
    await tap(hud.get_node("Dialog").find_child("Sawmill",true,false))
    check(not logging.is_visible_in_tree() and not order.is_visible_in_tree(), "Mill actions")
    await shot("Mill")
    var offset = Vector2(63,-34)
    var origin = camera.unproject_position(site1.position)
    await drag(Vector2(640,350),offset)
    check((camera.unproject_position(site1.position) - origin).distance_to(offset) < 1, "Camera relative drag")
    click(camera.unproject_position(site2.position + Vector3.UP * .6))
    await RenderingServer.frame_post_draw
    check(order.text == "Build", "Picking bakery 2 only inspects")
    await tap(order)
    check(order.text == "Priority", "Explicit build sets priority")
    click(camera.unproject_position(site1.position + Vector3.UP * .6))
    await RenderingServer.frame_post_draw
    check(order.text == "Prioritise", "Bakery 1 remains active")
    await tap(game.find_child("Marker2",true,false))
    await tap(game.find_child("Centre",true,false))
    await keypress(KEY_SPACE)
    await tap(settings)
    stopped = worker.position
    await create_timer(.15).timeout
    check(worker.position == stopped, "Settings freezes work")
    await tap(hud.get_node("Dialog").find_child("Quit",true,false))
    await tap(hud.get_node("Dialog").find_child("Back",true,false))
    await create_timer(.15).timeout
    check(worker.position != stopped, "Quit cancellation restores work")
    for level in range(3):
        check_projection(camera)
        click(camera.unproject_position(worker.position + Vector3.UP * .55))
        await RenderingServer.frame_post_draw
        await RenderingServer.frame_post_draw
        check(follow.text == "Release", "Pick Marta at zoom " + str(level))
        if level == 1: await shot("Neighbourhood")
        if level < 2:
            for notch in range(3): click(Vector2(600,300),zoom_in)
            await create_timer(.4).timeout
            await tap(follow)
    var samples = []
    for i in range(90):
        if i % 12 == 0: click(Vector2(600,300),zoom_in)
        var before = Time.get_ticks_usec()
        await process_frame
        samples.append((Time.get_ticks_usec()-before)/1000.0)
    samples.sort()
    print("Zoom frame ms median, p95, max ",samples[45]," ",samples[85]," ",samples[89])
    check(camera.size < 5.2, "Near zoom")
    await shot("Outbound")
    var parallel = false
    for row in [1,2]:
        var poses = {}
        var captured = false
        for i in range(500):
            if not parallel and workers.filter(func(w): return w.get_node("Walk").frame_coords.y > 0).size() >= 2:
                parallel = true
                await shot("Crew")
                await keypress(KEY_G)
                var goods = hud.get_node("Dialog")
                var hauled = int(goods.find_child("LogsCarried",true,false).text) + int(goods.find_child("PlanksCarried",true,false).text)
                check(hauled >= 2, "Ledger counts concurrent loads")
                await shot("Cargo")
                await keypress(KEY_ESCAPE)
            if sprite.frame_coords.y == row:
                if poses.is_empty() and row == 1: await shot("Pickup")
                if not captured and worker.position.x > (-2.5 if row == 1 else 1.5):
                    check(not sprite.flip_h and sprite.texture.resource_path.ends_with("MartaToward.png"), "Southeast to mill or bakery")
                    captured = true
                    await shot("Follow" if row == 1 else "Plank")
                poses[sprite.frame_coords.x] = true
                if poses.size() == 4 and captured: break
            await create_timer(.02).timeout
        check(poses.size() == 4 and captured, "All walking poses for cargo row " + str(row))
    await tap(game.find_child("Centre",true,false))
    check(parallel,"Simultaneous loads")
    await tap(game.find_child("Speed",true,false))
    var bar = game.find_children("*","ProgressBar",true,false)[0]
    for i in range(100):
        if bar.value == 1: break
        await create_timer(.04).timeout
    check(bar.value == 1, "First plank")
    await shot("Foundation")
    await keypress(KEY_G)
    await shot("Goods")
    await check_overflow(hud.get_node("Dialog"), "Goods")
    check(hud.get_node("Dialog").find_child("PlanksUsed",true,false).text == "1", "Ledger shows installed plank")
    await keypress(KEY_ESCAPE)
    await tap(game.find_child("Suspend",true,false))
    check(order.text == "Resume" and not order.disabled and bar.value == 1, "Suspension retains materials")
    await tap(order)
    for i in range(400):
        if bar.value == 3: break
        await create_timer(.05).timeout
    check(bar.value == 3 and site2.position == anchor, "Bakery 2 completed at original pivot")
    await shot("Bakery")
    await tap(game.find_child("Buildings",true,false))
    await tap(hud.get_node("Dialog").find_child("Plot1",true,false))
    var carrier = null
    for i in range(220):
        for person in workers:
            if person.get_node("Walk").frame_coords.y == 2 and person.position.x > 2 and person.position.z < 0:
                carrier = person.get_node("Walk")
        if carrier != null: break
        await create_timer(.04).timeout
    check(carrier != null and not carrier.flip_h and carrier.texture.resource_path.ends_with("MartaToward.png"), "Down-right even on negative Z route")
    await shot("Gate")
    for notch in range(6): click(Vector2(600,300),zoom_out)
    await create_timer(.6).timeout
    check_projection(camera)
    for i in range(50):
        if bar.value >= 1: break
        await create_timer(.05).timeout
    check(bar.value >= 1, "First bakery receives plank")
    await keypress(KEY_ESCAPE)
    await tap(hud.get_node("Dialog").find_child("Reset",true,false))
    await tap(hud.get_node("Dialog").find_child("Confirm",true,false))
    await process_frame
    check(bar.value == 0 and order.text == "Priority", "Confirmed reset")
    await tap(settings)
    await tap(hud.get_node("Dialog").find_child("reduceMotion",true,false))
    await keypress(KEY_ESCAPE)
    splash = spray.get_instance_transform(1)
    stopped = worker.position
    await create_timer(.25).timeout
    check(splash == spray.get_instance_transform(1) and worker.position != stopped, "Reduced motion leaves work running")
    if not restore_motion:
        await tap(settings)
        await tap(hud.get_node("Dialog").find_child("reduceMotion",true,false))
        await keypress(KEY_ESCAPE)
    print("Interaction failures: ",errors)
    quit(errors)
