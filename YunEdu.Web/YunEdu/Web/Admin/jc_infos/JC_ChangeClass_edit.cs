using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D2 RID: 210
	public class JC_ChangeClass_edit : AdminCommonJC
	{
		// Token: 0x060005C1 RID: 1473 RVA: 0x0007FCEC File Offset: 0x0007DEEC
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.Form["action"];
			if (!string.IsNullOrEmpty(text) && text.Equals("Change"))
			{
				string text2 = base.Request.Form["studentList"];
				if (!string.IsNullOrEmpty(text2))
				{
					this.ChangeStudentClass(text2);
				}
			}
			if (!base.IsPostBack)
			{
				this.BindGrade();
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0007FD58 File Offset: 0x0007DF58
		private void BindGrade()
		{
			DataSet gradeBySchoolYear = this.bllGrade.GetGradeBySchoolYear(base.modelAreaUser.ColumnID.ToString(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear);
			GetRecordByPageOrder.BindDropDownList(this.ddlGradeFrom, gradeBySchoolYear.Tables[0], "", "GradeName", "ID", "请选择", "");
			this.BindClass("");
			this.ddlGradeTo.Items.Clear();
			this.ddlGradeTo.Items.Add(new ListItem(this.ddlGradeFrom.SelectedItem.Text, this.ddlGradeFrom.SelectedItem.Value));
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0007FE24 File Offset: 0x0007E024
		private void BindClass(string gradeId)
		{
			if (!string.IsNullOrEmpty(gradeId))
			{
				DataSet list = this.bllClass.GetList(0, "GradeId='" + gradeId + "'", "OrderId");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassFrom, list.Tables[0], "", "ClassName", "ID", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassTo, list.Tables[0], "", "ClassName", "ID", "请选择", "");
				return;
			}
			GetRecordByPageOrder.BindDropDownList(this.ddlClassFrom, null, "", "ClassName", "ID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlClassTo, null, "", "ClassName", "ID", "请选择", "");
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0007FF0C File Offset: 0x0007E10C
		private void BindStudents(GridView grid, string classId)
		{
			DataSet dataSet = null;
			if (!string.IsNullOrEmpty(classId))
			{
				dataSet = this.bllStudent.GetListByDict("ClassId='" + classId + "'");
			}
			if (dataSet != null && dataSet.Tables.Count > 0)
			{
				dataSet.Tables[0].Columns.Add("IsEmpty", typeof(string));
				if (dataSet.Tables[0].Rows.Count == 0)
				{
					DataRow dataRow = dataSet.Tables[0].NewRow();
					dataRow["IsEmpty"] = "true";
					dataSet.Tables[0].Rows.InsertAt(dataRow, 0);
				}
			}
			grid.DataSource = dataSet;
			grid.DataBind();
			grid.Visible = true;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0007FFE0 File Offset: 0x0007E1E0
		protected void ddlGradeFrom_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass(this.ddlGradeFrom.SelectedValue);
			this.BindStudents(this.gvFromClass, "");
			this.BindStudents(this.gvToClass, "");
			this.hidGradeId.Value = this.ddlGradeFrom.SelectedValue;
			this.ddlGradeTo.Items.Clear();
			this.ddlGradeTo.Items.Add(new ListItem(this.ddlGradeFrom.SelectedItem.Text, this.ddlGradeFrom.SelectedItem.Value));
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0008007C File Offset: 0x0007E27C
		protected void ddlClassFrom_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.gvFromClass.Visible = false;
			if (!string.IsNullOrEmpty(this.ddlClassTo.SelectedValue) && this.ddlClassFrom.SelectedValue == this.ddlClassTo.SelectedValue)
			{
				MessageBox.Show(this, "不选择同一班级！");
				return;
			}
			this.BindStudents(this.gvFromClass, this.ddlClassFrom.SelectedValue);
			this.hidClassFromId.Value = this.ddlClassFrom.SelectedValue;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00080100 File Offset: 0x0007E300
		protected void ddlClassTo_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.gvToClass.Visible = false;
			if (!string.IsNullOrEmpty(this.ddlClassFrom.SelectedValue) && this.ddlClassFrom.SelectedValue == this.ddlClassTo.SelectedValue)
			{
				MessageBox.Show(this, "不选择同一班级！");
				return;
			}
			this.BindStudents(this.gvToClass, this.ddlClassTo.SelectedValue);
			this.hidClassToId.Value = this.ddlClassTo.SelectedValue;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00080184 File Offset: 0x0007E384
		private void ChangeStudentClass(string studetnIdList)
		{
			string reason = base.Request.Form["reason"];
			string input = base.Request.Form["gradeId"];
			string input2 = base.Request.Form["fromClass"];
			string input3 = base.Request.Form["toClass"];
			new YunEdu.BLL.JC_Students_Exchanges();
			string[] array = studetnIdList.Split(new char[]
			{
				','
			});
			int num = 0;
			int num2 = 0;
			Guid id;
			Guid fromClassId;
			Guid guid;
			if (array.Length > 1 && Guid.TryParse(input, out id) && Guid.TryParse(input2, out fromClassId) && Guid.TryParse(input3, out guid))
			{
				YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(id);
				foreach (string text in array)
				{
					Guid guid2;
					if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid2))
					{
						YunEdu.Model.JC_StudentInfos model2 = this.bllStudent.GetModel(guid2);
						if (model2 != null)
						{
							model2.ClassID = guid;
							if (this.bllStudent.Update(model2))
							{
								YunEdu.Model.JC_ChangeClass jc_ChangeClass = new YunEdu.Model.JC_ChangeClass();
								jc_ChangeClass.ColumnId = new int?(base.modelAreaUser.ColumnID);
								jc_ChangeClass.ColumnPath = base.modelAreaUser.ColumnPath;
								jc_ChangeClass.CreateDate = new DateTime?(DateTime.Now);
								jc_ChangeClass.CreateUserId = new Guid(base.UserId);
								jc_ChangeClass.FromClassId = fromClassId;
								jc_ChangeClass.ToClassId = guid;
								jc_ChangeClass.UserId = guid2;
								jc_ChangeClass.Reason = reason;
								jc_ChangeClass.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
								jc_ChangeClass.GradeId = model.ID;
								jc_ChangeClass.SchoolYear = model.SchoolYear;
								this.bllChangeClass.Add(jc_ChangeClass);
							}
							num2++;
						}
						else
						{
							num++;
						}
					}
				}
			}
			string text2 = "{{\"code\":\"{0}\",\"msg\":\"{1}\"}}";
			if (num > 0 || num2 == 0)
			{
				text2 = string.Format(text2, "error", "调动出现错误！");
			}
			else if (num2 > 0)
			{
				text2 = string.Format(text2, "ok", "调动成功！");
			}
			base.Response.Clear();
			base.Response.Write(text2);
			base.Response.End();
		}

		// Token: 0x04000B85 RID: 2949
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000B86 RID: 2950
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000B87 RID: 2951
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000B88 RID: 2952
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000B89 RID: 2953
		private YunEdu.BLL.JC_ChangeClass bllChangeClass = new YunEdu.BLL.JC_ChangeClass();

		// Token: 0x04000B8A RID: 2954
		protected HtmlForm form1;

		// Token: 0x04000B8B RID: 2955
		protected DropDownList ddlGradeFrom;

		// Token: 0x04000B8C RID: 2956
		protected DropDownList ddlClassFrom;

		// Token: 0x04000B8D RID: 2957
		protected GridView gvFromClass;

		// Token: 0x04000B8E RID: 2958
		protected DropDownList ddlGradeTo;

		// Token: 0x04000B8F RID: 2959
		protected DropDownList ddlClassTo;

		// Token: 0x04000B90 RID: 2960
		protected GridView gvToClass;

		// Token: 0x04000B91 RID: 2961
		protected TextBox txtReason;

		// Token: 0x04000B92 RID: 2962
		protected HiddenField hidGradeId;

		// Token: 0x04000B93 RID: 2963
		protected HiddenField hidClassFromId;

		// Token: 0x04000B94 RID: 2964
		protected HiddenField hidClassToId;
	}
}
