using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000062 RID: 98
	public class ZB_BrandInfo_Edit : AdminCommonJC
	{
		// Token: 0x0600023B RID: 571 RVA: 0x0002B4B4 File Offset: 0x000296B4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Id = int.Parse(base.Request.QueryString["Id"].ToString());
				base.CheckIsHistory(false);
				if (!base.IsPostBack)
				{
					this.Show();
				}
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0002B524 File Offset: 0x00029724
		private void Show()
		{
			this.model_BrandInfo = this.bll_BrandInfo.GetModel(this.Id);
			this.txtName.Text = this.model_BrandInfo.BrandName;
			this.txtDesc.Text = this.model_BrandInfo.Desc;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0002B578 File Offset: 0x00029778
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.Id == 0)
			{
				this.model_BrandInfo.BrandName = this.txtName.Text.Trim();
				this.model_BrandInfo.Desc = this.txtDesc.Text.Trim();
				this.model_BrandInfo.ParentID = new int?(0);
				this.model_BrandInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_BrandInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_BrandInfo.CreateTime = new DateTime?(DateTime.Now);
				this.model_BrandInfo.CreateUser = base.modelAreaUser.UserId;
				if (this.bll_BrandInfo.Add(this.model_BrandInfo))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');CloseBox(1);</script>");
				}
			}
			else
			{
				this.model_BrandInfo = this.bll_BrandInfo.GetModel(this.Id);
				this.model_BrandInfo.BrandName = this.txtName.Text.Trim();
				this.model_BrandInfo.Desc = this.txtDesc.Text.Trim();
				if (this.bll_BrandInfo.Update(this.model_BrandInfo))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('修改成功！');CloseBox(1);</script>");
				}
			}
		}

		// Token: 0x0400050C RID: 1292
		private WXZB.BLL.ZB_BrandInfo bll_BrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x0400050D RID: 1293
		private WXZB.Model.ZB_BrandInfo model_BrandInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x0400050E RID: 1294
		private int Id = 0;

		// Token: 0x0400050F RID: 1295
		protected HtmlForm form1;

		// Token: 0x04000510 RID: 1296
		protected TextBox txtName;

		// Token: 0x04000511 RID: 1297
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000512 RID: 1298
		protected TextBox txtDesc;

		// Token: 0x04000513 RID: 1299
		protected Button btnsubmit;

		// Token: 0x04000514 RID: 1300
		protected Button btncancel;
	}
}
