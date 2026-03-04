using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

//Sto creando un Singleton figlio di monobeahvior che richiede Che il tipo dato sia a sua volta un MonoBehavior
public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour 
{
    private static T instance;

    //Serve per verificare se il gioco sta chiudendo
    private static bool isApplicationQuit = false;

    //indica se L'Oggetto debba essere distrutto alla prossima scena o debba rimanere
    protected virtual bool ShouldBeDestoyOnLoad() => false;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                //Se la instanza è nulla La cerco per tutto il gioco anche nei gmaeObject disattivati
                instance = FindAnyObjectByType<T>(FindObjectsInactive.Include);

                //se La istanza non esiste e quindi è null e il gioco non sta Chiudendo, creo la istanza
                if (instance == null && !isApplicationQuit)
                {
                    //Questo lo faccio quando ho dei prefab salvati nelle cartelle di SIngleton e li istanzio in scena
                    //GameObject singletonPrefab = Resources.Load<T>($"Singletons/{typeof(T)}")
                    //instance = Instantiate(singletonPrefab);

                    //qui invece sto creando dei Singleton da Zero
                    GameObject singleton = new GameObject(typeof(T).ToString());
                    instance = singleton.AddComponent<T>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            //se l'istanza non è collegata la collego
            instance = GetComponent<T>();

            //se deve esistere in più scene la rendo "Indistrutibile"
            if (!ShouldBeDestoyOnLoad())
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        //Se è già presente questo gameObject non deve esistere
        else if (instance != null)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        //qui distruggo rendo nulla la istanza, non la distruggo
        if (instance == this)
        {
            instance=null;
        }
    }
    protected virtual void OnApplicationQuit()
    {
        //Semplicemente indico che il gioco sta chiudendo al singleton, in modo tale che se viene richiamto evita di rinascere 
        isApplicationQuit=true;
    }
}
