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
    await tap(modal.find_child("Back",true,false))
    check(root.gui_get_focus_owner() == title.get_node("Settings"), "Restore title focus")
    check(worker.position.x == 0, "No work behind title")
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
    await tap(pause)
    var pose = sprite.frame_coords
    var stopped = worker.position
    await tap(settings)
    await shot("Options")
    await tap(hud.get_node("Dialog").find_child("Reset",true,false))
    await tap(hud.get_node("Dialog").find_child("Back",true,false))
    check(worker.position == stopped and sprite.frame_coords == pose and pause.text == "Resume", "Paused reset cancellation")
    check(sprite.flip_h and sprite.texture.resource_path.ends_with("MartaAway.png"), "Northwest from mill")
    await shot("Settlement")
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
    for row in [1,2]:
        var poses = {}
        var captured = false
        for i in range(500):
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
    for i in range(220):
        if sprite.frame_coords.y == 2 and worker.position.x > 2 and worker.position.z < 0: break
        await create_timer(.04).timeout
    check(worker.position.z < 0 and not sprite.flip_h and sprite.texture.resource_path.ends_with("MartaToward.png"), "Down-right even on negative Z route")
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
    print("Interaction failures: ",errors)
    quit(errors)
