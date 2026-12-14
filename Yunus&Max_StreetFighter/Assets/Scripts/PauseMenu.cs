using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] PlayerInput playerInput;

    private void Start()
    {
        pauseMenu.SetActive(false);
        
    }

    private void Update()
    {
        //if(playerInput.actions["Pause"].triggered)
        //{
        //    pauseMenu.SetActive(true);
        //    Time.timeScale = 0f;
        //}
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Option()
    {
        //Option Menu | Settings scene
    }

    public void Quit()
    {
        //Back to Main Menu | Selcet Player Scene
    }

}
