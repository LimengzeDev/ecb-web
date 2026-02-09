using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.SysAdmin
{
	// Token: 0x020000A4 RID: 164
	public class feedback_show : AdminCommonJC
	{
		// Token: 0x060003DF RID: 991 RVA: 0x00043BB8 File Offset: 0x00041DB8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this._id = new Guid(base.Request.QueryString["id"]);
			}
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x00043C0C File Offset: 0x00041E0C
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
				this.plReply.Visible = true;
				this.ltlReply.Text = model.ReplyContent;
				this.lblUserName.Text = model.ReplyUserCName;
				this.lblReplyDate.Text = model.ReplyDate.Value.ToString("yyyy-MM-dd");
				return;
			}
		}

		// Token: 0x040007D4 RID: 2004
		private Guid _id;

		// Token: 0x040007D5 RID: 2005
		protected HtmlForm form1;

		// Token: 0x040007D6 RID: 2006
		protected Literal ltlContent;

		// Token: 0x040007D7 RID: 2007
		protected Panel plReply;

		// Token: 0x040007D8 RID: 2008
		protected Literal ltlReply;

		// Token: 0x040007D9 RID: 2009
		protected Label lblUserName;

		// Token: 0x040007DA RID: 2010
		protected Label lblReplyDate;
	}
}
