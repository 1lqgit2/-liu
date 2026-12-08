using UnityEngine;
using UnityEngine.UI;

namespace _Content.InGame.UI.Misc
{
	/// <summary>
	/// 游戏内隐私政策 / 服务条款弹窗。
	/// 原实现直接 Application.OpenURL 打开第三方网页，部分设备没有可用浏览器时
	/// 点击完全没反应；这里改成在本地面板里展示中文条款，底部保留浏览器入口。
	/// </summary>
	public class PrivacyPanel : MonoBehaviour
	{
		private const string PolicyUrl = "https://devgame.me/policy";

		private static PrivacyPanel _instance;

		[SerializeField] private Button _closeButton;
		[SerializeField] private Button _okButton;
		[SerializeField] private Button _browserButton;
		[SerializeField] private Text _bodyText;

		private const string Body =
			"《拾花慢渡晴川》是一款单机休闲游戏。我们非常重视你的隐私与个人信息保护，" +
			"仅收集游戏正常运行所必需的最少信息。\n" +
			"\n" +
			"一、我们收集的信息\n" +
			"· 游戏进度与设置（关卡、音量、震动开关等），仅保存在你的设备本地。\n" +
			"· 广告服务所需的设备标识与粗略统计数据，用于展示与结算激励视频广告。\n" +
			"\n" +
			"二、信息的使用\n" +
			"上述信息仅用于保存游戏进度、恢复游戏设置、展示广告以及统计运行情况。" +
			"我们不会出售或出租你的个人信息。\n" +
			"\n" +
			"三、第三方服务\n" +
			"游戏接入抖音开放平台的广告服务，其数据处理遵循抖音开放平台的隐私政策。" +
			"你可以在系统设置中关闭个性化广告推荐。\n" +
			"\n" +
			"四、你的权利\n" +
			"你可以随时清除本地存档，删除设备上的游戏数据；如有疑问，可通过游戏内反馈渠道联系我们。\n" +
			"\n" +
			"五、条款说明\n" +
			"继续游玩即表示你已阅读并同意本隐私政策与服务条款。政策更新后会在游戏内公示。";

		public static void Show()
		{
			if (_instance == null)
			{
				GameObject prefab = Resources.Load<GameObject>("PrivacyPanel");
				if (prefab == null)
				{
					Debug.LogError("[隐私政策] 未找到 Resources/PrivacyPanel 预制体，回退到浏览器打开");
					Application.OpenURL(PolicyUrl);
					return;
				}

				GameObject go = Instantiate(prefab);
				_instance = go.GetComponent<PrivacyPanel>();
				if (_instance == null)
				{
					Debug.LogError("[隐私政策] PrivacyPanel 脚本未挂在预制体根节点上");
					Destroy(go);
					return;
				}
			}

			_instance.gameObject.SetActive(true);
		}

		public static void Hide()
		{
			if (_instance != null)
				_instance.gameObject.SetActive(false);
		}

		private void Awake()
		{
			if (_instance != null && _instance != this)
			{
				Destroy(gameObject);
				return;
			}

			_instance = this;

			if (_closeButton == null)
				_closeButton = FindButton("close");
			if (_okButton == null)
				_okButton = FindButton("ok");
			if (_browserButton == null)
				_browserButton = FindButton("browser");
			if (_bodyText == null)
				_bodyText = FindText("body");

			if (_bodyText != null)
				_bodyText.text = Body;

			if (_closeButton != null)
				_closeButton.onClick.AddListener(Close);
			if (_okButton != null)
				_okButton.onClick.AddListener(Close);
			if (_browserButton != null)
				_browserButton.onClick.AddListener(OpenInBrowser);

			gameObject.SetActive(false);
		}

		private Button FindButton(string childName)
		{
			foreach (Button b in GetComponentsInChildren<Button>(true))
			{
				if (b.gameObject.name == childName)
					return b;
			}

			return null;
		}

		private Text FindText(string childName)
		{
			foreach (Text t in GetComponentsInChildren<Text>(true))
			{
				if (t.gameObject.name == childName)
					return t;
			}

			return null;
		}

		private void Close()
		{
			gameObject.SetActive(false);
		}

		private void OpenInBrowser()
		{
			Application.OpenURL(PolicyUrl);
		}
	}
}
