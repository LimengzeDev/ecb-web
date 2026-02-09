using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200000D RID: 13
	public class duty_week : IHttpHandler
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00010508 File Offset: 0x0000E708
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "Getdutyweeklist":
				this.Getdutyweeklist(context);
				break;
			case "SelectGrade":
				this.SelectGrade(context);
				break;
			case "CreatList":
				this.CreatList(context);
				break;
			case "Dellist":
				this.Dellist(context);
				break;
			case "Getgradestu":
				this.Getgradestu(context);
				break;
			case "Save":
				this.Save(context);
				break;
			case "SelectdutyGrade":
				this.SelectdutyGrade(context);
				break;
			case "GetCurrentGrade":
				this.GetCurrentGrade(context);
				break;
			case "SelectWeek":
				this.SelectWeek(context);
				break;
			case "GetDutyWeek":
				this.GetDutyWeek(context);
				break;
			case "deldutyuser":
				this.deldutyuser(context);
				break;
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000106A8 File Offset: 0x0000E8A8
		private void deldutyuser(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.Form["DutyId"];
			string g2 = context.Request.Form["dutyUserId"];
			string createUserId = context.Request.Form["UserId"];
			string a = context.Request.Form["schooladmin"];
			if (a == "true")
			{
				if (this.bll_dutyweekuser.Delete(new Guid(g), new Guid(g2), ""))
				{
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "删除失败";
				}
			}
			else if (this.bll_dutyweekuser.Delete(new Guid(g), new Guid(g2), createUserId))
			{
				actionResult.code = true;
				actionResult.msg = "删除成功";
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "删除失败,你只能删除自己添加的值周人员";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000107E4 File Offset: 0x0000E9E4
		private void GetDutyWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["ColumnId"];
			string g = context.Request.QueryString["GradeId"];
			string s2 = context.Request.QueryString["weeknum"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(s));
			if (this.modelTerm != null)
			{
				DataTable dataTable = this.bll_dutyweek.Getduty(new Guid(g), int.Parse(s2), this.modelTerm.ID).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					dataTable.Columns.Add("Users");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = string.Empty;
						DataTable dataTable2 = this.bll_dutyweekuser.GetallList("dutyId='" + dataRow["ID"] + "'").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							text = "[";
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								text += "{";
								if (!string.IsNullOrEmpty(dataRow2["StudentId"].ToString()))
								{
									text = text + "\"name\":\"" + dataRow2["CName"].ToString() + "\",";
									text += "\"tag\":\"(学生)\",";
									text = text + "\"photo\":\"" + dataRow2["stuphoto"].ToString() + "\",";
									text = text + "\"userId\":\"" + dataRow2["UserId"].ToString() + "\"";
								}
								else
								{
									text = text + "\"name\":\"" + dataRow2["CName"].ToString() + "\",";
									text += "\"tag\":\"(教师)\",";
									text = text + "\"photo\":\"" + dataRow2["stuphoto"].ToString() + "\",";
									text = text + "\"userId\":\"" + dataRow2["UserId"].ToString() + "\"";
								}
								text += "},";
							}
							text = text.Substring(0, text.Length - 1);
							text += "]";
						}
						dataRow["Users"] = text;
					}
					actionResult.data = dataTable;
					actionResult.code = true;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "当前学校没有设置学期";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd "
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		private void SelectWeek(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["GradeId"];
			string text3 = string.Empty;
			text3 = "[";
			DataTable dataTable = this.bll_dutyweek.GetdutytimeList(string.Concat(new string[]
			{
				"ColumnId=",
				text,
				" AND GradeId='",
				text2,
				"' AND TermId in (SELECT ID FROM JC_TermInfos WHERE IsCurrentTerm =1 AND SchoolColumnId=",
				text,
				")"
			})).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text3 += "{";
				text3 = text3 + "\"id\":\"" + dataRow["WeekNum"].ToString() + "\",";
				string text4 = text3;
				text3 = string.Concat(new string[]
				{
					text4,
					"\"text\":\"",
					Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("yyyy-MM-dd"),
					" 至 ",
					Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("yyyy-MM-dd"),
					"\""
				});
				text3 += "},";
			}
			text3 = text3.Substring(0, text3.Length - 1);
			text3 += "]";
			context.Response.Write(text3);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00010DB0 File Offset: 0x0000EFB0
		private void GetCurrentGrade(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ColumnId"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(text));
			if (this.modelTerm != null)
			{
				if (new ECB.API.BLL.JC_GradeInfos().GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId = ",
					text,
					" AND TermID ='",
					this.modelTerm.ID,
					"'"
				})) == 0)
				{
					actionResult.code = false;
					actionResult.msg = "当前学校没有设置年级";
				}
				else
				{
					DataTable dataTable = new ECB.API.BLL.JC_GradeInfos().GetList(1, string.Concat(new object[]
					{
						"SchoolColumnId = ",
						text,
						" AND TermID ='",
						this.modelTerm.ID,
						"'"
					}), "GradeCode").Tables[0];
					dataTable.Columns.Add("weeknum");
					dataTable.Columns.Add("weekdate");
					this.model_dutyweek = this.bll_dutyweek.GetModel(new Guid(dataTable.Rows[0]["ID"].ToString()), DateTime.Now);
					if (this.model_dutyweek != null)
					{
						dataTable.Rows[0]["weeknum"] = this.model_dutyweek.WeekNum;
						dataTable.Rows[0]["weekdate"] = Convert.ToDateTime(this.model_dutyweek.StartTime).ToString("yyyy-MM-dd") + " 至 " + Convert.ToDateTime(this.model_dutyweek.EndTime).ToString("yyyy-MM-dd");
					}
					actionResult.code = true;
					actionResult.data = dataTable;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		private void Save(HttpContext context)
		{
			string text = context.Request.Form["DutyId"];
			string text2 = context.Request.Form["dutyUserId"];
			string g = context.Request.Form["UserId"];
			string text3 = context.Request.Form["schooladmin"];
			if (text != "" && text2.TrimEnd(new char[]
			{
				','
			}).TrimStart(new char[]
			{
				','
			}).Split(new char[]
			{
				','
			}).Length > 0)
			{
				if (this.bll_dutyweekuser.teacherSave(new Guid(text), text2.TrimEnd(new char[]
				{
					','
				}).TrimStart(new char[]
				{
					','
				}), new Guid(g)))
				{
					context.Response.Write("{\"msg\":\"添加成功\"}");
				}
				else
				{
					context.Response.Write("{\"msg\":\"添加失败\"}");
				}
			}
			else
			{
				context.Response.Write("{\"msg\":\"数据错误,请重试\"}");
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00011140 File Offset: 0x0000F340
		private void Getgradestu(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["GradeId"];
			if (!string.IsNullOrEmpty(text))
			{
				DataSet list = new ECB.API.BLL.JC_ClassInfos().GetList(0, "GradeId = '" + text + "'", "OrderId");
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					List<duty_week.CollapseEntity> list2 = new List<duty_week.CollapseEntity>();
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						duty_week.CollapseEntity collapseEntity = new duty_week.CollapseEntity
						{
							id = dataRow["ID"].ToString(),
							name = dataRow["ClassName"].ToString()
						};
						DataSet list3 = new ECB.API.BLL.JC_StudentInfos().GetList("ClassId='" + collapseEntity.id + "'");
						if (list3 != null && list3.Tables.Count > 0 && list3.Tables[0].Rows.Count > 0)
						{
							foreach (object obj2 in list3.Tables[0].Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								duty_week.CollapseEntity item = new duty_week.CollapseEntity
								{
									id = dataRow2["ID"].ToString(),
									name = dataRow2["StudentName"].ToString(),
									photo = dataRow2["Photo"].ToString()
								};
								collapseEntity.childs.Add(item);
							}
							list2.Add(collapseEntity);
							actionResult.code = true;
							actionResult.data = list2;
						}
					}
					if (list2.Count == 0)
					{
						actionResult.code = false;
						actionResult.msg = "未获信息";
					}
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

		// Token: 0x060000B7 RID: 183 RVA: 0x00011464 File Offset: 0x0000F664
		private void Dellist(HttpContext context)
		{
			string s = context.Request.QueryString["ColumnId"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(s));
			if (this.modelTerm != null)
			{
				if (this.bll_dutyweek.DeleteAll(this.modelTerm.ID, int.Parse(s)))
				{
					context.Response.Write("{\"msg\":\"删除成功\"}");
				}
				else
				{
					context.Response.Write("{\"msg\":\"删除失败\"}");
				}
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000114FC File Offset: 0x0000F6FC
		private void CreatList(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string columnPath = context.Request.QueryString["ColumnPath"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(text));
			if (this.modelTerm != null)
			{
				DataTable dataTable = new ECB.API.BLL.JC_GradeInfos().GetList(string.Format("SchoolColumnId={0} and SchoolYear='{1}'", text, this.modelTerm.SchoolYear.ToString())).Tables[0];
				try
				{
					if (!(this.modelTerm.BeginDate.Date > this.modelTerm.EndDate.Date))
					{
						int num = (int)this.modelTerm.EndDate.Subtract(this.modelTerm.BeginDate.Date).TotalDays;
						if (num > 366)
						{
							context.Response.Write("{\"msg\":\"当前学期跨度过大,请检查后重试!\"}");
						}
						else
						{
							int num2 = 7;
							this._nWeek++;
							int num3 = (int)this.modelTerm.BeginDate.Date.DayOfWeek;
							if (num3 == 0)
							{
								num3 = 7;
							}
							DateTime dateTime = this.modelTerm.BeginDate.Date.AddDays((double)(num2 - num3 - 1));
							DateTime value = dateTime.AddDays(-6.0);
							this.model_dutyweek.ColumnId = new int?(int.Parse(text));
							this.model_dutyweek.ColumnPath = columnPath;
							this.model_dutyweek.TermId = this.modelTerm.ID;
							this.model_dutyweek.WeekNum = new int?(this._nWeek);
							this.model_dutyweek.StartTime = new DateTime?(value);
							this.model_dutyweek.EndTime = new DateTime?(dateTime.Date.AddHours(23.0).AddMinutes(59.0).AddSeconds(59.0));
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								this.model_dutyweek.GradeId = new Guid(dataRow["ID"].ToString());
								this.bll_dutyweek.Add(this.model_dutyweek);
							}
							this.GetWeek(dataTable, dateTime.AddDays(1.0), this.modelTerm.EndDate, int.Parse(text), columnPath);
							context.Response.Write("{\"msg\":\"值周列表创建成功\"}");
						}
					}
				}
				catch (Exception)
				{
					this.bll_dutyweek.DeleteAll(this.modelTerm.ID, int.Parse(text));
					context.Response.Write("{\"msg\":\"值周列表创建失败\"}");
				}
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00011884 File Offset: 0x0000FA84
		private void GetWeek(DataTable dtGrade, DateTime dteStart, DateTime EndDate, int ColumnID, string ColumnPath)
		{
			this._nWeek++;
			this.model_dutyweek.ColumnId = new int?(ColumnID);
			this.model_dutyweek.ColumnPath = ColumnPath;
			this.model_dutyweek.TermId = this.modelTerm.ID;
			this.model_dutyweek.WeekNum = new int?(this._nWeek);
			this.model_dutyweek.StartTime = new DateTime?(dteStart);
			this.model_dutyweek.EndTime = new DateTime?(dteStart.AddDays(6.0).Date.AddHours(23.0).AddMinutes(59.0).AddSeconds(59.0));
			foreach (object obj in dtGrade.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.model_dutyweek.GradeId = new Guid(dataRow["ID"].ToString());
				this.bll_dutyweek.Add(this.model_dutyweek);
			}
			dteStart = dteStart.AddDays(6.0);
			if (dteStart > EndDate)
			{
				Console.Read();
			}
			else
			{
				this.GetWeek(dtGrade, dteStart.AddDays(1.0), EndDate, ColumnID, ColumnPath);
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00011A2C File Offset: 0x0000FC2C
		private void SelectdutyGrade(HttpContext context)
		{
			string schoolId = context.Request.QueryString["ColumnId"];
			string text = string.Empty;
			text = "[";
			DataTable dataTable = this.bll_grades.GetGradeBySchoolId(schoolId).Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				text += "{";
				text = text + "\"id\":\"" + dataRow["ID"].ToString() + "\",";
				text = text + "\"text\":\"" + dataRow["GradeName"].ToString() + "\"";
				text += "},";
			}
			text = text.Substring(0, text.Length - 1);
			text += "]";
			context.Response.Write(text);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00011B54 File Offset: 0x0000FD54
		private void SelectGrade(HttpContext context)
		{
			string s = context.Request.QueryString["ColumnId"];
			string text = context.Request.QueryString["RoleLevel"];
			string g = context.Request.QueryString["userId"];
			DataTable dataTable = new DataTable();
			ECB.API.Model.JC_TermInfos curTerm = this.bllTerm.GetCurTerm(int.Parse(s));
			DateTime dateTime;
			if (text.Contains(4.ToString()))
			{
				dataTable = this.bll_dutyweekuser.GetDutyGrade(int.Parse(s), curTerm.SchoolYear).Tables[0];
			}
			else if (DateTime.TryParse(context.Request.QueryString["date"], out dateTime))
			{
				if (dateTime <= DateTime.Now)
				{
					dataTable = this.bll_dutyweekuser.GetDutyGrade(new Guid(g), dateTime).Tables[0];
				}
			}
			string text2 = string.Empty;
			if (dataTable.Rows.Count > 0)
			{
				text2 = "[";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text2 += "{";
					text2 = text2 + "\"id\":\"" + dataRow["GradeId"].ToString() + "\",";
					text2 = text2 + "\"text\":\"" + dataRow["GradeName"].ToString() + "\"";
					text2 += "},";
				}
				text2 = text2.Substring(0, text2.Length - 1);
				text2 += "]";
			}
			else
			{
				text2 = "{\"code\":\"false\"}";
			}
			context.Response.Write(text2);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00011D84 File Offset: 0x0000FF84
		private void Getdutyweeklist(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["ColumnId"];
			string text2 = context.Request.QueryString["RoleLevel"];
			string text3 = context.Request.QueryString["ColumnPath"];
			string text4 = context.Request.QueryString["GradeId"];
			this.modelTerm = this.bllTerm.GetCurTerm(int.Parse(text));
			if (this.modelTerm != null)
			{
				if (new ECB.API.BLL.JC_GradeInfos().GetRecordCount(string.Concat(new object[]
				{
					"SchoolColumnId = ",
					text,
					" AND TermID ='",
					this.modelTerm.ID,
					"'"
				})) == 0)
				{
					actionResult.code = false;
					actionResult.msg = "当前学校没有设置年级";
				}
				if (text2.Contains(4.ToString()))
				{
					actionResult.obj = "{\"SchoolAdmin\":true}";
				}
				else
				{
					actionResult.obj = "{\"SchoolAdmin\":false}";
				}
				if (text3.Split(new char[]
				{
					'|'
				}).Length > 3)
				{
					string text5 = string.Format("nxwrz_dutys.ColumnId={0} and TermId='{1}' ", text, this.modelTerm.ID.ToString());
					if (text4 != "")
					{
						text5 += string.Format(" AND GradeId='{0}'", text4);
						ECB.API.Model.JC_GradeInfos model = this.bll_grades.GetModel(new Guid(text4));
						if (model != null)
						{
							actionResult.obj1 = "{\"GradeNmae\":\"" + model.GradeName + "\"}";
						}
					}
					else
					{
						DataTable dataTable = new ECB.API.BLL.JC_GradeInfos().GetList(1, string.Concat(new object[]
						{
							"SchoolColumnId = ",
							text,
							" AND TermID ='",
							this.modelTerm.ID,
							"'"
						}), "GradeCode").Tables[0];
						text5 += string.Format(" AND GradeId='{0}'", dataTable.Rows[0]["ID"].ToString());
						actionResult.obj1 = "{\"GradeNmae\":\"" + dataTable.Rows[0]["GradeName"].ToString() + "\"}";
					}
					string orderField = "WeekNum ";
					int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
					int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
					DataTable dataTable2 = GetRecordByPageOrder.GetList("nxwrz_dutys", pageSize, pageIndex, "*", text5, orderField, null).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						dataTable2.Columns.Add("TNames");
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DataTable dataTable3 = this.bll_dutyweekuser.GetallList("dutyId='" + dataRow["ID"] + "'").Tables[0];
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								if (!string.IsNullOrEmpty(dataRow2["StudentCode"].ToString()))
								{
									DataRow dataRow3;
									(dataRow3 = dataRow)["TNames"] = dataRow3["TNames"] + dataRow2["CName"].ToString() + "(学生),";
								}
								else
								{
									DataRow dataRow3;
									(dataRow3 = dataRow)["TNames"] = dataRow3["TNames"] + dataRow2["CName"].ToString() + ",";
								}
							}
							dataRow["TNames"] = dataRow["TNames"].ToString().TrimEnd(new char[]
							{
								','
							});
						}
					}
					int count = GetRecordByPageOrder.GetCount("nxwrz_dutys ", text5, null);
					actionResult.data = dataTable2;
					actionResult.code = true;
					actionResult.pageCount = count;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "当前学校没有设置学期";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd "
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00012328 File Offset: 0x00010528
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000044 RID: 68
		private int _nWeek = 0;

		// Token: 0x04000045 RID: 69
		private Guid GradeId;

		// Token: 0x04000046 RID: 70
		private ECB.API.BLL.BM_Areas bllArea = new ECB.API.BLL.BM_Areas();

		// Token: 0x04000047 RID: 71
		private ECB.API.Model.BM_Areas modeArea = new ECB.API.Model.BM_Areas();

		// Token: 0x04000048 RID: 72
		private ECB.API.Model.JC_TermInfos modelTerm = new ECB.API.Model.JC_TermInfos();

		// Token: 0x04000049 RID: 73
		private ECB.API.BLL.JC_TermInfos bllTerm = new ECB.API.BLL.JC_TermInfos();

		// Token: 0x0400004A RID: 74
		private ECB.API.Model.nxwrz_dutys model_dutyweek = new ECB.API.Model.nxwrz_dutys();

		// Token: 0x0400004B RID: 75
		private ECB.API.BLL.nxwrz_dutys bll_dutyweek = new ECB.API.BLL.nxwrz_dutys();

		// Token: 0x0400004C RID: 76
		private ECB.API.Model.nxwrz_duty_users model_dutyweekuser = new ECB.API.Model.nxwrz_duty_users();

		// Token: 0x0400004D RID: 77
		private ECB.API.BLL.nxwrz_duty_users bll_dutyweekuser = new ECB.API.BLL.nxwrz_duty_users();

		// Token: 0x0400004E RID: 78
		private ECB.API.BLL.JC_GradeInfos bll_grades = new ECB.API.BLL.JC_GradeInfos();

		// Token: 0x0400004F RID: 79
		private string _type = "";

		// Token: 0x0200000E RID: 14
		private class CollapseEntity
		{
			// Token: 0x17000027 RID: 39
			// (get) Token: 0x060000BF RID: 191 RVA: 0x000123C8 File Offset: 0x000105C8
			// (set) Token: 0x060000C0 RID: 192 RVA: 0x000123DF File Offset: 0x000105DF
			public string name { get; set; }

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x060000C1 RID: 193 RVA: 0x000123E8 File Offset: 0x000105E8
			// (set) Token: 0x060000C2 RID: 194 RVA: 0x000123FF File Offset: 0x000105FF
			public string id { get; set; }

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x00012408 File Offset: 0x00010608
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x0001241F File Offset: 0x0001061F
			public string parentId { get; set; }

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x00012428 File Offset: 0x00010628
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x0001243F File Offset: 0x0001063F
			public string photo { get; set; }

			// Token: 0x04000050 RID: 80
			public List<duty_week.CollapseEntity> childs = new List<duty_week.CollapseEntity>();
		}
	}
}
