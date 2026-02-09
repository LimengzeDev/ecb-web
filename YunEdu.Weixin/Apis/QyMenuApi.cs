using System;
using Newtonsoft.Json;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.Entities.Menu;
using YunEdu.Weixin.Helpers;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x02000003 RID: 3
	public class QyMenuApi
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000020C9 File Offset: 0x000002C9
		// (set) Token: 0x06000007 RID: 7 RVA: 0x000020D1 File Offset: 0x000002D1
		public string ConfigId { get; set; }

		// Token: 0x06000008 RID: 8 RVA: 0x000020DA File Offset: 0x000002DA
		public QyMenuApi()
		{
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020E2 File Offset: 0x000002E2
		public QyMenuApi(string configId)
		{
			this.ConfigId = configId;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020F4 File Offset: 0x000002F4
		public QyMenuJsonList GetMenuList(string agentid)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/menu/get?access_token={0}&agentid={1}", accessToken, agentid);
				return CommonHttpUtility.HttpGet<QyMenuJsonList>(url, "");
			}
			return null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002134 File Offset: 0x00000334
		public QyJsonResult CreateMenu(QyMenuJson menuJson, string agentid)
		{
			QyJsonResult result = new QyJsonResult();
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string text = string.Format("https://qyapi.weixin.qq.com/cgi-bin/menu/create?access_token={0}&agentid={1}", accessToken, agentid);
				LogHelper.AddInfoLog("创建微信菜单，链接地址：" + text);
				string postDataStr = JsonConvert.SerializeObject(menuJson);
				result = CommonHttpUtility.HttpPost<QyJsonResult>(text, postDataStr);
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002188 File Offset: 0x00000388
		public QyJsonResult DeleteMenu(string agentid)
		{
			QyJsonResult qyJsonResult = new QyJsonResult();
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				LogHelper.AddErrorLog("删除微信菜单发生错误，错误信息：微信凭据为空！");
				qyJsonResult.errcode = ReturnCode_QY.access_token超时;
				qyJsonResult.errmsg = "微信凭据为空";
				return qyJsonResult;
			}
			if (string.IsNullOrEmpty(agentid))
			{
				LogHelper.AddErrorLog("删除微信菜单发生错误，错误信息：指定的应用为空！");
				qyJsonResult.errcode = ReturnCode_QY.不合法的agentid;
				qyJsonResult.errmsg = "指定的应用为空";
				return qyJsonResult;
			}
			string url = string.Format("https://qyapi.weixin.qq.com/cgi-bin/menu/delete?access_token={0}&agentid={1}", accessToken, agentid);
			return CommonHttpUtility.HttpGet<QyJsonResult>(url, "");
		}
	}
}
