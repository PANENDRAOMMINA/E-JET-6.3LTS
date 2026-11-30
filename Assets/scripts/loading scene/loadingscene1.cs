using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class loadingscene1 : MonoBehaviour
{ 
    async void Start()
    {
        try
        {
            await Awaitable.WaitForSecondsAsync(2f, destroyCancellationToken);
            SceneManager.LoadScene("settings");
        }
        catch(System.OperationCanceledException)
        {
            Debug.Log("Object is destroyed");
        }
    }

}


