using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Item : ScriptableObject
{
    [SerializeField] private Sprite icon;
    [SerializeField] private int stackSize = 0;
    private SlotScript slot;
    public Sprite MyIcon
    {
        get
        {
            return icon;
        }
    }
    public int StackSize
    {
        get
        {
            return stackSize;
        }
    }
    public SlotScript MySlot
    {
        get
        {
            return slot;
        }
        set
        {
            slot = value;
        }
    }

    //Call this to remove an item after use
    public void Remove()
    {
        if (MySlot != null)
        {
            MySlot.RemoveItem(this);
        }
    }
}
