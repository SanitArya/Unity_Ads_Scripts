using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class Banner_Ads : MonoBehaviour
{
    [SerializeField] private string androidAdUnitID;
    [SerializeField] private string iosAdUnitID;

    bool adLoaded = false;

    private string adUnitID;

    private void Awake()
    {
#if UNITY_IOS
                adUnitID = iosAdUnitID;
#elif UNITY_ANDROID
        adUnitID = androidAdUnitID;
#endif

    }

    public void Load_Banner_Ads()
    {
        if(Advertisement.isInitialized)
        {
            BannerLoadOptions options = new BannerLoadOptions
            {
                loadCallback = BannerLoaded,
                errorCallback = BannerLoadedError
            };

            Advertisement.Banner.Load(adUnitID, options);
        }
        else
        {
            StartCoroutine(ReloadAds());
        }
    }

    IEnumerator ReloadAds()
    {
        yield return new WaitForSeconds(5);
        Load_Banner_Ads();
    }
    
    private void BannerLoadedError(string message)
    {
        StartCoroutine(ReloadAds());
    }

    private void BannerLoaded()
    {
        adLoaded = true;
    }
    public void ShowAds()
    {
        if(adLoaded)
        {
            BannerOptions options = new BannerOptions
            {
                showCallback = BannerShown,
                clickCallback = BannerClicked,
                hideCallback = BannerHidden
            };

            Advertisement.Banner.Show(adUnitID, options);
        }
        else
        {
            StartCoroutine(WaitToLoadAd());
        }
    }

    IEnumerator WaitToLoadAd()
    {
        yield return new WaitForSeconds(5);
        ShowAds();
    }

    public void HideAds()
    {
        Advertisement.Banner.Hide();
    }

    private void BannerHidden()
    {
        //throw new NotImplementedException();
    }

    private void BannerClicked()
    {
        //throw new NotImplementedException();
    }

    private void BannerShown()
    {
        //throw new NotImplementedException();
    }
}
