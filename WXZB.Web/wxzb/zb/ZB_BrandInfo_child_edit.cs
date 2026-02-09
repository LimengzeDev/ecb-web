using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000061 RID: 97
	public class ZB_BrandInfo_child_edit : AdminCommonJC
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0002B270 File Offset: 0x00029470
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Id = int.Parse(base.Request.QueryString["Id"].ToString());
			}
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.ShowPandent();
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0002B2DC File Offset: 0x000294DC
		private void ShowPandent()
		{
			DataSet list = this.bll_BrandInfo.GetList(" ParentID=0");
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "BrandName";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.ddlParent.SelectedValue = base.Request.QueryString["Id"];
				this.ddlParent.Enabled = false;
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0002B384 File Offset: 0x00029584
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.model_BraneInfo.BrandName = this.txtName.Text.Trim();
			this.model_BraneInfo.Desc = this.txtDesc.Text.Trim();
			this.model_BraneInfo.ParentID = new int?(Convert.ToInt32(base.Request.QueryString["Id"]));
			this.model_BraneInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.model_BraneInfo.ColumnPath = base.modelAreaUser.ColumnPath;
			this.model_BraneInfo.CreateTime = new DateTime?(DateTime.Now);
			this.model_BraneInfo.CreateUser = base.modelAreaUser.UserId;
			if (this.bll_BrandInfo.Add(this.model_BraneInfo))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('添加成功！');CloseBox(1);</script>");
			}
		}

		// Token: 0x04000502 RID: 1282
		private WXZB.BLL.ZB_BrandInfo bll_BrandInfo = new WXZB.BLL.ZB_BrandInfo();

		// Token: 0x04000503 RID: 1283
		private WXZB.Model.ZB_BrandInfo model_BraneInfo = new WXZB.Model.ZB_BrandInfo();

		// Token: 0x04000504 RID: 1284
		private int Id = 0;

		// Token: 0x04000505 RID: 1285
		protected HtmlForm form1;

		// Token: 0x04000506 RID: 1286
		protected DropDownList ddlParent;

		// Token: 0x04000507 RID: 1287
		protected TextBox txtName;

		// Token: 0x04000508 RID: 1288
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000509 RID: 1289
		protected TextBox txtDesc;

		// Token: 0x0400050A RID: 1290
		protected Button btnsubmit;

		// Token: 0x0400050B RID: 1291
		protected Button btncancel;
	}
}
