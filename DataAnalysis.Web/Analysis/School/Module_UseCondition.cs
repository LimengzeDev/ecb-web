using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x0200001B RID: 27
	public class Module_UseCondition : AdminCommonJC
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x0000E698 File Offset: 0x0000C898
		protected void Page_Load(object sender, EventArgs e)
		{
			this.inpColumnPath.Value = base.modelAreaUser.ColumnPath;
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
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
			this.hi_BeginTime.Value = this.txtBeginTime.Text;
			this.hi_EndTime.Value = this.txtEndTime.Text;
			this.ddlIndex.Value = this.ddlIndex.Value;
			this.inpModuleName.Value = this.inpModuleName.Value;
			this.ddlAppId.Value = this.ddlAppId.Value;
			DataSet moduleUseConditions = this.bll_School.getModuleUseConditions(this.txtBeginTime.Text, this.txtEndTime.Text, this._ModuleName, this._appId, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, base.modelAreaUser.ColumnPath);
			this.AspNetPager1.RecordCount = moduleUseConditions.Tables[1].Rows.Count;
			this.gvInfo.DataSource = moduleUseConditions.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000E89F File Offset: 0x0000CA9F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000E8A9 File Offset: 0x0000CAA9
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000149 RID: 329
		private School bll_School = new School();

		// Token: 0x0400014A RID: 330
		private string _ModuleName = string.Empty;

		// Token: 0x0400014B RID: 331
		private string _appId = string.Empty;

		// Token: 0x0400014C RID: 332
		protected HtmlForm form1;

		// Token: 0x0400014D RID: 333
		protected Panel pnlSearch;

		// Token: 0x0400014E RID: 334
		protected HtmlSelect ddlApplications;

		// Token: 0x0400014F RID: 335
		protected HtmlSelect ddlModuleName1;

		// Token: 0x04000150 RID: 336
		protected TextBox txtBeginTime;

		// Token: 0x04000151 RID: 337
		protected TextBox txtEndTime;

		// Token: 0x04000152 RID: 338
		protected Button Button1;

		// Token: 0x04000153 RID: 339
		protected HtmlInputHidden inpColumnPath;

		// Token: 0x04000154 RID: 340
		protected HtmlInputHidden inpModuleName;

		// Token: 0x04000155 RID: 341
		protected HtmlInputHidden ddlIndex;

		// Token: 0x04000156 RID: 342
		protected HtmlInputHidden ddlAppId;

		// Token: 0x04000157 RID: 343
		protected HtmlInputHidden hi_BeginTime;

		// Token: 0x04000158 RID: 344
		protected HtmlInputHidden hi_EndTime;

		// Token: 0x04000159 RID: 345
		protected GridView gvInfo;

		// Token: 0x0400015A RID: 346
		protected AspNetPager AspNetPager1;
	}
}
