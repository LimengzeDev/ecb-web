using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001A7 RID: 423
	public class JC_TestScores_list : AdminCommonJC
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x0010A2DC File Offset: 0x001084DC
		protected void Page_Load(object sender, EventArgs e)
		{
			this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
			this.Area_Class1.RoleLevel = base.RoleLevel;
			this.Area_Class1.UserName = base.UserName;
			this.Area_Class1.UserId = base.UserId;
			this.Area_Class1.IsTermEnable = true;
			if (!base.IsPostBack)
			{
				base.PreRenderComplete += this.Page_Render;
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0010A358 File Offset: 0x00108558
		protected void Page_Render(object sender, EventArgs e)
		{
			this.OnLoadComplete(e);
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0010A361 File Offset: 0x00108561
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvTestScore.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0010A38C File Offset: 0x0010858C
		public string GetAreaName(int columnId)
		{
			YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(columnId);
			if (model != null)
			{
				return model.AreaName;
			}
			return "";
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0010A3B4 File Offset: 0x001085B4
		public string GetSubjectName(string subjectCode)
		{
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("dictTypeId=28 AND DictValue='" + subjectCode + "'").Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				return dataTable.Rows[0]["DictText"].ToString();
			}
			return "";
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0010A418 File Offset: 0x00108618
		private string GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("(CHARINDEX('{0}|',a.SchoolColumnPath)>0 OR a.SchoolColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtStudentName.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (b.StudentName like '%{0}%' or a.StuInClassNo like '%{0}%' or jt.TestName like '%{0}%')", DataSecurity.FilteSQLStrAll(this.txtStudentName.Text.Trim()));
			}
			if (!string.IsNullOrEmpty(this.txtScores1.Text))
			{
				stringBuilder.Append(" and a.ScoreTotal >= " + this.txtScores1.Text);
			}
			if (!string.IsNullOrEmpty(this.txtScores2.Text))
			{
				stringBuilder.Append(" and a.ScoreTotal <= " + this.txtScores2.Text);
			}
			if (!string.IsNullOrEmpty(this.hidSubject.Value))
			{
				stringBuilder.Append(" and a.SubjectCode = " + this.hidSubject.Value);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.Append(" and jt.TermId='" + this.Area_Class1.TermId + "'");
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and jt.ClassID='{0}' ", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and jt.GradeID='{0}' ", this.Area_Class1.GradeId);
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and jt.ClassID IN (select JC_ClassInfos.id from JC_ClassInfos JOIN JC_StudentInfos ON JC_StudentInfos.ClassID=JC_ClassInfos.ID INNER JOIN JC_FamilyInfos ON JC_FamilyInfos.StudentId=JC_StudentInfos.ID WHERE JC_FamilyInfos.UserId='" + base.UserId + "')", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0010A5EC File Offset: 0x001087EC
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TestScores a inner join JC_StudentInfos b on a.UserID=b.ID JOIN JC_Tests jt ON jt.ID=a.TestID", where, null);
			this.gvTestScore.DataSource = GetRecordByPageOrder.GetList("JC_TestScores a inner join JC_StudentInfos b on a.UserID=b.ID JOIN JC_Tests jt ON jt.ID= a.TestID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.ID,a.TestID,a.UserID,a.SchoolColumnID,b.StudentName,a.StuInClassNo,a.SubjectCode,a.Score1,a.Score2,a.Score3,ScoreType,a.ScoreTotal,case when isnull(a.Score3,'')=''then convert(varchar,a.ScoreTotal) else a.Score3 end score,jt.TestName,a.IsAbsent,a.IsCheat,a.Remark,jt.ClassID,jt.TermId,jt.SchoolYear", where, "jt.TestName,a.StuInClassNo,b.StudentName", null);
			this.gvTestScore.DataBind();
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0010A659 File Offset: 0x00108859
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0010A661 File Offset: 0x00108861
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x0010A66C File Offset: 0x0010886C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_TestScores_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&act=",
				CodeTable.ActionType.Add.ToString(),
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0010A704 File Offset: 0x00108904
		protected void btnDel_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.JC_TestScores jc_TestScores = new YunEdu.BLL.JC_TestScores();
			YunEdu.Model.JC_TestScores jc_TestScores2 = new YunEdu.Model.JC_TestScores();
			new StringBuilder();
			foreach (object obj in this.gvTestScore.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = new Guid(this.gvTestScore.DataKeys[gridViewRow.RowIndex]["ID"].ToString());
					jc_TestScores2 = jc_TestScores.GetModel(id);
					if (jc_TestScores2 != null)
					{
						jc_TestScores.Delete(jc_TestScores2.ID);
					}
				}
			}
			this.BindData();
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0010A7DC File Offset: 0x001089DC
		public string GetSchoolName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				string modelField = GetRecordByPageOrder.GetModelField("JC_TESTS", "SchoolColumnId", "id='" + obj.ToString() + "'");
				result = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(modelField)).AreaName;
			}
			return result;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0010A830 File Offset: 0x00108A30
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("成绩模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/成绩模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0010A89C File Offset: 0x00108A9C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.fupScore.FileName.Length == 0)
				{
					MessageBox.Show(this, "你没有选择导入的Excel文件！");
				}
				else if (Path.GetExtension(this.fupScore.FileName) != ".xls" && Path.GetExtension(this.fupScore.FileName) != ".xlsx")
				{
					MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
				}
				else
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					base.CheckIsHistory(false);
					this.ImportData(excelData);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0010A97C File Offset: 0x00108B7C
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
			if (rowEnumerator.MoveNext())
			{
				HSSFRow hssfrow = (HSSFRow)rowEnumerator.Current;
				for (int i = 0; i < (int)hssfrow.LastCellNum; i++)
				{
					HSSFCell hssfcell = (HSSFCell)hssfrow.GetCell(i);
					if (hssfcell != null)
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
						if (hssfcell2 != null)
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

		// Token: 0x06000C44 RID: 3140 RVA: 0x0010AAC8 File Offset: 0x00108CC8
		private string ImportData(DataTable dt)
		{
			string result;
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (!this.CheckExcel(dt))
				{
					MessageBox.Show(this, "导入失败！");
					result = this.lblMessage.Text;
				}
				else
				{
					int num = 0;
					for (int i = 0; i < dt.Rows.Count; i++)
					{
						if (!string.IsNullOrEmpty(dt.Rows[i]["ClassID"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["SchoolID"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["TestID"].ToString()) && !string.IsNullOrEmpty(dt.Rows[i]["UserID"].ToString()))
						{
							DataSet model = GetRecordByPageOrder.GetModel("JC_Tests JOIN Site_Dictionary ON Site_Dictionary.DictTypeId=28 AND CHARINDEX(','+DictValue+',',','+testsubjectcode+',')>0", "DictText,DictValue", string.Concat(new object[]
							{
								"JC_Tests.ID='",
								dt.Rows[i]["TestID"],
								"' AND JC_Tests.ClassID ='",
								dt.Rows[i]["ClassID"],
								"'"
							}), null);
							YunEdu.Model.JC_TestScores jc_TestScores = new YunEdu.Model.JC_TestScores();
							if (!string.IsNullOrEmpty(dt.Rows[i]["TestID"].ToString()))
							{
								jc_TestScores.TestID = (Guid)dt.Rows[i]["TestID"];
							}
							jc_TestScores.CreateDate = new DateTime?(DateTime.Now);
							jc_TestScores.ClassID = (Guid)dt.Rows[i]["ClassID"];
							if (!string.IsNullOrEmpty(jc_TestScores.TestID.ToString()))
							{
								jc_TestScores.UserID = (Guid)dt.Rows[i]["UserID"];
								jc_TestScores.StudentCode = dt.Rows[i]["StudentCode"].ToString();
								jc_TestScores.SchoolColumnID = new int?((int)dt.Rows[i]["SchoolColumnID"]);
								jc_TestScores.SchoolColumnPath = dt.Rows[i]["SchoolColumnPath"].ToString();
								jc_TestScores.SchoolYear = base.ModelTermInfos(jc_TestScores.SchoolColumnID.ToString()).SchoolYear;
								bool flag = false;
								for (int j = 0; j < model.Tables[0].Rows.Count; j++)
								{
									if (dt.Columns.Contains(model.Tables[0].Rows[j]["DictText"].ToString()))
									{
										jc_TestScores.SubjectCode = model.Tables[0].Rows[j]["DictValue"].ToString();
										string text = dt.Rows[i][model.Tables[0].Rows[j]["DictText"].ToString().Trim()].ToString();
										decimal num2 = 0m;
										if (decimal.TryParse(text, out num2))
										{
											jc_TestScores.ScoreTotal = (jc_TestScores.Score1 = new decimal?(decimal.Parse(text)));
											jc_TestScores.Score2 = new decimal?(0m);
											jc_TestScores.Score3 = string.Empty;
											jc_TestScores.ScoreType = "1";
										}
										else if (!string.IsNullOrEmpty(text))
										{
											jc_TestScores.ScoreTotal = (jc_TestScores.Score1 = (jc_TestScores.Score2 = new decimal?(0m)));
											jc_TestScores.Score3 = text;
											jc_TestScores.ScoreType = "2";
										}
										if (!string.IsNullOrEmpty(text))
										{
											int recordCount = new YunEdu.BLL.JC_TestScores().GetRecordCount(string.Concat(new object[]
											{
												"TestID='",
												dt.Rows[i]["TestID"].ToString(),
												"' and UserID='",
												jc_TestScores.UserID,
												"' and SubjectCode='",
												model.Tables[0].Rows[j]["DictValue"],
												"'"
											}));
											if (recordCount > 0)
											{
												new YunEdu.BLL.JC_TestScores().DeleteByTestIdAndUserId((Guid)dt.Rows[i]["TestID"], jc_TestScores.UserID);
											}
											flag = new YunEdu.BLL.JC_TestScores().Add(jc_TestScores);
										}
									}
								}
								if (flag)
								{
									num++;
								}
							}
						}
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + num + "条 学生成绩！</li>");
					Label label = this.lblMessage;
					label.Text += stringBuilder.ToString();
					result = stringBuilder.ToString();
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			return result;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0010B040 File Offset: 0x00109240
		private bool CheckExcel(DataTable dt)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			string text = string.Empty;
			if (dt.Columns.Contains("学校"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("考试名称"))
			{
				flag4 = true;
			}
			if (dt.Columns.Contains("年级"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("班级"))
			{
				flag5 = true;
			}
			if (dt.Columns.Contains("学籍号"))
			{
				flag6 = true;
			}
			if (dt.Columns.Contains("姓名"))
			{
				flag7 = true;
			}
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 28");
			for (int i = 0; i < list.Tables[0].Rows.Count; i++)
			{
				if (dt.Columns.Contains(list.Tables[0].Rows[i]["DictText"].ToString()))
				{
					flag8 = true;
					break;
				}
			}
			if (!flag2)
			{
				text += "<li>“学校”标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>“考试名称”标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>“年级”标题未找到</li>";
			}
			if (!flag5)
			{
				text += "<li>“班级”标题未找到</li>";
			}
			if (!flag6)
			{
				text += "<li>“学籍号”标题未找到</li>";
			}
			if (!flag7)
			{
				text += "<li>“姓名”标题未找到</li>";
			}
			if (!flag8)
			{
				text += "<li>有关科目的标题未找到</li>";
			}
			if (flag4 && flag5 && flag6 && flag7 && flag8)
			{
				flag = true;
			}
			else
			{
				text += "<li>文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			if (flag)
			{
				dt.Columns.Add("SchoolID", typeof(object));
				dt.Columns.Add("GradeID", typeof(object));
				dt.Columns.Add("GradeCode", typeof(string));
				dt.Columns.Add("ClassID", typeof(object));
				dt.Columns.Add("ClassPropertyCode", typeof(object));
				dt.Columns.Add("TestID", typeof(object));
				dt.Columns.Add("UserID", typeof(object));
				dt.Columns.Add("StudentCode", typeof(object));
				dt.Columns.Add("SchoolColumnID", typeof(int));
				dt.Columns.Add("SchoolColumnPath", typeof(string));
				string text2 = string.Empty;
				for (int j = 0; j < dt.Rows.Count; j++)
				{
					DataSet list2 = new YunEdu.BLL.BM_Areas().GetList("IsDelete=0 and IsSub=0 and AreaName='" + dt.Rows[j]["学校"] + "'");
					if (list2.Tables[0].Rows.Count == 0)
					{
						object obj = text2;
						text2 = string.Concat(new object[]
						{
							obj,
							"<li>导入数据，Excel第 ",
							j + 2,
							" 行的学校：“",
							dt.Rows[j]["学校"],
							"”不存在！</li>"
						});
					}
					else
					{
						DataSet areaInfo = new YunEdu.BLL.BM_Areas().GetAreaInfo(new Guid(base.UserId));
						if (areaInfo.Tables[0].Rows.Count > 0)
						{
							DataSet list3 = new YunEdu.BLL.BM_Areas().GetList(string.Concat(new object[]
							{
								"ColumnPath like '",
								areaInfo.Tables[0].Rows[0]["ColumnPath"],
								"%' and IsSub=0 AND AreaName='",
								dt.Rows[j]["学校"],
								"' "
							}));
							if (list3.Tables[0].Rows.Count == 0)
							{
								object obj2 = text2;
								text2 = string.Concat(new object[]
								{
									obj2,
									"<li>导入数据，Excel第 ",
									j + 2,
									" 行 你没有导入 ",
									dt.Rows[j]["学校"],
									"”成绩的权限！</li>"
								});
							}
							else
							{
								dt.Rows[j]["SchoolID"] = list2.Tables[0].Rows[0]["ColumnID"];
								YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(dt.Rows[j]["SchoolID"].ToString());
								if (jc_TermInfos != null)
								{
									DataSet list4 = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new object[]
									{
										"GradeName='",
										dt.Rows[j]["年级"],
										"' and SchoolColumnID=",
										list2.Tables[0].Rows[0]["ColumnID"],
										" and SchoolYear='",
										jc_TermInfos.SchoolYear,
										"'"
									}));
									if (list4.Tables[0].Rows.Count == 0)
									{
										object obj3 = text2;
										text2 = string.Concat(new object[]
										{
											obj3,
											"<li>导入数据，Excel第 ",
											j + 2,
											" 行 ",
											dt.Rows[j]["学校"],
											" 年级：“",
											dt.Rows[j]["年级"],
											"”不存在！</li>"
										});
									}
									else
									{
										dt.Rows[j]["GradeID"] = list4.Tables[0].Rows[0]["ID"];
										dt.Rows[j]["GradeCode"] = list4.Tables[0].Rows[0]["GradeCode"];
									}
									DataSet list5 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
									{
										"ClassName='",
										dt.Rows[j]["班级"],
										"' and SchoolId='",
										list2.Tables[0].Rows[0]["ColumnID"],
										"' and SchoolYear='",
										jc_TermInfos.SchoolYear,
										"'"
									}), "*", "OrderId");
									if (list5.Tables[0].Rows.Count == 0)
									{
										object obj4 = text2;
										text2 = string.Concat(new object[]
										{
											obj4,
											"<li>导入数据，Excel第 ",
											j + 2,
											" 行 ",
											dt.Rows[j]["学校"],
											" 班级：“",
											dt.Rows[j]["班级"],
											"”不存在！</li>"
										});
									}
									else
									{
										dt.Rows[j]["ClassID"] = list5.Tables[0].Rows[0]["ID"];
										dt.Rows[j]["ClassPropertyCode"] = list5.Tables[0].Rows[0]["ClassPropertyCode"];
									}
									if (list5.Tables[0].Rows.Count > 0)
									{
										DataSet list6 = new YunEdu.BLL.JC_Tests().GetList(string.Concat(new object[]
										{
											" ClassID='",
											list5.Tables[0].Rows[0]["ID"],
											"' and TestName='",
											dt.Rows[j]["考试名称"],
											"'"
										}));
										if (list6.Tables[0].Rows.Count == 0)
										{
											object obj5 = text2;
											text2 = string.Concat(new object[]
											{
												obj5,
												"<li>导入数据，Excel第 ",
												j + 2,
												" 行 ",
												dt.Rows[j]["学校"],
												" ",
												dt.Rows[j]["班级"],
												" 考试：“",
												dt.Rows[j]["考试名称"],
												"”不存在！</li>"
											});
										}
										else
										{
											dt.Rows[j]["TestID"] = list6.Tables[0].Rows[0]["ID"];
										}
										if (dt.Rows[j]["学籍号"].ToString() == "")
										{
											object obj6 = text2;
											text2 = string.Concat(new object[]
											{
												obj6,
												"<li>导入数据，Excel第 ",
												j + 2,
												" 行 学籍号 不能为空！</li>"
											});
										}
										DataSet list7 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
										{
											" ClassID='",
											list5.Tables[0].Rows[0]["ID"],
											"' and StudentName='",
											dt.Rows[j]["姓名"],
											"'"
										}));
										if (list7.Tables[0].Rows.Count == 0)
										{
											object obj7 = text2;
											text2 = string.Concat(new object[]
											{
												obj7,
												"<li>导入数据，Excel第 ",
												j + 2,
												" 行 ",
												dt.Rows[j]["学校"],
												" ",
												dt.Rows[j]["班级"],
												" 学生：“",
												dt.Rows[j]["姓名"],
												"”不存在！</li>"
											});
										}
										else if (list7.Tables[0].Rows.Count == 1)
										{
											dt.Rows[j]["UserID"] = list7.Tables[0].Rows[0]["ID"];
											dt.Rows[j]["StudentCode"] = list7.Tables[0].Rows[0]["StudentCode"];
											dt.Rows[j]["SchoolColumnID"] = list7.Tables[0].Rows[0]["ColumnId"];
											dt.Rows[j]["SchoolColumnPath"] = list7.Tables[0].Rows[0]["ColumnPath"];
										}
										else
										{
											for (int k = 0; k < list7.Tables[0].Rows.Count; k++)
											{
												if (list7.Tables[0].Rows[k]["StudentCode"].ToString() == dt.Rows[j]["学籍号"].ToString())
												{
													dt.Rows[j]["UserID"] = list7.Tables[0].Rows[k]["ID"];
													dt.Rows[j]["StudentCode"] = list7.Tables[0].Rows[0]["StudentCode"];
													dt.Rows[j]["SchoolColumnID"] = list7.Tables[0].Rows[0]["ColumnId"];
													dt.Rows[j]["SchoolColumnPath"] = list7.Tables[0].Rows[0]["ColumnPath"];
												}
											}
										}
									}
								}
								else
								{
									object obj8 = text2;
									text2 = string.Concat(new object[]
									{
										obj8,
										"<li>导入数据，Excel第 ",
										j + 2,
										" 行 ",
										dt.Rows[j]["学校"],
										" 没有当前学期！</li>"
									});
								}
							}
						}
					}
				}
				if (text2 != string.Empty)
				{
					this.lblMessage.Text = text2;
				}
			}
			return flag;
		}

		// Token: 0x04001A17 RID: 6679
		protected HtmlForm form1;

		// Token: 0x04001A18 RID: 6680
		protected Panel pnlButtons;

		// Token: 0x04001A19 RID: 6681
		protected Button btnOpen;

		// Token: 0x04001A1A RID: 6682
		protected Button btnDel;

		// Token: 0x04001A1B RID: 6683
		protected Button btnAdd;

		// Token: 0x04001A1C RID: 6684
		protected Panel pnlMb;

		// Token: 0x04001A1D RID: 6685
		protected Button btnDownload;

		// Token: 0x04001A1E RID: 6686
		protected FileUpload fupScore;

		// Token: 0x04001A1F RID: 6687
		protected Button btnImport;

		// Token: 0x04001A20 RID: 6688
		protected Panel pnlSearch;

		// Token: 0x04001A21 RID: 6689
		protected Area_Class Area_Class1;

		// Token: 0x04001A22 RID: 6690
		protected DropDownList ddlSubject;

		// Token: 0x04001A23 RID: 6691
		protected HiddenField hidSubject;

		// Token: 0x04001A24 RID: 6692
		protected TextBox txtStudentName;

		// Token: 0x04001A25 RID: 6693
		protected TextBox txtScores1;

		// Token: 0x04001A26 RID: 6694
		protected TextBox txtScores2;

		// Token: 0x04001A27 RID: 6695
		protected Button btnQuery;

		// Token: 0x04001A28 RID: 6696
		protected GridView gvTestScore;

		// Token: 0x04001A29 RID: 6697
		protected Panel pnlAdmin;

		// Token: 0x04001A2A RID: 6698
		protected AspNetPager AspNetPager1;

		// Token: 0x04001A2B RID: 6699
		protected Label lblMessage;
	}
}
