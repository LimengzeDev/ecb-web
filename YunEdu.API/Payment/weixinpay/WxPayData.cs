using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using Newtonsoft.Json;

namespace YunEdu.API.Payment.weixinpay
{
	// Token: 0x0200000E RID: 14
	public class WxPayData
	{
		// Token: 0x06000076 RID: 118 RVA: 0x0000591A File Offset: 0x00003B1A
		public void SetValue(string key, object value)
		{
			this.m_values[key] = value;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000592C File Offset: 0x00003B2C
		public object GetValue(string key)
		{
			object result = null;
			this.m_values.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00005950 File Offset: 0x00003B50
		public bool IsSet(string key)
		{
			object obj = null;
			this.m_values.TryGetValue(key, out obj);
			return null != obj;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005980 File Offset: 0x00003B80
		public string ToXml()
		{
			if (0 == this.m_values.Count)
			{
				WxLog.Error(base.GetType().ToString(), "WxPayData数据为空!");
				throw new WxPayException("WxPayData数据为空!");
			}
			string text = "<xml>";
			foreach (KeyValuePair<string, object> keyValuePair in this.m_values)
			{
				if (keyValuePair.Value == null)
				{
					WxLog.Error(base.GetType().ToString(), "WxPayData内部含有值为null的字段!");
					throw new WxPayException("WxPayData内部含有值为null的字段!");
				}
				if (keyValuePair.Value.GetType() == typeof(int))
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						"<",
						keyValuePair.Key,
						">",
						keyValuePair.Value,
						"</",
						keyValuePair.Key,
						">"
					});
				}
				else
				{
					if (!(keyValuePair.Value.GetType() == typeof(string)))
					{
						WxLog.Error(base.GetType().ToString(), "WxPayData字段数据类型错误!");
						throw new WxPayException("WxPayData字段数据类型错误!");
					}
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						"<",
						keyValuePair.Key,
						"><![CDATA[",
						keyValuePair.Value,
						"]]></",
						keyValuePair.Key,
						">"
					});
				}
			}
			text += "</xml>";
			return text;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005B98 File Offset: 0x00003D98
		public SortedDictionary<string, object> FromXml(string xml)
		{
			if (string.IsNullOrEmpty(xml))
			{
				WxLog.Error(base.GetType().ToString(), "将空的xml串转换为WxPayData不合法!");
				throw new WxPayException("将空的xml串转换为WxPayData不合法!");
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			XmlNode firstChild = xmlDocument.FirstChild;
			XmlNodeList childNodes = firstChild.ChildNodes;
			foreach (object obj in childNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				this.m_values[xmlElement.Name] = xmlElement.InnerText;
			}
			try
			{
				if (this.m_values["return_code"] != "SUCCESS")
				{
					return this.m_values;
				}
				this.CheckSign();
			}
			catch (WxPayException ex)
			{
				throw new WxPayException(ex.Message);
			}
			return this.m_values;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00005CCC File Offset: 0x00003ECC
		public string ToUrl()
		{
			string text = "";
			foreach (KeyValuePair<string, object> keyValuePair in this.m_values)
			{
				if (keyValuePair.Value == null)
				{
					WxLog.Error(base.GetType().ToString(), "WxPayData内部含有值为null的字段!");
					throw new WxPayException("WxPayData内部含有值为null的字段!");
				}
				if (keyValuePair.Key != "sign" && keyValuePair.Value.ToString() != "")
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						keyValuePair.Key,
						"=",
						keyValuePair.Value,
						"&"
					});
				}
			}
			text = text.Trim(new char[]
			{
				'&'
			});
			return text;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00005DF8 File Offset: 0x00003FF8
		public string ToJson()
		{
			return JsonConvert.SerializeObject(this.m_values);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005E18 File Offset: 0x00004018
		public string ToPrintStr()
		{
			string text = "";
			foreach (KeyValuePair<string, object> keyValuePair in this.m_values)
			{
				if (keyValuePair.Value == null)
				{
					WxLog.Error(base.GetType().ToString(), "WxPayData内部含有值为null的字段!");
					throw new WxPayException("WxPayData内部含有值为null的字段!");
				}
				text += string.Format("{0}={1}<br>", keyValuePair.Key, keyValuePair.Value.ToString());
			}
			WxLog.Debug(base.GetType().ToString(), "Print in Web Page : " + text);
			return text;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00005EF0 File Offset: 0x000040F0
		public string MakeSign()
		{
			string text = this.ToUrl();
			text = text + "&key=" + WxPayConfig.KEY;
			MD5 md = MD5.Create();
			byte[] array = md.ComputeHash(Encoding.UTF8.GetBytes(text));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in array)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString().ToUpper();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005F80 File Offset: 0x00004180
		public bool CheckSign()
		{
			if (!this.IsSet("sign"))
			{
				WxLog.Error(base.GetType().ToString(), "WxPayData签名存在但不合法!");
				throw new WxPayException("WxPayData签名存在但不合法!");
			}
			if (this.GetValue("sign") == null || this.GetValue("sign").ToString() == "")
			{
				WxLog.Error(base.GetType().ToString(), "WxPayData签名存在但不合法!");
				throw new WxPayException("WxPayData签名存在但不合法!");
			}
			string b = this.GetValue("sign").ToString();
			string a = this.MakeSign();
			if (a == b)
			{
				return true;
			}
			WxLog.Error(base.GetType().ToString(), "WxPayData签名验证错误!");
			throw new WxPayException("WxPayData签名验证错误!");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006060 File Offset: 0x00004260
		public SortedDictionary<string, object> GetValues()
		{
			return this.m_values;
		}

		// Token: 0x04000028 RID: 40
		private SortedDictionary<string, object> m_values = new SortedDictionary<string, object>();
	}
}
