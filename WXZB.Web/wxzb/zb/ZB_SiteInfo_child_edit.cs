using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000074 RID: 116
	public class ZB_SiteInfo_child_edit : AdminCommonJC
	{
		// Token: 0x060002A4 RID: 676 RVA: 0x000312DC File Offset: 0x0002F4DC
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.BindPandent();
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00031308 File Offset: 0x0002F508
		protected void BindPandent()
		{
			DataSet list = this.bllSiteInfo.GetList(" ParentID=0");
			this.ddlParent.DataSource = list;
			this.ddlParent.DataTextField = "SiteName";
			this.ddlParent.DataValueField = "Id";
			this.ddlParent.DataBind();
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.ddlParent.SelectedValue = base.Request.QueryString["Id"];
				this.ddlParent.Enabled = false;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000313B0 File Offset: 0x0002F5B0
		protected void AddChid()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.modelSiteInfo.SiteName = this.txtName.Text;
				this.modelSiteInfo.SiteDesc = this.txtSiteDesc.Text;
				this.modelSiteInfo.ParentID = new int?(Convert.ToInt32(base.Request.QueryString["Id"]));
				this.modelSiteInfo.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelSiteInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.modelSiteInfo.CreateTime = new DateTime?(DateTime.Now);
				this.modelSiteInfo.CreateUser = base.modelAreaUser.UserId;
				if (this.bllSiteInfo.Add(this.modelSiteInfo))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('添加成功！');ParentLoad();</script>");
				}
				else
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('删除失败！');</script>");
				}
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x000314EE File Offset: 0x0002F6EE
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			this.AddChid();
		}

		// Token: 0x04000623 RID: 1571
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x04000624 RID: 1572
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x04000625 RID: 1573
		protected HtmlForm form1;

		// Token: 0x04000626 RID: 1574
		protected DropDownList ddlParent;

		// Token: 0x04000627 RID: 1575
		protected TextBox txtName;

		// Token: 0x04000628 RID: 1576
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000629 RID: 1577
		protected TextBox txtSiteDesc;

		// Token: 0x0400062A RID: 1578
		protected Button btnsubmit;

		// Token: 0x0400062B RID: 1579
		protected Button btncancel;
	}
}
