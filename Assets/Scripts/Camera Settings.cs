using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSettings : MonoBehaviour
{
    Cinemachine.CinemachineFreeLook thirdPersonCamera;
    // Start is called before the first frame update
    void Start()
    {
        thirdPersonCamera = gameObject.GetComponent<Cinemachine.CinemachineFreeLook>();
    }

    // Update is called once per frame
    void Update()
    {
        thirdPersonCamera.m_Lens.FieldOfView = FieldOfView.FOV;
        thirdPersonCamera.m_XAxis.m_InvertInput = InvertXAxis.XAxisInverted;
        thirdPersonCamera.m_YAxis.m_InvertInput = InvertYAxis.YAxisInverted;
    }
}
