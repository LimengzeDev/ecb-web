using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin.Cache;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Helpers;
using YunEdu.Weixin.Tencent;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x0200000A RID: 10
	public class CommonApi
	{
		// Token: 0x06000056 RID: 86 RVA: 0x00004C2C File Offset: 0x00002E2C
		public static string GetAgentId(AgentList agent, string configId = "")
		{
			string result = string.Empty;
			QyGetAgentListResult agentList = CommonApi.GetAgentList(configId);
			if (agentList != null)
			{
				IEnumerable<QyGetAgentResult> source = from t in agentList.agentlist
				where t.name == agent.ToString()
				select t;
				if (source.Count<QyGetAgentResult>() > 0)
				{
					result = source.FirstOrDefault<QyGetAgentResult>().agentid.ToString();
				}
				else
				{
					int agent2 = (int)agent;
					result = agent2.ToString();
				}
			}
			return result;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004CC8 File Offset: 0x00002EC8
		public static string GetAgentId(string agentName, string configId = "")
		{
			string result = string.Empty;
			QyGetAgentListResult agentList = CommonApi.GetAgentList(configId);
			if (agentList != null)
			{
				IEnumerable<QyGetAgentResult> source = from t in agentList.agentlist
				where t.name == agentName
				select t;
				if (source.Count<QyGetAgentResult>() > 0)
				{
					result = source.FirstOrDefault<QyGetAgentResult>().agentid.ToString();
				}
				else
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004D3B File Offset: 0x00002F3B
		public static string GetAccessToken(string configId = "")
		{
			return CommonApi.GetToken(configId).access_token;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004D48 File Offset: 0x00002F48
		public static string GetCorpId(string configId = "")
		{
			return CommonApi.GetToken(configId).corpId;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00004D55 File Offset: 0x00002F55
		public static string GetTicket()
		{
			return CommonApi.GetJsApiTicket().ticket;
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00004D64 File Offset: 0x00002F64
		public static AccessTokenResult GetToken(string configId = "")
		{
			string key = string.Empty;
			if (string.IsNullOrEmpty(configId))
			{
				key = HttpContext.Current.Request.Url.Authority;
			}
			else
			{
				key = configId;
			}
			key = ApiUtility.GetFullCacheKey(CacheNameSpace.Token, key);
			AccessTokenResult accessTokenResult = LocalCache.Get<AccessTokenResult>(key);
			if (accessTokenResult == null || string.IsNullOrEmpty(accessTokenResult.access_token) || accessTokenResult.ExpiresTime <= DateTime.Now)
			{
				accessTokenResult = CommonApi.GetTokenResult(configId);
			}
			LocalCache.Add(key, accessTokenResult);
			return accessTokenResult;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004DD8 File Offset: 0x00002FD8
		public static AccessTokenResult GetTokenResult(string configId = "")
		{
			YunEdu.BLL.wx_config wx_config = new YunEdu.BLL.wx_config();
			string text = string.Empty;
			string text2 = string.Empty;
			string empty = string.Empty;
			if (!string.IsNullOrEmpty(configId))
			{
				YunEdu.Model.wx_config model = wx_config.GetModel(new Guid(configId));
				if (model != null && model.IsEnabled && !string.IsNullOrEmpty(model.Indate))
				{
					DateTime t = DateTime.Parse(DESEncrypt.Decrypt(model.Indate, "Xue@Yun%66"));
					if (DateTime.Now <= t)
					{
						text = model.CorpID;
						text2 = model.Secret;
					}
				}
			}
			else
			{
				string authority = HttpContext.Current.Request.Url.Authority;
				string text3 = "http://" + HttpContext.Current.Request.Url.Authority;
				DataSet list = wx_config.GetList(string.Format("DomainName='{0}'", DESEncrypt.Encrypt(text3, "Xue@Yun%66")));
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = list.Tables[0].Rows[0];
					if (dataRow["IsEnabled"] != null && (dataRow["IsEnabled"].ToString() == "1" || dataRow["IsEnabled"].ToString().ToLower() == "true") && dataRow["Indate"] != null)
					{
						DateTime t2 = DateTime.Parse(DESEncrypt.Decrypt(dataRow["Indate"].ToString(), "Xue@Yun%66"));
						if (DateTime.Now <= t2)
						{
							text = dataRow["CorpID"].ToString();
							text2 = dataRow["Secret"].ToString();
						}
					}
				}
			}
			AccessTokenResult accessTokenResult = new AccessTokenResult();
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/gettoken?corpid=" + text + "&corpsecret=" + text2;
				accessTokenResult = CommonHttpUtility.HttpGet<AccessTokenResult>(url, "");
				accessTokenResult.corpId = text;
				accessTokenResult.createTime = DateTime.Now;
				accessTokenResult.ExpiresTime = DateTimeUtility.GetExpireTime(accessTokenResult.expires_in);
			}
			return accessTokenResult;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00005024 File Offset: 0x00003224
		public static JsApiTicketResult GetJsApiTicket()
		{
			string key = CommonApi.GetCorpId("");
			key = ApiUtility.GetFullCacheKey(CacheNameSpace.JsApiTicket, key);
			JsApiTicketResult jsApiTicketResult = LocalCache.Get<JsApiTicketResult>(key);
			if (jsApiTicketResult == null || string.IsNullOrEmpty(jsApiTicketResult.ticket) || jsApiTicketResult.ExpiresTime <= DateTime.Now)
			{
				jsApiTicketResult = CommonApi.GetJsApiTicketResult();
			}
			LocalCache.Add(key, jsApiTicketResult);
			LogHelper.AddInfoLog(string.Format("微信：GetJsApiTicket.执行代码:{0}，执行结果:{1},ticket:{2}", jsApiTicketResult.errcode, jsApiTicketResult.errmsg, jsApiTicketResult.ticket));
			return jsApiTicketResult;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000050A4 File Offset: 0x000032A4
		private static JsApiTicketResult GetJsApiTicketResult()
		{
			string url = "https://qyapi.weixin.qq.com/cgi-bin/get_jsapi_ticket?access_token=" + CommonApi.GetAccessToken("");
			JsApiTicketResult jsApiTicketResult = CommonHttpUtility.HttpGet<JsApiTicketResult>(url, "");
			jsApiTicketResult.createTime = DateTime.Now;
			jsApiTicketResult.ExpiresTime = DateTimeUtility.GetExpireTime(jsApiTicketResult.expires_in);
			return jsApiTicketResult;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005108 File Offset: 0x00003308
		public static QyGetAgentResult GetAgent(int agentId, string configId = "")
		{
			QyGetAgentResult result = null;
			QyGetAgentListResult agentList = CommonApi.GetAgentList(configId);
			if (agentList != null)
			{
				IEnumerable<QyGetAgentResult> source = from t in agentList.agentlist
				where t.agentid == agentId
				select t;
				if (source.Count<QyGetAgentResult>() > 0)
				{
					result = source.FirstOrDefault<QyGetAgentResult>();
				}
			}
			return result;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005164 File Offset: 0x00003364
		public static QyGetAgentListResult GetAgentList(string configId = "")
		{
			QyGetAgentListResult qyGetAgentListResult = LocalCache.Get<QyGetAgentListResult>(ApiUtility.GetFullCacheKey(CacheNameSpace.Agent, CommonApi.GetCorpId(configId)));
			if (qyGetAgentListResult == null)
			{
				qyGetAgentListResult = CommonApi.GetAgentListResult(configId);
			}
			return qyGetAgentListResult;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005190 File Offset: 0x00003390
		public static QyGetAgentListResult GetAgentListResult(string configId = "")
		{
			AccessTokenResult token = CommonApi.GetToken(configId);
			string access_token = token.access_token;
			if (!string.IsNullOrEmpty(access_token))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/agent/list?access_token=" + access_token;
				QyGetAgentListResult qyGetAgentListResult = CommonHttpUtility.HttpGet<QyGetAgentListResult>(url, "");
				if (qyGetAgentListResult.errcode == ReturnCode_QY.请求成功)
				{
					LocalCache.Add(ApiUtility.GetFullCacheKey(CacheNameSpace.Agent, token.corpId), qyGetAgentListResult.agentlist);
				}
				return qyGetAgentListResult;
			}
			return null;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000051F0 File Offset: 0x000033F0
		public static bool CheckSignature(string token, string signature, string timestamp, string nonce, string corpId, string encodingAESKey, string echostr, ref string retEchostr)
		{
			WXBizMsgCrypt wxbizMsgCrypt = new WXBizMsgCrypt(token, encodingAESKey, corpId);
			int num = wxbizMsgCrypt.VerifyURL(signature, timestamp, nonce, echostr, ref retEchostr);
			bool result = true;
			if (num != 0)
			{
				result = false;
			}
			return result;
		}
	}
}
