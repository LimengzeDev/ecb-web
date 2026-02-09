using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000CE RID: 206
	public class JC_AdministrativeRegionTest : AdminCommonJC
	{
		// Token: 0x060005A1 RID: 1441 RVA: 0x0007CCD8 File Offset: 0x0007AED8
		protected void Page_Load(object sender, EventArgs e)
		{
			this._preUrl = base.Request.QueryString["preUrl"];
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				this.btnBack.Visible = true;
			}
			if (!base.IsPostBack)
			{
				this.ddlType.Items.Add(new ListItem("考试成绩", "1"));
				this.ddlType.Items.Add(new ListItem("成绩平均分", "2"));
				this.ddlType.Items.Add(new ListItem("成绩各科优秀率", "3"));
				this.ddlType.Items.Add(new ListItem("成绩分档分析", "6"));
				this.ddlType.Items.Add(new ListItem("按总分排序成绩", "7"));
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.ddlSchool.Enabled = false;
					this.ddlSchool.Items.Insert(0, new ListItem(base.modelAreaUser.AreaName, base.modelAreaUser.ColumnID.ToString()));
				}
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0007CE0D File Offset: 0x0007B00D
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0007CE16 File Offset: 0x0007B016
		protected void btnBack_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this._preUrl))
			{
				base.Response.Redirect(DESEncrypt.Decrypt(this._preUrl));
			}
		}

		// Token: 0x04000B3E RID: 2878
		private string _preUrl = string.Empty;

		// Token: 0x04000B3F RID: 2879
		protected HtmlForm form1;

		// Token: 0x04000B40 RID: 2880
		protected Panel pnlAreaSearch;

		// Token: 0x04000B41 RID: 2881
		protected Panel pnlDDL;

		// Token: 0x04000B42 RID: 2882
		protected DropDownList ddlType;

		// Token: 0x04000B43 RID: 2883
		protected DropDownList ddlSchool;

		// Token: 0x04000B44 RID: 2884
		protected TextBox txtKeywords;

		// Token: 0x04000B45 RID: 2885
		protected HtmlInputButton btnSearch;

		// Token: 0x04000B46 RID: 2886
		protected Button btnBack;

		// Token: 0x04000B47 RID: 2887
		protected TextBox txtPageSize;

		// Token: 0x04000B48 RID: 2888
		protected HtmlGenericControl divDocument;
	}
}
