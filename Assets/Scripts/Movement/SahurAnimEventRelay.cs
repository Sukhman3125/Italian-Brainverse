using UnityEngine;

public class SahurAnimEventRelay : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Tung_Tung_Sahur_Action playerAction;
    public void handleAttack()
    {
        playerAction.setAttackState();
    }
}
