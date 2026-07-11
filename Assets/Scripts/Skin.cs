using UnityEngine;
[System.Serializable]
public class Skin
{
    public string skinName;
    public int price;
    public bool isOwned;
    public Sprite skinSprite; // Add a sprite reference

    public Skin(string name, int price, bool owned, Sprite sprite)
    {
        this.skinName = name;
        this.price = price;
        this.isOwned = owned;
        this.skinSprite = sprite;
    }
}
