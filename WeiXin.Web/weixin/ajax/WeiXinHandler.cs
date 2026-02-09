using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Common.DEncrypt;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.QyHandle.Factorys;
using YunEdu.Weixin.QyHandle.IHandles;
using YunEdu.Weixin.Tencent;
using YunEdu.Weixin.Utilities;

namespace WeiXin.Web.weixin.ajax
{
	// Token: 0x0200000D RID: 13
	public class WeiXinHandler : IHttpHandler
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00004DD8 File Offset: 0x00002FD8
		public void ProcessRequest(HttpContext context)
		{
			if (this.InitCorpConfig())
			{
				string text = string.Empty;
				if (HttpContext.Current.Request.HttpMethod.ToUpper() == "POST")
				{
					using (Stream inputStream = HttpContext.Current.Request.InputStream)
					{
						byte[] array = new byte[inputStream.Length];
						inputStream.Read(array, 0, (int)inputStream.Length);
						text = Encoding.UTF8.GetString(array);
					}
					if (!string.IsNullOrEmpty(text))
					{
						this.HttpPostProcess(text);
						return;
					}
				}
				else
				{
					this.HttpGetProcess();
				}
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004E84 File Offset: 0x00003084
		private bool InitCorpConfig()
		{
			bool result = false;
			string authority = HttpContext.Current.Request.Url.Authority;
			WeiXinHandler.ValidateConfig validateConfig = null;
			if (WeiXinHandler._corpConfigList != null && WeiXinHandler._corpConfigList.ContainsKey(authority) && WeiXinHandler._corpConfigList[authority].UserdTimeLimit > DateTime.Now)
			{
				validateConfig = WeiXinHandler._corpConfigList[authority];
			}
			else
			{
				string domainName = "http://" + HttpContext.Current.Request.Url.Authority;
				WeiXin.BLL.wx_config wx_config = new WeiXin.BLL.wx_config();
				WeiXin.BLL.wx_agent_config wx_agent_config = new WeiXin.BLL.wx_agent_config();
				WeiXin.Model.wx_config model = wx_config.GetModel(domainName);
				if (model != null)
				{
					WeiXin.Model.wx_agent_config wx_agent_config2 = wx_agent_config.GetModelList(model.ConfigId).FirstOrDefault<WeiXin.Model.wx_agent_config>();
					if (wx_agent_config2 != null)
					{
						validateConfig = new WeiXinHandler.ValidateConfig();
						validateConfig.IsEnable = model.IsEnabled;
						validateConfig.Indate = DateTime.Parse(DESEncrypt.Decrypt(model.Indate, "Xue@Yun%66"));
						validateConfig.CorpId = model.CorpID;
						validateConfig.Token = wx_agent_config2.Token;
						validateConfig.EncodingAESKey = wx_agent_config2.EncodingAESKey;
						validateConfig.UserdTimeLimit = DateTime.Now.AddMinutes((double)this._userTimeSpan);
					}
				}
			}
			if (validateConfig != null && validateConfig.IsEnable && DateTime.Now <= validateConfig.Indate)
			{
				if (!WeiXinHandler._corpConfigList.ContainsKey(authority))
				{
					WeiXinHandler._corpConfigList.Add(authority, validateConfig);
				}
				else
				{
					WeiXinHandler._corpConfigList[authority] = validateConfig;
				}
				this._corpId = validateConfig.CorpId;
				this._corpToken = validateConfig.Token;
				this._EncodingAESKey = validateConfig.EncodingAESKey;
				result = true;
			}
			return result;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00005020 File Offset: 0x00003220
		private void HttpGetProcess()
		{
			string echostr = HttpContext.Current.Request.QueryString["echoStr"];
			string signature = HttpContext.Current.Request.QueryString["msg_signature"];
			string timestamp = HttpContext.Current.Request.QueryString["timestamp"];
			string nonce = HttpContext.Current.Request.QueryString["nonce"];
			string text = "";
			if (CommonApi.CheckSignature(this._corpToken, signature, timestamp, nonce, this._corpId, this._EncodingAESKey, echostr, ref text) && !string.IsNullOrEmpty(text))
			{
				HttpContext.Current.Response.Write(text);
				HttpContext.Current.Response.End();
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000050E4 File Offset: 0x000032E4
		private void HttpPostProcess(string postStr)
		{
			string text = HttpContext.Current.Request.QueryString["echoStr"];
			string sMsgSignature = HttpContext.Current.Request.QueryString["msg_signature"];
			string sTimeStamp = HttpContext.Current.Request.QueryString["timestamp"];
			string sNonce = HttpContext.Current.Request.QueryString["nonce"];
			WXBizMsgCrypt wxbizMsgCrypt = new WXBizMsgCrypt(this._corpToken, this._EncodingAESKey, this._corpId);
			string requestXml = "";
			if (wxbizMsgCrypt.DecryptMsg(sMsgSignature, sTimeStamp, sNonce, postStr, ref requestXml) == 0)
			{
				IQyHandle qyHandle = QyHandleFactory.CreateHandle(requestXml);
				string text2 = qyHandle.HandleRequest();
				if (!string.IsNullOrEmpty(text2))
				{
					string s = "";
					sTimeStamp = DateTime.Now.DateTimeToInt().ToString();
					wxbizMsgCrypt.EncryptMsg(text2, sTimeStamp, sNonce, ref s);
					HttpContext.Current.Response.ContentEncoding = Encoding.UTF8;
					HttpContext.Current.Response.Write(s);
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000051F5 File Offset: 0x000033F5
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000080 RID: 128
		private static Dictionary<string, WeiXinHandler.ValidateConfig> _corpConfigList = new Dictionary<string, WeiXinHandler.ValidateConfig>();

		// Token: 0x04000081 RID: 129
		public string _corpToken = "";

		// Token: 0x04000082 RID: 130
		public string _EncodingAESKey = "";

		// Token: 0x04000083 RID: 131
		public string _corpId = "";

		// Token: 0x04000084 RID: 132
		private int _userTimeSpan = 30;

		// Token: 0x0200000E RID: 14
		private class ValidateConfig
		{
			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000043 RID: 67 RVA: 0x00005235 File Offset: 0x00003435
			// (set) Token: 0x06000044 RID: 68 RVA: 0x0000523D File Offset: 0x0000343D
			public bool IsEnable { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000045 RID: 69 RVA: 0x00005246 File Offset: 0x00003446
			// (set) Token: 0x06000046 RID: 70 RVA: 0x0000524E File Offset: 0x0000344E
			public DateTime Indate { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000047 RID: 71 RVA: 0x00005257 File Offset: 0x00003457
			// (set) Token: 0x06000048 RID: 72 RVA: 0x0000525F File Offset: 0x0000345F
			public string CorpId { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000049 RID: 73 RVA: 0x00005268 File Offset: 0x00003468
			// (set) Token: 0x0600004A RID: 74 RVA: 0x00005270 File Offset: 0x00003470
			public string Token { get; set; }

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600004B RID: 75 RVA: 0x00005279 File Offset: 0x00003479
			// (set) Token: 0x0600004C RID: 76 RVA: 0x00005281 File Offset: 0x00003481
			public string EncodingAESKey { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600004D RID: 77 RVA: 0x0000528A File Offset: 0x0000348A
			// (set) Token: 0x0600004E RID: 78 RVA: 0x00005292 File Offset: 0x00003492
			public DateTime UserdTimeLimit { get; set; }
		}
	}
}
