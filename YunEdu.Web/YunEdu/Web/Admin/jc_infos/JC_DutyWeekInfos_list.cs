using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000145 RID: 325
	public class JC_DutyWeekInfos_list : AdminCommonJC
	{
		// Token: 0x06000906 RID: 2310 RVA: 0x000C4CAC File Offset: 0x000C2EAC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack && base.modelAreaUser.ColumnDepth > 3)
			{
				this.InitData(base.modelAreaUser.ColumnID.ToString());
			}
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x000C4CE8 File Offset: 0x000C2EE8
		private void InitData(string strSchoolId)
		{
			if (strSchoolId.Equals(""))
			{
				return;
			}
			DataSet list = this.bllTermInfos.GetList("IsCurrentTerm=1 and SchoolColumnId=" + strSchoolId);
			if (list.Tables.Count <= 0 || list.Tables[0].Rows.Count <= 0)
			{
				this.gvInfo.DataSource = null;
				this.gvInfo.DataBind();
				return;
			}
			DataSet list2 = this.bllDutyWeek.GetList(string.Format("SchoolColumnID={0} and TermId='{1}'", strSchoolId, list.Tables[0].Rows[0]["ID"].ToString()));
			if (list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
			{
				this.btnCreateList.Visible = false;
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_DutyWeekInfos", string.Format("SchoolColumnID={0} and TermId='{1}'", strSchoolId, list.Tables[0].Rows[0]["ID"].ToString()), null);
				this.AspNetPager1.PageSize = 10;
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList("JC_DutyWeekInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", string.Format("SchoolColumnID={0} and TermId='{1}'", strSchoolId, list.Tables[0].Rows[0]["ID"].ToString()), "week", null);
				this.gvInfo.DataBind();
				return;
			}
			this.btnCreateList.Visible = true;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000C4EA8 File Offset: 0x000C30A8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData(this.hidSchoolId.Value);
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x000C4EBC File Offset: 0x000C30BC
		protected void btnCreateList_Click(object sender, EventArgs e)
		{
			if (this.hidSchoolId.Value.Equals(""))
			{
				return;
			}
			this.modeArea = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
			if (this.modeArea != null && this.modeArea.ColumnDepth > 3)
			{
				DataRow dataRow = this.bllTermInfos.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.hidSchoolId.Value).Tables[0].Rows[0];
				this.TermId = new Guid(dataRow["ID"].ToString());
				this.nColumnId = this.modeArea.ColumnID;
				this.strColumnPath = this.modeArea.ColumnPath;
				DateTime beginDate;
				DateTime endDate;
				try
				{
					beginDate = DateTime.Parse(dataRow["BeginDate"].ToString());
					endDate = DateTime.Parse(dataRow["EndDate"].ToString());
				}
				catch (Exception)
				{
					throw new Exception("当前学期的开始时间或结束时间错误！");
				}
				try
				{
					this.CreateWeek(beginDate, endDate);
				}
				catch (Exception)
				{
					this.bllDutyWeek.DeleteByWhere(string.Format("SchoolColumnID={0} and TermId='{1}'", this.nColumnId, this.TermId));
					throw new Exception("值周列表创建失败！");
				}
				this.InitData(this.nColumnId.ToString());
			}
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000C503C File Offset: 0x000C323C
		private void CreateWeek(DateTime beginDate, DateTime EndDate)
		{
			if (beginDate.Date > EndDate.Date)
			{
				return;
			}
			int num = (int)EndDate.Subtract(beginDate).TotalDays;
			if (num > 366)
			{
				MessageBox.Show(this, "当前学期跨度过大,请检查后重试!");
				return;
			}
			this._nWeek++;
			int num2 = (int)beginDate.DayOfWeek;
			if (num2 == 0)
			{
				num2 = 7;
			}
			DateTime value = beginDate.AddDays((double)(1 - num2));
			DateTime value2 = beginDate.AddDays((double)(7 - num2));
			this.modelDutyWeek.SchoolColumnID = new int?(this.nColumnId);
			this.modelDutyWeek.SchoolColumnPath = this.strColumnPath;
			this.modelDutyWeek.TermId = this.TermId;
			this.modelDutyWeek.Week = new int?(this._nWeek);
			this.modelDutyWeek.WeekBeginDate = new DateTime?(value);
			this.modelDutyWeek.WeekEndDate = new DateTime?(value2);
			this.modelDutyWeek.TeacherNos = "";
			this.modelDutyWeek.TNames = "";
			this.modelDutyWeek.LastEditBy = new Guid(base.UserId);
			this.modelDutyWeek.LastEditDate = new DateTime?(DateTime.Now);
			this.modelDutyWeek.SchoolYear = base.ModelTermInfos(this.nColumnId.ToString()).SchoolYear;
			this.bllDutyWeek.Add(this.modelDutyWeek);
			this.CreateWeek(value2.AddDays(1.0), EndDate);
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x000C51BE File Offset: 0x000C33BE
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x000C51C8 File Offset: 0x000C33C8
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.hidSchoolId.Value.Equals(""))
			{
				return;
			}
			DataRow dataRow = this.bllTermInfos.GetList("IsCurrentTerm=1 and SchoolColumnId=" + this.hidSchoolId.Value).Tables[0].Rows[0];
			this.TermId = new Guid(dataRow["ID"].ToString());
			if (this.bllDutyWeek.DeleteByWhere(string.Format("TermId='{0}'", this.TermId)) && this.bllDutyScore.DeleteByWhere(string.Format("TermId='{0}'", this.TermId)))
			{
				MessageBox.Show(this, "删除成功!");
				return;
			}
			MessageBox.Show(this, "删除失败!");
		}

		// Token: 0x04001110 RID: 4368
		private string _strWhere = "";

		// Token: 0x04001111 RID: 4369
		private Guid TermId;

		// Token: 0x04001112 RID: 4370
		private int nColumnId;

		// Token: 0x04001113 RID: 4371
		private string strColumnPath = "";

		// Token: 0x04001114 RID: 4372
		private int _nWeek;

		// Token: 0x04001115 RID: 4373
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001116 RID: 4374
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001117 RID: 4375
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001118 RID: 4376
		private YunEdu.Model.JC_TermInfos modelTermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04001119 RID: 4377
		private YunEdu.BLL.JC_DutyWeekInfos bllDutyWeek = new YunEdu.BLL.JC_DutyWeekInfos();

		// Token: 0x0400111A RID: 4378
		private YunEdu.Model.JC_DutyWeekInfos modelDutyWeek = new YunEdu.Model.JC_DutyWeekInfos();

		// Token: 0x0400111B RID: 4379
		private YunEdu.BLL.JC_DutyScore bllDutyScore = new YunEdu.BLL.JC_DutyScore();

		// Token: 0x0400111C RID: 4380
		protected HtmlForm form1;

		// Token: 0x0400111D RID: 4381
		protected Button btnCreateList;

		// Token: 0x0400111E RID: 4382
		protected Button btnDel;

		// Token: 0x0400111F RID: 4383
		protected GridView gvInfo;

		// Token: 0x04001120 RID: 4384
		protected Panel pnlPage;

		// Token: 0x04001121 RID: 4385
		protected AspNetPager AspNetPager1;

		// Token: 0x04001122 RID: 4386
		protected HiddenField hidSchoolId;
	}
}
