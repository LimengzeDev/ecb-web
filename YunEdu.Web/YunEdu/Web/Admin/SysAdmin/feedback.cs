using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020000A0 RID: 160
	public class feedback : AdminCommonJC
	{
		// Token: 0x060003D2 RID: 978 RVA: 0x0004367C File Offset: 0x0004187C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["AppId"] != null)
			{
				this._AppId = new Guid(DESEncrypt.Decrypt(base.Request.QueryString["AppId"]));
			}
			this.Session["path"] = string.Format("/UserFiles/feedback/{0}/{1}/", DateTime.Now.ToString("yyyy"), base.UserName);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x000436F8 File Offset: 0x000418F8
		protected void btnPost_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(this.hid_Content.Value.Trim()))
				{
					MessageBox.ResponseScript(this, "layer.msg(\"请填写您的反馈内容！\", { icon: 7 });");
				}
				else
				{
					YunEdu.BLL.aspnet_Feedback aspnet_Feedback = new YunEdu.BLL.aspnet_Feedback();
					if (aspnet_Feedback.Add(new YunEdu.Model.aspnet_Feedback
					{
						id = Guid.NewGuid(),
						AppId = this._AppId,
						UserId = new Guid(base.UserId),
						UserCName = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value),
						ColumnId = new int?(base.modelAreaUser.ColumnID),
						ColumnPath = base.modelAreaUser.ColumnPath,
						Content = this.hid_Content.Value.Trim(),
						MobilePhone = "",
						QQ = "",
						Eamil = "",
						PostDate = DateTime.Now,
						ReplyContent = "",
						ReplyUserId = Guid.Empty,
						ReplyUserCName = "",
						status = 0
					}))
					{
						MessageBox.Show(this, "您反馈的内容已提交！");
						MessageBox.ResponseScript(this, "CloseBox(true);");
					}
					else
					{
						MessageBox.Show(this, "提交失败！");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x040007BB RID: 1979
		private Guid _AppId;

		// Token: 0x040007BC RID: 1980
		protected HtmlForm form1;

		// Token: 0x040007BD RID: 1981
		protected HiddenField hid_Content;

		// Token: 0x040007BE RID: 1982
		protected Button btnPost;

		// Token: 0x040007BF RID: 1983
		protected Button btnCancel;
	}
}
