using System;
using Newtonsoft.Json;
using YunEdu.Weixin.Entities;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Helpers;
using YunEdu.Weixin.Utilities;

namespace YunEdu.Weixin.Apis
{
	// Token: 0x02000004 RID: 4
	public class QySendMessageApi
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002215 File Offset: 0x00000415
		// (set) Token: 0x0600000E RID: 14 RVA: 0x0000221D File Offset: 0x0000041D
		public string ConfigId { get; set; }

		// Token: 0x0600000F RID: 15 RVA: 0x00002226 File Offset: 0x00000426
		public QySendMessageApi()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000222E File Offset: 0x0000042E
		public QySendMessageApi(string configId)
		{
			this.ConfigId = configId;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002240 File Offset: 0x00000440
		public QySendMessageResult SendMessage(QySendMessageBase message)
		{
			string accessToken = CommonApi.GetAccessToken(this.ConfigId);
			if (!string.IsNullOrEmpty(accessToken))
			{
				string url = "https://qyapi.weixin.qq.com/cgi-bin/message/send?access_token=" + accessToken;
				string postDataStr = JsonConvert.SerializeObject(message);
				QySendMessageResult qySendMessageResult = CommonHttpUtility.HttpPost<QySendMessageResult>(url, postDataStr);
				if (qySendMessageResult.errcode == ReturnCode_QY.请求成功)
				{
					LogHelper.AddInfoLog(string.Format("微信推送消息：推送成功！推送应用ID：{0}，推送人：{1}，推送成功！", message.agentid.ToString(), message.touser));
				}
				else
				{
					LogHelper.AddErrorLog(string.Format("微信推送消息：推送失败！推送应用ID：{0}，推送人：{1}，错误信息：{2}！", message.agentid.ToString(), message.touser, qySendMessageResult.errmsg));
				}
				return qySendMessageResult;
			}
			return null;
		}
	}
}
