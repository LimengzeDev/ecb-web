using System;
using System.Collections.Generic;
using System.Web;
using com.igetui.api.openservice.igetui.template;
using Getui;

namespace ECB.API.Web.api
{
	// Token: 0x0200008B RID: 139
	public class IGetui : IHttpHandler
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x00085E98 File Offset: 0x00084098
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["action"];
			if (!string.IsNullOrWhiteSpace(text) && this.VerifyUser(context))
			{
				string text2 = text;
				switch (text2)
				{
				case "pushMessageToAppTrans":
					this.pushMessageToAppTrans(context);
					break;
				case "pushMessageToAppNoti":
					this.pushMessageToAppNoti(context);
					break;
				case "pushMessageToAppLink":
					this.pushMessageToAppLink(context);
					break;
				case "PushMessageToSingleTrans":
					this.PushMessageToSingleTrans(context);
					break;
				case "PushMessageToSingleNoti":
					this.PushMessageToSingleNoti(context);
					break;
				case "PushMessageToSingleLink":
					this.PushMessageToSingleLink(context);
					break;
				case "PushMessageToSingleNotyPop":
					this.PushMessageToSingleNotyPop(context);
					break;
				case "PushMessageToListTrans":
					this.PushMessageToListTrans(context);
					break;
				case "PushMessageToListNoti":
					this.PushMessageToListNoti(context);
					break;
				case "PushMessageToListLink":
					this.PushMessageToListLink(context);
					break;
				case "singleBatch":
					this.singleBatch(context);
					break;
				}
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00086054 File Offset: 0x00084254
		public void pushMessageToAppTrans(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					throw new Exception("透传内容不能为空！");
				}
				string transmissionContent = context.Request.Form["TransmissionContent"];
				string begin = "";
				string end = "";
				string transmissionType = "2";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				TransmissionTemplate template = template.TransmissionTemplate(transmissionContent, begin, end, transmissionType);
				s = this.push.pushMessageToApp(template, null, null, null);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x000861F0 File Offset: 0x000843F0
		public void pushMessageToAppNoti(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				string transmissionContent = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					transmissionContent = context.Request.Form["TransmissionContent"];
				}
				string begin = "";
				string end = "";
				string transmissionType = "1";
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				NotificationTemplate template = template.NotificationTemplate(title, text, transmissionContent, begin, end, transmissionType, logo, logoUrl);
				s = this.push.pushMessageToApp(template, null, null, null);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00086498 File Offset: 0x00084698
		public void pushMessageToAppLink(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["Url"]))
				{
					throw new Exception("网页链接地址不能为空！");
				}
				string url = context.Request.Form["Url"];
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				LinkTemplate template = template.LinkTemplate(title, text, url, logo, logoUrl);
				s = this.push.pushMessageToApp(template, null, null, null);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00086690 File Offset: 0x00084890
		public void PushMessageToSingleTrans(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["ClientId"]))
				{
					throw new Exception("用户ClientId不能为空！");
				}
				string clientId = context.Request.Form["ClientId"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					throw new Exception("透传内容不能为空！");
				}
				string transmissionContent = context.Request.Form["TransmissionContent"];
				string begin = "";
				string end = "";
				string transmissionType = "2";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				TransmissionTemplate template = template.TransmissionTemplate(transmissionContent, begin, end, transmissionType);
				s = this.push.PushMessageToSingle(template, clientId);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00086878 File Offset: 0x00084A78
		public void PushMessageToSingleNoti(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["ClientId"]))
				{
					throw new Exception("用户ClientId不能为空！");
				}
				string clientId = context.Request.Form["ClientId"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				string transmissionContent = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					transmissionContent = context.Request.Form["TransmissionContent"];
				}
				string begin = "";
				string end = "";
				string transmissionType = "1";
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				NotificationTemplate template = template.NotificationTemplate(title, text, transmissionContent, begin, end, transmissionType, logo, logoUrl);
				s = this.push.PushMessageToSingle(template, clientId);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00086B6C File Offset: 0x00084D6C
		public void PushMessageToSingleLink(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["ClientId"]))
				{
					throw new Exception("用户ClientId不能为空！");
				}
				string clientId = context.Request.Form["ClientId"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["Url"]))
				{
					throw new Exception("网页链接地址不能为空！");
				}
				string url = context.Request.Form["Url"];
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				LinkTemplate template = template.LinkTemplate(title, text, url, logo, logoUrl);
				s = this.push.PushMessageToSingle(template, clientId);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00086DB0 File Offset: 0x00084FB0
		public void PushMessageToSingleNotyPop(HttpContext context)
		{
			string s = "";
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["ClientId"]))
				{
					throw new Exception("用户ClientId不能为空！");
				}
				string clientId = context.Request.Form["ClientId"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string content = context.Request.Form["text"];
				string loadTitle = "新版本下载";
				if (string.IsNullOrWhiteSpace(context.Request.Form["LoadUrl"]))
				{
					throw new Exception("下载地址地址不能为空！");
				}
				string loadUrl = context.Request.Form["LoadUrl"];
				string popTitle = "版本更新";
				string popImage = "";
				string popContent = "";
				string popButton = "下载";
				string popButton2 = "取消";
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["LoadTitle"]))
				{
					loadTitle = context.Request.Form["LoadTitle"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["PopTitle"]))
				{
					popTitle = context.Request.Form["PopTitle"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["PopImage"]))
				{
					popImage = context.Request.Form["PopImage"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["PopContent"]))
				{
					popContent = context.Request.Form["PopContent"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["PopButton1"]))
				{
					popButton = context.Request.Form["PopButton1"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["PopButton2"]))
				{
					popButton2 = context.Request.Form["PopButton2"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				NotyPopLoadTemplate template = template.NotyPopLoadTemplate(title, content, popTitle, popImage, popContent, loadTitle, loadUrl, popButton, popButton2, logo, logoUrl);
				s = this.push.PushMessageToSingle(template, clientId);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00087174 File Offset: 0x00085374
		public void PushMessageToListTrans(HttpContext context)
		{
			string s = "";
			try
			{
				List<string> list = new List<string>();
				if (string.IsNullOrWhiteSpace(context.Request.Form["ListClientId"]))
				{
					throw new Exception("用户listClientId不能为空！");
				}
				list = new List<string>(context.Request.Form["ListClientId"].Split(new char[]
				{
					','
				}));
				if (list.Count <= 0)
				{
					throw new Exception("用户listClientId不能为空！");
				}
				if (string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					throw new Exception("透传内容不能为空！");
				}
				string transmissionContent = context.Request.Form["TransmissionContent"];
				string begin = "";
				string end = "";
				string transmissionType = "2";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				TransmissionTemplate template = template.TransmissionTemplate(transmissionContent, begin, end, transmissionType);
				s = this.push.PushMessageToList(template, list);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00087390 File Offset: 0x00085590
		public void PushMessageToListNoti(HttpContext context)
		{
			string s = "";
			try
			{
				List<string> list = new List<string>();
				if (string.IsNullOrWhiteSpace(context.Request.Form["ListClientId"]))
				{
					throw new Exception("用户listClientId不能为空！");
				}
				list = new List<string>(context.Request.Form["ListClientId"].Split(new char[]
				{
					','
				}));
				if (list.Count <= 0)
				{
					throw new Exception("用户listClientId不能为空！");
				}
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				string transmissionContent = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionContent"]))
				{
					transmissionContent = context.Request.Form["TransmissionContent"];
				}
				string begin = "";
				string end = "";
				string transmissionType = "1";
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["begin"]))
				{
					begin = context.Request.Form["begin"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["end"]))
				{
					end = context.Request.Form["end"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["TransmissionType"]))
				{
					transmissionType = context.Request.Form["TransmissionType"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				NotificationTemplate template = template.NotificationTemplate(title, text, transmissionContent, begin, end, transmissionType, logo, logoUrl);
				s = this.push.PushMessageToList(template, list);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x000876B8 File Offset: 0x000858B8
		public void PushMessageToListLink(HttpContext context)
		{
			string s = "";
			try
			{
				List<string> list = new List<string>();
				if (string.IsNullOrWhiteSpace(context.Request.Form["ListClientId"]))
				{
					throw new Exception("用户listClientId不能为空！");
				}
				list = new List<string>(context.Request.Form["ListClientId"].Split(new char[]
				{
					','
				}));
				if (list.Count <= 0)
				{
					throw new Exception("用户listClientId不能为空！");
				}
				if (string.IsNullOrWhiteSpace(context.Request.Form["title"]))
				{
					throw new Exception("通知栏标题不能为空！");
				}
				string title = context.Request.Form["title"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["text"]))
				{
					throw new Exception("通知栏内容不能为空！");
				}
				string text = context.Request.Form["text"];
				if (string.IsNullOrWhiteSpace(context.Request.Form["Url"]))
				{
					throw new Exception("网页链接地址不能为空！");
				}
				string url = context.Request.Form["Url"];
				string logo = "";
				string logoUrl = "";
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logo"]))
				{
					logo = context.Request.Form["logo"];
				}
				if (!string.IsNullOrWhiteSpace(context.Request.Form["logoUrl"]))
				{
					logoUrl = context.Request.Form["logoUrl"];
				}
				LinkTemplate template = template.LinkTemplate(title, text, url, logo, logoUrl);
				s = this.push.PushMessageToList(template, list);
			}
			catch (Exception ex)
			{
				s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message);
			}
			finally
			{
				context.Response.Write(s);
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00087930 File Offset: 0x00085B30
		public void singleBatch(HttpContext context)
		{
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00087934 File Offset: 0x00085B34
		public bool VerifyUser(HttpContext context)
		{
			bool flag = true;
			bool result;
			try
			{
				result = flag;
			}
			catch (Exception ex)
			{
				context.Response.Write(string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message));
				result = flag;
			}
			return result;
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x00087984 File Offset: 0x00085B84
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002DD RID: 733
		private PushMessage push = new PushMessage();
	}
}
