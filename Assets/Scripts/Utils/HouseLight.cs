using UnityEngine;

public class HouseLight : MonoBehaviour
{
    public SpriteRenderer houseSprite;
    public Sprite unlitSprite;
    public Sprite litSprite;

    private bool isLit = false;

    public void TurnOnLight()
    {
        if (isLit)
            return;

        isLit = true;
        houseSprite.sprite = litSprite;
    }
}
