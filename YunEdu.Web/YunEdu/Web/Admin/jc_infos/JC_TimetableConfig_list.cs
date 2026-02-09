using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200006C RID: 108
	public class JC_TimetableConfig_list : AdminCommonJC
	{
		// Token: 0x06000299 RID: 665 RVA: 0x0002FBCC File Offset: 0x0002DDCC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(4.ToString()))
			{
				if (!base.IsPostBack)
				{
					this.BindDropDowns();
					this.BindData();
				}
				this.lblMessage.Text = "";
				return;
			}
			throw new Exception("你没有权限！");
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0002FC20 File Offset: 0x0002DE20
		private void BindDropDowns()
		{
			DataTable dt = this.bll_dicts.GetList("DictTypeId in (63)").Tables[0];
			DataTable dt2 = this.bll_grade.GetGradeBySchoolId(base.modelAreaUser.ColumnID.ToString()).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlGradeCode, dt2, "", "GradeName", "ID", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlWeekDay, dt, 63, "请选择", "");
			if (this.ddlGradeCode.Items.Count > 1)
			{
				this.ddlGradeCode.SelectedIndex = 1;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0002FCD0 File Offset: 0x0002DED0
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TimetableConfig a left join JC_GradeInfos b on a.GradeId=b.ID left join Site_Dictionary c on c.DictTypeId=63 and a.Weekday=c.DictValue", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_TimetableConfig a left join JC_GradeInfos b on a.GradeId=b.ID left join Site_Dictionary c on c.DictTypeId=63 and a.Weekday=c.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.GradeName,c.DictText WeekDayName", where, "a.GradeId,a.Weekday,a.Number", null);
			this.gvTimetableConfig.DataSource = list;
			this.gvTimetableConfig.DataBind();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0002FD40 File Offset: 0x0002DF40
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.SchoolColumnId=" + base.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(this.ddlGradeCode.SelectedValue))
			{
				stringBuilder.Append(" and a.GradeId='" + this.ddlGradeCode.SelectedValue + "'");
			}
			if (!string.IsNullOrEmpty(this.ddlWeekDay.SelectedValue))
			{
				stringBuilder.Append(" and a.WeekDay='" + this.ddlWeekDay.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0002FDE4 File Offset: 0x0002DFE4
		private string ValidImportData(DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (data == null || data.Rows.Count <= 0)
			{
				stringBuilder.Append("<li>导入数据格式错误：导入数据为空！</li>");
			}
			else
			{
				if (!data.Columns.Contains("星期一"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期一】列</li>");
				}
				if (!data.Columns.Contains("星期二"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期二】列</li>");
				}
				if (!data.Columns.Contains("星期三"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期三】列</li>");
				}
				if (!data.Columns.Contains("星期四"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期四】列</li>");
				}
				if (!data.Columns.Contains("星期五"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期五】列</li>");
				}
				if (!data.Columns.Contains("星期六"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期六】列</li>");
				}
				if (!data.Columns.Contains("星期日"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期日】列</li>");
				}
				if (!data.Columns.Contains("节次"))
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【节次】列</li>");
				}
				else
				{
					int num = 2;
					foreach (object obj in data.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int num2 = 0;
						if (dataRow["节次"] == null || dataRow["节次"].ToString() == "" || !int.TryParse(dataRow["节次"].ToString(), out num2))
						{
							stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【节次】数据不正确！</li>");
						}
						else
						{
							int num3 = 1;
							foreach (object obj2 in data.Columns)
							{
								DataColumn dataColumn = (DataColumn)obj2;
								string text = (dataRow[dataColumn.ColumnName] == null) ? "" : dataRow[dataColumn.ColumnName].ToString();
								if (dataColumn.ColumnName == "节次")
								{
									if (!text.Equals((num - 1).ToString()))
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<li>导入数据格式错误：第",
											num.ToString(),
											"行，列【节次】数据不正确，应为：",
											(num - 1).ToString(),
											"！</li>"
										}));
									}
								}
								else if (!string.IsNullOrEmpty(text))
								{
									if (text.IndexOf("-") > -1)
									{
										List<string> list = text.Split(new char[]
										{
											'-'
										}).ToList<string>();
										if (list.Count == 2)
										{
											DateTime minValue = DateTime.MinValue;
											if (!DateTime.TryParse(list[0], out minValue))
											{
												stringBuilder.Append(string.Concat(new string[]
												{
													"<li>导入数据格式错误：第",
													num.ToString(),
													"行，第",
													num3.ToString(),
													"列，值中开始时间不是正确的时间格式，请更正！</li>"
												}));
											}
											if (!DateTime.TryParse(list[1], out minValue))
											{
												stringBuilder.Append(string.Concat(new string[]
												{
													"<li>导入数据格式错误：第",
													num.ToString(),
													"行，第",
													num3.ToString(),
													"列，值中结束时间不是正确的时间格式，请更正！</li>"
												}));
											}
										}
										else
										{
											stringBuilder.Append(string.Concat(new string[]
											{
												"<li>导入数据格式错误：第",
												num.ToString(),
												"行，第",
												num3.ToString(),
												"列，值只能包含开始时间和结束时间，请更正！</li>"
											}));
										}
									}
									else
									{
										stringBuilder.Append(string.Concat(new string[]
										{
											"<li>导入数据格式错误：第",
											num.ToString(),
											"行，第",
											num3.ToString(),
											"列，值不包含'-'符号，请更正！</li>"
										}));
									}
								}
								num3++;
							}
						}
						num++;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00030280 File Offset: 0x0002E480
		private string ImportData(DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid id = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
			Guid gradeId = new Guid(this.ddlGradeCode.SelectedValue);
			foreach (object obj in data.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int number = int.Parse(dataRow["节次"].ToString());
				foreach (KeyValuePair<string, string> keyValuePair in new Dictionary<string, string>
				{
					{
						"星期一",
						(dataRow["星期一"] == null) ? "" : dataRow["星期一"].ToString()
					},
					{
						"星期二",
						(dataRow["星期二"] == null) ? "" : dataRow["星期二"].ToString()
					},
					{
						"星期三",
						(dataRow["星期三"] == null) ? "" : dataRow["星期三"].ToString()
					},
					{
						"星期四",
						(dataRow["星期四"] == null) ? "" : dataRow["星期四"].ToString()
					},
					{
						"星期五",
						(dataRow["星期五"] == null) ? "" : dataRow["星期五"].ToString()
					},
					{
						"星期六",
						(dataRow["星期六"] == null) ? "" : dataRow["星期六"].ToString()
					},
					{
						"星期日",
						(dataRow["星期日"] == null) ? "" : dataRow["星期日"].ToString()
					}
				})
				{
					if (!string.IsNullOrEmpty(keyValuePair.Value))
					{
						int weekDayNum = this.GetWeekDayNum(keyValuePair.Key);
						if (weekDayNum != 0)
						{
							List<string> list = keyValuePair.Value.Split(new char[]
							{
								'-'
							}).ToList<string>();
							this.model_timetable_config = new YunEdu.Model.JC_TimetableConfig();
							this.model_timetable_config.SchoolColumnID = base.modelAreaUser.ColumnID;
							this.model_timetable_config.SchoolColumnPath = base.modelAreaUser.ColumnPath;
							this.model_timetable_config.TermID = id;
							this.model_timetable_config.GradeId = gradeId;
							this.model_timetable_config.Weekday = weekDayNum.ToString();
							this.model_timetable_config.Number = number;
							this.model_timetable_config.StartTime = DateTime.Parse(list[0]);
							this.model_timetable_config.EndTime = DateTime.Parse(list[1]);
							if (this.bll_timetable_config.GetRecordCount(string.Concat(new object[]
							{
								"SchoolColumnID=",
								this.model_timetable_config.SchoolColumnID.ToString(),
								" and TermID='",
								this.model_timetable_config.TermID,
								"' and GradeId='",
								this.model_timetable_config.GradeId,
								"' and Weekday=",
								this.model_timetable_config.Weekday,
								" and Number=",
								this.model_timetable_config.Number
							})) <= 0)
							{
								if (this.bll_timetable_config.Add(this.model_timetable_config))
								{
									stringBuilder.Append(string.Concat(new string[]
									{
										"<li>成功导入",
										keyValuePair.Key,
										"的第",
										number.ToString(),
										"节课时间配置！</li>"
									}));
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<li>",
									keyValuePair.Key,
									"的第",
									number.ToString(),
									"节课时间配置已存在！</li>"
								}));
							}
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00030720 File Offset: 0x0002E920
		private int GetWeekDayNum(string weekday)
		{
			int result = 0;
			switch (weekday)
			{
			case "星期一":
				result = 1;
				break;
			case "星期二":
				result = 2;
				break;
			case "星期三":
				result = 3;
				break;
			case "星期四":
				result = 4;
				break;
			case "星期五":
				result = 5;
				break;
			case "星期六":
				result = 6;
				break;
			case "星期日":
				result = 7;
				break;
			}
			return result;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x000307F4 File Offset: 0x0002E9F4
		private string GetWeekDayName(string weekDayNum)
		{
			string result = "";
			switch (weekDayNum)
			{
			case "1":
				result = "星期一";
				break;
			case "2":
				result = "星期二";
				break;
			case "3":
				result = "星期三";
				break;
			case "4":
				result = "星期四";
				break;
			case "5":
				result = "星期五";
				break;
			case "6":
				result = "星期六";
				break;
			case "7":
				result = "星期日";
				break;
			}
			return result;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000308E5 File Offset: 0x0002EAE5
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x000308ED File Offset: 0x0002EAED
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x000308F8 File Offset: 0x0002EAF8
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTimetableConfig.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num2++;
					if (!this.bll_timetable_config.Delete(new Guid(this.gvTimetableConfig.DataKeys[gridViewRow.RowIndex][0].ToString())))
					{
						num++;
					}
				}
			}
			if (num2 == 0)
			{
				MessageBox.ResponseScript(this, "ShowMessage('请选择要删除的记录！',0)");
				return;
			}
			if (num == 0)
			{
				MessageBox.ResponseScript(this, "ShowMessage('删除成功！',1)");
			}
			else
			{
				MessageBox.ResponseScript(this, "ShowMessage('删除失败！',2)");
			}
			this.BindData();
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x000309E4 File Offset: 0x0002EBE4
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("课程时间表.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/课程时间表.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00030A54 File Offset: 0x0002EC54
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(this.ddlGradeCode.SelectedValue))
			{
				MessageBox.ResponseScript(this, "ShowMessage('请选择年级后再导入！',0)");
				return;
			}
			if (this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0)
			{
				if (Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls")
				{
					MessageBox.ResponseScript(this, "ShowMessage('请选择Excel文件！',0)");
					return;
				}
				try
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fuStudent, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					string value = this.ValidImportData(excelData);
					if (string.IsNullOrEmpty(value))
					{
						stringBuilder.Append(this.ImportData(excelData));
						this.BindData();
					}
					else
					{
						stringBuilder.Append(value);
					}
					goto IL_FA;
				}
				catch (Exception)
				{
					stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
					goto IL_FA;
				}
			}
			MessageBox.ResponseScript(this, "ShowMessage('请选择Excel文件！',0)");
			IL_FA:
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x04000546 RID: 1350
		private YunEdu.BLL.Site_Dictionary bll_dicts = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x04000547 RID: 1351
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000548 RID: 1352
		private YunEdu.BLL.JC_TimetableConfig bll_timetable_config = new YunEdu.BLL.JC_TimetableConfig();

		// Token: 0x04000549 RID: 1353
		private YunEdu.Model.JC_TimetableConfig model_timetable_config = new YunEdu.Model.JC_TimetableConfig();

		// Token: 0x0400054A RID: 1354
		protected HtmlForm form1;

		// Token: 0x0400054B RID: 1355
		protected Panel pnlAdminTop;

		// Token: 0x0400054C RID: 1356
		protected DropDownList ddlGradeCode;

		// Token: 0x0400054D RID: 1357
		protected DropDownList ddlWeekDay;

		// Token: 0x0400054E RID: 1358
		protected Button btnSearch;

		// Token: 0x0400054F RID: 1359
		protected GridView gvTimetableConfig;

		// Token: 0x04000550 RID: 1360
		protected AspNetPager AspNetPager1;

		// Token: 0x04000551 RID: 1361
		protected Panel pnlButtons;

		// Token: 0x04000552 RID: 1362
		protected HtmlInputButton btnAdd;

		// Token: 0x04000553 RID: 1363
		protected Button btnDelete;

		// Token: 0x04000554 RID: 1364
		protected Panel pnlImportStudent;

		// Token: 0x04000555 RID: 1365
		protected FileUpload fuStudent;

		// Token: 0x04000556 RID: 1366
		protected Button btnImport;

		// Token: 0x04000557 RID: 1367
		protected Button btnDownload;

		// Token: 0x04000558 RID: 1368
		protected Label lblMessage;
	}
}
