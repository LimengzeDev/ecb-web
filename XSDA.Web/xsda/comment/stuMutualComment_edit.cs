using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XSDA.BLL;
using XSDA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace XSDA.Web.xsda.comment
{
	// Token: 0x02000016 RID: 22
	public class stuMutualComment_edit : AdminCommonJC
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0000B0B8 File Offset: 0x000092B8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["id"] != null)
			{
				this.id = base.Request.QueryString["id"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.id))
			{
				this.Bind();
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000B114 File Offset: 0x00009314
		private void Bind()
		{
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.modelComment = this.bllComment.GetModel(new Guid(this.id));
				if (this.modelComment != null)
				{
					YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(this.modelComment.StudentId);
					if (model != null)
					{
						this.lblClassmateName.Text = model.StudentName;
						return;
					}
				}
				return;
			}
			throw new Exception("你没有学生权限");
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000B194 File Offset: 0x00009394
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.modelComment = this.bllComment.GetModel(new Guid(this.id));
			if (this.modelComment != null)
			{
				this.modelComment.Contents = this.txtContents.Text.Trim();
				this.modelComment.CommentTime = new DateTime?(DateTime.Now);
				this.modelComment.IsComment = true;
				this.bllComment.Update(this.modelComment);
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('提交成功！');CloseBox(1);</script>");
		}

		// Token: 0x040000CC RID: 204
		private XSDA.Model.DA_XS_Comment modelComment = new XSDA.Model.DA_XS_Comment();

		// Token: 0x040000CD RID: 205
		private XSDA.BLL.DA_XS_Comment bllComment = new XSDA.BLL.DA_XS_Comment();

		// Token: 0x040000CE RID: 206
		private string id = string.Empty;

		// Token: 0x040000CF RID: 207
		protected HtmlForm form1;

		// Token: 0x040000D0 RID: 208
		protected Label lblClassmateName;

		// Token: 0x040000D1 RID: 209
		protected TextBox txtContents;

		// Token: 0x040000D2 RID: 210
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040000D3 RID: 211
		protected Button btnSave;
	}
}
