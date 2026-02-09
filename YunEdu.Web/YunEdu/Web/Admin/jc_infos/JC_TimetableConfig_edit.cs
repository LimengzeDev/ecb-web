using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200006B RID: 107
	public class JC_TimetableConfig_edit : AdminCommonJC
	{
		// Token: 0x06000294 RID: 660 RVA: 0x0002F704 File Offset: 0x0002D904
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(4.ToString()))
			{
				if (!base.IsPostBack)
				{
					this.InitPage();
					if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
					{
						this.ShowInfo(base.Request.QueryString["id"]);
						return;
					}
				}
				return;
			}
			throw new Exception("你没有权限！");
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0002F778 File Offset: 0x0002D978
		private void InitPage()
		{
			this.lblSchool.Text = base.modelAreaUser.AreaName;
			this.lblTerm.Text = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).TermName;
			DataTable dt = this.bll_dicts.GetList("DictTypeId in (63)").Tables[0];
			DataTable dt2 = this.bll_grade.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt2, "", "GradeName", "ID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlWeekday, dt, 63, "请选择", "");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0002F848 File Offset: 0x0002DA48
		private void ShowInfo(string id)
		{
			Guid id2;
			if (Guid.TryParse(id, out id2))
			{
				this.model_timetable_config = this.bll_timetable_config.GetModel(id2);
				this.ddlGrade.SelectedValue = this.model_timetable_config.GradeId.ToString();
				this.ddlGrade.Enabled = false;
				this.ddlWeekday.SelectedValue = this.model_timetable_config.Weekday;
				this.ddlWeekday.Enabled = false;
				this.ddlNumber.SelectedValue = this.model_timetable_config.Number.ToString();
				this.ddlNumber.Enabled = false;
				this.txtStartTime.Text = this.model_timetable_config.StartTime.ToString("HH:mm");
				this.txtEndTime.Text = this.model_timetable_config.EndTime.ToString("HH:mm");
				this.hidEditId.Value = id2.ToString();
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0002F95C File Offset: 0x0002DB5C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidEditId.Value))
			{
				this.model_timetable_config = this.bll_timetable_config.GetModel(new Guid(this.hidEditId.Value));
			}
			else
			{
				this.model_timetable_config = new YunEdu.Model.JC_TimetableConfig();
			}
			this.model_timetable_config.SchoolColumnID = base.modelAreaUser.ColumnID;
			this.model_timetable_config.SchoolColumnPath = base.modelAreaUser.ColumnPath;
			this.model_timetable_config.GradeId = new Guid(this.ddlGrade.SelectedValue);
			this.model_timetable_config.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
			this.model_timetable_config.Weekday = this.ddlWeekday.SelectedValue;
			this.model_timetable_config.Number = int.Parse(this.ddlNumber.SelectedValue);
			this.model_timetable_config.StartTime = DateTime.Parse(this.txtStartTime.Text.Trim());
			this.model_timetable_config.EndTime = DateTime.Parse(this.txtEndTime.Text.Trim());
			bool flag;
			if (!string.IsNullOrEmpty(this.hidEditId.Value))
			{
				flag = this.bll_timetable_config.Update(this.model_timetable_config);
			}
			else
			{
				if (this.bll_timetable_config.GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnID=",
					this.model_timetable_config.SchoolColumnID.ToString(),
					" and TermID='",
					this.model_timetable_config.TermID,
					"' and GradeId='",
					this.model_timetable_config.GradeId,
					"' and Weekday=",
					this.model_timetable_config.Weekday,
					" and Number=",
					this.model_timetable_config.Number
				})) > 0)
				{
					MessageBox.ResponseScript(this, "ShowMessage('当前记录已存在，请重新选择星期或节次！',0)");
					return;
				}
				flag = this.bll_timetable_config.Add(this.model_timetable_config);
			}
			MessageBox.ResponseScript(this, "closeEdit(" + flag.ToString().ToLower() + ")");
		}

		// Token: 0x04000534 RID: 1332
		private YunEdu.BLL.Site_Dictionary bll_dicts = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000535 RID: 1333
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000536 RID: 1334
		private YunEdu.BLL.JC_TimetableConfig bll_timetable_config = new YunEdu.BLL.JC_TimetableConfig();

		// Token: 0x04000537 RID: 1335
		private YunEdu.Model.JC_TimetableConfig model_timetable_config = new YunEdu.Model.JC_TimetableConfig();

		// Token: 0x04000538 RID: 1336
		protected HtmlForm form1;

		// Token: 0x04000539 RID: 1337
		protected Label lblSchool;

		// Token: 0x0400053A RID: 1338
		protected Label lblTerm;

		// Token: 0x0400053B RID: 1339
		protected DropDownList ddlGrade;

		// Token: 0x0400053C RID: 1340
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400053D RID: 1341
		protected DropDownList ddlWeekday;

		// Token: 0x0400053E RID: 1342
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400053F RID: 1343
		protected DropDownList ddlNumber;

		// Token: 0x04000540 RID: 1344
		protected TextBox txtStartTime;

		// Token: 0x04000541 RID: 1345
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000542 RID: 1346
		protected TextBox txtEndTime;

		// Token: 0x04000543 RID: 1347
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000544 RID: 1348
		protected Button btnSave;

		// Token: 0x04000545 RID: 1349
		protected HiddenField hidEditId;
	}
}
