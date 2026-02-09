using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A8 RID: 424
	public class JC_TestScores_show : AdminCommonJC
	{
		// Token: 0x06000C47 RID: 3143 RVA: 0x0010BED8 File Offset: 0x0010A0D8
		protected void Page_Load(object sender, EventArgs e)
		{
			this.TestId = base.Request.QueryString["testId"];
			this.ClassId = base.Request.QueryString["ClassID"];
			if (!base.IsPostBack && !string.IsNullOrEmpty(this.TestId) && !string.IsNullOrEmpty(this.ClassId))
			{
				this.BindData();
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0010BF44 File Offset: 0x0010A144
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.TestId))
			{
				stringBuilder.AppendFormat("a.TestID='{0}'", this.TestId);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0010BF7C File Offset: 0x0010A17C
		private void BindData()
		{
			DataSet dataSet = new DataSet();
			if (base.RoleLevel.Contains(8.ToString()))
			{
				DataSet listByParentsUserID = new JC_StudentInfos().GetListByParentsUserID(base.UserId);
				if (listByParentsUserID.Tables[0].Rows.Count > 0)
				{
					dataSet = GetRecordByPageOrder.GetModel("JC_TestScores JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND Site_Dictionary.DictValue= JC_TestScores.SubjectCode", "(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) 成绩,DictText as 科目", string.Concat(new object[]
					{
						"TestID='",
						this.TestId,
						"' and ClassID='",
						this.ClassId,
						"' and UserID='",
						listByParentsUserID.Tables[0].Rows[0]["ID"],
						"'"
					}), null);
					if (dataSet.Tables.Count > 0)
					{
						this.gvTestScore.Columns.Clear();
						foreach (object obj in dataSet.Tables[0].Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							BoundField boundField = new BoundField();
							boundField.DataField = dataColumn.ColumnName;
							boundField.HeaderText = dataColumn.ColumnName;
							this.gvTestScore.Columns.Add(boundField);
						}
						this.gvTestScore.DataSource = dataSet;
						this.gvTestScore.DataBind();
						return;
					}
				}
			}
			else if (base.RoleLevel.Contains(7.ToString()))
			{
				dataSet = GetRecordByPageOrder.GetModel("JC_TestScores JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND Site_Dictionary.DictValue= JC_TestScores.SubjectCode", "DictText as 科目,(CASE WHEN ScoreType=2 THEN Score3 WHEN ScoreType=1 THEN Convert(NVARCHAR,ScoreTotal)END) 成绩", string.Concat(new string[]
				{
					"TestID='",
					this.TestId,
					"' and ClassID='",
					this.ClassId,
					"' and UserID='",
					base.UserId,
					"'"
				}), null);
				if (dataSet.Tables.Count > 0)
				{
					this.gvTestScore.Columns.Clear();
					foreach (object obj2 in dataSet.Tables[0].Columns)
					{
						DataColumn dataColumn2 = (DataColumn)obj2;
						BoundField boundField2 = new BoundField();
						boundField2.DataField = dataColumn2.ColumnName;
						boundField2.HeaderText = dataColumn2.ColumnName;
						this.gvTestScore.Columns.Add(boundField2);
					}
					this.gvTestScore.DataSource = dataSet;
					this.gvTestScore.DataBind();
					return;
				}
			}
			else
			{
				dataSet = new JC_TestScores().GetScoreByClassIdAndTestId(new Guid(this.ClassId), new Guid(this.TestId));
				if (base.RoleLevel.Contains(6.ToString()))
				{
					DataSet teachClass = new JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, "");
					if (teachClass.Tables[0].Rows.Count > 0)
					{
						DataColumn[] primaryKey = new DataColumn[]
						{
							teachClass.Tables[0].Columns["ID"]
						};
						teachClass.Tables[0].PrimaryKey = primaryKey;
						if (teachClass.Tables[0].Rows.Contains(this.ClassId))
						{
							this.gvTestScore.Columns[this.gvTestScore.Columns.Count - 1].Visible = true;
							this.btnSave.Visible = true;
						}
					}
				}
				if (dataSet.Tables.Count > 0)
				{
					int num = 1;
					foreach (object obj3 in dataSet.Tables[0].Columns)
					{
						DataColumn dataColumn3 = (DataColumn)obj3;
						if (dataColumn3.ColumnName != "Evaluate" && dataColumn3.ColumnName != "UserID")
						{
							BoundField boundField3 = new BoundField();
							boundField3.DataField = dataColumn3.ColumnName;
							boundField3.HeaderText = dataColumn3.ColumnName;
							this.gvTestScore.Columns.Insert(num, boundField3);
							num++;
						}
					}
					this.gvTestScore.DataSource = dataSet;
					this.gvTestScore.DataBind();
				}
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0010C43C File Offset: 0x0010A63C
		protected void btnSave_Click(object sender, EventArgs e)
		{
			DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(this.hidEvaluate.Value);
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				new JC_TestScores().Update("Evaluate='" + dataTable.Rows[i]["Evaluate"].ToString().Trim() + "'", string.Concat(new string[]
				{
					"TestID='",
					this.TestId,
					"'and UserID='",
					dataTable.Rows[i]["UserID"].ToString(),
					"'"
				}));
			}
			MessageBox.ShowAndRedirect(this, "保存成功！", "JC_Tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x04001A2C RID: 6700
		private string TestId;

		// Token: 0x04001A2D RID: 6701
		private string ClassId;

		// Token: 0x04001A2E RID: 6702
		protected HtmlForm form1;

		// Token: 0x04001A2F RID: 6703
		protected GridView gvTestScore;

		// Token: 0x04001A30 RID: 6704
		protected HiddenField hidEvaluate;

		// Token: 0x04001A31 RID: 6705
		protected Button btnSave;
	}
}
