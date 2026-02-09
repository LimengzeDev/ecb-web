using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000041 RID: 65
	public class Teacher_ModuleCount : Page
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00018718 File Offset: 0x00016918
		protected void Page_Load(object sender, EventArgs e)
		{
			this._ColumnPath = base.Request.QueryString["ColumnPath"];
			this.Start = base.Request.QueryString["start"];
			this.End = base.Request.QueryString["end"];
			this.UserId = base.Request.QueryString["UserId"];
			if (!base.IsPostBack)
			{
				this.Bind();
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000187A8 File Offset: 0x000169A8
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
			DataSet teacherModuleCount = this.bll_Teacher.getTeacherModuleCount(this._ColumnPath, this.UserId, this.Start, this.End, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this._ModuleName, this._appId);
			this.AspNetPager1.RecordCount = teacherModuleCount.Tables[1].Rows.Count;
			this.gvInfo.DataSource = teacherModuleCount.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00018940 File Offset: 0x00016B40
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0001894A File Offset: 0x00016B4A
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040002F4 RID: 756
		private TeacherCount bll_Teacher = new TeacherCount();

		// Token: 0x040002F5 RID: 757
		private string _ColumnPath = string.Empty;

		// Token: 0x040002F6 RID: 758
		private string Start = string.Empty;

		// Token: 0x040002F7 RID: 759
		private string End = string.Empty;

		// Token: 0x040002F8 RID: 760
		private string UserId = string.Empty;

		// Token: 0x040002F9 RID: 761
		private string _ModuleName = string.Empty;

		// Token: 0x040002FA RID: 762
		private string _appId = string.Empty;

		// Token: 0x040002FB RID: 763
		protected HtmlForm form1;

		// Token: 0x040002FC RID: 764
		protected Panel pnlSearch;

		// Token: 0x040002FD RID: 765
		protected HtmlSelect ddlApplications;

		// Token: 0x040002FE RID: 766
		protected HtmlSelect ddlModuleName1;

		// Token: 0x040002FF RID: 767
		protected Button Button1;

		// Token: 0x04000300 RID: 768
		protected HtmlInputHidden inpModuleName;

		// Token: 0x04000301 RID: 769
		protected HtmlInputHidden ddlIndex;

		// Token: 0x04000302 RID: 770
		protected HtmlInputHidden ddlAppId;

		// Token: 0x04000303 RID: 771
		protected GridView gvInfo;

		// Token: 0x04000304 RID: 772
		protected AspNetPager AspNetPager1;
	}
}
