using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NXWRZ.BLL;
using NXWRZ.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace NXWRZ.Web.nxwrz.ajax
{
	// Token: 0x02000005 RID: 5
	public class GetDutyWeeks : IHttpHandler
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00003B58 File Offset: 0x00001D58
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			context.Response.ContentEncoding = Encoding.UTF8;
			if (context.Request["type"] != null)
			{
				string text = context.Request["type"];
				string key;
				switch (key = text)
				{
				case "GetGrade":
					this.GetGrade(context);
					return;
				case "GetItem":
					this.GetItem(context);
					return;
				case "GetScore":
					this.GetScore(context);
					return;
				case "SaveScore":
					this.SaveScore(context);
					return;
				case "GetTotalTable":
					this.GetTotalTable(context);
					return;
				case "DownLoad":
					this.DownLoad(context);
					return;
				case "DownLoadDutys":
					this.DownLoadDutys(context);
					break;

					return;
				}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00003C88 File Offset: 0x00001E88
		private void GetGrade(HttpContext context)
		{
			DataTable dataTable = new DataTable();
			YunEdu.Model.JC_TermInfos jc_TermInfos = this.ac.ModelTermInfos(this.ac.modelAreaUser.ColumnID.ToString());
			DateTime dateTime;
			if (this.ac.RoleLevel.Contains(4.ToString()))
			{
				dataTable = this.bllDuty_user.GetDutyGrade(this.ac.modelAreaUser.ColumnID, jc_TermInfos.SchoolYear).Tables[0];
			}
			else if (DateTime.TryParse(context.Request.Form["date"], out dateTime) && dateTime <= DateTime.Now)
			{
				dataTable = this.bllDuty_user.GetDutyGrade(this.ac.modelAreaUser.ColumnID, new Guid(this.ac.UserId), dateTime).Tables[0];
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.AppendFormat("<span gid='{0}' class='grade'>{1}</span>", dataRow["GradeId"], dataRow["GradeName"]);
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00003DF8 File Offset: 0x00001FF8
		private void GetItem(HttpContext context)
		{
			new StringBuilder();
			DataTable value = new DataTable();
			Guid id;
			if (Guid.TryParse(context.Request.Form["gradeId"], out id))
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(id);
				if (model != null)
				{
					if (this.ac.RoleLevel.Contains(7.ToString()))
					{
						value = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model.GradeCode,
							"' or GradeCode='') and Description<>'请假人数' and Category=0 and ColumnId=",
							model.SchoolColumnId
						}), "OrderId").Tables[0];
					}
					else
					{
						value = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model.GradeCode,
							"' or GradeCode='') and Category=0 and ColumnId=",
							model.SchoolColumnId
						}), "OrderId").Tables[0];
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(value));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003F20 File Offset: 0x00002120
		private void GetScore(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			try
			{
				Guid id;
				Guid gradeId;
				DateTime dateTime;
				if (Guid.TryParse(context.Request.Form["itemId"], out id) && Guid.TryParse(context.Request.Form["GradeId"], out gradeId) && DateTime.TryParse(context.Request.Form["date"], out dateTime) && dateTime <= DateTime.Now)
				{
					NXWRZ.Model.nxwrz_items model = this.bllItems.GetModel(id);
					NXWRZ.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(gradeId, dateTime);
					bool flag = false;
					if (model != null && model2 != null)
					{
						if (model.Description.Contains("到校考勤"))
						{
							flag = true;
						}
						DataTable classTable = this.bllRecord.GetClassTable(gradeId, dateTime);
						DataTable dataTable = this.bllRecord.GetList(string.Format("ItemId='{0}' and ColumnId={1}  and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{2}',120) AND ItemScore<>-1 ", model.Id, this.ac.modelAreaUser.ColumnID, dateTime.ToString("yyyy-MM-dd"))).Tables[0];
						if (classTable.Rows.Count > 0)
						{
							stringBuilder.Append("<table><tr><th>班级</th><th>总人数</th>");
							if (flag)
							{
								stringBuilder.Append("<th>迟到人数</th><th>未到人数</th>");
							}
							stringBuilder.Append("<th>" + model.Description + "</th><th>附件</th></tr>");
							foreach (object obj in classTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								int num = 0;
								int num2 = 0;
								stringBuilder.AppendFormat("<tr><td>{0}</td><td>{1}</td>", dataRow["ClassName"], dataRow["TotalCount"]);
								if (flag)
								{
									num = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
									num2 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", dataRow["ClassId"], dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
									stringBuilder.AppendFormat("<td>{0}</td><td>{1}</td>", num, num2);
								}
								DataRow[] array = dataTable.Select("ClassId='" + dataRow["ClassId"].ToString() + "'");
								if ((model2.StartTime <= DateTime.Now && model2.EndTime >= DateTime.Now) || this.ac.RoleLevel.Contains(4.ToString()))
								{
									if (array.Length > 0)
									{
										string text = array[0]["ItemScore"].ToString();
										stringBuilder.AppendFormat("<td class='socre'><div ><span class='down'></span><input classid='{1}' type='number' minvalue='{2}' maxvalue='{3}'  value='{0}' /><span class='up'></span></div></td>", new object[]
										{
											text,
											dataRow["ClassId"],
											model.MinValue,
											model.MaxValue
										});
									}
									else
									{
										string text;
										if (flag)
										{
											text = (-(num + num2 * 2)).ToString();
										}
										else
										{
											text = model.DefaultValue.ToString();
										}
										stringBuilder.AppendFormat("<td class='socre'><div ><span class='down'></span><input classid='{1}'  type='number' minvalue='{2}' maxvalue='{3}' value='{0}' /><span class='up'></span></div></td>", new object[]
										{
											text,
											dataRow["ClassId"],
											model.MinValue,
											model.MaxValue
										});
									}
									stringBuilder.AppendFormat("<td><span class='file' classid='{0}' ></span></td></tr>", dataRow["ClassId"]);
								}
								else
								{
									if (array.Length > 0)
									{
										string text = array[0]["ItemScore"].ToString();
										stringBuilder.AppendFormat("<td class='socre'><div >{0}</div></td>", text);
									}
									else
									{
										if (flag)
										{
											string text = (-(num + num2 * 2)).ToString();
										}
										else
										{
											string text = model.DefaultValue.ToString();
										}
										stringBuilder.AppendFormat("<td class='socre'><div ></div></td>", new object[0]);
									}
									stringBuilder.AppendFormat("<td><span class='file' classid='{0}' ></span></td></tr>", dataRow["ClassId"]);
								}
							}
							stringBuilder.Append("</table>");
						}
					}
					else
					{
						stringBuilder.Append("<span>无值周信息</span>");
					}
				}
			}
			catch (Exception ex)
			{
				stringBuilder.Append(ex.Message);
			}
			context.Response.Write(stringBuilder);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00004494 File Offset: 0x00002694
		private void SaveScore(HttpContext context)
		{
			new GetDutyWeeks.Resault();
			int num = 0;
			string text = context.Request.Form["Values"];
			Guid id;
			Guid gradeId;
			DateTime dateTime;
			if (Guid.TryParse(context.Request.Form["itemId"], out id) && Guid.TryParse(context.Request.Form["gradeId"], out gradeId) && !string.IsNullOrEmpty(text) && DateTime.TryParse(context.Request.Form["date"], out dateTime))
			{
				NXWRZ.Model.nxwrz_items model = this.bllItems.GetModel(id);
				NXWRZ.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(gradeId, dateTime);
				if (model != null && model2 != null)
				{
					foreach (string text2 in text.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries))
					{
						string[] array2 = text2.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries);
						Guid classId;
						if (array2.Length == 2 && Guid.TryParse(array2[0], out classId) && this.Score(model2, model, gradeId, classId, array2[1], false, dateTime))
						{
							num++;
						}
					}
					context.Response.Write("操作成功");
					return;
				}
			}
			else
			{
				context.Response.Write("参数错误");
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000045F8 File Offset: 0x000027F8
		private bool Score(NXWRZ.Model.nxwrz_dutys modelDuty, NXWRZ.Model.nxwrz_items modelItem, Guid GradeId, Guid ClassId, string value, bool IsOther, DateTime Date)
		{
			NXWRZ.Model.nxwrz_records nxwrz_records = this.bllRecord.GetModel(Date, modelItem.Id, ClassId);
			if ((modelDuty.StartTime <= DateTime.Now && modelDuty.EndTime >= DateTime.Now) || this.ac.RoleLevel.Contains(4.ToString()))
			{
				if (nxwrz_records != null)
				{
					nxwrz_records.Week = modelDuty.WeekNum;
					nxwrz_records.DutyId = modelDuty.Id;
					int itemScore;
					if (IsOther)
					{
						nxwrz_records.ItemValue = value;
						nxwrz_records.ItemScore = 0;
						nxwrz_records.CreateTime = new DateTime?(Date);
						nxwrz_records.UserId = new Guid(this.ac.UserId);
						if (this.bllRecord.Update(nxwrz_records))
						{
							return true;
						}
					}
					else if (int.TryParse(value, out itemScore))
					{
						nxwrz_records.ItemScore = itemScore;
						nxwrz_records.ItemValue = "";
						nxwrz_records.CreateTime = new DateTime?(Date);
						nxwrz_records.UserId = new Guid(this.ac.UserId);
						if (this.bllRecord.Update(nxwrz_records))
						{
							return true;
						}
					}
				}
				else
				{
					nxwrz_records = new NXWRZ.Model.nxwrz_records();
					nxwrz_records.Id = Guid.NewGuid();
					NXWRZ.Model.nxwrz_records_img model = this.bllImg.GetModel(Date, modelItem.Id, ClassId);
					if (model != null)
					{
						nxwrz_records.Id = model.RecordId;
					}
					nxwrz_records.ColumnId = modelItem.ColumnId;
					nxwrz_records.ColumnPath = modelItem.ColumnPath;
					nxwrz_records.ClassId = ClassId;
					nxwrz_records.GradeId = GradeId;
					nxwrz_records.ItemId = modelItem.Id;
					int itemScore2;
					if (int.TryParse(value, out itemScore2))
					{
						nxwrz_records.ItemScore = itemScore2;
					}
					nxwrz_records.Week = modelDuty.WeekNum;
					nxwrz_records.DutyId = modelDuty.Id;
					nxwrz_records.UserId = new Guid(this.ac.UserId);
					nxwrz_records.CreateTime = new DateTime?(Date);
					if (this.bllRecord.Add(nxwrz_records))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00004814 File Offset: 0x00002A14
		private void GetTotalTable(HttpContext context)
		{
			DateTime now = DateTime.Now;
			StringBuilder stringBuilder = new StringBuilder();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["GradeId"], out guid))
			{
				NXWRZ.Model.nxwrz_dutys model = this.bllDuty.GetModel(guid, now);
				if (DateTime.TryParse(context.Request.Form["time"], out now))
				{
					model = this.bllDuty.GetModel(guid, now);
				}
				string teachClassIds = new YunEdu.BLL.JC_Subjects().GetTeachClassIds(this.ac.modelAreaUser.ColumnID, this.ac.UserName, "");
				YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(guid);
				if (model != null && model2 != null)
				{
					DataTable dataTable;
					if (this.ac.RoleLevel.Contains(7.ToString()))
					{
						dataTable = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model2.GradeCode,
							"' or GradeCode='') and Description<>'请假人数' and Category=0 and ColumnId=",
							model2.SchoolColumnId
						}), "OrderId").Tables[0];
					}
					else
					{
						dataTable = this.bllItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model2.GradeCode,
							"' or GradeCode='') and Category=0 and ColumnId=",
							model2.SchoolColumnId
						}), "OrderId").Tables[0];
					}
					DataTable classTable = this.bllRecord.GetClassTable(guid, now);
					DataTable dataTable2;
					if (DateTime.TryParse(context.Request.Form["time"], out now))
					{
						dataTable2 = this.bllRecord.GetList(string.Format("ColumnId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) and ItemScore<>-1", this.ac.modelAreaUser.ColumnID, now.ToString("yyyy-MM-dd"))).Tables[0];
					}
					else
					{
						dataTable2 = this.bllRecord.GetList(string.Format("ColumnId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) and ItemScore<>-1", this.ac.modelAreaUser.ColumnID, DateTime.Now.ToString("yyyy-MM-dd"))).Tables[0];
					}
					bool flag = this.bllDuty_user.GetRecordCount(string.Format("DutyId='{0}' and UserId='{1}'", model.Id, this.ac.UserId)) > 0;
					stringBuilder.Append("<table><tr><th>班级</th><th>总人数</th>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<th>" + dataRow["Description"] + "</th>");
					}
					stringBuilder.Append("<th>备注</th></tr>");
					foreach (object obj2 in classTable.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						if (this.ac.RoleLevel.Contains(4.ToString()) || flag)
						{
							stringBuilder.AppendFormat("<tr><td>{0}</td><td>{1}</td>", dataRow2["ClassName"], dataRow2["TotalCount"]);
						}
						else
						{
							if (!teachClassIds.Contains(dataRow2["ClassId"].ToString()))
							{
								continue;
							}
							stringBuilder.AppendFormat("<tr class='myClass'><td>{0}</td><td>{1}</td>", dataRow2["ClassName"], dataRow2["TotalCount"]);
						}
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow dataRow3 = (DataRow)obj3;
							string arg = "";
							DataRow[] array = dataTable2.Select(string.Concat(new object[]
							{
								"ClassId='",
								dataRow2["ClassId"].ToString(),
								"' and ItemId='",
								dataRow3["Id"],
								"'"
							}));
							if (array.Length > 0)
							{
								arg = array[0]["ItemScore"].ToString();
							}
							stringBuilder.AppendFormat("<td>{0}</td>", arg);
						}
						DataTable dataTable3 = this.bllRecord.GetList(0, string.Format("ClassId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) AND ISNULL(Comment,'')<>''", dataRow2["ClassId"].ToString(), now.ToString("yyyy-MM-dd")), "Id").Tables[0];
						DataTable dataTable4 = this.bllImg.GetList(0, string.Format(" ClassId='{0}' and datediff(day,UploadTime,'{1}')=0", dataRow2["ClassId"].ToString(), now.ToString("yyyy-MM-dd")), "RecordId").Tables[0];
						if (dataTable3.Rows.Count > 0 || dataTable4.Rows.Count > 0)
						{
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><a class='comment' classid='",
								dataRow2["ClassId"].ToString(),
								"' date='",
								now,
								"' href='javascript:void(0)'>备注</a></td>"
							}));
						}
						else
						{
							stringBuilder.Append("<td>无</td>");
						}
					}
					stringBuilder.Append("</table>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00004E0C File Offset: 0x0000300C
		private void DownLoad(HttpContext context)
		{
			Guid id;
			if (Guid.TryParse(context.Request.Form["GradeId"], out id))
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
					string text = CodeTable.GetDirectoryTemp(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.files) + "校务日志导入模版.xls";
					DataToExcel.ExportEasy(dataTable2, "", text, context.Server.MapPath("/"));
					context.Response.Write(text);
				}
			}
			context.Response.Write("");
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00005068 File Offset: 0x00003268
		private void DownLoadDutys(HttpContext context)
		{
			Guid guid;
			if (Guid.TryParse(context.Request.Form["GradeId"], out guid))
			{
				YunEdu.Model.JC_GradeInfos model = new YunEdu.BLL.JC_GradeInfos().GetModel(guid);
				DataTable dataTable = new NXWRZ.BLL.nxwrz_dutys().GetList("GradeId='" + guid + "' ORDER BY WeekNum").Tables[0];
				DataTable dataTable2 = new DataTable();
				if (model != null && dataTable.Rows.Count > 0)
				{
					dataTable2.Columns.Add("周次");
					dataTable2.Columns.Add("周开始时间");
					dataTable2.Columns.Add("周结束时间");
					dataTable2.Columns.Add("身份证号");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataRow dataRow2 = dataTable2.NewRow();
						dataRow2["周次"] = dataRow["WeekNum"].ToString();
						dataRow2["周开始时间"] = Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("yyyy-MM-dd");
						dataRow2["周结束时间"] = Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("yyyy-MM-dd");
						dataTable2.Rows.Add(dataRow2);
					}
					string text = CodeTable.GetDirectoryTemp(this.ac.modelAreaUser.ColumnPath, this.ac.UserName, CodeTable.FileType.files) + "值周导入模版.xls";
					int count = dataTable2.Columns.Count;
					HSSFWorkbook hssfworkbook = new HSSFWorkbook();
					IDataFormat dataFormat = hssfworkbook.CreateDataFormat();
					HSSFCellStyle hssfcellStyle = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
					hssfcellStyle.BorderBottom = BorderStyle.THIN;
					hssfcellStyle.BorderLeft = BorderStyle.THIN;
					hssfcellStyle.BorderRight = BorderStyle.THIN;
					hssfcellStyle.BorderTop = BorderStyle.THIN;
					hssfcellStyle.VerticalAlignment = VerticalAlignment.CENTER;
					hssfcellStyle.Alignment = HorizontalAlignment.CENTER;
					hssfcellStyle.WrapText = true;
					hssfcellStyle.DataFormat = dataFormat.GetFormat("@");
					HSSFFont hssffont = (HSSFFont)hssfworkbook.CreateFont();
					hssffont.FontHeight = 200.0;
					hssfcellStyle.SetFont(hssffont);
					HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
					hssfsheet.SetColumnWidth(0, 2048);
					hssfsheet.SetColumnWidth(1, 4608);
					hssfsheet.SetColumnWidth(2, 4608);
					hssfsheet.SetColumnWidth(3, 6400);
					HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
					for (int i = 0; i < count; i++)
					{
						HSSFCell hssfcell = (HSSFCell)hssfrow.CreateCell(i);
					}
					hssfrow.GetCell(0).SetCellValue("周次");
					hssfrow.GetCell(1).SetCellValue("周开始时间");
					hssfrow.GetCell(2).SetCellValue("周结束时间");
					hssfrow.GetCell(3).SetCellValue("身份证号");
					hssfrow.Height = 700;
					HSSFCellStyle hssfcellStyle2 = (HSSFCellStyle)hssfworkbook.CreateCellStyle();
					hssfcellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
					hssfcellStyle2.Alignment = HorizontalAlignment.CENTER;
					HSSFFont hssffont2 = (HSSFFont)hssfworkbook.CreateFont();
					hssffont2.FontHeight = 360.0;
					hssfcellStyle2.SetFont(hssffont2);
					hssfrow.GetCell(0).CellStyle = hssfcellStyle2;
					hssfrow.GetCell(1).CellStyle = hssfcellStyle2;
					hssfrow.GetCell(2).CellStyle = hssfcellStyle2;
					hssfrow.GetCell(3).CellStyle = hssfcellStyle2;
					for (int j = 0; j < dataTable2.Rows.Count; j++)
					{
						DataRow dataRow3 = dataTable2.Rows[j];
						HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(j + 1);
						hssfrow2.Height = 600;
						this.CreateCellCustom(hssfrow2, hssfcellStyle, count);
						for (int k = 0; k < count; k++)
						{
							hssfrow2.GetCell(k).SetCellValue(dataRow3[k].ToString());
						}
					}
					string text2 = context.Server.MapPath("/");
					foreach (string text3 in text.Split(new char[]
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
						using (FileStream fileStream = new FileStream((context.Server.MapPath("/") + text.Replace("/", "\\")).Replace("\\\\", "\\"), FileMode.Create, FileAccess.Write))
						{
							hssfworkbook.Write(fileStream);
						}
					}
					context.Response.Write(text);
				}
			}
			context.Response.Write("");
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000055E8 File Offset: 0x000037E8
		private void CreateCellCustom(HSSFRow dr, HSSFCellStyle cellStyle, int num)
		{
			for (int i = 0; i < num; i++)
			{
				HSSFCell hssfcell = (HSSFCell)dr.CreateCell(i);
				hssfcell.SetCellType(CellType.STRING);
				hssfcell.CellStyle = cellStyle;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000561C File Offset: 0x0000381C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000014 RID: 20
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000015 RID: 21
		private NXWRZ.BLL.nxwrz_duty_users bllDuty_user = new NXWRZ.BLL.nxwrz_duty_users();

		// Token: 0x04000016 RID: 22
		private NXWRZ.BLL.nxwrz_items bllItems = new NXWRZ.BLL.nxwrz_items();

		// Token: 0x04000017 RID: 23
		private NXWRZ.BLL.nxwrz_records bllRecord = new NXWRZ.BLL.nxwrz_records();

		// Token: 0x04000018 RID: 24
		private NXWRZ.BLL.nxwrz_dutys bllDuty = new NXWRZ.BLL.nxwrz_dutys();

		// Token: 0x04000019 RID: 25
		private NXWRZ.BLL.nxwrz_records_img bllImg = new NXWRZ.BLL.nxwrz_records_img();

		// Token: 0x0400001A RID: 26
		private NXWRZ.BLL.nxwrz_months bllMonth = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x02000006 RID: 6
		public class Resault
		{
			// Token: 0x0400001B RID: 27
			public bool IsOther;

			// Token: 0x0400001C RID: 28
			public string OrdValue = "";

			// Token: 0x0400001D RID: 29
			public bool IsSuccess;

			// Token: 0x0400001E RID: 30
			public string Msg = "";

			// Token: 0x0400001F RID: 31
			public string Id;
		}
	}
}
