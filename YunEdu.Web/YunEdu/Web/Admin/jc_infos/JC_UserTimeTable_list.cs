using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x020001B5 RID: 437
	public class JC_UserTimeTable_list : AdminCommonJC
	{
		// Token: 0x06000CA2 RID: 3234 RVA: 0x00115BDC File Offset: 0x00113DDC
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

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00115C58 File Offset: 0x00113E58
		protected void Page_Render(object sender, EventArgs e)
		{
			if (this.Area_Class1.CurrentLevel > 3)
			{
				this.Bind();
			}
			this.OnLoadComplete(e);
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00115C94 File Offset: 0x00113E94
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
			if (base.RoleLevel.Contains(7.ToString()))
			{
				this.pnlButtons.Visible = false;
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00115CEC File Offset: 0x00113EEC
		private void Bind()
		{
			string strWhere = this.GetWhere().ToString();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_UserTimeTable LEFT JOIN BM_Areas ON ColumnID = JC_UserTimeTable.SchoolColumnID LEFT JOIN JC_ClassInfos ON JC_ClassInfos.ID = JC_UserTimetable.ClassID", strWhere, null);
			this.gvData.DataSource = GetRecordByPageOrder.GetList("JC_UserTimeTable LEFT JOIN BM_Areas ON ColumnID = JC_UserTimeTable.SchoolColumnID LEFT JOIN JC_ClassInfos ON JC_ClassInfos.ID = JC_UserTimetable.ClassID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "JC_UserTimeTable.*,areaname,classname", strWhere, "COLUMNid,JC_ClassInfos.ClassName", null);
			this.gvData.DataBind();
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00115D60 File Offset: 0x00113F60
		private StringBuilder GetWhere()
		{
			base.CheckIsHistory(this.Area_Class1.IsHistory);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Weekday = (SELECT MIN(weekday) FROM JC_UserTimeTable) ");
			stringBuilder.AppendFormat(" and(CHARINDEX('{0}|',JC_UserTimeTable.SchoolColumnPath)>0 OR JC_UserTimeTable.SchoolColumnID={1}) ", this.Area_Class1.CurrentColumnPath, this.Area_Class1.CurrentColumnId);
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				stringBuilder.AppendFormat(" and JC_UserTimeTable.ClassID = '{0}' ", this.Area_Class1.ClassId);
			}
			else if (!string.IsNullOrEmpty(this.Area_Class1.GradeId))
			{
				stringBuilder.AppendFormat(" and JC_UserTimeTable.GradeID = '{0}' ", this.Area_Class1.GradeId);
			}
			if (!string.IsNullOrEmpty(this.Area_Class1.TermId))
			{
				stringBuilder.AppendFormat(" and JC_UserTimeTable.TermId = '{0}' ", this.Area_Class1.TermId);
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				stringBuilder.AppendFormat(" and JC_UserTimeTable.ClassID IN(select JC_StudentInfos.ClassID from JC_StudentInfos INNER JOIN JC_FamilyInfos ON JC_FamilyInfos.StudentId=JC_StudentInfos.ID WHERE JC_StudentInfos.ClassID = JC_UserTimeTable.ClassID and JC_FamilyInfos.UserId = '" + base.UserId + "')", new object[0]);
			}
			return stringBuilder;
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00115E70 File Offset: 0x00114070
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

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00115EA8 File Offset: 0x001140A8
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

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00115EF4 File Offset: 0x001140F4
		public string GetStudentName(object obj)
		{
			string result = string.Empty;
			if (obj != null)
			{
				YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(obj.ToString()));
				if (model != null)
				{
					result = model.StudentName;
				}
			}
			return result;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00115F2B File Offset: 0x0011412B
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00115F34 File Offset: 0x00114134
		protected void gvData_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Edit")
			{
				base.Response.Redirect(string.Concat(new string[]
				{
					"JC_UserTimeTable_edit.aspx?t=",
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
					"JC_UserTimeTable_Show.aspx?t=",
					DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
					"&ID=",
					e.CommandArgument.ToString(),
					"&CtlId=btnShow&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0011604C File Offset: 0x0011424C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("JC_UserTimeTable_edit.aspx?t=" + DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]) + "&CtlId=btnAdd&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x001160A4 File Offset: 0x001142A4
		protected void btnDelSelect_Click(object sender, EventArgs e)
		{
			for (int i = 0; i < this.gvData.Rows.Count; i++)
			{
				string value = ((HiddenField)this.gvData.Rows[i].FindControl("hfldId")).Value;
				CheckBox checkBox = (CheckBox)this.gvData.Rows[i].FindControl("chkItem1");
				if (checkBox.Checked)
				{
					new YunEdu.BLL.JC_UserTimeTable().Delete((Guid)this.gvData.DataKeys[i]["UserID"], (Guid)this.gvData.DataKeys[i]["TermID"]);
					new YunEdu.BLL.JC_EC_User().Delete((Guid)this.gvData.DataKeys[i]["UserID"], (Guid)this.gvData.DataKeys[i]["TermID"]);
				}
			}
			this.Bind();
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x001161C0 File Offset: 0x001143C0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x001161C8 File Offset: 0x001143C8
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("选修课表模版.xls"));
			string filename = base.Server.MapPath("/Admin/jc_infos/templates/选修课表模版.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00116234 File Offset: 0x00114434
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.Area_Class1.CurrentLevel.Value < 4)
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
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.RelativePath);
					base.CheckIsHistory(false);
					this.ImportData(excelData);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0011633C File Offset: 0x0011453C
		private void ImportData(DataTable dt)
		{
			DataTable dataTable = null;
			if (!this.CheckExcel(dt, out dataTable))
			{
				if (dataTable.Rows.Count > 0)
				{
					dataTable = dataTable.DefaultView.ToTable();
					string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "核验结果" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".xls";
					string rootPath = base.Server.MapPath("/");
					DataToExcel.ExportEasy(dataTable, "", text, rootPath);
					this.lblMessage.Text = "<a href=\"" + text + "\">核验结果下载地址，请点击链接地址或点击鼠标右键后选择<目标另存为>下载</a>";
				}
				MessageBox.Show(this, "导入失败！请下载核验结果查看详细错误信息。");
				return;
			}
			YunEdu.BLL.JC_UserTimeTable jc_UserTimeTable = new YunEdu.BLL.JC_UserTimeTable();
			YunEdu.Model.JC_UserTimeTable jc_UserTimeTable2 = new YunEdu.Model.JC_UserTimeTable();
			YunEdu.BLL.BM_Areas bm_Areas = new YunEdu.BLL.BM_Areas();
			YunEdu.Model.BM_Areas bm_Areas2 = new YunEdu.Model.BM_Areas();
			foreach (object obj in dt.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (string.IsNullOrWhiteSpace(dataRow["班级"].ToString()))
				{
					break;
				}
				bm_Areas2 = bm_Areas.GetModel(this.Area_Class1.CurrentColumnId.Value);
				DataSet list = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
				{
					"SchoolId=",
					this.Area_Class1.CurrentColumnId,
					" and ClassName='",
					dataRow["班级"],
					"' "
				}), "*", "OrderId");
				DataSet list2 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
				{
					"StudentName='",
					dataRow["学生"],
					"' and ClassID='",
					list.Tables[0].Rows[0]["ID"].ToString(),
					"'"
				}));
				string input = list.Tables[0].Rows[0]["ID"].ToString();
				string input2 = list.Tables[0].Rows[0]["GradeId"].ToString();
				string text2 = list2.Tables[0].Rows[0]["ID"].ToString();
				string text3 = "";
				for (int i = 1; i <= 7; i++)
				{
					switch (i)
					{
					case 1:
						text3 = "星期一";
						break;
					case 2:
						text3 = "星期二";
						break;
					case 3:
						text3 = "星期三";
						break;
					case 4:
						text3 = "星期四";
						break;
					case 5:
						text3 = "星期五";
						break;
					case 6:
						text3 = "星期六";
						break;
					case 7:
						text3 = "星期七";
						break;
					}
					if (dataRow.Table.Columns.Contains(text3) && dataRow[text3].ToString().Trim() != "")
					{
						string text4 = i + "|" + dataRow["节次"].ToString();
						DataSet list3 = new YunEdu.BLL.JC_ElectiveCourses().GetList(string.Concat(new object[]
						{
							"SchoolColumnId='",
							this.Area_Class1.CurrentColumnId,
							"' and CourseName='",
							dataRow[text3].ToString().Trim(),
							"' and CourseTime like '%",
							text4,
							",%'"
						}));
						Guid ecid = Guid.Parse(list3.Tables[0].Rows[0]["ID"].ToString());
						int num;
						if (jc_UserTimeTable.GetRecordCount(string.Concat(new object[]
						{
							"UserID='",
							text2,
							"' and Weekday=",
							i
						})) > 0)
						{
							jc_UserTimeTable2 = jc_UserTimeTable.GetModelList(string.Concat(new object[]
							{
								"UserID='",
								text2,
								"' and Weekday=",
								i
							}))[0];
							num = 1;
						}
						else
						{
							jc_UserTimeTable2 = new YunEdu.Model.JC_UserTimeTable();
							num = 0;
						}
						jc_UserTimeTable2.UserID = new Guid(text2);
						jc_UserTimeTable2.StudentCode = new YunEdu.BLL.JC_StudentInfos().GetModel(jc_UserTimeTable2.UserID).StudentCode;
						jc_UserTimeTable2.SchoolColumnID = new int?(bm_Areas2.ColumnID);
						jc_UserTimeTable2.SchoolColumnPath = bm_Areas2.ColumnPath;
						jc_UserTimeTable2.GradeID = Guid.Parse(input2);
						jc_UserTimeTable2.ClassID = Guid.Parse(input);
						jc_UserTimeTable2.TermID = Guid.Parse(dataRow["TermID"].ToString());
						jc_UserTimeTable2.SchoolYear = base.ModelTermInfos(bm_Areas2.ColumnID.ToString()).SchoolYear;
						jc_UserTimeTable2.Weekday = i.ToString();
						string key;
						switch (key = dataRow["节次"].ToString())
						{
						case "1":
							jc_UserTimeTable2.Class1 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 1, jc_UserTimeTable2);
							break;
						case "2":
							jc_UserTimeTable2.Class2 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 2, jc_UserTimeTable2);
							break;
						case "3":
							jc_UserTimeTable2.Class3 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 3, jc_UserTimeTable2);
							break;
						case "4":
							jc_UserTimeTable2.Class4 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 4, jc_UserTimeTable2);
							break;
						case "5":
							jc_UserTimeTable2.Class5 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 5, jc_UserTimeTable2);
							break;
						case "6":
							jc_UserTimeTable2.Class6 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 6, jc_UserTimeTable2);
							break;
						case "7":
							jc_UserTimeTable2.Class7 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 7, jc_UserTimeTable2);
							break;
						case "8":
							jc_UserTimeTable2.Class8 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 8, jc_UserTimeTable2);
							break;
						case "9":
							jc_UserTimeTable2.Class9 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 9, jc_UserTimeTable2);
							break;
						case "10":
							jc_UserTimeTable2.Class10 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 10, jc_UserTimeTable2);
							break;
						case "11":
							jc_UserTimeTable2.Class11 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 11, jc_UserTimeTable2);
							break;
						case "12":
							jc_UserTimeTable2.Class12 = YunEdu.BLL.JC_EC_User.EC_UserHandler(ecid, 12, jc_UserTimeTable2);
							break;
						}
						if (num == 0)
						{
							jc_UserTimeTable.Add(jc_UserTimeTable2);
						}
						else
						{
							jc_UserTimeTable.Update(jc_UserTimeTable2);
						}
					}
				}
			}
			this.lblMessage.Text = "导入成功";
			this.Bind();
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00116AF4 File Offset: 0x00114CF4
		private bool CheckExcel(DataTable dt, out DataTable errorDT)
		{
			errorDT = dt;
			errorDT.Columns.Add("校验结果", typeof(object));
			errorDT.Columns.Add("错误原因", typeof(object));
			bool flag = false;
			DataSet list = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId =63");
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			string empty = string.Empty;
			if (dt.Columns.Contains("班级"))
			{
				flag2 = true;
			}
			if (dt.Columns.Contains("节次"))
			{
				flag3 = true;
			}
			if (dt.Columns.Contains("学生"))
			{
				flag5 = true;
			}
			for (int i = 0; i < list.Tables[0].Rows.Count; i++)
			{
				if (dt.Columns.Contains(list.Tables[0].Rows[i]["DictText"].ToString().Trim()))
				{
					flag4 = true;
					break;
				}
			}
			DataRow dataRow = errorDT.NewRow();
			if (!flag2)
			{
				DataRow dataRow2;
				(dataRow2 = dataRow)["错误原因"] = dataRow2["错误原因"] + "“班级”标题未找到";
			}
			if (!flag3)
			{
				DataRow dataRow3;
				(dataRow3 = dataRow)["错误原因"] = dataRow3["错误原因"] + "“节次”标题未找到";
			}
			if (!flag4)
			{
				DataRow dataRow4;
				(dataRow4 = dataRow)["错误原因"] = dataRow4["错误原因"] + "“星期”标题未找到";
			}
			if (!flag5)
			{
				DataRow dataRow5;
				(dataRow5 = dataRow)["错误原因"] = dataRow5["错误原因"] + "“学生”标题未找到";
			}
			if (flag2 && flag4 && flag3 && flag5)
			{
				flag = true;
				if (flag)
				{
					YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(this.Area_Class1.CurrentColumnId.Value.ToString());
					if (jc_TermInfos == null)
					{
						dataRow = errorDT.NewRow();
						dataRow["效验结果"] = "错误";
						dataRow["错误原因"] = "没有设置当前学期";
						errorDT.Rows.Add(dataRow);
						return false;
					}
					dt.Columns.Add("TermID", typeof(object));
					DataTable dataTable = dt.DefaultView.ToTable(true, new string[]
					{
						"班级"
					});
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						if (!string.IsNullOrEmpty(dataTable.Rows[j]["班级"].ToString()))
						{
							DataSet list2 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
							{
								"SchoolId=",
								this.Area_Class1.CurrentColumnId,
								" and ClassName='",
								dataTable.Rows[j]["班级"],
								"' "
							}), "*", "OrderId");
							if (list2.Tables[0].Rows.Count == 0)
							{
								errorDT.Rows[j]["校验结果"] = "错误";
								DataRow dataRow7;
								DataRow dataRow6 = dataRow7 = errorDT.Rows[j];
								string columnName = "错误原因";
								object obj = dataRow7["错误原因"];
								dataRow6[columnName] = string.Concat(new object[]
								{
									obj,
									" 导入数据，班级：“",
									dataTable.Rows[j]["班级"],
									"”不存在！"
								});
								flag = false;
								return flag;
							}
							DataSet list3 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Concat(new object[]
							{
								"StudentName='",
								dt.Rows[j]["学生"],
								"' and ClassID='",
								list2.Tables[0].Rows[0]["ID"].ToString(),
								"'"
							}));
							if (list3.Tables[0].Rows.Count == 0)
							{
								errorDT.Rows[j]["校验结果"] = "错误";
								DataRow dataRow9;
								DataRow dataRow8 = dataRow9 = errorDT.Rows[j];
								string columnName2 = "错误原因";
								object obj2 = dataRow9["错误原因"];
								dataRow8[columnName2] = string.Concat(new object[]
								{
									obj2,
									" 导入数据，学生：“",
									dt.Rows[j]["学生"],
									"”不存在！"
								});
								flag = false;
								return flag;
							}
						}
					}
					int num = 0;
					foreach (object obj3 in dt.Rows)
					{
						DataRow dataRow10 = (DataRow)obj3;
						num++;
						string text = "";
						for (int k = 1; k <= 7; k++)
						{
							switch (k)
							{
							case 1:
								text = "星期一";
								break;
							case 2:
								text = "星期二";
								break;
							case 3:
								text = "星期三";
								break;
							case 4:
								text = "星期四";
								break;
							case 5:
								text = "星期五";
								break;
							case 6:
								text = "星期六";
								break;
							case 7:
								text = "星期七";
								break;
							}
							if (dataRow10.Table.Columns.Contains(text) && dataRow10[text].ToString().Trim() != "")
							{
								string text2 = k + "|" + dataRow10["节次"].ToString();
								if (new YunEdu.BLL.JC_ElectiveCourses().GetRecordCount(string.Concat(new object[]
								{
									"SchoolColumnId=",
									this.Area_Class1.CurrentColumnId,
									" and CourseName='",
									dataRow10[text].ToString().Trim(),
									"' and CourseTime like '%",
									text2,
									",%'"
								})) == 0)
								{
									errorDT.Rows[num - 1]["校验结果"] = "错误";
									DataRow dataRow12;
									DataRow dataRow11 = dataRow12 = errorDT.Rows[num - 1];
									string columnName3 = "错误原因";
									object obj4 = dataRow12["错误原因"];
									dataRow11[columnName3] = string.Concat(new object[]
									{
										obj4,
										dataRow10[text].ToString().Trim(),
										" 不存在于",
										text,
										"第",
										dataRow10["节次"].ToString(),
										"节！"
									});
									flag = false;
								}
								else
								{
									string text3 = new YunEdu.BLL.JC_ClassInfos().GetModelList(string.Concat(new object[]
									{
										"SchoolId='",
										this.Area_Class1.CurrentColumnId,
										"' and ClassName='",
										dataRow10["班级"],
										"' "
									}), "*", "OrderId")[0].ID.ToString();
									int recordCount = new YunEdu.BLL.JC_Timetable().GetRecordCount(string.Concat(new object[]
									{
										"SchoolColumnId='",
										this.Area_Class1.CurrentColumnId,
										"' and TermID='",
										jc_TermInfos.ID,
										"' and ClassID='",
										text3,
										"' and WeekDay=",
										k,
										" and Class",
										dataRow10["节次"].ToString(),
										" >0"
									}));
									if (recordCount > 0)
									{
										errorDT.Rows[num - 1]["校验结果"] = "错误";
										DataRow dataRow14;
										DataRow dataRow13 = dataRow14 = errorDT.Rows[num - 1];
										string columnName4 = "错误原因";
										object obj5 = dataRow14["错误原因"];
										dataRow13[columnName4] = string.Concat(new object[]
										{
											obj5,
											text,
											"第",
											dataRow10["节次"].ToString(),
											"节存在必修课。"
										});
										flag = false;
									}
									else
									{
										dt.Rows[num - 1]["TermID"] = jc_TermInfos.ID;
									}
								}
							}
						}
					}
				}
				return flag;
			}
			dataRow["校验结果"] = "错误";
			errorDT.Rows.Add(dataRow);
			return false;
		}

		// Token: 0x04001B65 RID: 7013
		private string _strWhere = "";

		// Token: 0x04001B66 RID: 7014
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001B67 RID: 7015
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001B68 RID: 7016
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001B69 RID: 7017
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001B6A RID: 7018
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001B6B RID: 7019
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001B6C RID: 7020
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x04001B6D RID: 7021
		private YunEdu.Model.JC_StudentInfos modelStudent = new YunEdu.Model.JC_StudentInfos();

		// Token: 0x04001B6E RID: 7022
		private Guid _ID;

		// Token: 0x04001B6F RID: 7023
		private string _studentId = string.Empty;

		// Token: 0x04001B70 RID: 7024
		private string _preUrl = string.Empty;

		// Token: 0x04001B71 RID: 7025
		protected HtmlForm form1;

		// Token: 0x04001B72 RID: 7026
		protected Panel pnlButtons;

		// Token: 0x04001B73 RID: 7027
		protected Area_Class Area_Class1;

		// Token: 0x04001B74 RID: 7028
		protected Button btnSearch;

		// Token: 0x04001B75 RID: 7029
		protected Button btnDel;

		// Token: 0x04001B76 RID: 7030
		protected Button btnAdd;

		// Token: 0x04001B77 RID: 7031
		protected Panel pnlMb;

		// Token: 0x04001B78 RID: 7032
		protected Button btnDownload;

		// Token: 0x04001B79 RID: 7033
		protected FileUpload fupScore;

		// Token: 0x04001B7A RID: 7034
		protected Button btnImport;

		// Token: 0x04001B7B RID: 7035
		protected GridView gvData;

		// Token: 0x04001B7C RID: 7036
		protected Panel pnlPage;

		// Token: 0x04001B7D RID: 7037
		protected AspNetPager AspNetPager1;

		// Token: 0x04001B7E RID: 7038
		protected Label lblMessage;
	}
}
