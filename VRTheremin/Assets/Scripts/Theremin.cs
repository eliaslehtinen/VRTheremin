using UnityEngine;

public class Theremin : MonoBehaviour
{
    public GameObject rightHand;
    public GameObject leftHand;
    public GameObject volumeAntenna;
    public GameObject pitchAntenna;
    private Collider volumeAntennaCollider;
    private Collider pitchAntennaCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        volumeAntennaCollider = volumeAntenna.GetComponent<Collider>();
        pitchAntennaCollider = pitchAntenna.GetComponent<Collider>();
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

        Debug.Log("Volume distance: " + volumeDistance);
        Debug.Log("Pitch distance: " + pitchDistance);
    }
}
