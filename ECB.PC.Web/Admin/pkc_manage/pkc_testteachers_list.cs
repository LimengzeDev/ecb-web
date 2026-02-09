using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.Admin.pkc_manage
{
	// Token: 0x020000C0 RID: 192
	public class pkc_testteachers_list : AdminCommonJC
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x00084E78 File Offset: 0x00083078
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				this.id = base.Request.QueryString["id"].ToString();
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.InitControls();
				this.BindData();
				MessageBox.Show(this, "删除和添加教师必须在设置监考人数之前，当为每个老师分配了监考场次以后，删除和添加教师无法操作！");
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00007CA4 File Offset: 0x00005EA4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00084EF0 File Offset: 0x000830F0
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string empty = string.Empty;
			string empty2 = string.Empty;
			bool flag = base.Request.QueryString["id"] != null;
			if (flag)
			{
				stringBuilder.Append("TestId='" + base.Request.QueryString["id"].ToString() + "'");
				bool flag2 = !string.IsNullOrEmpty(this.dorpShowSize.SelectedValue) && !this.dorpShowSize.SelectedValue.ToString().Equals("0");
				if (flag2)
				{
					this.AspNetPager1.PageSize = int.Parse(this.dorpShowSize.SelectedValue);
				}
				bool flag3 = !string.IsNullOrEmpty(this.dropPosition.SelectedValue) && !this.dropPosition.SelectedValue.ToString().Equals("0");
				if (flag3)
				{
					bool flag4 = stringBuilder.Length > 0;
					if (flag4)
					{
						stringBuilder.Append(" and ");
					}
					stringBuilder.Append(" Position='" + this.dropPosition.SelectedValue.ToString() + "'");
				}
				bool flag5 = !string.IsNullOrEmpty(this.dropType.SelectedValue) && !this.dropType.SelectedValue.ToString().Equals("0");
				if (flag5)
				{
					bool flag6 = stringBuilder.Length > 0;
					if (flag6)
					{
						stringBuilder.Append(" and ");
					}
					string text = StringPlus.Filter(this.inputName.Text, "html");
					string selectedValue = this.dropType.SelectedValue;
					string a = selectedValue;
					if (!(a == "1"))
					{
						if (a == "2")
						{
							stringBuilder.Append(" UserNo like '%" + this.inputName.Text + "%'");
						}
					}
					else
					{
						stringBuilder.Append(" TName like '%" + this.inputName.Text + "%'");
					}
				}
			}
			else
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00085138 File Offset: 0x00083338
		private void BindData()
		{
			this.strWhere = this.GetWhere();
			DataTable dataTable = new DataTable();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("PKC_TestTeachers a left join UserInfos b on a.UserId=b.UserID", this.strWhere, null);
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			dataTable.Columns.Add("TestTeacherId");
			dataTable.Columns.Add("TName");
			dataTable.Columns.Add("UserNo");
			dataTable.Columns.Add("TeachingSubject");
			dataTable.Columns.Add("Position");
			dataTable.Columns.Add("TestTitle");
			dataTable.Columns.Add("JianKaoCount");
			dataTable.Columns.Add("RoomLocation");
			dataTable.Columns.Add("IsEnabled");
			foreach (object obj in GetRecordByPageOrder.GetList("PKC_TestTeachers a left join UserInfos b on a.UserId=b.UserID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.UserNo,b.TName,b.TeachingSubject", this.strWhere, "Position desc,CreateTime asc ", null).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow dataRow2 = dataTable.NewRow();
				dataRow2["TestTeacherId"] = dataRow["TestTeacherId"].ToString();
				dataRow2["JianKaoCount"] = dataRow["JianKaoCount"].ToString();
				dataRow2["Position"] = dataRow["Position"].ToString();
				bool flag = dataRow["IsEnabled"].ToString().Equals("False");
				if (flag)
				{
					dataRow2["IsEnabled"] = "否";
				}
				else
				{
					dataRow2["IsEnabled"] = "是";
				}
				dataRow2["Position"] = GetRecordByPageOrder.GetModelField("Site_Dictionary", "DictText", "DictTypeId=78 and DictValue='" + dataRow["Position"].ToString() + "'");
				dataRow2["TName"] = dataRow["TName"].ToString();
				dataRow2["UserNo"] = dataRow["UserNo"].ToString();
				dataRow2["TeachingSubject"] = dataRow["TeachingSubject"].ToString();
				dataRow2["TestTitle"] = this.modeltests.TestTitle;
				dataTable.Rows.Add(dataRow2);
			}
			this.gvTestTeachersList.DataSource = dataTable;
			this.gvTestTeachersList.DataBind();
			for (int i = 0; i <= this.gvTestTeachersList.Rows.Count - 1; i++)
			{
				DataRow dataRow3 = dataTable.Rows[i];
				string text = Convert.ToString(dataRow3["Position"]);
				bool flag2 = text.Equals("巡考员");
				if (flag2)
				{
					this.gvTestTeachersList.Rows[i].Cells[4].ForeColor = Color.Red;
				}
			}
			int count = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
			int count2 = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.id + "' and IsUsing=1", null);
			bool flag3 = count != 0 && count2 != 0;
			if (flag3)
			{
				int num = count / count2;
				this.maxd = num;
				this.lblShowMessage.Text = string.Concat(new string[]
				{
					"本次考试使用考场",
					count2.ToString(),
					"个，现有监考员",
					count.ToString(),
					"名，每个考场最多可安排",
					num.ToString(),
					"人监考"
				});
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0008558C File Offset: 0x0008378C
		private void InitControls()
		{
			DataTable dt = this.bllDictionary.GetList("DictTypeId=78").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlPosition, dt, 78, "请选择", "");
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000855D1 File Offset: 0x000837D1
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000707E6 File Offset: 0x0006E9E6
		protected void btnBack_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("pkc_tests_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000855D1 File Offset: 0x000837D1
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000855DC File Offset: 0x000837DC
		protected void btnDeleteAll_Click(object sender, EventArgs e)
		{
			bool flag = this.blltestteachers.DeleteAll(new Guid(this.id)) || this.bllteachersubjects.DeleteAll(new Guid(this.id));
			if (flag)
			{
				MessageBox.Show(this, "删除成功！");
			}
			else
			{
				MessageBox.Show(this, "删除失败！");
			}
			this.BindData();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00085644 File Offset: 0x00083844
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法删除！");
			}
			else
			{
				foreach (object obj in this.gvTestTeachersList.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag2 = checkBox != null;
					if (flag2)
					{
						bool @checked = checkBox.Checked;
						if (@checked)
						{
							num2++;
							bool flag3 = !this.blltestteachers.Delete(new Guid(this.gvTestTeachersList.DataKeys[gridViewRow.RowIndex][0].ToString()));
							if (flag3)
							{
								num++;
							}
						}
					}
				}
				bool flag4 = num2 == 0;
				if (flag4)
				{
					MessageBox.Show(this, "请选择要删除的记录！");
				}
				else
				{
					bool flag5 = num == 0;
					if (flag5)
					{
						MessageBox.Show(this, "删除成功！");
					}
					else
					{
						MessageBox.Show(this, "删除失败！");
					}
					this.BindData();
				}
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x000857A4 File Offset: 0x000839A4
		protected void btnAddTeacher_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法添加！");
			}
			else
			{
				string modelField = GetRecordByPageOrder.GetModelField("UserInfos", "UserID", "UserNo='" + this.hfldTeacher.Value + "'");
				int count = GetRecordByPageOrder.GetCount("PKC_TestTeachers", string.Concat(new string[]
				{
					"TestId='",
					this.id,
					"' and UserId='",
					modelField,
					"'"
				}), null);
				bool flag2 = count == 0;
				if (flag2)
				{
					this.modeltestteachers = new YunEdu.Model.PKC_TestTeachers();
					bool flag3 = this.ddlPosition.SelectedValue.Trim() == string.Empty;
					if (flag3)
					{
						this.ddlPosition.SelectedValue = "1";
					}
					string selectedValue = this.ddlPosition.SelectedValue;
					this.modeltestteachers.Position = new int?(int.Parse(selectedValue));
					this.modeltestteachers.CreateTime = new DateTime?(DateTime.Now);
					this.modeltestteachers.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.modeltestteachers.ColumnPath = base.modelAreaUser.ColumnPath;
					this.modeltestteachers.TestId = new Guid(this.id);
					this.modeltestteachers.UserId = new Guid(modelField);
					this.modeltests = this.blltests.GetModel(new Guid(this.id));
					this.modeltestteachers.SchoolYear = this.modeltests.SchoolYear;
					bool flag4 = this.blltestteachers.Add(this.modeltestteachers);
					if (flag4)
					{
						MessageBox.Show(this, "添加成功!");
						this.BindData();
					}
				}
				else
				{
					MessageBox.Show(this, "教师已存在，不能重复添加！");
				}
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000859A4 File Offset: 0x00083BA4
		private string GetWhereTeachers()
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modeltests = this.blltests.GetModel(new Guid(this.id));
			string text = this.modeltests.ColumnId.ToString();
			string columnPath = this.modeltests.ColumnPath;
			string text2 = this.modeltests.TermId.ToString();
			string text3 = this.modeltests.GradeId.ToString();
			string text4 = this.modeltests.ClassId.ToString();
			stringBuilder.Append(string.Concat(new string[]
			{
				"(ColumnId=",
				text,
				" or ColumnPath like '",
				columnPath,
				"|%')"
			}));
			bool flag = !text2.Equals("00000000-0000-0000-0000-000000000000");
			if (flag)
			{
				bool flag2 = stringBuilder.Length > 0;
				if (flag2)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("TermId='" + text2 + "'");
			}
			bool flag3 = !text3.Equals("00000000-0000-0000-0000-000000000000");
			if (flag3)
			{
				bool flag4 = stringBuilder.Length > 0;
				if (flag4)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("GradeId='" + text3 + "'");
			}
			bool flag5 = !text4.Equals("00000000-0000-0000-0000-000000000000");
			if (flag5)
			{
				bool flag6 = stringBuilder.Length > 0;
				if (flag6)
				{
					stringBuilder.Append(" and ");
				}
				stringBuilder.Append("ClassId='" + text4 + "'");
			}
			bool flag7 = string.IsNullOrEmpty(stringBuilder.ToString());
			if (flag7)
			{
				stringBuilder.Append("1<>1");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00085B90 File Offset: 0x00083D90
		protected void btnImport_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，不能再导入本年级教师！");
			}
			else
			{
				string whereTeachers = this.GetWhereTeachers();
				foreach (object obj in GetRecordByPageOrder.GetListByVW("JC_Subjects", 0, "TeacherNo", whereTeachers, "CreateDate desc", null).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					try
					{
						string modelField = GetRecordByPageOrder.GetModelField("UserInfos", "UserID", "UserNo='" + dataRow["TeacherNo"].ToString() + "'");
						int count = GetRecordByPageOrder.GetCount("PKC_TestTeachers", string.Concat(new string[]
						{
							"TestId='",
							this.id,
							"' and UserId='",
							modelField,
							"'"
						}), null);
						bool flag2 = count == 0;
						if (flag2)
						{
							this.modeltestteachers = new YunEdu.Model.PKC_TestTeachers();
							this.modeltestteachers.TestId = new Guid(this.id);
							this.modeltestteachers.UserId = new Guid(modelField);
							this.modeltestteachers.CreateTime = new DateTime?(DateTime.Now);
							this.modeltestteachers.IsEnabled = true;
							this.modeltestteachers.Position = new int?(1);
							this.modeltestteachers.ColumnId = new int?(base.modelAreaUser.ColumnID);
							this.modeltestteachers.ColumnPath = base.modelAreaUser.ColumnPath;
							this.modeltests = this.blltests.GetModel(new Guid(this.id));
							this.modeltestteachers.SchoolYear = this.modeltests.SchoolYear;
							this.blltestteachers.Add(this.modeltestteachers);
						}
					}
					catch (Exception)
					{
					}
				}
				this.BindData();
				MessageBox.Show(this, "导入完老师后，请确保不会再添加和删除，修改老师，并且巡考人员已设定好，然后再设置每个考场的监考人数！");
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00085DF0 File Offset: 0x00083FF0
		protected void btnPosition_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法修改！");
			}
			else
			{
				int num = 0;
				int num2 = 0;
				foreach (object obj in this.gvTestTeachersList.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag2 = checkBox != null;
					if (flag2)
					{
						bool @checked = checkBox.Checked;
						if (@checked)
						{
							num2++;
							this.modeltestteachers = this.blltestteachers.GetModel(new Guid(this.gvTestTeachersList.DataKeys[gridViewRow.RowIndex][0].ToString()));
							this.modeltestteachers.Position = new int?(2);
							bool flag3 = !this.blltestteachers.Update(this.modeltestteachers);
							if (flag3)
							{
								num++;
							}
						}
					}
				}
				bool flag4 = num2 == 0;
				if (flag4)
				{
					MessageBox.Show(this, "请选择要设置的记录！");
				}
				else
				{
					bool flag5 = num == 0;
					if (flag5)
					{
						MessageBox.Show(this, "设置成功！");
					}
					else
					{
						MessageBox.Show(this, "设置失败！");
					}
					this.BindData();
				}
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00085F78 File Offset: 0x00084178
		protected void btnInvigilator_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，无法修改！");
			}
			else
			{
				int num = 0;
				int num2 = 0;
				foreach (object obj in this.gvTestTeachersList.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					bool flag2 = checkBox != null;
					if (flag2)
					{
						bool @checked = checkBox.Checked;
						if (@checked)
						{
							num2++;
							this.modeltestteachers = this.blltestteachers.GetModel(new Guid(this.gvTestTeachersList.DataKeys[gridViewRow.RowIndex][0].ToString()));
							this.modeltestteachers.Position = new int?(1);
							bool flag3 = !this.blltestteachers.Update(this.modeltestteachers);
							if (flag3)
							{
								num++;
							}
						}
					}
				}
				bool flag4 = num2 == 0;
				if (flag4)
				{
					MessageBox.Show(this, "请选择要设置的记录！");
				}
				else
				{
					bool flag5 = num == 0;
					if (flag5)
					{
						MessageBox.Show(this, "设置成功！");
					}
					else
					{
						MessageBox.Show(this, "设置失败！");
					}
					this.BindData();
				}
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00086100 File Offset: 0x00084300
		protected void btnOK_Click(object sender, EventArgs e)
		{
			int count = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 1.ToString(), null);
			int count2 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 2.ToString(), null);
			bool flag = this.txtVNumber.Text.Trim() != null && this.txtVNumber.Text.Trim() != "";
			if (flag)
			{
				int num;
				bool flag2 = int.TryParse(this.txtVNumber.Text.ToString(), out num);
				if (flag2)
				{
					bool flag3 = num > 5;
					if (flag3)
					{
						MessageBox.Show(this, "每个考场安排超过5人，人数是否过多？请重新输入");
					}
					else
					{
						int count3 = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.id + "' and IsUsing=1", null);
						bool flag4 = count3 == 0;
						if (flag4)
						{
							MessageBox.Show(this, "未排考场，请先进入“排考场及数据导出”完成排考场再排监考!");
						}
						else
						{
							int count4 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
							int count5 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
							int count6 = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.id + "' and IsUsing=1", null);
							bool flag5 = count5 != 0 && count6 != 0;
							if (flag5)
							{
								int num2 = count5 / count6;
								this.maxd = num2;
							}
							bool flag6 = this.maxd < num;
							if (flag6)
							{
								int num3 = num * count3 - count4;
								MessageBox.Show(this, string.Concat(new string[]
								{
									"输入的数据大于每个考场最多可安排监考人数，若需要设置每个考场",
									num.ToString(),
									"人监考,则至少还需添加监考员",
									num3.ToString(),
									"名"
								}));
							}
							else
							{
								this.lblShowMessage.Text = string.Concat(new string[]
								{
									"至少需要监考员",
									(num * count3).ToString(),
									"名, 现有监考员",
									count4.ToString(),
									"名"
								});
								this.modeltests = this.blltests.GetModel(new Guid(this.id));
								bool flag7 = count != 0 && count2 != 0;
								if (flag7)
								{
									int num4 = count3 * GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null) * num;
									int count7 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
									int num5 = num4 / count7;
									int num6 = num4 % count7;
									int num7 = num4 / GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null) + 1;
									int num8 = num7 - count7;
									bool flag8 = num6 == 0;
									if (flag8)
									{
										bool flag9 = num5 > GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null);
										if (flag9)
										{
											MessageBox.Show(this, "监考老师太少，导致每个老师的监考场数大于最大监考场数，请至少再导入" + num8.ToString() + "名监考老师");
											return;
										}
									}
									else
									{
										bool flag10 = num5 + 1 > GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null);
										if (flag10)
										{
											MessageBox.Show(this, "监考老师太少，导致每个老师的监考场数大于最大监考场数，请至少再导入" + num8.ToString() + "名监考老师");
											return;
										}
									}
									bool flag11 = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null) != 0;
									if (flag11)
									{
										this.bllteachersubjects.DeleteAll(new Guid(this.id));
									}
									for (int i = 1; i <= 2; i++)
									{
										foreach (object obj in GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "ID", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and (PropertyCode=3 or PropertyCode=",
											i.ToString(),
											")"
										}), "", null).Tables[0].Rows)
										{
											DataRow dataRow = (DataRow)obj;
											foreach (object obj2 in GetRecordByPageOrder.GetListByVW("PKC_TestUsers", 0, " distinct RoomId", "TestId='" + this.id + "' and PropertyCode=" + i.ToString(), "", null).Tables[0].Rows)
											{
												DataRow dataRow2 = (DataRow)obj2;
												for (int j = 1; j <= num; j++)
												{
													this.modelteachersubjects = new YunEdu.Model.PKC_TeacherSubjects();
													this.modelteachersubjects.SubjectId = new Guid(dataRow["ID"].ToString());
													this.modelteachersubjects.RoomId = new Guid(dataRow2["RoomId"].ToString());
													this.modelteachersubjects.TestId = new Guid(this.id);
													this.modelteachersubjects.CreateTime = new DateTime?(DateTime.Now);
													this.modelteachersubjects.SameNum = new int?(j);
													this.modelteachersubjects.SchoolYear = this.modeltests.SchoolYear;
													this.bllteachersubjects.Add(this.modelteachersubjects);
												}
											}
										}
									}
									this.modeltests.InvigilatorNum = new int?(num);
									this.blltests.Update(this.modeltests);
								}
								else
								{
									bool flag12 = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null) != 0;
									if (flag12)
									{
										this.bllteachersubjects.DeleteAll(new Guid(this.id));
									}
									foreach (object obj3 in GetRecordByPageOrder.GetListByVW("PKC_Subjects", 0, "ID", "TestId='" + this.id + "' ", "", null).Tables[0].Rows)
									{
										DataRow dataRow3 = (DataRow)obj3;
										foreach (object obj4 in GetRecordByPageOrder.GetListByVW("PKC_Rooms", 0, "distinct RoomId", "TestId='" + this.id + "' and IsUsing=1", "", null).Tables[0].Rows)
										{
											DataRow dataRow4 = (DataRow)obj4;
											for (int k = 1; k <= num; k++)
											{
												this.modelteachersubjects = new YunEdu.Model.PKC_TeacherSubjects();
												this.modelteachersubjects.SubjectId = new Guid(dataRow3["ID"].ToString());
												this.modelteachersubjects.RoomId = new Guid(dataRow4["RoomId"].ToString());
												this.modelteachersubjects.TestId = new Guid(this.id);
												this.modelteachersubjects.CreateTime = new DateTime?(DateTime.Now);
												this.modelteachersubjects.SameNum = new int?(k);
												this.modelteachersubjects.SchoolYear = this.modeltests.SchoolYear;
												this.bllteachersubjects.Add(this.modelteachersubjects);
											}
										}
									}
									this.modeltests.InvigilatorNum = new int?(num);
									this.blltests.Update(this.modeltests);
								}
								int count8 = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null);
								int count9 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
								bool flag13 = count9 == 0;
								if (flag13)
								{
									MessageBox.Show(this, "未设置监考老师，请设置！");
								}
								else
								{
									int num9 = count8 / count9;
									int num10 = count8 % count9;
									int num11 = 0;
									foreach (object obj5 in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "TestTeacherId", "TestId='" + this.id + "' and Position=1", "newid()", null).Tables[0].Rows)
									{
										DataRow dataRow5 = (DataRow)obj5;
										bool flag14 = num11 < num10;
										if (flag14)
										{
											this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow5["TestTeacherId"]);
											this.modeltestteachers.JianKaoCount = new int?(num9 + 1);
											this.blltestteachers.Update(this.modeltestteachers);
										}
										else
										{
											this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow5["TestTeacherId"]);
											this.modeltestteachers.JianKaoCount = new int?(num9);
											this.blltestteachers.Update(this.modeltestteachers);
										}
										num11++;
									}
									this.BindData();
									MessageBox.Show(this, "设置成功！请进入第七步：监考安排及数据导出!");
								}
							}
						}
					}
				}
				else
				{
					MessageBox.Show(this, "请确保输入的为数字！");
				}
			}
			else
			{
				int count10 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
				int count11 = GetRecordByPageOrder.GetCount("PKC_Rooms", "TestId='" + this.id + "' and IsUsing=1", null);
				MessageBox.Show(this, "输入框不能为空,请输入不大于" + (count10 / count11).ToString() + "的数字！");
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00086C0C File Offset: 0x00084E0C
		protected void btnJianKaoCount_Click(object sender, EventArgs e)
		{
			bool flag = this.txtCount.Text.Trim() != null && this.txtCount.Text.Trim() != "";
			if (flag)
			{
				int num;
				bool flag2 = int.TryParse(this.txtCount.Text.ToString(), out num);
				if (flag2)
				{
					int count = GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null);
					int count2 = GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null);
					bool flag3 = count != 0;
					if (flag3)
					{
						bool flag4 = num > count || num > count2;
						if (flag4)
						{
							MessageBox.Show(this, "输入监考数大于总科目数，请输入小于总科目数的数字！");
						}
						else
						{
							this.modeltests = this.blltests.GetModel(new Guid(this.id));
							bool flag5 = this.modeltests.InvigilatorNum == null;
							if (flag5)
							{
								MessageBox.Show(this, "请先设置每个考场要安排的监考人数！");
							}
							else
							{
								int count3 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
								bool flag6 = count3 == 0;
								if (flag6)
								{
									MessageBox.Show(this, "未导入老师，请导入老师！");
								}
								else
								{
									int num2 = 0;
									int num3 = 0;
									int count4 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1", null);
									string[,] array = new string[count4, 2];
									string text = string.Empty;
									int count5 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 1.ToString(), null);
									int count6 = GetRecordByPageOrder.GetCount("PKC_TestUsers", "TestId='" + this.id + "' and PropertyCode=" + 2.ToString(), null);
									int count7 = GetRecordByPageOrder.GetCount("PKC_TeacherSubjects", "TestId='" + this.id + "'", null);
									int num4 = count7 / count3;
									bool flag7 = num4 >= int.Parse(this.txtCount.Text.ToString());
									if (flag7)
									{
										foreach (object obj in this.gvTestTeachersList.Rows)
										{
											GridViewRow gridViewRow = (GridViewRow)obj;
											CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
											bool flag8 = checkBox != null;
											if (flag8)
											{
												bool @checked = checkBox.Checked;
												if (@checked)
												{
													this.modeltestteachers = this.blltestteachers.GetModel(new Guid(this.gvTestTeachersList.DataKeys[gridViewRow.RowIndex][0].ToString()));
													int? position = this.modeltestteachers.Position;
													int num5 = 1;
													bool flag9 = position.GetValueOrDefault() == num5 & position != null;
													if (flag9)
													{
														array[num3, 0] = this.gvTestTeachersList.DataKeys[gridViewRow.RowIndex][0].ToString();
														array[num3, 1] = this.modeltestteachers.JianKaoCount.ToString();
														bool flag10 = num3 == 0;
														if (flag10)
														{
															text = "'" + this.modeltestteachers.UserId.ToString() + "'";
														}
														else
														{
															text = text + ",'" + this.modeltestteachers.UserId.ToString() + "'";
														}
														this.modeltestteachers.JianKaoCount = new int?(int.Parse(this.txtCount.Text));
														this.blltestteachers.Update(this.modeltestteachers);
														num3++;
													}
												}
											}
										}
										bool flag11 = num3 != 0;
										if (flag11)
										{
											int num6 = count7 % count3;
											int num7 = 0;
											int num8 = 0;
											bool flag12 = num4 > int.Parse(this.txtCount.Text.ToString());
											if (flag12)
											{
												foreach (object obj2 in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "JianKaoCount", "TestId='" + this.id + "' and Position=1 and JianKaoCount <" + num4.ToString(), "", null).Tables[0].Rows)
												{
													DataRow dataRow = (DataRow)obj2;
													num8 += (int)dataRow["JianKaoCount"];
												}
											}
											else
											{
												foreach (object obj3 in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "JianKaoCount", string.Concat(new string[]
												{
													"TestId='",
													this.id,
													"' and JianKaoCount <",
													num4.ToString(),
													"and UserId not in(",
													text,
													")  and Position=1"
												}), "", null).Tables[0].Rows)
												{
													DataRow dataRow2 = (DataRow)obj3;
													num8 += (int)dataRow2["JianKaoCount"];
												}
											}
											bool flag13 = num4 > int.Parse(this.txtCount.Text.ToString());
											int num9;
											if (flag13)
											{
												num9 = count3 - GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount <" + num4.ToString(), null);
											}
											else
											{
												num9 = count3 - GetRecordByPageOrder.GetCount("PKC_TestTeachers", string.Concat(new string[]
												{
													"TestId='",
													this.id,
													"' and Position=1 and JianKaoCount <",
													num4.ToString(),
													"and UserId not in(",
													text,
													")"
												}), null);
											}
											bool flag14 = num9 == 0;
											if (flag14)
											{
												MessageBox.Show(this, "除零操作！");
											}
											else
											{
												int num10 = (count7 - num8) % num9;
												int num11 = (count7 - num8) / num9;
												bool flag15 = count5 != 0 && count6 != 0;
												if (flag15)
												{
													bool flag16 = num11 + 1 > GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=1)", null) || num11 + 1 > GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "' and (PropertyCode=3 or PropertyCode=2)", null);
													if (flag16)
													{
														for (int i = 0; i < array.Length; i++)
														{
															bool flag17 = array[i, 0] != null;
															if (!flag17)
															{
																break;
															}
															this.modeltestteachers = this.blltestteachers.GetModel(new Guid(array[i, 0]));
															this.modeltestteachers.JianKaoCount = new int?(int.Parse(array[i, 1]));
															this.blltestteachers.Update(this.modeltestteachers);
														}
														MessageBox.Show(this, "这样设置会导致老师的监考场数大于最大监考场数，请重新填写数字！");
														return;
													}
												}
												else
												{
													bool flag18 = num11 + 1 > GetRecordByPageOrder.GetCount("PKC_Subjects", "TestId='" + this.id + "'", null);
													if (flag18)
													{
														for (int j = 0; j < array.Length; j++)
														{
															bool flag19 = array[j, 0] != null;
															if (!flag19)
															{
																break;
															}
															this.modeltestteachers = this.blltestteachers.GetModel(new Guid(array[j, 0]));
															this.modeltestteachers.JianKaoCount = new int?(int.Parse(array[j, 1]));
															this.blltestteachers.Update(this.modeltestteachers);
														}
														MessageBox.Show(this, "这样设置会导致老师的监考场数大于最大监考场数，请重新填写数字！");
														return;
													}
												}
												bool flag20 = num4 > int.Parse(this.txtCount.Text.ToString());
												if (flag20)
												{
													foreach (object obj4 in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "TestTeacherId", string.Concat(new string[]
													{
														"TestId='",
														this.id,
														"'  and Position=1 and (JianKaoCount is null or JianKaoCount>=",
														num4.ToString(),
														")"
													}), "newid()", null).Tables[0].Rows)
													{
														DataRow dataRow3 = (DataRow)obj4;
														bool flag21 = num7 < num10;
														if (flag21)
														{
															this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow3["TestTeacherId"]);
															this.modeltestteachers.JianKaoCount = new int?(num11 + 1);
															this.blltestteachers.Update(this.modeltestteachers);
														}
														else
														{
															this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow3["TestTeacherId"]);
															this.modeltestteachers.JianKaoCount = new int?(num11);
															this.blltestteachers.Update(this.modeltestteachers);
														}
														num7++;
													}
												}
												else
												{
													foreach (object obj5 in GetRecordByPageOrder.GetListByVW("PKC_TestTeachers", 0, "TestTeacherId", string.Concat(new string[]
													{
														"TestId='",
														this.id,
														"'  and Position=1 and (JianKaoCount is null or JianKaoCount>=",
														num4.ToString(),
														") and UserId not in(",
														text,
														")"
													}), "newid()", null).Tables[0].Rows)
													{
														DataRow dataRow4 = (DataRow)obj5;
														bool flag22 = num7 < num10;
														if (flag22)
														{
															this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow4["TestTeacherId"]);
															this.modeltestteachers.JianKaoCount = new int?(num11 + 1);
															this.blltestteachers.Update(this.modeltestteachers);
														}
														else
														{
															this.modeltestteachers = this.blltestteachers.GetModel((Guid)dataRow4["TestTeacherId"]);
															this.modeltestteachers.JianKaoCount = new int?(num11);
															this.blltestteachers.Update(this.modeltestteachers);
														}
														num7++;
													}
												}
												bool flag23 = num2 == 0;
												if (flag23)
												{
													MessageBox.Show(this, "设置成功！");
												}
												else
												{
													MessageBox.Show(this, "设置失败！");
												}
												this.BindData();
											}
										}
										else
										{
											MessageBox.Show(this, "请选择要设置监考老师的记录！");
										}
									}
									else
									{
										MessageBox.Show(this, "请输入小于平均场次的数字！");
									}
								}
							}
						}
					}
					else
					{
						MessageBox.Show(this, "请到科目管理先添加科目！");
					}
				}
				else
				{
					MessageBox.Show(this, "请确保输入的为数字！");
				}
			}
			else
			{
				MessageBox.Show(this, "输入框不能为空,请输入小于总科目数的数字！");
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00087840 File Offset: 0x00085A40
		protected void btnImpotTeachers_Click(object sender, EventArgs e)
		{
			bool flag = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) != 0;
			if (flag)
			{
				MessageBox.Show(this, "由于已经为每位老师安排了监考场数，不能再导入新的老师！");
			}
			else
			{
				try
				{
					bool flag2 = this.fupScore.FileName.Length == 0;
					if (flag2)
					{
						this.lblMessage.Text = "你没有选择导入的Excel文件！";
						return;
					}
					bool flag3 = Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx";
					if (flag3)
					{
						this.lblMessage.Text = "请选择Excel格式“*.xls,*.xlsx”的文件！";
						return;
					}
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = this.GetExcelData(uploadFileInfo.RelativePath);
					this.ImportData(excelData);
				}
				catch (Exception ex)
				{
					MessageBox.Show(this, "出现错误：" + ex.Message);
				}
				this.BindData();
				MessageBox.Show(this, "导入完老师后，请确保不会再添加和删除，修改老师，并且巡考人员已设定好，然后再设置每个考场的监考人数！");
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0008798C File Offset: 0x00085B8C
		private DataTable GetExcelData(string fileName)
		{
			string path = base.Server.MapPath(fileName);
			HSSFWorkbook hssfworkbook;
			using (FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				hssfworkbook = new HSSFWorkbook(fileStream);
			}
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.GetSheetAt(0);
			IEnumerator rowEnumerator = hssfsheet.GetRowEnumerator();
			DataTable dataTable = new DataTable();
			bool flag = rowEnumerator.MoveNext();
			if (flag)
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					bool flag2 = hssfcell != null;
					if (flag2)
					{
						dataTable.Columns.Add(hssfcell.ToString().Trim());
					}
				}
				while (rowEnumerator.MoveNext())
				{
					object obj = rowEnumerator.Current;
					HSSFRow hssfrow2 = (HSSFRow)obj;
					DataRow dataRow = dataTable.NewRow();
					for (int j = 0; j < (int)hssfrow2.LastCellNum; j++)
					{
						HSSFCell hssfcell2 = (HSSFCell)hssfrow2.GetCell(j);
						bool flag3 = hssfcell2 != null;
						if (flag3)
						{
							dataRow[j] = hssfcell2.ToString().Trim();
						}
						else
						{
							dataRow[j] = null;
						}
					}
					dataTable.Rows.Add(dataRow);
				}
				return dataTable;
			}
			throw new Exception("无效格式");
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00087B10 File Offset: 0x00085D10
		private void ImportData(DataTable dt)
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = !this.CheckExcel(dt);
				if (flag)
				{
					MessageBox.Show(this, "导入失败！");
				}
				else
				{
					bool flag2 = false;
					int num = 0;
					bool flag3 = GetRecordByPageOrder.GetCount("PKC_TestTeachers", "TestId='" + this.id + "' and Position=1 and JianKaoCount is not null", null) == 0;
					if (flag3)
					{
						for (int i = 0; i < dt.Rows.Count; i++)
						{
							bool flag4 = !string.IsNullOrEmpty(dt.Rows[i]["教师姓名"].ToString());
							if (flag4)
							{
								foreach (object obj in GetRecordByPageOrder.GetModel("UserInfos", "UserID,ColumnPath,ColumnId", "UserNo='" + dt.Rows[i]["教师编号"].ToString() + "'", null).Tables[0].Rows)
								{
									DataRow dataRow = (DataRow)obj;
									bool flag5 = base.modelAreaUser.ColumnID.ToString() == dataRow["ColumnId"].ToString() && base.modelAreaUser.ColumnPath == dataRow["ColumnPath"].ToString();
									if (flag5)
									{
										string text = dataRow["UserID"].ToString();
										int count = GetRecordByPageOrder.GetCount("PKC_TestTeachers", string.Concat(new string[]
										{
											"TestId='",
											this.id,
											"' and UserId='",
											text,
											"'"
										}), null);
										bool flag6 = count == 0;
										if (flag6)
										{
											this.modeltestteachers = new YunEdu.Model.PKC_TestTeachers();
											this.modeltestteachers.IsEnabled = true;
											this.modeltestteachers.Position = new int?(1);
											this.modeltestteachers.CreateTime = new DateTime?(DateTime.Now);
											this.modeltestteachers.ColumnId = new int?(base.modelAreaUser.ColumnID);
											this.modeltestteachers.ColumnPath = base.modelAreaUser.ColumnPath;
											this.modeltestteachers.TestId = new Guid(this.id);
											this.modeltestteachers.UserId = new Guid(text);
											this.modeltests = this.blltests.GetModel(new Guid(this.id));
											this.modeltestteachers.SchoolYear = this.modeltests.SchoolYear;
											bool flag7 = this.blltestteachers.Add(this.modeltestteachers);
											if (flag7)
											{
												num++;
											}
										}
									}
								}
							}
						}
					}
					else
					{
						flag2 = true;
					}
					bool flag8 = flag2;
					if (flag8)
					{
						stringBuilder.Append("<li style=\"color: Black;display:inline;\">由于已经为每位老师安排了监考场数，无法导入！</li>");
					}
					else
					{
						stringBuilder.Append("<li style=\"color: Black;display:inline;\">成功导入 " + num.ToString() + "个 教师！</li>");
					}
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00087E9C File Offset: 0x0008609C
		private bool CheckExcel(DataTable dt)
		{
			bool result = false;
			bool flag = false;
			bool flag2 = false;
			string text = string.Empty;
			bool flag3 = dt.Columns.Contains("教师姓名");
			if (flag3)
			{
				flag = true;
			}
			bool flag4 = dt.Columns.Contains("教师编号");
			if (flag4)
			{
				flag2 = true;
			}
			bool flag5 = !flag;
			if (flag5)
			{
				text += "<li>“教师姓名”标题未找到</li>";
			}
			bool flag6 = !flag2;
			if (flag6)
			{
				text += "<li>“教师编号”标题未找到</li>";
			}
			bool flag7 = flag && flag2;
			if (flag7)
			{
				result = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			return result;
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00087F44 File Offset: 0x00086144
		protected void btnDownloadTeachers_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("监考教师模板.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/pkc_manage/userfiles/监考教师模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x04000B2E RID: 2862
		private string id;

		// Token: 0x04000B2F RID: 2863
		private string strWhere;

		// Token: 0x04000B30 RID: 2864
		private int maxd;

		// Token: 0x04000B31 RID: 2865
		private YunEdu.BLL.PKC_Tests blltests = new YunEdu.BLL.PKC_Tests();

		// Token: 0x04000B32 RID: 2866
		private YunEdu.Model.PKC_Tests modeltests = new YunEdu.Model.PKC_Tests();

		// Token: 0x04000B33 RID: 2867
		private YunEdu.BLL.PKC_Rooms bllrooms = new YunEdu.BLL.PKC_Rooms();

		// Token: 0x04000B34 RID: 2868
		private YunEdu.Model.PKC_Rooms modelrooms = new YunEdu.Model.PKC_Rooms();

		// Token: 0x04000B35 RID: 2869
		private YunEdu.BLL.PKC_TestTeachers blltestteachers = new YunEdu.BLL.PKC_TestTeachers();

		// Token: 0x04000B36 RID: 2870
		private YunEdu.Model.PKC_TestTeachers modeltestteachers = new YunEdu.Model.PKC_TestTeachers();

		// Token: 0x04000B37 RID: 2871
		private YunEdu.BLL.UserInfos blluserinfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000B38 RID: 2872
		private YunEdu.Model.UserInfos modeluserinfos = new YunEdu.Model.UserInfos();

		// Token: 0x04000B39 RID: 2873
		private YunEdu.BLL.PKC_TeacherSubjects bllteachersubjects = new YunEdu.BLL.PKC_TeacherSubjects();

		// Token: 0x04000B3A RID: 2874
		private YunEdu.Model.PKC_TeacherSubjects modelteachersubjects = new YunEdu.Model.PKC_TeacherSubjects();

		// Token: 0x04000B3B RID: 2875
		private YunEdu.BLL.PKC_Subjects bllsubjects = new YunEdu.BLL.PKC_Subjects();

		// Token: 0x04000B3C RID: 2876
		private YunEdu.Model.PKC_Subjects modelsubjects = new YunEdu.Model.PKC_Subjects();

		// Token: 0x04000B3D RID: 2877
		private YunEdu.BLL.Site_Dictionary bllDictionary = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000B3E RID: 2878
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B3F RID: 2879
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B40 RID: 2880
		protected HtmlForm form1;

		// Token: 0x04000B41 RID: 2881
		protected Panel pnlAdminTop;

		// Token: 0x04000B42 RID: 2882
		protected DropDownList dorpShowSize;

		// Token: 0x04000B43 RID: 2883
		protected DropDownList dropPosition;

		// Token: 0x04000B44 RID: 2884
		protected DropDownList dropType;

		// Token: 0x04000B45 RID: 2885
		protected TextBox inputName;

		// Token: 0x04000B46 RID: 2886
		protected Button btnSearch;

		// Token: 0x04000B47 RID: 2887
		protected Label Label1;

		// Token: 0x04000B48 RID: 2888
		protected GridView gvTestTeachersList;

		// Token: 0x04000B49 RID: 2889
		protected AspNetPager AspNetPager1;

		// Token: 0x04000B4A RID: 2890
		protected Panel pnlButtons;

		// Token: 0x04000B4B RID: 2891
		protected CheckBox chkAll1;

		// Token: 0x04000B4C RID: 2892
		protected Button btnImport;

		// Token: 0x04000B4D RID: 2893
		protected Panel pnlImpotRooms;

		// Token: 0x04000B4E RID: 2894
		protected FileUpload fupScore;

		// Token: 0x04000B4F RID: 2895
		protected Button btnImpotTeachers;

		// Token: 0x04000B50 RID: 2896
		protected Button btnDownloadTeachers;

		// Token: 0x04000B51 RID: 2897
		protected Button btnPosition;

		// Token: 0x04000B52 RID: 2898
		protected Button btnInvigilator;

		// Token: 0x04000B53 RID: 2899
		protected Button btnDel;

		// Token: 0x04000B54 RID: 2900
		protected Button btnBack;

		// Token: 0x04000B55 RID: 2901
		protected Label lblMessage;

		// Token: 0x04000B56 RID: 2902
		protected Button btnOK;

		// Token: 0x04000B57 RID: 2903
		protected TextBox txtVNumber;

		// Token: 0x04000B58 RID: 2904
		protected Label lblShowMessage;

		// Token: 0x04000B59 RID: 2905
		protected Button btnJianKaoCount;

		// Token: 0x04000B5A RID: 2906
		protected TextBox txtCount;

		// Token: 0x04000B5B RID: 2907
		protected HiddenField hfldTeacher;

		// Token: 0x04000B5C RID: 2908
		protected TextBox txtTeachers;

		// Token: 0x04000B5D RID: 2909
		protected HtmlAnchor aBtn;

		// Token: 0x04000B5E RID: 2910
		protected DropDownList ddlPosition;

		// Token: 0x04000B5F RID: 2911
		protected Button btnAddTeacher;

		// Token: 0x04000B60 RID: 2912
		protected Button Button2;
	}
}
