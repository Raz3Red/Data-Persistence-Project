using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnterName : MonoBehaviour
{
    public string playerName;
    public string saveName;

    public Text inputText;
    public Text loadName;

    public GameObject playName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerName = PlayerPrefs.GetString("name");
        loadName.text = playerName;
    }

    public void SetName()
    {
        saveName =  inputText.text;
        PlayerPrefs.SetString("name", saveName);
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        playName.gameObject.SetActive(true);
    }
}
