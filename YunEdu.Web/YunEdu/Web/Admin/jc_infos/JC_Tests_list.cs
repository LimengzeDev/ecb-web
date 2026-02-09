using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AB RID: 427
	public class JC_Tests_list : AdminCommonJC
	{
		// Token: 0x06000C56 RID: 3158 RVA: 0x0010D938 File Offset: 0x0010BB38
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

		// Token: 0x06000C57 RID: 3159 RVA: 0x0010D9B4 File Offset: 0x0010BBB4
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.BindData(false);
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0010D9F4 File Offset: 0x0010BBF4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvTests.Columns[0].Visible = this.btnDel.Visible;
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				this.gvTests.Columns[1].Visible = false;
			}
			if (this.gvTests.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
			this.ckblistRole.Visible = this.btnWxPush.Visible;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0010DA84 File Offset: 0x0010BC84
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(len(a.SchoolColumnPath)-LEN(REPLACE(a.SchoolColumnPath,'|',''))>2)");
			stringBuilder.AppendFormat("AND(CHARINDEX('{0}|',a.SchoolColumnPath)>0 OR a.SchoolColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.TestName like'%{0}%' or a.Remark like'%{0}%') ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			Guid empty = Guid.Empty;
			if (!string.IsNullOrEmpty(this.hldTest.Value.Trim()))
			{
				stringBuilder.AppendFormat(" and a.ID='{0}'", this.hldTest.Value);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and a.ClassID='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and a.GradeID='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and a.TermID='{0}'", this.Area_Class1.TermId);
			}
			if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.AppendFormat(" and(a.ClassID IN(SELECT ID FROM JC_ClassInfos WHERE TeacherNo='{0}')OR a.ClassID IN(SELECT ClassID FROM JC_Subjects WHERE JC_Subjects.TeacherNo='{0}'AND JC_Subjects.TermID=a.TermID))", base.UserName);
			}
			else if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and a.ClassID IN (select JC_StudentInfos.ClassID from JC_StudentInfos WHERE JC_StudentInfos.ID = '" + base.StudentId + "')", new object[0]);
			}
			return stringBuilder;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x0010DC44 File Offset: 0x0010BE44
		public void BindData(bool firstLoad = false)
		{
			DataSet dataSource = new DataSet();
			string strWhere = this.GetWhere().ToString();
			if (firstLoad)
			{
				strWhere = "";
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Tests a", strWhere, null);
			dataSource = GetRecordByPageOrder.GetList("JC_Tests a left join JC_GradeInfos b on a.GradeID=b.ID left join JC_ClassInfos c on a.ClassID=c.ID left join JC_TermInfos d on a.TermID=d.ID left join Site_Dictionary e on e.DictTypeId=48 and a.PropertyCode=e.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.GradeName,c.ClassName,'[' + d.SchoolYear + ']' + d.TermName TermName,e.DictText PropertyName", strWhere, "a.CreateDate desc", null);
			this.gvTests.DataSource = dataSource;
			this.gvTests.DataBind();
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x0010DCC8 File Offset: 0x0010BEC8
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_Tests_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&act=",
				CodeTable.ActionType.Add.ToString(),
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0010DD60 File Offset: 0x0010BF60
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			new StringBuilder();
			foreach (object obj in this.gvTests.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.bllTestScore.DeleteByTestIdOrClassId(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()), new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex]["ClassID"].ToString()));
					this.bllTest.DeleteByTestIdOrClassId(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()), new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex]["ClassID"].ToString()));
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			else
			{
				base.ClientScript.RegisterStartupScript(base.GetType(), "Success", "<script language=JavaScript>alert('删除成功!');</script>");
			}
			this.BindData(false);
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0010DEF0 File Offset: 0x0010C0F0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0010DEF9 File Offset: 0x0010C0F9
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0010DF04 File Offset: 0x0010C104
		public string GetSchoolName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.BM_Areas model = new YunEdu.BLL.BM_Areas().GetModel(int.Parse(obj.ToString()));
				if (model != null)
				{
					result = model.AreaName;
				}
			}
			return result;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0010DF3C File Offset: 0x0010C13C
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("成绩模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/成绩模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0010DFA8 File Offset: 0x0010C1A8
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (!this.fupScore.HasFile)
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

		// Token: 0x06000C62 RID: 3170 RVA: 0x0010E084 File Offset: 0x0010C284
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
					stringBuilder.Append("<li>成功导入 " + num + "条 学生成绩！</li>");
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

		// Token: 0x06000C63 RID: 3171 RVA: 0x0010E5FC File Offset: 0x0010C7FC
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
					DataSet list2 = new YunEdu.BLL.BM_Areas().GetList(string.Concat(new object[]
					{
						"IsDelete=0 and IsSub=0 and ColumnPath like '",
						base.modelAreaUser.ColumnPath,
						"%' and AreaName='",
						dt.Rows[j]["学校"],
						"'"
					}));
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
								"'"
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

		// Token: 0x06000C64 RID: 3172 RVA: 0x0010F4BC File Offset: 0x0010D6BC
		protected void btnSetRank_Click(object sender, EventArgs e)
		{
			YunEdu.BLL.JC_TestRank jc_TestRank = new YunEdu.BLL.JC_TestRank();
			foreach (object obj in this.gvTests.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid rank = new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString());
					jc_TestRank.SetRank(rank);
				}
			}
			MessageBox.Show(this, "计算排名成功！");
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0010F578 File Offset: 0x0010D778
		protected void btnWxPush_Click(object sender, EventArgs e)
		{
			if (this.ckblistRole.SelectedValue == "")
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择角色推送!');");
				return;
			}
			string value = this.hldTest.Value;
			if (string.IsNullOrEmpty(this.hldTest.Value.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择考试!');");
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.IsNullOrEmpty(this.Area_Class1.ClassId) ? string.Empty : ("AND ClassID='" + this.Area_Class1.ClassId + "'"));
			if (new YunEdu.BLL.JC_TestScores().GetRecordCount("TestID='" + value + "'" + stringBuilder.ToString()) > 0)
			{
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				this.modelTest = this.bllTest.GetModel(new Guid(value));
				string url = string.Concat(new string[]
				{
					HttpContext.Current.Request.Url.Scheme,
					"://",
					HttpContext.Current.Request.Url.Authority,
					"/m/yun/m_TestScore_Show.html?category=yun&testid=",
					value,
					"&classid=",
					this.Area_Class1.ClassId
				});
				DataSet dataSet = new DataSet();
				string url2 = string.Concat(new string[]
				{
					HttpContext.Current.Request.Url.Scheme,
					"://",
					HttpContext.Current.Request.Url.Authority,
					"/m/yun/m_TestScore_yxl.html?category=yun&testid=",
					value,
					"&classid=",
					this.Area_Class1.ClassId
				});
				StringBuilder stringBuilder2 = new StringBuilder();
				if (this.ckblistRole.Items.FindByValue("1").Selected)
				{
					DataSet model = GetRecordByPageOrder.GetModel("JC_Subjects", "distinct TeacherNo", string.Concat(new object[]
					{
						"StatusCode='1'AND TermID='",
						this.modelTest.TermID,
						"'AND ClassID IN(SELECT ClassID FROM JC_Tests WHERE ID='",
						value,
						"'",
						stringBuilder.ToString(),
						")AND TeacherNo NOT IN(SELECT TeacherNo FROM JC_ClassInfos WHERE ID=ClassID)"
					}), null);
					foreach (object obj in model.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder2.Append(dataRow[0] + "|");
					}
				}
				if (this.ckblistRole.Items.FindByValue("2").Selected)
				{
					DataSet model2 = GetRecordByPageOrder.GetModel("JC_ClassInfos", "distinct TeacherNo", string.Concat(new string[]
					{
						"ID IN(SELECT ClassID FROM JC_Tests WHERE ID='",
						value,
						"'",
						stringBuilder.ToString(),
						")"
					}), null);
					foreach (object obj2 in model2.Tables[0].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (stringBuilder2.ToString().IndexOf(dataRow2[0] + "|") == -1)
						{
							stringBuilder2.Append(dataRow2[0] + "|");
						}
					}
				}
				if (stringBuilder2.Length > 0)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = this.modelTest.TestName;
					qyArticlesNews.description = "发布了" + this.modelTest.TestName + "考试成绩。";
					qyArticlesNews.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/myTestScore.png";
					qyArticlesNews.url = url;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.成绩查询, "");
					qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.ToString().Length - 1);
					qySendMessageApi.SendMessage(qyNewsMessage);
					qyArticlesNews.url = url2;
					qyArticlesNews.description = "发布了" + this.modelTest.TestName + "三率表。";
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qySendMessageApi.SendMessage(qyNewsMessage);
				}
				if (this.ckblistRole.Items.FindByValue("3").Selected)
				{
					DataSet model3 = GetRecordByPageOrder.GetModel("JC_TestScores", "distinct UserID", "TestID='" + value + "'" + stringBuilder.ToString(), null);
					int num = 0;
					StringBuilder stringBuilder3 = new StringBuilder();
					string url3 = string.Empty;
					dataSet = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), this.Area_Class1.CurrentColumnId.Value, "ModuleUrl like '%m_TestScore_my.html%'");
					if (dataSet.Tables[0].Rows.Count > 0)
					{
						string text = DESEncrypt.Encrypt(dataSet.Tables[0].Rows[0]["ModuleId"].ToString());
						url3 = string.Concat(new string[]
						{
							HttpContext.Current.Request.Url.Scheme,
							"://",
							HttpContext.Current.Request.Url.Authority,
							dataSet.Tables[0].Rows[0]["ModuleUrl"].ToString(),
							"?MenuId=",
							text,
							"&category=yun&testid=",
							value
						});
					}
					int num2 = 0;
					StringBuilder stringBuilder4 = new StringBuilder();
					string url4 = string.Empty;
					dataSet = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Students.ToString(), this.Area_Class1.CurrentColumnId.Value, "ModuleUrl like '%m_StudyWarning.html%'");
					if (dataSet.Tables[0].Rows.Count > 0)
					{
						string text2 = DESEncrypt.Encrypt(dataSet.Tables[0].Rows[0]["ModuleId"].ToString());
						url4 = string.Concat(new string[]
						{
							HttpContext.Current.Request.Url.Scheme,
							"://",
							HttpContext.Current.Request.Url.Authority,
							dataSet.Tables[0].Rows[0]["ModuleUrl"].ToString(),
							"?MenuId=",
							text2,
							"&category=yun&testid=",
							value
						});
					}
					foreach (object obj3 in model3.Tables[0].Rows)
					{
						DataRow dataRow3 = (DataRow)obj3;
						string text3 = "";
						DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + dataRow3["UserID"] + "'");
						foreach (object obj4 in list.Tables[0].Rows)
						{
							DataRow dataRow4 = (DataRow)obj4;
							text3 = text3 + dataRow4["UserName"] + "|";
						}
						num++;
						stringBuilder3.Append(text3);
						if ((num % 100 == 0 || num == model3.Tables[0].Rows.Count) && stringBuilder3.Length > 0)
						{
							QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
							QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
							qyArticlesNews2.title = this.modelTest.TestName;
							qyArticlesNews2.description = "发布了" + this.modelTest.TestName + "考试成绩。";
							qyArticlesNews2.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/myTestScore.png";
							qyArticlesNews2.url = url3;
							qyNewsMessage2.news.articles.Add(qyArticlesNews2);
							qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.我的档案, "");
							qyNewsMessage2.touser = stringBuilder3.ToString().Substring(0, stringBuilder3.ToString().Length - 1);
							qySendMessageApi.SendMessage(qyNewsMessage2);
							stringBuilder3.Clear();
						}
						StringBuilder stringBuilder5 = new StringBuilder();
						DataSet studyWarningTopTestlit = new YunEdu.BLL.JC_TestScores().GetStudyWarningTopTestlit(this.modelTest.SchoolColumnId.Value, dataRow3["UserID"].ToString(), 3, value);
						if (studyWarningTopTestlit.Tables[0].Rows.Count > 0)
						{
							studyWarningTopTestlit.Tables[0].DefaultView.Sort = "rowid desc";
						}
						foreach (object obj5 in studyWarningTopTestlit.Tables[0].DefaultView.ToTable().Rows)
						{
							DataRow dataRow5 = (DataRow)obj5;
							stringBuilder5.Append("'" + dataRow5["TestID"] + "',");
						}
						if (stringBuilder5.Length > 0)
						{
							stringBuilder5.Remove(stringBuilder5.Length - 1, 1);
						}
						DataTable dataTable = new YunEdu.BLL.JC_TestScores().GetScoresTotalByTestidList(stringBuilder5.ToString(), dataRow3["UserID"].ToString()).Tables[0];
						dataTable.DefaultView.RowFilter = "TestID='" + value + "'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable.DefaultView.RowFilter = "Score > " + dataTable.DefaultView.ToTable().Rows[0]["Score"];
							if (dataTable.DefaultView.Count > 0)
							{
								num2++;
								stringBuilder4.Append(text3);
							}
						}
						if ((num2 % 100 == 0 || num - num2 + num2 == model3.Tables[0].Rows.Count) && stringBuilder4.Length > 0)
						{
							QyNewsMessage qyNewsMessage3 = new QyNewsMessage();
							QyArticlesNews qyArticlesNews3 = new QyArticlesNews();
							qyArticlesNews3.title = "成绩预警";
							qyArticlesNews3.description = "孩子的最近几次考试情况。";
							qyArticlesNews3.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/myTestScore.png";
							qyArticlesNews3.url = url4;
							qyNewsMessage3.news.articles.Add(qyArticlesNews3);
							qyNewsMessage3.agentid = CommonApi.GetAgentId(AgentList.我的档案, "");
							qyNewsMessage3.touser = stringBuilder4.ToString().Substring(0, stringBuilder3.ToString().Length - 1);
							qySendMessageApi.SendMessage(qyNewsMessage3);
							stringBuilder4.Clear();
						}
					}
				}
				MessageBox.Show(this, this.modelTest.TestName + "微信推送成功！");
			}
			else
			{
				MessageBox.Show(this, "推送失败！提示：选择的考试没有成绩.！");
			}
			this.ckblistRole.ClearSelection();
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0011024C File Offset: 0x0010E44C
		protected void btnDxPush_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hldTest.Value.Trim()))
			{
				string value = this.hldTest.Value;
				StringBuilder stringBuilder = new StringBuilder();
				if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
				{
					stringBuilder.AppendFormat(" and ClassID='{0}'", this.Area_Class1.ClassId);
				}
				if (new YunEdu.BLL.JC_TestScores().GetRecordCount("TestID='" + value + "' " + stringBuilder.ToString()) > 0)
				{
					this.modelTest = this.bllTest.GetModel(new Guid(value));
					DataSet model = GetRecordByPageOrder.GetModel("JC_TestScores", "distinct StudentCode,UserID", "TestID='" + value + "' " + stringBuilder.ToString(), null);
					DataTable dataTable = new DataTable();
					dataTable.Columns.Add("Name", typeof(string));
					dataTable.Columns.Add("UserId", typeof(string));
					dataTable.Columns.Add("Phone", typeof(string));
					dataTable.Columns.Add("Content", typeof(string));
					foreach (object obj in model.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						StringBuilder stringBuilder2 = new StringBuilder();
						DataTable dataTable2 = new YunEdu.BLL.JC_TestScores().GetMyScores(this.modelTest.ID.ToString(), dataRow["UserID"].ToString()).Tables[0];
						dataTable2.DefaultView.Sort = "score desc";
						foreach (object obj2 in dataTable2.DefaultView.ToTable().Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							if (dataRow2["subjectName"].ToString() == "总分")
							{
								stringBuilder2.Append(string.Concat(new object[]
								{
									dataRow2["subjectName"],
									":",
									dataRow2["score"],
									" , 班排:",
									dataRow2["classrank"],
									" , 年排:",
									dataRow2["graderank"],
									";"
								}));
							}
							else
							{
								stringBuilder2.Append(string.Concat(new object[]
								{
									dataRow2["subjectName"],
									":",
									dataRow2["score"],
									" , 班排:",
									dataRow2["classrank"],
									" , 年排:",
									dataRow2["graderank"],
									";"
								}));
							}
						}
						DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + dataRow["UserID"] + "'");
						YunEdu.Model.JC_StudentInfos model2 = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(dataRow["UserID"].ToString()));
						if (list.Tables[0].Rows.Count > 0)
						{
							DataRow dataRow3 = dataTable.NewRow();
							dataRow3["Name"] = list.Tables[0].Rows[0]["Name"].ToString();
							dataRow3["UserId"] = list.Tables[0].Rows[0]["UserId"].ToString();
							dataRow3["Phone"] = list.Tables[0].Rows[0]["TelPhone"].ToString();
							dataRow3["Content"] = string.Concat(new object[]
							{
								"尊敬的",
								list.Tables[0].Rows[0]["Name"],
								"，您的孩子",
								model2.StudentName,
								"在",
								this.modelTest.TestName,
								"中成绩如下：",
								stringBuilder2.ToString()
							});
							dataTable.Rows.Add(dataRow3);
						}
						if (model2 != null && !string.IsNullOrEmpty(model2.TelPhone))
						{
							DataRow dataRow4 = dataTable.NewRow();
							dataRow4["Name"] = model2.StudentName;
							dataRow4["UserId"] = model2.ID.ToString();
							dataRow4["Phone"] = model2.TelPhone;
							dataRow4["Content"] = string.Concat(new string[]
							{
								"尊敬的",
								model2.StudentName,
								"，您在",
								this.modelTest.TestName,
								"中成绩如下：",
								stringBuilder2.ToString()
							});
							dataTable.Rows.Add(dataRow4);
						}
					}
					string text = sms_send.PrepareSend(CodeTable.PaymentModule.Score, "考试成绩", base.modelAreaUser, base.UserId, dataTable, false, false);
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
					{
						"<script>viewSmsSend('",
						base.Request.QueryString["MenuId"],
						"','",
						text,
						"');</script>"
					}));
				}
				else
				{
					MessageBox.Show(this, "推送失败！提示：选择的考试没有成绩.！");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('请选择考试!');");
			}
			MessageBox.ResponseScript(this, "$('#divLoading').hide();");
		}

		// Token: 0x04001A54 RID: 6740
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001A55 RID: 6741
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001A56 RID: 6742
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001A57 RID: 6743
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04001A58 RID: 6744
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04001A59 RID: 6745
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001A5A RID: 6746
		private YunEdu.Model.JC_Tests modelTest = new YunEdu.Model.JC_Tests();

		// Token: 0x04001A5B RID: 6747
		private DataSet ds = new DataSet();

		// Token: 0x04001A5C RID: 6748
		protected HtmlForm form1;

		// Token: 0x04001A5D RID: 6749
		protected Panel pnlButtons;

		// Token: 0x04001A5E RID: 6750
		protected Area_Class Area_Class1;

		// Token: 0x04001A5F RID: 6751
		protected TextBox txtAreaName;

		// Token: 0x04001A60 RID: 6752
		protected DropDownList ddlTest;

		// Token: 0x04001A61 RID: 6753
		protected TextBox txtKeywords;

		// Token: 0x04001A62 RID: 6754
		protected Button btnQuery;

		// Token: 0x04001A63 RID: 6755
		protected HiddenField hldTest;

		// Token: 0x04001A64 RID: 6756
		protected Panel pnlPush;

		// Token: 0x04001A65 RID: 6757
		protected CheckBoxList ckblistRole;

		// Token: 0x04001A66 RID: 6758
		protected Button btnWxPush;

		// Token: 0x04001A67 RID: 6759
		protected Button btnDxPush;

		// Token: 0x04001A68 RID: 6760
		protected Panel pnlMb;

		// Token: 0x04001A69 RID: 6761
		protected Button btnDownload;

		// Token: 0x04001A6A RID: 6762
		protected FileUpload fupScore;

		// Token: 0x04001A6B RID: 6763
		protected Button btnImport;

		// Token: 0x04001A6C RID: 6764
		protected Button btnDel;

		// Token: 0x04001A6D RID: 6765
		protected Button btnAdd;

		// Token: 0x04001A6E RID: 6766
		protected Button btnSetRank;

		// Token: 0x04001A6F RID: 6767
		protected GridView gvTests;

		// Token: 0x04001A70 RID: 6768
		protected AspNetPager AspNetPager1;

		// Token: 0x04001A71 RID: 6769
		protected Label lblMessage;
	}
}
