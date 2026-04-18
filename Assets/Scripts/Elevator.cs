using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Elevator : MonoBehaviour,IInteractable
{
    public Transform[] elevatorLevels;

    public float elevatorSpeed = 10f;

    public bool isPoweredUp;
    public bool isCalled;

    public int nextLevelIndex;
    private PlayerInput _playerInput;
    public GameObject elevatorUI;

    private void Awake()
    {
        _playerInput = GameObject.FindWithTag("Player").GetComponent<PlayerInput>();
        elevatorUI.SetActive(false);
    }

    private void Update()
    {
        if(isCalled)
        {
            float distance = Vector3.Distance(transform.position,elevatorLevels[nextLevelIndex].position);

            transform.position = Vector3.MoveTowards(transform.position,elevatorLevels[nextLevelIndex].position,Time.deltaTime * elevatorSpeed);

            if(distance == 0f)
            {
                isCalled = false;
                nextLevelIndex++;
                if(nextLevelIndex == elevatorLevels.Length)
                {
                    nextLevelIndex = 0;
                }
            }
        }
    }

    public void Interact()
    {
        if(isPoweredUp && !isCalled)
        {
            elevatorUI.SetActive (true);
            _playerInput.SwitchCurrentActionMap("UI");
        }
    }

    public void Activate(bool isActivated)
    {
        isPoweredUp = isActivated;
    }

    public void ChooseFloor(int floorValue)
    {
        if (isPoweredUp)
        {
            nextLevelIndex = floorValue;
            elevatorUI.SetActive(false);
            _playerInput.SwitchCurrentActionMap("Player");
            isCalled = true;
        }
        
    }
}
