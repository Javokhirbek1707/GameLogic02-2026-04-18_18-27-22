using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootDrop : MonoBehaviour
{
    private Rigidbody _rb;

    [SerializeField]
    private float spawnStrengh = 5f;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _rb.AddForce(new Vector3(x: Random.Range(-2f, 2f), y: spawnStrengh, z: Random.Range(-2f, 2f)), ForceMode.Impulse);
        _rb.AddTorque(new Vector3(x: Random.Range(-1f, 1f), y: spawnStrengh, z: Random.Range(-1f, 1f)), ForceMode.Impulse);
    }
}
