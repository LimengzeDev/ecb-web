using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace YunEdu.API.Payment.alipay
{
	// Token: 0x02000004 RID: 4
	public class AliPayNotify
	{
		// Token: 0x06000024 RID: 36 RVA: 0x000026B0 File Offset: 0x000008B0
		public AliPayNotify()
		{
			this._partner = AliPayConfig.Partner.Trim();
			this.alipay_public_key = AliPayConfig.Alipay_public_key.Trim();
			this._input_charset = AliPayConfig.Input_charset.Trim().ToLower();
			this._sign_type = AliPayConfig.Sign_type.Trim().ToUpper();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002748 File Offset: 0x00000948
		public static string getPublicKeyStr(string Path)
		{
			StreamReader streamReader = new StreamReader(Path);
			string text = streamReader.ReadToEnd();
			streamReader.Close();
			if (text != null)
			{
				text = text.Replace("-----BEGIN PUBLIC KEY-----", "");
				text = text.Replace("-----END PUBLIC KEY-----", "");
				text = text.Replace("\r", "");
				text = text.Replace("\n", "");
			}
			return text;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027C0 File Offset: 0x000009C0
		public bool Verify(SortedDictionary<string, string> inputPara, string notify_id, string sign)
		{
			bool signVeryfy = this.GetSignVeryfy(inputPara, sign);
			string text = "false";
			if (notify_id != null && notify_id != "")
			{
				text = this.GetResponseTxt(notify_id);
			}
			string sWord = string.Concat(new string[]
			{
				"responseTxt=",
				text,
				"\n isSign=",
				signVeryfy.ToString(),
				"\n 返回回来的参数：",
				this.GetPreSignStr(inputPara),
				"\n "
			});
			AliPayCore.LogResult(sWord);
			return text == "true" && signVeryfy;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002880 File Offset: 0x00000A80
		private string GetPreSignStr(SortedDictionary<string, string> inputPara)
		{
			Dictionary<string, string> dicArray = new Dictionary<string, string>();
			dicArray = AliPayCore.FilterPara(inputPara);
			return AliPayCore.CreateLinkString(dicArray);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000028A8 File Offset: 0x00000AA8
		private bool GetSignVeryfy(SortedDictionary<string, string> inputPara, string sign)
		{
			Dictionary<string, string> dicArray = new Dictionary<string, string>();
			dicArray = AliPayCore.FilterPara(inputPara);
			string content = AliPayCore.CreateLinkString(dicArray);
			bool result = false;
			if (sign != null && sign != "")
			{
				string sign_type = this._sign_type;
				if (sign_type != null)
				{
					if (sign_type == "RSA")
					{
						result = AliPayRSAFromPkcs8.verify(content, sign, this.alipay_public_key, this._input_charset);
					}
				}
			}
			return result;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002924 File Offset: 0x00000B24
		private string GetResponseTxt(string notify_id)
		{
			string strUrl = string.Concat(new string[]
			{
				this.Https_veryfy_url,
				"partner=",
				this._partner,
				"&notify_id=",
				notify_id
			});
			return this.Get_Http(strUrl, 120000);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002978 File Offset: 0x00000B78
		private string Get_Http(string strUrl, int timeout)
		{
			string result;
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(strUrl);
				httpWebRequest.Timeout = timeout;
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				Stream responseStream = httpWebResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream, Encoding.Default);
				StringBuilder stringBuilder = new StringBuilder();
				while (-1 != streamReader.Peek())
				{
					stringBuilder.Append(streamReader.ReadLine());
				}
				result = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				result = "错误：" + ex.Message;
			}
			return result;
		}

		// Token: 0x0400000E RID: 14
		private string _partner = "";

		// Token: 0x0400000F RID: 15
		private string alipay_public_key = "";

		// Token: 0x04000010 RID: 16
		private string _input_charset = "";

		// Token: 0x04000011 RID: 17
		private string _sign_type = "";

		// Token: 0x04000012 RID: 18
		private string Https_veryfy_url = "https://mapi.alipay.com/gateway.do?service=notify_verify&";
	}
}
