using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using TCSBM.BLL;
using TCSBM.Model;
using YunEdu.Common;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000004 RID: 4
	public class Honor_edit : Page
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002C50 File Offset: 0x00000E50
		protected void Page_Load(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request.QueryString["id"], out this.id) && !base.IsPostBack)
			{
				this.modelAward = this.bllAward.GetModel(this.id);
				if (this.modelAward != null)
				{
					this.txtDesc.Text = this.modelAward.AwardsDesc;
					this.hidUploadFile.Value = this.modelAward.AwardsImg;
					this.pic.InnerHtml = "<img src='" + this.modelAward.AwardsImg + "' />";
				}
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002D0C File Offset: 0x00000F0C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (Guid.TryParse(base.Request.QueryString["id"], out this.id))
			{
				this.modelAward = this.bllAward.GetModel(this.id);
			}
			else
			{
				this.modelAward.Id = Guid.NewGuid();
				this.modelAward.CreateTime = DateTime.Now;
			}
			this.modelAward.AwardsImg = this.hidUploadFile.Value;
			this.modelAward.AwardsDesc = this.txtDesc.Text;
			if (Guid.TryParse(base.Request.QueryString["id"], out this.id))
			{
				if (this.bllAward.Update(this.modelAward))
				{
					MessageBox.ResponseScript(this, "CloseWindow1()");
				}
			}
			else if (this.bllAward.Add(this.modelAward))
			{
				MessageBox.ResponseScript(this, "CloseWindow('" + this.modelAward.Id + "')");
			}
		}

		// Token: 0x04000008 RID: 8
		private TCSBM.BLL.TCSBM_Awards bllAward = new TCSBM.BLL.TCSBM_Awards();

		// Token: 0x04000009 RID: 9
		private TCSBM.Model.TCSBM_Awards modelAward = new TCSBM.Model.TCSBM_Awards();

		// Token: 0x0400000A RID: 10
		private Guid id;

		// Token: 0x0400000B RID: 11
		protected HtmlForm form1;

		// Token: 0x0400000C RID: 12
		protected TextBox txtDesc;

		// Token: 0x0400000D RID: 13
		protected HiddenField hidUploadFile;

		// Token: 0x0400000E RID: 14
		protected HtmlGenericControl pic;

		// Token: 0x0400000F RID: 15
		protected Button btnSave;
	}
}
