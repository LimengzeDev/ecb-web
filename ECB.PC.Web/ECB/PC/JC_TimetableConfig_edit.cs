using System;
using System.Data;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using XYArea.Term;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000094 RID: 148
	public class JC_TimetableConfig_edit : AdminCommonJC
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x0004B1D4 File Offset: 0x000493D4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.modelAreaUser.ColumnDepth <= 4;
			if (flag)
			{
				bool flag2 = !base.IsPostBack;
				if (flag2)
				{
					this.Area_Term.DefaultColumnPath = base.modelAreaUser.ColumnPath;
					this.Area_Term.UserId = base.UserId;
					this.Area_Term.RoleLevel = base.RoleLevel;
					this.Area_Term.IsTermEnable = true;
					base.CheckIsHistory(this.Area_Term.IsHistory);
					this.InitPage();
					bool flag3 = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
					if (flag3)
					{
						this.ShowInfo(base.Request.QueryString["id"]);
					}
				}
				return;
			}
			throw new Exception("你没有权限！");
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0004B2D8 File Offset: 0x000494D8
		private void InitPage()
		{
			DataTable dt = this.bll_dicts.GetList("DictTypeId in (63)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlWeekday, dt, 63, "请选择", "");
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0004B31C File Offset: 0x0004951C
		private void ShowInfo(string id)
		{
			Guid id2;
			bool flag = Guid.TryParse(id, out id2);
			if (flag)
			{
				this.model_timetable_config = this.bll_timetable_config.GetModel(id2);
				this.ddlWeekday.SelectedValue = this.model_timetable_config.Weekday;
				this.ddlWeekday.Enabled = false;
				this.ddlNumber.SelectedValue = this.model_timetable_config.Number.ToString();
				this.ddlNumber.Enabled = false;
				this.ddlType.SelectedValue = this.model_timetable_config.LessonType.ToString();
				this.txtStartTime.Text = this.model_timetable_config.StartTime.ToString("HH:mm");
				this.txtEndTime.Text = this.model_timetable_config.EndTime.ToString("HH:mm");
				this.hidEditId.Value = id2.ToString();
				this.Area_Term.DefaultColumnPath = this.model_timetable_config.SchoolColumnPath;
				this.Area_Term.TermId = this.model_timetable_config.TermID.ToString();
				this.Area_Term.IsTermEnable = true;
				this.Area_Term.Enabled = false;
				return;
			}
			throw new Exception("参数错误！");
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0004B484 File Offset: 0x00049684
		protected void btnSave_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.hidEditId.Value);
			if (flag)
			{
				this.model_timetable_config = this.bll_timetable_config.GetModel(new Guid(this.hidEditId.Value));
			}
			else
			{
				this.model_timetable_config = new ECB.PC.Model.JC_TimetableConfig();
			}
			this.model_timetable_config.SchoolColumnID = Convert.ToInt32(this.Area_Term.CurrentColumnId);
			this.model_timetable_config.SchoolColumnPath = this.Area_Term.CurrentColumnPath;
			this.model_timetable_config.TermID = new Guid(this.Area_Term.TermId);
			this.model_timetable_config.Weekday = this.ddlWeekday.SelectedValue;
			this.model_timetable_config.Number = int.Parse(this.ddlNumber.SelectedValue);
			this.model_timetable_config.LessonType = int.Parse(this.ddlType.SelectedValue);
			this.model_timetable_config.StartTime = DateTime.Parse(this.txtStartTime.Text.Trim());
			this.model_timetable_config.EndTime = DateTime.Parse(this.txtEndTime.Text.Trim());
			bool flag2 = !string.IsNullOrEmpty(this.hidEditId.Value);
			bool flag3;
			if (flag2)
			{
				flag3 = this.bll_timetable_config.Update(this.model_timetable_config);
			}
			else
			{
				bool flag4 = this.bll_timetable_config.GetRecordCount(string.Concat(new string[]
				{
					"SchoolColumnID=",
					this.model_timetable_config.SchoolColumnID.ToString(),
					" and TermID='",
					this.model_timetable_config.TermID.ToString(),
					"' and Weekday=",
					this.model_timetable_config.Weekday,
					" and Number=",
					this.model_timetable_config.Number.ToString()
				})) <= 0;
				if (!flag4)
				{
					MessageBox.ResponseScript(this, "ShowMessage('当前记录已存在，请重新选择星期或节次！',0)");
					return;
				}
				flag3 = this.bll_timetable_config.Add(this.model_timetable_config);
			}
			MessageBox.ResponseScript(this, "closeEdit(" + flag3.ToString().ToLower() + ")");
		}

		// Token: 0x0400088C RID: 2188
		private Site_Dictionary bll_dicts = new Site_Dictionary();

		// Token: 0x0400088D RID: 2189
		private JC_GradeInfos bll_grade = new JC_GradeInfos();

		// Token: 0x0400088E RID: 2190
		private ECB.PC.BLL.JC_TimetableConfig bll_timetable_config = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x0400088F RID: 2191
		private ECB.PC.Model.JC_TimetableConfig model_timetable_config = new ECB.PC.Model.JC_TimetableConfig();

		// Token: 0x04000890 RID: 2192
		protected HtmlForm form1;

		// Token: 0x04000891 RID: 2193
		protected Area_Term Area_Term;

		// Token: 0x04000892 RID: 2194
		protected DropDownList ddlWeekday;

		// Token: 0x04000893 RID: 2195
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000894 RID: 2196
		protected DropDownList ddlNumber;

		// Token: 0x04000895 RID: 2197
		protected DropDownList ddlType;

		// Token: 0x04000896 RID: 2198
		protected TextBox txtStartTime;

		// Token: 0x04000897 RID: 2199
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000898 RID: 2200
		protected TextBox txtEndTime;

		// Token: 0x04000899 RID: 2201
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x0400089A RID: 2202
		protected Button btnSave;

		// Token: 0x0400089B RID: 2203
		protected HiddenField hidEditId;
	}
}
