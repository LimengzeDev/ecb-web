using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace XueYun.Common
{
	// Token: 0x0200002B RID: 43
	public class MessageBox
	{
		// Token: 0x06000101 RID: 257 RVA: 0x0000A050 File Offset: 0x00008250
		private MessageBox()
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000A05C File Offset: 0x0000825C
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>");
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000A0AF File Offset: 0x000082AF
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000A0D4 File Offset: 0x000082D4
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

		// Token: 0x06000105 RID: 261 RVA: 0x0000A128 File Offset: 0x00008328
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

		// Token: 0x06000106 RID: 262 RVA: 0x0000A17C File Offset: 0x0000837C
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

		// Token: 0x06000107 RID: 263 RVA: 0x0000A1F8 File Offset: 0x000083F8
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

		// Token: 0x06000108 RID: 264 RVA: 0x0000A265 File Offset: 0x00008465
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "refresh", "<script language='javascript'>" + script + "</script>");
		}
	}
}
