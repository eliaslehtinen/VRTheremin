extends Node

@onready var osc_client = $OSCClient
@onready var volume_slider = $MarginContainer/HBoxContainer/Volume/VSlider
@onready var volume_value_label = $MarginContainer/HBoxContainer/Volume/SliderValue
@onready var volume_result_label = $MarginContainer/HBoxContainer/Volume/Result
@onready var pitch_slider = $MarginContainer/HBoxContainer/Pitch/VSlider
@onready var pitch_value_label = $MarginContainer/HBoxContainer/Pitch/SliderValue
@onready var pitch_result_label = $MarginContainer/HBoxContainer/Pitch/Result
@onready var corrected_pitch_label = $MarginContainer/HBoxContainer/Note/SliderValue
@onready var note_label = $MarginContainer/HBoxContainer/Note/Result
@onready var note_slider = $MarginContainer/HBoxContainer/Note/VSlider
@onready var smallest_offset_label = $MarginContainer/HBoxContainer/Debug/SmallestOffset
@onready var autotune_scale_label = $MarginContainer/HBoxContainer/AutotuneScale/AutotuneScale
@onready var frequency_range_label = $MarginContainer/HBoxContainer/MaximumFrequency/SliderValue
var powered_on = false
var note = {
	"C1": 32.70,
	"C#1": 34.65,
	"D1": 36.71,
	"D#1": 38.89,
	"E1": 41.20,
	"F1": 43.65,
	"F#1": 46.25,
	"G1": 49.00,
	"G#1": 51.91,
	"A1": 55.00,
	"A#1": 58.27,
	"B1": 61.74,
	"C2": 32.70 * 2,
	"C#2": 34.65 * 2,
	"D2": 36.71 * 2,
	"D#2": 38.89 * 2,
	"E2": 41.20 * 2,
	"F2": 43.65 * 2,
	"F#2": 46.25 * 2,
	"G2": 49.00 * 2,
	"G#2": 51.91 * 2,
	"A2": 55.00 * 2,
	"A#2": 58.27 * 2,
	"B2": 61.74 * 2,
	"C3": 32.70 * 4,
	"C#3": 34.65 * 4,
	"D3": 36.71 * 4,
	"D#3": 38.89 * 4,
	"E3": 41.20 * 4,
	"F3": 43.65 * 4,
	"F#3": 46.25 * 4,
	"G3": 49.00 * 4,
	"G#3": 51.91 * 4,
	"A3": 55.00 * 4,
	"A#3": 58.27 * 4,
	"B3": 61.74 * 4,
	"C4": 32.70 * 8,
	"C#4": 34.65 * 8,
	"D4": 36.71 * 8,
	"D#4": 38.89 * 8,
	"E4": 41.20 * 8,
	"F4": 43.65 * 8,
	"F#4": 46.25 * 8,
	"G4": 49.00 * 8,
	"G#4": 51.91 * 8,
	"A4": 55.00 * 8,
	"A#4": 58.27 * 8,
	"B4": 61.74 * 8,
	"C5": 32.70 * 16,
	"C#5": 34.65 * 16,
	"D5": 36.71 * 16,
	"D#5": 38.89 * 16,
	"E5": 41.20 * 16,
	"F5": 43.65 * 16,
	"F#5": 46.25 * 16,
	"G5": 49.00 * 16,
	"G#5": 51.91 * 16,
	"A5": 55.00 * 16,
	"A#5": 58.27 * 16,
	"B5": 61.74 * 16,
	"C6": 32.70 * 32,
	"C#6": 34.65 * 32,
	"D6": 36.71 * 32,
	"D#6": 38.89 * 32,
	"E6": 41.20 * 32,
	"F6": 43.65 * 32,
	"F#6": 46.25 * 32,
	"G6": 49.00 * 32,
	"G#6": 51.91 * 32,
	"A6": 55.00 * 32,
	"A#6": 58.27 * 32,
	"B6": 61.74 * 32,
	"C7": 32.70 * 64,
	"C#7": 34.65 * 64,
	"D7": 36.71 * 64,
	"D#7": 38.89 * 64,
	"E7": 41.20 * 64,
	"F7": 43.65 * 64,
	"F#7": 46.25 * 64,
	"G7": 49.00 * 64,
	"G#7": 51.91 * 64,
	"A7": 55.00 * 64,
	"A#7": 58.27 * 64,
	"B7": 61.74 * 64,
}
var scale = ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"]


# Called on each frame
func _process(_delta):
	var volume_value = volume_slider.value
	volume_value_label.text = "%.2f" % volume_value
	osc_client.send_message("/theremin/volume/distance", [volume_value])
	var pitch_value = pitch_slider.value
	pitch_value_label.text = "%.2f" % pitch_value
	osc_client.send_message("/theremin/pitch/distance", [pitch_value])


func _on_power_button_pressed():
	powered_on = not powered_on
	osc_client.send_message("/theremin/power", [powered_on as int])


func _on_osc_server_message_received(address, value, _time):
	match address:
		"/output/volume":
			volume_result_label.text = "%.2f" % value
		"/output/pitch":
			pitch_result_label.text = "%.2f" % value
		"/output/pitch/corrected":
			print("Start")
			corrected_pitch_label.text = "%.2f" % value
			var offset
			var smallest_offset = 100.0
			var closest_note = ""
			for key in note.keys():
				offset = abs(value - note[key])
				if offset < smallest_offset:
					smallest_offset = offset
					closest_note = key
			print("Success")
			note_label.text = closest_note
			smallest_offset_label.text = "Smallest offset: %.2f" % smallest_offset
			
			# Calculate note number from frequency:
			var note_number = 12 * log(value/440)/log(2)
			note_slider.value = note_number
		_:
			print("OSC Message with unknown address received by server. Address: " + address)


func _on_autotune_slider_value_changed(value):
	osc_client.send_message("/theremin/autotune/strength", [value])


func _on_scale_slider_value_changed(value):
	osc_client.send_message("/theremin/autotune/scale", [value])
	autotune_scale_label.text = scale[value - 1] + " Major"


func _on_toggle_chromatic_scale_toggled(toggled_on):
	osc_client.send_message("/theremin/autotune/chromatic", [toggled_on as int])


func _on_max_frequency_slider_value_changed(value):
	osc_client.send_message("/theremin/pitch/maximum", [value])
	frequency_range_label.text = "%.2f" % value
