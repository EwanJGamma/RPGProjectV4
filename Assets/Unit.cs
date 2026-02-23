using UnityEngine;

public class Unit : MonoBehaviour
{
    public string unitName;
    public int unitThreat;

    public int damage;
    public int maxHP;

    public int HP;
    public int SP;


    public bool TDmg(int damage)
    {
        HP -= damage;

        if (HP <= 0)
            return true;
            else
                return false;
    }
}
