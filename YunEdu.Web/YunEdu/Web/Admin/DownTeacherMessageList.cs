using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin
{
	// Token: 0x02000127 RID: 295
	public class DownTeacherMessageList : Page
	{
		// Token: 0x060007F9 RID: 2041 RVA: 0x000B252C File Offset: 0x000B072C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.User.Identity.IsAuthenticated || base.Request.Cookies["UserName"] == null)
			{
				FormsAuthentication.SignOut();
				base.Response.Redirect("login.aspx");
				return;
			}
			if (base.Request.Params["tag"] == "0")
			{
				string value = base.Request.Cookies["docpath"].Value;
				string[] array = value.Split(new char[]
				{
					','
				});
				string text = "";
				int num = 1;
				foreach (string text2 in array)
				{
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						"<li><a href=\"..",
						text2,
						"\">请点击右键目标另存为_",
						num,
						"</a></li>"
					});
					num++;
				}
				this.downTeacherList.InnerHtml = "<ul>" + text + "</ul>";
				if (base.Request.Params["url"] != "" && base.Request.Params["url"] != null)
				{
					this.HyperLink1.NavigateUrl = DESEncrypt.Decrypt(base.Request.Params["returnurl"]);
					return;
				}
			}
			else
			{
				if (base.Request.QueryString["tag"] == "1")
				{
					string str = base.Request.QueryString["epath"];
					string innerHtml = "<ul><li><a href=\"" + str + "\">请点击右键，然后链接另存为</li></ul>";
					this.downTeacherList.InnerHtml = innerHtml;
					this.HyperLink1.Visible = false;
					return;
				}
				MessageBox.ShowAndRedirect(this, "您无权访问该页面", "index.aspx");
			}
		}

		// Token: 0x04000F19 RID: 3865
		protected HyperLink HyperLink1;

		// Token: 0x04000F1A RID: 3866
		protected HtmlForm form1;

		// Token: 0x04000F1B RID: 3867
		protected HtmlGenericControl downTeacherList;
	}
}
