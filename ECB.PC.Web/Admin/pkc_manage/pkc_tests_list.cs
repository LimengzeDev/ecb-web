using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000BE RID: 190
	public class pkc_tests_list : AdminCommonJC
	{
		// Token: 0x06000552 RID: 1362 RVA: 0x00081B80 File Offset: 0x0007FD80
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			bool flag = !base.IsPostBack;
			if (flag)
			{
				bool flag2 = base.modelAreaUser.ColumnDepth > 3;
				if (flag2)
				{
					DataTable dt = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(base.modelAreaUser.ColumnID.ToString(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear).Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", "");
				}
				this.BindData();
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00081C30 File Offset: 0x0007FE30
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag = !base.IsPostBack;
			if (flag)
			{
				text = base.modelAreaUser.ColumnID.ToString();
				text2 = base.modelAreaUser.ColumnPath;
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
				if (flag2)
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidChildSchool.Value));
				}
				else
				{
					bool flag3 = !string.IsNullOrEmpty(this.hidSchoolId.Value);
					if (flag3)
					{
						this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					}
				}
				bool flag4 = this.modelArea != null && this.modelArea.ColumnID != 0;
				if (flag4)
				{
					text = this.modelArea.ColumnID.ToString();
					text2 = this.modelArea.ColumnPath;
				}
			}
			stringBuilder.Append(string.Concat(new string[]
			{
				"(ColumnId=",
				text,
				" or ColumnPath like '",
				text2,
				"|%')"
			}));
			bool flag5 = !string.IsNullOrEmpty(this.hidGradeId.Value);
			if (flag5)
			{
				bool flag6 = stringBuilder.Length > 0;
				if (flag6)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + this.hidGradeId.Value + "'");
			}
			bool flag7 = !string.IsNullOrEmpty(this.hidClassId.Value);
			if (flag7)
			{
				bool flag8 = stringBuilder.Length > 0;
				if (flag8)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassId='" + this.hidClassId.Value + "'");
			}
			bool flag9 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
			if (flag9)
			{
				this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
			}
			bool flag10 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
			if (flag10)
			{
				bool flag11 = stringBuilder.Length > 0;
				if (flag11)
				{
					stringBuilder.Append(" and ");
				}
				string text3 = StringPlus.Filter(this.inputName.Text, "html");
				string selectedValue = this.dropType.SelectedValue;
				string a = selectedValue;
				if (a == "1")
				{
					stringBuilder.Append("TestTitle like '%" + this.inputName.Text + "%'");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00081F40 File Offset: 0x00080140
		private void BindData()
		{
			DataTable dataTable = new DataTable();
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_Tests", where, null);
			dataTable.Columns.Add("TestId");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("TestObject");
			dataTable.Columns.Add("TestStartDate");
			dataTable.Columns.Add("TestEndDate");
			dataTable.Columns.Add("TestInstruction");
			dataTable.Columns.Add("TestAddDate");
			dataTable.Columns.Add("IsEnabled");
			dataTable.Columns.Add("PropertyName");
			dataTable.Columns.Add("InvigilatorNum");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_Tests", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, " TestAddDate desc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["TestId"] = dataRow["TestId"].ToString();
				bool flag = !string.IsNullOrEmpty(dataRow["PropertyCode"].ToString());
				if (flag)
				{
					dataRow2["PropertyName"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=48 and DictValue=" + dataRow["PropertyCode"].ToString());
				}
				else
				{
					dataRow2["PropertyName"] = "";
				}
				this.modeltests = this.blltests.GetModel(new Guid(dataRow["TestId"].ToString()));
				dataRow2["TestTitle"] = this.modeltests.TestTitle;
				dataRow2["TestStartDate"] = this.modeltests.TestStartDate;
				dataRow2["TestEndDate"] = this.modeltests.TestEndDate;
				dataRow2["TestInstruction"] = this.modeltests.TestInstruction;
				dataRow2["InvigilatorNum"] = this.modeltests.InvigilatorNum.ToString() + "名";
				dataRow2["TestAddDate"] = this.modeltests.TestAddDate;
				dataRow2["IsEnabled"] = this.modeltests.IsEnabled;
				this.modelArea = this.bllArea.GetModel(int.Parse(dataRow["ColumnId"].ToString()));
				dataRow2["TestObject"] = this.modelArea.AreaName;
				bool flag2 = !dataRow["TermId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag2)
				{
					this.modelJC_TermInfos = this.bllJC_TermInfos.GetModel(new Guid(dataRow["TermId"].ToString()));
					bool flag3 = this.modelJC_TermInfos != null;
					if (flag3)
					{
						DataRow dataRow3 = dataRow2;
						DataRow dataRow4 = dataRow3;
						string columnName = "TestObject";
						object obj2 = dataRow3["TestObject"];
						dataRow4[columnName] = ((obj2 != null) ? obj2.ToString() : null) + this.modelJC_TermInfos.TermName;
					}
				}
				bool flag4 = !dataRow["GradeId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag4)
				{
					this.modelJC_GradeInfos = this.bllJC_GradeInfos.GetModel(new Guid(dataRow["GradeId"].ToString()));
					bool flag5 = this.modelJC_GradeInfos != null;
					if (flag5)
					{
						DataRow dataRow3 = dataRow2;
						DataRow dataRow5 = dataRow3;
						string columnName2 = "TestObject";
						object obj3 = dataRow3["TestObject"];
						dataRow5[columnName2] = ((obj3 != null) ? obj3.ToString() : null) + this.modelJC_GradeInfos.GradeName;
					}
				}
				bool flag6 = !dataRow["ClassId"].ToString().Equals("00000000-0000-0000-0000-000000000000");
				if (flag6)
				{
					this.modelJC_ClassInfos = this.bllJC_ClassInfos.GetModel(new Guid(dataRow["ClassId"].ToString()));
					bool flag7 = this.modelJC_ClassInfos != null;
					if (flag7)
					{
						DataRow dataRow3 = dataRow2;
						DataRow dataRow6 = dataRow3;
						string columnName3 = "TestObject";
						object obj4 = dataRow3["TestObject"];
						dataRow6[columnName3] = ((obj4 != null) ? obj4.ToString() : null) + this.modelJC_ClassInfos.ClassName;
					}
				}
				dataTable.Rows.Add(dataRow2);
			}
			this.gvTestList.DataSource = dataTable;
			this.gvTestList.DataBind();
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00082464 File Offset: 0x00080664
		private void BindGradeInfos(string schoolid, string selectedValue = "")
		{
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(1.ToString());
			if (flag)
			{
				dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachGrade(int.Parse(schoolid), base.UserName);
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.GradeID.ToString();
							dataSet = jc_GradeInfos.GetList("ID='" + modelByUserName.GradeID.ToString() + "'");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(base.UserId));
							bool flag6 = model != null;
							if (flag6)
							{
								selectedValue = model.GradeID.ToString();
								dataSet = jc_GradeInfos.GetList("ID='" + model.GradeID.ToString() + "'");
							}
						}
						else
						{
							dataSet = new YunEdu.BLL.JC_GradeInfos().GetGradeBySchoolYear(schoolid, base.ModelTermInfos(schoolid).SchoolYear);
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dataSet.Tables[0], "", "GradeName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.ddlGrade.SelectedValue = selectedValue;
					this.hidGradeId.Value = selectedValue;
					this.BindClassInfos(new Guid(selectedValue), this.hidClassId.Value);
				}
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00082700 File Offset: 0x00080900
		private void BindClassInfos(Guid gradeId, string selectedValue = "")
		{
			YunEdu.BLL.JC_ClassInfos jc_ClassInfos = new YunEdu.BLL.JC_ClassInfos();
			DataSet dataSet = new DataSet();
			bool flag = base.RoleLevel.Contains(1.ToString()) || base.RoleLevel.Contains(2.ToString()) || base.RoleLevel.Contains(3.ToString()) || base.RoleLevel.Contains(4.ToString());
			if (flag)
			{
				dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
			}
			else
			{
				bool flag2 = base.RoleLevel.Contains(6.ToString());
				if (flag2)
				{
					dataSet = new YunEdu.BLL.JC_Subjects().GetTeachClass(base.modelAreaUser.ColumnID, base.UserName, gradeId.ToString());
				}
				else
				{
					bool flag3 = base.RoleLevel.Contains(8.ToString());
					if (flag3)
					{
						string text = base.UserName;
						text = text.Substring(0, text.Length - 1);
						YunEdu.Model.JC_StudentInfos modelByUserName = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(text);
						bool flag4 = modelByUserName != null;
						if (flag4)
						{
							selectedValue = modelByUserName.ClassID.ToString();
							dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName.ClassID.ToString() + "'", "*", "OrderId");
						}
					}
					else
					{
						bool flag5 = base.RoleLevel.Contains(7.ToString());
						if (flag5)
						{
							YunEdu.Model.JC_StudentInfos modelByUserName2 = new YunEdu.BLL.JC_StudentInfos().GetModelByUserName(base.UserName);
							bool flag6 = modelByUserName2 != null;
							if (flag6)
							{
								selectedValue = modelByUserName2.ClassID.ToString();
								dataSet = jc_ClassInfos.GetList("ID='" + modelByUserName2.ClassID.ToString() + "'", "*", "OrderId");
							}
						}
						else
						{
							dataSet = jc_ClassInfos.GetList(0, string.Format("GradeId='{0}'", gradeId.ToString()), "OrderId");
						}
					}
				}
			}
			bool flag7 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag7)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, dataSet.Tables[0], "", "ClassName", "ID", "请选择", "");
				bool flag8 = !string.IsNullOrEmpty(selectedValue);
				if (flag8)
				{
					this.hidClassId.Value = selectedValue;
					this.ddlClass.SelectedValue = selectedValue;
				}
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000829C0 File Offset: 0x00080BC0
		private void GetArea()
		{
			bool flag = !base.IsPostBack;
			string columnPath;
			if (flag)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				bool flag2 = string.IsNullOrEmpty(this.hidSchoolId.Value);
				if (flag2)
				{
					columnPath = base.modelAreaUser.ColumnPath;
					this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
				}
				else
				{
					this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
					bool flag3 = this.modelArea == null;
					if (flag3)
					{
						return;
					}
					columnPath = this.modelArea.ColumnPath;
				}
			}
			bool flag4 = string.IsNullOrEmpty(columnPath);
			if (!flag4)
			{
				string[] array = columnPath.Split(new char[]
				{
					'|'
				});
				this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, null, "", "GradeName", "ID", "请选择年级", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClass, null, "", "ClassName", "ID", "请选择班级", "");
				switch (array.Length)
				{
				case 1:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
					break;
				case 2:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
					break;
				case 3:
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
					break;
				case 4:
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					bool flag5 = !base.IsPostBack;
					if (flag5)
					{
						this.pnlSchool.Visible = false;
					}
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
					bool flag6 = this.ddlChildSchool.Items.Count > 1;
					if (flag6)
					{
						this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
						bool flag7 = !string.IsNullOrEmpty(this.hidChildSchool.Value);
						if (flag7)
						{
							this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
						}
					}
					this.BindGradeInfos(array[3], this.hidGradeId.Value);
					break;
				}
				case 5:
				{
					this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
					this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
					this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
					this.pnlSchool.Visible = false;
					this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					this.BindGradeInfos(array[4], this.hidGradeId.Value);
					bool flag8 = !base.IsPostBack;
					if (flag8)
					{
						this.pnlSchool.Visible = false;
					}
					break;
				}
				}
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00082F64 File Offset: 0x00081164
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTestList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						int count = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null);
						bool flag2 = count == 0;
						if (!flag2)
						{
							MessageBox.ResponseScript(this, "showMessage('false','请先进入“监考安排及数据导出”，删除本考试下的所有监考安排！',0)");
							return;
						}
						int count2 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null);
						bool flag3 = count2 == 0;
						if (!flag3)
						{
							MessageBox.ResponseScript(this, "showMessage('false','请先进入“教师管理”，删除本考试下的所有教师！',0)");
							return;
						}
						int count3 = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null);
						bool flag4 = count3 == 0;
						if (!flag4)
						{
							MessageBox.ResponseScript(this, "showMessage('false','请先进入“考场管理”，删除本考试下的所有考场！',0)");
							return;
						}
						int count4 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null);
						bool flag5 = count4 == 0;
						if (!flag5)
						{
							MessageBox.ResponseScript(this, "showMessage('false','请先进入“考生管理”，删除本考试下的所有考生！',0)");
							return;
						}
						int count5 = GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString() + "'", null);
						bool flag6 = count5 == 0;
						if (!flag6)
						{
							MessageBox.ResponseScript(this, "showMessage('false','请先进入“科目管理”，删除本考试下的所有科目！',0)");
							return;
						}
						num2++;
						bool flag7 = !this.blltests.Delete(new Guid(this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag7)
						{
							num++;
						}
						bool flag8 = num == 0;
						if (flag8)
						{
							this.bllmessage.Delete(CodeTable.MessageType.kao_shi, this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString());
						}
					}
				}
			}
			bool flag9 = num2 == 0;
			if (flag9)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择要删除的记录！',0)");
			}
			else
			{
				bool flag10 = num == 0;
				if (flag10)
				{
					MessageBox.ResponseScript(this, "showMessage('true','删除成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','删除失败！',0)");
				}
				this.BindData();
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x000832B4 File Offset: 0x000814B4
		protected void btnSyncTest_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTestList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num2++;
						this.modeltests = this.blltests.GetModel(new Guid(this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString()));
						Guid id = Guid.NewGuid();
						Guid classID = Guid.Empty;
						this.modelTests = new YunEdu.Model.JC_Tests();
						this.modelTests.PkcTestId = new Guid(this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString());
						this.modelTests.SchoolColumnId = this.modeltests.ColumnId;
						this.modelTests.SchoolColumnPath = this.modeltests.ColumnPath;
						this.modelTests.GradeID = this.modeltests.GradeId;
						bool flag2 = !string.IsNullOrEmpty(this.modeltests.TermId.ToString());
						if (flag2)
						{
							this.modelTests.TermID = this.modeltests.TermId;
						}
						this.modelTests.PropertyCode = this.modeltests.PropertyCode;
						this.modelTests.TestName = this.modeltests.TestTitle;
						this.modelTests.BeginDate = this.modeltests.TestStartDate;
						this.modelTests.EndDate = this.modeltests.TestEndDate;
						this.modelTests.Remark = this.modeltests.TestInstruction;
						this.modelTests.TestSubjectCode = this.modeltests.TestSubjectCode;
						this.modelTests.SchoolYear = base.ModelTermInfos(this.modeltests.ColumnId.ToString()).SchoolYear;
						int num3 = 0;
						this.modelTests.ID = id;
						bool flag3 = !string.IsNullOrEmpty(this.hidClassId.Value);
						if (flag3)
						{
							classID = new Guid(this.hidClassId.Value);
							this.modelTests.ClassID = classID;
							int recordCount = new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new string[]
							{
								"(TestName='",
								this.modelTests.TestName,
								"' AND ClassID='",
								this.modelTests.ClassID.ToString(),
								"') or (PkcTestId='",
								this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString(),
								"' and ClassID='",
								this.modelTests.ClassID.ToString(),
								"')"
							}));
							bool flag4 = recordCount == 0;
							if (flag4)
							{
								bool flag5 = !this.bllTest.Add(this.modelTests);
								if (flag5)
								{
									num3++;
								}
							}
						}
						else
						{
							DataSet list = this.bllJC_ClassInfos.GetList(string.Concat(new string[]
							{
								"SchoolId=",
								this.modelTests.SchoolColumnId.ToString(),
								" and GradeId='",
								this.modeltests.GradeId.ToString(),
								"'"
							}), "*", "OrderId");
							bool flag6 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
							if (!flag6)
							{
								MessageBox.ResponseScript(this, "showMessage('false','保存失败,当前年级没有班级！',0)");
								return;
							}
							foreach (object obj2 in list.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								classID = new Guid(dataRow["ID"].ToString());
								this.modelTests.ClassID = classID;
								int recordCount2 = new YunEdu.BLL.JC_Tests().GetRecordCount(string.Concat(new string[]
								{
									"(TestName='",
									this.modelTests.TestName,
									"' AND ClassID='",
									this.modelTests.ClassID.ToString(),
									"') or (PkcTestId='",
									this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString(),
									"' and ClassID='",
									this.modelTests.ClassID.ToString(),
									"')"
								}));
								bool flag7 = recordCount2 == 0;
								if (flag7)
								{
									bool flag8 = !this.bllTest.Add(this.modelTests);
									if (flag8)
									{
										num3++;
									}
								}
							}
						}
					}
				}
			}
			bool flag9 = num2 == 0;
			if (flag9)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择要同步的记录！',0)");
			}
			else
			{
				bool flag10 = num == 0;
				if (flag10)
				{
					MessageBox.ResponseScript(this, "showMessage('true','同步成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','同步失败！',0)");
				}
				this.BindData();
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x000838CC File Offset: 0x00081ACC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x000838CC File Offset: 0x00081ACC
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x000838D8 File Offset: 0x00081AD8
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"pkc_tests_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&ctlId=",
				this.btnAdd.ClientID,
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00083958 File Offset: 0x00081B58
		protected void btnIsSearch_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTestList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						num2++;
						string text = this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString();
						this.modeltests = this.blltests.GetModel(new Guid(text));
						bool flag2 = !this.modeltests.IsEnabled;
						if (flag2)
						{
							this.modeltests.IsEnabled = true;
							bool flag3 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + text + "' and TicketNumber is not null", null) != 0;
							if (flag3)
							{
								List<string> list = new List<string>();
								foreach (object obj2 in this.blltestusers.GetList("TestId='" + text + "'").Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									list.Add(dataRow["UserId"].ToString());
								}
								this.bllmessage.AddMessage(list, CodeTable.MessageType.kao_shi, text);
							}
						}
						bool flag4 = !this.blltests.Update(this.modeltests);
						if (flag4)
						{
							num++;
						}
					}
				}
			}
			bool flag5 = num2 == 0;
			if (flag5)
			{
				MessageBox.ResponseScript(this, "showMessage('false','请选择要开放查询的记录！',0)");
			}
			else
			{
				bool flag6 = num == 0;
				if (flag6)
				{
					MessageBox.ResponseScript(this, "showMessage('true','开放查询成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','开放查询失败！',0)");
				}
				this.BindData();
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00083BA8 File Offset: 0x00081DA8
		protected void btnPushTest_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTestList.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				bool flag = checkBox != null;
				if (flag)
				{
					bool @checked = checkBox.Checked;
					if (@checked)
					{
						string text = this.gvTestList.DataKeys[gridViewRow.RowIndex][0].ToString();
						this.modelmessage = this.bllmessage.GetModel(CodeTable.MessageType.kao_shi, text);
						bool flag2 = this.modelmessage == null;
						if (flag2)
						{
							List<string> list = new List<string>();
							bool flag3 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + text + "' and TicketNumber is not null", null) != 0;
							if (flag3)
							{
								foreach (object obj2 in this.blltestusers.GetList("TestId='" + text + "'").Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									list.Add(dataRow["UserId"].ToString());
								}
							}
							else
							{
								num++;
							}
							bool flag4 = num == 0;
							if (flag4)
							{
								bool flag5 = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + text + "' and TeacherId<>'00000000-0000-0000-0000-000000000000'", null) != 0;
								if (flag5)
								{
									foreach (object obj3 in this.blltestteachers.GetList("TestId='" + text + "' and JianKaoCount>0").Tables[0].Rows)
									{
										DataRow dataRow2 = (DataRow)obj3;
										list.Add(dataRow2["UserId"].ToString());
									}
								}
								this.bllmessage.AddMessage(list, CodeTable.MessageType.kao_shi, text);
								num2++;
							}
						}
						else
						{
							num2++;
						}
					}
				}
			}
			bool flag6 = num2 != 0;
			if (flag6)
			{
				MessageBox.Show(this, "消息推送成功！");
			}
			else
			{
				bool flag7 = num != 0;
				if (flag7)
				{
					MessageBox.Show(this, "排考场未完成，暂无消息可推送！");
				}
				else
				{
					MessageBox.Show(this, "推送失败！");
				}
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00083EA0 File Offset: 0x000820A0
		protected void btnImpotTest_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.fupScore.FileName.Length == 0;
				if (flag)
				{
					this.lblMessage.Text = "你没有选择导入的Excel文件！";
				}
				else
				{
					bool flag2 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
					if (flag2)
					{
						this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
					}
					else
					{
						UpLoad upLoad = new UpLoad();
						UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
						this.ImportData(excelData);
					}
				}
			}
			catch (Exception ex)
			{
				this.lblMessage.Text = "出现错误：" + ex.Message;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00083FA4 File Offset: 0x000821A4
		public void ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ECB.PC.BLL.JC_ClassInfos jc_ClassInfos = new ECB.PC.BLL.JC_ClassInfos();
			YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
			YunEdu.BLL.JC_GradeSubjectConfig jc_GradeSubjectConfig = new YunEdu.BLL.JC_GradeSubjectConfig();
			int num = 1;
			DataTable dataTable = jc_GradeInfos.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				bool flag = string.IsNullOrEmpty(dataRow["考试名称"].ToString()) || string.IsNullOrEmpty(dataRow["考试年级"].ToString()) || string.IsNullOrEmpty(dataRow["考试类型"].ToString()) || string.IsNullOrEmpty(dataRow["科目"].ToString()) || string.IsNullOrEmpty(dataRow["考试开始时间"].ToString()) || string.IsNullOrEmpty(dataRow["考试结束时间"].ToString());
				if (!flag)
				{
					DataRow[] array = dataTable.Select("GradeName='" + dataRow["考试年级"].ToString() + "'");
					bool flag2 = array.Length != 0;
					if (flag2)
					{
						DataTable dataTable2 = jc_GradeSubjectConfig.GetSubjectByGradeID(array[0]["ID"].ToString(), "DictValue,DictText,PropertyCode", true).Tables[0];
						DateTime dateTime;
						bool flag3 = !DateTime.TryParse(dataRow["考试开始时间"].ToString(), out dateTime);
						if (flag3)
						{
							stringBuilder.AppendLine(string.Concat(new string[]
							{
								"行号:",
								num.ToString(),
								"考试开始时间:[",
								dataRow["考试开始时间"].ToString(),
								"]不符合要求"
							}));
						}
						else
						{
							DateTime dateTime2;
							bool flag4 = !DateTime.TryParse(dataRow["考试开始时间"].ToString(), out dateTime2);
							if (flag4)
							{
								stringBuilder.AppendLine(string.Concat(new string[]
								{
									"行号:",
									num.ToString(),
									"考试开始时间:[",
									dataRow["考试开始时间"].ToString(),
									"]不符合要求"
								}));
							}
							else
							{
								string text = dataRow["考试类型"].ToString();
								string a = text;
								string text2;
								if (!(a == "文科"))
								{
									if (!(a == "理科"))
									{
										if (!(a == "全年级"))
										{
											stringBuilder.AppendLine("行号:" + num.ToString() + "考试类型:应选择[文科][理科][全年级]");
											continue;
										}
										text2 = "3";
									}
									else
									{
										text2 = "2";
									}
								}
								else
								{
									text2 = "1";
								}
								Dictionary<string, string> dictionary = new Dictionary<string, string>();
								ArrayList arrayList = new ArrayList();
								Guid guid = Guid.NewGuid();
								string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
								Guid id = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
								string text3 = "";
								string[] array2 = dataRow["科目"].ToString().Split(new char[]
								{
									'|'
								}, StringSplitOptions.RemoveEmptyEntries);
								int i = 0;
								while (i < array2.Length)
								{
									string text4 = array2[i];
									DataRow[] array3 = dataTable2.Select("DictText='" + text4.Trim() + "'");
									bool flag5 = array3.Length != 0;
									if (flag5)
									{
										bool flag6 = !dictionary.ContainsKey(text4.Trim());
										if (flag6)
										{
											dictionary.Add(array3[0]["DictValue"].ToString(), array3[0]["DictText"].ToString());
											arrayList.Add(string.Format("INSERT INTO [dbo].[PKC_Subjects]\r\n           ([ID],[SubjectName],[TestId],[SubjectCode],[PropertyCode],[CreateTime],[SchoolYear]) VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')", new object[]
											{
												Guid.NewGuid(),
												array3[0]["DictText"].ToString(),
												guid,
												array3[0]["DictValue"].ToString(),
												array3[0]["DictText"].ToString(),
												DateTime.Now,
												schoolYear
											}));
											text3 = text3 + array3[0]["DictValue"].ToString() + ",";
										}
										else
										{
											stringBuilder.AppendLine(string.Concat(new string[]
											{
												"行号:",
												num.ToString(),
												"科目:",
												text4,
												"不存在年级科目配置中"
											}));
										}
									}
									IL_4C2:
									i++;
									continue;
									goto IL_4C2;
								}
								arrayList.Add(string.Format("INSERT INTO [dbo].[PKC_Tests]([TestId],[TestTitle],[TestAddDate],[IsEnabled],[IsStart],[UserId],[TestStartDate],[TestEndDate],[TestInstruction],[IsOlnyIp],[IsShowFen],[IsJiShi],[IsCrack],[ColumnId],[ColumnPath],[GradeId],[TermId],[PropertyCode],[TestSubjectCode],[IsJoinEnrollment],[SchoolYear],[ClassId])VALUES ('{0}','{1}','{2}',1,0,'{3}','{4}','{5}','{6}',0,0,0,0,'{7}','{8}','{9}','{10}','{11}','{12}',0,'{13}','{14}')", new object[]
								{
									guid,
									dataRow["考试名称"],
									DateTime.Now,
									base.UserId,
									dateTime,
									dateTime2,
									dataRow["考试说明"],
									base.modelAreaUser.ColumnID,
									base.modelAreaUser.ColumnPath,
									array[0]["ID"],
									id,
									text2,
									text3,
									schoolYear,
									Guid.Empty
								}));
								DataSet list = jc_ClassInfos.GetList(string.Concat(new string[]
								{
									"SchoolId=",
									base.modelAreaUser.ColumnID.ToString(),
									" and GradeId='",
									array[0]["ID"].ToString(),
									"'"
								}));
								bool flag7 = list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0;
								if (flag7)
								{
									foreach (object obj2 in list.Tables[0].Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										arrayList.Add(string.Format("INSERT INTO [dbo].[JC_Tests]\r\n           ([ID],[SchoolColumnId],[SchoolColumnPath],[GradeID],[TermID],[PropertyCode],[TestName],[BeginDate],[EndDate],[Remark],[CreateDate],[TestSubjectCode],[PkcTestId],[SchoolYear],[ClassId])VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')", new object[]
										{
											Guid.NewGuid(),
											base.modelAreaUser.ColumnID,
											base.modelAreaUser.ColumnPath,
											array[0]["ID"],
											id,
											text2,
											dataRow["考试名称"],
											dateTime,
											dateTime2,
											dataRow["考试说明"],
											DateTime.Now,
											text3,
											guid,
											schoolYear,
											dataRow2["ID"]
										}));
									}
								}
								int num2 = DbHelperSQL.ExecuteSqlTran(arrayList, null);
								bool flag8 = num2 > 0;
								if (flag8)
								{
									stringBuilder.AppendLine("行号:" + num.ToString() + "考试添加成功！");
								}
							}
						}
					}
					else
					{
						stringBuilder.AppendLine(string.Concat(new string[]
						{
							"行号:",
							num.ToString(),
							"年级:[",
							dataRow["考试年级"].ToString(),
							"]不存在"
						}));
					}
				}
			}
			this.lblMessage.Text = stringBuilder.ToString();
			this.BindData();
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000847F8 File Offset: 0x000829F8
		protected void btnDownloadTest_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("考试模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/pkc_manage/userfiles/考试模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x04000AEA RID: 2794
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000AEB RID: 2795
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000AEC RID: 2796
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000AED RID: 2797
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000AEE RID: 2798
		private YunEdu.BLL.PKC_TestUsers blltestusers = new YunEdu.BLL.PKC_TestUsers();

		// Token: 0x04000AEF RID: 2799
		private YunEdu.Model.PKC_TestUsers modeltestusers = new YunEdu.Model.PKC_TestUsers();

		// Token: 0x04000AF0 RID: 2800
		private YunEdu.BLL.JC_TermInfos bllJC_TermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000AF1 RID: 2801
		private YunEdu.Model.JC_TermInfos modelJC_TermInfos = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000AF2 RID: 2802
		private YunEdu.BLL.JC_GradeInfos bllJC_GradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000AF3 RID: 2803
		private YunEdu.Model.JC_GradeInfos modelJC_GradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000AF4 RID: 2804
		private YunEdu.BLL.JC_ClassInfos bllJC_ClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04000AF5 RID: 2805
		private YunEdu.Model.JC_ClassInfos modelJC_ClassInfos = new YunEdu.Model.JC_ClassInfos();

		// Token: 0x04000AF6 RID: 2806
		private YunEdu.BLL.PKC_TestTeachers blltestteachers = new YunEdu.BLL.PKC_TestTeachers();

		// Token: 0x04000AF7 RID: 2807
		private YunEdu.Model.PKC_TestTeachers modeltestteachers = new YunEdu.Model.PKC_TestTeachers();

		// Token: 0x04000AF8 RID: 2808
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000AF9 RID: 2809
		private YunEdu.Model.JC_Tests modelTests = new YunEdu.Model.JC_Tests();

		// Token: 0x04000AFA RID: 2810
		private YunEdu.BLL.JC_Message bllmessage = new YunEdu.BLL.JC_Message();

		// Token: 0x04000AFB RID: 2811
		private YunEdu.Model.JC_Message modelmessage = new YunEdu.Model.JC_Message();

		// Token: 0x04000AFC RID: 2812
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000AFD RID: 2813
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000AFE RID: 2814
		protected HtmlForm form1;

		// Token: 0x04000AFF RID: 2815
		protected Panel pnlButtons;

		// Token: 0x04000B00 RID: 2816
		protected Button btnOpen;

		// Token: 0x04000B01 RID: 2817
		protected Button btnAdd;

		// Token: 0x04000B02 RID: 2818
		protected Panel pnlImpotTest;

		// Token: 0x04000B03 RID: 2819
		protected Button btnDownloadTest;

		// Token: 0x04000B04 RID: 2820
		protected FileUpload fupScore;

		// Token: 0x04000B05 RID: 2821
		protected Button btnImpotTest;

		// Token: 0x04000B06 RID: 2822
		protected Button btnSyncTest;

		// Token: 0x04000B07 RID: 2823
		protected Button btnPush;

		// Token: 0x04000B08 RID: 2824
		protected Button btnDel;

		// Token: 0x04000B09 RID: 2825
		protected Panel pnlSearch;

		// Token: 0x04000B0A RID: 2826
		protected Panel pnlArea;

		// Token: 0x04000B0B RID: 2827
		protected Panel pnlSchool;

		// Token: 0x04000B0C RID: 2828
		protected DropDownList S1;

		// Token: 0x04000B0D RID: 2829
		protected DropDownList S2;

		// Token: 0x04000B0E RID: 2830
		protected DropDownList S3;

		// Token: 0x04000B0F RID: 2831
		protected DropDownList ddlChildSchool;

		// Token: 0x04000B10 RID: 2832
		protected DropDownList ddlGrade;

		// Token: 0x04000B11 RID: 2833
		protected DropDownList ddlClass;

		// Token: 0x04000B12 RID: 2834
		protected DropDownList dorpShowSize;

		// Token: 0x04000B13 RID: 2835
		protected DropDownList dropType;

		// Token: 0x04000B14 RID: 2836
		protected TextBox inputName;

		// Token: 0x04000B15 RID: 2837
		protected Button btnSearch;

		// Token: 0x04000B16 RID: 2838
		protected GridView gvTestList;

		// Token: 0x04000B17 RID: 2839
		protected AspNetPager AspNetPager1;

		// Token: 0x04000B18 RID: 2840
		protected Label lblMessage;

		// Token: 0x04000B19 RID: 2841
		protected HiddenField hidSchoolId;

		// Token: 0x04000B1A RID: 2842
		protected HiddenField hidChildSchool;

		// Token: 0x04000B1B RID: 2843
		protected HiddenField hidGradeId;

		// Token: 0x04000B1C RID: 2844
		protected HiddenField hidClassId;

		// Token: 0x04000B1D RID: 2845
		protected HiddenField hidContentCode;
	}
}
