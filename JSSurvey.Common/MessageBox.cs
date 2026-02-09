using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace JSSurvey.Common
{
	// Token: 0x02000005 RID: 5
	public class MessageBox
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002F64 File Offset: 0x00001164
		private MessageBox()
		{
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002F70 File Offset: 0x00001170
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>");
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002FC3 File Offset: 0x000011C3
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002FE8 File Offset: 0x000011E8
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

		// Token: 0x06000027 RID: 39 RVA: 0x0000303C File Offset: 0x0000123C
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

		// Token: 0x06000028 RID: 40 RVA: 0x00003090 File Offset: 0x00001290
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

		// Token: 0x06000029 RID: 41 RVA: 0x0000310C File Offset: 0x0000130C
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

		// Token: 0x0600002A RID: 42 RVA: 0x00003179 File Offset: 0x00001379
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "refresh", "<script language='javascript'>" + script + "</script>");
		}
	}
}
