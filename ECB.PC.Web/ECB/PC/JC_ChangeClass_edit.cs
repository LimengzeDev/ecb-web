using System;
using System.Collections;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200007A RID: 122
	public class JC_ChangeClass_edit : AdminCommonJC
	{
		// Token: 0x060002FF RID: 767 RVA: 0x00038AD0 File Offset: 0x00036CD0
		protected void Page_Load(object sender, EventArgs e)
		{
			string text = base.Request.Form["action"];
			bool flag = !string.IsNullOrEmpty(text) && text.Equals("Change");
			if (flag)
			{
				string text2 = base.Request.Form["studentList"];
				bool flag2 = !string.IsNullOrEmpty(text2);
				if (flag2)
				{
					this.ChangeStudentClass(text2);
				}
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.BindGrade();
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00038B58 File Offset: 0x00036D58
		private void BindGrade()
		{
			DataSet gradeBySchoolYear = this.bllGrade.GetGradeBySchoolYear(base.modelAreaUser.ColumnID.ToString(), base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear);
			GetRecordByPageOrder.BindDropDownList(this.ddlGradeFrom, gradeBySchoolYear.Tables[0], "", "GradeName", "ID", "请选择", "");
			this.BindClass("");
			this.ddlGradeTo.Items.Clear();
			this.ddlGradeTo.Items.Add(new ListItem(this.ddlGradeFrom.SelectedItem.Text, this.ddlGradeFrom.SelectedItem.Value));
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00038C28 File Offset: 0x00036E28
		private void BindClass(string gradeId)
		{
			bool flag = !string.IsNullOrEmpty(gradeId);
			if (flag)
			{
				DataSet list = this.bllClass.GetList(0, "GradeId='" + gradeId + "'", "OrderId");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassFrom, list.Tables[0], "", "ClassName", "ID", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassTo, list.Tables[0], "", "ClassName", "ID", "请选择", "");
			}
			else
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlClassFrom, null, "", "ClassName", "ID", "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlClassTo, null, "", "ClassName", "ID", "请选择", "");
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00038D1C File Offset: 0x00036F1C
		private void BindStudents(GridView grid, string classId)
		{
			DataSet dataSet = null;
			bool flag = !string.IsNullOrEmpty(classId);
			if (flag)
			{
				dataSet = this.bllStudent.GetListByDict("ClassId='" + classId + "'");
			}
			bool flag2 = dataSet != null && dataSet.Tables.Count > 0;
			if (flag2)
			{
				dataSet.Tables[0].Columns.Add("IsEmpty", typeof(string));
				bool flag3 = dataSet.Tables[0].Rows.Count == 0;
				if (flag3)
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

		// Token: 0x06000303 RID: 771 RVA: 0x00038E10 File Offset: 0x00037010
		protected void ddlGradeFrom_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindClass(this.ddlGradeFrom.SelectedValue);
			this.BindStudents(this.gvFromClass, "");
			this.BindStudents(this.gvToClass, "");
			this.hidGradeId.Value = this.ddlGradeFrom.SelectedValue;
			this.ddlGradeTo.Items.Clear();
			this.ddlGradeTo.Items.Add(new ListItem(this.ddlGradeFrom.SelectedItem.Text, this.ddlGradeFrom.SelectedItem.Value));
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00038EB4 File Offset: 0x000370B4
		protected void ddlClassFrom_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.gvFromClass.Visible = false;
			bool flag = !string.IsNullOrEmpty(this.ddlClassTo.SelectedValue) && this.ddlClassFrom.SelectedValue == this.ddlClassTo.SelectedValue;
			if (flag)
			{
				MessageBox.Show(this, "不选择同一班级！");
			}
			else
			{
				this.BindStudents(this.gvFromClass, this.ddlClassFrom.SelectedValue);
				this.hidClassFromId.Value = this.ddlClassFrom.SelectedValue;
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00038F44 File Offset: 0x00037144
		protected void ddlClassTo_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.gvToClass.Visible = false;
			bool flag = !string.IsNullOrEmpty(this.ddlClassFrom.SelectedValue) && this.ddlClassFrom.SelectedValue == this.ddlClassTo.SelectedValue;
			if (flag)
			{
				MessageBox.Show(this, "不选择同一班级！");
			}
			else
			{
				this.BindStudents(this.gvToClass, this.ddlClassTo.SelectedValue);
				this.hidClassToId.Value = this.ddlClassTo.SelectedValue;
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00038FD4 File Offset: 0x000371D4
		private void ChangeStudentClass(string studetnIdList)
		{
			try
			{
				string reason = base.Request.Form["reason"];
				string input = base.Request.Form["gradeId"];
				string input2 = base.Request.Form["fromClass"];
				string input3 = base.Request.Form["toClass"];
				YunEdu.BLL.JC_Students_Exchanges jc_Students_Exchanges = new YunEdu.BLL.JC_Students_Exchanges();
				string[] array = studetnIdList.Split(new char[]
				{
					','
				});
				int num = 0;
				int num2 = 0;
				bool flag = array.Length > 1;
				if (flag)
				{
					Guid id;
					Guid fromClassId;
					Guid guid;
					bool flag2 = Guid.TryParse(input, out id) && Guid.TryParse(input2, out fromClassId) && Guid.TryParse(input3, out guid);
					if (flag2)
					{
						YunEdu.Model.JC_GradeInfos model = this.bllGrade.GetModel(id);
						YunEdu.Model.JC_TermInfos curTerm = this.bllTerm.GetCurTerm(base.modelAreaUser.ColumnID);
						ECB.PC.Model.JC_ClassInfos model2 = new ECB.PC.BLL.JC_ClassInfos().GetModel(guid);
						DataTable dataTable = new DataTable();
						bool flag3 = curTerm != null;
						if (flag3)
						{
							ECB.PC.BLL.ecb_TimeTable ecb_TimeTable = new ECB.PC.BLL.ecb_TimeTable();
							int top = 0;
							string[] array2 = new string[5];
							array2[0] = "ClassId='";
							int num3 = 1;
							Guid guid2 = guid;
							array2[num3] = guid2.ToString();
							array2[2] = "' and TermID='";
							array2[3] = curTerm.ID.ToString();
							array2[4] = "'";
							dataTable = ecb_TimeTable.GetList(top, string.Concat(array2), "Weekday,Number").Tables[0];
						}
						foreach (string text in array)
						{
							Guid guid3;
							bool flag4 = !string.IsNullOrEmpty(text) && Guid.TryParse(text, out guid3);
							if (flag4)
							{
								YunEdu.Model.JC_StudentInfos model3 = this.bllStudent.GetModel(guid3);
								bool flag5 = model3 != null;
								if (flag5)
								{
									bool flag6 = curTerm != null;
									if (flag6)
									{
										model3.ClassID = guid;
										bool flag7 = this.bllStudent.Update(model3);
										if (flag7)
										{
											bool flag8 = model2 != null;
											if (flag8)
											{
												bool flag9 = model2.ClassTypeCode != "4";
												if (flag9)
												{
													ArrayList arrayList = new ArrayList();
													arrayList.Add(string.Concat(new string[]
													{
														"delete from ecb_TimeTable_stu where StudentId='",
														model3.ID.ToString(),
														"' and TermID='",
														curTerm.ID.ToString(),
														"'"
													}));
													foreach (object obj in dataTable.Rows)
													{
														DataRow dataRow = (DataRow)obj;
														arrayList.Add(string.Format("INSERT INTO [dbo].[ecb_TimeTable_stu] ([Id],[ColumnId],[ColumnPath],[TermID] ,[StudentId],[ClassId],[ClassTypeCode],[SubjectNo],[SubjectType],[TeacherId],[Weekday],[Number],[LastEditTime],PlaceId)  VALUES ('{0}','{1}' ,'{2}','{3}','{4}','{5}','{6}','{7}',{8} ,'{9}',{10},{11},'{12}','{13}')", new object[]
														{
															Guid.NewGuid(),
															model3.ColumnId,
															model3.ColumnPath,
															curTerm.ID,
															model3.ID,
															model2.ID,
															model2.ClassTypeCode,
															dataRow["SubjectCode"].ToString(),
															"''",
															dataRow["TeacherId"].ToString(),
															dataRow["Weekday"].ToString(),
															dataRow["Number"].ToString(),
															DateTime.Now,
															dataRow["PlaceId"].ToString()
														}));
													}
													new ECB.PC.BLL.ecb_TimeTable_stu().AddTranList(arrayList);
												}
											}
											YunEdu.Model.JC_ChangeClass jc_ChangeClass = new YunEdu.Model.JC_ChangeClass();
											jc_ChangeClass.ColumnId = new int?(base.modelAreaUser.ColumnID);
											jc_ChangeClass.ColumnPath = base.modelAreaUser.ColumnPath;
											jc_ChangeClass.CreateDate = new DateTime?(DateTime.Now);
											jc_ChangeClass.CreateUserId = new Guid(base.UserId);
											jc_ChangeClass.FromClassId = fromClassId;
											jc_ChangeClass.ToClassId = guid;
											jc_ChangeClass.UserId = guid3;
											jc_ChangeClass.Reason = reason;
											jc_ChangeClass.TermId = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
											jc_ChangeClass.GradeId = model.ID;
											jc_ChangeClass.SchoolYear = model.SchoolYear;
											this.bllChangeClass.Add(jc_ChangeClass);
										}
										num2++;
									}
								}
								else
								{
									num++;
								}
							}
						}
					}
				}
				string text2 = "{{\"code\":\"{0}\",\"msg\":\"{1}\"}}";
				bool flag10 = num > 0 || num2 == 0;
				if (flag10)
				{
					text2 = string.Format(text2, "error", "调动出现错误！");
				}
				else
				{
					bool flag11 = num2 > 0;
					if (flag11)
					{
						text2 = string.Format(text2, "ok", "调动成功！");
					}
				}
				base.Response.Clear();
				base.Response.Write(text2);
				base.Response.End();
			}
			catch (Exception ex)
			{
				throw;
			}
		}

		// Token: 0x0400064F RID: 1615
		private YunEdu.BLL.JC_TermInfos bllTerm = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04000650 RID: 1616
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000651 RID: 1617
		private ECB.PC.BLL.JC_ClassInfos bllClass = new ECB.PC.BLL.JC_ClassInfos();

		// Token: 0x04000652 RID: 1618
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04000653 RID: 1619
		private YunEdu.BLL.JC_ChangeClass bllChangeClass = new YunEdu.BLL.JC_ChangeClass();

		// Token: 0x04000654 RID: 1620
		protected HtmlForm form1;

		// Token: 0x04000655 RID: 1621
		protected DropDownList ddlGradeFrom;

		// Token: 0x04000656 RID: 1622
		protected DropDownList ddlClassFrom;

		// Token: 0x04000657 RID: 1623
		protected GridView gvFromClass;

		// Token: 0x04000658 RID: 1624
		protected DropDownList ddlGradeTo;

		// Token: 0x04000659 RID: 1625
		protected DropDownList ddlClassTo;

		// Token: 0x0400065A RID: 1626
		protected GridView gvToClass;

		// Token: 0x0400065B RID: 1627
		protected TextBox txtReason;

		// Token: 0x0400065C RID: 1628
		protected HiddenField hidGradeId;

		// Token: 0x0400065D RID: 1629
		protected HiddenField hidClassFromId;

		// Token: 0x0400065E RID: 1630
		protected HiddenField hidClassToId;
	}
}
