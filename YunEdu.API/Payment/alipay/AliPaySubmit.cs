using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Xml;

namespace YunEdu.API.Payment.alipay
{
	// Token: 0x02000006 RID: 6
	public class AliPaySubmit
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00003480 File Offset: 0x00001680
		static AliPaySubmit()
		{
			AliPaySubmit._private_key = AliPayConfig.Private_key;
			AliPaySubmit._input_charset = AliPayConfig.Input_charset.Trim().ToLower();
			AliPaySubmit._sign_type = AliPayConfig.Sign_type.Trim().ToUpper();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000034EC File Offset: 0x000016EC
		private static string BuildRequestMysign(Dictionary<string, string> sPara)
		{
			string content = AliPayCore.CreateLinkString(sPara);
			string sign_type = AliPaySubmit._sign_type;
			if (sign_type != null)
			{
				if (sign_type == "RSA")
				{
					return AliPayRSAFromPkcs8.sign(content, AliPaySubmit._private_key, AliPaySubmit._input_charset);
				}
			}
			return "";
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003540 File Offset: 0x00001740
		private static Dictionary<string, string> BuildRequestPara(SortedDictionary<string, string> sParaTemp)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = AliPayCore.FilterPara(sParaTemp);
			string value = AliPaySubmit.BuildRequestMysign(dictionary);
			dictionary.Add("sign", value);
			dictionary.Add("sign_type", AliPaySubmit._sign_type);
			return dictionary;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000358C File Offset: 0x0000178C
		private static string BuildRequestParaToString(SortedDictionary<string, string> sParaTemp, Encoding code)
		{
			Dictionary<string, string> dicArray = new Dictionary<string, string>();
			dicArray = AliPaySubmit.BuildRequestPara(sParaTemp);
			return AliPayCore.CreateLinkStringUrlencode(dicArray, code);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000035B4 File Offset: 0x000017B4
		public static string BuildRequest(SortedDictionary<string, string> sParaTemp, string strMethod, string strButtonValue)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = AliPaySubmit.BuildRequestPara(sParaTemp);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				"<form id='alipaysubmit' name='alipaysubmit' action='",
				AliPaySubmit.GATEWAY_NEW,
				"_input_charset=",
				AliPaySubmit._input_charset,
				"' method='",
				strMethod.ToLower().Trim(),
				"'>"
			}));
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"<input type='hidden' name='",
					keyValuePair.Key,
					"' value='",
					keyValuePair.Value,
					"'/>"
				}));
			}
			stringBuilder.Append("<input type='submit' value='" + strButtonValue + "' style='display:none;'></form>");
			stringBuilder.Append("<script>document.forms['alipaysubmit'].submit();</script>");
			return stringBuilder.ToString();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000036E8 File Offset: 0x000018E8
		public static string BuildRequestForWeiXin(SortedDictionary<string, string> sParaTemp, string strMethod, string strButtonValue)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = AliPaySubmit.BuildRequestPara(sParaTemp);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script type='text/javascript' src='ap.js'></script>");
			stringBuilder.Append(string.Concat(new string[]
			{
				"<form id='alipaysubmit' name='alipaysubmit' action='",
				AliPaySubmit.GATEWAY_NEW,
				"_input_charset=",
				AliPaySubmit._input_charset,
				"' method='",
				strMethod.ToLower().Trim(),
				"'>"
			}));
			foreach (KeyValuePair<string, string> keyValuePair in dictionary)
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					"<input type='hidden' name='",
					keyValuePair.Key,
					"' value='",
					keyValuePair.Value,
					"'/>"
				}));
			}
			stringBuilder.Append("<input type='submit' value='" + strButtonValue + "' style='display:none;' onclick='sendTo();'></form>");
			string str = AliPaySubmit.CreateLinkStr(dictionary);
			string str2 = AliPaySubmit.GATEWAY_NEW + str;
			stringBuilder.Append("<script>function sendTo(){_AP.pay(\"" + str2 + "\");};sendTo();</script>");
			return stringBuilder.ToString();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000384C File Offset: 0x00001A4C
		public static string Query_timestamp()
		{
			string url = string.Concat(new string[]
			{
				AliPaySubmit.GATEWAY_NEW,
				"service=query_timestamp&partner=",
				AliPayConfig.Partner,
				"&_input_charset=",
				AliPayConfig.Input_charset
			});
			XmlTextReader reader = new XmlTextReader(url);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(reader);
			return xmlDocument.SelectSingleNode("/alipay/response/timestamp/encrypt_key").InnerText;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000038CC File Offset: 0x00001ACC
		public static string CreateLinkStr(Dictionary<string, string> param)
		{
			string text = string.Empty;
			int num = 0;
			foreach (KeyValuePair<string, string> keyValuePair in param)
			{
				try
				{
					string text2 = HttpUtility.UrlEncode(keyValuePair.Value, Encoding.UTF8);
					if (num == param.Count - 1)
					{
						text = text + keyValuePair.Key + "=" + text2;
					}
					else
					{
						text = string.Concat(new string[]
						{
							text,
							keyValuePair.Key,
							"=",
							text2,
							"&"
						});
					}
				}
				catch (Exception)
				{
					throw new Exception("创建链接错误！");
				}
				num++;
			}
			return text;
		}

		// Token: 0x04000013 RID: 19
		private static string GATEWAY_NEW = "https://mapi.alipay.com/gateway.do?";

		// Token: 0x04000014 RID: 20
		private static string _private_key = "";

		// Token: 0x04000015 RID: 21
		private static string _input_charset = "";

		// Token: 0x04000016 RID: 22
		private static string _sign_type = "";
	}
}
