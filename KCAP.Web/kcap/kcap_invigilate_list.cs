using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using KCAP.BLL;
using KCAP.Model;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace KCAP.Web.kcap
{
	// Token: 0x0200000B RID: 11
	public class kcap_invigilate_list : Page
	{
		// Token: 0x0600002D RID: 45 RVA: 0x000058C4 File Offset: 0x00003AC4
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["examid"], out this.examId);
			if ((this.modelExam = new KCAP.BLL.kcap_exam().GetModel(this.examId)) == null)
			{
				throw new Exception("考试不存在！");
			}
			if (!base.IsPostBack)
			{
				this.initData();
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00005938 File Offset: 0x00003B38
		private void initData()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table class=\"table table-bordered\" cellspacing=\"1\" cellpadding=\"3\">");
			stringBuilder.Append("<tr>");
			stringBuilder.Append("<td colspan=\"3\" rowspan=\"4\" class=\"roomtitle\"><div style=\"text-align:right;\"><span>考场 &nbsp;&nbsp;&nbsp; 班级</span></div><div style=\"text-align:left;\"><span>时间、科目</span></div></td>");
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			DataTable dataTable = new KCAP.BLL.kcap_room_numbers().GetList(0, "examid='" + this.examId + "'", "sort,number").Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				if (dataTable.Rows.Count - i == 1)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<th><div class=\"fl\"><span>",
						i + 1,
						"</span><div class=\"fl-act\" style=\"top:33px;width:100%;\"><span class=\"fl-act-li\" onclick=\"EditRoom('",
						dataTable.Rows[i]["id"],
						"')\">编辑</span>&nbsp;<span class=\"fl-act-li\" onclick=\"DelRoom('",
						dataTable.Rows[i]["id"],
						"')\">删除</span></div></div></th>"
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<th><div class=\"fl\"><span>",
						i + 1,
						"</span><div class=\"fl-act\" style=\"top:33px;width:100%;\"><span class=\"fl-act-li\" onclick=\"EditRoom('",
						dataTable.Rows[i]["id"],
						"')\">编辑</span></div></div></th>"
					}));
				}
				stringBuilder2.Append("<td>" + dataTable.Rows[i]["number"] + "</td>");
				KCAP.Model.kcap_rooms model = this.bllRooms.GetModel(new Guid(dataTable.Rows[i]["roomid"].ToString()));
				if (model != null)
				{
					stringBuilder3.Append("<td>" + model.Name + "</td>");
				}
				else
				{
					stringBuilder3.Append("<td></td>");
				}
				stringBuilder4.Append("<td></td>");
			}
			stringBuilder.Append("<td><a title=\"添加考场、班级\" onclick=\"EditRoom();\">添加</a></td>");
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("<td></td>");
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append("<td></td>");
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder4.ToString());
			stringBuilder.Append("<td></td>");
			stringBuilder.Append("</tr>");
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			DataTable examsubjectByDistinctDate = new KCAP.BLL.kcap_exam_subject().GetExamsubjectByDistinctDate(this.examId);
			DataTable dataTable2 = examsubjectByDistinctDate.DefaultView.ToTable(true, new string[]
			{
				"date"
			});
			foreach (object obj in dataTable2.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				DataRow[] array = examsubjectByDistinctDate.Select("date='" + dataRow["date"] + "'");
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append("<tr>");
					if (i == 0)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<td rowspan=\"",
							array.Length,
							"\" class=\"monthyday\"><span>",
							Common.ConvertChinese(DateTime.Parse(array[i]["date"].ToString())),
							"</span></td>"
						}));
					}
					stringBuilder.Append(string.Concat(new object[]
					{
						"<td>",
						array[i]["begintime"],
						"<br/>―<br/>",
						array[i]["endtime"],
						"</td>"
					}));
					stringBuilder.Append("<td>" + array[i]["ExamSubject"] + "</td>");
					for (int j = 0; j < dataTable.Rows.Count; j++)
					{
						string text = string.Concat(new object[]
						{
							" onclick=\"EditInvigilate('",
							dataTable.Rows[j]["Id"],
							"','",
							array[i]["id"],
							"')\" "
						});
						KCAP.Model.kcap_Invigilate model2 = this.bllInvigilate.GetModel(new Guid(dataTable.Rows[j]["Id"].ToString()), new Guid(array[i]["id"].ToString()));
						if (model2 != null)
						{
							string text2 = "<span>" + aspnet_Users.GetCName(model2.Invigilator) + "</span>";
							if (this.bllInvigilate.GetRecordCount(string.Concat(new object[]
							{
								"Invigilator='",
								model2.Invigilator,
								"'AND ExamRecordId in(SELECT kcap_room_numbers.Id FROM kcap_room_numbers INNER JOIN kcap_exam ON ExamId=kcap_exam.Id AND GradeId!='",
								this.modelExam.GradeId,
								"'AND TimeEnd>='",
								DateTime.Now,
								"'AND TermId='",
								this.modelExam.TermId,
								"')"
							})) > 0)
							{
								text2 = text2.Replace("<span>", "<span style=\"color:red;\">");
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"<td><div class=\"fl\">",
								text2,
								"<div class=\"fl-act\" style=\"top:33px;width:100%;\"><span class=\"fl-act-li\"",
								text,
								">编辑</span>&nbsp;<span class=\"fl-act-li\" onclick=\"DelInvigilate('",
								model2.Id,
								"')\">删除</span></div></div></td>"
							}));
						}
						else
						{
							stringBuilder.Append("<td><a title=\"添加监考老师\" " + text + ">添加</a></td>");
						}
					}
					stringBuilder.Append("<td></td>");
					stringBuilder.Append("</tr>");
				}
			}
			stringBuilder.Append("</table>");
			this.litInvigilate.Text = stringBuilder.ToString();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00006068 File Offset: 0x00004268
		protected void btnExport_Click(object sender, EventArgs e)
		{
			KCAP.Model.kcap_exam model = new KCAP.BLL.kcap_exam().GetModel(this.examId);
			if (model != null)
			{
				HSSFWorkbook hssfworkbook = new HSSFWorkbook();
				HSSFSheet hssfsheet = (HSSFSheet)hssfworkbook.CreateSheet("Sheet1");
				ICellStyle cellStyle = hssfworkbook.CreateCellStyle();
				cellStyle.VerticalAlignment = VerticalAlignment.CENTER;
				cellStyle.Alignment = HorizontalAlignment.CENTER;
				cellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				IFont font = hssfworkbook.CreateFont();
				font.IsBold = true;
				cellStyle.SetFont(font);
				ICellStyle cellStyle2 = hssfworkbook.CreateCellStyle();
				cellStyle2.VerticalAlignment = VerticalAlignment.CENTER;
				cellStyle2.Alignment = HorizontalAlignment.CENTER;
				cellStyle2.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle2.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle2.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle2.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle2.WrapText = true;
				cellStyle2.SetFont(font);
				ICellStyle cellStyle3 = hssfworkbook.CreateCellStyle();
				cellStyle3.VerticalAlignment = VerticalAlignment.CENTER;
				cellStyle3.Alignment = HorizontalAlignment.CENTER;
				cellStyle3.BorderTop = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle3.BorderBottom = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle3.BorderLeft = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle3.BorderRight = NPOI.SS.UserModel.BorderStyle.THIN;
				cellStyle2.WrapText = true;
				HSSFRow hssfrow = (HSSFRow)hssfsheet.CreateRow(0);
				hssfrow.CreateCell(0).CellStyle = cellStyle;
				hssfrow.CreateCell(1).CellStyle = cellStyle;
				hssfrow.CreateCell(2).CellStyle = cellStyle;
				HSSFRow hssfrow2 = (HSSFRow)hssfsheet.CreateRow(1);
				hssfrow2.CreateCell(0).CellStyle = cellStyle;
				hssfrow2.CreateCell(1).CellStyle = cellStyle;
				hssfrow2.CreateCell(2).CellStyle = cellStyle;
				string text = "";
				YunEdu.Model.BM_Areas model2 = new YunEdu.BLL.BM_Areas().GetModel(model.ColumnId.Value);
				if (model2 != null)
				{
					text = model2.AreaName;
				}
				text = text + model.TimeBegin.Value.Year + "届";
				YunEdu.Model.JC_GradeInfos model3 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
				if (model3 != null)
				{
					text += model3.GradeName;
				}
				text = text + "“" + model.ExamName + "”监考表";
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					"（",
					model.TimeBegin.Value.Month,
					"月",
					model.TimeBegin.Value.Day,
					"日―"
				});
				if (model.TimeBegin.Value.Month == model.TimeEnd.Value.Month)
				{
					text = text + model.TimeEnd.Value.Day + "日）";
				}
				else
				{
					obj = text;
					text = string.Concat(new object[]
					{
						obj,
						model.TimeEnd.Value.Month,
						"月",
						model.TimeEnd.Value.Day,
						"日）"
					});
				}
				hssfrow.GetCell(0).SetCellValue(text);
				HSSFRow hssfrow3 = (HSSFRow)hssfsheet.CreateRow(2);
				hssfrow3.CreateCell(0);
				hssfrow3.CreateCell(1);
				hssfrow3.CreateCell(2);
				HSSFRow hssfrow4 = (HSSFRow)hssfsheet.CreateRow(3);
				hssfrow4.CreateCell(0);
				hssfrow4.CreateCell(1);
				hssfrow4.CreateCell(2);
				HSSFRow hssfrow5 = (HSSFRow)hssfsheet.CreateRow(4);
				hssfrow5.CreateCell(0);
				hssfrow5.CreateCell(1);
				hssfrow5.CreateCell(2);
				HSSFRow hssfrow6 = (HSSFRow)hssfsheet.CreateRow(5);
				hssfrow6.CreateCell(0);
				hssfrow6.CreateCell(1);
				hssfrow6.CreateCell(2);
				hssfsheet.AddMergedRegion(new CellRangeAddress(hssfrow3.RowNum, hssfrow6.RowNum, 0, 2));
				hssfrow3.GetCell(0).SetCellValue("                                         考场     班级\n时间、科目");
				hssfsheet.SetColumnWidth(0, 5000);
				DataTable dataTable = new KCAP.BLL.kcap_room_numbers().GetList(0, "examid='" + model.Id + "'", "sort,number").Tables[0];
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					int num = 0;
					hssfrow.CreateCell(hssfrow.Cells.Count).CellStyle = cellStyle;
					hssfrow2.CreateCell(hssfrow2.Cells.Count).CellStyle = cellStyle;
					hssfrow3.CreateCell(hssfrow3.Cells.Count).CellStyle = cellStyle2;
					hssfrow3.GetCell(hssfrow3.Cells.Count - 1).SetCellValue((double)(i + 1));
					hssfrow4.CreateCell(hssfrow4.Cells.Count).CellStyle = cellStyle3;
					hssfrow4.GetCell(hssfrow4.Cells.Count - 1).SetCellValue(dataTable.Rows[i]["number"].ToString());
					int num2 = Encoding.UTF8.GetBytes(dataTable.Rows[i]["number"].ToString()).Length;
					if (num2 > num)
					{
						num = num2;
					}
					KCAP.Model.kcap_rooms model4 = this.bllRooms.GetModel(new Guid(dataTable.Rows[i]["roomid"].ToString()));
					if (model4 != null)
					{
						hssfrow5.CreateCell(hssfrow5.Cells.Count).CellStyle = cellStyle3;
						hssfrow5.GetCell(hssfrow5.Cells.Count - 1).SetCellValue(model4.Name);
						num2 = Encoding.UTF8.GetBytes(model4.Name).Length;
						if (num2 > num)
						{
							num = num2;
						}
					}
					hssfrow6.CreateCell(hssfrow6.Cells.Count).CellStyle = cellStyle3;
					hssfsheet.SetColumnWidth(hssfrow3.Cells.Count - 1, 250 * num);
				}
				hssfsheet.AddMergedRegion(new CellRangeAddress(hssfrow.RowNum, hssfrow2.RowNum, 0, hssfrow.Cells.Count - 1));
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				DataTable examsubjectByDistinctDate = new KCAP.BLL.kcap_exam_subject().GetExamsubjectByDistinctDate(model.Id);
				DataTable dataTable2 = examsubjectByDistinctDate.DefaultView.ToTable(true, new string[]
				{
					"date"
				});
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					DataRow[] array = examsubjectByDistinctDate.Select("date='" + dataRow["date"] + "'");
					for (int i = 0; i < array.Length; i++)
					{
						HSSFRow hssfrow7 = (HSSFRow)hssfsheet.CreateRow(hssfsheet.PhysicalNumberOfRows);
						hssfrow7.Height = 900;
						hssfrow7.CreateCell(0).CellStyle = cellStyle3;
						hssfrow7.CreateCell(1).CellStyle = cellStyle3;
						hssfrow7.CreateCell(2).CellStyle = cellStyle3;
						hssfrow7.GetCell(0).SetCellValue(Common.ConvertChinese(DateTime.Parse(array[i]["date"].ToString())));
						if (array.Length > 1 && array.Length - i == 1)
						{
							hssfsheet.AddMergedRegion(new CellRangeAddress(hssfsheet.PhysicalNumberOfRows - array.Length, hssfsheet.PhysicalNumberOfRows - 1, 0, 0));
						}
						hssfrow7.GetCell(1).SetCellValue(array[i]["begintime"] + "\n―\n" + array[i]["endtime"]);
						hssfrow7.GetCell(2).SetCellValue(array[i]["ExamSubject"].ToString());
						for (int j = 0; j < dataTable.Rows.Count; j++)
						{
							KCAP.Model.kcap_Invigilate model5 = this.bllInvigilate.GetModel(new Guid(dataTable.Rows[j]["Id"].ToString()), new Guid(array[i]["id"].ToString()));
							if (model5 != null)
							{
								hssfrow7.CreateCell(hssfrow7.Cells.Count).CellStyle = cellStyle3;
								hssfrow7.GetCell(hssfrow7.Cells.Count - 1).SetCellValue(aspnet_Users.GetCName(model5.Invigilator));
							}
							else
							{
								hssfrow7.CreateCell(hssfrow7.Cells.Count).CellStyle = cellStyle3;
							}
						}
					}
				}
				MemoryStream memoryStream = new MemoryStream();
				hssfworkbook.Write(memoryStream);
				base.Response.AddHeader("Content-Disposition", "attachment;filename=" + base.Server.UrlEncode(model.ExamName + ".xls"));
				base.Response.ContentType = "application/octet-stream";
				base.Response.BinaryWrite(memoryStream.ToArray());
				base.Response.End();
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00006ABC File Offset: 0x00004CBC
		protected void btnWXPush_Click(object sender, EventArgs e)
		{
			try
			{
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				StringBuilder stringBuilder = new StringBuilder();
				string url = string.Concat(new object[]
				{
					HttpContext.Current.Request.Url.Scheme,
					"://",
					HttpContext.Current.Request.Url.Authority,
					"/kcap/m/m_myInvigilate.html?category=yun&examid=",
					this.modelExam.Id
				});
				DataTable invigilateTeacherByExamId = new KCAP.BLL.kcap_Invigilate().GetInvigilateTeacherByExamId(this.modelExam.Id);
				foreach (object obj in invigilateTeacherByExamId.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					stringBuilder.Append(dataRow["UserNo"] + "|");
				}
				if (stringBuilder.Length > 0)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = this.modelExam.ExamName;
					qyArticlesNews.description = "发布了“" + this.modelExam.ExamName + "”监考表。";
					qyArticlesNews.picurl = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + "/m/images/homework.jpg";
					qyArticlesNews.url = url;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
					qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
					QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
				}
			}
			catch (Exception)
			{
				MessageBox.ResponseScript(this, "layer.msg('推送失败！');");
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00006D04 File Offset: 0x00004F04
		protected void btnQuery_Click(object sender, EventArgs e)
		{
			this.initData();
		}

		// Token: 0x0400005E RID: 94
		private KCAP.BLL.kcap_rooms bllRooms = new KCAP.BLL.kcap_rooms();

		// Token: 0x0400005F RID: 95
		private KCAP.BLL.kcap_Invigilate bllInvigilate = new KCAP.BLL.kcap_Invigilate();

		// Token: 0x04000060 RID: 96
		private KCAP.Model.kcap_exam modelExam = new KCAP.Model.kcap_exam();

		// Token: 0x04000061 RID: 97
		private Guid examId = Guid.Empty;

		// Token: 0x04000062 RID: 98
		protected HtmlForm form1;

		// Token: 0x04000063 RID: 99
		protected ScriptManager ScriptManager1;

		// Token: 0x04000064 RID: 100
		protected UpdatePanel container;

		// Token: 0x04000065 RID: 101
		protected Button btnQuery;

		// Token: 0x04000066 RID: 102
		protected Button btnExport;

		// Token: 0x04000067 RID: 103
		protected Button btnWXPush;

		// Token: 0x04000068 RID: 104
		protected Literal litInvigilate;

		// Token: 0x04000069 RID: 105
		protected HiddenField hidTeacherName;

		// Token: 0x0400006A RID: 106
		protected HiddenField hidTeacherUserno;
	}
}
