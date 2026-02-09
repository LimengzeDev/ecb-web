using System;
using com.igetui.api.openservice.igetui.template;
using com.igetui.api.openservice.payload;
using Newtonsoft.Json;

namespace Getui
{
	// Token: 0x0200000B RID: 11
	public class template
	{
		// Token: 0x06000091 RID: 145 RVA: 0x00005F30 File Offset: 0x00004130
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
			bool flag = !DateTime.TryParse(begin, out now);
			if (flag)
			{
				now = DateTime.Now;
			}
			bool flag2 = !DateTime.TryParse(end, out t);
			if (flag2)
			{
				t = DateTime.Now.AddHours(2.0);
			}
			bool flag3 = now.AddMinutes(6.0) > t;
			if (flag3)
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

		// Token: 0x06000092 RID: 146 RVA: 0x000060B0 File Offset: 0x000042B0
		public static TransmissionTemplate TransmissionTemplate(string TransmissionContent, string begin, string end, string TransmissionType = "2")
		{
			TransmissionTemplate transmissionTemplate = new TransmissionTemplate();
			transmissionTemplate.TransmissionType = TransmissionType;
			transmissionTemplate.TransmissionContent = TransmissionContent;
			DateTime now = DateTime.Now;
			DateTime t = DateTime.Now.AddHours(2.0);
			bool flag = !DateTime.TryParse(begin, out now);
			if (flag)
			{
				now = DateTime.Now;
			}
			bool flag2 = !DateTime.TryParse(end, out t);
			if (flag2)
			{
				t = DateTime.Now.AddHours(2.0);
			}
			bool flag3 = now.AddMinutes(6.0) > t;
			if (flag3)
			{
				t = now.AddMinutes(7.0);
			}
			transmissionTemplate.setDuration(now.ToString(), t.ToString());
			APNPayload apninfo = template.SetAPNInfo(TransmissionContent);
			transmissionTemplate.setAPNInfo(apninfo);
			return transmissionTemplate;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006190 File Offset: 0x00004390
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

		// Token: 0x06000094 RID: 148 RVA: 0x0000620C File Offset: 0x0000440C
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

		// Token: 0x06000095 RID: 149 RVA: 0x000062DC File Offset: 0x000044DC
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
