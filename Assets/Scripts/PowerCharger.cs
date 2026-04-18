using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerCharger : PowerBase
{
    public PowerLevel powerLevel;
    public override void OnCollisionEnter(Collision collision)
    {
        base.OnCollisionEnter(collision);
        if(collision.gameObject.CompareTag("PowerCore"))
        {
            PowerCore powerCore = collision.gameObject.GetComponent<PowerCore>();

            powerLevel.Apply(collision);
            collision.gameObject.GetComponent<PowerCore>().ChangeColor();
        }
    }
}
