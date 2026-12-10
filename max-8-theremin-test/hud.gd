extends CanvasLayer

func update_coords(position: Vector3):
	$VBoxContainer/XLabel.text = "X: %.1f" % position.x
	$VBoxContainer/YLabel.text = "Y: %.1f" % position.y
	$VBoxContainer/ZLabel.text = "Z: %.1f" % position.z
