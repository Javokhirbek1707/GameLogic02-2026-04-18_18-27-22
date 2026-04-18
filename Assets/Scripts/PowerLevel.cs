using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "PowerLevels")]
public class PowerLevel : ScriptableObject
{
    public int amount;
    
    public void Apply(Collision collision)
    {
        collision.gameObject.GetComponent<PowerCore>().powerLevel += amount;
    }
}
