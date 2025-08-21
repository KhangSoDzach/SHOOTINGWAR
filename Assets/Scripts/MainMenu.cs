using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;
using System . IO ;
using System . Runtime . Serialization . Formatters . Binary ;

[ Serializable ]
class Data
{
    public float playerPositionX;
    public float playerPositionY;
    public float[] enemyPosX; 
    public float[] enemyPosY;
    public int[] enemyObject; // lưu số lượng địch
    public int[] healthBox; // lưu số lượng hộp máu
    public int[] trap; // lưu số lượng bẫy
    public float health;
    public float boss;
    public int scene;
}
public class MainMenu : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if(SceneManager.GetActiveScene().buildIndex == 0){
            InteractButton();
        }
        Resume();
    }

    public void PlayGame()
    {
        DeleteFile();
        GameObject.Find("LoadSystem").GetComponent<LoadScript>().ResetStatus();
        // Destroy(GameObject.Find("LoadSystem").GetComponent<LoadScript>());
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        Resume();
    }

    public void QuitGame()
    {
        Debug.Log("QUIT!");
        Application.Quit();
    }
    public void RePlay()
    {
        DeleteFile();
        GameObject.Find("LoadSystem").GetComponent<LoadScript>().ResetStatus();
        // Destroy(GameObject.Find("LoadSystem").GetComponent<LoadScript>());
        SceneManager.LoadScene(1);
    }
    public void Resume(){
        Time.timeScale = 1;
    }
    public void Pause(){
        Time.timeScale = 0;
    }
    public void Save(){
        string filename = Application . persistentDataPath + "/ playInfo . dat ";
        BinaryFormatter bf = new BinaryFormatter () ;
        FileStream file = File . Open ( filename , FileMode . OpenOrCreate );

        Data pd = new Data () ;
        pd.scene = SceneManager.GetActiveScene().buildIndex;
        Debug.Log(pd.scene);
        // điều kiện các cảnh khác trò chơi.
        if((SceneManager.GetActiveScene().buildIndex > 0) && (SceneManager.GetActiveScene().buildIndex < 4)){
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().update = true;
            pd.health = GameObject.FindGameObjectWithTag("Player").GetComponent<Player_Life>().health;
            pd.playerPositionX = GameObject.FindGameObjectWithTag("Player").transform.position.x;
            pd.playerPositionY = GameObject.FindGameObjectWithTag("Player").transform.position.y;
            pd.enemyObject = GameObject.Find("SaveItem").GetComponent<GameController>().checkDesE;
            pd.healthBox = GameObject.Find("SaveItem").GetComponent<GameController>().checkDesB;
            pd.trap = GameObject.Find("SaveItem").GetComponent<GameController>().checkDesT;
            pd.enemyPosX = new float[pd.enemyObject.Length]; 
            pd.enemyPosY = new float[pd.enemyObject.Length];
            for(int i = 0; i < GameObject.Find("SaveItem").GetComponent<GameController>().checkDesE.Length; i++){
                if(GameObject.Find("SaveItem").GetComponent<GameController>().checkDesE[i] == 0){
                    pd.enemyPosX[i] = GameObject.Find("SaveItem").GetComponent<GameController>().enemy[i].transform.position.x;
                    pd.enemyPosY[i] = GameObject.Find("SaveItem").GetComponent<GameController>().enemy[i].transform.position.y;
                }
            }
            if(SceneManager.GetActiveScene().buildIndex == 3){ // Cảnh boss
                // if()
                if(GameObject.Find("SaveItem").GetComponent<GameController>().checkDesE[0] != null){
                    pd.boss = GameObject.Find("Boss").GetComponent<Boss>().health ;
                }
                else{
                    pd.boss = 0;
                }
                
            }
        }
        
        bf . Serialize ( file , pd );
        file . Close () ;
        // StartCoroutine(ChangeLevel());
        SceneManager.LoadScene(0);
    }
    public void Load(){
        string filename = Application . persistentDataPath + "/ playInfo . dat ";
        // StartCoroutine(ChangeLevel());
        // Debug.Log("23");
        if ( File . Exists ( filename ) )
        {
            BinaryFormatter bf = new BinaryFormatter () ;
            FileStream file = File . Open ( filename , FileMode . Open ) ;
            Data pd = ( Data ) bf . Deserialize ( file ) ;
            file . Close () ;
            DeleteFile();
            // GameObject.Find("LoadSystem").GetComponent<LoadScript>().update = false;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().scene = pd.scene;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().health = pd.health;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosX = pd.enemyPosX;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosY = pd.enemyPosY;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionX = pd.playerPositionX;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().playerPositionY = pd.playerPositionY;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyObject = pd.enemyObject;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().healthBox = pd.healthBox;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().trap = pd.trap;

            GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosX = pd.enemyPosX;
            GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosY = pd.enemyPosY;

            GameObject.Find("LoadSystem").GetComponent<LoadScript>().boss = 250;
            if(pd.scene == 3){
                GameObject.Find("LoadSystem").GetComponent<LoadScript>().boss = pd.boss;
            }
            SceneManager.LoadScene(pd.scene);
            Resume();
        }
    }
    public void ReturnMenu(){
        if(SceneManager.GetActiveScene().buildIndex == 4) DeleteFile();
        SceneManager.LoadScene(0);
    }

    void DeleteFile()
    {
        string filename = Application.persistentDataPath + "/ playInfo . dat ";
        // GameObject.Find("LoadSystem").GetComponent<LoadScript>().update = false;
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }
    }
    void InteractButton(){
        string filename = Application.persistentDataPath + "/ playInfo . dat ";
        if (File.Exists(filename) == false)
        {
            GameObject.Find("loadbutton").SetActive(false);
        }
        // Debug.Log(File.Exists(filename));
    }
}
