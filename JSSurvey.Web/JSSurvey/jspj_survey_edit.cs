using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using JSSurvey.BLL;
using JSSurvey.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace JSSurvey.Web.JSSurvey
{
	// Token: 0x0200000C RID: 12
	public class jspj_survey_edit : AdminCommonJC
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00006580 File Offset: 0x00004780
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.id);
			}
			if (!base.IsPostBack)
			{
				this.BindItems();
				GetRecordByPageOrder.BindDropDownList(this.ddlModel, new JSSurvey.BLL.jspj_model().GetList("").Tables[0], "", "name", "id", "请选择", "");
				if (this.id != Guid.Empty)
				{
					this.Show();
				}
				else
				{
					GetRecordByPageOrder.BindCheckBoxList(this.chklGrade, new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(base.modelAreaUser.ColumnID.ToString(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear).Tables[0], "", "gradename", "gradecode", "请选择", "");
				}
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000066B4 File Offset: 0x000048B4
		private void Show()
		{
			base.CheckIsHistory(false);
			this.modelJspj_survey = this.bllJspj_survey.GetModel(this.id);
			if (this.modelJspj_survey != null)
			{
				this.txtTitle.Text = this.modelJspj_survey.Title;
				this.txtBeginDate.Text = this.modelJspj_survey.StartDate.ToShortDateString();
				this.txtEndDate.Text = this.modelJspj_survey.EndDate.ToShortDateString();
				this.txtContents.Text = this.modelJspj_survey.Memo;
				this.rbtnlistOpen.SelectedValue = this.modelJspj_survey.IsOpen.ToString();
				this.ddlModel.SelectedValue = this.modelJspj_survey.ModelId.ToString();
				this.ddlModel.Enabled = false;
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(this.modelJspj_survey.TermId);
				if (model != null)
				{
					GetRecordByPageOrder.BindCheckBoxList(this.chklGrade, new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(model.SchoolColumnId.ToString(), model.SchoolYear).Tables[0], "", "gradename", "gradecode", "请选择", "");
					DataTable dataTable = this.bllJspj_survey_grade.GetList("Id='" + this.modelJspj_survey.Id + "'").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.chklGrade.Items.FindByValue(dataRow["gradecode"].ToString()).Selected = true;
					}
					DataTable dataTable2 = this.bll_selectItems.GetList("ID='" + this.modelJspj_survey.Id + "' and SelectItemId in (SELECT Id FROM dbo.jspj_survey_items WHERE IsEnable=1)").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						this.chklItems.Items.FindByValue(dataRow["SelectItemId"].ToString()).Selected = true;
					}
				}
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006998 File Offset: 0x00004B98
		public void BindItems()
		{
			DataTable dataTable = this.bllItems.GetList("ColumnId = '" + base.modelAreaUser.ColumnID + "' and IsEnable=1  Order By ColumnId,OrderId").Tables[0];
			int num = 0;
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.chklItems.Items.Insert(num, new ListItem((dataRow["content"].ToString().Length > 15) ? (dataRow["content"].ToString().Substring(0, 15) + "...") : dataRow["content"].ToString(), dataRow["Id"].ToString()));
				num++;
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006AB8 File Offset: 0x00004CB8
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ddlModel.SelectedValue))
			{
				this.ddlModel.Focus();
				MessageBox.Show(this, "请选择评价模型！");
			}
			else if (string.IsNullOrEmpty(this.txtBeginDate.Text) || string.IsNullOrEmpty(this.txtEndDate.Text))
			{
				this.txtBeginDate.Focus();
				MessageBox.Show(this, "有效日期不能为空！");
			}
			else
			{
				base.CheckIsHistory(false);
				bool flag = false;
				if (this.id != Guid.Empty)
				{
					if (this.bllJspj_survey.GetRecordCount(string.Concat(new object[]
					{
						"SchoolColumnId=",
						base.modelAreaUser.ColumnID,
						" and Title='",
						this.txtTitle.Text.Trim(),
						"' and Id!='",
						this.id,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "教师满意度调查名称已存在！");
						return;
					}
					this.modelJspj_survey = this.bllJspj_survey.GetModel(this.id);
					this.modelJspj_survey.StartDate = DateTime.Parse(this.txtBeginDate.Text);
					this.modelJspj_survey.EndDate = DateTime.Parse(this.txtEndDate.Text);
					this.modelJspj_survey.Title = this.txtTitle.Text;
					this.modelJspj_survey.Memo = this.txtContents.Text;
					this.modelJspj_survey.IsOpen = bool.Parse(this.rbtnlistOpen.SelectedValue);
					if (this.bllJspj_survey.Update(this.modelJspj_survey))
					{
						flag = true;
						this.bllJspj_survey_grade.Delete(this.modelJspj_survey.Id);
					}
				}
				else
				{
					if (this.bllJspj_survey.GetRecordCount(string.Concat(new object[]
					{
						"SchoolColumnId=",
						base.modelAreaUser.ColumnID,
						" and Title='",
						this.txtTitle.Text.Trim(),
						"' and Id!='",
						this.id,
						"'"
					})) > 0)
					{
						MessageBox.Show(this, "教师满意度调查名称已存在！");
						return;
					}
					this.modelJspj_survey = new JSSurvey.Model.jspj_survey();
					this.modelJspj_survey.StartDate = DateTime.Parse(this.txtBeginDate.Text);
					this.modelJspj_survey.EndDate = DateTime.Parse(this.txtEndDate.Text);
					this.modelJspj_survey.Title = this.txtTitle.Text;
					this.modelJspj_survey.Memo = this.txtContents.Text;
					this.modelJspj_survey.IsOpen = bool.Parse(this.rbtnlistOpen.SelectedValue);
					this.modelJspj_survey.ModelId = Guid.Parse(this.ddlModel.SelectedValue);
					this.modelJspj_survey.CreateDate = DateTime.Now;
					this.modelJspj_survey.CreateUserId = new Guid(base.UserId);
					this.modelJspj_survey.SchoolColumnId = base.modelAreaUser.ColumnID;
					this.modelJspj_survey.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					DataTable dataTable = new YunEdu.BLL.JC_TeacherDept().GetList(string.Concat(new object[]
					{
						"TeacherNo='",
						base.UserName,
						"' AND SchoolColumnID=",
						base.modelAreaUser.ColumnID
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						this.modelJspj_survey.DeptId = (int)dataTable.Rows[0]["DeptId"];
						this.modelJspj_survey.DeptPath = dataTable.Rows[0]["DeptPath"].ToString();
					}
					else if (!string.IsNullOrEmpty(base.modelAreaUser.DeptId.ToString()))
					{
						this.modelJspj_survey.DeptId = base.modelAreaUser.DeptId.Value;
						this.modelJspj_survey.DeptPath = base.modelAreaUser.DeptPath;
					}
					this.modelJspj_survey.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
					this.modelJspj_survey.Id = Guid.NewGuid();
					flag = this.bllJspj_survey.Add(this.modelJspj_survey);
				}
				if (flag)
				{
					foreach (object obj in this.chklGrade.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							this.modelJspj_survey_grade = new JSSurvey.Model.jspj_survey_grade();
							this.modelJspj_survey_grade.Id = this.modelJspj_survey.Id;
							this.modelJspj_survey_grade.GradeCode = listItem.Value;
							this.bllJspj_survey_grade.Add(this.modelJspj_survey_grade);
						}
					}
					this.bll_selectItems.Delete(this.modelJspj_survey.Id);
					foreach (object obj2 in this.chklItems.Items)
					{
						ListItem listItem = (ListItem)obj2;
						if (listItem.Selected)
						{
							this.model_selectItems = new JSSurvey.Model.jspj_survey_selectItems();
							this.model_selectItems.ID = this.modelJspj_survey.Id;
							this.model_selectItems.SelectItemId = new Guid(listItem.Value);
							this.bll_selectItems.Add(this.model_selectItems);
						}
					}
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('提交成功！');CloseBox(1);</script>");
				}
			}
		}

		// Token: 0x04000068 RID: 104
		private JSSurvey.Model.jspj_survey modelJspj_survey = new JSSurvey.Model.jspj_survey();

		// Token: 0x04000069 RID: 105
		private JSSurvey.BLL.jspj_survey bllJspj_survey = new JSSurvey.BLL.jspj_survey();

		// Token: 0x0400006A RID: 106
		private JSSurvey.Model.jspj_survey_grade modelJspj_survey_grade = new JSSurvey.Model.jspj_survey_grade();

		// Token: 0x0400006B RID: 107
		private JSSurvey.BLL.jspj_survey_grade bllJspj_survey_grade = new JSSurvey.BLL.jspj_survey_grade();

		// Token: 0x0400006C RID: 108
		private JSSurvey.Model.jspj_survey_selectItems model_selectItems = new JSSurvey.Model.jspj_survey_selectItems();

		// Token: 0x0400006D RID: 109
		private JSSurvey.BLL.jspj_survey_selectItems bll_selectItems = new JSSurvey.BLL.jspj_survey_selectItems();

		// Token: 0x0400006E RID: 110
		private JSSurvey.BLL.jspj_survey_items bllItems = new JSSurvey.BLL.jspj_survey_items();

		// Token: 0x0400006F RID: 111
		private JSSurvey.Model.jspj_survey_items modelItems = new JSSurvey.Model.jspj_survey_items();

		// Token: 0x04000070 RID: 112
		private Guid id = Guid.Empty;

		// Token: 0x04000071 RID: 113
		protected HtmlForm form1;

		// Token: 0x04000072 RID: 114
		protected TextBox txtTitle;

		// Token: 0x04000073 RID: 115
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04000074 RID: 116
		protected DropDownList ddlModel;

		// Token: 0x04000075 RID: 117
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x04000076 RID: 118
		protected CheckBoxList chklGrade;

		// Token: 0x04000077 RID: 119
		protected CustomValidator CustomValidator2;

		// Token: 0x04000078 RID: 120
		protected CheckBoxList chklItems;

		// Token: 0x04000079 RID: 121
		protected CustomValidator CustomValidator1;

		// Token: 0x0400007A RID: 122
		protected TextBox txtContents;

		// Token: 0x0400007B RID: 123
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400007C RID: 124
		protected TextBox txtBeginDate;

		// Token: 0x0400007D RID: 125
		protected RequiredFieldValidator RequiredFieldValidator5;

		// Token: 0x0400007E RID: 126
		protected TextBox txtEndDate;

		// Token: 0x0400007F RID: 127
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x04000080 RID: 128
		protected RadioButtonList rbtnlistOpen;

		// Token: 0x04000081 RID: 129
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000082 RID: 130
		protected Button btnSave;
	}
}
