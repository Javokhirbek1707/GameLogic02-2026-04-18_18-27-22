using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class ChangeParentTrigger : MonoBehaviour
{
    public CinemachineVirtualCamera virtualCam;
    private Cinemachine3rdPersonFollow _cinemachine3rdPersonFollow;
    private Vector3 vCamDamping;
    private Vector3 elevatorVCamDamping;
    private float vCamDistance;
    [SerializeField]
    private float elevatorVCamDistance;

    private void Start()
    {
        _cinemachine3rdPersonFollow = virtualCam.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        vCamDamping = _cinemachine3rdPersonFollow.Damping;
        elevatorVCamDamping = new Vector3(vCamDamping.x,0,vCamDamping.z);
        vCamDistance = _cinemachine3rdPersonFollow.CameraDistance;
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("PLayer"))
        {
            other.transform.SetParent(transform);
            _cinemachine3rdPersonFollow.Damping = elevatorVCamDamping;
            _cinemachine3rdPersonFollow.CameraDistance = elevatorVCamDistance;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("PLayer"))
        {
            other.transform.SetParent(null);
            _cinemachine3rdPersonFollow.Damping = vCamDamping;
            _cinemachine3rdPersonFollow.CameraDistance = vCamDistance;
        }
    }
}
