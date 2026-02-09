using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000166 RID: 358
	public class JC_SchoolCalendar_show : AdminCommonJC
	{
		// Token: 0x06000A21 RID: 2593 RVA: 0x000DEA30 File Offset: 0x000DCC30
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000DEA56 File Offset: 0x000DCC56
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000DEA60 File Offset: 0x000DCC60
		private void InitData()
		{
			if (this.Area_Basic1.CurrentLevel.Value > 3)
			{
				this.btnEdit.Visible = true;
				DataSet list = this.bllCalendar.GetList("SchoolColumnID=" + this.Area_Basic1.CurrentColumnId);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					this.btnEdit.Text = "编辑校历";
					if (list.Tables[0].Rows[0]["Contents"] != DBNull.Value)
					{
						this.ltlContent.Text = list.Tables[0].Rows[0]["Contents"].ToString();
						return;
					}
				}
				else
				{
					this.ltlContent.Text = "无校历信息，请添加!";
					this.btnEdit.Text = "添加校历";
				}
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000DEB74 File Offset: 0x000DCD74
		protected void btnEdit_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"/admin/jc_infos/JC_SchoolCalendar_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=btnEdit&ColumnId=",
				this.Area_Basic1.CurrentColumnId,
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000DEBF9 File Offset: 0x000DCDF9
		protected void Area_Basic1_SchoolSelectChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x0400144F RID: 5199
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001450 RID: 5200
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001451 RID: 5201
		private YunEdu.BLL.JC_SchoolCalendar bllCalendar = new YunEdu.BLL.JC_SchoolCalendar();

		// Token: 0x04001452 RID: 5202
		private YunEdu.Model.JC_SchoolCalendar modelCalendar = new YunEdu.Model.JC_SchoolCalendar();

		// Token: 0x04001453 RID: 5203
		protected HtmlForm form1;

		// Token: 0x04001454 RID: 5204
		protected Panel pnlAdminTop;

		// Token: 0x04001455 RID: 5205
		protected Area_Basic Area_Basic1;

		// Token: 0x04001456 RID: 5206
		protected Label lblMsg;

		// Token: 0x04001457 RID: 5207
		protected Literal ltlContent;

		// Token: 0x04001458 RID: 5208
		protected Button btnEdit;
	}
}
