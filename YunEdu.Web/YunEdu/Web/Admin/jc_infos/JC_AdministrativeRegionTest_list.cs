using System;
using System.Collections;
using System.Data;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.DBUtility;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020000D0 RID: 208
	public class JC_AdministrativeRegionTest_list : AdminCommonJC
	{
		// Token: 0x060005AD RID: 1453 RVA: 0x0007DD85 File Offset: 0x0007BF85
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.BindData(false);
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0007DD9C File Offset: 0x0007BF9C
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnlId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidColumnlId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidColumnlId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidColumnlId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择县区", "", false);
			if (array.Length == 1)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				this.chbOption.Visible = true;
				return;
			}
			if (array.Length == 2)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				this.chbOption.Visible = true;
				return;
			}
			if (array.Length > 2)
			{
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.chbOption.Visible = false;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0007DFD4 File Offset: 0x0007C1D4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvTests.Columns[0].Visible = (this.chkAll1.Visible = this.btnDel.Visible);
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0007E018 File Offset: 0x0007C218
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(len(SchoolColumnPath)-LEN(REPLACE(SchoolColumnPath,'|',''))<=2)");
			if (base.modelAreaUser.ColumnDepth > 3)
			{
				stringBuilder.Append("and(JC_Tests.ID in(SELECT TestID FROM JC_TestScores INNER JOIN jc_studentinfos ON jc_studentinfos.id=JC_TestScores.UserID AND jc_studentinfos.ColumnId='" + base.modelAreaUser.ColumnID + "'AND JC_TestScores.TestID=JC_Tests.ID ))");
			}
			else
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"and(SchoolColumnID=",
					base.modelAreaUser.ColumnID,
					" or SchoolColumnPath like '",
					base.modelAreaUser.ColumnPath,
					"%')"
				}));
				if (!string.IsNullOrEmpty(this.hidColumnlId.Value))
				{
					if (this.chbOption.Checked)
					{
						stringBuilder.AppendFormat(" and SchoolColumnPath like '{0}%' ", this.bllArea.GetModel(int.Parse(this.hidColumnlId.Value)).ColumnPath);
					}
					else
					{
						stringBuilder.AppendFormat(" and SchoolColumnID={0} ", this.hidColumnlId.Value);
					}
				}
			}
			if (!string.IsNullOrEmpty(this.txtKeyword.Text.Trim()))
			{
				stringBuilder.AppendFormat(" and (TestName like'%{0}%'or Remark like'%{0}%')", DataSecurity.FilteSQLStrAll(this.txtKeyword.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0007E160 File Offset: 0x0007C360
		public void BindData(bool firstLoad = false)
		{
			DataSet dataSource = new DataSet();
			string strWhere = this.GetWhere();
			if (firstLoad)
			{
				strWhere = string.Empty;
			}
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Tests", strWhere, null);
			dataSource = GetRecordByPageOrder.GetList("JC_Tests left join BM_Areas on BM_Areas.ColumnID=SchoolColumnId left join Site_Dictionary on Site_Dictionary.DictTypeId=48 and DictValue=JC_Tests.PropertyCode", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "ID,SchoolColumnID,AreaName,DictText PropertyName,TestName,BeginDate,EndDate,Remark", strWhere, "CreateDate desc", null);
			this.gvTests.DataSource = dataSource;
			this.gvTests.DataBind();
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0007E1E0 File Offset: 0x0007C3E0
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"JC_AdministrativeRegionTest_edit.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&CtlId=",
				this.btnAdd.ClientID,
				"&act=",
				CodeTable.ActionType.Add.ToString(),
				"&MenuId=",
				base.Request.QueryString["MenuId"]
			}));
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0007E278 File Offset: 0x0007C478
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
					this.bllTestScore.DeleteByTestId(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
					this.bllTest.Delete(new Guid(this.gvTests.DataKeys[gridViewRow.RowIndex][0].ToString()));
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

		// Token: 0x060005B4 RID: 1460 RVA: 0x0007E3AC File Offset: 0x0007C5AC
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0007E3B5 File Offset: 0x0007C5B5
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.BindData(false);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0007E3C0 File Offset: 0x0007C5C0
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

		// Token: 0x060005B7 RID: 1463 RVA: 0x0007E3F8 File Offset: 0x0007C5F8
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("辖区成绩模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/辖区成绩模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0007E464 File Offset: 0x0007C664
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
					UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = this.GetExcelData(uploadFileInfo.RelativePath);
					this.ImportExcelData(excelData);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0007E538 File Offset: 0x0007C738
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

		// Token: 0x060005BA RID: 1466 RVA: 0x0007E684 File Offset: 0x0007C884
		private void ImportExcelData(DataTable dt)
		{
			bool flag = false;
			this.lblMessage.Text = "<div><b style=\"color:black;\">" + DateTime.Now + "</b></div>";
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			string text = string.Empty;
			if (dt.Columns.Contains("辖区"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("考试名称"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("学籍号"))
			{
				flag4 = true;
			}
			if (dt.Columns.Contains("姓名"))
			{
				flag5 = true;
			}
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 28");
			for (int i = 0; i < list.Tables[0].Rows.Count; i++)
			{
				if (dt.Columns.Contains(list.Tables[0].Rows[i]["DictText"].ToString()))
				{
					flag6 = true;
					break;
				}
			}
			if (!flag2)
			{
				text += "<li>【辖区】标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>【考试名称】标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>【学籍号】标题未找到</li>";
			}
			if (!flag5)
			{
				text += "<li>【姓名】标题未找到</li>";
			}
			if (!flag6)
			{
				text += "<li>未找到一项“考试科目”</li>";
			}
			if (flag3 && flag4 && flag5 && flag6)
			{
				flag = true;
			}
			else
			{
				text += "<li>文件的标题内容格式不正确！</li>";
			}
			Label label = this.lblMessage;
			label.Text += text;
			if (flag)
			{
				DataSet dataSet = new DataSet();
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					dataSet = GetRecordByPageOrder.GetModel("BM_Areas", "AreaName,ColumnID", "ColumnID in (" + base.modelAreaUser.ColumnPath.Replace('|', ',') + ")", null);
				}
				else
				{
					dataSet = GetRecordByPageOrder.GetModel("BM_Areas", "AreaName,ColumnID", string.Concat(new object[]
					{
						"(ColumnID=",
						base.modelAreaUser.ColumnID,
						" or ColumnPath like '",
						base.modelAreaUser.ColumnPath,
						"|%') and ColumnDepth<=3 and IsSub=0"
					}), null);
				}
				dataSet.Tables[0].PrimaryKey = new DataColumn[]
				{
					dataSet.Tables[0].Columns["AreaName"]
				};
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("辖区");
				dataTable.Columns.Add("考试");
				dataTable.Columns.Add("ColumnID");
				dataTable.Columns.Add("TestID");
				dataTable.PrimaryKey = new DataColumn[]
				{
					dataTable.Columns["辖区"],
					dataTable.Columns["考试"]
				};
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("TestID");
				dataTable2.Columns.Add("SubjectName");
				dataTable2.Columns.Add("SubjectCode");
				DataTable dataTable3 = dt.DefaultView.ToTable(true, new string[]
				{
					"辖区",
					"考试名称"
				});
				DataTable dataTable4 = dataTable3.DefaultView.ToTable(true, new string[]
				{
					"辖区"
				});
				for (int j = 0; j < dataTable4.Rows.Count; j++)
				{
					if (!string.IsNullOrEmpty(dataTable4.Rows[j]["辖区"].ToString()))
					{
						DataRow dataRow = dataSet.Tables[0].Rows.Find(dataTable4.Rows[j]["辖区"]);
						if (dataRow == null)
						{
							Label label2 = this.lblMessage;
							object text2 = label2.Text;
							label2.Text = string.Concat(new object[]
							{
								text2,
								"<div><b>辖区：【",
								dataTable4.Rows[j]["辖区"],
								"】 错误信息：没有权限或不存在！</b><div>"
							});
						}
						else
						{
							dataTable3.DefaultView.RowFilter = "辖区='" + dataTable4.Rows[j]["辖区"] + "'";
							int k = 0;
							while (k < dataTable3.DefaultView.Count)
							{
								string modelField = GetRecordByPageOrder.GetModelField("JC_Tests", "ID", string.Concat(new object[]
								{
									"SchoolColumnId='",
									dataRow["ColumnID"],
									"'and TestName='",
									dataTable3.DefaultView[k]["考试名称"],
									"'"
								}));
								if (!string.IsNullOrEmpty(modelField))
								{
									DataRow dataRow2 = dataTable.NewRow();
									dataRow2["辖区"] = dataTable3.DefaultView[k]["辖区"];
									dataRow2["考试"] = dataTable3.DefaultView[k]["考试名称"];
									dataRow2["ColumnID"] = dataRow["ColumnID"];
									dataRow2["TestID"] = modelField;
									dataTable.Rows.Add(dataRow2);
									DataSet model = GetRecordByPageOrder.GetModel("Site_Dictionary inner join JC_TestSubject on DictTypeId=28 and DictValue=SubjectCode inner join JC_Tests on JC_Tests.ID=TestID", "distinct DictText,DictValue", "TestID='" + modelField + "'", null);
									using (IEnumerator enumerator = model.Tables[0].Rows.GetEnumerator())
									{
										while (enumerator.MoveNext())
										{
											object obj = enumerator.Current;
											DataRow dataRow3 = (DataRow)obj;
											DataRow dataRow4 = dataTable2.NewRow();
											dataRow4["TestID"] = modelField;
											dataRow4["SubjectName"] = dataRow3["DictText"];
											dataRow4["SubjectCode"] = dataRow3["DictValue"];
											dataTable2.Rows.Add(dataRow4);
										}
										goto IL_6BB;
									}
									goto IL_640;
								}
								goto IL_640;
								IL_6BB:
								k++;
								continue;
								IL_640:
								Label label3 = this.lblMessage;
								object text3 = label3.Text;
								label3.Text = string.Concat(new object[]
								{
									text3,
									"<div><b>辖区：【",
									dataTable3.DefaultView[k]["辖区"],
									"】 考试：【",
									dataTable3.DefaultView[k]["考试名称"],
									"】 错误信息：考试不存在！</b></div>"
								});
								goto IL_6BB;
							}
						}
					}
				}
				if (dataTable4.Rows.Count > 0)
				{
					int num = 0;
					int num2 = 0;
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2 = new StringBuilder();
					DateTime now = DateTime.Now;
					for (int l = 0; l < dt.Rows.Count; l++)
					{
						object[] keys = new object[]
						{
							dt.Rows[l]["辖区"],
							dt.Rows[l]["考试名称"]
						};
						DataRow dataRow5 = dataTable.Rows.Find(keys);
						if (dataRow5 != null)
						{
							string text4 = string.Empty;
							if (base.modelAreaUser.ColumnDepth > 3)
							{
								text4 = GetRecordByPageOrder.GetModelField("JC_StudentInfos", "ID", string.Concat(new object[]
								{
									"StudentCode='",
									dt.Rows[l]["学籍号"],
									"' and StudentName='",
									dt.Rows[l]["姓名"],
									"' and ColumnId=",
									base.modelAreaUser.ColumnID
								}));
							}
							else
							{
								text4 = GetRecordByPageOrder.GetModelField("JC_StudentInfos", "ID", string.Concat(new object[]
								{
									"StudentCode='",
									dt.Rows[l]["学籍号"],
									"' and StudentName='",
									dt.Rows[l]["姓名"],
									"'"
								}));
							}
							if (!string.IsNullOrEmpty(text4))
							{
								dataTable2.DefaultView.RowFilter = "TestID='" + dataRow5["TestID"] + "'";
								for (int m = 0; m < dataTable2.DefaultView.Count; m++)
								{
									if (dt.Columns.Contains(dataTable2.DefaultView[m]["SubjectName"].ToString()) && !string.IsNullOrEmpty(dt.Rows[l][dataTable2.DefaultView[m]["SubjectName"].ToString()].ToString()))
									{
										string text5 = dt.Rows[l][dataTable2.DefaultView[m]["SubjectName"].ToString()].ToString();
										YunEdu.Model.JC_TestScores jc_TestScores = new YunEdu.Model.JC_TestScores();
										jc_TestScores.TestID = new Guid(dataRow5["TestID"].ToString());
										jc_TestScores.CreateDate = new DateTime?(DateTime.Now);
										jc_TestScores.UserID = new Guid(text4);
										jc_TestScores.StudentCode = dt.Rows[l]["学籍号"].ToString();
										jc_TestScores.SubjectCode = dataTable2.DefaultView[m]["SubjectCode"].ToString();
										decimal num3 = 0m;
										if (decimal.TryParse(text5, out num3))
										{
											jc_TestScores.ScoreTotal = (jc_TestScores.Score1 = new decimal?(decimal.Parse(text5)));
											jc_TestScores.Score2 = new decimal?(0m);
											jc_TestScores.Score3 = string.Empty;
											jc_TestScores.ScoreType = "1";
										}
										else
										{
											jc_TestScores.ScoreTotal = (jc_TestScores.Score1 = (jc_TestScores.Score2 = new decimal?(0m)));
											jc_TestScores.Score3 = text5;
											jc_TestScores.ScoreType = "2";
										}
										stringBuilder.Append("SELECT ");
										stringBuilder.Append(string.Concat(new object[]
										{
											"NEWID(),'",
											jc_TestScores.TestID,
											"','",
											jc_TestScores.UserID,
											"','",
											jc_TestScores.ClassID,
											"','",
											jc_TestScores.StuInClassNo,
											"',"
										}));
										stringBuilder.Append(string.Concat(new object[]
										{
											"'",
											jc_TestScores.SubjectCode,
											"',",
											jc_TestScores.Score1,
											",",
											jc_TestScores.Score2,
											",",
											jc_TestScores.ScoreTotal,
											","
										}));
										stringBuilder.Append("'" + jc_TestScores.CreateDate + "',");
										stringBuilder.Append(string.Concat(new string[]
										{
											"'",
											jc_TestScores.Score3,
											"','",
											jc_TestScores.ScoreType,
											"','",
											jc_TestScores.StudentCode,
											"'"
										}));
										stringBuilder.AppendLine("UNION");
										num++;
										num2++;
									}
								}
								stringBuilder2.AppendLine(string.Concat(new object[]
								{
									"(TestID='",
									dataRow5["TestID"],
									"' and UserID='",
									text4,
									"')OR"
								}));
								num = num - dataTable2.DefaultView.Count + 1;
							}
							else
							{
								Label label4 = this.lblMessage;
								object text6 = label4.Text;
								label4.Text = string.Concat(new object[]
								{
									text6,
									"<div>第 ",
									l + 2,
									"行 学籍号：【",
									dt.Rows[l]["学籍号"],
									"】 姓名：【",
									dt.Rows[l]["姓名"],
									"】 错误信息：学生不存在！请检查：学籍号和姓名是否错误</div>"
								});
							}
						}
						if ((num2 >= 550 || num == dt.Rows.Count) && !string.IsNullOrEmpty(stringBuilder.ToString()))
						{
							stringBuilder2.Remove(stringBuilder2.ToString().LastIndexOf("OR"), 2);
							StringBuilder stringBuilder3 = new StringBuilder();
							stringBuilder3.Append("INSERT [JC_TestScores]");
							stringBuilder3.AppendLine("([ID],[TestID],[UserID],ClassID,[StuInClassNo],[SubjectCode],[Score1],[Score2],[ScoreTotal],CreateDate,Score3,ScoreType,StudentCode)");
							DbHelperSQL.ExecuteSql("DELETE JC_TestScores WHERE" + stringBuilder2.ToString() + stringBuilder3.ToString() + stringBuilder.Remove(stringBuilder.ToString().LastIndexOf("UNION"), 5).ToString(), null);
							stringBuilder2.Clear();
							stringBuilder.Clear();
							num2 = 0;
						}
					}
					Label label5 = this.lblMessage;
					object text2 = label5.Text;
					label5.Text = string.Concat(new object[]
					{
						text2,
						"<div><b style=\"color:black;\">",
						DateTime.Now,
						" 成功导入 ",
						num,
						"条学生成绩。</b></div>"
					});
					DateTime now2 = DateTime.Now;
					now2 - now;
				}
			}
		}

		// Token: 0x04000B6A RID: 2922
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04000B6B RID: 2923
		private YunEdu.BLL.JC_Tests bllTest = new YunEdu.BLL.JC_Tests();

		// Token: 0x04000B6C RID: 2924
		private YunEdu.BLL.JC_TestScores bllTestScore = new YunEdu.BLL.JC_TestScores();

		// Token: 0x04000B6D RID: 2925
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04000B6E RID: 2926
		private YunEdu.Model.JC_Tests modelTest = new YunEdu.Model.JC_Tests();

		// Token: 0x04000B6F RID: 2927
		private DataSet ds = new DataSet();

		// Token: 0x04000B70 RID: 2928
		protected HtmlForm form1;

		// Token: 0x04000B71 RID: 2929
		protected Panel pnlAdminTop;

		// Token: 0x04000B72 RID: 2930
		protected CheckBox chbOption;

		// Token: 0x04000B73 RID: 2931
		protected DropDownList S1;

		// Token: 0x04000B74 RID: 2932
		protected DropDownList S2;

		// Token: 0x04000B75 RID: 2933
		protected TextBox txtKeyword;

		// Token: 0x04000B76 RID: 2934
		protected Button btnQuery;

		// Token: 0x04000B77 RID: 2935
		protected HiddenField hidColumnlId;

		// Token: 0x04000B78 RID: 2936
		protected Panel pnlMb;

		// Token: 0x04000B79 RID: 2937
		protected Button btnDownload;

		// Token: 0x04000B7A RID: 2938
		protected FileUpload fupScore;

		// Token: 0x04000B7B RID: 2939
		protected Button btnImport;

		// Token: 0x04000B7C RID: 2940
		protected GridView gvTests;

		// Token: 0x04000B7D RID: 2941
		protected Panel pnlButtons;

		// Token: 0x04000B7E RID: 2942
		protected AspNetPager AspNetPager1;

		// Token: 0x04000B7F RID: 2943
		protected CheckBox chkAll1;

		// Token: 0x04000B80 RID: 2944
		protected Button btnDel;

		// Token: 0x04000B81 RID: 2945
		protected Button btnAdd;

		// Token: 0x04000B82 RID: 2946
		protected Label lblMessage;
	}
}
