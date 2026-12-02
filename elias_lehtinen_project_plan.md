# Unity

- VR Game with basic hand controls

- Theremin model with separate parts
  - Find shortest line between closest hand and antenna

https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/collider/closestpoint

- If time: Rotatable dials for settings

- OSC over UDP implementation
  - OSC Bundle (https://opensoundcontrol.stanford.edu/spec-1_0.html):

  - /antenna/volume <distance>

  - /antenna/pitch <distance>

  - /autotune/strength <amount>

  - /autotune/chromatic <1/0> (Chromatic or diatonic scale)

  - /autotune/diatonicScale <1-12> (like C/Am)

  - If time: Effects etc.

# Max

- Oscillator controlled by Volume and Pitch
  - (roughly **C2 to C7** , or **~65 Hz to ~2,093 Hz** )

- Autotune
  - [retune~]

  - 0: Raw frequency by hand position

  - 255: Snap from note to note

  - Selection between chromatic and diatonic

  - Scale selection
