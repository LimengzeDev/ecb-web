using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.zb
{
	// Token: 0x02000075 RID: 117
	public class ZB_SiteInfo_edit : AdminCommonJC
	{
		// Token: 0x060002A9 RID: 681 RVA: 0x00031518 File Offset: 0x0002F718
		protected void Page_Load(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00031544 File Offset: 0x0002F744
		protected void Bind()
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.modelSiteInfo = this.bllSiteInfo.GetModel(Convert.ToInt32(base.Request.QueryString["Id"]));
				this.txtName.Text = this.modelSiteInfo.SiteName;
				this.txtSiteDesc.Text = this.modelSiteInfo.SiteDesc;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x000315CC File Offset: 0x0002F7CC
		protected void Update()
		{
			WXZB.Model.ZB_SiteInfo model = this.bllSiteInfo.GetModel(Convert.ToInt32(base.Request.QueryString["Id"]));
			model.SiteName = this.txtName.Text;
			model.SiteDesc = this.txtSiteDesc.Text;
			if (this.bllSiteInfo.Update(model))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改成功！');ParentLoad();</script>");
			}
			else
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改失败！');ParentLoad();</script>");
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x00031674 File Offset: 0x0002F874
		public void Add()
		{
			this.modelSiteInfo.SiteName = this.txtName.Text;
			this.modelSiteInfo.SiteDesc = this.txtSiteDesc.Text;
			this.modelSiteInfo.ParentID = new int?(0);
			this.modelSiteInfo.ColumnId = new int?(base.modelAreaUser.ColumnID);
			this.modelSiteInfo.ColumnPath = base.modelAreaUser.ColumnPath;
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

		// Token: 0x060002AD RID: 685 RVA: 0x00031778 File Offset: 0x0002F978
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Update();
			}
			else
			{
				this.Add();
			}
		}

		// Token: 0x0400062C RID: 1580
		private WXZB.BLL.ZB_SiteInfo bllSiteInfo = new WXZB.BLL.ZB_SiteInfo();

		// Token: 0x0400062D RID: 1581
		private WXZB.Model.ZB_SiteInfo modelSiteInfo = new WXZB.Model.ZB_SiteInfo();

		// Token: 0x0400062E RID: 1582
		protected HtmlForm form1;

		// Token: 0x0400062F RID: 1583
		protected TextBox txtName;

		// Token: 0x04000630 RID: 1584
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000631 RID: 1585
		protected TextBox txtSiteDesc;

		// Token: 0x04000632 RID: 1586
		protected Button btnsubmit;

		// Token: 0x04000633 RID: 1587
		protected Button btncancel;
	}
}
