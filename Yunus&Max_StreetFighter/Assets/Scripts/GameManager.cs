using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public GameManager instance;

    [Header("Player Selection UI")]
    [SerializeField] GameObject playerSelection;

    [Header("Character Selection")]
    public List<GameObject> characters;
    [Space (20)]
     GameObject playerOneSelectedPrefab;
    [SerializeField] GameObject playerOne;
    [SerializeField] bool readyPlayerOne;
    [Space (20)]
    GameObject playerTwoSelectedPrefab;
    [SerializeField] GameObject playerTwo;
    [SerializeField] bool readyPlayerTwo;

    [Header("Player Spawn")]
    [SerializeField] Transform playerOneSpawn;
    [SerializeField] Transform playerTwoSpawn;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        readyPlayerOne = false;
        readyPlayerTwo = false;
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (readyPlayerOne == true && readyPlayerTwo == true)
        {
            float distancePlayerOne = playerTwo.transform.position.x - playerOne.transform.position.x;
            float distancePlayerTwo = playerTwo.transform.position.x - playerOne.transform.position.x;
            if(distancePlayerOne < 0)
            {
                playerOne.transform.localScale = new Vector3(-1, 1, 1);
                Debug.Log("Player One" + distancePlayerOne);
            }
            else
            {
                playerOne.transform.localScale = new Vector3(1, 1, 1);
                Debug.Log("Player One" + distancePlayerOne);
            }

            if(distancePlayerTwo > 0)
            {
                playerTwo.transform.localScale = new Vector3(-1, 1, 1);
                Debug.Log("Player Two" + distancePlayerTwo);
            }
            else
            {
                playerTwo.transform.localScale = new Vector3(1, 1, 1);
                Debug.Log("Player Two" + distancePlayerTwo);
            }
        }

    }

    public void spawnPlayerOne(int index)
    {
        playerOneSelectedPrefab = characters[index];
        readyPlayerOne = true;
        if(readyPlayerOne == true && readyPlayerTwo == true)
        {
            spawnPlayers();
        }
    }

    public void spawnPlayerTwo(int index)
    {
        playerTwoSelectedPrefab = characters[index];
        readyPlayerTwo = true;
        if (readyPlayerOne == true && readyPlayerTwo == true)
        {
            spawnPlayers();
        }
    }

    void spawnPlayers()
    {
       playerOne = Instantiate(playerOneSelectedPrefab, playerOneSpawn.position, transform.rotation);
       playerTwo = Instantiate(playerTwoSelectedPrefab, playerTwoSpawn.position, transform.rotation);
       
       playerSelection.SetActive(false);
       Time.timeScale = 1f;
    }
}
