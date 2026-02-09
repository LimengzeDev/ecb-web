using System;
using System.Collections.Generic;
using com.igetui.api.openservice;
using com.igetui.api.openservice.igetui;
using com.igetui.api.openservice.igetui.template;
using ECB.API.Common;

namespace Getui
{
	// Token: 0x0200002B RID: 43
	public class PushMessage
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x000080C0 File Offset: 0x000062C0
		public PushMessage()
		{
			PushMessage.HOST = ConfigHelper.GetConfigString("HOST");
			PushMessage.APPID = ConfigHelper.GetConfigString("APPID");
			PushMessage.APPKEY = ConfigHelper.GetConfigString("APPKEY");
			PushMessage.MASTERSECRET = ConfigHelper.GetConfigString("MASTERSECRET");
			PushMessage.DeviceToken = ConfigHelper.GetConfigString("DeviceToken");
			Environment.SetEnvironmentVariable("needDetails", "true");
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00008134 File Offset: 0x00006334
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
				string text = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text;
			}
			return result;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000081EC File Offset: 0x000063EC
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
				string text = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text;
			}
			return result;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000082A4 File Offset: 0x000064A4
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
				string text = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text;
			}
			return result;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000835C File Offset: 0x0000655C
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
				string text = gtPush.pushMessageToSingle(singleMessage, target, requestId);
				result = text;
			}
			return result;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00008414 File Offset: 0x00006614
		public string PushMessageToList(TransmissionTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			string result;
			if (ClientIdList.Count > 0)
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

		// Token: 0x060000EA RID: 234 RVA: 0x0000851C File Offset: 0x0000671C
		public string PushMessageToList(NotificationTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			string result;
			if (ClientIdList.Count > 0)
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

		// Token: 0x060000EB RID: 235 RVA: 0x00008624 File Offset: 0x00006824
		public string PushMessageToList(LinkTemplate template, List<string> ClientIdList)
		{
			IGtPush gtPush = new IGtPush(PushMessage.HOST, PushMessage.APPKEY, PushMessage.MASTERSECRET);
			template.AppId = PushMessage.APPID;
			template.AppKey = PushMessage.APPKEY;
			ListMessage listMessage = new ListMessage();
			listMessage.IsOffline = true;
			listMessage.OfflineExpireTime = 43200000L;
			listMessage.Data = template;
			string result;
			if (ClientIdList.Count > 0)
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

		// Token: 0x060000EC RID: 236 RVA: 0x0000872C File Offset: 0x0000692C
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

		// Token: 0x060000ED RID: 237 RVA: 0x000087D8 File Offset: 0x000069D8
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

		// Token: 0x060000EE RID: 238 RVA: 0x00008884 File Offset: 0x00006A84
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

		// Token: 0x060000EF RID: 239 RVA: 0x00008930 File Offset: 0x00006B30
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

		// Token: 0x040000CC RID: 204
		private static string HOST = "http://sdk.open.api.igexin.com/apiex.htm";

		// Token: 0x040000CD RID: 205
		private static string APPID = "";

		// Token: 0x040000CE RID: 206
		private static string APPKEY = "";

		// Token: 0x040000CF RID: 207
		private static string MASTERSECRET = "";

		// Token: 0x040000D0 RID: 208
		private static string DeviceToken = "";
	}
}
