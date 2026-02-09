using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using com.igetui.api.openservice.igetui;
using com.igetui.api.openservice.igetui.template;
using ECB.API.Common;

namespace Getui
{
	// Token: 0x0200000A RID: 10
	public class PushMessage
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00005578 File Offset: 0x00003778
		public PushMessage()
		{
			PushMessage.HOST = ConfigHelper.GetConfigString("HOST");
			PushMessage.APPID = ConfigHelper.GetConfigString("APPID");
			PushMessage.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			PushMessage.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
			PushMessage.DeviceToken = ConfigHelper.GetConfigString("DeviceToken");
			Environment.SetEnvironmentVariable("needDetails", "true");
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000055EC File Offset: 0x000037EC
		public string PushMessageToSingle(TransmissionTemplate template, string ClientId)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			SingleMessage singleMessage = new SingleMessage();
			singleMessage.IsOffline = true;
			singleMessage.OfflineExpireTime = 43200000L;
			singleMessage.Data = template;
			Target target = new Target();
			target.appId = PushMessage.APPID;
			target.clientId = ClientId;
			string result;
			try
			{
				string text = gtPush.pushMessageToSingle(singleMessage, target);
				result = text;
			}
			catch (RequestException ex)
			{
				string requestId = ex.RequestId;
				string text2 = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text2;
			}
			return result;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000056A4 File Offset: 0x000038A4
		public string PushMessageToSingle(NotificationTemplate template, string ClientId)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			SingleMessage singleMessage = new SingleMessage();
			singleMessage.IsOffline = true;
			singleMessage.OfflineExpireTime = 43200000L;
			singleMessage.Data = template;
			Target target = new Target();
			target.appId = PushMessage.APPID;
			target.clientId = ClientId;
			string result;
			try
			{
				string text = gtPush.pushMessageToSingle(singleMessage, target);
				result = text;
			}
			catch (RequestException ex)
			{
				string requestId = ex.RequestId;
				string text2 = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text2;
			}
			return result;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000575C File Offset: 0x0000395C
		public string PushMessageToSingle(LinkTemplate template, string ClientId)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			SingleMessage singleMessage = new SingleMessage();
			singleMessage.IsOffline = true;
			singleMessage.OfflineExpireTime = 43200000L;
			singleMessage.Data = template;
			Target target = new Target();
			target.appId = PushMessage.APPID;
			target.clientId = ClientId;
			string result;
			try
			{
				string text = gtPush.pushMessageToSingle(singleMessage, target);
				result = text;
			}
			catch (RequestException ex)
			{
				string requestId = ex.RequestId;
				string text2 = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text2;
			}
			return result;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005814 File Offset: 0x00003A14
		public string PushMessageToSingle(NotyPopLoadTemplate template, string ClientId)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			SingleMessage singleMessage = new SingleMessage();
			singleMessage.IsOffline = true;
			singleMessage.OfflineExpireTime = 43200000L;
			singleMessage.Data = template;
			Target target = new Target();
			target.appId = PushMessage.APPID;
			target.clientId = ClientId;
			string result;
			try
			{
				string text = gtPush.pushMessageToSingle(singleMessage, target);
				result = text;
			}
			catch (RequestException ex)
			{
				string requestId = ex.RequestId;
				string text2 = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text2;
			}
			return result;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000058CC File Offset: 0x00003ACC
		public string PushMessageToList(TransmissionTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			bool flag = ClientIdList.Count > 0;
			string result;
			if (flag)
			{
				List<Target> list = new List<Target>();
				foreach (string clientId in ClientIdList)
				{
					list.Add(new Target
					{
						appId = PushMessage.APPID,
						clientId = clientId
					});
				}
				string contentId = gtPush.getContentId(listMessage);
				string text = gtPush.pushMessageToList(contentId, list);
				result = text;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000059CC File Offset: 0x00003BCC
		public string PushMessageToList(NotificationTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			bool flag = ClientIdList.Count > 0;
			string result;
			if (flag)
			{
				List<Target> list = new List<Target>();
				foreach (string clientId in ClientIdList)
				{
					list.Add(new Target
					{
						appId = PushMessage.APPID,
						clientId = clientId
					});
				}
				string contentId = gtPush.getContentId(listMessage);
				string text = gtPush.pushMessageToList(contentId, list);
				result = text;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005ACC File Offset: 0x00003CCC
		public string PushMessageToList(LinkTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			bool flag = ClientIdList.Count > 0;
			string result;
			if (flag)
			{
				List<Target> list = new List<Target>();
				foreach (string clientId in ClientIdList)
				{
					list.Add(new Target
					{
						appId = PushMessage.APPID,
						clientId = clientId
					});
				}
				string contentId = gtPush.getContentId(listMessage);
				string text = gtPush.pushMessageToList(contentId, list);
				result = text;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00005BCC File Offset: 0x00003DCC
		public string pushMessageToApp(TransmissionTemplate template, List<string> phoneTypeList = null, List<string> provinceList = null, List<string> tagList = null)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			return gtPush.pushMessageToApp(new AppMessage
			{
				Speed = 100,
				IsOffline = true,
				OfflineExpireTime = 43200000L,
				Data = template,
				AppIdList = new List<string>
				{
					PushMessage.APPID
				},
				PhoneTypeList = phoneTypeList,
				ProvinceList = provinceList,
				TagList = tagList
			});
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005C78 File Offset: 0x00003E78
		public string pushMessageToApp(NotificationTemplate template, List<string> phoneTypeList = null, List<string> provinceList = null, List<string> tagList = null)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			return gtPush.pushMessageToApp(new AppMessage
			{
				Speed = 100,
				IsOffline = true,
				OfflineExpireTime = 43200000L,
				Data = template,
				AppIdList = new List<string>
				{
					PushMessage.APPID
				},
				PhoneTypeList = phoneTypeList,
				ProvinceList = provinceList,
				TagList = tagList
			});
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005D24 File Offset: 0x00003F24
		public string pushMessageToApp(LinkTemplate template, List<string> phoneTypeList = null, List<string> provinceList = null, List<string> tagList = null)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			return gtPush.pushMessageToApp(new AppMessage
			{
				Speed = 100,
				IsOffline = true,
				OfflineExpireTime = 43200000L,
				Data = template,
				AppIdList = new List<string>
				{
					PushMessage.APPID
				},
				PhoneTypeList = phoneTypeList,
				ProvinceList = provinceList,
				TagList = tagList
			});
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005DD0 File Offset: 0x00003FD0
		public string singleBatch(TransmissionTemplate templateTrans, string ClientId1, NotificationTemplate templateNoti, string ClientId2)
		{
			IGtPush push = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			IBatch batch = new BatchImpl(PushMessage.APPKEY, push);
			templateTrans.AppId = PushMessage.APPID;
			templateTrans.AppKey = PushMessage.APPKEY;
			batch.add(new SingleMessage
			{
				IsOffline = true,
				OfflineExpireTime = 43200000L,
				Data = templateTrans
			}, new Target
			{
				appId = PushMessage.APPID,
				clientId = ClientId1
			});
			templateNoti.AppId = PushMessage.APPID;
			templateNoti.AppKey = PushMessage.APPKEY;
			batch.add(new SingleMessage
			{
				IsOffline = true,
				OfflineExpireTime = 43200000L,
				Data = templateNoti
			}, new Target
			{
				appId = PushMessage.APPID,
				clientId = ClientId2
			});
			string result;
			try
			{
				string text = batch.submit();
				result = text;
			}
			catch (Exception ex)
			{
				batch.retry();
				result = ex.Message;
			}
			return result;
		}

		// Token: 0x04000055 RID: 85
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x04000056 RID: 86
		private static string APPID = "";

		// Token: 0x04000057 RID: 87
		private static string APPKEY = "";

		// Token: 0x04000058 RID: 88
		private static string MASTERSECRET = "";

		// Token: 0x04000059 RID: 89
		private static string DeviceToken = "";
	}
}
