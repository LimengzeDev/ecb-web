using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x02000012 RID: 18
	public class nxwrz_DutyWeek_Score : AdminCommonJC
	{
		// Token: 0x06000069 RID: 105 RVA: 0x0000CB00 File Offset: 0x0000AD00
		protected void Page_Load(object sender, EventArgs e)
		{
			this.lblMessage.Text = "";
			if (base.RoleLevel.Contains(4.ToString()) || this.bllDuty_user.ExsitAuth(DateTime.Now, new Guid(base.UserId)))
			{
				this.btnFileImport.Visible = true;
				return;
			}
			this.btnFileImport.Visible = false;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000CB6C File Offset: 0x0000AD6C
		protected void btnImport_Click(object sender, EventArgs e)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.fupScore.PostedFile.FileName.Length == 0 || this.fupScore.PostedFile.ContentLength == 0)
			{
				MessageBox.ResponseScript(this, "layer.alert(\"请选择Excel文件上传!\",{icon:5})");
				return;
			}
			if (!this.fupScore.PostedFile.ContentType.Contains("application/vnd.ms-excel"))
			{
				MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
				return;
			}
			UpLoad upLoad = new UpLoad();
			UpLoad.UploadFileInfo uploadFileInfo = upLoad.UpLoadFileTemp(this.fupScore, base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
			DataTable excelData = DataToExcel.GetExcelData(uploadFileInfo.AbsolutePath);
			if (!excelData.Columns.Contains("班级"))
			{
				MessageBox.ResponseScript(this, "layer.alert(\"上传文件格式不正确!请使用正确的模板\",{icon:5})");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (object obj in excelData.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				num++;
				string text = dataRow["班级"].ToString().Trim();
				YunEdu.Model.JC_ClassInfos model = this.bllClass.GetModel(text, base.modelAreaUser.ColumnID.ToString());
				if (model == null)
				{
					stringBuilder.Append("班级名:" + text + "不存在,请检查后重试");
				}
				else
				{
					DateTime dateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
					if (excelData.Columns.Contains("日期"))
					{
						if (!DateTime.TryParse(dataRow["日期"].ToString(), out dateTime))
						{
							stringBuilder.Append("日期格式不正确,请检查后重试!格式：2019-1-1<br/>");
						}
						else
						{
							YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
							if (model2 == null)
							{
								stringBuilder.Append("年级信息不存在,请检查后重试");
							}
							else if (!base.RoleLevel.Contains(4.ToString()) && !this.bllDuty_user.ExsitAuth(dateTime, model.GradeId, new Guid(base.UserId)))
							{
								stringBuilder.Append("没有权限导入" + dateTime.ToString("MM月dd日") + model2.GradeName + "校务日志");
							}
							else
							{
								NXWRZ.Model.nxwrz_dutys model3 = this.bllDutys.GetModel(model2.ID, dateTime);
								if (model3 != null)
								{
									for (int i = 0; i < excelData.Columns.Count; i++)
									{
										string columnName = excelData.Columns[i].ColumnName;
										if (columnName.Trim().Length != 0)
										{
											NXWRZ.Model.nxwrz_items model4 = this.bllitems.GetModel(base.modelAreaUser.ColumnID, model2.GradeCode, columnName);
											if (model4 != null)
											{
												this.modelRecord = this.bllRecord.GetModel(dateTime, model4.Id, model.ID);
												if (this.modelRecord != null)
												{
													this.modelRecord.Week = model3.WeekNum;
													this.modelRecord.DutyId = model3.Id;
													int itemScore = 0;
													if (int.TryParse(dataRow[columnName].ToString(), out itemScore))
													{
														this.modelRecord.ItemValue = "";
														this.modelRecord.ItemScore = itemScore;
														this.modelRecord.CreateTime = new DateTime?(dateTime);
														this.bllRecord.Update(this.modelRecord);
														num2++;
													}
													else
													{
														stringBuilder.Append(string.Concat(new object[]
														{
															"第",
															num,
															"行:",
															columnName,
															"不是有效的数值"
														}));
													}
												}
												else
												{
													this.modelRecord = new NXWRZ.Model.nxwrz_records();
													this.modelRecord.Id = Guid.NewGuid();
													NXWRZ.Model.nxwrz_records_img model5 = this.bllImg.GetModel(dateTime, model4.Id, model.ID);
													if (model5 != null)
													{
														this.modelRecord.Id = model5.RecordId;
													}
													this.modelRecord.ColumnId = model2.SchoolColumnId;
													this.modelRecord.ColumnPath = model2.SchoolColumnPath;
													this.modelRecord.ClassId = model.ID;
													this.modelRecord.GradeId = model.GradeId;
													this.modelRecord.ItemId = model4.Id;
													this.modelRecord.CreateTime = new DateTime?(dateTime);
													int itemScore2 = 0;
													if (int.TryParse(dataRow[columnName].ToString(), out itemScore2))
													{
														this.modelRecord.ItemValue = "";
														this.modelRecord.ItemScore = itemScore2;
														this.modelRecord.Week = model3.WeekNum;
														this.modelRecord.DutyId = model3.Id;
														this.modelRecord.UserId = new Guid(base.UserId);
														this.bllRecord.Add(this.modelRecord);
														num2++;
													}
													else
													{
														stringBuilder.Append(string.Concat(new object[]
														{
															"第",
															num,
															"行:",
															columnName,
															"不是有效的数值"
														}));
													}
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						stringBuilder.Append("日期不存在,请检查后重试");
					}
				}
			}
			stringBuilder.Append("导入" + num2 + "条记录。");
			MessageBox.ResponseScript(this, "layer.alert('" + stringBuilder.ToString() + "')");
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000D134 File Offset: 0x0000B334
		protected void btnDownload_Click(object sender, EventArgs e)
		{
			Guid id;
			if (Guid.TryParse(this.hidGradeId.Value, out id))
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(id);
				DataTable dataTable = new YunEdu.BLL.JC_ClassInfos().GetList("GradeId='" + id.ToString() + "'", "*", "OrderId").Tables[0];
				DataTable dataTable2 = new DataTable();
				if (model != null && dataTable.Rows.Count > 0)
				{
					dataTable2.Columns.Add("班级");
					dataTable2.Columns.Add("日期");
					DataTable dataTable3 = new NXWRZ.BLL.nxwrz_items().GetList(0, string.Concat(new object[]
					{
						"(GradeCode='",
						model.GradeCode,
						"' or GradeCode='') and Category=0 and ColumnId=",
						model.SchoolColumnId
					}), "OrderId").Tables[0];
					foreach (object obj in dataTable3.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						dataTable2.Columns.Add(dataRow["Description"].ToString());
					}
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						DataRow dataRow3 = dataTable2.NewRow();
						dataRow3["班级"] = dataRow2["ClassName"].ToString();
						dataTable2.Rows.Add(dataRow3);
					}
					string text = CodeTable.GetDirectoryTemp(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files) + "校务日志导入模版.xls";
					DataToExcel.ExportEasy(dataTable2, "", text, base.Server.MapPath("/"));
					base.Response.ContentType = "application/octet-stream;charset=gbk";
					base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode("校务日志导入模版.xls"));
					string filename = base.Server.MapPath(text);
					base.Response.TransmitFile(filename);
				}
			}
		}

		// Token: 0x040000A9 RID: 169
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x040000AA RID: 170
		private NXWRZ.BLL.nxwrz_items bllitems = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x040000AB RID: 171
		private NXWRZ.BLL.nxwrz_records bllRecord = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x040000AC RID: 172
		private NXWRZ.Model.nxwrz_records modelRecord = new NXWRZ.Model.nxwrz_records();

		// Token: 0x040000AD RID: 173
		private NXWRZ.BLL.nxwrz_dutys bllDutys = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x040000AE RID: 174
		private NXWRZ.BLL.nxwrz_duty_users bllDuty_user = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x040000AF RID: 175
		private NXWRZ.BLL.nxwrz_records_img bllImg = new NXWRZ.BLL.nxwrz_records_img();

		// Token: 0x040000B0 RID: 176
		protected HtmlForm form1;

		// Token: 0x040000B1 RID: 177
		protected Button btnImport;

		// Token: 0x040000B2 RID: 178
		protected HtmlInputButton btnFileImport;

		// Token: 0x040000B3 RID: 179
		protected FileUpload fupScore;

		// Token: 0x040000B4 RID: 180
		protected HiddenField hidGradeId;

		// Token: 0x040000B5 RID: 181
		protected Label lblMessage;
	}
}
