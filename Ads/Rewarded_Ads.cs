using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class Rewarded_Ads : MonoBehaviour, IUnityAdsLoadListener, IUnityAdsShowListener
{
    [SerializeField] private string androidAdUnitID;
    [SerializeField] private string iosAdUnitID;

    private string adUnitID;

    bool isAdLoaded = false;

    private void Awake()
    {
#if UNITY_IOS
                adUnitID = iosAdUnitID;
#elif UNITY_ANDROID
        adUnitID = androidAdUnitID;
#endif

    }

    public void Load_Rewarded_Ads()
    {
        if (Advertisement.isInitialized)
        {
            Advertisement.Load(adUnitID, this);
        }
        else
        {
            StartCoroutine(Reload_Ad());
        }
    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        isAdLoaded = true;
    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        StartCoroutine(Reload_Ad());
    }

    IEnumerator Reload_Ad()
    {
        yield return new WaitForSeconds(5f);
        Load_Rewarded_Ads();
    }

    public void Show_Rewarded_Ads()
    {
        if (isAdLoaded)
        {
            Advertisement.Show(adUnitID, this);
            Load_Rewarded_Ads();
        }
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        if (placementId == adUnitID && showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            // Reward
        }
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        //throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        //throw new System.NotImplementedException();
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        //throw new System.NotImplementedException();
    }
}
