using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.UserControls;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A6 RID: 422
	public class JC_TestScores_edit : AdminCommonJC
	{
		// Token: 0x06000C30 RID: 3120 RVA: 0x00109A0C File Offset: 0x00107C0C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._action = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack && !string.IsNullOrEmpty(base.Request.QueryString["testId"]))
			{
				this.hidTestId.Value = base.Request.QueryString["testId"];
				string studentId = string.Empty;
				if (this._action == CodeTable.ActionType.Edit.ToString())
				{
					studentId = base.Request.QueryString["studentId"];
				}
				this.BindData(studentId);
			}
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x00109AD0 File Offset: 0x00107CD0
		private void BindData(string studentId = "")
		{
			if (!string.IsNullOrEmpty(this.hidTestId.Value))
			{
				if (!string.IsNullOrEmpty(studentId))
				{
					this.hidUserId.Value = studentId;
					this.modelStudent = this.bllStudent.GetModel(new Guid(this.hidUserId.Value));
					if (this.modelStudent != null)
					{
						this.txtUserId.Text = this.modelStudent.StudentName;
						this.modelTest = this.bllTest.GetModel(new Guid(this.hidTestId.Value), this.modelStudent.ClassID);
					}
				}
				if (this.modelTest != null)
				{
					this.txtTestId.Text = this.modelTest.TestName;
					this.modelGrade = this.bllGrade.GetModel(this.modelTest.GradeID);
					this.modelClass = this.bllClass.GetModel(this.modelTest.ClassID);
					DataSet dataSet = null;
					if (this.modelGrade != null && this.modelClass != null)
					{
						if (this._action == CodeTable.ActionType.Edit.ToString())
						{
							this.UC_GetAreaList.ClassValue = this.modelTest.ClassID.ToString();
							dataSet = GetRecordByPageOrder.GetModel("JC_TestScores JOIN JC_Tests ON JC_Tests.ClassID=JC_TestScores.ClassID AND JC_Tests.ID=JC_TestScores.TestID JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND JC_TestScores.SubjectCode = DictValue AND CHARINDEX(','+DictValue+',',','+testsubjectcode+',')>0", "JC_TestScores.ID,DictText SubjectName,DictValue SubjectCode,StuInClassNo,JC_TestScores.Remark,JC_TestScores.Evaluate,CASE WHEN scoretype=1 then Convert(varchar,ScoreTotal) else Score3 end Score,case when isnull(IsAbsent,0)=0 then 'false' else 'true' end IsAbsent,case when isnull(IsCheat,0)=0 then 'false' else 'true' end IsCheat ", string.Concat(new string[]
							{
								"JC_TestScores.TestID = '",
								this.hidTestId.Value,
								"' AND JC_TestScores.UserID = '",
								this.hidUserId.Value,
								"'"
							}), null);
							if (dataSet.Tables[0].Rows.Count > 0)
							{
								this.txtClassNo.Text = dataSet.Tables[0].Rows[0]["StuInClassNo"].ToString();
							}
						}
						if (this._action == CodeTable.ActionType.Add.ToString() || dataSet.Tables[0].Rows.Count == 0)
						{
							if (!string.IsNullOrEmpty(this.hidUserId.Value))
							{
								new YunEdu.BLL.JC_TestScores().DeleteByTestIdAndUserId(new Guid(this.hidTestId.Value), new Guid(this.hidUserId.Value));
							}
							dataSet = GetRecordByPageOrder.GetModel("JC_Tests JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND CHARINDEX(','+DictValue+',',','+testsubjectcode+',')>0", "''ID,DictText SubjectName,DictValue SubjectCode,''Score,'false'IsAbsent,'false'IsCheat,''Remark,''Evaluate,''StuInClassNo", string.Concat(new object[]
							{
								"JC_Tests.ID = '",
								this.modelTest.ID,
								"' AND JC_Tests.ClassID = '",
								this.modelClass.ID,
								"'"
							}), null);
						}
					}
					this.gvSubjectScore.DataSource = dataSet;
					this.gvSubjectScore.DataBind();
				}
			}
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x00109DA0 File Offset: 0x00107FA0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.hidTestId.Value))
			{
				return;
			}
			this.modelStudent = this.bllStudent.GetModel(new Guid(this.hidUserId.Value));
			if (this.modelStudent == null)
			{
				return;
			}
			Guid testID = new Guid(this.hidTestId.Value);
			int num = 0;
			foreach (object obj in this.gvSubjectScore.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				TextBox textBox = gridViewRow.FindControl("txtScore") as TextBox;
				TextBox textBox2 = gridViewRow.FindControl("txtEvaluate") as TextBox;
				TextBox textBox3 = gridViewRow.FindControl("txtRemark") as TextBox;
				CheckBox checkBox = gridViewRow.FindControl("cbxIsCheat") as CheckBox;
				CheckBox checkBox2 = gridViewRow.FindControl("cbxIsAbsent") as CheckBox;
				this.modelTesScore.TestID = testID;
				this.modelTesScore.UserID = this.modelStudent.ID;
				this.modelTesScore.StudentCode = this.modelStudent.StudentCode;
				this.modelTesScore.ClassID = this.modelStudent.ClassID;
				this.modelTesScore.StuInClassNo = this.txtClassNo.Text.Trim();
				this.modelTesScore.SubjectCode = this.gvSubjectScore.DataKeys[gridViewRow.RowIndex][1].ToString();
				this.modelTesScore.SchoolColumnID = this.modelStudent.ColumnId;
				this.modelTesScore.SchoolColumnPath = this.modelStudent.ColumnPath;
				this.modelTesScore.SchoolYear = base.ModelTermInfos(this.modelTesScore.SchoolColumnID.ToString()).SchoolYear;
				decimal num2;
				if (!string.IsNullOrEmpty(textBox.Text.Trim()) && decimal.TryParse(textBox.Text.Trim(), out num2))
				{
					this.modelTesScore.Score1 = new decimal?(decimal.Parse(textBox.Text.Trim()));
					this.modelTesScore.Score2 = new decimal?(0m);
					this.modelTesScore.ScoreType = "1";
					this.modelTesScore.Score3 = string.Empty;
					this.modelTesScore.ScoreTotal = this.modelTesScore.Score1 + this.modelTesScore.Score2;
				}
				else
				{
					this.modelTesScore.ScoreTotal = (this.modelTesScore.Score1 = new decimal?(0m));
					this.modelTesScore.Score3 = textBox.Text.Trim();
					this.modelTesScore.ScoreType = "2";
				}
				if (textBox3 != null)
				{
					this.modelTesScore.Remark = textBox3.Text.Trim();
				}
				else
				{
					this.modelTesScore.Remark = "";
				}
				if (checkBox2 != null)
				{
					this.modelTesScore.IsAbsent = checkBox2.Checked;
				}
				else
				{
					this.modelTesScore.IsAbsent = false;
				}
				if (checkBox != null)
				{
					this.modelTesScore.IsCheat = checkBox.Checked;
				}
				else
				{
					this.modelTesScore.IsCheat = false;
				}
				this.modelTesScore.Evaluate = textBox2.Text.Trim();
				if (string.IsNullOrEmpty(this.gvSubjectScore.DataKeys[gridViewRow.RowIndex][0].ToString()))
				{
					if (!this.bllTestScore.Add(this.modelTesScore))
					{
						num++;
					}
				}
				else
				{
					this.modelTesScore.ID = new Guid(this.gvSubjectScore.DataKeys[gridViewRow.RowIndex][0].ToString());
					if (!this.bllTestScore.Update(this.modelTesScore))
					{
						num++;
					}
				}
			}
			if (num == 0)
			{
				MessageBox.ShowAndRedirect(this, "保存成功！", "JC_TestScores_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0010A23C File Offset: 0x0010843C
		protected void btnLoad_Click(object sender, EventArgs e)
		{
			this.BindData(this.hidUserId.Value);
		}

		// Token: 0x04001A00 RID: 6656
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04001A01 RID: 6657
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04001A02 RID: 6658
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001A03 RID: 6659
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001A04 RID: 6660
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001A05 RID: 6661
		private YunEdu.Model.JC_Tests modelTest = new YunEdu.Model.JC_Tests();

		// Token: 0x04001A06 RID: 6662
		private YunEdu.Model.JC_ClassInfos modelClass = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04001A07 RID: 6663
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001A08 RID: 6664
		private YunEdu.Model.JC_TestScores modelTesScore = new YunEdu.Model.JC_TestScores();

		// Token: 0x04001A09 RID: 6665
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001A0A RID: 6666
		private string _action = "Add";

		// Token: 0x04001A0B RID: 6667
		protected HtmlForm form1;

		// Token: 0x04001A0C RID: 6668
		protected Panel pnlAdminTop;

		// Token: 0x04001A0D RID: 6669
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001A0E RID: 6670
		protected TextBox txtTestId;

		// Token: 0x04001A0F RID: 6671
		protected TextBox txtUserId;

		// Token: 0x04001A10 RID: 6672
		protected Button btnLoad;

		// Token: 0x04001A11 RID: 6673
		protected HiddenField hidUserId;

		// Token: 0x04001A12 RID: 6674
		protected HiddenField hidTestId;

		// Token: 0x04001A13 RID: 6675
		protected TextBox txtClassNo;

		// Token: 0x04001A14 RID: 6676
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x04001A15 RID: 6677
		protected GridView gvSubjectScore;

		// Token: 0x04001A16 RID: 6678
		protected Button btnSave;
	}
}
