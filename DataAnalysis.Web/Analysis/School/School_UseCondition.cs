using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DataAnalysis.BLL;
using Wuqi.Webdiyer;
using XYArea.Basic;
using YunEdu.Authority;

namespace DataAnalysis.Web.Analysis.School
{
	// Token: 0x02000024 RID: 36
	public class School_UseCondition : AdminCommonJC
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x0000F46C File Offset: 0x0000D66C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Bind();
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000F4A4 File Offset: 0x0000D6A4
		public void Bind()
		{
			DataSet schoolUseCondition = this.bll_School.getSchoolUseCondition(this.txtBeginTime.Text, this.txtEndTime.Text, base.modelAreaUser.ColumnPath, this.Area_Basic1.CurrentColumnPath, (this.AspNetPager1.CurrentPageIndex - 1) * this.AspNetPager1.PageSize + 1, this.AspNetPager1.CurrentPageIndex * this.AspNetPager1.PageSize, this._AreaName, this._StageTypeCodes);
			this.columnPath.Value = base.modelAreaUser.ColumnPath;
			this.columnPaths.Value = this.Area_Basic1.DefaultColumnPath;
			this.AspNetPager1.RecordCount = schoolUseCondition.Tables[1].Rows.Count;
			this.gvInfo.DataSource = schoolUseCondition.Tables[0];
			this.gvInfo.DataBind();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000F59C File Offset: 0x0000D79C
		protected void btnSearch_Click(object sender, EventArgs e)
		{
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

		// Token: 0x060000C7 RID: 199 RVA: 0x0000F695 File Offset: 0x0000D895
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000189 RID: 393
		private School bll_School = new School();

		// Token: 0x0400018A RID: 394
		private string _AreaName = string.Empty;

		// Token: 0x0400018B RID: 395
		private string _StageTypeCodes = string.Empty;

		// Token: 0x0400018C RID: 396
		protected HtmlForm form1;

		// Token: 0x0400018D RID: 397
		protected Panel pnlSearch;

		// Token: 0x0400018E RID: 398
		protected Area_Basic Area_Basic1;

		// Token: 0x0400018F RID: 399
		protected TextBox txtAreaName;

		// Token: 0x04000190 RID: 400
		protected TextBox txtBeginTime;

		// Token: 0x04000191 RID: 401
		protected TextBox txtEndTime;

		// Token: 0x04000192 RID: 402
		protected Button Button1;

		// Token: 0x04000193 RID: 403
		protected HtmlInputHidden hi_BeginTime;

		// Token: 0x04000194 RID: 404
		protected HtmlInputHidden hi_EndTime;

		// Token: 0x04000195 RID: 405
		protected HtmlInputHidden columnPath;

		// Token: 0x04000196 RID: 406
		protected HtmlInputHidden columnPaths;

		// Token: 0x04000197 RID: 407
		protected GridView gvInfo;

		// Token: 0x04000198 RID: 408
		protected AspNetPager AspNetPager1;
	}
}
