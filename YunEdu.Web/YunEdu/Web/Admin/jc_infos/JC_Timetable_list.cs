using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001AE RID: 430
	public class JC_Timetable_list : AdminCommonJC
	{
		// Token: 0x06000C75 RID: 3189 RVA: 0x00111E3C File Offset: 0x0011003C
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

		// Token: 0x06000C76 RID: 3190 RVA: 0x00111EB8 File Offset: 0x001100B8
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00111EF4 File Offset: 0x001100F4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x00111F20 File Offset: 0x00110120
		private void Bind()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Timetable LEFT JOIN BM_Areas ON JC_Timetable.SchoolColumnID=BM_Areas.ColumnID LEFT JOIN JC_ClassInfos ON JC_ClassInfos.ID=JC_Timetable.ClassID", where, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_Timetable LEFT JOIN BM_Areas ON JC_Timetable.SchoolColumnID=BM_Areas.ColumnID LEFT JOIN JC_ClassInfos ON JC_ClassInfos.ID=JC_Timetable.ClassID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_Timetable.*,AreaName,ClassName", where, "COLUMNid,JC_ClassInfos.OrderId", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00111F90 File Offset: 0x00110190
		private string GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" Weekday = (SELECT MIN(weekday) FROM JC_Timetable) ");
			stringBuilder.AppendFormat("AND(CHARINDEX('{0}|',JC_Timetable.SchoolColumnPath)>0 OR JC_Timetable.SchoolColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and JC_Timetable.ClassID='{0}'", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and JC_Timetable.GradeID='{0}'", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and JC_Timetable.TermID='{0}'", this.Area_Class1.TermId);
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and JC_Timetable.ClassID IN(select JC_ClassInfos.id from JC_ClassInfos JOIN JC_StudentInfos ON JC_StudentInfos.ClassID=JC_ClassInfos.ID INNER JOIN JC_FamilyInfos ON JC_FamilyInfos.StudentId=JC_StudentInfos.ID WHERE JC_FamilyInfos.UserId='" + base.UserId + "')", new object[0]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x001120A4 File Offset: 0x001102A4
		public string GetGradeName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.GradeName;
				}
			}
			return result;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x001120DC File Offset: 0x001102DC
		public string GetTermName(string termId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(termId))
			{
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(termId));
				if (model != null)
				{
					result = "[" + model.SchoolYear + "]" + model.TermName;
				}
			}
			return result;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00112128 File Offset: 0x00110328
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00112130 File Offset: 0x00110330
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Edit")
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_Timetable_edit.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnEdit&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
			if (e.CommandName == "Show")
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_Timetable_Show.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnShow&aspx=",
					base.Request.RawUrl
				}));
			}
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00112240 File Offset: 0x00110440
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_Timetable_edit.aspx?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00112298 File Offset: 0x00110498
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string[] array = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value.Split(new char[]
				{
					'|'
				});
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					this.bllTimetable.Delete(new Guid(array[0]), new Guid(array[1]));
				}
			}
			this.Bind();
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00112349 File Offset: 0x00110549
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00112354 File Offset: 0x00110554
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("班级课表模板.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/班级课表模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x001123C0 File Offset: 0x001105C0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Area_Class1.CurrentLevel < 4)
				{
					MessageBox.Show(this, "请选择学校后再导入！");
				}
				else if (this.fupScore.FileName.Length == 0)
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

		// Token: 0x06000C83 RID: 3203 RVA: 0x001124D4 File Offset: 0x001106D4
		private void ImportData(DataTable dt)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.CheckExcel(dt))
			{
				MessageBox.Show(this, "导入失败！");
				return;
			}
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId =63");
			DataSet list2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 28");
			DataTable dataTable = dt.DefaultView.ToTable(true, new string[]
			{
				"班级",
				"ClassID",
				"GradeID",
				"TermID"
			});
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (!string.IsNullOrEmpty(dataTable.Rows[i]["ClassID"].ToString()) && !string.IsNullOrEmpty(dataTable.Rows[i]["TermID"].ToString()))
				{
					if (this.bllTimetable.GetRecordCount(string.Concat(new object[]
					{
						"CLASSID='",
						dataTable.Rows[i]["ClassID"],
						"' and TermID='",
						dataTable.Rows[i]["TermID"],
						"'"
					})) > 0)
					{
						this.bllTimetable.Delete((Guid)dataTable.Rows[i]["TermID"], (Guid)dataTable.Rows[i]["ClassID"]);
					}
					YunEdu.Model.JC_Timetable jc_Timetable = new YunEdu.Model.JC_Timetable();
					jc_Timetable.SchoolColumnID = this.Area_Class1.CurrentColumnId;
					jc_Timetable.SchoolColumnPath = this.Area_Class1.CurrentColumnPath;
					jc_Timetable.GradeID = (Guid)dataTable.Rows[i]["GradeID"];
					jc_Timetable.ClassID = (Guid)dataTable.Rows[i]["ClassID"];
					jc_Timetable.TermID = (Guid)dataTable.Rows[i]["TermID"];
					jc_Timetable.SchoolYear = new YunEdu.BLL.JC_TermInfos().GetModel(jc_Timetable.TermID).SchoolYear;
					for (int j = 0; j < list.Tables[0].Rows.Count; j++)
					{
						if (dt.Columns.Contains(list.Tables[0].Rows[j]["DictText"].ToString().Trim()))
						{
							jc_Timetable.Weekday = list.Tables[0].Rows[j]["DictValue"].ToString().Trim();
							dt.DefaultView.RowFilter = "ClassID='" + dataTable.Rows[i]["ClassID"] + "'";
							for (int k = 0; k < dt.DefaultView.Count; k++)
							{
								string text = string.Empty;
								if (dt.DefaultView.ToTable().Rows[k][list.Tables[0].Rows[j]["DictText"].ToString().Trim()].ToString() == "早自习" && int.Parse(dt.DefaultView.ToTable().Rows[k]["节次"].ToString()) == 0)
								{
									text = "AMStudy";
								}
								else if (dt.DefaultView.ToTable().Rows[k][list.Tables[0].Rows[j]["DictText"].ToString().Trim()].ToString() == "班会")
								{
									text = "CM";
								}
								else if (dt.DefaultView.ToTable().Rows[k][list.Tables[0].Rows[j]["DictText"].ToString().Trim()].ToString() == "自习")
								{
									text = "0";
								}
								else
								{
									list2.Tables[0].DefaultView.RowFilter = "DictText='" + dt.DefaultView.ToTable().Rows[k][list.Tables[0].Rows[j]["DictText"].ToString().Trim()] + "'";
									if (list2.Tables[0].DefaultView.Count > 0)
									{
										text = list2.Tables[0].DefaultView.ToTable().Rows[0]["DictValue"].ToString();
									}
								}
								switch (int.Parse(dt.DefaultView.ToTable().Rows[k]["节次"].ToString()))
								{
								case 0:
									jc_Timetable.Class0 = text;
									break;
								case 1:
									jc_Timetable.Class1 = text;
									break;
								case 2:
									jc_Timetable.Class2 = text;
									break;
								case 3:
									jc_Timetable.Class3 = text;
									break;
								case 4:
									jc_Timetable.Class4 = text;
									break;
								case 5:
									jc_Timetable.Class5 = text;
									break;
								case 6:
									jc_Timetable.Class6 = text;
									break;
								case 7:
									jc_Timetable.Class7 = text;
									break;
								case 8:
									jc_Timetable.Class8 = text;
									break;
								case 9:
									jc_Timetable.Class9 = text;
									break;
								case 10:
									jc_Timetable.Class10 = text;
									break;
								case 11:
									jc_Timetable.Class11 = text;
									break;
								case 12:
									jc_Timetable.Class12 = text;
									break;
								}
							}
							this.bllTimetable.Add(jc_Timetable);
						}
					}
					DataSet list3 = new YunEdu.BLL.Site_Dictionary().GetList(string.Concat(new object[]
					{
						"DictTypeId =63 AND DictValue NOT IN(SELECT Weekday FROM JC_Timetable WHERE ClassID='",
						dataTable.Rows[i]["ClassID"],
						"' AND TermID='",
						dataTable.Rows[i]["TermID"],
						"')"
					}));
					for (int l = 0; l < list3.Tables[0].Rows.Count; l++)
					{
						jc_Timetable.Weekday = list3.Tables[0].Rows[l]["DictValue"].ToString().Trim();
						jc_Timetable.Class0 = "";
						jc_Timetable.Class1 = "";
						jc_Timetable.Class2 = "";
						jc_Timetable.Class3 = "";
						jc_Timetable.Class4 = "";
						jc_Timetable.Class5 = "";
						jc_Timetable.Class6 = "";
						jc_Timetable.Class7 = "";
						jc_Timetable.Class8 = "";
						jc_Timetable.Class9 = "";
						jc_Timetable.Class10 = "";
						jc_Timetable.Class11 = "";
						jc_Timetable.Class12 = "";
						this.bllTimetable.Add(jc_Timetable);
					}
					stringBuilder.Append("<li style=\"color: Black;\">成功导入 " + dataTable.Rows[i]["班级"] + "课表！</li>");
				}
			}
			Label label = this.lblMessage;
			label.Text += stringBuilder.ToString();
			this.Bind();
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00112CFC File Offset: 0x00110EFC
		private bool CheckExcel(DataTable dt)
		{
			bool flag = false;
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId =63");
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			string text = string.Empty;
			if (dt.Columns.Contains("班级"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("节次"))
			{
				flag3 = true;
			}
			for (int i = 0; i < list.Tables[0].Rows.Count; i++)
			{
				if (dt.Columns.Contains(list.Tables[0].Rows[i]["DictText"].ToString().Trim()))
				{
					flag4 = true;
					break;
				}
			}
			if (!flag2)
			{
				text += "<li>“班级”标题未找到</li>";
			}
			if (!flag3)
			{
				text += "<li>“节次”标题未找到</li>";
			}
			if (!flag4)
			{
				text += "<li>“星期”标题未找到</li>";
			}
			if (flag2 && flag4 && flag3)
			{
				flag = true;
			}
			else
			{
				text += "<li>导入文件的标题内容格式不正确！</li>";
			}
			this.lblMessage.Text = text;
			if (flag)
			{
				dt.Columns.Add("GradeID", typeof(object));
				dt.Columns.Add("ClassID", typeof(object));
				dt.Columns.Add("TermID", typeof(object));
				string text2 = string.Empty;
				int num = 0;
				YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.Value.ToString());
				if (jc_TermInfos != null)
				{
					DataTable dataTable = dt.DefaultView.ToTable(true, new string[]
					{
						"班级"
					});
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						DataTable dataTable2 = new DataTable();
						if (base.RoleLevel.Contains(6.ToString()) && !base.RoleLevel.Contains(4.ToString()))
						{
							dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
							{
								"SchoolId='",
								jc_TermInfos.SchoolColumnId,
								"' and ClassName='",
								dataTable.Rows[j]["班级"],
								"'and TeacherNo='",
								base.UserName,
								"' "
							}), "*", "OrderId").Tables[0];
							if (dataTable2.Rows.Count == 0)
							{
								object obj = text2;
								text2 = string.Concat(new object[]
								{
									obj,
									"<li>导入数据，你不是班主任没权限导入“",
									dataTable.Rows[j]["班级"],
									"课表”！</li>"
								});
							}
						}
						else
						{
							dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
							{
								"SchoolId='",
								jc_TermInfos.SchoolColumnId,
								"'and SchoolYear='",
								jc_TermInfos.SchoolYear,
								"' and ClassName='",
								dataTable.Rows[j]["班级"],
								"' "
							}), "*", "OrderId").Tables[0];
							if (dataTable2.Rows.Count == 0)
							{
								object obj2 = text2;
								text2 = string.Concat(new object[]
								{
									obj2,
									"<li>导入数据，班级：“",
									dataTable.Rows[j]["班级"],
									"”不存在！</li>"
								});
							}
						}
						if (dataTable2.Rows.Count > 0)
						{
							for (int k = 0; k < dt.Rows.Count; k++)
							{
								if (dataTable.Rows[j]["班级"].ToString() == dt.Rows[k]["班级"].ToString())
								{
									dt.Rows[k]["ClassID"] = dataTable2.Rows[0]["ID"];
									dt.Rows[k]["GradeID"] = dataTable2.Rows[0]["GradeId"];
									dt.Rows[k]["TermID"] = jc_TermInfos.ID;
									if (dt.Rows[k]["节次"].ToString() == string.Empty && int.TryParse(dt.Rows[k]["节次"].ToString(), out num))
									{
										object obj3 = text2;
										text2 = string.Concat(new object[]
										{
											obj3,
											"<li>导入数据，",
											dt.Rows[k]["班级"],
											"“节次”格式不正确！</li>"
										});
									}
									DataSet list2 = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 28");
									for (int l = 0; l < list.Tables[0].Rows.Count; l++)
									{
										if (dt.Columns.Contains(list.Tables[0].Rows[l]["DictText"].ToString().Trim()) && !string.IsNullOrEmpty(dt.Rows[k][list.Tables[0].Rows[l]["DictText"].ToString().Trim()].ToString()) && !"早自习,自习,班会".Contains(dt.Rows[k][list.Tables[0].Rows[l]["DictText"].ToString().Trim()].ToString()))
										{
											list2.Tables[0].DefaultView.RowFilter = "DictText = '" + dt.Rows[k][list.Tables[0].Rows[l]["DictText"].ToString().Trim()] + "'";
											if (list2.Tables[0].DefaultView.Count == 0)
											{
												object obj4 = text2;
												text2 = string.Concat(new object[]
												{
													obj4,
													"<li>导入数据，",
													dt.Rows[k]["班级"],
													" 第 ",
													dt.Rows[k]["节次"],
													"节次 ",
													list.Tables[0].Rows[l]["DictText"].ToString().Trim(),
													":“",
													dt.Rows[k][list.Tables[0].Rows[l]["DictText"].ToString().Trim()],
													"”不存在！</li>"
												});
											}
										}
									}
								}
							}
						}
					}
					if (text2 != string.Empty)
					{
						this.lblMessage.Text = text2 + DateTime.Now;
					}
				}
				else
				{
					this.lblMessage.Text = "导入失败：学校没有设置当前学期";
				}
			}
			return flag;
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00113538 File Offset: 0x00111738
		protected void btnExport_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				base.CheckIsHistory(this.Area_Class1.IsHistory);
				DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=28").Tables[0];
				DataRow dataRow = dataTable.NewRow();
				dataRow["DictText"] = "早自习";
				dataRow["DictValue"] = "AMStudy";
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow["DictText"] = "班会";
				dataRow["DictValue"] = "CM";
				dataTable.Rows.Add(dataRow);
				dataRow = dataTable.NewRow();
				dataRow["DictText"] = "自习";
				dataRow["DictValue"] = "0";
				dataTable.Rows.Add(dataRow);
				string path = base.Server.MapPath("templates/班级课表模板.xls");
				HSSFWorkbook hssfworkbook = new HSSFWorkbook(new FileStream(path, FileMode.Open, FileAccess.Read));
				ISheet sheet = hssfworkbook.GetSheet("Sheet1");
				YunEdu.Model.JC_TermInfos model = new YunEdu.BLL.JC_TermInfos().GetModel(new Guid(this.Area_Class1.TermId));
				YunEdu.Model.JC_ClassInfos model2 = new YunEdu.BLL.JC_ClassInfos().GetModel(new Guid(this.Area_Class1.ClassId));
				DataTable dataTable2 = this.bllTimetable.GetList(string.Concat(new string[]
				{
					"ClassID='",
					this.Area_Class1.ClassId,
					"'AND TermID='",
					this.Area_Class1.TermId,
					"'"
				})).Tables[0];
				if (dataTable2.Rows.Count == 0)
				{
					MessageBox.Show(this, "导出失败!未找到该班级的课表");
					return;
				}
				for (int i = 0; i < dataTable2.Rows.Count; i++)
				{
					int num = 0;
					int.TryParse(dataTable2.Rows[i]["Weekday"].ToString(), out num);
					num++;
					IRow row = sheet.GetRow(1);
					row.CreateCell(0).SetCellValue("0");
					row.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class0"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row.CreateCell(num).SetCellValue("");
					}
					IRow row2 = sheet.GetRow(2);
					row2.CreateCell(0).SetCellValue("1");
					row2.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class1"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row2.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row2.CreateCell(num).SetCellValue("");
					}
					IRow row3 = sheet.GetRow(3);
					row3.CreateCell(0).SetCellValue("2");
					row3.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class2"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row3.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row3.CreateCell(num).SetCellValue("");
					}
					IRow row4 = sheet.GetRow(4);
					row4.CreateCell(0).SetCellValue("3");
					row4.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class3"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row4.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row4.CreateCell(num).SetCellValue("");
					}
					IRow row5 = sheet.GetRow(5);
					row5.CreateCell(0).SetCellValue("4");
					row5.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class4"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row5.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row5.CreateCell(num).SetCellValue("");
					}
					IRow row6 = sheet.GetRow(6);
					row6.CreateCell(0).SetCellValue("5");
					row6.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class5"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row6.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row6.CreateCell(num).SetCellValue("");
					}
					IRow row7 = sheet.GetRow(7);
					row7.CreateCell(0).SetCellValue("6");
					row7.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class6"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row7.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row7.CreateCell(num).SetCellValue("");
					}
					IRow row8 = sheet.GetRow(8);
					row8.CreateCell(0).SetCellValue("7");
					row8.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class7"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row8.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row8.CreateCell(num).SetCellValue("");
					}
					IRow row9 = sheet.GetRow(9);
					row9.CreateCell(0).SetCellValue("8");
					row9.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class8"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row9.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row9.CreateCell(num).SetCellValue("");
					}
					IRow row10 = sheet.GetRow(10);
					row10.CreateCell(0).SetCellValue("9");
					row10.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class9"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row10.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row10.CreateCell(num).SetCellValue("");
					}
					IRow row11 = sheet.GetRow(11);
					row11.CreateCell(0).SetCellValue("10");
					row11.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class10"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row11.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row11.CreateCell(num).SetCellValue("");
					}
					IRow row12 = sheet.GetRow(12);
					row12.CreateCell(0).SetCellValue("11");
					row12.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class11"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row12.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row12.CreateCell(num).SetCellValue("");
					}
					IRow row13 = sheet.GetRow(13);
					row13.CreateCell(0).SetCellValue("12");
					row13.CreateCell(1).SetCellValue(model2.ClassName);
					dataTable.DefaultView.RowFilter = "DictValue='" + dataTable2.Rows[i]["Class12"] + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						row13.CreateCell(num).SetCellValue(dataTable.DefaultView.ToTable().Rows[0]["DictText"].ToString());
					}
					else
					{
						row13.CreateCell(num).SetCellValue("");
					}
				}
				MemoryStream memoryStream = new MemoryStream();
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(model.SchoolYear + model.TermName + model2.ClassName + "课表.xls"));
				base.Response.BinaryWrite(memoryStream.ToArray());
			}
		}

		// Token: 0x04001AD6 RID: 6870
		private YunEdu.BLL.JC_Timetable bllTimetable = new YunEdu.BLL.JC_Timetable();

		// Token: 0x04001AD7 RID: 6871
		protected HtmlForm form1;

		// Token: 0x04001AD8 RID: 6872
		protected Panel pnlButtons;

		// Token: 0x04001AD9 RID: 6873
		protected Area_Class Area_Class1;

		// Token: 0x04001ADA RID: 6874
		protected TextBox txtAreaName;

		// Token: 0x04001ADB RID: 6875
		protected Button btnSearch;

		// Token: 0x04001ADC RID: 6876
		protected Button btnDel;

		// Token: 0x04001ADD RID: 6877
		protected Button btnAdd;

		// Token: 0x04001ADE RID: 6878
		protected Button btnExport;

		// Token: 0x04001ADF RID: 6879
		protected Panel pnlMb;

		// Token: 0x04001AE0 RID: 6880
		protected Button btnDownload;

		// Token: 0x04001AE1 RID: 6881
		protected FileUpload fupScore;

		// Token: 0x04001AE2 RID: 6882
		protected Button btnImport;

		// Token: 0x04001AE3 RID: 6883
		protected GridView gvData;

		// Token: 0x04001AE4 RID: 6884
		protected AspNetPager AspNetPager1;

		// Token: 0x04001AE5 RID: 6885
		protected Label lblMessage;
	}
}
