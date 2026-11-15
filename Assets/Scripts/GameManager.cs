using UnityEngine;

public class GameManager : MonoBehaviour
{
    //Store a reference to the single instance and a public get property for accessing it
    public static GameManager Instance { get { return _instance; } }
    private static GameManager _instance;

    //On this object's awakening
    private void Awake()
    {
        //Check if a different instance already exists
        if(_instance != null && _instance != this)
        {
            //Destroy this one as there is already one
            Destroy(gameObject);
        }
        else
        {
            //Store this as the single allowed reference
            _instance = this;
            //Move this object out of the scene and prevent it from being destroyed
            DontDestroyOnLoad(gameObject);
        }
    }
}
