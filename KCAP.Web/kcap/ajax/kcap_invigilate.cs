using System;
using System.Data;
using System.Text;
using System.Web;
using KCAP.BLL;
using KCAP.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace KCAP.Web.kcap.ajax
{
	// Token: 0x02000003 RID: 3
	public class kcap_invigilate : IHttpHandler
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000026EC File Offset: 0x000008EC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (this.ac.User.Identity.IsAuthenticated)
			{
				if (!string.IsNullOrEmpty(context.Request.QueryString["Method"]))
				{
					string text = context.Request.QueryString["Method"];
					string text2 = text;
					if (text2 != null)
					{
						if (!(text2 == "del_invigilate_roomnumbers"))
						{
							if (!(text2 == "del_Invigilate"))
							{
								if (text2 == "GetMyInvigilate")
								{
									this.GetMyInvigilate(context);
								}
							}
							else
							{
								this.del_Invigilate(context);
							}
						}
						else
						{
							this.del_invigilate_roomnumbers(context);
						}
					}
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000027AC File Offset: 0x000009AC
		private void GetMyInvigilate(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["examid"], out empty);
			string text = "";
			KCAP.Model.kcap_exam model = new KCAP.BLL.kcap_exam().GetModel(empty);
			if (model != null)
			{
				text = text + model.TimeBegin.Value.Year + "届";
				YunEdu.Model.JC_GradeInfos model2 = new YunEdu.BLL.JC_GradeInfos().GetModel(model.GradeId);
				if (model2 != null)
				{
					text += model2.GradeName;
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
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table class=\"table table-bordered\" cellspacing=\"1\" cellpadding=\"3\">");
			stringBuilder.Append("<tr><th colspan=\"{0}\">" + text + "</th></tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append("<td colspan=\"3\" rowspan=\"4\" class=\"roomtitle\"><div style=\"text-align:right;\"><span>考场 &nbsp;&nbsp;&nbsp; 班级</span></div><div style=\"text-align:left;\"><span>时间、科目</span></div></td>");
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			StringBuilder stringBuilder4 = new StringBuilder();
			DataTable dataTable = new KCAP.BLL.kcap_room_numbers().GetList(0, string.Concat(new object[]
			{
				"examid='",
				empty,
				"'AND Id IN(SELECT ExamRecordId from kcap_Invigilate WHERE ExamRecordId=kcap_room_numbers.Id AND Invigilator='",
				this.ac.UserId,
				"')"
			}), "sort,number").Tables[0];
			for (int i = 0; i < dataTable.Rows.Count; i++)
			{
				stringBuilder.Append("<th>" + (i + 1) + "</th>");
				stringBuilder2.Append("<td>" + dataTable.Rows[i]["number"] + "</td>");
				KCAP.Model.kcap_rooms model3 = this.bllRooms.GetModel(new Guid(dataTable.Rows[i]["roomid"].ToString()));
				if (model3 != null)
				{
					stringBuilder3.Append("<td>" + model3.Name + "</td>");
				}
				else
				{
					stringBuilder3.Append("<td></td>");
				}
				stringBuilder4.Append("<td></td>");
			}
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder3.ToString());
			stringBuilder.Append("</tr>");
			stringBuilder.Append("<tr>");
			stringBuilder.Append(stringBuilder4.ToString());
			stringBuilder.Append("</tr>");
			YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
			DataTable examsubjectByDistinctDate = new KCAP.BLL.kcap_exam_subject().GetExamsubjectByDistinctDate(empty);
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
						string text2 = string.Concat(new object[]
						{
							" onclick=\"EditInvigilate('",
							dataTable.Rows[j]["Id"],
							"','",
							array[i]["id"],
							"')\" "
						});
						KCAP.Model.kcap_Invigilate model4 = this.bllInvigilate.GetModel(new Guid(dataTable.Rows[j]["Id"].ToString()), new Guid(array[i]["id"].ToString()));
						if (model4 != null)
						{
							stringBuilder.Append("<td>" + aspnet_Users.GetCName(model4.Invigilator) + "</td>");
						}
						else
						{
							stringBuilder.Append("<td></td>");
						}
					}
					stringBuilder.Append("</tr>");
				}
			}
			stringBuilder.Append("</table>");
			context.Response.Write(string.Format(stringBuilder.ToString(), 3 + dataTable.Rows.Count));
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002F24 File Offset: 0x00001124
		private void del_invigilate_roomnumbers(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["roomnumbersid"], out empty);
			KCAP.Model.kcap_room_numbers model = this.bllRoom_numbers.GetModel(empty);
			if (model != null)
			{
				this.bllInvigilate.DeleteByRoomnumbersId(model.Id);
				this.bllRoom_numbers.Delete(model.Id);
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002F90 File Offset: 0x00001190
		private void del_Invigilate(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid.TryParse(context.Request.QueryString["invigilateid"], out empty);
			new KCAP.BLL.kcap_Invigilate().Delete(empty);
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002FD0 File Offset: 0x000011D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000009 RID: 9
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x0400000A RID: 10
		private KCAP.BLL.kcap_room_numbers bllRoom_numbers = new KCAP.BLL.kcap_room_numbers();

		// Token: 0x0400000B RID: 11
		private KCAP.BLL.kcap_rooms bllRooms = new KCAP.BLL.kcap_rooms();

		// Token: 0x0400000C RID: 12
		private KCAP.BLL.kcap_Invigilate bllInvigilate = new KCAP.BLL.kcap_Invigilate();
	}
}
