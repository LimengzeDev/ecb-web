using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace OA.Common
{
	// Token: 0x0200002D RID: 45
	public class MessageBox
	{
		// Token: 0x06000113 RID: 275 RVA: 0x000071D4 File Offset: 0x000053D4
		private MessageBox()
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000071DC File Offset: 0x000053DC
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg + "');</script>");
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007204 File Offset: 0x00005404
		public static void Show(Page page, string msg, string icon, string title = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			stringBuilder.Append(string.Concat(new string[]
			{
				"art.dialog({icon: '",
				icon,
				"',content: '",
				msg,
				"',title:'",
				title,
				"'});"
			}));
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000728B File Offset: 0x0000548B
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000072B0 File Offset: 0x000054B0
		public static void ShowAndRedirect(Page page, string msg, string url)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			stringBuilder.AppendFormat("alert('{0}');", msg);
			stringBuilder.AppendFormat("location.href='{0}';", url);
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00007314 File Offset: 0x00005514
		public static void ShowAndRedirect(Page page, string msg, string url, string icon, string title = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			stringBuilder.Append(string.Concat(new string[]
			{
				"art.dialog({icon:'",
				icon,
				"',content:'",
				msg,
				"',title:'",
				title,
				"',close:function (){"
			}));
			stringBuilder.AppendFormat("location.href='{0}';", url);
			stringBuilder.Append("},time:1.5});");
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000073B8 File Offset: 0x000055B8
		public static void ShowAndRedirect(Page page, string msg, string url, bool newWindowOpen)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<script language='javascript' defer>");
			stringBuilder.AppendFormat("alert('{0}');", msg);
			if (newWindowOpen)
			{
				stringBuilder.AppendFormat("top.location.href='{0}';", url);
			}
			else
			{
				stringBuilder.AppendFormat("location.href='{0}';", url);
			}
			stringBuilder.Append("</script>");
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", stringBuilder.ToString());
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000742B File Offset: 0x0000562B
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message1", "<script language='javascript' defer>" + script + "</script>");
		}
	}
}
