using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000087 RID: 135
	public class XWRZ
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x0007C9A4 File Offset: 0x0007ABA4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "GetTotalTable":
				this.GetTotalTable(context);
				break;
			case "GetTodayData":
				this.GetTodayData(context);
				break;
			case "GetScoreByClassId":
				this.GetScoreByClassId(context);
				break;
			case "SaveScoreByClassId":
				this.SaveScoreByClassId(context);
				break;
			case "GetRedFlag":
				this.GetRedFlag(context);
				break;
			case "GetClassByUserId":
				this.GetClassByUserId(context);
				break;
			case "GetRedFlag_Grade":
				this.GetRedFlag_Grade(context);
				break;
			case "GetGradeInfo":
				this.GetGradeInfo(context);
				break;
			case "GetGradeClassPingbi":
				this.GetGradeClassPingbi(context);
				break;
			case "GetSchoolClassPingbi":
				this.GetSchoolClassPingbi(context);
				break;
			case "GetGradeRedFlagHighcharts":
				this.GetGradeRedFlagHighcharts(context);
				break;
			case "GetClassScords":
				this.GetClassScords(context);
				break;
			case "GetPadScoreByClassId":
				this.GetPadScoreByClassId(context);
				break;
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0007CB60 File Offset: 0x0007AD60
		private void GetPadScoreByClassId(HttpContext context)
		{
			DateTime dateTime = DateTime.Now.Date;
			if (!string.IsNullOrEmpty(context.Request.QueryString["date"]))
			{
				dateTime = DateTime.Parse(context.Request.QueryString["date"]);
			}
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			DataTable dataTable = new DataTable();
			string text = context.Request.QueryString["RoleLevel"];
			ECB.API.Model.nxwrz_items nxwrz_items = new ECB.API.Model.nxwrz_items();
			Guid guid;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["classid"], out guid) && Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(guid);
				if (model != null)
				{
					this.model_GradeInfos = this.bll_GradeInfos.GetModel(model.GradeId);
					if (this.model_GradeInfos != null)
					{
						if (text.Contains(4.ToString()))
						{
							dataTable = this.bllDuty_user.GetDutyGrade(int.Parse(this.model_GradeInfos.SchoolColumnId.ToString()), this.model_GradeInfos.SchoolYear).Tables[0];
						}
						else
						{
							dataTable = this.bllDuty_user.GetDutyGrade(userId, dateTime).Tables[0];
						}
						if (dataTable.Select("GradeId='" + this.model_GradeInfos.ID + "'").Length > 0)
						{
							DataTable dataTable2 = this.bllNxwrzItems.GetList(0, string.Concat(new object[]
							{
								"(GradeCode='",
								this.model_GradeInfos.GradeCode,
								"' or GradeCode='') and Category=0 and ColumnId=",
								this.model_GradeInfos.SchoolColumnId
							}), "OrderId").Tables[0];
							ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(this.model_GradeInfos.ID, dateTime);
							DataTable classTable = this.bllRecord.GetClassTable(this.model_GradeInfos.ID);
							DataRow[] array = classTable.Select("ClassId='" + guid + "'");
							DataTable dataTable3 = this.bllRecord.GetList(string.Format("ClassId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) AND ItemScore<>-1 ", guid, dateTime.ToString("yyyy-MM-dd"))).Tables[0];
							if (array.Length > 0)
							{
								string[] array2 = new string[]
								{
									"星期日",
									"星期一",
									"星期二",
									"星期三",
									"星期四",
									"星期五",
									"星期六"
								};
								string arg = array2[Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))].ToString();
								stringBuilder2.AppendFormat("<li><span class='name'>日期：</span><span class='text'>{0}  ({1})</span></li>", DateTime.Now.ToString("M月dd日"), arg);
								stringBuilder2.AppendFormat("<li><span class='name'>班级：</span><span class='text'>{0}</span></li>", model.ClassName);
								stringBuilder2.AppendFormat("<li><span class='name'>总人数：</span><span class='text'>{0}人</span></li>", array[0]["TotalCount"]);
							}
							foreach (object obj in dataTable2.Rows)
							{
								DataRow row = (DataRow)obj;
								nxwrz_items = this.bllNxwrzItems.DataRowToModel(row);
								int num = -999;
								int num2 = 999;
								if (!string.IsNullOrEmpty(nxwrz_items.MinValue.ToString()))
								{
									num = int.Parse(nxwrz_items.MinValue.ToString());
								}
								if (!string.IsNullOrEmpty(nxwrz_items.MaxValue.ToString()))
								{
									num2 = int.Parse(nxwrz_items.MaxValue.ToString());
								}
								DataRow[] array3 = dataTable3.Select("ItemId='" + nxwrz_items.Id + "'");
								string arg2;
								if (array3.Length > 0)
								{
									arg2 = string.Format("<div class='score'><span class='down'></span><input itemid='{1}' type='tel' min='{2}' max='{3}' value='{0}' /><span class='up'></span></span></div>", new object[]
									{
										array3[0]["ItemScore"].ToString(),
										nxwrz_items.Id,
										num,
										num2
									});
								}
								else
								{
									string text2;
									if (nxwrz_items.Description == "到校考勤")
									{
										int num3 = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", guid, dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
										int num4 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", guid, dateTime, dateTime.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
										text2 = (-(num3 + num4 * 2)).ToString();
									}
									else
									{
										text2 = nxwrz_items.DefaultValue.ToString();
									}
									arg2 = string.Format("<div class='score'><span class='down'></span><input itemid='{1}' min='{2}' max='{3}'  type='tel' value='{0}' /><span class='up'></span></div>", new object[]
									{
										text2,
										nxwrz_items.Id,
										num,
										num2
									});
								}
								stringBuilder.AppendFormat("<li class='mui-col-sm-6 mui-col-xs-12'><span class='name'>{0}：</span>{1}<span class='file' itemid='{2}' ><i class='icon iconfont icon-fujian'></i></span></li>", nxwrz_items.Description, arg2, nxwrz_items.Id);
							}
						}
						else
						{
							stringBuilder.Append("您无需值日打分");
						}
					}
				}
			}
			dictionary.Add("score", stringBuilder.ToString());
			dictionary.Add("info", stringBuilder2.ToString());
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0007D254 File Offset: 0x0007B454
		private void GetTotalTable(HttpContext context)
		{
			string text = context.Request.QueryString["id"];
			string s = context.Request.QueryString["start"];
			DateTime dtTime = Convert.ToDateTime(string.Format("{0:yyyy-MM-dd}", DateTime.Parse(s).AddDays(-1.0)));
			DateTime item = dtTime.AddDays((double)(1 - Convert.ToInt32(dtTime.DayOfWeek.ToString("d"))));
			List<DateTime> list = new List<DateTime>
			{
				item,
				item.AddDays(1.0),
				item.AddDays(2.0),
				item.AddDays(3.0),
				item.AddDays(4.0),
				item.AddDays(5.0),
				item.AddDays(6.0)
			};
			StringBuilder stringBuilder = new StringBuilder();
			ActionResult actionResult = new ActionResult();
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(id);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.nxwrz_dutys model = this.bllDuty.GetModel(this.model_ClassInfos.GradeId, dtTime);
					ECB.API.Model.JC_GradeInfos model2 = new ECB.API.BLL.JC_GradeInfos().GetModel(this.model_ClassInfos.GradeId);
					if (model != null && model2 != null)
					{
						DataTable dataTable = this.bllNxwrzItems.GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model2.GradeCode,
							"' or GradeCode='') and Category=0 and ColumnId=",
							model2.SchoolColumnId
						}), "OrderId").Tables[0];
						DataTable dataTable2 = this.bllRecord.GetList(string.Format("ColumnId='{0}' and ClassId='{1}'  and ItemScore<>-1", this.model_ClassInfos.SchoolId, this.model_ClassInfos.ID)).Tables[0];
						stringBuilder.Append(string.Concat(new string[]
						{
							"<table border='0' cellpadding='0' cellspacing='0'><thead><tr><th>",
							this.model_ClassInfos.ClassName,
							"<br/>打分情况</th><th>星期一<br/>",
							item.ToString("M月dd日"),
							"</th><th>星期二<br/>",
							item.AddDays(1.0).ToString("M月dd日"),
							"</th><th>星期三<br/>",
							item.AddDays(2.0).ToString("M月dd日"),
							"</th><th>星期四<br/>",
							item.AddDays(3.0).ToString("M月dd日"),
							"</th><th>星期五<br/>",
							item.AddDays(4.0).ToString("M月dd日"),
							"</th><th>星期六<br/>",
							item.AddDays(5.0).ToString("M月dd日"),
							"</th><th>星期日<br/>",
							item.AddDays(6.0).ToString("M月dd日"),
							"</th></thead></tr>"
						}));
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append("<tr>");
							stringBuilder.AppendFormat("<td class='title'>{0}</td>", dataRow["Description"].ToString());
							foreach (DateTime dateTime in list)
							{
								string arg = "";
								DataRow[] array = dataTable2.Select(string.Concat(new object[]
								{
									"ClassId='",
									this.model_ClassInfos.ID,
									"' and ItemId='",
									dataRow["Id"],
									"' and CreateTime='",
									string.Format("{0:yyyy/MM/dd}", dateTime),
									"'"
								}));
								decimal d = 0m;
								if (array.Length > 0 && decimal.TryParse(array[0]["ItemScore"].ToString(), out d))
								{
									arg = array[0]["ItemScore"].ToString();
								}
								if (dataRow["Description"].ToString().Contains("晨跑") && dataRow["Description"].ToString().Contains("缺席") && d > 5m)
								{
									stringBuilder.AppendFormat("<td class='import'><span>{0}</span></td>", arg);
								}
								else
								{
									stringBuilder.AppendFormat("<td><span>{0}</span></td>", arg);
								}
							}
							stringBuilder.Append("</tr>");
						}
						stringBuilder.Append("</table>");
					}
				}
				if (stringBuilder.Length > 0)
				{
					actionResult.data = stringBuilder.ToString();
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0007D8B0 File Offset: 0x0007BAB0
		private void GetScoreByClassId(HttpContext context)
		{
			DateTime date = DateTime.Now.Date;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			int num = 0;
			ECB.API.Model.nxwrz_items nxwrz_items = new ECB.API.Model.nxwrz_items();
			Guid guid;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["classid"], out guid) && Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(guid);
				if (model != null)
				{
					this.model_GradeInfos = this.bll_GradeInfos.GetModel(model.GradeId);
					if (this.model_GradeInfos != null)
					{
						string roleLevel = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(userId);
						DataTable dataTable = this.bllDuty_user.GetDutyGrade(userId, date).Tables[0];
						if (dataTable.Select("GradeId='" + this.model_GradeInfos.ID + "'").Length > 0 || roleLevel.Contains(4.ToString()))
						{
							DataTable dataTable2 = this.bllNxwrzItems.GetList(0, string.Concat(new object[]
							{
								"(GradeCode='",
								this.model_GradeInfos.GradeCode,
								"' or GradeCode='') and Category=0 and ColumnId=",
								this.model_GradeInfos.SchoolColumnId
							}), "OrderId").Tables[0];
							ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(this.model_GradeInfos.ID, date);
							DataTable classTable = this.bllRecord.GetClassTable(this.model_GradeInfos.ID);
							DataRow[] array = classTable.Select("ClassId='" + guid + "'");
							DataTable dataTable3 = this.bllRecord.GetList(string.Format("ClassId='{0}' and convert(nvarchar(10),CreateTime,120)=convert(nvarchar(10),'{1}',120) AND ItemScore<>-1 ", guid, date.ToString("yyyy-MM-dd"))).Tables[0];
							if (array.Length > 0)
							{
								string[] array2 = new string[]
								{
									"星期日",
									"星期一",
									"星期二",
									"星期三",
									"星期四",
									"星期五",
									"星期六"
								};
								string arg = array2[Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))].ToString();
								stringBuilder2.AppendFormat("<li><span class='name'>日期：</span><span class='text'>{0}  ({1})</span></li>", DateTime.Now.ToString("M月dd日"), arg);
								stringBuilder2.AppendFormat("<li><span class='name'>班级：</span><span class='text'>{0}</span></li>", model.ClassName);
								stringBuilder2.AppendFormat("<li><span class='name'>总人数：</span><span class='text'>{0}人</span></li>", array[0]["TotalCount"]);
								int.TryParse(array[0]["AttendanceCount"].ToString(), out num);
							}
							foreach (object obj in dataTable2.Rows)
							{
								DataRow row = (DataRow)obj;
								int num2 = 0;
								int num3 = 0;
								nxwrz_items = this.bllNxwrzItems.DataRowToModel(row);
								if (nxwrz_items.Description == "到校考勤")
								{
									num2 = int.Parse(GetRecordByPageOrder.GetListByVW("api_kq_inout", 1, "count(1)", string.Format("ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}' AND AttendanceType=1 AND AttendanceStatus=1", guid, date, date.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
									num3 = int.Parse(GetRecordByPageOrder.GetListByVW("JC_StudentInfos", 1, "count(1)", string.Format("ClassId='{0}' and ID not in(select userid from api_kq_inout where ClassId='{0}' AND ReadDateTime>'{1}' AND ReadDateTime<'{2}')", guid, date, date.AddDays(1.0)), "", null).Tables[0].Rows[0][0].ToString());
									stringBuilder2.AppendFormat("<li><span class='name'>迟到人数：</span><span class='text'>{0}人</span></li>", num2);
									stringBuilder2.AppendFormat("<li><span class='name'>未到人数：</span><span class='text'>{0}人</span></li>", num3);
								}
								DataRow[] array3 = dataTable3.Select("ItemId='" + nxwrz_items.Id + "'");
								string arg2;
								if (array3.Length > 0)
								{
									arg2 = string.Format("<div class='score'><span class='down'></span><input itemid='{1}' type='tel'  min='{2}' max='{3}'  value='{0}' /><span class='up'></span></span>", new object[]
									{
										array3[0]["ItemScore"].ToString(),
										nxwrz_items.Id,
										nxwrz_items.MinValue,
										nxwrz_items.MaxValue
									});
								}
								else
								{
									string text;
									if (nxwrz_items.Description == "到校考勤")
									{
										text = (-(num2 + num3 * 2)).ToString();
									}
									else
									{
										text = nxwrz_items.DefaultValue.ToString();
									}
									arg2 = string.Format("<div class='score'><span class='down'></span><input itemid='{1}'  type='tel'  min='{2}' max='{3}'  value='{0}' /><span class='up'></span></div>", new object[]
									{
										text,
										nxwrz_items.Id,
										nxwrz_items.MinValue,
										nxwrz_items.MaxValue
									});
								}
								stringBuilder.AppendFormat("<li><span class='name'>{0}：</span>{1}</li>", nxwrz_items.Description, arg2);
							}
						}
						else
						{
							stringBuilder.Append("您无需值日打分");
						}
					}
				}
			}
			dictionary.Add("score", stringBuilder.ToString());
			dictionary.Add("info", stringBuilder2.ToString());
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0007DF04 File Offset: 0x0007C104
		private void SaveScoreByClassId(HttpContext context)
		{
			DateTime dateTime = DateTime.Now.Date;
			if (!string.IsNullOrEmpty(context.Request.QueryString["date"]))
			{
				dateTime = DateTime.Parse(context.Request.QueryString["date"]);
			}
			int num = 0;
			ECB.API.Model.nxwrz_items nxwrz_items = new ECB.API.Model.nxwrz_items();
			string text = context.Request.QueryString["Values"];
			string s = "";
			Guid id;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["classid"], out id) && Guid.TryParse(context.Request.QueryString["userid"], out userId) && !string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_ClassInfos.GetModel(id);
				ECB.API.Model.nxwrz_dutys model2 = this.bllDuty.GetModel(model.GradeId, dateTime);
				foreach (string text2 in text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					string[] array2 = text2.Split(new char[]
					{
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					Guid id2;
					if (array2.Length == 2 && Guid.TryParse(array2[0], out id2))
					{
						string roleLevel = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(userId);
						nxwrz_items = this.bllNxwrzItems.GetModel(id2);
						if (model2 != null && nxwrz_items != null && this.bllRecord.Score(model2, nxwrz_items, model.GradeId, model.ID, array2[1], dateTime, userId, roleLevel.Contains(4.ToString())))
						{
							num++;
						}
					}
				}
				if (num > 0)
				{
					s = "保存成功";
				}
			}
			else
			{
				s = "参数错误";
			}
			context.Response.Write(s);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0007E114 File Offset: 0x0007C314
		private void GetTodayData(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				string strWhere = string.Format("ClassId='{0}' and CreateTime='{1}'", guid, DateTime.Now.ToString("yyyy-MM-dd"));
				DataTable dataTable = GetRecordByPageOrder.GetListByVW("nxwrz_records a LEFT JOIN nxwrz_items b ON a.ItemId=b.Id", 10, "a.ItemValue,a.ItemScore,b.ItemType,b.[Description]", strWhere, "b.OrderId", null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = dataTable;
					actionResult.obj = "今日";
				}
				else
				{
					DataTable dataTable2 = this.bllRecord.GetList(1, string.Format("ClassId='{0}'", guid), "CreateTime desc").Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						DateTime dateTime = DateTime.Parse(dataTable2.Rows[0]["CreateTime"].ToString());
						strWhere = string.Format("ClassId='{0}' and CreateTime='{1}'", guid, dateTime.ToString("yyyy-MM-dd"));
						DataTable data = GetRecordByPageOrder.GetListByVW("nxwrz_records a LEFT JOIN nxwrz_items b ON a.ItemId=b.Id", 10, "a.ItemValue,a.ItemScore,b.ItemType,b.[Description]", strWhere, "b.OrderId", null).Tables[0];
						actionResult.code = true;
						actionResult.data = data;
						if (dateTime.Date == DateTime.Now.AddDays(-1.0).Date)
						{
							actionResult.obj = "昨日";
						}
						else
						{
							actionResult.obj = dateTime.ToString("M月d日");
						}
					}
					else
					{
						this.model_ClassInfos = this.bll_ClassInfos.GetModel(guid);
						if (this.model_ClassInfos != null)
						{
							ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(this.model_ClassInfos.GradeId);
							DataTable data2 = this.bllNxwrzItems.GetList(0, string.Concat(new object[]
							{
								"(GradeCode='",
								model.GradeCode,
								"' or GradeCode='') and Category=0 and ColumnId=",
								model.SchoolColumnId
							}), "OrderId").Tables[0];
							actionResult.data = data2;
							actionResult.code = true;
						}
					}
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "参数错误";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0007E3CC File Offset: 0x0007C5CC
		public void GetClassByUserId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid userId;
			if (Guid.TryParse(context.Request.QueryString["userid"], out userId))
			{
				string roleLevel = new ECB.API.BLL.aspnet_Roles().GetRoleLevel(userId);
				DataTable dataTable = new DataTable();
				if (roleLevel.Contains(4.ToString()))
				{
					ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(userId);
					if (model != null)
					{
						dataTable = this.bllDuty_user.GetAllDutyClass(model.ColumnID, DateTime.Now).Tables[0];
					}
				}
				else
				{
					ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(userId);
					if (model != null)
					{
						dataTable = this.bllDuty_user.GetDutyClass(userId, DateTime.Now, model.ColumnID.ToString()).Tables[0];
					}
				}
				actionResult.data = dataTable;
				actionResult.code = (dataTable.Rows.Count > 0);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0007E4F8 File Offset: 0x0007C6F8
		private void GetRedFlag(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(guid);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(this.model_ClassInfos.GradeId);
					if (model != null)
					{
						DateTime dateTime = DateTime.Now.AddDays((double)(-(double)Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))));
						DataTable dataTable = this.bllRecord.GetList(1, string.Format("GradeId='{0}' AND CreateTime<'{1}' AND ItemScore>0 ", model.ID, dateTime), "CreateTime desc").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = new ECB.API.BLL.ecb_GradeRedFlagConfig().GetList("GradeId='" + model.ID + "'").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								int top = 0;
								if (int.TryParse(dataTable2.Rows[0]["FlagCount"].ToString(), out top))
								{
									DataTable dataTable3 = this.bllRecord.GetStatWeek(model.SchoolColumnId.Value, model.GradeCode, new Guid(dataTable.Rows[0]["DutyId"].ToString()), "", top).Tables[0];
									actionResult.code = (dataTable3.Select("ID='" + guid + "'").Length > 0);
								}
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0007E720 File Offset: 0x0007C920
		private void GetRedFlag_Grade(HttpContext context)
		{
			int num = 0;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnid"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				DateTime dateTime = DateTime.Now.AddDays((double)(-(double)Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))));
				DataSet gradeInfo = new ECB.API.BLL.ecb_FunctionSubject().getGradeInfo("", num);
				if (gradeInfo != null && gradeInfo.Tables.Count > 0 && gradeInfo.Tables[0].Rows.Count > 0)
				{
					List<XWRZ.CollapseEntity> list = new List<XWRZ.CollapseEntity>();
					foreach (object obj in gradeInfo.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						XWRZ.CollapseEntity collapseEntity = new XWRZ.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["GradeName"].ToString(),
							parentId = "0"
						};
						DataTable dataTable = this.bllRecord.GetList(1, string.Format("GradeId='{0}' AND CreateTime<'{1}' AND ItemScore>0 ", dataRow["ID"].ToString(), dateTime), "CreateTime desc").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = new ECB.API.BLL.ecb_GradeRedFlagConfig().GetList(1, "GradeId='" + dataRow["ID"].ToString() + "'", "ID").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								if ((int)dataTable2.Rows[0]["FlagCount"] > 0)
								{
									DataSet statWeek = this.bllRecord.GetStatWeek(num, dataRow["GradeCode"].ToString(), new Guid(dataTable.Rows[0]["DutyId"].ToString()), "", (int)dataTable2.Rows[0]["FlagCount"]);
									if (statWeek != null && statWeek.Tables.Count > 0 && statWeek.Tables[0].Rows.Count > 0)
									{
										foreach (object obj2 in statWeek.Tables[0].Rows)
										{
											DataRow dataRow2 = (DataRow)obj2;
											XWRZ.CollapseEntity item = new XWRZ.CollapseEntity
											{
												id = dataRow2["Id"].ToString(),
												name = dataRow2["班级"].ToString(),
												parentId = collapseEntity.id
											};
											collapseEntity.childs.Add(item);
										}
									}
									list.Add(collapseEntity);
								}
							}
						}
					}
					actionResult.code = true;
					actionResult.obj = list;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0007EB3C File Offset: 0x0007CD3C
		public void GetGradeInfo(HttpContext context)
		{
			string text = context.Request.QueryString["columnId"];
			int schoolColumnId = -1;
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				DataTable dataTable = this.bllRecord.getGradeInfo("", schoolColumnId).Tables[0];
				actionResult.data = dataTable;
				actionResult.code = (dataTable.Rows.Count > 0);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0007EBDC File Offset: 0x0007CDDC
		private void GetGradeClassPingbi(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["gradeId"];
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = new DataTable();
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.SchoolColumnId));
					if (curTerm != null)
					{
						actionResult.code = true;
						stringBuilder.Append("{\"xdata\":[");
						switch (num)
						{
						case 0:
							dataTable = this.bllInterface.GetList(" SUM(ItemScore) 总分,b.ClassName 班级", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", string.Concat(new object[]
							{
								"  a.GradeId='",
								model.ID,
								"' AND CreateTime<='",
								DateTime.Now.ToString("yyyy-MM-dd 23:59:59"),
								"' AND  CreateTime>='",
								DateTime.Now.ToString("yyyy-MM-dd 00:00:00"),
								"'  and ClassTypeCode<>4 GROUP BY ClassId,b.ClassName"
							}), "总分 desc").Tables[0];
							if (dataTable.Rows.Count <= 0)
							{
								DataTable dataTable2 = this.bllRecord.GetList(1, string.Format("GradeId='{0}'", model.ID), "CreateTime desc").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									dataTable = this.bllInterface.GetList(" SUM(ItemScore) 总分,b.ClassName 班级", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", string.Concat(new object[]
									{
										" a.GradeId='",
										model.ID,
										"' and CreateTime<='",
										Convert.ToDateTime(dataTable2.Rows[0]["CreateTime"]).ToString("yyyy-MM-dd 23:59:59"),
										"' AND  CreateTime>='",
										Convert.ToDateTime(dataTable2.Rows[0]["CreateTime"]).ToString("yyyy-MM-dd 00:00:00"),
										"'  and ClassTypeCode<>4 GROUP BY ClassId,b.ClassName"
									}), "总分 desc").Tables[0];
								}
							}
							break;
						case 1:
						{
							int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
							num2 = ((num2 == 0) ? 6 : (num2 - 1));
							int num3 = -1 * num2;
							string value = DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00");
							int num4 = Convert.ToInt32(DateTime.Now.DayOfWeek);
							num4 = ((num4 == 0) ? 7 : num4);
							num3 = 7 - num4;
							string value2 = DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59");
							dataTable = this.bllRecord.GetStatMonth(model.SchoolColumnId.Value, model.ID, Convert.ToDateTime(value), Convert.ToDateTime(value2), 0).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								dataTable.Columns["平均分"].ColumnName = "总分";
							}
							break;
						}
						case 2:
						{
							DateTime date = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date;
							DateTime endTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date.AddMonths(1).AddSeconds(-1.0);
							dataTable = this.bllRecord.GetStatMonth(model.SchoolColumnId.Value, model.ID, date, endTime, 0).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								dataTable.Columns["平均分"].ColumnName = "总分";
							}
							break;
						}
						}
						decimal d = -1m;
						int num5 = 0;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num5++;
							if (num5 >= 10 && d != Convert.ToDecimal(dataRow["总分"]))
							{
								break;
							}
							stringBuilder.Append(string.Concat(new object[]
							{
								"[\"",
								dataRow["班级"],
								"\",",
								dataRow["总分"],
								"],"
							}));
							d = Convert.ToDecimal(dataRow["总分"]);
						}
						if (dataTable.Rows.Count > 0)
						{
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
						stringBuilder.Append("]}");
						actionResult.data = JsonConvert.SerializeObject(stringBuilder.ToString());
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0007F208 File Offset: 0x0007D408
		private void GetSchoolClassPingbi(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					string text2 = "{\"name\":\"第一名\", \"data\": [";
					string text3 = "{\"name\":\"第二名\", \"data\": [";
					string text4 = "{\"name\":\"第三名\", \"data\": [";
					string text5 = "";
					int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num2 = ((num2 == 0) ? 6 : (num2 - 1));
					int num3 = -1 * num2;
					string text6 = DateTime.Now.AddDays(-7.0).AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00");
					int num4 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num4 = ((num4 == 0) ? 7 : num4);
					num3 = 7 - num4;
					string text7 = DateTime.Now.AddDays(-7.0).AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59");
					DataTable dataTable = this.bllInterface.GetList("*", string.Concat(new object[]
					{
						"(SELECT  row_number() over(partition by a.GradeId order by C.OrderId,SUM(ItemScore) DESC) AS Row,a.GradeId, c.GradeName, C.OrderId,a.ClassId, b.ClassName,SUM(ItemScore) _SUM FROM nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.JC_GradeInfos c ON a.GradeId=c.ID WHERE  ColumnId='",
						num,
						"'  AND TermID='",
						curTerm.ID,
						"' AND CreateTime<='",
						text7,
						"' AND  CreateTime>='",
						text6,
						"' GROUP BY a.GradeId, c.GradeName, a.ClassId, b.ClassName, C.OrderId, B.OrderId) tt"
					}), "  Row<4", "tt.OrderId,GradeId,[_SUM] DESC").Tables[0];
					string text8 = "";
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (text8 == "" || dataRow["GradeId"].ToString() != text8)
						{
							int count = this.bllInterface.GetList(" COUNT(1)", " nxwrz_records ", string.Concat(new string[]
							{
								"  GradeId='",
								dataRow["GradeId"].ToString(),
								"' AND CreateTime<='",
								text7,
								"' AND  CreateTime>='",
								text6,
								"' GROUP BY CreateTime"
							}), "").Tables[0].Rows.Count;
							decimal num5;
							if (count == 0)
							{
								num5 = 0m;
							}
							else
							{
								num5 = Convert.ToDecimal(dataRow["_SUM"].ToString()) / count;
							}
							object obj2 = text2;
							text2 = string.Concat(new object[]
							{
								obj2,
								"{\"name\": \"",
								dataRow["ClassName"].ToString(),
								"\", \"y\":",
								num5,
								",\"color\": \"#FA868E\"},"
							});
							if (dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='2'").Length > 0)
							{
								decimal num6;
								if (count == 0)
								{
									num6 = 0m;
								}
								else
								{
									num6 = Convert.ToDecimal(dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='2'")[0]["_SUM"].ToString()) / count;
								}
								obj2 = text3;
								text3 = string.Concat(new object[]
								{
									obj2,
									"{\"name\":\"",
									dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='2'")[0]["ClassName"].ToString(),
									"\", \"y\":",
									num6,
									",\"color\": \"#9486FF\"},"
								});
							}
							else
							{
								text3 += "{\"name\": \"\", \"y\":null,\"color\": \"#9486FF\"},";
							}
							if (dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='3'").Length > 0)
							{
								decimal num7;
								if (count == 0)
								{
									num7 = 0m;
								}
								else
								{
									num7 = Convert.ToDecimal(dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='3'")[0]["_SUM"].ToString()) / count;
								}
								obj2 = text4;
								text4 = string.Concat(new object[]
								{
									obj2,
									"{\"name\": \"",
									dataTable.Select("GradeId='" + dataRow["GradeId"].ToString() + "' and Row='3'")[0]["ClassName"].ToString(),
									"\", \"y\":",
									num7,
									",\"color\": \"#2393E3\"},"
								});
							}
							else
							{
								text4 += "{\"name\": \"\", \"y\":null,\"color\": \"#2393E3\"},";
							}
							text5 = text5 + "\"" + dataRow["GradeName"].ToString() + "\",";
						}
						text8 = dataRow["GradeId"].ToString();
					}
					text2 = text2.Substring(0, text2.Length - 1);
					text3 = text3.Substring(0, text3.Length - 1);
					text4 = text4.Substring(0, text4.Length - 1);
					if (text5.Length > 0)
					{
						text5 = text5.Substring(0, text5.Length - 1);
					}
					text2 += "]},";
					text3 += "]},";
					text4 += "]}";
					stringBuilder.Append(string.Concat(new string[]
					{
						"{\"xdata\":[",
						text5,
						"],\"ydata\":[",
						text2,
						text3,
						text4,
						"]}"
					}));
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0007F948 File Offset: 0x0007DB48
		private void GetGradeRedFlagHighcharts(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["gradeId"];
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = new DataTable();
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.SchoolColumnId));
					if (curTerm != null)
					{
						actionResult.code = true;
						stringBuilder.Append("{\"xdata\":[");
						dataTable = this.bllInterface.GetList("COUNT(1) _count,ClassId,ClassName ", "dbo.ecb_RedFlag a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID", string.Concat(new object[]
						{
							"TermId='",
							curTerm.ID,
							"' AND  GradeId='",
							model.ID,
							"'  GROUP BY ClassId,b.ClassName"
						}), "_count desc").Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							stringBuilder.Append(string.Concat(new object[]
							{
								"[\"",
								dataRow["ClassName"],
								"\",",
								dataRow["_count"],
								"],"
							}));
						}
						if (dataTable.Rows.Count > 0)
						{
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
						stringBuilder.Append("]}");
						actionResult.data = JsonConvert.SerializeObject(stringBuilder.ToString());
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0007FBB4 File Offset: 0x0007DDB4
		private void GetClassScords(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			Guid empty = Guid.Empty;
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["gradeId"];
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = new DataTable();
					DataTable dataTable2 = new DataTable();
					int num2 = 1;
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.SchoolColumnId));
					if (curTerm != null)
					{
						switch (num)
						{
						case 0:
							dataTable = this.bllInterface.GetList(" b.ClassName 班级 ,SUM(ItemScore) 总分", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID ", string.Concat(new object[]
							{
								"  a.GradeId='",
								model.ID,
								"' AND CreateTime<='",
								DateTime.Now.ToString("yyyy-MM-dd 23:59:59"),
								"' AND  CreateTime>='",
								DateTime.Now.ToString("yyyy-MM-dd 00:00:00"),
								"' GROUP BY ClassId,b.ClassName"
							}), "总分 desc").Tables[0];
							dataTable2 = this.bllInterface.GetList(" ClassId, b.ClassName 班级 ,Description,SUM(ItemScore) 平均分", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.nxwrz_items c ON a.ItemId=c.Id", string.Concat(new object[]
							{
								"  a.GradeId='",
								model.ID,
								"' AND CreateTime<='",
								DateTime.Now.ToString("yyyy-MM-dd 23:59:59"),
								"' AND  CreateTime>='",
								DateTime.Now.ToString("yyyy-MM-dd 00:00:00"),
								"' GROUP BY ClassId,b.ClassName,Description,c.OrderId,CreateTime "
							}), "c.OrderId,Description").Tables[0];
							break;
						case 1:
						{
							int num3 = Convert.ToInt32(DateTime.Now.DayOfWeek);
							num3 = ((num3 == 0) ? 6 : (num3 - 1));
							int num4 = -1 * num3;
							string text2 = DateTime.Now.AddDays((double)num4).ToString("yyyy-MM-dd 00:00:00");
							int num5 = Convert.ToInt32(DateTime.Now.DayOfWeek);
							num5 = ((num5 == 0) ? 7 : num5);
							num4 = 7 - num5;
							string text3 = DateTime.Now.AddDays((double)num4).ToString("yyyy-MM-dd 23:59:59");
							dataTable = this.bllRecord.GetStatMonth(model.SchoolColumnId.Value, model.ID, Convert.ToDateTime(text2), Convert.ToDateTime(text3), 0).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								dataTable.Columns["平均分"].ColumnName = "总分";
							}
							dataTable2 = this.bllInterface.GetList(" ClassId, b.ClassName 班级 ,Description,SUM(ItemScore) 平均分", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.nxwrz_items c ON a.ItemId=c.Id", string.Concat(new object[]
							{
								"  a.GradeId='",
								model.ID,
								"' AND CreateTime<='",
								text3,
								"' AND  CreateTime>='",
								text2,
								"' GROUP BY ClassId,b.ClassName,Description,c.OrderId,CreateTime "
							}), "c.OrderId,Description").Tables[0];
							num2 = this.bllInterface.GetList(" COUNT(1)", " nxwrz_records ", string.Concat(new object[]
							{
								"  GradeId='",
								model.ID,
								"' AND CreateTime<='",
								text3,
								"' AND  CreateTime>='",
								text2,
								"' GROUP BY CreateTime"
							}), "").Tables[0].Rows.Count;
							break;
						}
						case 2:
						{
							DateTime date = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date;
							DateTime dateTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date.AddMonths(1).AddSeconds(-1.0);
							dataTable = this.bllRecord.GetStatMonth(model.SchoolColumnId.Value, model.ID, date, dateTime, 0).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								dataTable.Columns["平均分"].ColumnName = "总分";
							}
							dataTable2 = this.bllInterface.GetList(" ClassId, b.ClassName 班级 ,Description,SUM(ItemScore) 平均分", "nxwrz_records a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID LEFT JOIN dbo.nxwrz_items c ON a.ItemId=c.Id", string.Concat(new object[]
							{
								"  a.GradeId='",
								model.ID,
								"' AND CreateTime<='",
								dateTime,
								"' AND  CreateTime>='",
								date,
								"' GROUP BY ClassId,b.ClassName,Description,c.OrderId,CreateTime "
							}), "c.OrderId,Description").Tables[0];
							num2 = this.bllInterface.GetList(" COUNT(1)", " nxwrz_records ", string.Concat(new object[]
							{
								"  GradeId='",
								model.ID,
								"' AND CreateTime<='",
								dateTime,
								"' AND  CreateTime>='",
								date,
								"' GROUP BY CreateTime"
							}), "").Tables[0].Rows.Count;
							break;
						}
						}
						DataTable dataTable3 = new ECB.API.BLL.nxwrz_items().GetList(0, string.Concat(new object[]
						{
							"(GradeCode='",
							model.GradeCode,
							"' or GradeCode='') and Category=0 and ColumnId=",
							model.SchoolColumnId
						}), "OrderId").Tables[0];
						if (dataTable3.Rows.Count > 0 && dataTable3.Rows.Count > 0 && dataTable.Rows.Count > 0)
						{
							stringBuilder.Append("<table cellspacing='0' border='0'><thead><tr  class='even'>");
							stringBuilder.Append("<th><span>名次</span></th>");
							stringBuilder.Append("<th><span>班级</span></th>");
							stringBuilder.Append("<th><span>总分</span></th>");
							foreach (object obj in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								stringBuilder.Append("<th><span>" + dataRow["Description"].ToString() + "</span></th>");
							}
							stringBuilder.Append("</tr></thead>");
							int num6 = 1;
							foreach (object obj2 in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								if (num6 % 2 == 1)
								{
									stringBuilder.Append("<tr class='odd'>");
								}
								else
								{
									stringBuilder.Append("<tr class='even'>");
								}
								if (num6 == 1)
								{
									stringBuilder.Append("<td><span class='no1'></span></td>");
								}
								else if (num6 == 2)
								{
									stringBuilder.Append("<td><span class='no2'></span></td>");
								}
								else if (num6 == 3)
								{
									stringBuilder.Append("<td><span class='no3'></span></td>");
								}
								else
								{
									stringBuilder.Append("<td><span class='no'>" + num6 + "</span></td>");
								}
								stringBuilder.Append("<td><span>" + dataRow["班级"].ToString() + "</span></td>");
								stringBuilder.Append("<td><span>" + dataRow["总分"].ToString() + "</span></td>");
								foreach (object obj3 in dataTable3.Rows)
								{
									DataRow dataRow2 = (DataRow)obj3;
									object obj4 = dataTable2.Compute("SUM(平均分)", string.Concat(new string[]
									{
										"班级='",
										dataRow["班级"].ToString(),
										"' AND Description='",
										dataRow2["Description"].ToString(),
										"'"
									}));
									if (!string.IsNullOrEmpty(obj4.ToString()))
									{
										if (num2 > 1)
										{
											stringBuilder.Append("<td><span>" + string.Format("{0:f}", Convert.ToDouble(obj4) / (double)num2) + "</span></td>");
										}
										else
										{
											stringBuilder.Append("<td><span>" + string.Format("{0:f}", Convert.ToDouble(obj4)) + "</span></td>");
										}
									}
									else
									{
										stringBuilder.Append("<td><span>0.00</span></td>");
									}
								}
								stringBuilder.Append("</tr>");
								num6++;
							}
							stringBuilder.Append("</table>");
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x040002BD RID: 701
		private ECB.API.BLL.nxwrz_dutys bllDuty = new ECB.API.BLL.nxwrz_dutys();

		// Token: 0x040002BE RID: 702
		private ECB.API.BLL.nxwrz_items bllNxwrzItems = new ECB.API.BLL.nxwrz_items();

		// Token: 0x040002BF RID: 703
		private ECB.API.BLL.nxwrz_records bllRecord = new ECB.API.BLL.nxwrz_records();

		// Token: 0x040002C0 RID: 704
		private ECB.API.BLL.nxwrz_duty_users bllDuty_user = new ECB.API.BLL.nxwrz_duty_users();

		// Token: 0x040002C1 RID: 705
		private ECB.API.BLL.nxwrz_records_img bllImg = new ECB.API.BLL.nxwrz_records_img();

		// Token: 0x040002C2 RID: 706
		private Interface bllInterface = new Interface();

		// Token: 0x040002C3 RID: 707
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040002C4 RID: 708
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x040002C5 RID: 709
		private ECB.API.BLL.JC_GradeInfos bll_GradeInfos = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x040002C6 RID: 710
		private ECB.API.Model.JC_GradeInfos model_GradeInfos = new ECB.API.Model.JC_GradeInfos();

		// Token: 0x02000088 RID: 136
		private class CollapseEntity
		{
			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06000538 RID: 1336 RVA: 0x000806A8 File Offset: 0x0007E8A8
			// (set) Token: 0x06000539 RID: 1337 RVA: 0x000806BF File Offset: 0x0007E8BF
			public string name { get; set; }

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x0600053A RID: 1338 RVA: 0x000806C8 File Offset: 0x0007E8C8
			// (set) Token: 0x0600053B RID: 1339 RVA: 0x000806DF File Offset: 0x0007E8DF
			public string id { get; set; }

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x0600053C RID: 1340 RVA: 0x000806E8 File Offset: 0x0007E8E8
			// (set) Token: 0x0600053D RID: 1341 RVA: 0x000806FF File Offset: 0x0007E8FF
			public string parentId { get; set; }

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x0600053E RID: 1342 RVA: 0x00080708 File Offset: 0x0007E908
			// (set) Token: 0x0600053F RID: 1343 RVA: 0x0008071F File Offset: 0x0007E91F
			public string path { get; set; }

			// Token: 0x040002C7 RID: 711
			public List<XWRZ.CollapseEntity> childs = new List<XWRZ.CollapseEntity>();
		}
	}
}
