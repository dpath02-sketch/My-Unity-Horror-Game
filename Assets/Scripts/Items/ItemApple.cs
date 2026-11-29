using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemApple : Item //TODO hate subclasses >:(
{
    public override void Use()
    {
        player.SetHunger(player.GetHunger() + 45);
        if (player.GetHunger() > 60)
        {
            player.SetHunger(60);
        }
        player.SetItem(null);
        for (int i = 0; i < safety.Count; i += 1)
        {
            safety[i].GetItems().Remove(this);
        }
        Destroy(gameObject);
    }
}
