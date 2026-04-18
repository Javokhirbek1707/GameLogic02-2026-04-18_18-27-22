using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    private bool _isOpen;
    private Animator _anim;

    public bool isLocked;

    private void Start()
    {
        _anim = GetComponent<Animator>();
    }

    public void Interact()
    {
        if (!isLocked)
        {
            _isOpen = !_isOpen;
            _anim.SetBool(name: "IsOpen", _isOpen);

            if(TryGetComponent<SpawnLoot>(out SpawnLoot spawnLoot))
            {
                spawnLoot.isSpawned = true;
            }
        }

    }

    public void Activate(bool isActivated)
    {

    }
}
