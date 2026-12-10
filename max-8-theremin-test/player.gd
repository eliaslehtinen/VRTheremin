extends CharacterBody3D

@onready var camera_holder = $CameraHolder
@export var default_speed = 10
@export var faster_speed = 16
@export var sensitivity = 0.05
var target_velocity = Vector3.ZERO

func _ready():
	Input.mouse_mode = Input.MOUSE_MODE_CAPTURED

func _physics_process(_delta):
	if Input.is_action_pressed("exit"):
		get_tree().quit()
	
	var direction = Vector3.ZERO
	var speed = 0
	if Input.is_action_pressed("faster"):
		speed = faster_speed
	else:
		speed = default_speed
	
	if Input.is_action_pressed("forward"):
		direction.z -= 1
	if Input.is_action_pressed("backward"):
		direction.z += 1
	if Input.is_action_pressed("left"):
		direction.x -= 1
	if Input.is_action_pressed("right"):
		direction.x += 1
	if Input.is_action_pressed("up"):
		direction.y += 1
	if Input.is_action_pressed("down"):
		direction.y -= 1
	
	if direction != Vector3.ZERO:
		direction = direction.normalized()
		direction = transform.basis * direction
		target_velocity.x = direction.x * speed
		target_velocity.y = direction.y * speed
		target_velocity.z = direction.z * speed
		self.velocity = target_velocity
		move_and_slide()

func _unhandled_input(event):
	if event is InputEventMouseMotion:
		rotate_y(deg_to_rad(-event.screen_relative.x * sensitivity))
		camera_holder.rotate_x(deg_to_rad(-event.screen_relative.y * sensitivity))
		camera_holder.rotation.x = clampf(camera_holder.rotation.x, deg_to_rad(-90), deg_to_rad(90))
