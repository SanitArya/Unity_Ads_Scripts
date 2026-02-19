using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements;

public class Ads_Manager : MonoBehaviour
{
    public Initialize_Ads initializeAds;
    public Banner_Ads bannerAds;
    public Rewarded_Ads rewardedAds;
    public Interstitial_Ads videoAds;

    public static Ads_Manager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Advertisement.Banner.SetPosition(BannerPosition.BOTTOM_CENTER);
        bannerAds.Load_Banner_Ads();
        rewardedAds.Load_Rewarded_Ads();
        videoAds.Load_Interstitial_Ads();
    }

}
