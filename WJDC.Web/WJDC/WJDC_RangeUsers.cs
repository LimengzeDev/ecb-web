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
using YunEdu.Model;

namespace WJDC.Web.WJDC
{
	// Token: 0x02000006 RID: 6
	public class WJDC_RangeUsers : AdminCommonJC
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00003330 File Offset: 0x00001530
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"].Trim()))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				this.BindSchool();
				this.BindRoel();
				this.BindInfo();
				this.pnlSchool.Visible = (this.pnlInfo.Visible = (this.pnlStudent.Visible = (this.pnlTeacher.Visible = false)));
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000033E0 File Offset: 0x000015E0
		private void BindInfo()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = YunEdu.Common.GetRecordByPageOrder.GetCount(" WJDC_RangeUsers ", this.GetWhere(), null);
			this.gvInfo.DataSource = YunEdu.Common.GetRecordByPageOrder.GetList(" WJDC_RangeUsers", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere(), "ID", null);
			this.gvInfo.DataBind();
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000345C File Offset: 0x0000165C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (this.ID != Guid.Empty)
			{
				stringBuilder.AppendLine(" and SuerveryId='" + this.ID + "' ");
				if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.AppendFormat(" and charindex('{0}',StudentName)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.AppendFormat(" and charindex('{0}',TName)>0 ", YunEdu.Common.DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("WJDC_RangeUsers inner join JC_StudentInfos on WJDC_RangeUsers.UserId=JC_StudentInfos.ID", "WJDC_RangeUsers.Id", string.Concat(new object[]
					{
						"SuerveryId='",
						this.ID,
						"'",
						stringBuilder2.ToString()
					}), null).Tables[0];
					DataTable dataTable2 = YunEdu.Common.GetRecordByPageOrder.GetModel(" WJDC_RangeUsers  inner join UserInfos on WJDC_RangeUsers.UserId=UserInfos.UserID", "WJDC_RangeUsers.Id", string.Concat(new object[]
					{
						"SuerveryId='",
						this.ID,
						"'",
						stringBuilder3.ToString()
					}), null).Tables[0];
					StringBuilder stringBuilder4 = new StringBuilder();
					if (dataTable2.Rows.Count > 0 || dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (string.IsNullOrEmpty(stringBuilder4.ToString()))
							{
								stringBuilder4.Append("'" + dataRow["Id"] + "'");
							}
							else
							{
								stringBuilder4.Append(",'" + dataRow["Id"] + "'");
							}
						}
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (string.IsNullOrEmpty(stringBuilder4.ToString()))
							{
								stringBuilder4.Append("'" + dataRow["Id"] + "'");
							}
							else
							{
								stringBuilder4.Append(",'" + dataRow["Id"] + "'");
							}
						}
						stringBuilder.AppendLine(" and WJDC_RangeUsers.Id in (" + stringBuilder4 + ") ");
					}
					else
					{
						stringBuilder.AppendLine(" and WJDC_RangeUsers.Id = '" + Guid.Empty + "' ");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000037C8 File Offset: 0x000019C8
		private void BindSchool()
		{
			string columnPath = base.modelAreaUser.ColumnPath;
			DataTable dataSource = YunEdu.Common.GetRecordByPageOrder.GetModel("BM_Areas", "*", "ColumnPath like '" + columnPath + "%' and IsSchool!=0 and IsDelete=0", null).Tables[0];
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.ddlSchool.DataSource = dataSource;
				this.ddlSchool.DataTextField = "AreaName";
				this.ddlSchool.DataValueField = "ColumnID";
				this.ddlSchool.DataBind();
				this.ddlSchool.Visible = false;
				this.lblSchool.Visible = false;
			}
			else
			{
				this.ddlSchool.DataSource = dataSource;
				this.ddlSchool.DataTextField = "AreaName";
				this.ddlSchool.DataValueField = "ColumnID";
				this.ddlSchool.DataBind();
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000038BC File Offset: 0x00001ABC
		private void BindRoel()
		{
			WJDC.Model.WJDC_Surveys model = this.bllSurveys.GetModel(this.ID);
			if (model != null)
			{
				string text = model.RoelObjects.ToString();
				string[] array = text.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] == "7")
					{
						ListItem item = new ListItem("学生", "7");
						this.ddlRoel.Items.Insert(i + 1, item);
					}
					else if (array[i] == "6")
					{
						ListItem item2 = new ListItem("教师", "6");
						this.ddlRoel.Items.Insert(i + 1, item2);
					}
					else if (array[i] == "4")
					{
						ListItem item3 = new ListItem("管理员", "4");
						this.ddlRoel.Items.Insert(i + 1, item3);
					}
				}
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000039F0 File Offset: 0x00001BF0
		private void BindSubject()
		{
			YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlSubject, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_Department", "*", "columnId = '" + this.ddlSchool.SelectedValue + "' order by orderId", null).Tables[0], "", "DeptName", "ID", "请选择", "");
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003A58 File Offset: 0x00001C58
		private void BindGrade()
		{
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_TermInfos", "*", "ID='" + base.ModelTermInfos(this.ddlSchool.SelectedValue).ID + "'", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlGrade, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_GradeInfos", "*", string.Concat(new object[]
				{
					"SchoolcolumnId = '",
					this.ddlSchool.SelectedValue,
					"' and SchoolYear='",
					dataTable.Rows[0]["SchoolYear"],
					"' order by orderId"
				}), null).Tables[0], "", "GradeName", "ID", "请选择", "");
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003B54 File Offset: 0x00001D54
		private void BindClass()
		{
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				YunEdu.Common.GetRecordByPageOrder.BindDropDownList(this.ddlClass, YunEdu.Common.GetRecordByPageOrder.GetModel("JC_ClassInfos", "*", "GradeId='" + this.ddlGrade.SelectedValue + "' order by OrderId", null).Tables[0], "", "ClassName", "ID", "请选择", "");
			}
			else
			{
				this.ddlClass.Items.Clear();
				this.ddlClass.Items.Insert(0, new ListItem("==班级==", ""));
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003C08 File Offset: 0x00001E08
		private void BindTeacher()
		{
			StringBuilder stringBuilder = new StringBuilder();
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_TeacherDept", "*", this.TeacherWhere(), null).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrEmpty(stringBuilder.ToString()))
				{
					stringBuilder.Append("'" + dataRow["TeacherNo"] + "'");
				}
				else
				{
					stringBuilder.Append(",'" + dataRow["TeacherNo"] + "'");
				}
			}
			if (string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				this.chkItem1.Items.Clear();
			}
			else
			{
				this.chkItem1.DataSource = YunEdu.Common.GetRecordByPageOrder.GetModel("UserInfos", "*", "UserNo in (" + stringBuilder.ToString() + ")", null).Tables[0];
				this.chkItem1.DataTextField = "TName";
				this.chkItem1.DataValueField = "UserID";
				this.chkItem1.DataBind();
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003D88 File Offset: 0x00001F88
		private string TeacherWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1");
			if (!string.IsNullOrEmpty(this.ddlSubject.SelectedValue))
			{
				stringBuilder.Append(" and DeptId ='" + this.ddlSubject.SelectedValue + "'");
			}
			else
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_Department", "*", "columnId = '" + this.ddlSchool.SelectedValue + "' order by orderId", null).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (string.IsNullOrEmpty(stringBuilder2.ToString()))
					{
						stringBuilder2.Append("'" + dataRow["ID"] + "'");
					}
					else
					{
						stringBuilder2.Append(",'" + dataRow["ID"] + "'");
					}
				}
				if (stringBuilder2.Length > 0)
				{
					stringBuilder.Append(" and DeptId in (" + stringBuilder2.ToString() + ")");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003F14 File Offset: 0x00002114
		private void BindStudent()
		{
			if (!string.IsNullOrEmpty(this.ddlClass.SelectedValue.Trim()))
			{
				this.chkItem1.DataSource = YunEdu.Common.GetRecordByPageOrder.GetModel("JC_StudentInfos", "*", "ClassID = '" + this.ddlClass.SelectedValue + "'", null).Tables[0];
				this.chkItem1.DataTextField = "StudentName";
				this.chkItem1.DataValueField = "ID";
				this.chkItem1.DataBind();
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00003FAC File Offset: 0x000021AC
		private void BindSchoolAdmin()
		{
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.chkItem1.DataSource = YunEdu.Common.GetRecordByPageOrder.GetModel("aspnet_Membership a  inner join aspnet_Users b on a.UserId=b.UserId", "a.UserId,b.UserName", string.Concat(new object[]
				{
					"ColumnPath+'|' like '",
					base.modelAreaUser.ColumnPath,
					"%'  and  a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth=4 and ColumnID='",
					base.modelAreaUser.ColumnID,
					"' )"
				}), null).Tables[0];
			}
			else
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(Convert.ToInt32(this.ddlSchool.SelectedValue));
				this.chkItem1.DataSource = YunEdu.Common.GetRecordByPageOrder.GetModel("aspnet_Membership a  inner join aspnet_Users b on a.UserId=b.UserId", "a.UserId,b.UserName", string.Concat(new string[]
				{
					"ColumnPath+'|' like '",
					model.ColumnPath,
					"%'  and  a.userid in (select userid from aspnet_UsersInRoles where  ColumnDepth=4 and ColumnID='",
					this.ddlSchool.SelectedValue,
					"' )"
				}), null).Tables[0];
			}
			this.chkItem1.DataTextField = "UserName";
			this.chkItem1.DataValueField = "UserId";
			this.chkItem1.DataBind();
			foreach (object obj in this.chkItem1.Items)
			{
				ListItem listItem = (ListItem)obj;
				listItem.Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(listItem.Value));
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004174 File Offset: 0x00002374
		protected void ddlSchool_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindRoel();
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004180 File Offset: 0x00002380
		protected void ddlRoel_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.chkItem1.Items.Clear();
			if (this.ddlRoel.SelectedValue != "==请选择角色==")
			{
				WJDC.Model.WJDC_Surveys model = this.bllSurveys.GetModel(this.ID);
				string text = model.RoelObjects.ToString();
				string[] array = text.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					this.btnSubimtGrade.Visible = (this.pnlTeacher.Visible = (this.pnlStudent.Visible = false));
					if (array[i] == this.ddlRoel.SelectedValue && this.ddlRoel.SelectedValue == "7")
					{
						this.BindGrade();
						this.pnlSchool.Visible = (this.pnlStudent.Visible = (this.btnSubimtGrade.Visible = true));
						break;
					}
					if (array[i] == this.ddlRoel.SelectedValue && this.ddlRoel.SelectedValue == "6")
					{
						this.BindSubject();
						this.BindTeacher();
						this.pnlSchool.Visible = (this.pnlTeacher.Visible = true);
						break;
					}
					if (array[i] == this.ddlRoel.SelectedValue && this.ddlRoel.SelectedValue == "4")
					{
						this.BindSchoolAdmin();
						this.Show();
						this.pnlInfo.Visible = true;
						break;
					}
				}
			}
			this.chkAll1.Checked = false;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x0000437F File Offset: 0x0000257F
		protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.chkItem1.Items.Clear();
			this.BindTeacher();
			this.Show();
			this.pnlInfo.Visible = true;
			this.chkAll1.Checked = false;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000043BB File Offset: 0x000025BB
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.chkItem1.Items.Clear();
			this.BindClass();
			this.chkAll1.Checked = false;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000043E3 File Offset: 0x000025E3
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.chkItem1.Items.Clear();
			this.BindStudent();
			this.Show();
			this.pnlInfo.Visible = true;
			this.chkAll1.Checked = false;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00004420 File Offset: 0x00002620
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.chkItem1.Items)
			{
				ListItem listItem = (ListItem)obj;
				DataTable dataTable = this.bll_RangeUsers.GetList(string.Concat(new object[]
				{
					"UserId='",
					listItem.Value,
					"' and SuerveryId='",
					this.ID,
					"'"
				})).Tables[0];
				if (listItem.Selected)
				{
					if (dataTable.Rows.Count == 0)
					{
						this.model_RangeUsers.SuerveryId = this.ID;
						this.model_RangeUsers.UserId = new Guid(listItem.Value.ToString());
						this.bll_RangeUsers.Add(this.model_RangeUsers);
					}
				}
				else if (dataTable.Rows.Count > 0)
				{
					this.bll_RangeUsers.Delete(new Guid(dataTable.Rows[0]["ID"].ToString()));
				}
			}
			this.pnlSchool.Visible = (this.pnlInfo.Visible = false);
			this.gvInfo.Visible = (this.PnlJSearch.Visible = (this.AspNetPager1.Visible = true));
			this.BindInfo();
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00004600 File Offset: 0x00002800
		private void Show()
		{
			DataTable dataTable = this.bll_RangeUsers.GetList("SuerveryId='" + this.ID + "'").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				foreach (object obj2 in this.chkItem1.Items)
				{
					ListItem listItem = (ListItem)obj2;
					if (listItem.Value == dataRow["UserId"].ToString())
					{
						listItem.Selected = true;
					}
				}
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00004728 File Offset: 0x00002928
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindInfo();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00004732 File Offset: 0x00002932
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindInfo();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000473C File Offset: 0x0000293C
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Label label = e.Row.FindControl("lblUserName") as Label;
				Label label2 = e.Row.FindControl("lblRoleDesciption") as Label;
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRowView["UserId"].ToString()));
				label.Text = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataRowView["UserId"].ToString()));
				YunEdu.Model.JC_StudentInfos model2 = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(dataRowView["UserId"].ToString()));
				if (model2 != null)
				{
					label2.Text = "";
					YunEdu.Model.JC_ClassInfos model3 = new YunEdu.BLL.JC_ClassInfos().GetModel(model2.ClassID);
					if (model3 != null)
					{
						label2.Text = model3.ClassName;
					}
					Label label3 = label2;
					label3.Text += "学生";
				}
				if (model != null)
				{
					if (WJDC.Common.GetRecordByPageOrder.GetCount("aspnet_Membership a inner join aspnet_Users b on a.UserId=b.UserId and a.ApplicationId=b.ApplicationId and a.UserId=b.UserId", string.Concat(new object[]
					{
						"ColumnPath+'|'like'",
						model.ColumnPath,
						"%'and a.userid in(select userid from aspnet_UsersInRoles where ColumnDepth=4 and ColumnID=",
						model.ColumnID,
						")and a.UserId='",
						model.UserId,
						"'"
					}), null) > 0)
					{
						label2.Text = "管理员";
					}
				}
				if (WJDC.Common.GetRecordByPageOrder.GetCount("UserInfos", "userid='" + dataRowView["UserId"] + "'", null) > 0)
				{
					if (!string.IsNullOrEmpty(label2.Text.Trim()))
					{
						Label label4 = label2;
						label4.Text += ",教师";
					}
					else
					{
						label2.Text = "教师";
					}
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00004968 File Offset: 0x00002B68
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			this.pnlSchool.Visible = (this.pnlInfo.Visible = true);
			this.gvInfo.Visible = (this.PnlJSearch.Visible = (this.AspNetPager1.Visible = false));
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000049C0 File Offset: 0x00002BC0
		protected void btnDel_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			WJDC.BLL.WJDC_Options wjdc_Options = new WJDC.BLL.WJDC_Options();
			WJDC.BLL.WJDC_ResponseUsers wjdc_ResponseUsers = new WJDC.BLL.WJDC_ResponseUsers();
			WJDC.BLL.WJDC_ResponseOptions wjdc_ResponseOptions = new WJDC.BLL.WJDC_ResponseOptions();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem2") as CheckBox;
				if (checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex]["UserID"].ToString());
					DataTable dataTable = wjdc_ResponseUsers.GetList(string.Concat(new object[]
					{
						"SuerveryId='",
						this.ID,
						"'AND UserId='",
						guid,
						"'"
					})).Tables[0];
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						DataTable dataTable2 = wjdc_ResponseOptions.GetList("ResponseUsersId='" + dataRow["Id"] + "'").Tables[0];
						foreach (object obj3 in dataTable2.Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							WJDC.Model.WJDC_Options model = wjdc_Options.GetModel(new Guid(dataRow2["OptionId"].ToString()));
							if (model != null)
							{
								model.SelectedNum--;
								wjdc_Options.Update(model);
							}
							wjdc_ResponseOptions.Delete(new Guid(dataRow2["Id"].ToString()));
						}
						wjdc_ResponseUsers.Delete(new Guid(dataRow["Id"].ToString()));
					}
					this.bll_RangeUsers.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.BindInfo();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00004CE8 File Offset: 0x00002EE8
		protected void btnSubimtGrade_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue))
			{
				DataSet list = new YunEdu.BLL.JC_StudentInfos().GetList("GradeID='" + this.ddlGrade.SelectedValue + "'");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (this.bll_RangeUsers.GetRecordCount(string.Concat(new object[]
					{
						"SuerveryId='",
						this.ID,
						"'AND UserId='",
						dataRow["id"],
						"'"
					})) == 0)
					{
						this.model_RangeUsers.SuerveryId = this.ID;
						this.model_RangeUsers.UserId = new Guid(dataRow["id"].ToString());
						this.bll_RangeUsers.Add(this.model_RangeUsers);
					}
				}
				this.pnlSchool.Visible = (this.pnlInfo.Visible = false);
				this.gvInfo.Visible = (this.PnlJSearch.Visible = (this.AspNetPager1.Visible = true));
				this.BindInfo();
			}
		}

		// Token: 0x0400000F RID: 15
		private new Guid ID = Guid.Empty;

		// Token: 0x04000010 RID: 16
		private WJDC.BLL.WJDC_Surveys bllSurveys = new WJDC.BLL.WJDC_Surveys();

		// Token: 0x04000011 RID: 17
		private WJDC.BLL.WJDC_RangeUsers bll_RangeUsers = new WJDC.BLL.WJDC_RangeUsers();

		// Token: 0x04000012 RID: 18
		private WJDC.Model.WJDC_RangeUsers model_RangeUsers = new WJDC.Model.WJDC_RangeUsers();

		// Token: 0x04000013 RID: 19
		protected HtmlForm form1;

		// Token: 0x04000014 RID: 20
		protected HtmlGenericControl container;

		// Token: 0x04000015 RID: 21
		protected Panel pnlSchool;

		// Token: 0x04000016 RID: 22
		protected Label lblSchool;

		// Token: 0x04000017 RID: 23
		protected DropDownList ddlSchool;

		// Token: 0x04000018 RID: 24
		protected Panel pnlRoel;

		// Token: 0x04000019 RID: 25
		protected DropDownList ddlRoel;

		// Token: 0x0400001A RID: 26
		protected Panel pnlTeacher;

		// Token: 0x0400001B RID: 27
		protected DropDownList ddlSubject;

		// Token: 0x0400001C RID: 28
		protected Panel pnlStudent;

		// Token: 0x0400001D RID: 29
		protected DropDownList ddlGrade;

		// Token: 0x0400001E RID: 30
		protected DropDownList ddlClass;

		// Token: 0x0400001F RID: 31
		protected CheckBox chkAll1;

		// Token: 0x04000020 RID: 32
		protected Panel pnlInfo;

		// Token: 0x04000021 RID: 33
		protected CheckBoxList chkItem1;

		// Token: 0x04000022 RID: 34
		protected Button btnSubimtGrade;

		// Token: 0x04000023 RID: 35
		protected Button btnSubmit;

		// Token: 0x04000024 RID: 36
		protected Panel PnlJSearch;

		// Token: 0x04000025 RID: 37
		protected TextBox txtKeywords;

		// Token: 0x04000026 RID: 38
		protected Button btnSearch;

		// Token: 0x04000027 RID: 39
		protected Button btnAdd;

		// Token: 0x04000028 RID: 40
		protected Button btnDel;

		// Token: 0x04000029 RID: 41
		protected GridView gvInfo;

		// Token: 0x0400002A RID: 42
		protected Panel pnlButtons;

		// Token: 0x0400002B RID: 43
		protected AspNetPager AspNetPager1;
	}
}
