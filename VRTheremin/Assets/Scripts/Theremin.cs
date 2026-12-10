using TMPro;
using Unity.VRTemplate;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

[RequireComponent(typeof(OSCClient))]
public class Theremin : MonoBehaviour
{
    public GameObject rightHand;
    public GameObject leftHand;
    public GameObject volumeAntenna;
    public GameObject pitchAntenna;
    public TextMeshPro autotuneScaleText;
    public TextMeshPro autotuneStrengthText;
    public TextMeshPro maximumFrequencyText;
    public GameObject powerButton;
    public Material powerOnMaterial;
    public Material powerOffMaterial;
    private Collider volumeAntennaCollider;
    private Collider pitchAntennaCollider;
    private OSCClient oscClient;
    private XRInputButtonReader thereminToggleInput;
    private bool thereminIsOn = false;
    private bool useChromaticScale = false;
    private const float minFrequencyRange = 800.0f;
    private const float maxFrequencyRange = 4000.0f;
    private int selectedBaseNote = 1;
    private string[] notes = new string[] { "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volumeAntennaCollider = volumeAntenna.GetComponent<Collider>();
        pitchAntennaCollider = pitchAntenna.GetComponent<Collider>();
        oscClient = this.GetComponent<OSCClient>();
        thereminToggleInput = new XRInputButtonReader("Activate");
    }

    // Update is called once per frame
    void Update()
    {
        // Calculate distance between volumeAntenna and left hand position
        Vector3 leftHandPosition = leftHand.transform.position;
        Vector3 volumeAntennaClosestPoint = volumeAntennaCollider.ClosestPoint(leftHandPosition);
        float volumeDistance = Vector3.Distance(leftHandPosition, volumeAntennaClosestPoint);

        // Calculate distance between pitchAntenna and right hand
        Vector3 rightHandPosition = rightHand.transform.position;
        Vector3 pitchAntennaClosestPoint = pitchAntennaCollider.ClosestPoint(rightHandPosition);
        float pitchDistance = Vector3.Distance(rightHandPosition, pitchAntennaClosestPoint);

        //Debug.Log("Volume distance: " + volumeDistance);
        //Debug.Log("Pitch distance: " + pitchDistance);
        if (thereminIsOn)
        {
            oscClient.SendOSCMessage("/theremin/volume/distance", new OSCArgument(volumeDistance)); // Send distance to volume antenna
            oscClient.SendOSCMessage("/theremin/pitch/distance", new OSCArgument(pitchDistance)); // Send distance to pitch antenna
        }
    }

    public void ToggleTheremin()
    {
        Debug.Log("Toggle theremin!");
        thereminIsOn = !thereminIsOn;
        oscClient.SendOSCMessage("/theremin/power", new OSCArgument(thereminIsOn));
        if (thereminIsOn)
        {
            powerButton.GetComponent<MeshRenderer>().material = powerOnMaterial;
        } else
        {
            powerButton.GetComponent<MeshRenderer>().material = powerOffMaterial;
        }
    }

    /// <summary>
    /// Sets the frequency range of the theremin by adjusting maximum frequency.
    /// (Mimimum frequency is always 0.)
    /// </summary>
    /// <param name="maxFrequency">Maximum frequency in Hz</param>
    public void SetMaxFrequency(float maxFrequency)
    {
        Debug.Log("SetMaxFrequency: " + maxFrequency);
        oscClient.SendOSCMessage("/theremin/pitch/maximum", new OSCArgument(maxFrequency));
        SetSelectedMaximumFrequencyText(((int) maxFrequency).ToString());
    }

    /// <summary>
    /// Handles turning of the max frequency knob
    /// </summary>
    /// <param name="value">Value of the knob (between 0 and 1)</param>
    public void OnFrequencyKnobTurned(float value)
    {
        SetMaxFrequency(Mathf.Lerp(minFrequencyRange, maxFrequencyRange, value));
    }

    /// <summary>
    /// Sets how much autotune there is
    /// </summary>
    /// <param name="autotuneStrength">Integer between 0 and 255. 0 = no autotune, 255 = max autotune</param>
    public void SetAutotuneStrength(int autotuneStrength)
    {
        Debug.Log("SetAutotuneStrength: " + autotuneStrength);
        oscClient.SendOSCMessage("/theremin/autotune/strength", new OSCArgument(autotuneStrength));
        SetSelectedAutotuneStrengthText(autotuneStrength.ToString());
    }

    public void OnAutotuneKnobTurned(float value)
    {
        SetAutotuneStrength(Mathf.RoundToInt(Mathf.Lerp(0.0f, 255.0f, value)));
    }

    /// <summary>
    /// Toggles between diatonic and chromatic scale for the autotune
    /// </summary>
    public void ToggleChromaticScale()
    {
        useChromaticScale = !useChromaticScale;
        oscClient.SendOSCMessage("/theremin/autotune/chromatic", new OSCArgument(useChromaticScale));
        Debug.Log("Chromatic scale selected: " + useChromaticScale);
        if (useChromaticScale)
        {
            SetSelectedScaleDisplayText("Chromatic");
        } else
        {
            SetSelectedScaleDisplayText(notes[selectedBaseNote - 1] + " Major");
        }
    }

    /// <summary>
    /// Sets the base note if diatonic scale is used.
    /// Resulting scale:  1 = C Major, 2 = C# Major, ... , 12 = B Major
    /// </summary>
    /// <param name="note">Integer between 1 and 12 (for the 12 notes)</param>
    public void SetDiatonicScaleBaseNote(int note)
    {
        selectedBaseNote = note;
        Debug.Log("SetDiatonicScaleBaseNote: " +  note);
        oscClient.SendOSCMessage("/theremin/autotune/scale", new OSCArgument(note));
        if (!useChromaticScale)
        {
            SetSelectedScaleDisplayText(notes[selectedBaseNote - 1] + " Major");
        }
    }

    public void OnDiatonicScaleKnobTurned(float value)
    {
        SetDiatonicScaleBaseNote(Mathf.RoundToInt(Mathf.Lerp(1, 12, value)));
    }

    public void SetSelectedScaleDisplayText(string text)
    {
        autotuneScaleText.text = "Scale\n" + text;
    }

    public void SetSelectedMaximumFrequencyText(string text)
    {
        maximumFrequencyText.text = "Max frequency\n" + text;
    }

    public void SetSelectedAutotuneStrengthText(string text)
    {
        autotuneStrengthText.text = "Autotune\n" + text;
    }
}
