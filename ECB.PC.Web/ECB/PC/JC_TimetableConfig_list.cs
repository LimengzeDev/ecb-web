using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using Wuqi.Webdiyer;
using XYArea.Term;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000095 RID: 149
	public class JC_TimetableConfig_list : AdminCommonJC
	{
		// Token: 0x060003D5 RID: 981 RVA: 0x0004B70C File Offset: 0x0004990C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = base.RoleLevel.Contains(4.ToString()) || base.modelAreaUser.ColumnDepth <= 4;
			if (flag)
			{
				bool flag2 = !base.IsPostBack;
				if (flag2)
				{
					this.Area_Term.DefaultColumnPath = base.modelAreaUser.ColumnPath;
					this.Area_Term.UserId = base.UserId;
					this.Area_Term.RoleLevel = base.RoleLevel;
					this.Area_Term.IsTermEnable = true;
					base.CheckIsHistory(this.Area_Term.IsHistory);
					this.BindDropDowns();
					this.BindData();
				}
				this.lblMessage.Text = "";
				return;
			}
			throw new Exception("你没有权限！");
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0004B7E4 File Offset: 0x000499E4
		private void BindDropDowns()
		{
			DataTable dt = this.bll_dicts.GetList("DictTypeId in (63)").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlWeekDay, dt, 63, "请选择", "");
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0004B828 File Offset: 0x00049A28
		private void BindData()
		{
			string where = this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_TimetableConfig a  left join Site_Dictionary c on c.DictTypeId=63 and a.Weekday=c.DictValue", where, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_TimetableConfig a left join Site_Dictionary c on c.DictTypeId=63 and a.Weekday=c.DictValue", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,c.DictText WeekDayName,CASE LessonType WHEN 0 THEN '早读' WHEN 1 THEN '上午'WHEN 2 THEN '下午' WHEN 3 THEN '晚自习' END TypeName", where, "a.Weekday,a.Number", null);
			this.gvTimetableConfig.DataSource = list;
			this.gvTimetableConfig.DataBind();
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0004B89C File Offset: 0x00049A9C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.SchoolColumnId=" + this.Area_Term.CurrentColumnId.ToString());
			bool flag = !string.IsNullOrEmpty(this.Area_Term.TermId);
			if (flag)
			{
				stringBuilder.Append(" AND a.TermID='" + this.Area_Term.TermId + "'");
			}
			bool flag2 = !string.IsNullOrEmpty(this.ddlWeekDay.SelectedValue);
			if (flag2)
			{
				stringBuilder.Append(" and a.WeekDay='" + this.ddlWeekDay.SelectedValue + "'");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0004B95C File Offset: 0x00049B5C
		private string ValidImportData(DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = data == null || data.Rows.Count <= 0;
			if (flag)
			{
				stringBuilder.Append("<li>导入数据格式错误：导入数据为空！</li>");
			}
			else
			{
				bool flag2 = !data.Columns.Contains("星期一");
				if (flag2)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期一】列</li>");
				}
				bool flag3 = !data.Columns.Contains("星期二");
				if (flag3)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期二】列</li>");
				}
				bool flag4 = !data.Columns.Contains("星期三");
				if (flag4)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期三】列</li>");
				}
				bool flag5 = !data.Columns.Contains("星期四");
				if (flag5)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期四】列</li>");
				}
				bool flag6 = !data.Columns.Contains("星期五");
				if (flag6)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期五】列</li>");
				}
				bool flag7 = !data.Columns.Contains("星期六");
				if (flag7)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期六】列</li>");
				}
				bool flag8 = !data.Columns.Contains("星期日");
				if (flag8)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【星期日】列</li>");
				}
				bool flag9 = !data.Columns.Contains("类型");
				if (flag9)
				{
					stringBuilder.Append("<li>导入数据格式错误：未包含【类型】列</li>");
				}
				bool flag10 = !data.Columns.Contains("节次");
				if (flag10)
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
						List<string> list = new List<string>
						{
							"早读",
							"上午",
							"下午",
							"晚自习"
						};
						bool flag11 = dataRow["节次"] == null || dataRow["节次"].ToString() == "" || !int.TryParse(dataRow["节次"].ToString(), out num2);
						if (flag11)
						{
							stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【节次】数据不正确！</li>");
						}
						else
						{
							bool flag12 = dataRow["类型"] == null || dataRow["类型"].ToString() == "" || !list.Contains(dataRow["类型"].ToString());
							if (flag12)
							{
								stringBuilder.Append("<li>导入数据格式错误：第" + num.ToString() + "行，列【类型】数据不正确！</li>");
							}
							else
							{
								int num3 = 2;
								foreach (object obj2 in data.Columns)
								{
									DataColumn dataColumn = (DataColumn)obj2;
									string text = (dataRow[dataColumn.ColumnName] == null) ? "" : dataRow[dataColumn.ColumnName].ToString();
									bool flag13 = dataColumn.ColumnName == "节次";
									if (flag13)
									{
										bool flag14 = !text.Equals((num - 1).ToString());
										if (flag14)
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
									else
									{
										bool flag15 = dataColumn.ColumnName != "类型";
										if (flag15)
										{
											bool flag16 = !string.IsNullOrEmpty(text);
											if (flag16)
											{
												bool flag17 = text.IndexOf("-") > -1;
												if (flag17)
												{
													List<string> list2 = text.Split(new char[]
													{
														'-'
													}).ToList<string>();
													bool flag18 = list2.Count == 2;
													if (flag18)
													{
														DateTime minValue = DateTime.MinValue;
														bool flag19 = !DateTime.TryParse(list2[0], out minValue);
														if (flag19)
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
														bool flag20 = !DateTime.TryParse(list2[1], out minValue);
														if (flag20)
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
										}
									}
									num3++;
								}
							}
						}
						num++;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0004BF68 File Offset: 0x0004A168
		private string ImportData(DataTable data)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid id = base.ModelTermInfos(this.Area_Term.CurrentColumnId.ToString()).ID;
			foreach (object obj in data.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				int number = int.Parse(dataRow["节次"].ToString());
				int lessonType = -1;
				bool flag = dataRow["类型"].ToString() == "早读";
				if (flag)
				{
					lessonType = 0;
				}
				else
				{
					bool flag2 = dataRow["类型"].ToString() == "上午";
					if (flag2)
					{
						lessonType = 1;
					}
					else
					{
						bool flag3 = dataRow["类型"].ToString() == "下午";
						if (flag3)
						{
							lessonType = 2;
						}
						else
						{
							bool flag4 = dataRow["类型"].ToString() == "晚自习";
							if (flag4)
							{
								lessonType = 3;
							}
						}
					}
				}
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
					bool flag5 = !string.IsNullOrEmpty(keyValuePair.Value);
					if (flag5)
					{
						int weekDayNum = this.GetWeekDayNum(keyValuePair.Key);
						bool flag6 = weekDayNum != 0;
						if (flag6)
						{
							List<string> list = keyValuePair.Value.Split(new char[]
							{
								'-'
							}).ToList<string>();
							this.model_timetable_config = new ECB.PC.Model.JC_TimetableConfig();
							this.model_timetable_config.SchoolColumnID = Convert.ToInt32(this.Area_Term.CurrentColumnId);
							this.model_timetable_config.SchoolColumnPath = this.Area_Term.CurrentColumnPath;
							this.model_timetable_config.TermID = id;
							this.model_timetable_config.Weekday = weekDayNum.ToString();
							this.model_timetable_config.LessonType = lessonType;
							this.model_timetable_config.Number = number;
							this.model_timetable_config.StartTime = DateTime.Parse(list[0]);
							this.model_timetable_config.EndTime = DateTime.Parse(list[1]);
							bool flag7 = this.bll_timetable_config.GetRecordCount(string.Concat(new string[]
							{
								"SchoolColumnID=",
								this.model_timetable_config.SchoolColumnID.ToString(),
								" and TermID='",
								this.model_timetable_config.TermID.ToString(),
								"' and Weekday=",
								this.model_timetable_config.Weekday,
								" and Number=",
								this.model_timetable_config.Number.ToString()
							})) <= 0;
							if (flag7)
							{
								bool flag8 = this.bll_timetable_config.Add(this.model_timetable_config);
								if (flag8)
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

		// Token: 0x060003DB RID: 987 RVA: 0x0004C4C0 File Offset: 0x0004A6C0
		private int GetWeekDayNum(string weekday)
		{
			int result = 0;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(weekday);
			if (num <= 1653351602U)
			{
				if (num != 1263030141U)
				{
					if (num != 1397251093U)
					{
						if (num == 1653351602U)
						{
							if (weekday == "星期日")
							{
								result = 7;
							}
						}
					}
					else if (weekday == "星期五")
					{
						result = 5;
					}
				}
				else if (weekday == "星期二")
				{
					result = 2;
				}
			}
			else if (num <= 3209130777U)
			{
				if (num != 2486970984U)
				{
					if (num == 3209130777U)
					{
						if (weekday == "星期一")
						{
							result = 1;
						}
					}
				}
				else if (weekday == "星期四")
				{
					result = 4;
				}
			}
			else if (num != 3326574110U)
			{
				if (num == 3929639882U)
				{
					if (weekday == "星期六")
					{
						result = 6;
					}
				}
			}
			else if (weekday == "星期三")
			{
				result = 3;
			}
			return result;
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0004C5D0 File Offset: 0x0004A7D0
		private string GetWeekDayName(string weekDayNum)
		{
			string result = "";
			uint num = <PrivateImplementationDetails>.ComputeStringHash(weekDayNum);
			if (num <= 839689206U)
			{
				if (num != 806133968U)
				{
					if (num != 822911587U)
					{
						if (num == 839689206U)
						{
							if (weekDayNum == "7")
							{
								result = "星期日";
							}
						}
					}
					else if (weekDayNum == "4")
					{
						result = "星期四";
					}
				}
				else if (weekDayNum == "5")
				{
					result = "星期五";
				}
			}
			else if (num <= 873244444U)
			{
				if (num != 856466825U)
				{
					if (num == 873244444U)
					{
						if (weekDayNum == "1")
						{
							result = "星期一";
						}
					}
				}
				else if (weekDayNum == "6")
				{
					result = "星期六";
				}
			}
			else if (num != 906799682U)
			{
				if (num == 923577301U)
				{
					if (weekDayNum == "2")
					{
						result = "星期二";
					}
				}
			}
			else if (weekDayNum == "3")
			{
				result = "星期三";
			}
			return result;
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0004C704 File Offset: 0x0004A904
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0004C704 File Offset: 0x0004A904
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindData();
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0004C710 File Offset: 0x0004A910
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			int num2 = 0;
			foreach (object obj in this.gvTimetableConfig.Rows)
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
						bool flag2 = !this.bll_timetable_config.Delete(new Guid(this.gvTimetableConfig.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (flag2)
						{
							num++;
						}
					}
				}
			}
			bool flag3 = num2 == 0;
			if (flag3)
			{
				MessageBox.ResponseScript(this, "ShowMessage('请选择要删除的记录！',0)");
			}
			else
			{
				bool flag4 = num == 0;
				if (flag4)
				{
					MessageBox.ResponseScript(this, "ShowMessage('删除成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "ShowMessage('删除失败！',2)");
				}
				this.BindData();
			}
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0004C834 File Offset: 0x0004AA34
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("课程时间表.xls", Encoding.UTF8));
			string filename = base.Server.MapPath("/ECB.PC/template/课程时间表.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0004C8A8 File Offset: 0x0004AAA8
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = this.fuStudent.PostedFile != null && this.fuStudent.PostedFile.FileName.Length > 0;
			if (flag)
			{
				bool flag2 = Path.GetExtension(this.fuStudent.PostedFile.FileName) != ".xls";
				if (flag2)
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
					bool flag3 = string.IsNullOrEmpty(value);
					if (flag3)
					{
						stringBuilder.Append(this.ImportData(excelData));
						this.BindData();
					}
					else
					{
						stringBuilder.Append(value);
					}
				}
				catch (Exception)
				{
					stringBuilder.Append("<li>文件内容格式不正确，请按照模板进行填写！</li>");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "ShowMessage('请选择Excel文件！',0)");
			}
			this.lblMessage.Text = stringBuilder.ToString();
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0004C9DC File Offset: 0x0004ABDC
		protected void btnCopy_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.Area_Term.TermId);
			if (flag)
			{
				YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.Area_Term.CurrentColumnId));
				bool flag2 = curTerm != null;
				if (flag2)
				{
					this.bll_timetable_config.DeleteByTermId(curTerm.ID);
					bool flag3 = this.bll_timetable_config.CopyConfig(new Guid(this.Area_Term.TermId), curTerm.ID) > 0;
					if (flag3)
					{
						MessageBox.ResponseScript(this, "ShowMessage('复制成功！',1)");
					}
				}
			}
		}

		// Token: 0x0400089C RID: 2204
		private YunEdu.BLL.Site_Dictionary bll_dicts = new YunEdu.BLL.Site_Dictionary();

		// Token: 0x0400089D RID: 2205
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400089E RID: 2206
		private ECB.PC.BLL.JC_TimetableConfig bll_timetable_config = new ECB.PC.BLL.JC_TimetableConfig();

		// Token: 0x0400089F RID: 2207
		private ECB.PC.Model.JC_TimetableConfig model_timetable_config = new ECB.PC.Model.JC_TimetableConfig();

		// Token: 0x040008A0 RID: 2208
		protected HtmlForm form1;

		// Token: 0x040008A1 RID: 2209
		protected Panel pnlAdminTop;

		// Token: 0x040008A2 RID: 2210
		protected Area_Term Area_Term;

		// Token: 0x040008A3 RID: 2211
		protected DropDownList ddlWeekDay;

		// Token: 0x040008A4 RID: 2212
		protected Button btnSearch;

		// Token: 0x040008A5 RID: 2213
		protected Button btnCopy;

		// Token: 0x040008A6 RID: 2214
		protected GridView gvTimetableConfig;

		// Token: 0x040008A7 RID: 2215
		protected AspNetPager AspNetPager1;

		// Token: 0x040008A8 RID: 2216
		protected Panel pnlButtons;

		// Token: 0x040008A9 RID: 2217
		protected HtmlInputButton btnAdd;

		// Token: 0x040008AA RID: 2218
		protected Button btnDelete;

		// Token: 0x040008AB RID: 2219
		protected Panel pnlImportStudent;

		// Token: 0x040008AC RID: 2220
		protected FileUpload fuStudent;

		// Token: 0x040008AD RID: 2221
		protected Button btnImport;

		// Token: 0x040008AE RID: 2222
		protected Button btnDownload;

		// Token: 0x040008AF RID: 2223
		protected Label lblMessage;
	}
}
