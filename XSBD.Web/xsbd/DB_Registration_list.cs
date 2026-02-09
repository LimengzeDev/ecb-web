using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using XSBD.BLL;
using XSBD.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Web.webservice;

namespace XSBD.Web.xsbd
{
	// Token: 0x0200000A RID: 10
	public class DB_Registration_list : AdminCommonJC
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00004A7C File Offset: 0x00002C7C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				GetRecordByPageOrder.BindDropDownList(this.ddlSchoolYear, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId = 81").Tables[0], 81, "请选择", "");
				GetRecordByPageOrder.BindDropDownList(this.ddlGrade, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=40 AND DictValue IN('11','21','31')").Tables[0], 40, "请选择", "");
				this.Bind();
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00004B04 File Offset: 0x00002D04
		protected override void OnLoadComplete(EventArgs e)
		{
			this.gvData.Columns[0].Visible = this.btnDel.Visible;
			if (this.gvData.Rows.Count == 0)
			{
				this.btnDel.Visible = false;
			}
			if (new XSBD.BLL.BD_Config().GetRecordCount("IsSmsEnable=1 AND ColumnId=" + base.modelAreaUser.ColumnID) == 0)
			{
				this.btnPush_Registration.Visible = false;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00004B98 File Offset: 0x00002D98
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.AspNetPager1.RecordCount = new XSBD.BLL.BD_Registration().GetRecordCount(this.GetWhere().ToString());
			this.gvData.DataSource = GetRecordByPageOrder.GetList("BD_Registration", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this.GetWhere().ToString(), "SchoolYear desc,CreateTime desc", null).Tables[0];
			this.gvData.DataBind();
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00004C28 File Offset: 0x00002E28
		private StringBuilder GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("ColumnId=" + base.modelAreaUser.ColumnID);
			if (!string.IsNullOrEmpty(this.ddlSchoolYear.SelectedValue.Trim()))
			{
				stringBuilder.AppendFormat(" AND SchoolYear='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlSchoolYear.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.ddlGrade.SelectedValue.Trim()))
			{
				stringBuilder.AppendFormat(" AND GradeCode='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND charindex('{0}',Name)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00004D05 File Offset: 0x00002F05
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00004D10 File Offset: 0x00002F10
		protected void btnDelete_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox.Checked)
				{
					new XSBD.BLL.BD_Registration().Delete(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
					new XSBD.BLL.BD_Registration().DeleteStudentByRegistrationId(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.Bind();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00004E10 File Offset: 0x00003010
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00004E1C File Offset: 0x0000301C
		protected void gvData_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				e.Row.Cells[3].Text = this.GetGrade(DataBinder.Eval(e.Row.DataItem, "GradeCode").ToString());
				bool flag = (bool)DataBinder.Eval(e.Row.DataItem, "IsEnable");
				ImageButton imageButton = e.Row.FindControl("imgbtnEnable") as ImageButton;
				if (imageButton != null)
				{
					if (!flag)
					{
						imageButton.ToolTip = "点击启用该报到记录";
						imageButton.OnClientClick = "return confirm('确认启用 该条记录？请慎重选择');";
					}
					else
					{
						imageButton.ToolTip = "点击取消启用该报到记录";
						imageButton.OnClientClick = "return confirm('确认取消启用 该条记录？请慎重选择');";
					}
				}
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00004EF4 File Offset: 0x000030F4
		protected void imgbtnEnable_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				XSBD.Model.BD_Registration model = new XSBD.BLL.BD_Registration().GetModel(new Guid(e.CommandArgument.ToString()));
				if (model != null && !model.IsEnable)
				{
					new XSBD.BLL.BD_Registration().UpdateEnableByColumnId(model.ColumnId.Value);
					model.IsEnable = true;
					new XSBD.BLL.BD_Registration().Update(model);
					this.Bind();
				}
				else if (model != null && model.IsEnable)
				{
					model.IsEnable = false;
					new XSBD.BLL.BD_Registration().Update(model);
					this.Bind();
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00004FB0 File Offset: 0x000031B0
		protected void btnImport_Click(object sender, EventArgs e)
		{
			try
			{
				XSBD.Model.BD_Registration bd_Registration = null;
				foreach (object obj in this.gvData.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
					if (checkBox.Checked)
					{
						bd_Registration = new XSBD.BLL.BD_Registration().GetModel(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
					}
				}
				if (bd_Registration == null)
				{
					MessageBox.Show(this, "请选择一条记录操作！");
				}
				else if (!this.fupFile.HasFile)
				{
					MessageBox.Show(this, "你没有选择导入的Excel文件！");
				}
				else if (Path.GetExtension(this.fupFile.FileName) != ".xls" && Path.GetExtension(this.fupFile.FileName) != ".xlsx")
				{
					MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
				}
				else
				{
					UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fupFile, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(base.Server.MapPath(uploadFileInfo.RelativePath));
					this.ImportData(excelData, bd_Registration);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, "出现错误：" + ex.Message);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00005198 File Offset: 0x00003398
		protected void btnImport_Fenban_Click(object sender, EventArgs e)
		{
			if (!this.fupFile.HasFile)
			{
				MessageBox.Show(this, "你没有选择导入的Excel文件！");
			}
			else if (Path.GetExtension(this.fupFile.FileName) != ".xls" && Path.GetExtension(this.fupFile.FileName) != ".xlsx")
			{
				MessageBox.Show(this, "请选择Excel格式“*.xls”的文件！");
			}
			else
			{
				UpLoad.UploadFileInfo uploadFileInfo = new UpLoad().UpLoadFileTemp(this.fupFile, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
				DataTable excelData = DataToExcel.GetExcelData(base.Server.MapPath(uploadFileInfo.RelativePath));
				this.lblMessage.Text = string.Empty;
				if (!excelData.Columns.Contains("班级"))
				{
					Label label = this.lblMessage;
					label.Text += "<li>未找到列[班级]</li>";
				}
				if (!excelData.Columns.Contains("学生姓名"))
				{
					Label label2 = this.lblMessage;
					label2.Text += "<li>未找到列[学生姓名]</li>";
				}
				if (!excelData.Columns.Contains("身份证号"))
				{
					Label label3 = this.lblMessage;
					label3.Text += "<li>未找到列[身份证号]</li>";
				}
				if (!excelData.Columns.Contains("班号"))
				{
					Label label4 = this.lblMessage;
					label4.Text += "<li>未找到列[班号]</li>";
				}
				if (!excelData.Columns.Contains("校号"))
				{
					Label label5 = this.lblMessage;
					label5.Text += "<li>未找到列[校号]</li>";
				}
				int num = 1;
				int num2 = 0;
				bool flag = false;
				bool flag2 = false;
				foreach (object obj in excelData.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DataTable dataTable = new XSBD.BLL.BD_StudentInfo().GetList(string.Concat(new object[]
					{
						"ColumnId=",
						base.modelAreaUser.ColumnID,
						"  AND IdCardNo='",
						dataRow["身份证号"],
						"'"
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						XSBD.Model.BD_StudentInfo bd_StudentInfo = new XSBD.BLL.BD_StudentInfo().DataRowToModel(dataTable.Rows[0]);
						bool flag3;
						if (string.IsNullOrEmpty(dataRow["班号"].ToString()))
						{
							flag3 = false;
						}
						else
						{
							bd_StudentInfo.ClassNo = dataRow["班号"].ToString();
							flag = true;
							flag3 = true;
						}
						bool flag4;
						if (string.IsNullOrEmpty(dataRow["校号"].ToString()))
						{
							flag4 = false;
						}
						else
						{
							bd_StudentInfo.SchoolNo = dataRow["校号"].ToString();
							flag = true;
							flag4 = true;
						}
						if (string.IsNullOrEmpty(dataRow["班级"].ToString()))
						{
							flag2 = false;
						}
						else if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new object[]
							{
								"SchoolId='",
								base.modelAreaUser.ColumnID,
								"' AND SchoolYear='",
								dataTable.Rows[0]["SchoolYear"],
								"' AND ClassName='",
								dataRow["班级"],
								"'"
							}), "*", "OrderId").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								bd_StudentInfo.ClassId = new Guid(dataTable2.Rows[0]["id"].ToString());
								bd_StudentInfo.GradeId = new Guid(dataTable2.Rows[0]["GradeId"].ToString());
								flag = true;
								flag2 = true;
							}
							else
							{
								Label label6 = this.lblMessage;
								object text = label6.Text;
								label6.Text = string.Concat(new object[]
								{
									text,
									"<li>excel第",
									num,
									"行，未找到班级：",
									dataRow["班级"],
									"</li>"
								});
							}
						}
						if (flag)
						{
							new XSBD.BLL.BD_StudentInfo().Update(bd_StudentInfo);
							num2++;
						}
						if (!flag2 && !flag3 && !flag4)
						{
							if (!flag2)
							{
								Label label7 = this.lblMessage;
								object text = label7.Text;
								label7.Text = string.Concat(new object[]
								{
									text,
									"<li>excel第",
									num,
									"行，【班级】不能为空!</li>"
								});
							}
							if (!flag3)
							{
								Label label8 = this.lblMessage;
								object text = label8.Text;
								label8.Text = string.Concat(new object[]
								{
									text,
									"<li>excel第",
									num,
									"行，【班号】不能为空!</li>"
								});
							}
							if (!flag4)
							{
								Label label9 = this.lblMessage;
								object text = label9.Text;
								label9.Text = string.Concat(new object[]
								{
									text,
									"<li>excel第",
									num,
									"行，【校号】不能为空!</li>"
								});
							}
						}
					}
					else
					{
						Label label10 = this.lblMessage;
						object text = label10.Text;
						label10.Text = string.Concat(new object[]
						{
							text,
							"<li>excel第",
							num + 2,
							"行，未找到学生：",
							dataRow["学生姓名"],
							" ",
							dataRow["身份证号"],
							"</li>"
						});
					}
					num++;
				}
				if (num2 > 0)
				{
					Label label11 = this.lblMessage;
					object text = label11.Text;
					label11.Text = string.Concat(new object[]
					{
						text,
						"<li>成功导入数据",
						num2,
						"条</li>"
					});
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000058B4 File Offset: 0x00003AB4
		protected void btnExport_Click(object sender, EventArgs e)
		{
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId in(27,33,22,28)").Tables[0];
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox.Checked)
				{
					DataTable dataTable2 = new XSBD.BLL.BD_StudentInfo().GetList("RegistrationId='" + this.gvData.DataKeys[gridViewRow.RowIndex][0] + "'").Tables[0];
					DataTable dataTable3 = new DataTable();
					dataTable3.Columns.Add("序号", typeof(int));
					dataTable3.Columns.Add("学生姓名", typeof(string));
					dataTable3.Columns.Add("性别", typeof(string));
					dataTable3.Columns.Add("出生日期", typeof(string));
					dataTable3.Columns.Add("民族", typeof(string));
					dataTable3.Columns.Add("政治面貌", typeof(string));
					dataTable3.Columns.Add("身份证号", typeof(string));
					dataTable3.Columns.Add("全国学籍号", typeof(string));
					dataTable3.Columns.Add("学籍辅号", typeof(string));
					dataTable3.Columns.Add("校号", typeof(string));
					dataTable3.Columns.Add("班号", typeof(string));
					dataTable3.Columns.Add("班级", typeof(string));
					dataTable3.Columns.Add("学号", typeof(string));
					dataTable3.Columns.Add("年级", typeof(string));
					dataTable3.Columns.Add("入学年份", typeof(string));
					dataTable3.Columns.Add("高一期中成绩", typeof(string));
					dataTable3.Columns.Add("高一期末成绩", typeof(string));
					dataTable3.Columns.Add("家庭地址", typeof(string));
					dataTable3.Columns.Add("联系电话", typeof(string));
					dataTable3.Columns.Add("中考成绩", typeof(string));
					dataTable3.Columns.Add("语文", typeof(string));
					dataTable3.Columns.Add("数学", typeof(string));
					dataTable3.Columns.Add("英语", typeof(string));
					dataTable3.Columns.Add("物理", typeof(string));
					dataTable3.Columns.Add("化学", typeof(string));
					dataTable3.Columns.Add("其他", typeof(string));
					dataTable3.Columns.Add("中考报名号", typeof(string));
					dataTable3.Columns.Add("初中毕业学校", typeof(string));
					dataTable3.Columns.Add("初中班主任", typeof(string));
					dataTable3.Columns.Add("初中担任过何职务、受过何奖励", typeof(string));
					dataTable3.Columns.Add("父亲工作单位", typeof(string));
					dataTable3.Columns.Add("父亲电话", typeof(string));
					dataTable3.Columns.Add("母亲工作单位", typeof(string));
					dataTable3.Columns.Add("母亲电话", typeof(string));
					dataTable3.Columns.Add("其他家庭成员工作单位", typeof(string));
					dataTable3.Columns.Add("其他家庭成员联系电话", typeof(string));
					dataTable3.Columns.Add("特长爱好等", typeof(string));
					for (int i = 0; i < dataTable2.Rows.Count; i++)
					{
						DataRow dataRow = dataTable3.NewRow();
						dataRow["序号"] = i + 1;
						dataRow["班级"] = GetRecordByPageOrder.GetModelField("JC_ClassInfos", "ClassName", "ID='" + dataTable2.Rows[i]["ClassId"] + "'");
						dataRow["年级"] = GetRecordByPageOrder.GetModelField("JC_GradeInfos", "GradeName", "ID='" + dataTable2.Rows[i]["GradeId"] + "'");
						dataRow["出生日期"] = (string.IsNullOrEmpty(dataTable2.Rows[i]["BirthDay"].ToString()) ? string.Empty : DateTime.Parse(dataTable2.Rows[i]["BirthDay"].ToString()).ToString("yyyy-MM-dd"));
						dataRow["学生姓名"] = dataTable2.Rows[i]["StudentName"];
						dataRow["身份证号"] = dataTable2.Rows[i]["IdCardNo"];
						dataRow["全国学籍号"] = dataTable2.Rows[i]["StudentCode"];
						dataRow["学籍辅号"] = dataTable2.Rows[i]["StuAssistNo"];
						dataRow["学号"] = dataTable2.Rows[i]["StuInClassNo"];
						dataRow["入学年份"] = dataTable2.Rows[i]["ToSchoolYear"];
						dataRow["高一期中成绩"] = dataTable2.Rows[i]["GradeOneMiddleScore"];
						dataRow["高一期末成绩"] = dataTable2.Rows[i]["GradeOneFinalScore"];
						dataRow["家庭地址"] = dataTable2.Rows[i]["HomeAddress"];
						dataRow["联系电话"] = dataTable2.Rows[i]["TelPhone"];
						dataRow["中考成绩"] = dataTable2.Rows[i]["CastResult"];
						dataRow["中考报名号"] = dataTable2.Rows[i]["RegisterNo"];
						dataRow["初中毕业学校"] = dataTable2.Rows[i]["GraduateSchool"];
						dataRow["初中班主任"] = dataTable2.Rows[i]["GraduateSchool"];
						dataRow["初中担任过何职务、受过何奖励"] = dataTable2.Rows[i]["PersonalDetail"];
						dataRow["特长爱好等"] = dataTable2.Rows[i]["Specialty"];
						dataRow["校号"] = dataTable2.Rows[i]["SchoolNo"];
						dataRow["班号"] = dataTable2.Rows[i]["ClassNo"];
						dataTable.DefaultView.RowFilter = "DictTypeId=27 AND DictValue='" + dataTable2.Rows[i]["Sex"] + "'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataRow["性别"] = dataTable.DefaultView.ToTable().Rows[0]["DictText"];
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=22 AND DictValue='" + dataTable2.Rows[i]["NationCode"] + "'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataRow["民族"] = dataTable.DefaultView.ToTable().Rows[0]["DictText"];
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=33 AND DictValue='" + dataTable2.Rows[i]["PoliticsCode"] + "'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataRow["政治面貌"] = dataTable.DefaultView.ToTable().Rows[0]["DictText"];
						}
						DataTable dataTable4 = new XSBD.BLL.BD_FamilyInfos().GetList("StudentId='" + dataTable2.Rows[i]["Id"] + "'").Tables[0];
						dataTable4.DefaultView.RowFilter = "RelationCode='51'";
						if (dataTable4.DefaultView.Count > 0)
						{
							dataRow["父亲工作单位"] = dataTable4.DefaultView.ToTable().Rows[0]["WorkUnit"];
							dataRow["父亲电话"] = dataTable4.DefaultView.ToTable().Rows[0]["TelPhone"];
						}
						dataTable4.DefaultView.RowFilter = "RelationCode='52'";
						if (dataTable4.DefaultView.Count > 0)
						{
							dataRow["母亲工作单位"] = dataTable4.DefaultView.ToTable().Rows[0]["WorkUnit"];
							dataRow["母亲电话"] = dataTable4.DefaultView.ToTable().Rows[0]["TelPhone"];
						}
						dataTable4.DefaultView.RowFilter = "RelationCode not in('51','52')";
						if (dataTable4.DefaultView.Count > 0)
						{
							dataRow["其他家庭成员工作单位"] = dataTable4.DefaultView.ToTable().Rows[0]["WorkUnit"];
							dataRow["其他家庭成员联系电话"] = dataTable4.DefaultView.ToTable().Rows[0]["TelPhone"];
						}
						DataTable dataTable5 = new XSBD.BLL.BD_StudentScore().GetList("StudentId='" + dataTable2.Rows[i]["Id"] + "'").Tables[0];
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='语文'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["语文"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='数学'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["数学"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='英语'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["英语"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='物理'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["物理"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='化学'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["化学"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable.DefaultView.RowFilter = "DictTypeId=28 AND DictText='其他'";
						if (dataTable.DefaultView.Count > 0)
						{
							dataTable5.DefaultView.RowFilter = "SubjectCode='" + dataTable.DefaultView.ToTable().Rows[0]["DictValue"] + "'";
							if (dataTable5.DefaultView.Count > 0)
							{
								dataRow["其他"] = dataTable5.DefaultView.ToTable().Rows[0]["Score"];
							}
						}
						dataTable3.Rows.Add(dataRow);
					}
					string text = gridViewRow.Cells[2].Text + gridViewRow.Cells[3].Text + "学生信息.xls";
					string text2 = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + text;
					DataToExcel.ExportEasy(dataTable3, "", text2, base.Server.MapPath("/"));
					base.Response.ContentType = "application/x-zip-compressed";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(text));
					base.Response.TransmitFile(base.Server.MapPath(text2));
					base.Response.End();
				}
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000069EC File Offset: 0x00004BEC
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("考试院录取模板.xls"));
			string filename = base.Server.MapPath("templates/考试院录取模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00006A5C File Offset: 0x00004C5C
		protected void btnDownload_Fenban_Click(object sender, EventArgs e)
		{
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + this.Context.Server.UrlEncode("学生分班模板.xls"));
			string filename = base.Server.MapPath("templates/学生分班模板.xls");
			base.Response.TransmitFile(filename);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00006ACC File Offset: 0x00004CCC
		protected void btnPush_Registration_Click(object sender, EventArgs e)
		{
			XSBD.Model.BD_Registration bd_Registration = null;
			foreach (object obj in this.gvData.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox.Checked)
				{
					bd_Registration = new XSBD.BLL.BD_Registration().GetModel(new Guid(this.gvData.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			if (bd_Registration == null)
			{
				MessageBox.Show(this, "请选择一条记录操作！");
			}
			else
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Name", typeof(string));
				dataTable.Columns.Add("UserId", typeof(string));
				dataTable.Columns.Add("Phone", typeof(string));
				dataTable.Columns.Add("Content", typeof(string));
				DataTable dataTable2 = new XSBD.BLL.BD_StudentInfo().GetList("RegistrationId='" + bd_Registration.Id + "' AND IsSendResisterInfo=0").Tables[0];
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["Name"] = dataRow["StudentName"];
					dataRow2["UserId"] = dataRow["Id"];
					dataRow2["Phone"] = dataRow["TelPhone"];
					dataRow2["Content"] = dataRow["StudentName"] + "同学：" + bd_Registration.RegistrationSms;
					dataTable.Rows.Add(dataRow2);
				}
				if (dataTable.Rows.Count > 0)
				{
					string text = sms_send.PrepareSend(CodeTable.PaymentModule.Registration, "报到通知", base.modelAreaUser, base.UserId, dataTable, false, true);
					MessageBox.ResponseScript(this, string.Concat(new string[]
					{
						"viewSmsSend('",
						base.Request.QueryString["MenuId"],
						"','",
						text,
						"');"
					}));
				}
				else
				{
					MessageBox.Show(this, "推送失败!没有学生可推送");
				}
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006DD0 File Offset: 0x00004FD0
		protected void btnDxResault_Click(object sender, EventArgs e)
		{
			if (this.hidDxPush.Value == "true")
			{
				DataTable dataTable = DataCache.Get<DataTable>(base.UserId + "sms_prepare_send");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					XSBD.Model.BD_StudentInfo model = new XSBD.BLL.BD_StudentInfo().GetModel(new Guid(dataRow["ReceiveUserId"].ToString()));
					if (model != null)
					{
						model.IsSendResisterInfo = true;
						model.SendRegisterTime = new DateTime?(DateTime.Now);
						new XSBD.BLL.BD_StudentInfo().Update(model);
					}
				}
				this.hidDxPush.Value = string.Empty;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00006ED0 File Offset: 0x000050D0
		protected void btnSync_Command(object sender, CommandEventArgs e)
		{
			if (!string.IsNullOrEmpty(e.CommandArgument.ToString()))
			{
				YunEdu.Model.JC_StudentInfos jc_StudentInfos = new YunEdu.Model.JC_StudentInfos();
				List<YunEdu.Model.JC_FamilyInfos> list = new List<YunEdu.Model.JC_FamilyInfos>();
				SyncData syncData = new SyncData();
				DataTable dataTable = new XSBD.BLL.BD_StudentInfo().GetList(string.Concat(new object[]
				{
					"RegistrationId='",
					e.CommandArgument,
					"' AND ClassId!='",
					Guid.Empty,
					"'"
				})).Tables[0];
				int num = 0;
				this.lblMessage.Text = string.Empty;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					jc_StudentInfos.ID = new Guid(dataRow["Id"].ToString());
					jc_StudentInfos.ColumnId = new int?(int.Parse(dataRow["ColumnId"].ToString()));
					jc_StudentInfos.ColumnPath = dataRow["ColumnPath"].ToString();
					jc_StudentInfos.SchoolYear = dataRow["SchoolYear"].ToString();
					jc_StudentInfos.StudentName = dataRow["StudentName"].ToString();
					jc_StudentInfos.Sex = dataRow["Sex"].ToString();
					jc_StudentInfos.BirthDay = new DateTime?(DateTime.Parse(dataRow["BirthDay"].ToString()));
					jc_StudentInfos.PoliticsCode = dataRow["PoliticsCode"].ToString();
					jc_StudentInfos.IdCardNo = dataRow["IdCardNo"].ToString();
					jc_StudentInfos.ClassID = new Guid(dataRow["ClassId"].ToString());
					jc_StudentInfos.GradeID = new Guid(dataRow["GradeId"].ToString());
					jc_StudentInfos.NationCode = dataRow["NationCode"].ToString();
					jc_StudentInfos.StudentCode = dataRow["StudentCode"].ToString();
					jc_StudentInfos.Photo = dataRow["Photo"].ToString();
					jc_StudentInfos.ToSchoolYear = new DateTime?(DateTime.Parse(dataRow["ToSchoolYear"].ToString()));
					jc_StudentInfos.HomeAddress = dataRow["HomeAddress"].ToString();
					jc_StudentInfos.Specialty = dataRow["Specialty"].ToString();
					jc_StudentInfos.StuAssistNo = dataRow["StuAssistNo"].ToString();
					jc_StudentInfos.TelPhone = dataRow["TelPhone"].ToString();
					jc_StudentInfos.CreateUserId = new Guid(dataRow["Creator"].ToString());
					jc_StudentInfos.CreateDate = new DateTime?(DateTime.Parse(dataRow["CreateTime"].ToString()));
					jc_StudentInfos.MyPhoto = dataRow["Photo"].ToString();
					jc_StudentInfos.StuInSchoolNo = dataRow["SchoolNo"].ToString();
					jc_StudentInfos.StuInClassNo = dataRow["ClassNo"].ToString();
					jc_StudentInfos.AttendSchoolCode = ((dataRow["IsStay"].ToString().ToLower() == "true") ? "2" : "1");
					list.Clear();
					DataTable dataTable2 = new XSBD.BLL.BD_FamilyInfos().GetList("StudentId='" + jc_StudentInfos.ID + "'").Tables[0];
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						YunEdu.Model.JC_FamilyInfos jc_FamilyInfos = new YunEdu.Model.JC_FamilyInfos();
						jc_FamilyInfos.ID = new Guid(dataRow2["Id"].ToString());
						if (list.Count < 2)
						{
							jc_FamilyInfos.IsGuardian = true;
						}
						jc_FamilyInfos.ColumnID = new int?(int.Parse(dataRow2["ColumnId"].ToString()));
						jc_FamilyInfos.ColumnPath = dataRow2["ColumnPath"].ToString();
						jc_FamilyInfos.Name = dataRow2["Name"].ToString();
						jc_FamilyInfos.RelationCode = dataRow2["RelationCode"].ToString();
						jc_FamilyInfos.WorkUnit = dataRow2["WorkUnit"].ToString();
						jc_FamilyInfos.Duty = dataRow2["Duty"].ToString();
						jc_FamilyInfos.TelPhone = dataRow2["TelPhone"].ToString();
						jc_FamilyInfos.StudentCode = jc_StudentInfos.StudentCode;
						list.Add(jc_FamilyInfos);
					}
					string text = syncData.SyncStudent(jc_StudentInfos, list);
					string text2 = text;
					switch (text2)
					{
					case "-2":
					{
						Label label = this.lblMessage;
						label.Text += "<li>出现错误!姓名，身份证号、地区id、年级Id、班级id 为空";
						break;
					}
					case "-3":
					{
						Label label2 = this.lblMessage;
						string text3 = label2.Text;
						label2.Text = string.Concat(new string[]
						{
							text3,
							"<li>同步失败!学生用户已经存在。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "-4":
					{
						Label label3 = this.lblMessage;
						string text3 = label3.Text;
						label3.Text = string.Concat(new string[]
						{
							text3,
							"<li>出现错误!学生用户地区不存在。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "-5":
					{
						Label label4 = this.lblMessage;
						string text3 = label4.Text;
						label4.Text = string.Concat(new string[]
						{
							text3,
							"<li>出现错误!学生用户年级数据不正确。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "-6":
					{
						Label label5 = this.lblMessage;
						string text3 = label5.Text;
						label5.Text = string.Concat(new string[]
						{
							text3,
							"<li>出现错误!学生用户班级数据不正确。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "-7":
					{
						Label label6 = this.lblMessage;
						label6.Text += "同步失败!学生角色不存在";
						return;
					}
					case "-8":
					{
						Label label7 = this.lblMessage;
						string text3 = label7.Text;
						label7.Text = string.Concat(new string[]
						{
							text3,
							"<li>同步失败!创建学生用户出错。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "-9":
					{
						Label label8 = this.lblMessage;
						string text3 = label8.Text;
						label8.Text = string.Concat(new string[]
						{
							text3,
							"<li>同步失败!添加学生信息出错。",
							jc_StudentInfos.StudentName,
							",",
							jc_StudentInfos.StudentCode,
							"</li>"
						});
						break;
					}
					case "0":
					{
						num++;
						XSBD.Model.BD_StudentInfo bd_StudentInfo = new XSBD.BLL.BD_StudentInfo().DataRowToModel(dataRow);
						bd_StudentInfo.IsExistInSystem = true;
						new XSBD.BLL.BD_StudentInfo().Update(bd_StudentInfo);
						break;
					}
					}
				}
				if (dataTable.Rows.Count == 0)
				{
					this.lblMessage.Text = "同步失败!未找到可同步的学生";
				}
				else
				{
					Label label9 = this.lblMessage;
					object text4 = label9.Text;
					label9.Text = string.Concat(new object[]
					{
						text4,
						"成功同步",
						num,
						"个学生"
					});
				}
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00007864 File Offset: 0x00005A64
		public string GetGrade(string _gradeCode)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(_gradeCode))
			{
				string selectedValue = this.ddlGrade.SelectedValue;
				this.ddlGrade.SelectedValue = _gradeCode;
				result = this.ddlGrade.SelectedItem.Text;
				this.ddlGrade.SelectedValue = selectedValue;
			}
			return result;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000078C0 File Offset: 0x00005AC0
		private void ImportData(DataTable dt, XSBD.Model.BD_Registration model_Registration)
		{
			base.CheckIsHistory(false);
			XSBD.BLL.BD_StudentInfo bd_StudentInfo = new XSBD.BLL.BD_StudentInfo();
			DataTable dataTable = new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=27").Tables[0];
			DataTable dataTable2 = new DataTable();
			dataTable2.Columns.Add("Name", typeof(string));
			dataTable2.Columns.Add("UserId", typeof(string));
			dataTable2.Columns.Add("Phone", typeof(string));
			dataTable2.Columns.Add("Content", typeof(string));
			int num = 0;
			this.lblMessage.Text = string.Empty;
			object text;
			for (int i = 0; i < dt.Rows.Count; i++)
			{
				bool flag = true;
				XSBD.Model.BD_StudentInfo bd_StudentInfo2 = new XSBD.Model.BD_StudentInfo();
				bd_StudentInfo2.RegistrationId = model_Registration.Id;
				DataTable dataTable3 = bd_StudentInfo.GetList(string.Concat(new object[]
				{
					"ColumnId=",
					model_Registration.ColumnId,
					" AND StudentCode='",
					dt.Rows[i]["学籍号"],
					"'AND StudentName='",
					dt.Rows[i]["姓名"],
					"'"
				})).Tables[0];
				if (dataTable3.Rows.Count > 0)
				{
					bd_StudentInfo2 = bd_StudentInfo.DataRowToModel(dataTable3.Rows[0]);
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["报名号"].ToString()))
				{
					bd_StudentInfo2.RegisterNo = dt.Rows[i]["报名号"].ToString();
				}
				else
				{
					Label label = this.lblMessage;
					text = label.Text;
					label.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【报名号】不能为空!</li>"
					});
					flag = false;
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["姓名"].ToString()))
				{
					bd_StudentInfo2.StudentName = dt.Rows[i]["姓名"].ToString();
				}
				else
				{
					Label label2 = this.lblMessage;
					text = label2.Text;
					label2.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【姓名】不能为空!</li>"
					});
					flag = false;
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["投档成绩"].ToString()))
				{
					bd_StudentInfo2.CastResult = int.Parse(dt.Rows[i]["投档成绩"].ToString());
				}
				else
				{
					Label label3 = this.lblMessage;
					text = label3.Text;
					label3.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【投档成绩】不能为空!</li>"
					});
					flag = false;
				}
				bd_StudentInfo2.EnrollWay = dt.Rows[i]["录取方式"].ToString();
				if (!string.IsNullOrEmpty(dt.Rows[i]["电话"].ToString()))
				{
					if (PageValidate.IsMobilePhone(dt.Rows[i]["电话"]))
					{
						bd_StudentInfo2.TelPhone = dt.Rows[i]["电话"].ToString();
					}
					else
					{
						Label label4 = this.lblMessage;
						text = label4.Text;
						label4.Text = string.Concat(new object[]
						{
							text,
							"<li>excel第",
							i + 2,
							"行，【电话】格式不正确!</li>"
						});
						flag = false;
					}
				}
				else
				{
					Label label5 = this.lblMessage;
					text = label5.Text;
					label5.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【电话】不能为空!</li>"
					});
					flag = false;
				}
				bd_StudentInfo2.Contacts = dt.Rows[i]["家庭主要联系人电话"].ToString();
				bd_StudentInfo2.GraduateSchool = dt.Rows[i]["毕业初中"].ToString();
				bd_StudentInfo2.Sex = string.Empty;
				if (dataTable.Rows.Count > 0)
				{
					dataTable.DefaultView.RowFilter = "DictText='" + dt.Rows[i]["性别"].ToString() + "'";
					if (dataTable.DefaultView.Count > 0)
					{
						bd_StudentInfo2.Sex = dataTable.DefaultView.ToTable().Rows[0]["DictValue"].ToString();
					}
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["准考证号"].ToString()))
				{
					bd_StudentInfo2.AdmissionTicket = dt.Rows[i]["准考证号"].ToString();
				}
				else
				{
					Label label6 = this.lblMessage;
					text = label6.Text;
					label6.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【姓名准考证号不能为空!</li>"
					});
					flag = false;
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["身份证号"].ToString()))
				{
					if (bd_StudentInfo.GetRecordCount(string.Concat(new object[]
					{
						"StudentName!='",
						dt.Rows[i]["姓名"],
						"' AND IdCardNo='",
						dt.Rows[i]["身份证号"].ToString(),
						"' AND ColumnId=",
						model_Registration.ColumnId
					})) > 0)
					{
						Label label7 = this.lblMessage;
						text = label7.Text;
						label7.Text = string.Concat(new object[]
						{
							text,
							"<li>excel第",
							i + 2,
							"行，【身份证号】已存在!身份证号是唯一的，不可重复身份证号</li>"
						});
						flag = false;
					}
					else if (!Regex.IsMatch(dt.Rows[i]["身份证号"].ToString(), "^\\d{17}([0-9]|X)$"))
					{
						Label label8 = this.lblMessage;
						text = label8.Text;
						label8.Text = string.Concat(new object[]
						{
							text,
							"<li>excel第",
							i + 2,
							"行，【身份证号】格式不正确!</li>"
						});
						flag = false;
					}
					else
					{
						bd_StudentInfo2.IdCardNo = dt.Rows[i]["身份证号"].ToString();
						if (bd_StudentInfo2.BirthDay == null)
						{
							bd_StudentInfo2.BirthDay = new DateTime?(DateTime.Parse(bd_StudentInfo2.IdCardNo.Substring(6, 8).Insert(6, "-").Insert(4, "-")));
						}
					}
				}
				else
				{
					Label label9 = this.lblMessage;
					text = label9.Text;
					label9.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【身份证号】不能为空!</li>"
					});
					flag = false;
				}
				if (!string.IsNullOrEmpty(dt.Rows[i]["学籍号"].ToString()))
				{
					bd_StudentInfo2.StudentCode = dt.Rows[i]["学籍号"].ToString();
				}
				else
				{
					Label label10 = this.lblMessage;
					text = label10.Text;
					label10.Text = string.Concat(new object[]
					{
						text,
						"<li>excel第",
						i + 2,
						"行，【学籍号】不能为空!</li>"
					});
					flag = false;
				}
				if (flag)
				{
					if (bd_StudentInfo2.Id != Guid.Empty && model_Registration.Id == bd_StudentInfo2.RegistrationId)
					{
						bd_StudentInfo.Update(bd_StudentInfo2);
						if (!bd_StudentInfo2.IsSendResisterInfo)
						{
							DataRow dataRow = dataTable2.NewRow();
							dataRow["Name"] = bd_StudentInfo2.StudentName;
							dataRow["UserId"] = bd_StudentInfo2.Id;
							dataRow["Phone"] = bd_StudentInfo2.TelPhone;
							dataRow["Content"] = bd_StudentInfo2.StudentName + "同学：" + model_Registration.RegistrationSms;
							dataTable2.Rows.Add(dataRow);
						}
						bd_StudentInfo2.Id = Guid.Empty;
						num++;
					}
					else if (bd_StudentInfo2.Id == Guid.Empty && model_Registration.Id == bd_StudentInfo2.RegistrationId)
					{
						bd_StudentInfo2.Creator = new Guid(base.UserId);
						bd_StudentInfo2.CreateTime = new DateTime?(DateTime.Now);
						bd_StudentInfo2.SchoolYear = model_Registration.SchoolYear;
						bd_StudentInfo2.ToSchoolYear = new DateTime?(DateTime.Parse(DateTime.Now.Year + "-09-01"));
						bd_StudentInfo2.ColumnId = model_Registration.ColumnId;
						bd_StudentInfo2.ColumnPath = model_Registration.ColumnPath;
						bd_StudentInfo2.Id = Guid.NewGuid();
						bd_StudentInfo.Add(bd_StudentInfo2);
						DataRow dataRow = dataTable2.NewRow();
						dataRow["Name"] = bd_StudentInfo2.StudentName;
						dataRow["UserId"] = bd_StudentInfo2.Id;
						dataRow["Phone"] = bd_StudentInfo2.TelPhone;
						dataRow["Content"] = bd_StudentInfo2.StudentName + "同学：" + model_Registration.RegistrationSms;
						dataTable2.Rows.Add(dataRow);
						bd_StudentInfo2.Id = Guid.Empty;
						num++;
					}
					else if (model_Registration.Id != bd_StudentInfo2.RegistrationId)
					{
						Label label11 = this.lblMessage;
						text = label11.Text;
						label11.Text = string.Concat(new object[]
						{
							text,
							"<li>excel第",
							i + 2,
							"行，学生\"",
							bd_StudentInfo2.StudentName,
							"\",\"",
							bd_StudentInfo2.StudentCode,
							"\" 已存在报到记录 导入失败!</li>"
						});
					}
				}
			}
			if (num > 0 && new XSBD.BLL.BD_Config().GetRecordCount("IsSmsEnable=1 AND ColumnId=" + model_Registration.ColumnId) > 0)
			{
				string text2 = sms_send.PrepareSend(CodeTable.PaymentModule.Registration, "报到通知", base.modelAreaUser, base.UserId, dataTable2, false, true);
				MessageBox.ResponseScript(this, string.Concat(new string[]
				{
					"viewSmsSend('",
					base.Request.QueryString["MenuId"],
					"','",
					text2,
					"');"
				}));
			}
			Label label12 = this.lblMessage;
			text = label12.Text;
			label12.Text = string.Concat(new object[]
			{
				text,
				"成功导入",
				num,
				"条数据"
			});
		}

		// Token: 0x04000035 RID: 53
		protected HtmlForm form1;

		// Token: 0x04000036 RID: 54
		protected Panel pnlAdminTop;

		// Token: 0x04000037 RID: 55
		protected DropDownList ddlSchoolYear;

		// Token: 0x04000038 RID: 56
		protected DropDownList ddlGrade;

		// Token: 0x04000039 RID: 57
		protected TextBox txtKeywords;

		// Token: 0x0400003A RID: 58
		protected Button btnSearch;

		// Token: 0x0400003B RID: 59
		protected HtmlInputButton btnAdd;

		// Token: 0x0400003C RID: 60
		protected Button btnDel;

		// Token: 0x0400003D RID: 61
		protected Button btnDownload;

		// Token: 0x0400003E RID: 62
		protected Button btnDownload_Fenban;

		// Token: 0x0400003F RID: 63
		protected HtmlGenericControl selectFile;

		// Token: 0x04000040 RID: 64
		protected FileUpload fupFile;

		// Token: 0x04000041 RID: 65
		protected Button btnImport;

		// Token: 0x04000042 RID: 66
		protected Button btnImport_Fenban;

		// Token: 0x04000043 RID: 67
		protected Button btnExport;

		// Token: 0x04000044 RID: 68
		protected Button btnPush_Registration;

		// Token: 0x04000045 RID: 69
		protected HiddenField hidDxPush;

		// Token: 0x04000046 RID: 70
		protected Button btnDxResault;

		// Token: 0x04000047 RID: 71
		protected GridView gvData;

		// Token: 0x04000048 RID: 72
		protected Panel pnlPage;

		// Token: 0x04000049 RID: 73
		protected AspNetPager AspNetPager1;

		// Token: 0x0400004A RID: 74
		protected Label lblMessage;
	}
}
