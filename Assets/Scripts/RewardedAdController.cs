using System;
using UnityEngine;
using UnityEngine.UI;
using GoogleMobileAds.Api;
using System;
using Unity.Services.Core;
using Unity.Services.Analytics;

namespace GoogleMobileAds.Sample
{
    public class RewardedAdController : MonoBehaviour
    {
        [Header("UI Components")]
        [Tooltip("The Skip Level button.")]
        public Button SkipLevelButton;

#if UNITY_ANDROID
        private const string _adUnitId = "ca-app-pub-7120104351131142/3886976716";
#elif UNITY_IPHONE
        private const string _adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
        private const string _adUnitId = "unused";
#endif

        private RewardedAd _rewardedAd;

        public void GiveConsent()
        {
            AnalyticsService.Instance.StartDataCollection();
            Debug.Log($"Consent has been provided. The SDK is now collecting data!");
        }

        public void RecordMinimalAdImpressionEvent()
        {
            StandardEventSample.RecordMinimalAdImpressionEvent();
            Debug.Log("Record Minimal Ad Impression Event Finished");
        }

        public void RecordCompleteAdImpressionEvent()
        {
            StandardEventSample.RecordCompleteAdImpressionEvent();
            Debug.Log("Record Complete Ad Impression Event Finished");
        }

        async void Start()
        {
            await UnityServices.InitializeAsync();
            Debug.Log($"Started Analytics ID: {AnalyticsService.Instance.GetAnalyticsUserID()}");
            GiveConsent();
            // Initial UI state
            if (SkipLevelButton != null)
                SkipLevelButton.gameObject.SetActive(false);

            MobileAds.Initialize((InitializationStatus status) =>
            {
                LoadAd();
            });
        }

        private void Update()
        {
            // Main Thread check for button visibility
            if (SkipLevelButton != null)
            {
                bool isReady = _rewardedAd != null && _rewardedAd.CanShowAd();
                if (SkipLevelButton.gameObject.activeSelf != isReady)
                {
                    SkipLevelButton.gameObject.SetActive(isReady);
                }
            }
        }

        public void LoadAd()
        {
            if (_rewardedAd != null)
            {
                _rewardedAd.Destroy();
                _rewardedAd = null;
            }

            Debug.Log("Loading rewarded ad.");
            var adRequest = new AdRequest();

            RewardedAd.Load(_adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogError("Rewarded ad failed to load: " + error);
                    return;
                }

                Debug.Log("Rewarded ad loaded.");
                _rewardedAd = ad;
                RegisterEventHandlers(ad);
            });
        }

        public void ShowAd()
        {
            if (_rewardedAd != null && _rewardedAd.CanShowAd())
            {
                _rewardedAd.Show((Reward reward) =>
                {
                    // Grant Reward: Skip the level
                    Debug.Log(String.Format("Rewarded ad granted a reward: {0} {1}", reward.Amount, reward.Type));

                    if (ColorConnect3D.LevelSystem.Instance != null)
                    {
                        ColorConnect3D.LevelSystem.Instance.NextLevel();
                    }
                });
            }
            else
            {
                Debug.LogError("Rewarded ad is not ready yet.");
            }
        }

        private void RegisterEventHandlers(RewardedAd ad)
        {
            // Raised when the ad is estimated to have earned money.
            ad.OnAdPaid += (AdValue adValue) =>
            {
                Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
                    adValue.Value,
                    adValue.CurrencyCode));
            };
            // Raised when an impression is recorded for an ad.
            ad.OnAdImpressionRecorded += () =>
            {
                Debug.Log("Rewarded ad recorded an impression.");
            };
            // Raised when a click is recorded for an ad.
            ad.OnAdClicked += () =>
            {
                Debug.Log("Rewarded ad was clicked.");
            };
            // Raised when the ad opened full screen content.
            ad.OnAdFullScreenContentOpened += () =>
            {
                Debug.Log("Rewarded ad full screen content opened.");
            };
            // Raised when the ad closed full screen content.
            ad.OnAdFullScreenContentClosed += () =>
            {
                RecordCompleteAdImpressionEvent();
                Debug.Log("Rewarded ad full screen content closed.");
                // Preload the next ad so the button can appear in the next level
                LoadAd();
            };
            // Raised when the ad failed to open full screen content.
            ad.OnAdFullScreenContentFailed += (AdError error) =>
            {
                Debug.LogError("Rewarded ad failed to open full screen content with error : " + error);
                // Try to load a new one if the current one failed to display
                LoadAd();
            };
        }
    }
}