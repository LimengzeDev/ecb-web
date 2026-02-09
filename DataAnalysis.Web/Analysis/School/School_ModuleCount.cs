using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x02000022 RID: 34
	public class School_ModuleCount : Page
	{
		// Token: 0x060000BD RID: 189 RVA: 0x0000F1EC File Offset: 0x0000D3EC
		protected void Page_Load(object sender, EventArgs e)
		{
			this._ColumnPath = base.Request.QueryString["ColumnPath"];
			this.Start = base.Request.QueryString["start"];
			this.End = base.Request.QueryString["end"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0000F260 File Offset: 0x0000D460
		public void Bind()
		{
			if (this.ddlIndex.Value != "")
			{
				this._ModuleName = this.ddlIndex.Value;
				if (this.inpModuleName.Value != "")
				{
					this._ModuleName = this._ModuleName + "|" + this.inpModuleName.Value;
				}
			}
			if (this.ddlAppId.Value != "")
			{
				this._appId = this.ddlAppId.Value;
			}
			this.ddlIndex.Value = this.ddlIndex.Value;
			this.inpModuleName.Value = this.inpModuleName.Value;
			this.ddlAppId.Value = this.ddlAppId.Value;
			DataSet schoolModuleCount = this.bll_School.getSchoolModuleCount(this._ColumnPath, this.Start, this.End, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this._ModuleName, this._appId);
			this.AspNetPager1.RecordCount = schoolModuleCount.Tables[1].Rows.Count;
			this.gvInfo.DataSource = schoolModuleCount.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000F3F2 File Offset: 0x0000D5F2
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000F3FC File Offset: 0x0000D5FC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000178 RID: 376
		private School bll_School = new School();

		// Token: 0x04000179 RID: 377
		private string _ColumnPath = string.Empty;

		// Token: 0x0400017A RID: 378
		private string Start = string.Empty;

		// Token: 0x0400017B RID: 379
		private string End = string.Empty;

		// Token: 0x0400017C RID: 380
		private string _ModuleName = string.Empty;

		// Token: 0x0400017D RID: 381
		private string _appId = string.Empty;

		// Token: 0x0400017E RID: 382
		protected HtmlForm form1;

		// Token: 0x0400017F RID: 383
		protected Panel pnlSearch;

		// Token: 0x04000180 RID: 384
		protected HtmlSelect ddlApplications;

		// Token: 0x04000181 RID: 385
		protected HtmlSelect ddlModuleName1;

		// Token: 0x04000182 RID: 386
		protected Button Button1;

		// Token: 0x04000183 RID: 387
		protected HtmlInputHidden inpModuleName;

		// Token: 0x04000184 RID: 388
		protected HtmlInputHidden ddlIndex;

		// Token: 0x04000185 RID: 389
		protected HtmlInputHidden ddlAppId;

		// Token: 0x04000186 RID: 390
		protected GridView gvInfo;

		// Token: 0x04000187 RID: 391
		protected AspNetPager AspNetPager1;
	}
}
