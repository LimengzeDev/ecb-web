using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using TCSBM.BLL;
using TCSBM.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Web.Admin.sms;

namespace TCSBM.Web.tcsbm
{
	// Token: 0x02000007 RID: 7
	public class TCSBM_CheckStudent_list : AdminCommonJC
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000052D0 File Offset: 0x000034D0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				Guid.TryParse(base.Request.QueryString["id"], out this.RecordId);
			}
			if (!base.IsPostBack)
			{
				this.Bind();
				this.ddlProject.DataSource = new TCSBM.BLL.TCSBM_EnrolItem().GetList("ColumnId=" + base.modelAreaUser.ColumnID);
				this.ddlProject.DataTextField = "Name";
				this.ddlProject.DataValueField = "Id";
				this.ddlProject.DataBind();
				this.ddlProject.Items.Insert(0, new ListItem("==报考项目===", ""));
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000053B4 File Offset: 0x000035B4
		private void Bind()
		{
			int pageSize = 30;
			int.TryParse(this.ddlPageSize.SelectedValue, out pageSize);
			this.AspNetPager1.PageSize = pageSize;
			this.AspNetPager1.RecordCount = this.bllStudent.GetRecordCount(this._getWhere());
			this.gvInfo.DataSource = this.bllStudent.GetListByPage(this._getWhere(), "", this.AspNetPager1.StartRecordIndex, this.AspNetPager1.EndRecordIndex);
			this.gvInfo.DataBind();
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00005448 File Offset: 0x00003648
		private string _getWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("RecordId='" + this.RecordId + "'");
			string selectedValue = this.ddlStatus.SelectedValue;
			if (selectedValue != null)
			{
				if (!(selectedValue == "0"))
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (!(selectedValue == "3"))
							{
								if (!(selectedValue == "4"))
								{
									if (selectedValue == "5")
									{
										stringBuilder.Append("AND MatriculateUserId!='" + Guid.Empty + "'AND IsMatriculate=0 ");
									}
								}
								else
								{
									stringBuilder.Append("AND IsMatriculate=1 ");
								}
							}
							else
							{
								stringBuilder.Append("AND IsChecked=1 AND CheckResult=0 ");
							}
						}
						else
						{
							stringBuilder.Append("AND IsChecked=1 AND CheckResult=1 ");
						}
					}
					else
					{
						stringBuilder.Append("AND IsChecked=1 ");
					}
				}
				else
				{
					stringBuilder.Append("AND IsChecked=0 ");
				}
			}
			if (!string.IsNullOrEmpty(this.ddlProject.SelectedValue))
			{
				stringBuilder.Append("AND CHARINDEX('|'+(SELECT Code FROM TCSBM_EnrolItem WHERE Id=" + this.ddlProject.SelectedValue + ")+'|',EnrolItem)>0 ");
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				selectedValue = this.ddlOption.SelectedValue;
				if (selectedValue != null)
				{
					if (!(selectedValue == "1"))
					{
						if (!(selectedValue == "2"))
						{
							if (!(selectedValue == "3"))
							{
								if (!(selectedValue == "4"))
								{
									if (selectedValue == "5")
									{
										stringBuilder.AppendFormat("AND CHARINDEX('{0}',PermitNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
									}
								}
								else
								{
									stringBuilder.AppendFormat("AND CHARINDEX('{0}',IdCardNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
								}
							}
							else
							{
								stringBuilder.AppendFormat("AND CHARINDEX('{0}',EnrolNo)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
							}
						}
						else
						{
							stringBuilder.AppendFormat("AND CHARINDEX('{0}',GraduateSchool)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
						}
					}
					else
					{
						stringBuilder.AppendFormat("AND CHARINDEX('{0}',StudentName)>0 ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000056AF File Offset: 0x000038AF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000056B9 File Offset: 0x000038B9
		protected override void OnLoadComplete(EventArgs e)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000056BC File Offset: 0x000038BC
		protected void btnPass_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					TCSBM.Model.TCSBM_StudentInfo model = this.bllStudent.GetModel(id);
					if (model != null && this.bllScore.GetRecordCount("StudentId='" + model.Id + "'") == 0)
					{
						model.IsChecked = true;
						model.CheckTime = new DateTime?(DateTime.Now);
						model.CheckUserId = new Guid(base.UserId);
						model.CheckResult = true;
						if (model.PermitNo == "")
						{
							string[] array = model.EnrolItem.Split(new string[]
							{
								"|"
							}, StringSplitOptions.RemoveEmptyEntries);
							int num = this.bllStudent.GetRecordCount(string.Concat(new object[]
							{
								"RecordId='",
								model.RecordId,
								"'AND CHARINDEX('",
								array[array.Length - 1],
								"',PermitNo)>0"
							})) + 1;
							model.PermitNo = DateTime.Now.Year + array[array.Length - 1] + num.ToString().PadLeft(3, '0');
						}
						if (this.bllStudent.Update(model) && !model.IsSendCheckResult)
						{
							model.IsSendCheckResult = true;
							model.SendCheckResultTime = new DateTime?(DateTime.Now);
							DataTable dataTable = new DataTable();
							dataTable.Columns.Add("Name", typeof(string));
							dataTable.Columns.Add("UserId", typeof(string));
							dataTable.Columns.Add("Phone", typeof(string));
							string content = model.StudentName + "同学您好，你已通过特长生报名审核，请登录网页下载打印准考证号,查询密码：" + model.LoginPassword;
							dataTable.Rows.Add(new object[]
							{
								model.StudentName,
								model.Id,
								model.TelPhone
							});
							if (sms_send.SendMessage(sms_send.PrepareSendTable(CodeTable.PaymentModule.TCSBMResult, "特长生报名", base.modelAreaUser, base.UserId, dataTable, content)))
							{
								this.bllStudent.Update(model);
							}
						}
					}
				}
			}
			this.Bind();
			MessageBox.ResponseScript(this, "layer.alter(\"审核成功!\",{icon:6})");
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005A14 File Offset: 0x00003C14
		protected void btnNoPass_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					TCSBM.Model.TCSBM_StudentInfo model = this.bllStudent.GetModel(id);
					if (model != null && this.bllScore.GetRecordCount("StudentId='" + model.Id + "'") == 0)
					{
						model.IsChecked = true;
						model.CheckTime = new DateTime?(DateTime.Now);
						model.CheckUserId = new Guid(base.UserId);
						model.CheckResult = false;
						this.bllStudent.Update(model);
					}
				}
			}
			this.Bind();
			MessageBox.ResponseScript(this, "layer.alter(\"审核成功!\",{icon:6})");
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005B88 File Offset: 0x00003D88
		protected void btnImportScore_Click(object sender, EventArgs e)
		{
			if (this.bllRecords.GetRecordCount("Id='" + this.RecordId + "'") > 0)
			{
				TCSBM.Model.TCSBM_EnrolItem tcsbm_EnrolItem = new TCSBM.Model.TCSBM_EnrolItem();
				if (this.ddlProject.SelectedValue == "" || (tcsbm_EnrolItem = this.bllItem.GetModel(int.Parse(this.ddlProject.SelectedValue))) == null)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择报考项目!\")");
				}
				else
				{
					DataTable dataTable = new TCSBM.BLL.TCSBM_TestItem().GetList("EnrolItemId=" + tcsbm_EnrolItem.Id).Tables[0];
					if (dataTable.Rows.Count == 0)
					{
						MessageBox.ResponseScript(this, "layer.alert(\"报考项目：未找到考试项目!\",{icon:5})");
					}
					else if (this.fupScore.PostedFile.FileName.Length == 0 || this.fupScore.PostedFile.ContentLength == 0)
					{
						MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
					}
					else if (!this.fupScore.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
					{
						MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
					}
					else
					{
						UpLoad upLoad = new UpLoad();
						UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
						DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
						StringBuilder stringBuilder = new StringBuilder();
						if (excelData.Columns.Count > 0)
						{
							if (!excelData.Columns.Contains("姓名"))
							{
								stringBuilder.Append("<li>未找到标题列“姓名”</li>");
							}
							if (!excelData.Columns.Contains("身份证号码"))
							{
								stringBuilder.Append("<li>未找到标题列“身份证号码”</li>");
							}
							if (stringBuilder.Length > 0)
							{
								return;
							}
							int num = 0;
							DataTable dataTable2 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"RecordId='",
								this.RecordId,
								"'AND CHARINDEX('|",
								tcsbm_EnrolItem.Code,
								"|',EnrolItem)>0"
							})).Tables[0];
							for (int i = 0; i < excelData.Rows.Count; i++)
							{
								TCSBM.Model.TCSBM_TestScore tcsbm_TestScore = new TCSBM.Model.TCSBM_TestScore();
								dataTable2.DefaultView.RowFilter = string.Concat(new object[]
								{
									"StudentName='",
									excelData.Rows[i]["姓名"],
									"'AND IdCardNo='",
									excelData.Rows[i]["身份证号码"],
									"'"
								});
								if (dataTable2.DefaultView.Count > 0)
								{
									bool flag = false;
									tcsbm_TestScore.StudentId = Guid.Parse(dataTable2.DefaultView.ToTable().Rows[0]["Id"].ToString());
									foreach (object obj in dataTable.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										if (excelData.Columns.Contains(dataRow["Name"].ToString()) && !string.IsNullOrEmpty(excelData.Rows[i][dataRow["Name"].ToString()].ToString()))
										{
											tcsbm_TestScore.ItemId = new int?(int.Parse(dataRow["Id"].ToString()));
											decimal value = 0m;
											decimal.TryParse(excelData.Rows[i][dataRow["Name"].ToString()].ToString(), out value);
											tcsbm_TestScore.ItemScore = new decimal?(value);
											this.bllScore.Delete(tcsbm_TestScore.StudentId, tcsbm_TestScore.ItemId.Value);
											if (this.bllScore.Add(tcsbm_TestScore))
											{
												flag = true;
											}
										}
										else
										{
											dataRow.Delete();
										}
									}
									if (flag)
									{
										num++;
									}
								}
								else
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>excel第",
										i + 2,
										"行：考试项目【",
										this.ddlProject.SelectedItem.Text,
										"】未找到该学生【",
										excelData.Rows[i]["姓名"],
										"】身份证号码【",
										excelData.Rows[i]["身份证号码"],
										"】报名，请检查姓名、身份证号码是否错误!</li>"
									}));
								}
							}
							stringBuilder.Append("<li>导入成功" + num + "条学生成绩</li>");
							this.Bind();
						}
						this.lblMsg.Text = stringBuilder.ToString();
					}
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00006168 File Offset: 0x00004368
		protected void btnExportList_Click(object sender, EventArgs e)
		{
			DataSet list = this.bllStudent.GetList("RecordId='" + this.RecordId + "'");
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "/报名统计表" + DateTime.Now.ToString("yyyy-MM-dd") + ".xls";
				this.ExportEasy(list.Tables[0], text, base.Server.MapPath("/"));
				base.Response.Clear();
				base.Response.ContentType = "application/x-zip-compressed";
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("报名统计表" + DateTime.Now.ToString("yyyy-MM-dd") + ".xls", Encoding.UTF8));
				string filename = base.Server.MapPath(text);
				base.Response.TransmitFile(filename);
			}
			else
			{
				MessageBox.ResponseScript(this, "layer.msg('无审核通过的报名信息')");
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000062B4 File Offset: 0x000044B4
		private void ExportEasy(DataTable dt, string strFileName, string rootPath)
		{
			HSSFWorkbook hssfworkbook = new HSSFWorkbook();
			HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
			HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
			HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
			hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
			HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
			hssfsheet.SetColumnWidth(0, 1536);
			hssfsheet.SetColumnWidth(1, 2048);
			hssfsheet.SetColumnWidth(2, 2048);
			hssfsheet.SetColumnWidth(3, 5120);
			hssfsheet.SetColumnWidth(4, 5120);
			hssfsheet.SetColumnWidth(5, 7168);
			hssfsheet.SetColumnWidth(6, 3072);
			hssfsheet.SetColumnWidth(7, 2048);
			hssfsheet.SetColumnWidth(8, 3840);
			hssfsheet.SetColumnWidth(9, 3840);
			hssfsheet.SetColumnWidth(10, 7168);
			hssfsheet.SetColumnWidth(11, 2048);
			hssfsheet.SetColumnWidth(12, 3840);
			HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
			TCSBM_CheckStudent_list.CreateCellCustom(hssfrow, hssfcellStyle, hssfcellStyle2, true, true);
			hssfrow.GetCell(0).SetCellValue("体艺特长生报名统计表");
			hssfrow.Height = 1160;
			hssfsheet.AddMergedRegion(new CellRangeAddress(0, 0, 0, 12));
			HSSFCellStyle hssfcellStyle3 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
			hssfcellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
			hssfcellStyle3.Alignment = HorizontalAlignment.CENTER;
			HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
			hssffont2.FontHeight = 500.0;
			hssffont2.Boldweight = 700;
			hssfcellStyle3.SetFont(hssffont2);
			hssfrow.GetCell(0).CellStyle = hssfcellStyle3;
			HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
			HSSFCell hssfcell = (HSSFCell)hssfrow2.CreateCell(0);
			hssfcell.SetCellValue("序号");
			HSSFCell hssfcell2 = (HSSFCell)hssfrow2.CreateCell(1);
			hssfcell2.SetCellValue("姓名");
			HSSFCell hssfcell3 = (HSSFCell)hssfrow2.CreateCell(2);
			hssfcell3.SetCellValue("性别");
			HSSFCell hssfcell4 = (HSSFCell)hssfrow2.CreateCell(3);
			hssfcell4.SetCellValue("身份证号");
			HSSFCell hssfcell5 = (HSSFCell)hssfrow2.CreateCell(4);
			hssfcell5.SetCellValue("报名序号(中考准考证号)");
			HSSFCell hssfcell6 = (HSSFCell)hssfrow2.CreateCell(5);
			hssfcell6.SetCellValue("毕业学校");
			HSSFCell hssfcell7 = (HSSFCell)hssfrow2.CreateCell(6);
			hssfcell7.SetCellValue("中考模拟成绩");
			HSSFCell hssfcell8 = (HSSFCell)hssfrow2.CreateCell(7);
			hssfcell8.SetCellValue("报考类别");
			HSSFCell hssfcell9 = (HSSFCell)hssfrow2.CreateCell(8);
			hssfcell9.SetCellValue("家长电话");
			HSSFCell hssfcell10 = (HSSFCell)hssfrow2.CreateCell(9);
			hssfcell10.SetCellValue("本人电话");
			HSSFCell hssfcell11 = (HSSFCell)hssfrow2.CreateCell(10);
			hssfcell11.SetCellValue("家庭地址");
			HSSFCell hssfcell12 = (HSSFCell)hssfrow2.CreateCell(11);
			hssfcell12.SetCellValue("备注");
			HSSFCell hssfcell13 = (HSSFCell)hssfrow2.CreateCell(12);
			hssfcell13.SetCellValue("审核状态");
			hssfcell.CellStyle = (hssfcell2.CellStyle = (hssfcell3.CellStyle = (hssfcell4.CellStyle = (hssfcell5.CellStyle = (hssfcell6.CellStyle = (hssfcell7.CellStyle = (hssfcell8.CellStyle = (hssfcell9.CellStyle = (hssfcell10.CellStyle = (hssfcell11.CellStyle = (hssfcell12.CellStyle = (hssfcell13.CellStyle = hssfcellStyle))))))))))));
			DataTable dataTable = this.bllItem.GetList("ColumnId=" + base.modelAreaUser.ColumnID).Tables[0];
			for (int i = 1; i < dt.Rows.Count + 1; i++)
			{
				HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(1 + i);
				hssfrow3.Height = 400;
				TCSBM_CheckStudent_list.CreateCellCustom(hssfrow3, hssfcellStyle, hssfcellStyle2, false, false);
				hssfrow3.GetCell(0).SetCellValue(i.ToString());
				hssfrow3.GetCell(1).SetCellValue(dt.Rows[i - 1]["StudentName"].ToString());
				hssfrow3.GetCell(2).SetCellValue((dt.Rows[i - 1]["Sex"].ToString() == "2") ? "女" : "男");
				hssfrow3.GetCell(3).SetCellValue(dt.Rows[i - 1]["IdCardNo"].ToString());
				hssfrow3.GetCell(4).SetCellValue(dt.Rows[i - 1]["EnrolNo"].ToString());
				hssfrow3.GetCell(5).SetCellValue(dt.Rows[i - 1]["GraduateSchool"].ToString());
				hssfrow3.GetCell(6).SetCellValue("");
				string text = "";
				foreach (string str in dt.Rows[i - 1]["EnrolItem"].ToString().Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DataRow[] array2 = dataTable.Select("Code='" + str + "'");
					if (array2.Length > 0)
					{
						text += array2[0]["Name"].ToString();
					}
				}
				hssfrow3.GetCell(7).SetCellValue(text);
				hssfrow3.GetCell(8).SetCellValue(dt.Rows[i - 1]["TelPhone"].ToString());
				hssfrow3.GetCell(9).SetCellValue(dt.Rows[i - 1]["TelPhone"].ToString());
				hssfrow3.GetCell(10).SetCellValue(dt.Rows[i - 1]["HomeAddress"].ToString());
				hssfrow3.GetCell(11).SetCellValue("");
				string cellValue;
				if (dt.Rows[i - 1]["IsChecked"].ToString().ToLower() == "true")
				{
					if (dt.Rows[i - 1]["CheckResult"].ToString().ToLower() == "true")
					{
						cellValue = "通过审核";
					}
					else
					{
						cellValue = "未通过审核";
					}
				}
				else
				{
					cellValue = "未审核";
				}
				hssfrow3.GetCell(12).SetCellValue(cellValue);
			}
			string text2 = rootPath;
			foreach (string text3 in strFileName.Split(new char[]
			{
				'/'
			}))
			{
				if (!text3.Equals("") && !text3.Contains(".") && !text3.Contains(":"))
				{
					text2 = text2 + "\\" + text3;
					if (!Directory.Exists(text2.Replace("\\\\", "\\")))
					{
						Directory.CreateDirectory(text2);
					}
				}
			}
			using (new MemoryStream())
			{
				using (FileStream fileStream = new FileStream((rootPath + strFileName.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
				{
					hssfworkbook.Write(fileStream);
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00006BC4 File Offset: 0x00004DC4
		private static void CreateCellCustom(HSSFRow dr, HSSFCellStyle titleStyle, HSSFCellStyle cellStyle, bool isTitle = false, bool isExeclTitle = false)
		{
			for (int i = 0; i < 13; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				if (!isExeclTitle)
				{
					if (isTitle)
					{
						hssfcell.CellStyle = titleStyle;
					}
					else
					{
						hssfcell.CellStyle = cellStyle;
					}
				}
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00006C18 File Offset: 0x00004E18
		protected void Button2_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllStudent.GetList("RecordId='" + this.RecordId + "'").Tables[0];
			DataTable dataTable2 = this.bllItem.GetList("ColumnId=" + base.modelAreaUser.ColumnID).Tables[0];
			string text = base.Server.MapPath("/") + "/tcsbm/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/";
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				string xmlPath = base.Server.MapPath("~/tcsbm/templates/tcsbm.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				wordMLHelper.CreateXmlDom(xmlPath);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				dictionary.Add("$name", dataRow["StudentName"].ToString());
				dictionary.Add("$sex", (dataRow["Sex"].ToString() == "2") ? "女" : "男");
				DateTime dateTime;
				if (DateTime.TryParse(dataRow["BirthDay"].ToString(), out dateTime))
				{
					dictionary.Add("$birth", dateTime.ToString("yyyy-MM-dd"));
				}
				else
				{
					dictionary.Add("$birth", "");
				}
				dictionary.Add("$idcard", dataRow["IdCardNo"].ToString());
				dictionary.Add("$school", dataRow["GraduateSchool"].ToString());
				dictionary.Add("$no", dataRow["EnrolNo"].ToString());
				dictionary.Add("$addr", dataRow["HomeAddress"].ToString());
				dictionary.Add("$telephone", dataRow["TelPhone"].ToString());
				string text2 = "";
				foreach (string str in dataRow["EnrolItem"].ToString().Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DataRow[] array2 = dataTable2.Select("Code='" + str + "'");
					if (array2.Length > 0)
					{
						text2 = text2 + array2[0]["Name"].ToString() + ",";
					}
				}
				if (text2.Length > 0)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				dictionary.Add("$item", text2);
				string text3 = "";
				DataTable dataTable3 = this.bllAward.GetList("StudentId='" + dataRow["ID"].ToString() + "'").Tables[0];
				for (int j = 0; j < dataTable3.Rows.Count; j++)
				{
					object obj2 = text3;
					text3 = string.Concat(new object[]
					{
						obj2,
						j + 1,
						". ",
						dataTable3.Rows[j]["AwardsDesc"].ToString(),
						" \n"
					});
				}
				dictionary.Add("$honor", text3);
				string text4 = "";
				DataTable dataTable4 = this.bllScore.GetScore("StudentId='" + dataRow["ID"].ToString() + "'").Tables[0];
				foreach (object obj3 in dataTable4.Rows)
				{
					DataRow dataRow2 = (DataRow)obj3;
					string text5 = text4;
					text4 = string.Concat(new string[]
					{
						text5,
						dataRow2["Name"].ToString(),
						"：",
						dataRow2["ItemScore"].ToString(),
						"分   "
					});
				}
				dictionary.Add("$score", text4);
				wordMLHelper.ReplaceNodeText(dictionary);
				dictionary2.Add("$pic", new WordMLHelper.WordPic
				{
					PicPath = base.Server.MapPath(dataRow["Photo"].ToString()),
					Height = 125,
					Width = 86
				});
				if (dataRow["Photo"].ToString() != "" && File.Exists(base.Server.MapPath(dataRow["Photo"].ToString())))
				{
					wordMLHelper.InsertImage(base.Server.MapPath(dataRow["Photo"].ToString()), dictionary2, true, "");
				}
				else
				{
					wordMLHelper.InsertImage(dataRow["Photo"].ToString(), dictionary2, false, "照片");
				}
				if (!Directory.Exists(text))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					directoryInfo.Create();
				}
				wordMLHelper.Save(text + dataRow["StudentName"].ToString() + dataRow["IdCardNo"].ToString() + ".doc");
			}
			string text6 = base.Server.MapPath("/") + CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			if (!Directory.Exists(text6))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text6);
				directoryInfo.Create();
			}
			string str2 = "学生报名信息" + DateTime.Now.ToString("HHmmss") + ".zip";
			TCSBM.BLL.ZipHelper.CreateZip(text, text6 + str2);
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text);
			directoryInfo2.Delete(true);
			base.Response.Clear();
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.AddHeader("Content-Disposition", "attachment;filename=\"" + HttpUtility.UrlEncode("学生报名信息.zip") + "\"");
			base.Response.TransmitFile(text6 + str2);
			base.Response.End();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00007390 File Offset: 0x00005590
		protected void btnMatriculate_Click(object sender, EventArgs e)
		{
			if (this.bllRecords.GetRecordCount("Id='" + this.RecordId + "'") > 0)
			{
				if (this.fupMatriculate.PostedFile.FileName.Length == 0 || this.fupMatriculate.PostedFile.ContentLength == 0)
				{
					MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
				}
				else if (!this.fupMatriculate.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
				{
					MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
				}
				else
				{
					UpLoad upLoad = new UpLoad();
					UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupMatriculate, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
					DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
					StringBuilder stringBuilder = new StringBuilder();
					if (excelData.Columns.Count > 0)
					{
						if (!excelData.Columns.Contains("姓名"))
						{
							stringBuilder.Append("<li>未找到标题列“姓名”</li>");
						}
						if (!excelData.Columns.Contains("身份证号码"))
						{
							stringBuilder.Append("<li>未找到标题列“身份证号码”</li>");
						}
						if (!excelData.Columns.Contains("是否录取"))
						{
							stringBuilder.Append("<li>未找到标题列“是否录取”</li>");
						}
						if (!excelData.Columns.Contains("班级"))
						{
							stringBuilder.Append("<li>未找到标题列“班级”</li>");
						}
						if (stringBuilder.Length > 0)
						{
							return;
						}
						int num = 0;
						DataTable dataTable = this.bllStudent.GetList("RecordId='" + this.RecordId + "'").Tables[0];
						DataTable dataTable2 = new JC_ClassInfos().GetList("SchoolId=(SELECT ColumnId FROM TCSBM_Records WHERE Id='" + this.RecordId + "')AND SchoolYear=(SELECT SchoolYear FROM JC_TermInfos WHERE SchoolColumnId=SchoolId AND IsCurrentTerm=1)", "*", "OrderId").Tables[0];
						for (int i = 0; i < excelData.Rows.Count; i++)
						{
							TCSBM.Model.TCSBM_TestScore tcsbm_TestScore = new TCSBM.Model.TCSBM_TestScore();
							dataTable.DefaultView.RowFilter = string.Concat(new object[]
							{
								"StudentName='",
								excelData.Rows[i]["姓名"],
								"'AND IdCardNo='",
								excelData.Rows[i]["身份证号码"],
								"'"
							});
							if (dataTable.DefaultView.Count > 0)
							{
								TCSBM.Model.TCSBM_StudentInfo tcsbm_StudentInfo = this.bllStudent.DataRowToModel(dataTable.DefaultView.ToTable().Rows[0]);
								if (this.bllScore.GetRecordCount("StudentId='" + tcsbm_StudentInfo.Id + "'") > 0)
								{
									tcsbm_StudentInfo.ClassName = excelData.Rows[i]["班级"].ToString();
									if (excelData.Rows[i]["是否录取"].ToString() == "是")
									{
										tcsbm_StudentInfo.IsMatriculate = true;
										dataTable2.DefaultView.RowFilter = "ClassName='" + excelData.Rows[i]["班级"] + "'";
										if (dataTable2.DefaultView.Count > 0)
										{
											DataTable dataTable3 = dataTable2.DefaultView.ToTable();
											tcsbm_StudentInfo.ClassId = Guid.Parse(dataTable3.Rows[0]["Id"].ToString());
											tcsbm_StudentInfo.GradeId = Guid.Parse(dataTable3.Rows[0]["GradeId"].ToString());
										}
									}
									else
									{
										tcsbm_StudentInfo.IsMatriculate = false;
									}
									if (excelData.Columns.Contains("校号") && !string.IsNullOrEmpty(excelData.Rows[i]["校号"].ToString()))
									{
										tcsbm_StudentInfo.SchoolNo = excelData.Rows[i]["校号"].ToString();
									}
									if (excelData.Columns.Contains("班号") && !string.IsNullOrEmpty(excelData.Rows[i]["班号"].ToString()))
									{
										tcsbm_StudentInfo.ClassNo = excelData.Rows[i]["班号"].ToString();
									}
									tcsbm_StudentInfo.MatriculateTime = new DateTime?(DateTime.Now);
									tcsbm_StudentInfo.MatriculateUserId = new Guid(base.UserId);
									if (this.bllStudent.Update(tcsbm_StudentInfo))
									{
										num++;
										if (tcsbm_StudentInfo.IsMatriculate && !tcsbm_StudentInfo.IsSendEnrolResult)
										{
											tcsbm_StudentInfo.IsSendEnrolResult = true;
											tcsbm_StudentInfo.SendEnrolResultTime = new DateTime?(DateTime.Now);
											DataTable dataTable4 = new DataTable();
											dataTable4.Columns.Add("Name", typeof(string));
											dataTable4.Columns.Add("UserId", typeof(string));
											dataTable4.Columns.Add("Phone", typeof(string));
											dataTable4.Columns.Add("Content", typeof(string));
											dataTable4.Rows.Add(new object[]
											{
												tcsbm_StudentInfo.StudentName,
												tcsbm_StudentInfo.Id,
												tcsbm_StudentInfo.TelPhone
											});
											string content = tcsbm_StudentInfo.StudentName + "同学您好，你被录取了详细请登录网站查看";
											if (sms_send.SendMessage(sms_send.PrepareSendTable(CodeTable.PaymentModule.TCSBMResult, "", base.modelAreaUser, base.UserId, dataTable4, content)))
											{
												this.bllStudent.Update(tcsbm_StudentInfo);
											}
										}
									}
								}
								else
								{
									stringBuilder.Append(string.Concat(new object[]
									{
										"<li>excel第",
										i + 2,
										"行：该学生【",
										excelData.Rows[i]["姓名"],
										"】没有考试成绩，请导入该学生的考试成绩!</li>"
									}));
								}
							}
							else
							{
								stringBuilder.Append(string.Concat(new object[]
								{
									"<li>excel第",
									i + 2,
									"行：未找到该学生【",
									excelData.Rows[i]["姓名"],
									"】身份证号码【",
									excelData.Rows[i]["身份证号码"],
									"】，请检查姓名、身份证号码是否错误!</li>"
								}));
							}
						}
						stringBuilder.Append("<li>导入成功" + num + "条录取信息</li>");
						this.ddlProject.SelectedValue = "";
						this.Bind();
					}
					this.lblMsg.Text = stringBuilder.ToString();
				}
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00007B48 File Offset: 0x00005D48
		protected void btnMatriculateTemplate_Click(object sender, EventArgs e)
		{
			TCSBM.Model.TCSBM_Records model = this.bllRecords.GetModel(this.RecordId);
			if (model != null)
			{
				string path = base.Server.MapPath("templates/特长生录取信息模板.xls");
				string text = base.Server.MapPath("/UserFiles/TCSBM/temp/" + base.UserName);
				HSSFWorkbook hssfworkbook = new HSSFWorkbook(new FileStream(path, FileMode.Open, FileAccess.Read));
				ISheet sheet = hssfworkbook.GetSheet("Sheet1");
				DataTable dataTable = this.bllStudent.GetList("RecordId='" + model.Id + "' AND CheckResult=1").Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					IRow row = sheet.GetRow(i + 1);
					row.CreateCell(0).SetCellValue(dataTable.Rows[i]["StudentName"].ToString());
					row.CreateCell(1).SetCellValue(dataTable.Rows[i]["IdCardNo"].ToString());
					if ((bool)dataTable.Rows[i]["IsMatriculate"])
					{
						row.CreateCell(2).SetCellValue("是");
					}
					else if ((Guid)dataTable.Rows[i]["MatriculateUserId"] != Guid.Empty)
					{
						row.CreateCell(2).SetCellValue("否");
					}
					row.CreateCell(3).SetCellValue(dataTable.Rows[i]["ClassName"].ToString());
					row.CreateCell(4).SetCellValue(dataTable.Rows[i]["SchoolNo"].ToString());
					row.CreateCell(5).SetCellValue(dataTable.Rows[i]["ClassNo"].ToString());
				}
				if (!Directory.Exists(text))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(text);
					directoryInfo.Create();
				}
				using (FileStream fileStream = File.Open(string.Concat(new object[]
				{
					text,
					"/",
					model.Id,
					".xls"
				}), FileMode.Create))
				{
					hssfworkbook.Write(fileStream);
				}
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(model.Name + "录取信息模板.xls"));
				base.Response.TransmitFile(string.Concat(new object[]
				{
					text,
					"/",
					model.Id,
					".xls"
				}));
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00007E84 File Offset: 0x00006084
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00007E8E File Offset: 0x0000608E
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00007E98 File Offset: 0x00006098
		protected void LinkButton1_Command(object sender, CommandEventArgs e)
		{
			TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudent.GetModelByIdCardNo(e.CommandArgument.ToString());
			string text = base.Server.MapPath("/UserFiles/TCSBM/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/");
			if (modelByIdCardNo != null)
			{
				DataTable dataTable = this.bllItem.GetList("ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
				string xmlPath = base.Server.MapPath("~/tcsbm/templates/zkz.xml");
				WordMLHelper wordMLHelper = new WordMLHelper();
				wordMLHelper.CreateXmlDom(xmlPath);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
				dictionary.Add("$name", modelByIdCardNo.StudentName);
				dictionary.Add("$sex", (modelByIdCardNo.Sex == "2") ? "女" : "男");
				dictionary.Add("$school", modelByIdCardNo.GraduateSchool);
				dictionary.Add("$no", modelByIdCardNo.PermitNo);
				string text2 = "";
				foreach (string str in modelByIdCardNo.EnrolItem.Split(new string[]
				{
					"|"
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DataRow[] array2 = dataTable.Select("Code='" + str + "'");
					if (array2.Length > 0)
					{
						text2 = text2 + array2[0]["Name"].ToString() + ",";
					}
				}
				if (text2.Length > 0)
				{
					text2 = text2.Substring(0, text2.Length - 1);
				}
				dictionary.Add("$type", text2);
				DataTable dataTable2 = this.bllRecords.GetList("IsEnable=1 and ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
				if (dataTable2.Rows.Count > 0)
				{
					TCSBM.Model.TCSBM_Records tcsbm_Records = this.bllRecords.DataRowToModel(dataTable2.Rows[0]);
					dictionary.Add("$time", string.Concat(new object[]
					{
						tcsbm_Records.TestDate.Value.Year,
						"年",
						tcsbm_Records.TestDate.Value.Month,
						"月",
						tcsbm_Records.TestDate.Value.Day,
						"日",
						tcsbm_Records.TestDate.Value.ToString("HH:mm")
					}));
					dictionary.Add("$place", tcsbm_Records.TestPlace);
					dictionary.Add("$info", tcsbm_Records.PermitDesc);
					wordMLHelper.ReplaceNodeText(dictionary);
					dictionary2.Add("$pic", new WordMLHelper.WordPic
					{
						PicPath = base.Server.MapPath(modelByIdCardNo.Photo),
						Height = 125,
						Width = 86
					});
					if (modelByIdCardNo.Photo != "" && File.Exists(base.Server.MapPath(modelByIdCardNo.Photo)))
					{
						wordMLHelper.InsertImage(base.Server.MapPath(modelByIdCardNo.Photo), dictionary2, true, "");
					}
					else
					{
						wordMLHelper.InsertImage(modelByIdCardNo.Photo, dictionary2, false, "照片");
					}
					if (!Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						directoryInfo.Create();
					}
					string str2 = modelByIdCardNo.StudentName + DateTime.Now.ToString("yyyyMMddHHss");
					wordMLHelper.Save(text + str2 + ".doc");
					FileInfo fileInfo = new FileInfo(text + str2 + ".doc");
					base.Response.Clear();
					base.Response.ClearContent();
					base.Response.ClearHeaders();
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("准考证(" + modelByIdCardNo.StudentName + ").doc", Encoding.UTF8));
					base.Response.AddHeader("Content-Length", fileInfo.Length.ToString());
					base.Response.AddHeader("Content-Transfer-Encoding", "binary");
					base.Response.ContentType = "application/octet-stream";
					base.Response.ContentEncoding = Encoding.GetEncoding("gb2312");
					base.Response.WriteFile(text + str2 + ".doc");
					base.Response.Flush();
					base.Response.End();
				}
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000083F0 File Offset: 0x000065F0
		protected void btnExportPermitNo_Click(object sender, EventArgs e)
		{
			DataTable dataTable = this.bllStudent.GetList("RecordId='" + this.RecordId + "'AND CheckResult=1").Tables[0];
			string text = base.Server.MapPath("/UserFiles/TCSBM/temp/" + DateTime.Now.ToString("MMddHHmmssfff") + "/");
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				TCSBM.Model.TCSBM_StudentInfo modelByIdCardNo = this.bllStudent.GetModelByIdCardNo(dataRow["IdCardNo"].ToString());
				if (modelByIdCardNo != null)
				{
					DataTable dataTable2 = this.bllItem.GetList("ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
					string xmlPath = base.Server.MapPath("~/tcsbm/templates/zkz.xml");
					WordMLHelper wordMLHelper = new WordMLHelper();
					wordMLHelper.CreateXmlDom(xmlPath);
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					Dictionary<string, WordMLHelper.WordPic> dictionary2 = new Dictionary<string, WordMLHelper.WordPic>();
					dictionary.Add("$name", modelByIdCardNo.StudentName);
					dictionary.Add("$sex", (modelByIdCardNo.Sex == "2") ? "女" : "男");
					dictionary.Add("$school", modelByIdCardNo.GraduateSchool);
					dictionary.Add("$no", modelByIdCardNo.PermitNo);
					string text2 = "";
					foreach (string str in modelByIdCardNo.EnrolItem.Split(new string[]
					{
						"|"
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						DataRow[] array2 = dataTable2.Select("Code='" + str + "'");
						if (array2.Length > 0)
						{
							text2 = text2 + array2[0]["Name"].ToString() + ",";
						}
					}
					if (text2.Length > 0)
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
					dictionary.Add("$type", text2);
					DataTable dataTable3 = this.bllRecords.GetList("IsEnable=1 and ColumnId=" + modelByIdCardNo.ColumnId).Tables[0];
					if (dataTable3.Rows.Count <= 0)
					{
						return;
					}
					TCSBM.Model.TCSBM_Records tcsbm_Records = this.bllRecords.DataRowToModel(dataTable3.Rows[0]);
					string text3 = "(上午考试)";
					if (tcsbm_Records.TestDate.Value.Hour > 11)
					{
						text3 = "(下午考试)";
					}
					dictionary.Add("$time", string.Concat(new object[]
					{
						tcsbm_Records.TestDate.Value.Year,
						"年",
						tcsbm_Records.TestDate.Value.Month,
						"月",
						tcsbm_Records.TestDate.Value.Day,
						"日",
						tcsbm_Records.TestDate.Value.ToString("HH:mm"),
						text3
					}));
					dictionary.Add("$place", tcsbm_Records.TestPlace);
					dictionary.Add("$info", tcsbm_Records.PermitDesc);
					wordMLHelper.ReplaceNodeText(dictionary);
					dictionary2.Add("$pic", new WordMLHelper.WordPic
					{
						PicPath = base.Server.MapPath(modelByIdCardNo.Photo),
						Height = 125,
						Width = 86
					});
					if (modelByIdCardNo.Photo != "" && File.Exists(base.Server.MapPath(modelByIdCardNo.Photo)))
					{
						wordMLHelper.InsertImage(base.Server.MapPath(modelByIdCardNo.Photo), dictionary2, true, "");
					}
					else
					{
						wordMLHelper.InsertImage(modelByIdCardNo.Photo, dictionary2, false, "照片");
					}
					if (!Directory.Exists(text))
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text);
						directoryInfo.Create();
					}
					string str2 = modelByIdCardNo.StudentName + modelByIdCardNo.PermitNo;
					wordMLHelper.Save(text + str2 + ".doc");
				}
			}
			string directory = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			string text4 = base.Server.MapPath(directory);
			if (!Directory.Exists(text4))
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text4);
				directoryInfo.Create();
			}
			string str3 = "学生准考证" + DateTime.Now.ToString("HHmmss") + ".zip";
			TCSBM.BLL.ZipHelper.CreateZip(text, text4 + str3);
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text);
			directoryInfo2.Delete(true);
			base.Response.Clear();
			base.Response.AddHeader("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode("学生准考证.zip", Encoding.UTF8));
			base.Response.ContentType = "application/x-zip-compressed";
			base.Response.TransmitFile(text4 + str3);
			base.Response.End();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00008A14 File Offset: 0x00006C14
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = (DataRowView)e.Row.DataItem;
				Control control = e.Row.FindControl("lbtnMatriculate");
				if (control != null && (bool)dataRowView.Row["CheckResult"] && this.bllScore.GetRecordCount("StudentId='" + dataRowView.Row["id"] + "'") > 0)
				{
					control.Visible = true;
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00008ABC File Offset: 0x00006CBC
		protected void btnDel_Click(object sender, EventArgs e)
		{
			bool flag = false;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = gridViewRow.FindControl("chkItem1") as CheckBox;
				if (checkBox != null && checkBox.Checked)
				{
					Guid id = Guid.Parse(this.gvInfo.DataKeys[gridViewRow.RowIndex]["Id"].ToString());
					if (this.bllStudent.Delete(id))
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				MessageBox.Show(this, "删除成功!");
				this.Bind();
			}
			else
			{
				MessageBox.Show(this, "删除失败!");
			}
		}

		// Token: 0x04000045 RID: 69
		private TCSBM.BLL.TCSBM_StudentInfo bllStudent = new TCSBM.BLL.TCSBM_StudentInfo();

		// Token: 0x04000046 RID: 70
		private Guid RecordId = Guid.Empty;

		// Token: 0x04000047 RID: 71
		private TCSBM.BLL.TCSBM_EnrolItem bllItem = new TCSBM.BLL.TCSBM_EnrolItem();

		// Token: 0x04000048 RID: 72
		private TCSBM.BLL.TCSBM_Awards bllAward = new TCSBM.BLL.TCSBM_Awards();

		// Token: 0x04000049 RID: 73
		private TCSBM.BLL.TCSBM_TestScore bllScore = new TCSBM.BLL.TCSBM_TestScore();

		// Token: 0x0400004A RID: 74
		private TCSBM.BLL.TCSBM_Records bllRecords = new TCSBM.BLL.TCSBM_Records();

		// Token: 0x0400004B RID: 75
		protected HtmlForm form1;

		// Token: 0x0400004C RID: 76
		protected Panel pnlButtons;

		// Token: 0x0400004D RID: 77
		protected Button btnOpen;

		// Token: 0x0400004E RID: 78
		protected Button btnPass;

		// Token: 0x0400004F RID: 79
		protected Button btnNoPass;

		// Token: 0x04000050 RID: 80
		protected Button btnDel;

		// Token: 0x04000051 RID: 81
		protected Button Button2;

		// Token: 0x04000052 RID: 82
		protected Button btnExportList;

		// Token: 0x04000053 RID: 83
		protected Button btnExportPermitNo;

		// Token: 0x04000054 RID: 84
		protected HyperLink hlFile;

		// Token: 0x04000055 RID: 85
		protected Button btnDownTemplate;

		// Token: 0x04000056 RID: 86
		protected HtmlInputButton btnFileImport;

		// Token: 0x04000057 RID: 87
		protected FileUpload fupScore;

		// Token: 0x04000058 RID: 88
		protected Button btnImportScore;

		// Token: 0x04000059 RID: 89
		protected Button btnMatriculateTemplate;

		// Token: 0x0400005A RID: 90
		protected HtmlInputButton btnFileImport1;

		// Token: 0x0400005B RID: 91
		protected FileUpload fupMatriculate;

		// Token: 0x0400005C RID: 92
		protected Button btnMatriculate;

		// Token: 0x0400005D RID: 93
		protected Panel pnlTop;

		// Token: 0x0400005E RID: 94
		protected DropDownList ddlPageSize;

		// Token: 0x0400005F RID: 95
		protected DropDownList ddlStatus;

		// Token: 0x04000060 RID: 96
		protected DropDownList ddlProject;

		// Token: 0x04000061 RID: 97
		protected DropDownList ddlOption;

		// Token: 0x04000062 RID: 98
		protected TextBox txtKeywords;

		// Token: 0x04000063 RID: 99
		protected Button btnSearch;

		// Token: 0x04000064 RID: 100
		protected GridView gvInfo;

		// Token: 0x04000065 RID: 101
		protected Panel pnlPage;

		// Token: 0x04000066 RID: 102
		protected AspNetPager AspNetPager1;

		// Token: 0x04000067 RID: 103
		protected Label lblMsg;
	}
}
