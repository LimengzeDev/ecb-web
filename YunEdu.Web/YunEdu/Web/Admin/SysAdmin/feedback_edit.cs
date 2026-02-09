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
	// Token: 0x020000A1 RID: 161
	public class feedback_edit : AdminCommonJC
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x00043878 File Offset: 0x00041A78
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack)
			{
				this.txtReplyDate.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				this.InitData();
			}
			this.Session["path"] = string.Format("/UserFiles/feedback/{0}/{1}/", DateTime.Now.ToString("yyyy"), base.UserName);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0004391C File Offset: 0x00041B1C
		private void InitData()
		{
			YunEdu.BLL.aspnet_Feedback aspnet_Feedback = new YunEdu.BLL.aspnet_Feedback();
			YunEdu.Model.aspnet_Feedback model = aspnet_Feedback.GetModel(this._id);
			if (model == null)
			{
				throw new Exception("参数有误或反馈信息不存在！");
			}
			this.ltlContent.Text = model.Content;
			if (model.status == 1)
			{
				this.txtReplyDate.Text = model.ReplyDate.ToString();
				this.hid_ReplyContent.Value = model.ReplyContent;
				return;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00043998 File Offset: 0x00041B98
		protected void btnPost_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrWhiteSpace(this.hid_ReplyContent.Value.Trim()))
				{
					MessageBox.ResponseScript(this, "layer.msg(\"请填写回复内容！\", { icon: 7 });");
				}
				else
				{
					YunEdu.BLL.aspnet_Feedback aspnet_Feedback = new YunEdu.BLL.aspnet_Feedback();
					YunEdu.Model.aspnet_Feedback model = aspnet_Feedback.GetModel(this._id);
					model.ReplyContent = this.hid_ReplyContent.Value.Trim();
					model.ReplyUserId = new Guid(base.UserId);
					model.ReplyUserCName = DESEncrypt.Decrypt(base.Request.Cookies["UserCName"].Value);
					model.ReplyDate = new DateTime?(DateTime.Parse(this.txtReplyDate.Text));
					model.status = 1;
					if (aspnet_Feedback.Update(model))
					{
						MessageBox.Show(this, "回复成功！");
						MessageBox.ResponseScript(this, "CloseBox(true);");
					}
					else
					{
						MessageBox.Show(this, "回复失败！");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x040007C0 RID: 1984
		private Guid _id;

		// Token: 0x040007C1 RID: 1985
		protected HtmlForm form1;

		// Token: 0x040007C2 RID: 1986
		protected Literal ltlContent;

		// Token: 0x040007C3 RID: 1987
		protected Panel plReply;

		// Token: 0x040007C4 RID: 1988
		protected TextBox txtReplyDate;

		// Token: 0x040007C5 RID: 1989
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x040007C6 RID: 1990
		protected HiddenField hid_ReplyContent;

		// Token: 0x040007C7 RID: 1991
		protected Button btnPost;

		// Token: 0x040007C8 RID: 1992
		protected Button btnCancel;
	}
}
