using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;


public class Initialize_Ads : MonoBehaviour , IUnityAdsInitializationListener
{
    [SerializeField] private string androidGameID;
    [SerializeField] private string iosGameID;
    [SerializeField] private bool isTesting;

    private string gameID;

    public void OnInitializationComplete()
    {
       // throw new System.NotImplementedException();
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        //throw new System.NotImplementedException();
    }

    private void Awake()
    {
        #if UNITY_IOS
        gameID = iosGameID;
        #elif UNITY_ANDROID
                gameID = androidGameID;
        #elif UNITY_EDITOR
        gameID = androidGameID;
        #endif

        if(!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(gameID, isTesting, this);
        }
    }
}
