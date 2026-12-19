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

func exercise():
    change_scene_to_file("res://Valley.tscn")
    await scene_changed
    await process_frame
    var hud = current_scene.get_node("CanvasLayer")
    var orders = hud.get_children().filter(func(node): return node is Button and "Bakery" in node.text)
    check(orders.size() == 2, "Two plots")
    if orders.size() != 2:
        quit(1)
        return
    var camera = root.get_camera_3d()
    var worker = current_scene.get_node("Marta")
    var follow = hud.get_children().filter(func(node): return node is Button and node.text == "Follow")[0]
    for level in range(3):
        var point = camera.unproject_position(worker.position + Vector3.UP * .55)
        click(point)
        await RenderingServer.frame_post_draw
        await RenderingServer.frame_post_draw
        check(follow.text == "Release", "Pick moving porter at scale " + str(level))
        if level == 1: await shot("Neighbourhood")
        if level < 2:
            for notch in range(3): click(Vector2(600,300), MOUSE_BUTTON_WHEEL_UP)
            await create_timer(.48).timeout
            click(Vector2(390,680))
            await process_frame
    click(Vector2(1190,38))
    await create_timer(.5).timeout
    click(Vector2(1020,680))
    click(Vector2(970,36))
    await create_timer(0.35).timeout
    check("Priority" in orders[1].text, "Order second bakery first")
    await shot("Settlement")
    var samples = []
    for i in range(90):
        if i % 12 == 0:
            click(Vector2(600,300), MOUSE_BUTTON_WHEEL_UP)
        var before = Time.get_ticks_usec()
        await process_frame
        samples.append((Time.get_ticks_usec()-before)/1000.0)
    samples.sort()
    print("Zoom frame ms median, p95, max ",samples[45]," ",samples[85]," ",samples[89])
    check(camera.size < 8, "Camera zoom")
    click(Vector2(390,680))
    await create_timer(0.5).timeout
    await shot("Follow")
    click(Vector2(1055,36))
    await create_timer(0.6).timeout
    for i in range(260):
        if "1/3" in orders[1].text: break
        await create_timer(.05).timeout
    check("1/3" in orders[1].text and "0/3" in orders[0].text, "Plank allocation")
    await shot("Foundation")
    click(Vector2(450,38))
    click(Vector2(1210,680))
    await create_timer(.3).timeout
    check("Resume" in orders[1].text, "Cancel and keep installed plank")
    click(Vector2(1020,680))
    click(Vector2(450,38))
    for i in range(300):
        if "3/3" in orders[1].text: break
        await create_timer(.05).timeout
    check("3/3" in orders[1].text, "Second bakery completed")
    await shot("Bakery")
    quit(errors)
