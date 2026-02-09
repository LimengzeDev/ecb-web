using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace XingeApp
{
	// Token: 0x02000009 RID: 9
	public class XingeApp
	{
		// Token: 0x06000056 RID: 86 RVA: 0x0000321D File Offset: 0x0000141D
		public XingeApp(string appID, long accessID, string secretKey)
		{
			this.xgPushAppID = appID;
			this.xgPushAppAccessKey = accessID;
			this.xgPushAppSecretKey = secretKey;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000323C File Offset: 0x0000143C
		protected string stringToMD5(string inputString)
		{
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] array = md5CryptoServiceProvider.ComputeHash(Encoding.ASCII.GetBytes(inputString));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.AppendFormat("{0:x2}", array[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000032A0 File Offset: 0x000014A0
		protected bool isValidToken(string token)
		{
			bool flag = this.xgPushAppAccessKey > XingeApp.iOS_MIN_ID;
			bool result;
			if (flag)
			{
				result = (token.Length == 64);
			}
			else
			{
				result = (token.Length == 40 || token.Length == 64);
			}
			return result;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000032E8 File Offset: 0x000014E8
		protected bool isValidMessageType(Message msg)
		{
			return this.xgPushAppAccessKey < XingeApp.iOS_MIN_ID;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003310 File Offset: 0x00001510
		protected bool isValidMessageType(MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			return this.xgPushAppAccessKey >= XingeApp.iOS_MIN_ID && (environment == XingeApp.PushEnvironmentofiOS.product || environment == XingeApp.PushEnvironmentofiOS.develop);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003348 File Offset: 0x00001548
		protected Dictionary<string, object> initParams()
		{
			return new Dictionary<string, object>
			{
				{
					"access_id",
					this.xgPushAppAccessKey
				},
				{
					"timestamp",
					(DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L
				}
			};
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000033B0 File Offset: 0x000015B0
		protected JArray toJArray(List<string> strList)
		{
			JArray jarray = new JArray();
			foreach (string value in strList)
			{
				jarray.Add(new JValue(value));
			}
			return jarray;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003414 File Offset: 0x00001614
		public string generateSign(string method, string url, Dictionary<string, object> param)
		{
			string text = "";
			IOrderedEnumerable<KeyValuePair<string, object>> orderedEnumerable = from objDic in param
			orderby objDic.Key
			select objDic;
			foreach (KeyValuePair<string, object> keyValuePair in orderedEnumerable)
			{
				text = text + keyValuePair.Key + "=" + keyValuePair.Value.ToString();
			}
			Uri uri = new Uri(url);
			string text2 = string.Concat(new string[]
			{
				method,
				uri.Host,
				uri.AbsolutePath,
				text,
				this.xgPushAppSecretKey
			});
			text2 = HttpUtility.UrlDecode(text2);
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			byte[] array = md5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(text2));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003554 File Offset: 0x00001754
		private string base64AuthStringOfXGPush()
		{
			byte[] bytes = Encoding.ASCII.GetBytes(this.xgPushAppID + ":" + this.xgPushAppSecretKey);
			return Convert.ToBase64String(bytes);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003590 File Offset: 0x00001790
		private string callRestful(string url, Dictionary<string, object> param)
		{
			string text = "";
			string text2 = this.generateSign("GET", url, param);
			bool flag = text2.Length == 0;
			string result;
			if (flag)
			{
				result = "generate sign error";
			}
			else
			{
				param.Add("sign", text2);
				foreach (KeyValuePair<string, object> keyValuePair in param)
				{
					text = string.Concat(new string[]
					{
						text,
						keyValuePair.Key,
						"=",
						HttpUtility.UrlEncode(keyValuePair.Value.ToString()),
						"&"
					});
				}
				try
				{
					text = url + "?" + text.Remove(text.Length - 1, 1);
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
					httpWebRequest.ContentType = "application/json";
					httpWebRequest.Method = "GET";
					httpWebRequest.Timeout = 20000;
					HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
					string text3 = streamReader.ReadToEnd();
					httpWebResponse.Close();
					streamReader.Close();
					result = text3;
				}
				catch (Exception ex)
				{
					result = ex.ToString();
				}
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000036FC File Offset: 0x000018FC
		protected string requestXGServerV3(string host, string path, Dictionary<string, object> param)
		{
			string requestUriString = host + path;
			HttpWebRequest httpWebRequest = WebRequest.Create(requestUriString) as HttpWebRequest;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json";
			string text = JsonConvert.SerializeObject(param);
			Console.WriteLine(text);
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			httpWebRequest.ContentLength = (long)bytes.Length;
			httpWebRequest.Headers.Add("Authorization", "Basic " + this.base64AuthStringOfXGPush());
			Stream requestStream = httpWebRequest.GetRequestStream();
			requestStream.Write(bytes, 0, bytes.Length);
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			string result = string.Empty;
			using (StreamReader streamReader = new StreamReader(responseStream))
			{
				result = streamReader.ReadToEnd();
				streamReader.Close();
			}
			requestStream.Close();
			httpWebResponse.Close();
			return result;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003804 File Offset: 0x00001A04
		public static string pushTokenAndroid(string appID, long accessID, string secretKey, string title, string content, string token)
		{
			Message message = new Message();
			message.setType(XGPushConstants.OrdinaryMessage);
			message.setTitle(title);
			message.setContent(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushSingleDevice(token, message);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003850 File Offset: 0x00001A50
		public static string pushTokeniOS(string appID, long accessID, string secretKey, string content, string token, XingeApp.PushEnvironmentofiOS environment)
		{
			MessageiOS messageiOS = new MessageiOS();
			messageiOS.setAlert(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushSingleDevice(token, messageiOS, environment);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003888 File Offset: 0x00001A88
		public static string pushAccountAndroid(string appID, long accessID, string secretKey, string title, string content, string account)
		{
			Message message = new Message();
			message.setType(XGPushConstants.OrdinaryMessage);
			message.setTitle(title);
			message.setContent(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushSingleAccount(account, message);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000038D4 File Offset: 0x00001AD4
		public static string pushAccountiOS(string appID, long accessID, string secretKey, string content, string account, XingeApp.PushEnvironmentofiOS environment)
		{
			MessageiOS messageiOS = new MessageiOS();
			messageiOS.setAlert(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushSingleAccount(account, messageiOS, environment);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x0000390C File Offset: 0x00001B0C
		public static string pushAllAndroid(string appID, long accessID, string secretKey, string title, string content)
		{
			Message message = new Message();
			message.setType(XGPushConstants.OrdinaryMessage);
			message.setTitle(title);
			message.setContent(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushAllDevice(message);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003954 File Offset: 0x00001B54
		public static string pushAlliOS(string appID, long accessID, string secretKey, string content, XingeApp.PushEnvironmentofiOS environment)
		{
			MessageiOS messageiOS = new MessageiOS();
			messageiOS.setAlert(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushAllDevice(messageiOS, environment);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003988 File Offset: 0x00001B88
		public static string pushTagAndroid(string appID, long accessID, string secretKey, string title, string content, string tag)
		{
			Message message = new Message();
			message.setType(XGPushConstants.OrdinaryMessage);
			message.setTitle(title);
			message.setContent(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushTags(new List<string>
			{
				tag
			}, "OR", message);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000039E8 File Offset: 0x00001BE8
		public static string pushTagiOS(string appID, long accessID, string secretKey, string content, string tag, XingeApp.PushEnvironmentofiOS environment)
		{
			MessageiOS messageiOS = new MessageiOS();
			messageiOS.setAlert(content);
			XingeApp xingeApp = new XingeApp(appID, accessID, secretKey);
			return xingeApp.PushTags(new List<string>
			{
				tag
			}, "OR", messageiOS, environment);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003A34 File Offset: 0x00001C34
		public string PushSingleDevice(string deviceToken, Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "token");
					dictionary.Add("platform", "android");
					dictionary.Add("token_list", this.toJArray(new List<string>
					{
						deviceToken
					}));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("ring_raw", message.getRaw());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003B88 File Offset: 0x00001D88
		public string PushMultipleDevices(List<string> deviceTokens, Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "token_list");
					dictionary.Add("platform", "android");
					dictionary.Add("token_list", this.toJArray(deviceTokens));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003CB8 File Offset: 0x00001EB8
		public string PushSingleDevice(string deviceToken, MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "token");
					dictionary.Add("platform", "ios");
					dictionary.Add("token_list", this.toJArray(new List<string>
					{
						deviceToken
					}));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("message_type", "notify");
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					Console.WriteLine(dictionary);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003E4C File Offset: 0x0000204C
		public string PushMultipleDevices(List<string> deviceTokens, MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "token_list");
					dictionary.Add("platform", "ios");
					dictionary.Add("token_list", this.toJArray(deviceTokens));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003FC8 File Offset: 0x000021C8
		public string PushSingleAccount(string account, Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "account");
					dictionary.Add("platform", "android");
					dictionary.Add("account_list", this.toJArray(new List<string>
					{
						account
					}));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000410C File Offset: 0x0000230C
		public string PushSingleAccount(string account, MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "account");
					dictionary.Add("platform", "ios");
					dictionary.Add("account_list", this.toJArray(new List<string>
					{
						account
					}));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000424C File Offset: 0x0000244C
		public string PushAccountList(List<string> accountList, Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "account_list");
					dictionary.Add("platform", "android");
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("account_list", this.toJArray(accountList));
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("push_id", message.getPushID().ToString());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004398 File Offset: 0x00002598
		public string PushAccountList(List<string> accountList, MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "account_list");
					dictionary.Add("platform", "ios");
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("account_list", this.toJArray(accountList));
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("push_id", message.getPushID().ToString());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000044E4 File Offset: 0x000026E4
		public string PushAllDevice(Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "all");
					dictionary.Add("platform", "android");
					dictionary.Add("access_id", this.xgPushAppAccessKey);
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004664 File Offset: 0x00002864
		public string PushAllDevice(MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "all");
					dictionary.Add("platform", "ios");
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000047CC File Offset: 0x000029CC
		public string PushTags(List<string> tagList, string tagOp, Message message)
		{
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid() || tagList.Count == 0 || (!tagOp.Equals("AND") && !tagOp.Equals("OR"));
				if (flag2)
				{
					result = "paramas invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "tag");
					dictionary.Add("platform", "android");
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("tag_list", new Dictionary<string, object>
					{
						{
							"tags",
							this.toJArray(tagList)
						},
						{
							"op",
							tagOp
						}
					});
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004994 File Offset: 0x00002B94
		public string PushTags(List<string> tagList, string tagOp, MessageiOS message, XingeApp.PushEnvironmentofiOS environment)
		{
			bool flag = !this.isValidMessageType(message, environment);
			string result;
			if (flag)
			{
				result = "{'ret_code':-1,'err_msg':'message type or environment error!'}";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "{'ret_code':-1,'err_msg':'message invalid!'}";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "tag");
					dictionary.Add("platform", "ios");
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("tag_list", new Dictionary<string, object>
					{
						{
							"tags",
							this.toJArray(tagList)
						},
						{
							"op",
							tagOp
						}
					});
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					dictionary.Add("environment", environment);
					bool flag3 = message.getLoopInterval() > 0 && message.getLoopTimes() > 0;
					if (flag3)
					{
						dictionary.Add("loop_interval", message.getLoopInterval());
						dictionary.Add("loop_times", message.getLoopTimes());
					}
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004B34 File Offset: 0x00002D34
		public string QueryPushStatus(List<string> pushIdList)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			JArray jarray = new JArray();
			foreach (string value in pushIdList)
			{
				jarray.Add(new JObject
				{
					{
						"push_id",
						value
					}
				});
			}
			dictionary.Add("push_ids", jarray.ToString());
			return this.callRestful(XingeApp.RESTAPI_QUERYPUSHSTATUS, dictionary);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004C28 File Offset: 0x00002E28
		private string QueryDeviceCount()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYDEVICECOUNT, dictionary);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004C9C File Offset: 0x00002E9C
		public string QueryTags(int start, int limit)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("start", start);
			dictionary.Add("limit", limit);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYTAGS, dictionary);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004D34 File Offset: 0x00002F34
		public string QueryTags()
		{
			return this.QueryTags(0, 100);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004D50 File Offset: 0x00002F50
		public string queryTagTokenNum(string tag)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("tag", tag);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYTAGTOKENNUM, dictionary);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public string queryTokenTags(string deviceToken)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("device_token", deviceToken);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYTOKENTAGS, dictionary);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004E58 File Offset: 0x00003058
		public string cancelTimingPush(string pushId)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("push_id", pushId);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_CANCELTIMINGPUSH, dictionary);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004EDC File Offset: 0x000030DC
		public string BatchSetTag(List<TagTokenPair> tagTokenPairs)
		{
			foreach (TagTokenPair tagTokenPair in tagTokenPairs)
			{
				bool flag = !this.isValidToken(tagTokenPair.token);
				if (flag)
				{
					return string.Format("{\"ret_code\":-1,\"err_msg\":\"invalid token %s\"}", tagTokenPair.token);
				}
			}
			Dictionary<string, object> dictionary = this.initParams();
			List<List<string>> list = new List<List<string>>();
			foreach (TagTokenPair tagTokenPair2 in tagTokenPairs)
			{
				list.Add(new List<string>
				{
					tagTokenPair2.tag,
					tagTokenPair2.token
				});
			}
			string value = JsonConvert.SerializeObject(list);
			dictionary.Add("tag_token_list", value);
			return this.callRestful(XingeApp.RESTAPI_BATCHSETTAG, dictionary);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004FFC File Offset: 0x000031FC
		public string BatchDelTag(List<TagTokenPair> tagTokenPairs)
		{
			foreach (TagTokenPair tagTokenPair in tagTokenPairs)
			{
				bool flag = !this.isValidToken(tagTokenPair.token);
				if (flag)
				{
					return string.Format("{\"ret_code\":-1,\"err_msg\":\"invalid token %s\"}", tagTokenPair.token);
				}
			}
			Dictionary<string, object> dictionary = this.initParams();
			List<List<string>> list = new List<List<string>>();
			foreach (TagTokenPair tagTokenPair2 in tagTokenPairs)
			{
				list.Add(new List<string>
				{
					tagTokenPair2.tag,
					tagTokenPair2.token
				});
			}
			string value = JsonConvert.SerializeObject(list);
			dictionary.Add("tag_token_list", value);
			return this.callRestful(XingeApp.RESTAPI_BATCHDELTAG, dictionary);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005118 File Offset: 0x00003318
		private string queryInfoOfToken(string deviceToken)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("device_token", deviceToken);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYINFOOFTOKEN, dictionary);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000519C File Offset: 0x0000339C
		private string queryTokensOfAccount(string account)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("account", account);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_QUERYTOKENSOFACCOUNT, dictionary);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005220 File Offset: 0x00003420
		public string deleteTokenOfAccount(string account, string deviceToken)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("account", account);
			dictionary.Add("device_token", deviceToken);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_DELETETOKENOFACCOUNT, dictionary);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000052B0 File Offset: 0x000034B0
		private string deleteAllTokensOfAccount(string account)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("access_id", this.xgPushAppAccessKey);
			dictionary.Add("account", account);
			dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
			return this.callRestful(XingeApp.RESTAPI_DELETEALLTOKENSOFACCOUNT, dictionary);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00005334 File Offset: 0x00003534
		public string PushSingleDeviceCustom(string deviceToken, Message message)
		{
			message.setType(XGPushConstants.OrdinaryMessage);
			bool flag = !this.isValidMessageType(message);
			string result;
			if (flag)
			{
				result = "message type error!";
			}
			else
			{
				bool flag2 = !message.isValid();
				if (flag2)
				{
					result = "message is invalid!";
				}
				else
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("audience_type", "token");
					dictionary.Add("platform", "android");
					dictionary.Add("token_list", this.toJArray(new List<string>
					{
						deviceToken
					}));
					dictionary.Add("expire_time", message.getExpireTime());
					dictionary.Add("send_time", message.getSendTime());
					dictionary.Add("multi_pkg", message.getMultiPkg());
					dictionary.Add("message_type", message.getType());
					dictionary.Add("message", message.toJson());
					dictionary.Add("timestamp", (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000L) / 10000000L);
					string text = this.requestXGServerV3(XingeApp.XGPushServierHost, XingeApp.XGPushAppPath, dictionary);
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0400003B RID: 59
		public static string RESTAPI_PUSHSINGLEDEVICE = "http://openapi.xg.qq.com/v2/push/single_device";

		// Token: 0x0400003C RID: 60
		public static string RESTAPI_PUSHSINGLEACCOUNT = "http://openapi.xg.qq.com/v2/push/single_account";

		// Token: 0x0400003D RID: 61
		public static string RESTAPI_PUSHACCOUNTLIST = "http://openapi.xg.qq.com/v2/push/account_list";

		// Token: 0x0400003E RID: 62
		public static string RESTAPI_PUSHALLDEVICE = "http://openapi.xg.qq.com/v2/push/all_device";

		// Token: 0x0400003F RID: 63
		public static string RESTAPI_PUSHTAGS = "http://openapi.xg.qq.com/v2/push/tags_device";

		// Token: 0x04000040 RID: 64
		public static string RESTAPI_CREATEMULTIPUSH = "http://openapi.xg.qq.com/v2/push/create_multipush";

		// Token: 0x04000041 RID: 65
		public static string RESTAPI_PUSHACCOUNTLISTMULTIPLE = "http://openapi.xg.qq.com/v2/push/account_list_multiple";

		// Token: 0x04000042 RID: 66
		public static string RESTAPI_PUSHDEVICELISTMULTIPLE = "http://openapi.xg.qq.com/v2/push/device_list_multiple";

		// Token: 0x04000043 RID: 67
		public static string RESTAPI_QUERYPUSHSTATUS = "http://openapi.xg.qq.com/v2/push/get_msg_status";

		// Token: 0x04000044 RID: 68
		public static string RESTAPI_QUERYDEVICECOUNT = "http://openapi.xg.qq.com/v2/application/get_app_device_num";

		// Token: 0x04000045 RID: 69
		public static string RESTAPI_QUERYTAGS = "http://openapi.xg.qq.com/v2/tags/query_app_tags";

		// Token: 0x04000046 RID: 70
		public static string RESTAPI_CANCELTIMINGPUSH = "http://openapi.xg.qq.com/v2/push/cancel_timing_task";

		// Token: 0x04000047 RID: 71
		public static string RESTAPI_BATCHSETTAG = "http://openapi.xg.qq.com/v2/tags/batch_set";

		// Token: 0x04000048 RID: 72
		public static string RESTAPI_BATCHDELTAG = "http://openapi.xg.qq.com/v2/tags/batch_del";

		// Token: 0x04000049 RID: 73
		public static string RESTAPI_QUERYTOKENTAGS = "http://openapi.xg.qq.com/v2/tags/query_token_tags";

		// Token: 0x0400004A RID: 74
		public static string RESTAPI_QUERYTAGTOKENNUM = "http://openapi.xg.qq.com/v2/tags/query_tag_token_num";

		// Token: 0x0400004B RID: 75
		public static string RESTAPI_QUERYINFOOFTOKEN = "http://openapi.xg.qq.com/v2/application/get_app_token_info";

		// Token: 0x0400004C RID: 76
		public static string RESTAPI_QUERYTOKENSOFACCOUNT = "http://openapi.xg.qq.com/v2/application/get_app_account_tokens";

		// Token: 0x0400004D RID: 77
		public static string RESTAPI_DELETETOKENOFACCOUNT = "http://openapi.xg.qq.com/v2/application/del_app_account_tokens";

		// Token: 0x0400004E RID: 78
		public static string RESTAPI_DELETEALLTOKENSOFACCOUNT = "http://openapi.xg.qq.com/v2/application/del_app_account_all_tokens";

		// Token: 0x0400004F RID: 79
		private static string XGPushServierHost = "https://openapi.xg.qq.com";

		// Token: 0x04000050 RID: 80
		private static string XGPushAppPath = "/v3/push/app";

		// Token: 0x04000051 RID: 81
		public static long iOS_MIN_ID = (long)((ulong)-2094967296);

		// Token: 0x04000052 RID: 82
		private long xgPushAppAccessKey;

		// Token: 0x04000053 RID: 83
		private string xgPushAppSecretKey;

		// Token: 0x04000054 RID: 84
		private string xgPushAppID;

		// Token: 0x0200002C RID: 44
		public enum PushEnvironmentofiOS
		{
			// Token: 0x040000B8 RID: 184
			product = 1,
			// Token: 0x040000B9 RID: 185
			develop
		}
	}
}
