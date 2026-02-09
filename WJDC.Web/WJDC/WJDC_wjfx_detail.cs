using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WJDC.BLL;
using WJDC.Common;
using WJDC.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000010 RID: 16
	public class WJDC_wjfx_detail : AdminCommonJC
	{
		// Token: 0x0600007D RID: 125 RVA: 0x0000C590 File Offset: 0x0000A790
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["SuerveryId"]))
			{
				Guid.TryParse(base.Request.QueryString["SuerveryId"], out this.SuerveryId);
			}
			if (!base.IsPostBack)
			{
				this.BindSchool();
				this.BindGrade();
				WJDC.Model.WJDC_Surveys model = this.bllSurveys.GetModel(this.SuerveryId);
				string text = model.RoelObjects.ToString();
				string[] array = text.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == "6" || array[i] == "4")
					{
						this.lblTeacher.Visible = true;
						this.gvTeacher.Visible = true;
						this.BindgvTeacher();
					}
					else if (array[i] == "7")
					{
						this.pnlPrivate.Visible = true;
						this.pnlSearch.Visible = true;
					}
				}
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000C6D4 File Offset: 0x0000A8D4
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = WJDC.Common.GetRecordByPageOrder.GetCount("JC_ClassInfos", this.GetWhere(), null);
			this.gvInfo.DataSource = WJDC.Common.GetRecordByPageOrder.GetList("JC_ClassInfos", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "OrderId", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000C750 File Offset: 0x0000A950
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()) && this.ddlGrade.SelectedValue != Guid.Empty.ToString())
			{
				stringBuilder.AppendLine(" and GradeId='" + this.ddlGrade.SelectedValue + "' ");
				DataTable dataTable = this.bll_Wjdc_RangeUsers.GetList("SuerveryId='" + this.SuerveryId + "' ").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					DataTable dataTable2 = WJDC.Common.GetRecordByPageOrder.GetModel("WJDC_ResponseUsers inner join JC_StudentInfos on WJDC_ResponseUsers.UserId=JC_StudentInfos.ID inner join JC_ClassInfos on JC_StudentInfos.ClassID=JC_ClassInfos.ID", "ClassID,ClassName", string.Concat(new object[]
					{
						"JC_StudentInfos.GradeID='",
						this.ddlGrade.SelectedValue,
						"' AND SuerveryId='",
						this.SuerveryId,
						"' group by ClassID,ClassName"
					}), null).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						StringBuilder stringBuilder2 = new StringBuilder();
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (string.IsNullOrEmpty(stringBuilder2.ToString()))
							{
								stringBuilder2.Append("'" + dataRow["ClassID"] + "'");
							}
							else
							{
								stringBuilder2.Append(",'" + dataRow["ClassID"] + "'");
							}
						}
						stringBuilder.AppendLine(" and ID in (" + stringBuilder2 + ") ");
					}
					else
					{
						stringBuilder.AppendLine(" and ID = '" + Guid.Empty + "' ");
					}
				}
			}
			else if (this.ddlGrade.SelectedValue == "")
			{
				stringBuilder.AppendLine(" and ID = '" + Guid.Empty + "' ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000C9F0 File Offset: 0x0000ABF0
		private void BindgvTeacher()
		{
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvTeacher.DataSource = new BM_Areas().GetList("ColumnID='" + base.modelAreaUser.ColumnID + "'");
				this.gvTeacher.DataBind();
			}
			else
			{
				this.gvTeacher.DataSource = new BM_Areas().GetList("ColumnID='" + this.ddlSchool.SelectedValue + "'");
				this.gvTeacher.DataBind();
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000CA98 File Offset: 0x0000AC98
		private void BindSchool()
		{
			WJDC.Common.GetRecordByPageOrder.BindDropDownList(this.ddlSchool, YunEdu.Common.GetRecordByPageOrder.GetModel("WJDC_RangeUnits inner join BM_Areas on WJDC_RangeUnits.RangeColumnId=BM_Areas.ColumnID", "ColumnID ,AreaName", "SuerveryId='" + this.SuerveryId + "'", null).Tables[0], "", "AreaName", "ColumnID", "请选择", "");
			if (base.modelAreaUser.ColumnDepth > 3 && this.ddlSchool.Items.Count == 1)
			{
				this.ddlSchool.Visible = false;
				this.lblSchool.Visible = false;
				this.ddlSchool.Items.Insert(0, new ListItem("", base.modelAreaUser.ColumnID.ToString()));
				this.ddlSchool.SelectedValue = base.modelAreaUser.ColumnID.ToString();
			}
			else if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.ddlSchool.Visible = false;
				this.lblSchool.Visible = false;
				this.ddlSchool.Items.RemoveAt(0);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		private void BindGrade()
		{
			WJDC.Model.WJDC_Surveys model = new WJDC.BLL.WJDC_Surveys().GetModel(this.SuerveryId);
			if (model != null && !string.IsNullOrEmpty(this.ddlSchool.SelectedValue))
			{
				WJDC.Common.GetRecordByPageOrder.BindDropDownList(this.ddlGrade, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_GradeInfos", "ID,GradeName", string.Concat(new object[]
				{
					"ID IN(SELECT GradeId FROM dbo.JC_StudentInfos WHERE JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_ResponseUsers WHERE PostTime is not null and SuerveryId='",
					model.Id,
					"'and ColumnId=",
					this.ddlSchool.SelectedValue,
					")OR JC_StudentInfos.ID IN(SELECT UserId FROM WJDC_RangeUsers WHERE SuerveryId='",
					model.Id,
					"')) order by OrderId"
				}), null).Tables[0], "", "GradeName", "ID", "请选择", "");
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000CCB4 File Offset: 0x0000AEB4
		public int InvolvedCount(Guid ClassID)
		{
			DataTable dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("WJDC_ResponseUsers inner join JC_StudentInfos on WJDC_ResponseUsers.UserId=JC_StudentInfos.ID", "StudentName", string.Concat(new object[]
			{
				"ClassId='",
				ClassID,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			return dataTable.Rows.Count;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		public StringBuilder Involved(Guid ClassID)
		{
			DataTable dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("WJDC_ResponseUsers inner join JC_StudentInfos on WJDC_ResponseUsers.UserId=JC_StudentInfos.ID", "StudentName", string.Concat(new object[]
			{
				"ClassId='",
				ClassID,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(dataRow["studentName"]);
				}
				else
				{
					stringBuilder.Append("、" + dataRow["studentName"]);
				}
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.AppendLine("暂无人填写!");
			}
			return stringBuilder;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000CE6C File Offset: 0x0000B06C
		public int NotInvolvedCount(Guid ClassID)
		{
			int recordCount;
			if (new WJDC.BLL.WJDC_RangeUnits().GetRecordCount("SuerveryId='" + this.SuerveryId + "'") > 0)
			{
				recordCount = new JC_StudentInfos().GetRecordCount(string.Concat(new object[]
				{
					"id NOT IN(SELECT WJDC_ResponseOptions.UserId FROM dbo.WJDC_ResponseOptions INNER JOIN dbo.WJDC_RangeUnits ON dbo.WJDC_ResponseOptions.ColumnId=dbo.WJDC_RangeUnits.RangeColumnId AND dbo.WJDC_RangeUnits.SuerveryId=dbo.WJDC_ResponseOptions.SuerveryId WHERE WJDC_RangeUnits.SuerveryId='",
					this.SuerveryId,
					"')AND ClassID='",
					ClassID,
					"'"
				}));
			}
			else
			{
				recordCount = new JC_StudentInfos().GetRecordCount(string.Concat(new object[]
				{
					"ID NOT IN(SELECT userID FROM dbo.WJDC_ResponseOptions WHERE SuerveryId='",
					this.SuerveryId,
					"')AND ID IN(SELECT userId FROM dbo.WJDC_RangeUsers WHERE SuerveryId='",
					this.SuerveryId,
					"')AND ClassID='",
					ClassID,
					"'"
				}));
			}
			return recordCount;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x0000CF5C File Offset: 0x0000B15C
		public StringBuilder NotInvolved(Guid ClassID)
		{
			DataTable dataTable = new DataTable();
			if (new WJDC.BLL.WJDC_RangeUnits().GetRecordCount("SuerveryId='" + this.SuerveryId + "'") > 0)
			{
				dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("JC_StudentInfos", "StudentName", string.Concat(new object[]
				{
					"id NOT IN(SELECT WJDC_ResponseOptions.UserId FROM dbo.WJDC_ResponseOptions INNER JOIN dbo.WJDC_RangeUnits ON dbo.WJDC_ResponseOptions.ColumnId=dbo.WJDC_RangeUnits.RangeColumnId AND dbo.WJDC_RangeUnits.SuerveryId=dbo.WJDC_ResponseOptions.SuerveryId WHERE WJDC_RangeUnits.SuerveryId='",
					this.SuerveryId,
					"')AND ClassID='",
					ClassID,
					"'"
				}), null).Tables[0];
			}
			else
			{
				dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("JC_StudentInfos", "StudentName", string.Concat(new object[]
				{
					"ID NOT IN(SELECT userID FROM dbo.WJDC_ResponseOptions WHERE SuerveryId='",
					this.SuerveryId,
					"')AND ID IN(SELECT userId FROM dbo.WJDC_RangeUsers WHERE SuerveryId='",
					this.SuerveryId,
					"')AND ClassID='",
					ClassID,
					"'"
				}), null).Tables[0];
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(dataRow["studentName"]);
				}
				else
				{
					stringBuilder.Append("、" + dataRow["studentName"]);
				}
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.AppendLine("已全部填写!");
			}
			return stringBuilder;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000D150 File Offset: 0x0000B350
		public int InvolvedTeacherCount()
		{
			DataTable dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("UserInfos inner join WJDC_ResponseUsers on UserInfos.UserID=WJDC_ResponseUsers.UserId", "*", string.Concat(new object[]
			{
				"UserInfos.ColumnID='",
				this.ddlSchool.SelectedValue,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			DataTable dataTable2 = WJDC.Common.GetRecordByPageOrder.GetModel("BM_Areas inner join WJDC_ResponseUsers on BM_Areas.UserID=WJDC_ResponseUsers.UserId", "*", string.Concat(new object[]
			{
				"BM_Areas.ColumnID='",
				this.ddlSchool.SelectedValue,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			return dataTable.Rows.Count + dataTable2.Rows.Count;
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000D234 File Offset: 0x0000B434
		public StringBuilder InvolvedTeacher()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("UserInfos inner join WJDC_ResponseUsers on UserInfos.UserID=WJDC_ResponseUsers.UserId", "*", string.Concat(new object[]
			{
				"UserInfos.ColumnID='",
				this.ddlSchool.SelectedValue,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			DataTable dataTable2 = WJDC.Common.GetRecordByPageOrder.GetModel("BM_Areas inner join WJDC_ResponseUsers on BM_Areas.UserID=WJDC_ResponseUsers.UserId", "*", string.Concat(new object[]
			{
				"BM_Areas.ColumnID='",
				this.ddlSchool.SelectedValue,
				"'   AND SuerveryId='",
				this.SuerveryId,
				"'"
			}), null).Tables[0];
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string cname = new aspnet_Users().GetCName(new Guid(dataRow["UserId"].ToString()));
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(cname);
				}
				else
				{
					stringBuilder.Append("、" + cname);
				}
			}
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj2;
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(dataRow["TName"]);
				}
				else
				{
					stringBuilder.Append("、" + dataRow["TName"]);
				}
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.AppendLine("暂无人填写!");
			}
			return stringBuilder;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000D48C File Offset: 0x0000B68C
		public int NotInvolvedTeacherCount()
		{
			int result = 0;
			if (!string.IsNullOrEmpty(this.ddlSchool.SelectedValue))
			{
				if (new WJDC.BLL.WJDC_RangeUnits().GetRecordCount("SuerveryId='" + this.SuerveryId + "'") > 0)
				{
					result = new UserInfos().GetCountByStr(string.Concat(new object[]
					{
						"UserID NOT IN(SELECT WJDC_ResponseOptions.UserId FROM dbo.WJDC_ResponseOptions INNER JOIN dbo.WJDC_RangeUnits ON dbo.WJDC_ResponseOptions.ColumnId=dbo.WJDC_RangeUnits.RangeColumnId AND dbo.WJDC_RangeUnits.SuerveryId=dbo.WJDC_ResponseOptions.SuerveryId WHERE WJDC_RangeUnits.SuerveryId='",
						this.SuerveryId,
						"')AND ColumnId=",
						this.ddlSchool.SelectedValue
					}));
				}
				else
				{
					result = new UserInfos().GetCountByStr(string.Concat(new object[]
					{
						"UserID NOT IN(SELECT userID FROM dbo.WJDC_ResponseOptions WHERE SuerveryId='",
						this.SuerveryId,
						"')AND UserID IN(SELECT userId FROM dbo.WJDC_RangeUsers WHERE SuerveryId='",
						this.SuerveryId,
						"')AND ColumnId=",
						this.ddlSchool.SelectedValue
					}));
				}
			}
			return result;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0000D58C File Offset: 0x0000B78C
		public StringBuilder NotInvolvedTeacher()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = new DataTable();
			if (!string.IsNullOrEmpty(this.ddlSchool.SelectedValue))
			{
				if (new WJDC.BLL.WJDC_RangeUnits().GetRecordCount("SuerveryId='" + this.SuerveryId + "'") > 0)
				{
					dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("UserInfos", "TName", string.Concat(new object[]
					{
						"UserID NOT IN(SELECT WJDC_ResponseOptions.UserId FROM dbo.WJDC_ResponseOptions INNER JOIN dbo.WJDC_RangeUnits ON dbo.WJDC_ResponseOptions.ColumnId=dbo.WJDC_RangeUnits.RangeColumnId AND dbo.WJDC_RangeUnits.SuerveryId=dbo.WJDC_ResponseOptions.SuerveryId WHERE WJDC_RangeUnits.SuerveryId='",
						this.SuerveryId,
						"')AND ColumnId=",
						this.ddlSchool.SelectedValue
					}), null).Tables[0];
				}
				else
				{
					dataTable = WJDC.Common.GetRecordByPageOrder.GetModel("UserInfos", "TName", string.Concat(new object[]
					{
						"UserID NOT IN(SELECT userID FROM dbo.WJDC_ResponseOptions WHERE SuerveryId='",
						this.SuerveryId,
						"')AND UserID IN(SELECT userId FROM dbo.WJDC_RangeUsers WHERE SuerveryId='",
						this.SuerveryId,
						"')AND ColumnId=",
						this.ddlSchool.SelectedValue
					}), null).Tables[0];
				}
			}
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append(dataRow["TName"]);
				}
				else
				{
					stringBuilder.Append("、" + dataRow["TName"]);
				}
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				stringBuilder.AppendLine("已全部填写!");
			}
			return stringBuilder;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000D790 File Offset: 0x0000B990
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000D79C File Offset: 0x0000B99C
		protected void ddlSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			WJDC.Model.WJDC_Surveys model = this.bllSurveys.GetModel(this.SuerveryId);
			string text = model.RoelObjects.ToString();
			string[] array = text.Split(new char[]
			{
				','
			});
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == "6" || array[i] == "4")
				{
					this.lblTeacher.Visible = true;
					this.gvTeacher.Visible = true;
					this.BindgvTeacher();
				}
			}
			this.BindGrade();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000D84A File Offset: 0x0000BA4A
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x040000BD RID: 189
		private WJDC.Model.WJDC_Surveys modelSurveys = new WJDC.Model.WJDC_Surveys();

		// Token: 0x040000BE RID: 190
		private WJDC.BLL.WJDC_Surveys bllSurveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x040000BF RID: 191
		private WJDC.BLL.WJDC_RangeUsers bll_Wjdc_RangeUsers = new WJDC.BLL.WJDC_RangeUsers();

		// Token: 0x040000C0 RID: 192
		private Guid SuerveryId = Guid.Empty;

		// Token: 0x040000C1 RID: 193
		protected HtmlForm form1;

		// Token: 0x040000C2 RID: 194
		protected Panel pnlSearch;

		// Token: 0x040000C3 RID: 195
		protected Label lblSchool;

		// Token: 0x040000C4 RID: 196
		protected DropDownList ddlSchool;

		// Token: 0x040000C5 RID: 197
		protected DropDownList ddlGrade;

		// Token: 0x040000C6 RID: 198
		protected Panel pnlPrivate;

		// Token: 0x040000C7 RID: 199
		protected Label lblStudent;

		// Token: 0x040000C8 RID: 200
		protected GridView gvInfo;

		// Token: 0x040000C9 RID: 201
		protected Panel pnlButtons;

		// Token: 0x040000CA RID: 202
		protected AspNetPager AspNetPager1;

		// Token: 0x040000CB RID: 203
		protected Label lblTeacher;

		// Token: 0x040000CC RID: 204
		protected GridView gvTeacher;
	}
}
