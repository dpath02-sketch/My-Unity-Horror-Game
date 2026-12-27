using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemCampfire : Item //TODO hate subclasses >:(
{
    public override void Use()
    {
        player.SetHunger(player.GetHunger() + 45);
        if (player.GetHunger() > 60)
        {
            player.SetHunger(60);
        } //TODO Potential need for re-iterating OnDestroy code here
        Destroy(gameObject);
    }
}
