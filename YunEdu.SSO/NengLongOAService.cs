using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace YunEdu.SSO
{
	// Token: 0x02000030 RID: 48
	public class NengLongOAService
	{
		// Token: 0x06000120 RID: 288 RVA: 0x000051B4 File Offset: 0x000033B4
		public static NengLongOAService.ResponseModel Login(string userName, string passWord)
		{
			userName = NengLongOAService.Encrypt_AES(userName);
			passWord = NengLongOAService.Encrypt_AES(passWord);
			string text = NengLongOAService.Encrypt_AES(DateTime.Now.ToString("yyyyMMddHHmmss"));
			string postData = string.Concat(new string[]
			{
				"<?xml version=\"1.0\" encoding=\"utf-8\" ?><Request><CMD>10001</CMD><TimeSpanCrypt>",
				text,
				"</TimeSpanCrypt><Account>",
				userName,
				"</Account><Password>",
				passWord,
				"</Password></Request>"
			});
			string xml = NengLongOAService.PostDataGetHtml(new NengLongOAService()._loginPath, postData);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Response");
			NengLongOAService.ResponseModel responseModel = new NengLongOAService.ResponseModel();
			if (elementsByTagName.Count > 0)
			{
				XmlNodeList childNodes = elementsByTagName[elementsByTagName.Count - 1].ChildNodes;
				for (int i = 0; i < childNodes.Count; i++)
				{
					XmlNode xmlNode = childNodes[i];
					if (xmlNode.LocalName == "CMD")
					{
						responseModel.responseCMD = xmlNode.InnerText;
					}
					else if (xmlNode.LocalName == "ResultCode")
					{
						responseModel.resultCode = xmlNode.InnerText;
					}
					else if (xmlNode.LocalName == "ResultMsg")
					{
						responseModel.resultMsg = xmlNode.InnerText;
					}
					else if (xmlNode.LocalName == "RedirectUrl")
					{
						responseModel.redirectUrl = xmlNode.InnerText;
					}
				}
			}
			if (responseModel.responseCMD == "10001" && responseModel.resultCode == "00000")
			{
				responseModel.isLogin = true;
			}
			else
			{
				responseModel.isLogin = false;
			}
			return responseModel;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000053B8 File Offset: 0x000035B8
		public static bool Exists(string userId)
		{
			OAuth_NLUsers oauth_NLUsers = new OAuth_NLUsers();
			return oauth_NLUsers.Exists(new Guid(userId));
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000053DC File Offset: 0x000035DC
		public static void GetModel(string userId, out string userName, out string passWord)
		{
			OAuth_NLUsers oauth_NLUsers = new OAuth_NLUsers();
			oauth_NLUsers.GetModel(new Guid(userId));
			userName = oauth_NLUsers.NLUserName;
			passWord = oauth_NLUsers.NLPassWord;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005410 File Offset: 0x00003610
		public static void BindUser(string userId, string userName, string passWord)
		{
			OAuth_NLUsers oauth_NLUsers = new OAuth_NLUsers();
			if (!oauth_NLUsers.Exists(new Guid(userId)))
			{
				oauth_NLUsers.UserID = new Guid(userId);
				oauth_NLUsers.NLUserName = userName;
				oauth_NLUsers.NLPassWord = passWord;
				oauth_NLUsers.CreateTime = new DateTime?(DateTime.Now);
				oauth_NLUsers.Add();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x0000546C File Offset: 0x0000366C
		private static string PostDataGetHtml(string uri, string postData)
		{
			string result;
			try
			{
				byte[] bytes = Encoding.UTF8.GetBytes(postData);
				Uri requestUri = new Uri(uri);
				HttpWebRequest httpWebRequest = WebRequest.Create(requestUri) as HttpWebRequest;
				httpWebRequest.Method = "POST";
				httpWebRequest.KeepAlive = true;
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				httpWebRequest.ContentLength = (long)bytes.Length;
				httpWebRequest.AllowAutoRedirect = true;
				Stream requestStream = httpWebRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
				HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse;
				Stream responseStream = httpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
				string text = streamReader.ReadToEnd();
				result = text;
			}
			catch (Exception ex)
			{
				result = "网络错误：" + ex.Message.ToString();
			}
			return result;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x0000554C File Offset: 0x0000374C
		private static string Encrypt_AES(string str)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(NengLongOAService._key);
			byte[] bytes2 = Encoding.UTF8.GetBytes(str);
			ICryptoTransform cryptoTransform = new RijndaelManaged
			{
				Key = bytes,
				Mode = CipherMode.ECB,
				Padding = PaddingMode.PKCS7
			}.CreateEncryptor();
			byte[] array = cryptoTransform.TransformFinalBlock(bytes2, 0, bytes2.Length);
			return Convert.ToBase64String(array, 0, array.Length);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x000055BC File Offset: 0x000037BC
		private static string Decrypt_AES(string str)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(NengLongOAService._key);
			byte[] array = Convert.FromBase64String(str);
			ICryptoTransform cryptoTransform = new RijndaelManaged
			{
				Key = bytes,
				Mode = CipherMode.ECB,
				Padding = PaddingMode.PKCS7
			}.CreateDecryptor();
			byte[] bytes2 = cryptoTransform.TransformFinalBlock(array, 0, array.Length);
			return Encoding.UTF8.GetString(bytes2);
		}

		// Token: 0x04000061 RID: 97
		public static string Domain = "http://eduoa.jx.vnet.cn";

		// Token: 0x04000062 RID: 98
		private string _loginPath = "http://eduoa.jx.vnet.cn/sryy/JxBBT/ServiceForJxBBT.ashx";

		// Token: 0x04000063 RID: 99
		private string CMD = "10001";

		// Token: 0x04000064 RID: 100
		private static string _key = "ae125efkk4454eeff444ferfkny6ox99";

		// Token: 0x02000031 RID: 49
		public class ResponseModel
		{
			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000129 RID: 297 RVA: 0x0000565C File Offset: 0x0000385C
			// (set) Token: 0x0600012A RID: 298 RVA: 0x00005673 File Offset: 0x00003873
			public string responseCMD { get; set; }

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600012B RID: 299 RVA: 0x0000567C File Offset: 0x0000387C
			// (set) Token: 0x0600012C RID: 300 RVA: 0x00005693 File Offset: 0x00003893
			public string resultCode { get; set; }

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x0600012D RID: 301 RVA: 0x0000569C File Offset: 0x0000389C
			// (set) Token: 0x0600012E RID: 302 RVA: 0x000056B3 File Offset: 0x000038B3
			public string resultMsg { get; set; }

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x0600012F RID: 303 RVA: 0x000056BC File Offset: 0x000038BC
			// (set) Token: 0x06000130 RID: 304 RVA: 0x000056D3 File Offset: 0x000038D3
			public string redirectUrl { get; set; }

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000131 RID: 305 RVA: 0x000056DC File Offset: 0x000038DC
			// (set) Token: 0x06000132 RID: 306 RVA: 0x000056F3 File Offset: 0x000038F3
			public bool isLogin { get; set; }
		}
	}
}
