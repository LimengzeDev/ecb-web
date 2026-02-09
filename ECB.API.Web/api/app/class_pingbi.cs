using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000009 RID: 9
	public class class_pingbi : IHttpHandler
	{
		// Token: 0x06000079 RID: 121 RVA: 0x0000D050 File Offset: 0x0000B250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "getHeadClassInfo":
					this.getHeadClassInfo(context);
					break;
				case "getGradeClassList":
					this.getGradeClassList(context);
					break;
				case "getGradeInfo":
					this.getGradeInfo(context);
					break;
				case "getClassInfo":
					this.getClassInfo(context);
					break;
				case "getScordsDay":
					this.GetScordsDay(context);
					break;
				case "getDuty":
					this.getDuty(context);
					break;
				case "getScordsWeek":
					this.GetScordsWeek(context);
					break;
				case "getDutyMonth":
					this.getDutyMonth(context);
					break;
				case "getScordsMonth":
					this.GetScordsMonth(context);
					break;
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000D1AC File Offset: 0x0000B3AC
		private void getHeadClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["userId"];
			string text3 = context.Request.QueryString["isHeadTeacher"];
			string str = context.Request.QueryString["userName"];
			string a = context.Request.QueryString["ddltype"];
			string date = context.Request.QueryString["date"];
			string text4 = context.Request.QueryString["gradeId"];
			actionResult.code = false;
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				string text5 = " 1=1 ";
				if (string.IsNullOrEmpty(text4))
				{
					if (!string.IsNullOrEmpty(text2))
					{
						text5 = text5 + " and (b.ID in ( SELECT  ClassId FROM dbo.nxwrz_records WHERE DutyId in (select DutyId from nxwrz_duty_users where UserId='" + text2 + "'))";
						text5 = text5 + " or b.ID IN (SELECT Id FROM dbo.JC_ClassInfos WHERE TeacherNo='" + str + "'))";
					}
					else
					{
						text5 += " and b.ID in (SELECT ClassId FROM dbo.nxwrz_records) ";
					}
				}
				DataTable dataTable = this.bll_records.getGradeClassInfo(text5, num, text4).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					if (a == "week")
					{
						DataTable dataTable2 = this.bllDuty.GetdutysWeek(num, new Guid(dataTable.Rows[0]["GradeId"].ToString()), date).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							actionResult.obj = dataTable2;
							actionResult.code = true;
						}
					}
					else if (a == "month")
					{
						DataTable dataTable3 = this.bllDuty.GetdutysMonth(num, date).Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							actionResult.obj = dataTable3;
							actionResult.code = true;
						}
					}
					else
					{
						actionResult.code = true;
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000D464 File Offset: 0x0000B664
		private void getGradeInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["userId"];
			string text3 = context.Request.QueryString["isHeadTeacher"];
			string str = context.Request.QueryString["userName"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				string text4 = "1=1";
				if (!string.IsNullOrEmpty(text2))
				{
					text4 = text4 + " and ( ID in ( SELECT  ClassId FROM dbo.nxwrz_records WHERE DutyId in (select DutyId from nxwrz_duty_users where UserId='" + text2 + "'))";
					text4 = text4 + " or ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='" + str + "'))";
				}
				else
				{
					text4 += " and ID in (SELECT GradeId FROM dbo.nxwrz_records) ";
				}
				DataTable dataTable = this.bll_records.getGradeInfo(text4, schoolColumnId).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		private void getGradeClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int schoolColumnId = 0;
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["userId"];
			string text3 = context.Request.QueryString["isHeadTeacher"];
			string text4 = context.Request.QueryString["userName"];
			actionResult.code = false;
			actionResult.msg = "未获取到信息";
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				List<class_pingbi.CollapseEntity> list = new List<class_pingbi.CollapseEntity>();
				MembershipUser user = Membership.GetUser(text4);
				if (user != null)
				{
					string roleLevel = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(new Guid(user.ProviderUserKey.ToString()));
				}
				string text5 = "1=1";
				if (!string.IsNullOrEmpty(text2))
				{
					string text6 = text5;
					text5 = string.Concat(new string[]
					{
						text6,
						" and ( ID in ( SELECT  GradeId FROM dbo.nxwrz_records WHERE DutyId in (select DutyId from nxwrz_duty_users where UserId='",
						text2,
						"'))  or ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='",
						text4,
						"'))"
					});
				}
				else
				{
					text5 += " and ID in (SELECT GradeId FROM dbo.nxwrz_records) ";
				}
				DataTable dataTable = this.bll_records.getGradeInfo(text5, schoolColumnId).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						text5 = " 1=1 ";
						if (!string.IsNullOrEmpty(text2))
						{
							string text6 = text5;
							text5 = string.Concat(new string[]
							{
								text6,
								" and (b.ID in  ( SELECT  ClassId FROM dbo.nxwrz_records WHERE DutyId in (select DutyId from nxwrz_duty_users where UserId='",
								text2,
								"')) or b.ID IN (SELECT ID FROM dbo.JC_ClassInfos WHERE TeacherNo='",
								text4,
								"'))"
							});
						}
						else
						{
							text5 += " and b.ID in (SELECT ClassId FROM dbo.nxwrz_records) ";
						}
						DataTable dataTable2 = this.bll_records.getClassInfo(text5, schoolColumnId, dataRow["ID"].ToString()).Tables[0];
						if (dataTable2 != null && dataTable2.Rows.Count > 0)
						{
							class_pingbi.CollapseEntity collapseEntity = new class_pingbi.CollapseEntity
							{
								id = dataRow["ID"].ToString(),
								name = dataRow["GradeName"].ToString(),
								parentId = text.ToString()
							};
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								class_pingbi.CollapseEntity item = new class_pingbi.CollapseEntity
								{
									id = dataRow2["ID"].ToString(),
									name = dataRow2["ClassName"].ToString(),
									parentId = collapseEntity.id
								};
								collapseEntity.childs.Add(item);
							}
							list.Add(collapseEntity);
						}
					}
				}
				if (list.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = list;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000DA20 File Offset: 0x0000BC20
		private void getClassInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["userId"];
			string gradeid = context.Request.QueryString["gradeId"];
			string text3 = context.Request.QueryString["isHeadTeacher"];
			string str = context.Request.QueryString["userName"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				string text4 = " 1=1 ";
				if (!string.IsNullOrEmpty(text2))
				{
					text4 = text4 + " and ( b.ID in ( SELECT  ClassId FROM dbo.nxwrz_records WHERE DutyId in (select DutyId from nxwrz_duty_users where UserId='" + text2 + "'))";
					text4 = text4 + " or b.ID IN (SELECT Id FROM dbo.JC_ClassInfos WHERE TeacherNo='" + str + "'))";
				}
				else
				{
					text4 += " and b.ID in (SELECT ClassId FROM dbo.nxwrz_records) ";
				}
				DataTable dataTable = this.bll_records.getClassInfo(text4, schoolColumnId, gradeid).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000DBA8 File Offset: 0x0000BDA8
		private void GetScordsDay(HttpContext context)
		{
			string text = context.Request.Form["RoleLevel"];
			string text2 = context.Request.Form["classId"];
			string s = context.Request.Form["day"];
			DateTime dtTime = Convert.ToDateTime(string.Format("{0:yyyy-MM-dd}", DateTime.Parse(s).AddDays(-1.0)));
			DateTime dateTime = dtTime.AddDays((double)(1 - Convert.ToInt32(dtTime.DayOfWeek.ToString("d"))));
			ActionResult actionResult = new ActionResult();
			DataTable dataTable = new DataTable();
			StringBuilder stringBuilder = new StringBuilder();
			Guid id;
			if (Guid.TryParse(text2, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(this.model_ClassInfos.GradeId);
					stringBuilder.Append("<table><tr class='trhead'><th width='36%'>打分项</th><th width='14%'>分数</th><th width='38%'>打分项</th><th width='12%'>分数</th></tr>");
					ECB.API.Model.nxwrz_months model2 = this.bllMonth.GetModel(Convert.ToInt32(this.model_ClassInfos.SchoolId), dtTime);
					if (model2 != null)
					{
						ECB.API.Model.nxwrz_dutys model3 = this.bllDuty.GetModel(this.model_ClassInfos.GradeId, dtTime);
						if (model3 != null && this.model_ClassInfos != null)
						{
							string text3 = DateTime.Parse(s).AddDays(-1.0).ToString("yyyy-MM-dd 23:59:59");
							string text4 = DateTime.Parse(s).ToString("yyyy-MM-dd 23:59:59");
							string where = string.Concat(new object[]
							{
								"GradeId='",
								model.ID,
								"' AND ClassId='",
								text2,
								"' AND CreateTime>'",
								text3,
								"' AND CreateTime<='",
								text4,
								"'"
							});
							string field = " a.Description,ISNULL(b.ItemScore,0) records";
							string text5 = string.Concat(new object[]
							{
								" (GradeCode='",
								model.GradeCode,
								"' or GradeCode='')  and Category=0 and ItemType<>'3' and IsSta=1 and a.ColumnId=",
								model.SchoolColumnId
							});
							dataTable = this.bll_records.GetItemrecords(field, where, text5 + " order by OrderId").Tables[0];
							string text6 = this.bll_records.GetItemrecords(" SUM(b.ItemScore) count ", where, text5).Tables[0].Rows[0]["count"].ToString().Replace(".00", " ").Trim();
							if (dataTable.Rows.Count > 0)
							{
								for (int i = 0; i < dataTable.Rows.Count; i++)
								{
									string text7 = dataTable.Rows[i]["records"].ToString().Replace(".00", " ").Trim();
									if (text7 != "0")
									{
										text7 += '分';
									}
									else
									{
										text7 = "";
									}
									if (i % 2 == 0)
									{
										stringBuilder.Append("<tr><td><span>" + dataTable.Rows[i]["Description"].ToString() + "</span></td>");
										stringBuilder.Append("<td class='tdScore'><span>" + text7 + "</span></td>");
									}
									if (i % 2 != 0)
									{
										stringBuilder.Append("<td><span>" + dataTable.Rows[i]["Description"].ToString() + "</span></td>");
										stringBuilder.Append("<td class='tdScore'><span>" + text7 + "</span></td>");
										stringBuilder.Append("</tr>");
									}
								}
								if (dataTable.Rows.Count % 2 != 0)
								{
									stringBuilder.Append("<td></td><td class='tdScore'></td></tr>");
								}
								if (text6 != "")
								{
									text6 += '分';
								}
								stringBuilder.Append("<tr><td class='tdCount'>总分</td><td class='tdScore' colspan='3'>" + text6 + "</td></tr>");
							}
						}
						else
						{
							stringBuilder.Append("<tr><td colspan='4'>当前月没有数据,请添加值周</td></tr>");
						}
					}
					else
					{
						stringBuilder.Append("<tr><td colspan='4'>当前月没有数据,请添加值周月</td></tr>");
					}
					stringBuilder.Append("</table>");
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "班级id有误";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "年级id有误";
			}
			context.Response.Write(stringBuilder);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000E0D0 File Offset: 0x0000C2D0
		private void getDuty(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["gradeId"];
			int columnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				Guid gradeId;
				if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out gradeId))
				{
					DataTable dataTable = this.bllDuty.GetdutysWeek(columnId, gradeId, "").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "该年级没有值周！";
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		private void GetScordsWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.Form["gradeId"];
			string input2 = context.Request.Form["dutyId"];
			DataTable dataTable = new DataTable();
			StringBuilder stringBuilder = new StringBuilder();
			Guid id;
			if (Guid.TryParse(input2, out id))
			{
				ECB.API.Model.nxwrz_dutys model = new ECB.API.BLL.nxwrz_dutys().GetModel(id);
				Guid id2;
				if (Guid.TryParse(input, out id2))
				{
					ECB.API.Model.JC_GradeInfos model2 = new ECB.API.BLL.JC_GradeInfos().GetModel(id2);
					if (model2 != null && model != null)
					{
						dataTable = new ECB.API.BLL.nxwrz_records().GetStatMonth(model2.SchoolColumnId.Value, model2.ID, Convert.ToDateTime(model.StartTime), Convert.ToDateTime(model.EndTime), 0).Tables[0];
					}
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
						actionResult.obj = "当前值周没有打分数据";
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000E370 File Offset: 0x0000C570
		private void getDutyMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int columnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnId))
			{
				DataTable dataTable = this.bllDuty.GetdutysMonth(columnId, "").Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "该年级没有值周月！";
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000E454 File Offset: 0x0000C654
		private void GetScordsMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string input = context.Request.Form["gradeId"];
			string input2 = context.Request.Form["dutyMonthId"];
			DataTable dataTable = new DataTable();
			StringBuilder stringBuilder = new StringBuilder();
			Guid id;
			if (Guid.TryParse(input2, out id))
			{
				ECB.API.Model.nxwrz_months model = new ECB.API.BLL.nxwrz_months().GetModel(id);
				Guid id2;
				if (Guid.TryParse(input, out id2))
				{
					ECB.API.Model.JC_GradeInfos model2 = new ECB.API.BLL.JC_GradeInfos().GetModel(id2);
					if (model2 != null && model != null)
					{
						dataTable = new ECB.API.BLL.nxwrz_records().GetStatMonth(model2.SchoolColumnId.Value, model2.ID, Convert.ToDateTime(model.StartTime), Convert.ToDateTime(model.EndTime), 0).Tables[0];
					}
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
						actionResult.obj = "当前值周没有打分数据";
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000E5D0 File Offset: 0x0000C7D0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000029 RID: 41
		private ECB.API.BLL.nxwrz_dutys bllDuty = new ECB.API.BLL.nxwrz_dutys();

		// Token: 0x0400002A RID: 42
		private ECB.API.BLL.nxwrz_months bllMonth = new ECB.API.BLL.nxwrz_months();

		// Token: 0x0400002B RID: 43
		private ECB.API.BLL.nxwrz_records bll_records = new ECB.API.BLL.nxwrz_records();

		// Token: 0x0400002C RID: 44
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x0400002D RID: 45
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x0200000A RID: 10
		private class CollapseEntity
		{
			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000085 RID: 133 RVA: 0x0000E624 File Offset: 0x0000C824
			// (set) Token: 0x06000086 RID: 134 RVA: 0x0000E63B File Offset: 0x0000C83B
			public string name { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000087 RID: 135 RVA: 0x0000E644 File Offset: 0x0000C844
			// (set) Token: 0x06000088 RID: 136 RVA: 0x0000E65B File Offset: 0x0000C85B
			public string id { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000089 RID: 137 RVA: 0x0000E664 File Offset: 0x0000C864
			// (set) Token: 0x0600008A RID: 138 RVA: 0x0000E67B File Offset: 0x0000C87B
			public string parentId { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600008B RID: 139 RVA: 0x0000E684 File Offset: 0x0000C884
			// (set) Token: 0x0600008C RID: 140 RVA: 0x0000E69B File Offset: 0x0000C89B
			public string path { get; set; }

			// Token: 0x0400002E RID: 46
			public List<class_pingbi.CollapseEntity> childs = new List<class_pingbi.CollapseEntity>();
		}
	}
}
