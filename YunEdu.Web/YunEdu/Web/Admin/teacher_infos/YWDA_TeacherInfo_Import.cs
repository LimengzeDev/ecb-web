using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.teacher_infos
{
	// Token: 0x020000DD RID: 221
	public class YWDA_TeacherInfo_Import : AdminCommonJC
	{
		// Token: 0x0600060D RID: 1549 RVA: 0x00083FE0 File Offset: 0x000821E0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DropDownListBind();
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00083FF0 File Offset: 0x000821F0
		private void DropDownListBind()
		{
			this.ddlProject.DataSource = this.bllProject.GetList("ParentId=0 AND IsAuto=0 ").Tables[0];
			this.ddlProject.DataTextField = "Name";
			this.ddlProject.DataValueField = "ID";
			this.ddlProject.DataBind();
			this.ddlTerm.DataSource = GetRecordByPageOrder.GetModel("JC_TermInfos", "ID,CASE WHEN IsCurrentTerm=1 THEN '=='+SchoolYear+' '+TermName+'=='ELSE SchoolYear+' '+TermName END Name", "SchoolColumnId=" + base.modelAreaUser.ColumnID + " ORDER BY CASE WHEN IsCurrentTerm=1 THEN'9'ELSE SchoolYear END DESC,EndDate DESC", null).Tables[0];
			this.ddlTerm.DataTextField = "Name";
			this.ddlTerm.DataValueField = "ID";
			this.ddlTerm.DataBind();
			DataTable dataTable = new YunEdu.BLL.JC_TermInfos().GetCurrentTerm(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				this.ddlTerm.SelectedValue = dataTable.Rows[0]["ID"].ToString();
				DateTime t = (DateTime)dataTable.Rows[0]["BeginDate"];
				DateTime t2 = (DateTime)dataTable.Rows[0]["EndDate"];
				while (t < t2)
				{
					this.ddlMonth.Items.Add(new ListItem(t.Month + "月", t.ToString("yyyy-MM-dd")));
					t = t.AddMonths(1);
				}
				this.ddlMonth.Items.Insert(0, new ListItem("==月份==", ""));
			}
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x000841C4 File Offset: 0x000823C4
		protected void ddlTerm_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.ddlMonth.Items.Clear();
			this.ddlMonth.Items.Add(new ListItem("==月份==", ""));
			if (!string.IsNullOrEmpty(this.ddlTerm.SelectedValue))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(this.ddlTerm.SelectedValue));
				if (model != null)
				{
					while (model.BeginDate < model.EndDate)
					{
						this.ddlMonth.Items.Add(new ListItem(model.BeginDate.Month + "月", model.BeginDate.ToString("yyyy-MM-dd")));
						model.BeginDate = model.BeginDate.AddMonths(1);
					}
				}
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x000842A4 File Offset: 0x000824A4
		protected void btnTemplace_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ddlProject.SelectedValue))
			{
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				ISheet sheet = hssfworkbook.CreateSheet("Sheet1");
				IRow row = sheet.CreateRow(0);
				row.CreateCell(0).SetCellValue("教师姓名");
				row.CreateCell(1).SetCellValue("教师身份证");
				sheet.SetColumnWidth(0, 2500);
				sheet.SetColumnWidth(1, 5000);
				foreach (object obj in this.bllProject.GetList("IsAuto=0 AND ParentId=" + this.ddlProject.SelectedValue).Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = dataRow["Name"].ToString();
					row.CreateCell(row.Cells.Count).SetCellValue(text);
					sheet.SetColumnWidth(row.Cells.Count - 1, 500 * text.Length);
				}
				if (row.Cells.Count == 2)
				{
					row.CreateCell(row.Cells.Count).SetCellValue(this.ddlProject.SelectedItem.Text);
					sheet.SetColumnWidth(2, 500 * this.ddlProject.SelectedItem.Text.Length);
				}
				MemoryStream memoryStream = new MemoryStream();
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(this.ddlProject.SelectedItem.Text + "模板.xls"));
				base.Response.BinaryWrite(memoryStream.ToArray());
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00084490 File Offset: 0x00082690
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrEmpty(this.ddlProject.SelectedValue))
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择导入的项目!\", { title: \"导入提示\" });");
				}
				else if ((this.modelProject = this.bllProject.GetModel(int.Parse(this.ddlProject.SelectedValue))) == null)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"您选择的项目不存在!\", { title: \"导入提示\" });");
				}
				else if (string.IsNullOrEmpty(this.ddlTerm.SelectedValue))
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择导入的学期!\", { title: \"导入提示\" });");
				}
				else if ((this.modelTermInfo = new YunEdu.BLL.JC_TermInfos().GetModel(Guid.Parse(this.ddlTerm.SelectedValue))) == null)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"您选择的学期不存在!\", { title: \"导入提示\" });");
				}
				else if (this.ddlMonth.Visible && string.IsNullOrEmpty(this.ddlMonth.SelectedValue))
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择导入的月份!\", { title: \"导入提示\" });");
				}
				else if (!this.fuFile.HasFile)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"你没有选择导入的Excel文件!\", { title: \"导入提示\" });");
				}
				else if (!"application/vnd.ms-excel,application/vnd.openxmlformats-officedocument.spreadsheetml.sheet".Contains(this.fuFile.PostedFile.ContentType))
				{
					MessageBox.ResponseScript(this, "layer.alert('请选择Excel格式\"*.xls\"的文件!', { title: \"导入提示\" });");
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fuFile, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					if (!excelData.Columns.Contains("教师姓名"))
					{
						stringBuilder.Append("<li>模板未找到【教师姓名】列</li>");
					}
					if (!excelData.Columns.Contains("教师身份证"))
					{
						stringBuilder.Append("<li>模板未找到【教师身份证】列</li>");
					}
					DataTable dataTable = this.bllProject.GetList("IsAuto=0 AND ParentId=" + this.modelProject.ID).Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (!excelData.Columns.Contains(dataRow["Name"].ToString()))
						{
							stringBuilder.Append("<li>模板未找到【" + dataRow["Name"] + "】列</li>");
						}
					}
					if (dataTable.Rows.Count == 0 && !excelData.Columns.Contains(this.modelProject.Name))
					{
						stringBuilder.Append("<li>模板未找到【" + this.modelProject.Name + "】列</li>");
					}
					DateTime dateTime = new DateTime(1900, 1, 1);
					if (this.ddlMonth.Visible)
					{
						dateTime = DateTime.Parse(this.ddlMonth.SelectedValue);
						if (this.bllInfo.GetRecordCount("*", string.Concat(new object[]
						{
							"(ProjectId=",
							this.modelProject.ID,
							" OR ProjectId IN(SELECT ID FROM YWDA_Project WHERE ParentId=",
							this.modelProject.ID,
							"))AND TermId='",
							this.modelTermInfo.ID,
							"'AND RecordDate='1900-01-01'"
						})) > 0)
						{
							stringBuilder.Append("<li>【" + this.ddlProject.SelectedItem.Text + "】已存在按学期导入的数据!</li>");
						}
					}
					else if (this.bllInfo.GetRecordCount("*", string.Concat(new object[]
					{
						"(ProjectId=",
						this.modelProject.ID,
						" OR ProjectId IN(SELECT ID FROM YWDA_Project WHERE ParentId=",
						this.modelProject.ID,
						"))AND TermId='",
						this.modelTermInfo.ID,
						"'AND RecordDate!='1900-01-01'"
					})) > 0)
					{
						stringBuilder.Append("<li>【" + this.ddlProject.SelectedItem.Text + "】已存在按月份导入的数据!</li>");
					}
					if (stringBuilder.ToString().Length == 0)
					{
						int num = 1;
						List<string> list = new List<string>();
						DataTable dataTable2 = new DataTable();
						DataTable dataTable3 = this.bllProject.GetList("ColumnId=" + this.modelTermInfo.SchoolColumnId + " AND Name IN('评教评学情况')AND IsAuto=1").Tables[0];
						DataTable dataTable4 = this.bllProject.GetList("ColumnId=" + this.modelTermInfo.SchoolColumnId + " AND ParentId=(SELECT ID FROM YWDA_Project WHERE Name='教学成绩表')AND IsAuto=1").Tables[0];
						foreach (object obj2 in excelData.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							num++;
							if (string.IsNullOrEmpty(dataRow2["教师身份证"].ToString()))
							{
								stringBuilder.Append("<li>Excel第" + num + "行【教师身份证】不能为空!</li>");
							}
							else if ((dataTable2 = new YunEdu.BLL.UserInfos().GetList(string.Concat(new object[]
							{
								"ColumnId=",
								this.modelTermInfo.SchoolColumnId,
								" AND NewCardId='",
								dataRow2["教师身份证"],
								"'"
							})).Tables[0]).Rows.Count == 0)
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>Excel第",
									num,
									"行【教师身份证】未找到教师 ",
									dataRow2["教师姓名"],
									"</li>"
								}));
							}
							else
							{
								Guid guid = Guid.NewGuid();
								ArrayList arrayList = new ArrayList();
								YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
								if (jc_TermInfos != null && jc_TermInfos.ID == this.modelTermInfo.ID)
								{
									dataTable3.DefaultView.RowFilter = "Name='评教评学情况'";
									if (dataTable3.DefaultView.Count > 0)
									{
										DataTable dataTable5 = dataTable3.DefaultView.ToTable();
										int count = GetRecordByPageOrder.GetCount("jspj_survey_detail", string.Concat(new object[]
										{
											"SurveyId IN(SELECT Id FROM jspj_survey WHERE SchoolColumnId=",
											this.modelTermInfo.SchoolColumnId,
											" AND TermId='",
											this.modelTermInfo.ID,
											"')AND TeacherUserId='",
											dataTable2.Rows[0]["UserID"],
											"' AND Score>=60"
										}), null);
										int count2 = GetRecordByPageOrder.GetCount("jspj_survey_detail", string.Concat(new object[]
										{
											"SurveyId IN(SELECT Id FROM jspj_survey WHERE SchoolColumnId=",
											this.modelTermInfo.SchoolColumnId,
											" AND TermId='",
											this.modelTermInfo.ID,
											"')AND TeacherUserId='",
											dataTable2.Rows[0]["UserID"],
											"' AND Score<60"
										}), null);
										if (count + count2 != 0)
										{
											int num2 = int.Parse((decimal.Parse(count.ToString()) / (count + count2) * 100m).ToString("0"));
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND TermId='{2}'AND UserId='{3}'", new object[]
											{
												this.modelTermInfo.SchoolColumnId,
												dataTable5.Rows[0]["ID"],
												this.modelTermInfo.ID,
												dataTable2.Rows[0]["UserID"]
											}));
											arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
											{
												dataTable5.Rows[0]["ID"],
												string.Concat(new object[]
												{
													num2,
													"%满意, ",
													100 - num2,
													"%不满意"
												}),
												Guid.NewGuid(),
												dataTable2.Rows[0]["UserID"],
												dataTable2.Rows[0]["TName"],
												dateTime,
												this.modelTermInfo.SchoolColumnId,
												this.modelTermInfo.SchoolColumnPath,
												this.modelTermInfo.ID,
												base.UserId,
												DateTime.Now
											}));
										}
									}
									if (this.modelProject.Name == "周课时工作量")
									{
										string str = "#ksgzl1" + DateTime.Now.ToString("ssfff");
										string text = "#ksgzl2" + DateTime.Now.ToString("ssfff");
										string text2 = "#ksgzl3" + DateTime.Now.ToString("ssfff");
										StringBuilder stringBuilder2 = new StringBuilder();
										stringBuilder2.AppendLine("DECLARE @ColumnId INT set @ColumnId=" + this.modelTermInfo.SchoolColumnId);
										stringBuilder2.AppendLine("DECLARE @TermId UNIQUEIDENTIFIER SET @TermId='" + this.modelTermInfo.ID + "'");
										stringBuilder2.AppendLine();
										stringBuilder2.AppendLine("SELECT ClassID,SubjectCode INTO " + str + " FROM JC_Subjects");
										stringBuilder2.AppendLine("WHERE TeacherNo='" + dataTable2.Rows[0]["UserNo"] + "'AND StatusCode='1'AND ColumnId=@ColumnId AND TermID=@TermId");
										stringBuilder2.AppendLine();
										stringBuilder2.AppendLine("SELECT ClassID,Weekday,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class1=SubjectCode)class1,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class2=SubjectCode)class2,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class3=SubjectCode)class3,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class4=SubjectCode)class4,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class5=SubjectCode)class5,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class6=SubjectCode)class6,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class7=SubjectCode)class7,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class8=SubjectCode)class8,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class9=SubjectCode)class9,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class10=SubjectCode)class10,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class11=SubjectCode)class11,");
										stringBuilder2.AppendLine("(SELECT COUNT(0) FROM " + str + " a WHERE a.ClassID=JC_Timetable.ClassID AND Class12=SubjectCode)class12");
										stringBuilder2.AppendLine("INTO " + text + "  FROM JC_Timetable WHERE SchoolColumnID=@ColumnId AND TermID=@TermId");
										stringBuilder2.AppendLine("DROP TABLE " + str);
										stringBuilder2.AppendLine();
										stringBuilder2.AppendLine("SELECT Weekday,(SUM(class1) + SUM(class2) + SUM(class3) + SUM(class4)+SUM(class5)+SUM(class6)+SUM(class7)+SUM(class8)+SUM(class9)+SUM(class10)+SUM(class11)+SUM(class12))ks");
										stringBuilder2.AppendLine("INTO " + text2 + " FROM " + text);
										stringBuilder2.AppendLine("GROUP BY Weekday DROP TABLE " + text);
										stringBuilder2.AppendLine();
										stringBuilder2.AppendLine("SELECT * FROM " + text2 + " PIVOT(max(ks) FOR Weekday IN([1],[2],[3],[4],[5],[6],[7]))a DROP TABLE " + text2);
										DataTable dataTable6 = DbHelperSQL.Query(stringBuilder2.ToString(), null).Tables[0];
										if (dataTable6.Rows.Count > 0)
										{
											int num3 = int.Parse(dataTable6.Rows[0]["1"].ToString()) + int.Parse(dataTable6.Rows[0]["2"].ToString()) + int.Parse(dataTable6.Rows[0]["3"].ToString()) + int.Parse(dataTable6.Rows[0]["4"].ToString()) + int.Parse(dataTable6.Rows[0]["5"].ToString()) + int.Parse(dataTable6.Rows[0]["6"].ToString()) + int.Parse(dataTable6.Rows[0]["7"].ToString());
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND CONVERT(VARCHAR(7),RecordDate,120)='{2}'AND UserId='{3}'", new object[]
											{
												this.modelTermInfo.SchoolColumnId,
												this.modelProject.ID,
												dateTime.ToString("yyyy-MM"),
												dataTable2.Rows[0]["UserID"]
											}));
											arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
											{
												this.modelProject.ID,
												num3,
												guid,
												dataTable2.Rows[0]["UserID"],
												dataTable2.Rows[0]["TName"],
												dateTime,
												this.modelTermInfo.SchoolColumnId,
												this.modelTermInfo.SchoolColumnPath,
												this.modelTermInfo.ID,
												base.UserId,
												DateTime.Now
											}));
										}
									}
									if (dataTable4.Rows.Count > 0)
									{
										string str2 = " #kscjclassinfo" + DateTime.Now.ToString("mmssfff");
										StringBuilder stringBuilder3 = new StringBuilder();
										stringBuilder3.AppendLine("SELECT DISTINCT ClassID,ClassName,ColumnId,JC_Subjects.TermID,ClassTypeCode,SubjectCode,");
										stringBuilder3.AppendLine("(SELECT COUNT(0)FROM JC_ClassInfos a WHERE a.GradeId=JC_ClassInfos.GradeId AND a.ClassTypeCode=ClassTypeCode)typeclasscount,");
										stringBuilder3.AppendLine("site_b.DictText SubjectName,site_a.DictText TypeName,JC_Subjects.GradeId,JC_GradeInfos.OrderId gradeOrder,");
										stringBuilder3.AppendLine("JC_ClassInfos.OrderId classOrder,(CASE WHEN ISNUMERIC(SubjectCode)=1 THEN SubjectCode ELSE 99 END)subjectOrder");
										stringBuilder3.AppendLine("INTO " + str2 + " FROM Site_Dictionary site_b");
										stringBuilder3.AppendLine("INNER JOIN JC_Subjects ON site_b.DictTypeId=28 AND site_b.DictValue=SubjectCode AND StatusCode='1'");
										stringBuilder3.AppendLine("INNER JOIN JC_ClassInfos ON ClassID=JC_ClassInfos.ID AND JC_Subjects.ColumnId=JC_ClassInfos.SchoolId");
										stringBuilder3.AppendLine("INNER JOIN JC_GradeInfos ON JC_ClassInfos.GradeId=dbo.JC_GradeInfos.ID");
										stringBuilder3.AppendLine("INNER JOIN Site_Dictionary site_a ON site_a.DictTypeId = (SELECT DictTypeId FROM Site_DictType WHERE DictTypeNo='C2') AND site_a.DictValue=ClassTypeCode");
										stringBuilder3.AppendLine(string.Concat(new object[]
										{
											"WHERE JC_Subjects.TeacherNo='",
											dataTable2.Rows[0]["UserNo"],
											"'AND JC_Subjects.TermID='",
											this.modelTermInfo.ID,
											"'AND ColumnId=",
											this.modelTermInfo.SchoolColumnId
										}));
										stringBuilder3.AppendLine();
										stringBuilder3.AppendLine("SELECT ClassName'任教班级',SubjectName'任教学科',TypeName'班级种类',typeclasscount'同类班数',AVG(ScoreTotal)'成绩',a.SubjectCode,ClassTypeCode,a.GradeID,a.ClassID FROM " + str2 + " a");
										stringBuilder3.AppendLine("LEFT JOIN  JC_TestScores ON a.ClassID=JC_TestScores.ClassID AND a.SubjectCode=JC_TestScores.SubjectCode AND a.ColumnId=JC_TestScores.SchoolColumnID");
										stringBuilder3.AppendLine("LEFT JOIN JC_Tests ON JC_Tests.ClassID=JC_TestScores.ClassID AND JC_Tests.ID=JC_TestScores.TestID AND JC_Tests.SchoolColumnId=JC_TestScores.SchoolColumnID AND a.TermID=dbo.JC_Tests.TermID AND TypeCode=2");
										stringBuilder3.AppendLine("GROUP BY SubjectName,ClassName,TypeName,typeclasscount,a.SubjectCode,ClassTypeCode,a.GradeID,a.ClassID,gradeOrder,classOrder,subjectOrder");
										stringBuilder3.AppendLine("ORDER BY gradeOrder,classOrder,subjectOrder");
										stringBuilder3.AppendLine("DROP TABLE " + str2);
										DataTable dataTable7 = DbHelperSQL.Query(stringBuilder3.ToString(), null).Tables[0];
										List<string> list2 = new List<string>();
										DateTime dateTime2 = DateTime.Now;
										foreach (object obj3 in dataTable7.Rows)
										{
											DataRow dataRow3 = (DataRow)obj3;
											StringBuilder stringBuilder4 = new StringBuilder();
											stringBuilder4.AppendLine("SELECT ROW_NUMBER()OVER(ORDER BY AVG(ScoreTotal)desc)rowid,JC_Tests.ClassID FROM JC_TestScores");
											stringBuilder4.AppendLine("INNER JOIN JC_ClassInfos ON JC_ClassInfos.ID=ClassID");
											stringBuilder4.AppendLine("INNER JOIN JC_Tests ON JC_Tests.ClassID=JC_TestScores.ClassID AND TypeCode=2 AND JC_TestScores.SchoolColumnID=JC_TestScores.SchoolColumnID");
											stringBuilder4.AppendLine(string.Concat(new object[]
											{
												"WHERE SubjectCode='",
												dataRow3["SubjectCode"],
												"'AND ClassTypeCode='",
												dataRow3["ClassTypeCode"],
												"'AND JC_Tests.GradeId='",
												dataRow3["GradeID"],
												"'"
											}));
											stringBuilder4.AppendLine("GROUP BY JC_Tests.ClassID");
											DataTable dataTable8 = DbHelperSQL.Query(stringBuilder4.ToString(), null).Tables[0];
											Guid guid2 = Guid.NewGuid();
											foreach (object obj4 in dataTable4.Rows)
											{
												DataRow dataRow4 = (DataRow)obj4;
												if (!list2.Contains(dataTable2.Rows[0]["NewCardId"].ToString()))
												{
													arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND TermId='{2}'AND UserId='{3}'", new object[]
													{
														this.modelTermInfo.SchoolColumnId,
														dataRow4["ID"],
														this.modelTermInfo.ID,
														dataTable2.Rows[0]["UserID"]
													}));
												}
												if (dataRow4["Name"].ToString() == "同类班级名次" && dataTable8.Rows.Count > 0)
												{
													arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
													{
														dataRow4["ID"],
														dataTable8.Rows[0]["rowid"],
														guid2,
														dataTable2.Rows[0]["UserID"],
														dataTable2.Rows[0]["TName"],
														dateTime,
														this.modelTermInfo.SchoolColumnId,
														this.modelTermInfo.SchoolColumnPath,
														this.modelTermInfo.ID,
														base.UserId,
														dateTime2.ToString("yyyy-MM-dd hh:mm:ss.fff")
													}));
												}
												else if (dataRow4["Name"].ToString() != "同类班级名次" && !string.IsNullOrEmpty(dataRow3[dataRow4["Name"].ToString()].ToString()))
												{
													arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
													{
														dataRow4["ID"],
														dataRow3[dataRow4["Name"].ToString()],
														guid2,
														dataTable2.Rows[0]["UserID"],
														dataTable2.Rows[0]["TName"],
														dateTime,
														this.modelTermInfo.SchoolColumnId,
														this.modelTermInfo.SchoolColumnPath,
														this.modelTermInfo.ID,
														base.UserId,
														dateTime2.ToString("yyyy-MM-dd hh:mm:ss.fff")
													}));
												}
											}
											dateTime2 = dateTime2.AddMilliseconds(10.0);
											list2.Add(dataTable2.Rows[0]["NewCardId"].ToString());
										}
									}
								}
								foreach (object obj5 in dataTable.Rows)
								{
									DataRow dataRow5 = (DataRow)obj5;
									decimal num4 = 0m;
									if ("早读,早读病假,早读公假,早读事假,早读缺勤,晚自习,晚自习病假,晚自习公假,晚自习事假,晚自习缺勤".Contains(dataRow5["Name"].ToString()) && !decimal.TryParse(dataRow2[dataRow5["Name"].ToString()].ToString(), out num4))
									{
										dataRow2[dataRow5["Name"].ToString()] = num4;
									}
									if (string.IsNullOrEmpty(dataRow2[dataRow5["Name"].ToString()].ToString()))
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>Excel第",
											num,
											"行【",
											dataRow5["Name"],
											"】不能为空!</li>"
										}));
									}
									else if ("折合课时工作量,集体备课,教研活动次数,听课节数B".Contains(dataRow5["Name"].ToString()) && !decimal.TryParse(dataRow2[dataRow5["Name"].ToString()].ToString(), out num4))
									{
										stringBuilder.Append(string.Concat(new object[]
										{
											"<li>Excel第",
											num,
											"行【",
											dataRow5["Name"],
											"】内容格式错误!</li>"
										}));
									}
									else
									{
										if (this.ddlMonth.Visible)
										{
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND CONVERT(VARCHAR(7),RecordDate,120)='{2}'AND UserId='{3}'", new object[]
											{
												base.modelAreaUser.ColumnID,
												dataRow5["ID"],
												dateTime.ToString("yyyy-MM"),
												dataTable2.Rows[0]["UserID"]
											}));
										}
										else
										{
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND TermId='{2}'AND UserId='{3}'", new object[]
											{
												this.modelTermInfo.SchoolColumnId,
												dataRow5["ID"],
												this.modelTermInfo.ID,
												dataTable2.Rows[0]["UserID"]
											}));
										}
										arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
										{
											dataRow5["ID"],
											dataRow2[dataRow5["Name"].ToString()],
											guid,
											dataTable2.Rows[0]["UserID"],
											dataTable2.Rows[0]["TName"],
											dateTime,
											this.modelTermInfo.SchoolColumnId,
											this.modelTermInfo.SchoolColumnPath,
											this.modelTermInfo.ID,
											base.UserId,
											DateTime.Now
										}));
									}
								}
								if (dataTable.Rows.Count == 0 && this.bllProject.GetRecordCount("") > 0)
								{
									if (!list.Contains(dataTable2.Rows[0]["NewCardId"].ToString()))
									{
										if (this.ddlMonth.Visible)
										{
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND CONVERT(VARCHAR(7),RecordDate,120)='{2}'AND UserId='{3}'", new object[]
											{
												this.modelTermInfo.SchoolColumnId,
												this.modelProject.ID,
												dateTime.ToString("yyyy-MM"),
												dataTable2.Rows[0]["UserID"]
											}));
										}
										else
										{
											arrayList.Add(string.Format("DELETE YWDA_Info WHERE ColumnId={0} AND ProjectId={1} AND TermId='{2}'AND UserId='{3}'", new object[]
											{
												this.modelTermInfo.SchoolColumnId,
												this.modelProject.ID,
												this.modelTermInfo.ID,
												dataTable2.Rows[0]["UserID"]
											}));
										}
									}
									arrayList.Add(string.Format("INSERT YWDA_Info VALUES(NEWID(),{0},'{1}','{2}','{3}','{4}','{5}',{6},'{7}','{8}','{9}','{10}')", new object[]
									{
										this.modelProject.ID,
										dataRow2[this.ddlProject.SelectedItem.Text],
										guid,
										dataTable2.Rows[0]["UserID"],
										dataTable2.Rows[0]["TName"],
										dateTime,
										this.modelTermInfo.SchoolColumnId,
										this.modelTermInfo.SchoolColumnPath,
										this.modelTermInfo.ID,
										base.UserId,
										DateTime.Now
									}));
								}
								if (DbHelperSQL.ExecuteSqlTran(arrayList, null) > 0)
								{
									list.Add(dataTable2.Rows[0]["NewCardId"].ToString());
								}
							}
						}
						stringBuilder.Append("<li>导入成功：" + list.Count + "条教师数</li>");
					}
					this.lblMsg.Text = stringBuilder.ToString();
					MessageBox.ResponseScript(this, "layer.closeAll('loading');");
				}
			}
			catch (Exception ex)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"" + ex.Message + "\", { icon: 2, title: \"系统异常\" });");
			}
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00086028 File Offset: 0x00084228
		protected void rbtnSelect_SelectedIndexChanged(object sender, EventArgs e)
		{
			string selectedValue;
			if ((selectedValue = this.rbtnSelect.SelectedValue) != null)
			{
				if (selectedValue == "term")
				{
					this.ddlMonth.Visible = false;
					this.ddlTerm.AutoPostBack = false;
					return;
				}
				if (!(selectedValue == "month"))
				{
					return;
				}
				this.ddlMonth.Visible = true;
				this.ddlTerm.AutoPostBack = true;
			}
		}

		// Token: 0x04000C27 RID: 3111
		private YunEdu.Model.YWDA_Project modelProject = new YunEdu.Model.YWDA_Project();

		// Token: 0x04000C28 RID: 3112
		private YunEdu.BLL.YWDA_Project bllProject = new YunEdu.BLL.YWDA_Project();

		// Token: 0x04000C29 RID: 3113
		private YunEdu.BLL.YWDA_Info bllInfo = new YunEdu.BLL.YWDA_Info();

		// Token: 0x04000C2A RID: 3114
		private YunEdu.Model.JC_TermInfos modelTermInfo = new YunEdu.Model.JC_TermInfos();

		// Token: 0x04000C2B RID: 3115
		protected HtmlForm form1;

		// Token: 0x04000C2C RID: 3116
		protected DropDownList ddlProject;

		// Token: 0x04000C2D RID: 3117
		protected RadioButtonList rbtnSelect;

		// Token: 0x04000C2E RID: 3118
		protected DropDownList ddlTerm;

		// Token: 0x04000C2F RID: 3119
		protected DropDownList ddlMonth;

		// Token: 0x04000C30 RID: 3120
		protected Button btnTemplace;

		// Token: 0x04000C31 RID: 3121
		protected FileUpload fuFile;

		// Token: 0x04000C32 RID: 3122
		protected Button btnImport;

		// Token: 0x04000C33 RID: 3123
		protected Label lblMsg;
	}
}
