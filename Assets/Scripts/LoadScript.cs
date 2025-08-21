using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.UI;
using System . IO ;
using System . Runtime . Serialization . Formatters . Binary ;
public class LoadScript : MonoBehaviour
{
    public float playerPositionX;
    public float playerPositionY;
    public float[] enemyPosX; 
    public float[] enemyPosY;
    public int[] enemyObject; // lưu số lượng địch
    public int[] healthBox; // lưu số lượng hộp máu
    public int[] trap; // lưu số lượng bẫy
    public float health;
    public float boss = 250; // Máu boss
    public int scene;
    public bool update = true;
    // bool reset = true;
    public static LoadScript control;
    // Start is called before the first frame update
    void Start()
    {
        boss = 250;
    }

    void Awake () {
        if ( control == null ) {
            DontDestroyOnLoad ( gameObject );
            control = this ;
        } else if ( control != this ){
            Destroy ( gameObject );
        }
    }
    // Update is called once per frame
    void Update()
    {
        
        // if(reset){
        //     if(SceneManager.GetActiveScene().buildIndex == 0){
        //         // ResetStatus();
        //     }
        //     reset = false;
        // }
    }
    public void ResetStatus(){
        playerPositionX = 14.61f;
        playerPositionY = 1;
        enemyPosX = null;
        enemyPosY = null;
        enemyObject = null;
        healthBox = null;
        trap = null;
        scene = 0;
        health = 100;
        boss = 250;
        update = true;
    }
    // public void Load(){
    //     string filename = Application . persistentDataPath + "/ playInfo . dat ";
    //     // StartCoroutine(ChangeLevel());
    //     // Debug.Log("23");
    //     if ( File . Exists ( filename ) )
    //     {
    //         BinaryFormatter bf = new BinaryFormatter () ;
    //         FileStream file = File . Open ( filename , FileMode . Open ) ;
    //         Data pd = ( Data ) bf . Deserialize ( file ) ;
    //         file . Close () ;
    //         DeleteFile();
    //         update = false;
    //         SceneManager.LoadScene(pd.scene);
    //         scene = pd.scene;
    //         health = pd.health;
    //         healthBox = pd.healthBox;
    //         trap = pd.trap;
    //         enemyObject = pd.enemyObject;
    //         enemyPosX = pd.enemyPosX;
    //         enemyPosY = pd.enemyPosY;
    //         if(pd.scene == 3){ // boss
    //             boss = pd.boss;
    //         }
    //     }
    // }
    void DeleteFile()
    {
        string filename = Application.persistentDataPath + "/ playInfo . dat ";
        if (File.Exists(filename))
        {
            File.Delete(filename);
        }
    }
}
