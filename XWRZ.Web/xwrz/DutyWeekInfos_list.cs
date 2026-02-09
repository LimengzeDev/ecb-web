using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace XWRZ.Web.xwrz
{
	// Token: 0x02000007 RID: 7
	public class DutyWeekInfos_list : AdminCommonJC
	{
		// Token: 0x06000014 RID: 20 RVA: 0x00002E78 File Offset: 0x00001078
		protected void Page_Load(object sender, EventArgs e)
		{
			this.modelTerm = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (this.modelTerm != null)
			{
				if (!base.IsPostBack && base.modelAreaUser.ColumnDepth > 3)
				{
					this.InitPage();
					this.InitData();
				}
				if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
				{
					MessageBox.ResponseScript(this, "layer.msg('当前学校没有年级')");
				}
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('学校没有设置当前学期')");
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002F00 File Offset: 0x00001100
		private void InitPage()
		{
			DataTable dataTable = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Format("SchoolYear='{0}' and SchoolColumnId={1}", this.modelTerm.SchoolYear, base.modelAreaUser.ColumnID), "OrderId").Tables[0];
			if (dataTable.Rows.Count == 0)
			{
				this.ddlGrade.Items.Add(new ListItem("请选择年级", ""));
				return;
			}
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataSource = dataTable;
			this.ddlGrade.DataBind();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002FB4 File Offset: 0x000011B4
		private void InitData()
		{
			if (!Guid.TryParse(this.ddlGrade.SelectedValue, out this.GradeId))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择年级')");
				return;
			}
			string text = string.Format("ColumnId={0} and TermId='{1}' AND GradeId='{2}'", base.modelAreaUser.ColumnID, this.modelTerm.ID.ToString(), this.GradeId);
			if (this.bllDutyWeek.GetRecordCount(text) > 0)
			{
				if (this.txtName.Text != "")
				{
					text += string.Format(" and ID in (select dutyId from xwrz_duty_member where CName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtName.Text));
				}
				this.btnCreateList.Visible = false;
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("xwrz_duty_info", text, null);
				this.AspNetPager1.PageSize = 10;
				this.gvInfo.DataSource = GetRecordByPageOrder.GetList("xwrz_duty_info", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", text, "WeekNum", null);
				this.gvInfo.DataBind();
				return;
			}
			this.AspNetPager1.RecordCount = 0;
			this.gvInfo.DataSource = null;
			this.gvInfo.DataBind();
			this.btnCreateList.Visible = true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003110 File Offset: 0x00001310
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.btnCreateList.Visible = false;
			this.InitData();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003124 File Offset: 0x00001324
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000312C File Offset: 0x0000132C
		protected void btnCreateList_Click(object sender, EventArgs e)
		{
			try
			{
				this.CreateWeek(this.modelTerm.BeginDate, this.modelTerm.EndDate);
			}
			catch (Exception)
			{
				this.bllDutyWeek.DeleteAll(this.modelTerm.ID, this.GradeId);
				throw new Exception("值周列表创建失败！");
			}
			this.InitData();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003198 File Offset: 0x00001398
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
			this.modelDutyWeek.ColumnId = base.modelAreaUser.ColumnID;
			this.modelDutyWeek.ColumnPath = base.modelAreaUser.ColumnPath;
			this.modelDutyWeek.TermId = this.modelTerm.ID;
			this.modelDutyWeek.WeekNum = new int?(this._nWeek);
			this.modelDutyWeek.StartTime = new DateTime?(value);
			this.modelDutyWeek.EndTime = new DateTime?(value2);
			this.modelDutyWeek.GradeId = this.GradeId;
			this.bllDutyWeek.Add(this.modelDutyWeek);
			this.CreateWeek(value2.AddDays(1.0), EndDate);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000032C9 File Offset: 0x000014C9
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000032D2 File Offset: 0x000014D2
		protected void btnDel_Click(object sender, EventArgs e)
		{
			if (this.bllDutyWeek.DeleteAll(this.modelTerm.ID, this.GradeId))
			{
				MessageBox.Show(this, "删除成功!");
				return;
			}
			MessageBox.Show(this, "删除失败!");
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000330C File Offset: 0x0000150C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			int id = 0;
			if (int.TryParse(this.hidDutyId.Value, out id) && this.hidUserNo.Value.Split(new char[]
			{
				','
			}).Length > 0)
			{
				if (this.bllDutyMember.Save(id, this.hidUserNo.Value, new Guid(base.UserId)))
				{
					MessageBox.ResponseScript(this, "layer.msg('添加成功')");
				}
				else
				{
					MessageBox.ResponseScript(this, "layer.msg('添加失败')");
				}
				this.InitData();
				return;
			}
			MessageBox.ResponseScript(this, "layer.msg('数据错误,请重试')");
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000033A0 File Offset: 0x000015A0
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Label label = (Label)e.Row.FindControl("lblTNames");
				DataTable dataTable = this.bllDutyMember.GetList("dutyId=" + dataRowView["ID"]).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Label label2 = label;
					label2.Text = label2.Text + dataRow["CName"].ToString() + ",";
				}
				if (label.Text.Length > 0)
				{
					label.Text = label.Text.Substring(0, label.Text.Length - 1);
				}
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000034B0 File Offset: 0x000016B0
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnCreateList.Visible = false;
			this.InitData();
		}

		// Token: 0x0400001B RID: 27
		private int _nWeek;

		// Token: 0x0400001C RID: 28
		private Guid GradeId;

		// Token: 0x0400001D RID: 29
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400001E RID: 30
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400001F RID: 31
		private YunEdu.Model.JC_TermInfos modelTerm = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000020 RID: 32
		private XWRZ.BLL.xwrz_duty_info bllDutyWeek = new XWRZ.BLL.xwrz_duty_info();

		// Token: 0x04000021 RID: 33
		private XWRZ.Model.xwrz_duty_info modelDutyWeek = new XWRZ.Model.xwrz_duty_info();

		// Token: 0x04000022 RID: 34
		private XWRZ.BLL.xwrz_duty_member bllDutyMember = new XWRZ.BLL.xwrz_duty_member();

		// Token: 0x04000023 RID: 35
		protected HtmlForm form1;

		// Token: 0x04000024 RID: 36
		protected DropDownList ddlGrade;

		// Token: 0x04000025 RID: 37
		protected TextBox txtName;

		// Token: 0x04000026 RID: 38
		protected Button btnSearch;

		// Token: 0x04000027 RID: 39
		protected Button btnCreateList;

		// Token: 0x04000028 RID: 40
		protected GridView gvInfo;

		// Token: 0x04000029 RID: 41
		protected Panel pnlPage;

		// Token: 0x0400002A RID: 42
		protected AspNetPager AspNetPager1;

		// Token: 0x0400002B RID: 43
		protected HiddenField hidDutyId;

		// Token: 0x0400002C RID: 44
		protected HiddenField hidUserNo;

		// Token: 0x0400002D RID: 45
		protected Button btnSave;

		// Token: 0x0400002E RID: 46
		protected Button btnDel;
	}
}
