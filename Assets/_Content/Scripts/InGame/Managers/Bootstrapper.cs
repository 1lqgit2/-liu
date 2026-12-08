using System;
using System.Collections;
using _Content.Data;
using _Content.InGame.UI.Misc;
using Common.UI;
using Doozy.Engine.Touchy;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
//电子邮件puhalskijsemen@gmail.com
//源码网站 开vpn全局模式打开 http://web3incubators.com/
//电报https://t.me/gamecode999
//网页客服 http://web3incubators.com/kefu.html
namespace _Content.InGame.Managers
{
	public class Bootstrapper: MonoBehaviour
	{
		[SerializeField] private UIViewWrapper _loading;
		private void Awake()
		{
			Application.targetFrameRate = 60;
			
			PlayerData.Instance.LastTimeBeforeStart = PlayerData.Instance.LastSavedTime;
			PlayerData.Instance.StartTime = DateTime.UtcNow;
		}
		
		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				TouchDetector.Instance.DetectTouch();
			}
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus)
				SetSettings();
		}

		private void OnEnable()
		{
			SetRenderScale();
			PrivacyAndTermsAccepted(false);
			if (_loading != null)
				_loading.ShowView(true);
		}

		private void SetRenderScale()
		{
			var pipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
			if (pipelineAsset != null)
			{
				pipelineAsset.renderScale = 1f;
			}

			//DynamicResolutionScaling.Instance.RecalcRenderScaleAfterTime(2f);
		}
		
		public void PrivacyAndTermsAccepted(bool buttonClicked)
		{
			if (buttonClicked && !PlayerData.Instance.PrivacyAndTermsAccepted)
			{
				PlayerData.Instance.PrivacyAndTermsAccepted = true;
				PlayerData.Instance.Save();
			}
			
			StartCoroutine(StartGame());
		}

		private IEnumerator StartGame()
		{
			yield return new WaitForSeconds(0.1f);
			SetSettings();
			yield return new WaitForSeconds(0.4f);
			GameManager.Instance.StartGame();
		}

		private void SetSettings()
		{
			SettingsUi.SetMusicToManagers(PlayerData.Instance.MusicOn);
			SettingsUi.SetSoundToManagers(PlayerData.Instance.SoundOn);
			SettingsUi.SetVibrationToManagers(PlayerData.Instance.VibrationOn, false);
		}

		/// <summary>
		/// 隐私政策 / 服务条款：改为游戏内弹窗展示。
		/// 原来的 Application.OpenURL 在没有可用浏览器的设备上不会有任何反馈，
		/// 玩家看到的就是"点了没反应"，所以这里优先弹本地面板（面板里仍保留浏览器入口）。
		/// </summary>
		public static void ShowPrivacy()
		{
			Debug.Log("[隐私政策] 点击隐私政策与服务条款，打开内置面板");
			PrivacyPanel.Show();
		}
	}
}