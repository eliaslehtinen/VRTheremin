using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Readers;

[RequireComponent(typeof(OSCClient))]
public class Theremin : MonoBehaviour
{
    public GameObject rightHand;
    public GameObject leftHand;
    public GameObject volumeAntenna;
    public GameObject pitchAntenna;
    private Collider volumeAntennaCollider;
    private Collider pitchAntennaCollider;
    private OSCClient oscClient;
    XRInputButtonReader thereminToggleInput;
    private bool thereminIsOn = false;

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
        float thereminPower = 1;
        if (thereminIsOn)
        {
            thereminPower = 0;
        }
        oscClient.SendOSCMessage("/theremin/power", new float[1] { thereminPower });
        Debug.Log("Theremin power set: " + thereminPower);
        thereminIsOn = !thereminIsOn;
        Debug.Log("Theremin is now on: " + thereminIsOn);
    }
}
