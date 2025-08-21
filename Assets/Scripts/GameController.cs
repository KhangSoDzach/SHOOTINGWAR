using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] enemy;
    public GameObject[] boxItem;
    public GameObject[] trap;
    public int[] checkDesE;
    public int[] checkDesB;
    public int[] checkDesT;
    public int sizeE = 0;
    public int sizeB = 0;
    public int sizeT = 0;
    bool update = true;
    void Start()
    {
        foreach(GameObject i in enemy){
            sizeE+=1;
        }
        foreach(GameObject i in boxItem){
            sizeB+=1;
        }
        foreach(GameObject i in trap){
            sizeT+=1;
        }
        checkDesE = new int[sizeE];
        checkDesB = new int[sizeB];
        checkDesT = new int[sizeT];

    }

    // Update is called once per frame
    void Update()
    {
        if(update){
            if((GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyObject != null)
                && (GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyObject.Length == sizeE)){
                checkDesE = GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyObject;
            }
            if((GameObject.Find("LoadSystem").GetComponent<LoadScript>().healthBox != null)
                && (GameObject.Find("LoadSystem").GetComponent<LoadScript>().healthBox.Length == sizeB)){
                checkDesB = GameObject.Find("LoadSystem").GetComponent<LoadScript>().healthBox;
            }
            if((GameObject.Find("LoadSystem").GetComponent<LoadScript>().trap != null)
                && (GameObject.Find("LoadSystem").GetComponent<LoadScript>().trap.Length == sizeT)){
                checkDesT = GameObject.Find("LoadSystem").GetComponent<LoadScript>().trap;
            }
            
        }
        for(int i = 0; i  < sizeE; i++){
            if(enemy[i] == null){
                checkDesE[i] = 1;
            }
            else if((enemy[i] != null) && (checkDesE[i] == 1)){
                Destroy(enemy[i]);
            }
            else{
                if(update){
                    if((GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosX.Length > i) 
                    && (GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosY.Length > i)){
                        enemy[i].transform.position = new Vector2(GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosX[i], GameObject.Find("LoadSystem").GetComponent<LoadScript>().enemyPosY[i]);
                    }
                }
            }
        }
        for(int i = 0; i  < sizeB; i++){
            if(boxItem[i] == null){
                checkDesB[i] = 1;
            }
            else if((boxItem[i] != null) && (checkDesB[i] == 1)){
                Destroy(boxItem[i]);
            }
        }
        for(int i = 0; i  < sizeT; i++){
            if(trap[i] == null){
                checkDesT[i] = 1;
            }
            else if((trap[i] != null) && (checkDesT[i] == 1)){
                Destroy(trap[i]);
            }
        }
        update = false;
    }
}
