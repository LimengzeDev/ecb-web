using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.Teacher
{
	// Token: 0x02000042 RID: 66
	public class Teacher_UseCondition : AdminCommonJC
	{
		// Token: 0x06000152 RID: 338 RVA: 0x000189B8 File Offset: 0x00016BB8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["ColumnPath"] != null)
			{
				this._ColumnPath = base.Request.QueryString["ColumnPath"];
			}
			else
			{
				this._ColumnPath = base.modelAreaUser.ColumnPath;
			}
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = this._ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00018A3C File Offset: 0x00016C3C
		public void Bind()
		{
			DataSet teacherUseCondition = this.bll_Teacher.getTeacherUseCondition(this.txtBeginTime.Text, this.txtEndTime.Text, base.modelAreaUser.ColumnPath, this._ColumnPath, this._CName, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this._AreaName, this._StageTypeCodes);
			this.columnPath.Value = base.modelAreaUser.ColumnPath;
			this.columnPaths.Value = this.Area_Basic1.DefaultColumnPath;
			this.AspNetPager1.RecordCount = teacherUseCondition.Tables[1].Rows.Count;
			this.gvInfo.DataSource = teacherUseCondition.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00018B38 File Offset: 0x00016D38
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this._ColumnPath = this.Area_Basic1.CurrentColumnPath;
			this._CName = this.txtCName.Text;
			this.hi_BeginTime.Value = this.txtBeginTime.Text;
			this.hi_EndTime.Value = this.txtEndTime.Text;
			this._AreaName = this.txtAreaName.Text;
			string areaName = this._AreaName;
			if (areaName != null)
			{
				if (!(areaName == "幼儿园"))
				{
					if (!(areaName == "小学"))
					{
						if (!(areaName == "初中"))
						{
							if (areaName == "高中")
							{
								this._StageTypeCodes = "4";
								this._AreaName = string.Empty;
							}
						}
						else
						{
							this._StageTypeCodes = "3";
							this._AreaName = string.Empty;
						}
					}
					else
					{
						this._StageTypeCodes = "2";
						this._AreaName = string.Empty;
					}
				}
				else
				{
					this._StageTypeCodes = "1";
					this._AreaName = string.Empty;
				}
			}
			this.Bind();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00018C53 File Offset: 0x00016E53
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00018C56 File Offset: 0x00016E56
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00018C59 File Offset: 0x00016E59
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000305 RID: 773
		private TeacherCount bll_Teacher = new TeacherCount();

		// Token: 0x04000306 RID: 774
		private string _ColumnPath = string.Empty;

		// Token: 0x04000307 RID: 775
		private string _CName = string.Empty;

		// Token: 0x04000308 RID: 776
		private string _AreaName = string.Empty;

		// Token: 0x04000309 RID: 777
		private string _StageTypeCodes = string.Empty;

		// Token: 0x0400030A RID: 778
		protected HtmlForm form1;

		// Token: 0x0400030B RID: 779
		protected Panel pnlSearch;

		// Token: 0x0400030C RID: 780
		protected Area_Basic Area_Basic1;

		// Token: 0x0400030D RID: 781
		protected TextBox txtAreaName;

		// Token: 0x0400030E RID: 782
		protected TextBox txtCName;

		// Token: 0x0400030F RID: 783
		protected TextBox txtBeginTime;

		// Token: 0x04000310 RID: 784
		protected TextBox txtEndTime;

		// Token: 0x04000311 RID: 785
		protected Button Button1;

		// Token: 0x04000312 RID: 786
		protected HtmlInputHidden hi_BeginTime;

		// Token: 0x04000313 RID: 787
		protected HtmlInputHidden hi_EndTime;

		// Token: 0x04000314 RID: 788
		protected HtmlInputHidden columnPath;

		// Token: 0x04000315 RID: 789
		protected HtmlInputHidden columnPaths;

		// Token: 0x04000316 RID: 790
		protected GridView gvInfo;

		// Token: 0x04000317 RID: 791
		protected AspNetPager AspNetPager1;
	}
}
