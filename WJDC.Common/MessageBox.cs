using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WJDC.Common
{
	// Token: 0x0200000B RID: 11
	public class MessageBox
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00003E49 File Offset: 0x00002049
		private MessageBox()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00003E54 File Offset: 0x00002054
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>");
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003EA7 File Offset: 0x000020A7
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003ECC File Offset: 0x000020CC
		public static void ShowConfirmAndRedirect(Page page, string msg, string url)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", string.Concat(new string[]
			{
				"<script language='javascript' defer>if(confirm('",
				msg,
				"')){window.location=\"",
				url,
				"\";}</script>"
			}));
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003F20 File Offset: 0x00002120
		public static void ShowAndRedirect(Page page, string msg, string url)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", string.Concat(new string[]
			{
				"<script language='javascript' defer>alert('",
				msg,
				"');window.location=\"",
				url,
				"\"</script>"
			}));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003F74 File Offset: 0x00002174
		public static void ShowAndRedirect(Page page, string msg, string url, bool newWindowOpen)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			stringBuilder.AppendFormat("alert('{0}');", msg);
			if (newWindowOpen)
			{
				stringBuilder.AppendFormat("top.location.href='{0}'", url);
			}
			else
			{
				stringBuilder.AppendFormat("location.href='{0}'", url);
			}
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003FF0 File Offset: 0x000021F0
		public static void ShowAndRedirect(Page page, string url, bool newWindowOpen)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			if (newWindowOpen)
			{
				stringBuilder.AppendFormat("top.location.href='{0}'", url);
			}
			else
			{
				stringBuilder.AppendFormat("location.href='{0}'", url);
			}
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000405D File Offset: 0x0000225D
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "refresh", "<script language='javascript'>" + script + "</script>");
		}
	}
}
