using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public enum CombatState {NULL, START, PTURN, ETURN, VICTORY, DEFEAT }
//This holds the states we'll be using during the battle so the script knows what it should do next based on the actions taken by the player or enemy.



public class CombatSystem : MonoBehaviour
{
    //This is the combat script, it handles all the stuff we need for setting up combat and making it run smoothly. Including the UI.
    public GameObject playerCombatPrefab;
    public GameObject enemyCombatPrefab;
    public GameObject Guardsman;
    public GameObject RagingTiger;
    public GameObject DivineGeneral;
    public CombatState state;
    public GameObject playerHUD;
    public HPSPManagement hpspManagement;
    public Unit Unit;
    public playerHUD PlayerHUD;
    public int sceneBuildIndex;
    public EnemyDestroyed enemyDestroyed;
    public EnemyHandler enemyHandler;

    //This sends the information of the combat stations to the script so we can always put the Player / Enemy in the right place.
    public Transform playerCombatStation;
    public Transform enemyCombatStation;

    //These are the Player and Enemy units and hold all the stats like health, damage and attack.
    Unit playerUnit;
    Unit enemyUnit;

    public Text dialogueText;
    //The dialogue that appears at the top of the screen

    public bool inCombat;

    void Start()
    {
        state = CombatState.START;
        StartCoroutine(CombatSetup());
        //This makes the Combat system flow as turn based, Setting the state to combat start
    }

   

    IEnumerator CombatSetup()
    {
        GameObject playerCombatGO = Instantiate(playerCombatPrefab, playerCombatStation);
        playerUnit = playerCombatGO.GetComponent<Unit>();

        GameObject enemyCombatGO = Instantiate(enemyCombatPrefab, enemyCombatStation);
        enemyUnit = enemyCombatGO.GetComponent<Unit>();

        dialogueText.text = "The " + enemyUnit.unitName + " draw's closer...";

        yield return new WaitForSeconds(2f);

        state = CombatState.PTURN;

       
    }

    void PTURN()
    {
        dialogueText.text = "What will " + playerUnit.unitName + " do...?";
    }

    IEnumerator PAttack()
    {


        //Attacks the Enemy
        bool isDead = enemyUnit.TDmg(playerUnit.damage);
        dialogueText.text = "You Strike the " + enemyUnit.unitName + " for " + playerUnit.damage + " damage!";
        yield return new WaitForSeconds(2f);
        //Is the enemy dead now?
        if (isDead)
        {
            dialogueText.text = "You have defeated the " + enemyUnit.unitName + "!";
            yield return new WaitForSeconds(2f);
            state = CombatState.VICTORY;
            EndCombat();
        }
        else
        {
            state = CombatState.ETURN;
            StartCoroutine(EAttack());
        }

        IEnumerator EAttack()
        {
            dialogueText.text = "The " + enemyUnit.unitName + " strikes...";

            yield return new WaitForSeconds(2f);

            bool isDead = playerUnit.TDmg(enemyUnit.damage);
            PlayerHUD.SetHP(playerUnit.HP);

            yield return new WaitForSeconds(2f);

            if (isDead)
            {
                state = CombatState.DEFEAT;
                EndCombat();
            }
            else
            {
                state = CombatState.PTURN;
                PTURN();
            }
            
        }

        void EndCombat()
        {
            if (state == CombatState.VICTORY)
            {
                EnemyHandler.guardsman1 = true;
                SceneManager.LoadScene(0);
            }
            else if (state == CombatState.DEFEAT)
            {
                dialogueText.text = "You have been defeated by the " + enemyUnit.unitName + "...";

                
            }
        }
    }

    public void OnAttackButton()
    {
        if (state != CombatState.PTURN)
            return;
        if (state == CombatState.PTURN)
        StartCoroutine(PAttack());
    }


}
