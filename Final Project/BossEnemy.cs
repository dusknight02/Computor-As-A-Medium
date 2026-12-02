using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEnemy : MonoBehaviour
{
    public GameObject explosionPrefab;
    private GameManager gameManager;
    private int bossHealth = 5;
    private bool isDead;
   
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if(whatDidIHit.tag == "Weapons")
        {
            gameManager.AddScore(3);
            bossHealth--;
            if(bossHealth == 0 && !isDead)
            {
                isDead = true;
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                gameManager.AddScore(10);
                Destroy(this.gameObject);
                gameManager.GameWin();
            }
        }
    }
}
