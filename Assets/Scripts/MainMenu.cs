using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public GameObject store;
    public GameObject menu;

    public void play()
    {
        SceneManager.LoadScene(1);
    }

    public void Store()
    {
        store.SetActive(true);
        menu.SetActive(false);
    }

    public void quit()
    {
        Application.Quit();
    }

    public void exit()
    {
        store.SetActive(false);
        menu.SetActive(true);
    }
}
