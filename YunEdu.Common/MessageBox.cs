using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace YunEdu.Common
{
	// Token: 0x02000035 RID: 53
	public class MessageBox
	{
		// Token: 0x060001BA RID: 442 RVA: 0x0000A3DD File Offset: 0x000093DD
		private MessageBox()
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0001166C File Offset: 0x0001066C
		public static void Show(Page page, string msg)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "message", "<script language='javascript' defer>alert('" + msg.Replace("'", "").Replace("\r\n", "") + "');</script>");
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000116BF File Offset: 0x000106BF
		public static void ShowConfirm(WebControl Control, string msg)
		{
			Control.Attributes.Add("onclick", "return confirm('" + msg + "');");
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000116E4 File Offset: 0x000106E4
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

		// Token: 0x060001BE RID: 446 RVA: 0x00011734 File Offset: 0x00010734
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

		// Token: 0x060001BF RID: 447 RVA: 0x00011784 File Offset: 0x00010784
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

		// Token: 0x060001C0 RID: 448 RVA: 0x000117FC File Offset: 0x000107FC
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

		// Token: 0x060001C1 RID: 449 RVA: 0x00011866 File Offset: 0x00010866
		public static void ResponseScript(Page page, string script)
		{
			page.ClientScript.RegisterStartupScript(page.GetType(), "refresh", "<script language='javascript'>" + script + "</script>");
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00011890 File Offset: 0x00010890
		public static void ResponseScript(Page page, Control control, string script)
		{
			ScriptManager.RegisterStartupScript(control, page.GetType(), "MyScript", script, true);
		}
	}
}
