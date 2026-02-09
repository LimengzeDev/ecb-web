using System;
using com.igetui.api.openservice.igetui.template;
using com.igetui.api.openservice.payload;
using Newtonsoft.Json;

namespace Getui
{
	// Token: 0x0200002C RID: 44
	public class template
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x00008A90 File Offset: 0x00006C90
		public static NotificationTemplate NotificationTemplate(string title, string text, string TransmissionContent, string begin, string end, string TransmissionType = "2", string logo = "", string logoUrl = "")
		{
			NotificationTemplate notificationTemplate = new NotificationTemplate();
			notificationTemplate.Title = title;
			notificationTemplate.Text = text;
			notificationTemplate.Logo = logo;
			notificationTemplate.LogoURL = logoUrl;
			notificationTemplate.TransmissionType = TransmissionType;
			notificationTemplate.TransmissionContent = TransmissionContent;
			notificationTemplate.IsRing = true;
			notificationTemplate.IsVibrate = true;
			notificationTemplate.IsClearable = true;
			DateTime now = DateTime.Now;
			DateTime t = DateTime.Now.AddHours(2.0);
			if (!DateTime.TryParse(begin, out now))
			{
				now = DateTime.Now;
			}
			if (!DateTime.TryParse(end, out t))
			{
				t = DateTime.Now.AddHours(2.0);
			}
			if (now.AddMinutes(6.0) > t)
			{
				t = now.AddMinutes(7.0);
			}
			notificationTemplate.setDuration(now.ToString(), t.ToString());
			TContent tcontent = new TContent();
			try
			{
				tcontent = (TContent)JsonConvert.DeserializeObject(TransmissionContent, typeof(TContent));
			}
			catch
			{
				tcontent.title = TransmissionContent;
				tcontent.content = TransmissionContent;
				tcontent.payload = null;
			}
			string text2 = string.Format("{{\"title\":\"{0}\",\"content\":\"{1}\",\"payload\":\"{2}\"}}", title, text, tcontent.payload);
			APNPayload apninfo = template.SetAPNInfo(TransmissionContent);
			notificationTemplate.setAPNInfo(apninfo);
			return notificationTemplate;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008C1C File Offset: 0x00006E1C
		public static TransmissionTemplate TransmissionTemplate(string TransmissionContent, string begin, string end, string TransmissionType = "2")
		{
			TransmissionTemplate transmissionTemplate = new TransmissionTemplate();
			transmissionTemplate.TransmissionType = TransmissionType;
			transmissionTemplate.TransmissionContent = TransmissionContent;
			DateTime now = DateTime.Now;
			DateTime t = DateTime.Now.AddHours(2.0);
			if (!DateTime.TryParse(begin, out now))
			{
				now = DateTime.Now;
			}
			if (!DateTime.TryParse(end, out t))
			{
				t = DateTime.Now.AddHours(2.0);
			}
			if (now.AddMinutes(6.0) > t)
			{
				t = now.AddMinutes(7.0);
			}
			transmissionTemplate.setDuration(now.ToString(), t.ToString());
			APNPayload apninfo = template.SetAPNInfo(TransmissionContent);
			transmissionTemplate.setAPNInfo(apninfo);
			return transmissionTemplate;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00008D08 File Offset: 0x00006F08
		public static LinkTemplate LinkTemplate(string title, string text, string Url, string logo = "", string logoUrl = "")
		{
			LinkTemplate linkTemplate = new LinkTemplate();
			linkTemplate.Title = title;
			linkTemplate.Text = text;
			linkTemplate.Logo = logo;
			linkTemplate.LogoURL = logoUrl;
			linkTemplate.Url = Url;
			linkTemplate.IsRing = true;
			linkTemplate.IsVibrate = true;
			linkTemplate.IsClearable = true;
			string apninfo = string.Format("{{\"title\":\"{0}\",\"content\":\"{1}\",\"payload\":\"{2}\"}}", title, text, "");
			APNPayload apninfo2 = template.SetAPNInfo(apninfo);
			linkTemplate.setAPNInfo(apninfo2);
			return linkTemplate;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00008D84 File Offset: 0x00006F84
		public static NotyPopLoadTemplate NotyPopLoadTemplate(string title, string content, string PopTitle, string PopImage, string PopContent, string LoadTitle, string LoadUrl, string PopButton1 = "下载", string PopButton2 = "取消", string logo = "", string logoUrl = "")
		{
			NotyPopLoadTemplate notyPopLoadTemplate = new NotyPopLoadTemplate();
			notyPopLoadTemplate.NotyTitle = title;
			notyPopLoadTemplate.NotyContent = content;
			notyPopLoadTemplate.NotyIcon = logo;
			notyPopLoadTemplate.LogoURL = logoUrl;
			notyPopLoadTemplate.PopTitle = PopTitle;
			notyPopLoadTemplate.PopContent = PopContent;
			notyPopLoadTemplate.PopImage = PopImage;
			notyPopLoadTemplate.PopButton1 = PopButton1;
			notyPopLoadTemplate.PopButton2 = PopButton2;
			notyPopLoadTemplate.LoadTitle = LoadTitle;
			notyPopLoadTemplate.LoadIcon = "";
			notyPopLoadTemplate.LoadUrl = LoadUrl;
			notyPopLoadTemplate.IsActived = true;
			notyPopLoadTemplate.IsAutoInstall = true;
			notyPopLoadTemplate.IsBelled = true;
			notyPopLoadTemplate.IsVibrationed = true;
			notyPopLoadTemplate.IsCleared = true;
			string apninfo = string.Format("{{\"title\":\"{0}\",\"content\":\"{1}\",\"payload\":\"{2}\"}}", title, content, "");
			APNPayload apninfo2 = template.SetAPNInfo(apninfo);
			notyPopLoadTemplate.setAPNInfo(apninfo2);
			return notyPopLoadTemplate;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00008E54 File Offset: 0x00007054
		public static APNPayload SetAPNInfo(string TransmissionContent)
		{
			TContent tcontent = new TContent();
			try
			{
				tcontent = (TContent)JsonConvert.DeserializeObject(TransmissionContent, typeof(TContent));
			}
			catch
			{
				tcontent.title = TransmissionContent;
				tcontent.content = TransmissionContent;
				tcontent.payload = null;
			}
			APNPayload apnpayload = new APNPayload();
			apnpayload.AlertMsg = new DictionaryAlertMsg
			{
				Title = tcontent.title,
				Body = tcontent.content
			};
			apnpayload.ContentAvailable = 1;
			apnpayload.addCustomMsg("payload", tcontent.payload);
			return apnpayload;
		}
	}
}
