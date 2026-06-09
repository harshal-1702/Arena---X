using UnityEngine;

public class CharacterInput : MonoBehaviour
{
    public TitanAbility titan;
    public LunaAbility luna;
    public BlazeAbility blaze;
    public VoidKnightAbility voidKnight;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (titan) titan.Use();

            if (luna) luna.Use();

            if (blaze) blaze.Use();

            if (voidKnight) voidKnight.Use();
        }
    }
}
