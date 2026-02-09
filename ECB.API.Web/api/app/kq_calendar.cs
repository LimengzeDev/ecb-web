using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000033 RID: 51
	public class kq_calendar : IHttpHandler
	{
		// Token: 0x0600025A RID: 602 RVA: 0x0002E82C File Offset: 0x0002CA2C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "getTeacherKQ"))
					{
						if (!(text2 == "getTeacherDayKQ"))
						{
							if (!(text2 == "getStudentKQ"))
							{
								if (text2 == "getStudentDayKQ")
								{
									this.getStudentDayKQ(context);
								}
							}
							else
							{
								this.getStudentKQ(context);
							}
						}
						else
						{
							this.getTeacherDayKQ(context);
						}
					}
					else
					{
						this.getTeacherKQ(context);
					}
				}
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0002E8C4 File Offset: 0x0002CAC4
		private void getTeacherKQ(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["month"];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime monthFirstDay = this.GetMonthFirstDay(Convert.ToDateTime(text2 + "-01"));
				DateTime monthLastDay = this.GetMonthLastDay(Convert.ToDateTime(text2 + "-01"));
				ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text));
				if (model != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnID + "'").Tables[0];
					DataTable dataTable2 = null;
					if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["IsArriveSchoolAttendance"].ToString() == "1")
					{
						dataTable2 = new ECB.API.BLL.api_kq_inout_history().GetTeaMouthList(text, text2).Tables[0];
					}
					DataTable dataTable3 = null;
					DataSet myAttendSchoolForTeacher = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacher(model.ColumnID, monthFirstDay, monthLastDay, model.UserName);
					if (myAttendSchoolForTeacher != null && myAttendSchoolForTeacher.Tables.Count > 0)
					{
						if (myAttendSchoolForTeacher.Tables.Count > 1)
						{
							if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0 && myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
							{
								myAttendSchoolForTeacher.Tables[0].Merge(myAttendSchoolForTeacher.Tables[1]);
								dataTable3 = myAttendSchoolForTeacher.Tables[0].Copy();
							}
							else
							{
								if (myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
								{
									dataTable3 = myAttendSchoolForTeacher.Tables[1].Copy();
								}
								if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0)
								{
									dataTable3 = myAttendSchoolForTeacher.Tables[0].Copy();
								}
							}
						}
						else
						{
							dataTable3 = myAttendSchoolForTeacher.Tables[0].Copy();
						}
					}
					string text3 = "[{";
					DateTime dateTime = monthFirstDay;
					while (dateTime <= monthLastDay)
					{
						string text4 = "\"" + dateTime.ToString("yyyy-MM-dd") + "\":";
						int num = 0;
						if (dataTable2 != null)
						{
							DataRow[] array = dataTable2.Select("RecordDate='" + dateTime + "'", "Status Asc");
							if (array.Length > 0)
							{
								num = Convert.ToInt32(array[0]["Status"].ToString());
								if (num == 3)
								{
									num = 99;
								}
							}
						}
						if (num != 1)
						{
							if (dataTable3 != null)
							{
								if (dataTable3.Columns.Contains("SignTime") && dataTable3.Columns.Contains("RecordDate"))
								{
									if (dataTable3.Select(string.Concat(new object[]
									{
										"(RecordDate='",
										dateTime,
										"'  OR (SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"'))  AND lack>0 "
									})).Length > 0)
									{
										num = 1;
									}
									else if (dataTable3.Select(string.Concat(new object[]
									{
										"(RecordDate='",
										dateTime,
										"' OR (SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"'))  AND late>0 "
									})).Length > 0)
									{
										num = 2;
									}
									else if (dataTable3.Select(string.Concat(new object[]
									{
										"(RecordDate='",
										dateTime,
										"' OR (SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"'))  AND normal>0"
									})).Length > 0)
									{
										num = 99;
									}
								}
								else if (dataTable3.Columns.Contains("SignTime"))
								{
									if (dataTable3.Select(string.Concat(new object[]
									{
										"SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"' AND lack>0"
									})).Length > 0)
									{
										num = 1;
									}
									else if (dataTable3.Select(string.Concat(new object[]
									{
										"SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"' AND late>0"
									})).Length > 0)
									{
										num = 2;
									}
									else if (dataTable3.Select(string.Concat(new object[]
									{
										"SignTime>='",
										dateTime,
										"' and SignTime<'",
										dateTime.AddDays(1.0),
										"' AND normal>0"
									})).Length > 0)
									{
										num = 99;
									}
								}
								else if (dataTable3.Columns.Contains("RecordDate"))
								{
									if (dataTable3.Select("RecordDate='" + dateTime + "' AND lack>0").Length > 0)
									{
										num = 1;
									}
									else if (dataTable3.Select("RecordDate='" + dateTime + "' AND late>0").Length > 0)
									{
										num = 2;
									}
									else if (dataTable3.Select("RecordDate='" + dateTime + "' AND normal>0").Length > 0)
									{
										num = 99;
									}
								}
							}
						}
						if (num > 0)
						{
							actionResult.code = true;
							object obj = text3;
							text3 = string.Concat(new object[]
							{
								obj,
								text4,
								"{\"status\":\"",
								num,
								"\"},"
							});
						}
						dateTime = dateTime.AddDays(1.0);
					}
					text3 = text3.Substring(0, text3.Length - 1);
					text3 += "}]";
					actionResult.data = text3;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600025C RID: 604 RVA: 0x0002F0E8 File Offset: 0x0002D2E8
		private void getTeacherDayKQ(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["day"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
					if (curTerm != null)
					{
						DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnID + "'").Tables[0];
						string text3 = "{";
						string text4 = "{";
						string text5 = "[";
						string text6 = "[";
						string text7 = "[";
						string text8 = "{";
						if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["IsArriveSchoolAttendance"].ToString() == "1")
						{
							DataTable dataTable2 = new ECB.API.BLL.api_kq_inout_history().GetTeaDayList(text, text2).Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								if (dataTable2.Rows[0]["Status"].ToString() == "2")
								{
									string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["SignTime"].ToString()).ToString("yyyy-MM-dd " + dataTable.Rows[0]["TeaWorkTime"].ToString() + ":00")), Convert.ToDateTime(dataTable2.Rows[0]["SignTime"].ToString()));
									string text9 = text3;
									text3 = string.Concat(new string[]
									{
										text9,
										"\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'>",
										Convert.ToDateTime(dataTable2.Rows[0]["SignTime"].ToString()).ToString("HH:mm"),
										"</span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>迟到",
										timeD_Value,
										"</span>\""
									});
								}
								else if (dataTable2.Rows[0]["Status"].ToString() == "1")
								{
									text3 += "\"color\":\"#FF0000\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>缺勤</span>\"";
								}
								else if (dataTable2.Rows[0]["Status"].ToString() == "3")
								{
									text3 = text3 + "\"color\":\"#05BD5F\",\"Content\":\"<span style='padding-left:10px;'>" + Convert.ToDateTime(dataTable2.Rows[0]["SignTime"].ToString()).ToString("HH:mm") + "</span><span style='padding-left:10px;font-size:12px; color:#999999;'>正常</span>\"";
								}
							}
						}
						if (text3 != "{")
						{
							text3 += "},";
							text8 = text8 + "\"inschool\":" + text3;
						}
						DataTable dataTable3 = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacherDay(model.ColumnID, Convert.ToDateTime(text2), model.UserName).Tables[0];
						if (dataTable3 != null && dataTable3.Rows.Count > 0)
						{
							foreach (object obj in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (Convert.ToInt32(dataRow["lack"]) > 0)
								{
									object obj2 = text5;
									text5 = string.Concat(new object[]
									{
										obj2,
										"\"第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["StartTime"].ToString())).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["EndTime"].ToString())).ToString("HH:mm"),
										")\","
									});
								}
								else if (Convert.ToInt32(dataRow["late"]) > 0)
								{
									string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(Convert.ToDateTime(dataRow["SignTime"]).ToString("yyyy-MM-dd " + dataRow["StartTime"].ToString().Split(new char[]
									{
										'.'
									})[0])), Convert.ToDateTime(dataRow["SignTime"]));
									object obj2 = text6;
									text6 = string.Concat(new object[]
									{
										obj2,
										"\"<div style='width:70%;float:left;'>第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["StartTime"].ToString())).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["EndTime"].ToString())).ToString("HH:mm"),
										")</div><div style='width:30%;float:left;font-size:12px; color:#FF0000;'>迟到",
										timeD_Value,
										"</div>\","
									});
								}
								else if (Convert.ToInt32(dataRow["normal"]) > 0)
								{
									object obj2 = text7;
									text7 = string.Concat(new object[]
									{
										obj2,
										"\"<div style='width:70%;float:left;'>第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["StartTime"].ToString())).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + dataRow["EndTime"].ToString())).ToString("HH:mm"),
										")</div><div style='width:30%;float:left;font-size:12px; color:#999999;'>",
										Convert.ToDateTime(dataRow["SignTime"].ToString()).ToString("HH:mm"),
										"  正常</div>\","
									});
								}
							}
						}
						if (text5 != "[")
						{
							text5 = text5.Substring(0, text5.Length - 1);
							text5 += "],";
							text4 = text4 + "\"lack\":" + text5;
						}
						if (text6 != "[")
						{
							text6 = text6.Substring(0, text6.Length - 1);
							text6 += "],";
							text4 = text4 + "\"late\":" + text6;
						}
						if (text7 != "[")
						{
							text7 = text7.Substring(0, text7.Length - 1);
							text7 += "],";
							text4 = text4 + "\"normal\":" + text7;
						}
						if (text4 != "{")
						{
							text4 = text4.Substring(0, text4.Length - 1);
							text8 = text8 + "\"inclass\":" + text4 + "},";
						}
						int num = (int)Convert.ToDateTime(text2).DayOfWeek;
						if (num == 0)
						{
							num = 7;
						}
						DataSet timeConfigList = new ECB.API.BLL.JC_TimetableConfig().GetTimeConfigList(num, curTerm.ID);
						string str = string.Concat(new string[]
						{
							Convert.ToDateTime(text2).ToString("M月d日"),
							"&nbsp;&nbsp;周",
							this.GetCHINEName(num),
							"&nbsp;&nbsp;&nbsp;&nbsp;时间：&nbsp;",
							Convert.ToDateTime(timeConfigList.Tables[0].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"-",
							Convert.ToDateTime(timeConfigList.Tables[1].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"&nbsp;&nbsp;",
							Convert.ToDateTime(timeConfigList.Tables[2].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"-",
							Convert.ToDateTime(timeConfigList.Tables[3].Rows[0]["ClassTime"].ToString()).ToString("H:mm")
						});
						text8 = text8 + "\"today\":[\"" + str + "\"],";
						text8 = text8.Substring(0, text8.Length - 1);
						actionResult.code = true;
						text8 += "}";
						actionResult.data = text8;
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "学期设置失效，请重新登录";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600025D RID: 605 RVA: 0x0002FC2C File Offset: 0x0002DE2C
		private void getStudentKQ(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["month"];
			if (!string.IsNullOrEmpty(text))
			{
				DateTime monthFirstDay = this.GetMonthFirstDay(Convert.ToDateTime(text2 + "-01"));
				DateTime monthLastDay = this.GetMonthLastDay(Convert.ToDateTime(text2 + "-01"));
				ECB.API.Model.JC_StudentInfos model = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnId.Value);
					if (curTerm != null)
					{
						int num = Convert.ToInt32(DateTime.Now.DayOfWeek);
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"RecordId=(select top 1 Id from ecb_Record where TermId='",
							curTerm.ID,
							"') AND StaDate='",
							DateTime.Now.ToString("yyyy-MM-dd"),
							"' AND Type=2"
						})).Tables[0];
						if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
						{
							num = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
						}
						if (num == 0)
						{
							num = 7;
						}
						DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnId + "'").Tables[0];
						DataTable dataTable3 = null;
						if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
						{
							dataTable3 = new ECB.API.BLL.api_kq_inout_history().GetStuMouthList(text, text2, num, curTerm.ID).Tables[0];
						}
						DataTable dataTable4 = new ECB.API.BLL.api_kq_inout_history().GetStuClassMouthList(text, text2).Tables[0];
						DataTable dataTable5 = null;
						if (DateTime.Now.Year.ToString() == text2.Split(new char[]
						{
							'-'
						})[0] && Convert.ToInt32(DateTime.Now.Month.ToString()) == Convert.ToInt32(text2.Split(new char[]
						{
							'-'
						})[1]))
						{
							dataTable5 = new ECB.API.BLL.api_kq_inout_history().GetStuClassDayList(text, DateTime.Now.ToString("yyyy-MM-dd"), num, model.ClassID, (dataTable2.Rows.Count > 0) ? Convert.ToInt32(dataTable2.Rows[0]["StartPoint"].ToString()) : 0).Tables[0];
						}
						string text3 = "[{";
						DateTime dateTime = monthFirstDay;
						while (dateTime <= monthLastDay)
						{
							string text4 = "\"" + dateTime.ToString("yyyy-MM-dd") + "\":";
							int num2 = -1;
							if (dataTable3 != null)
							{
								DataRow[] array = dataTable3.Select("RecordDate='" + dateTime + "'");
								if (array.Length > 0)
								{
									if (!string.IsNullOrEmpty(array[0]["ArriveMorning"].ToString()) && Convert.ToInt32(array[0]["ArriveMorning"].ToString()) > 0)
									{
										num2 = Convert.ToInt32(array[0]["ArriveMorning"].ToString());
									}
									if (!string.IsNullOrEmpty(array[0]["OutMorning"].ToString()) && Convert.ToInt32(array[0]["OutMorning"].ToString()) > 0)
									{
										num2 = Convert.ToInt32(array[0]["OutMorning"].ToString());
									}
									if (!string.IsNullOrEmpty(array[0]["ArriveAfternoon"].ToString()) && Convert.ToInt32(array[0]["ArriveAfternoon"].ToString()) > 0)
									{
										num2 = Convert.ToInt32(array[0]["ArriveAfternoon"].ToString());
									}
									if (!string.IsNullOrEmpty(array[0]["OutAfternoon"].ToString()) && Convert.ToInt32(array[0]["OutAfternoon"].ToString()) > 0)
									{
										num2 = Convert.ToInt32(array[0]["OutAfternoon"].ToString());
									}
								}
							}
							if (num2 != 1)
							{
								if (dataTable4 != null)
								{
									DataRow[] array2 = dataTable4.Select("RecordDate='" + dateTime + "'");
									if (array2.Length > 0)
									{
										num2 = Convert.ToInt32(array2[0]["TodayStatus"].ToString());
									}
								}
								if (dataTable5 != null && dateTime.ToString("yyyy-MM-dd") == DateTime.Now.ToString("yyyy-MM-dd"))
								{
									DataRow[] array3 = dataTable5.Select("1=1", "status ASC");
									if (array3.Length > 0)
									{
										num2 = Convert.ToInt32(array3[0]["status"].ToString());
									}
								}
							}
							if (num2 != -1)
							{
								actionResult.code = true;
								object obj = text3;
								text3 = string.Concat(new object[]
								{
									obj,
									text4,
									"{\"status\":\"",
									num2,
									"\"},"
								});
							}
							dateTime = dateTime.AddDays(1.0);
						}
						text3 = text3.Substring(0, text3.Length - 1);
						text3 += "}]";
						actionResult.data = text3;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "学期设置失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600025E RID: 606 RVA: 0x0003038C File Offset: 0x0002E58C
		private void getStudentDayKQ(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["day"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_StudentInfos model = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(text));
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnId.Value);
					if (curTerm != null)
					{
						int num = Convert.ToInt32(DateTime.Now.DayOfWeek);
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"RecordId=(select top 1 Id from ecb_Record where TermId='",
							curTerm.ID,
							"') AND StaDate='",
							DateTime.Now.ToString("yyyy-MM-dd"),
							"' AND Type=2"
						})).Tables[0];
						if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
						{
							num = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
						}
						if (num == 0)
						{
							num = 7;
						}
						DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnId + "'").Tables[0];
						string text3 = "{";
						string text4 = "{";
						string text5 = "[";
						string text6 = "[";
						string text7 = "[";
						string text8 = "[";
						string text9 = "{";
						if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["IsArriveSchoolAttendance_Stu"].ToString() == "1")
						{
							DataTable dataTable3 = new ECB.API.BLL.api_kq_inout_history().GetStuDayList(text, text2, num, curTerm.ID).Tables[0];
							if (dataTable3.Rows.Count > 0)
							{
								if (!string.IsNullOrEmpty(dataTable3.Rows[0]["ArriveMorning"].ToString()))
								{
									string text10 = dataTable3.Rows[0]["ArriveMorning"].ToString();
									if (text10 != null)
									{
										if (!(text10 == "1"))
										{
											if (!(text10 == "2"))
											{
												if (!(text10 == "3"))
												{
													if (text10 == "4")
													{
														text3 = text3 + "\"ArriveMorning\":{\"color\":\"#05BD5F\",\"Content\":\"<span style='padding-left:10px;'>" + Convert.ToDateTime(dataTable3.Rows[0]["ArriveMorningSignTime"].ToString()).ToString("HH:mm") + "</span><span style='padding-left:10px;font-size:12px; color:#999999;'>正常</span>\"},";
													}
												}
												else
												{
													text3 += "\"ArriveMorning\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>请假</span>\"},";
												}
											}
											else
											{
												string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(dataTable3.Rows[0]["ArriveMorningTime"].ToString()), Convert.ToDateTime(dataTable3.Rows[0]["ArriveMorningSignTime"].ToString()));
												string text11 = text3;
												text3 = string.Concat(new string[]
												{
													text11,
													"\"ArriveMorning\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'>",
													Convert.ToDateTime(dataTable3.Rows[0]["ArriveMorningSignTime"].ToString()).ToString("HH:mm"),
													"</span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>迟到",
													timeD_Value,
													"</span>\"},"
												});
											}
										}
										else
										{
											text3 += "\"ArriveMorning\":{\"color\":\"#FF0000\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>缺勤</span>\"},";
										}
									}
								}
								if (!string.IsNullOrEmpty(dataTable3.Rows[0]["OutMorning"].ToString()))
								{
									string text10 = dataTable3.Rows[0]["OutMorning"].ToString();
									if (text10 != null)
									{
										if (!(text10 == "1"))
										{
											if (!(text10 == "2"))
											{
												if (!(text10 == "3"))
												{
													if (text10 == "4")
													{
														text3 = text3 + "\"OutMorning\":{\"color\":\"#05BD5F\",\"Content\":\"<span style='padding-left:10px;'>" + Convert.ToDateTime(dataTable3.Rows[0]["OutMorningSignTime"].ToString()).ToString("HH:mm") + "</span><span style='padding-left:10px;font-size:12px; color:#999999;'>正常</span>\"},";
													}
												}
												else
												{
													text3 += "\"OutMorning\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>请假</span>\"},";
												}
											}
											else
											{
												string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(dataTable3.Rows[0]["OutMorningSignTime"].ToString()), Convert.ToDateTime(dataTable3.Rows[0]["OutMorningTime"].ToString()));
												string text11 = text3;
												text3 = string.Concat(new string[]
												{
													text11,
													"\"OutMorning\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'>",
													Convert.ToDateTime(dataTable3.Rows[0]["OutMorningSignTime"].ToString()).ToString("HH:mm"),
													"</span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>早退",
													timeD_Value,
													"</span>\"},"
												});
											}
										}
										else
										{
											text3 += "\"OutMorning\":{\"color\":\"#FF0000\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>缺勤</span>\"},";
										}
									}
								}
								if (!string.IsNullOrEmpty(dataTable3.Rows[0]["ArriveAfternoon"].ToString()))
								{
									string text10 = dataTable3.Rows[0]["ArriveAfternoon"].ToString();
									if (text10 != null)
									{
										if (!(text10 == "1"))
										{
											if (!(text10 == "2"))
											{
												if (!(text10 == "3"))
												{
													if (text10 == "4")
													{
														text3 = text3 + "\"ArriveAfternoon\":{\"color\":\"#05BD5F\",\"Content\":\"<span style='padding-left:10px;'>" + Convert.ToDateTime(dataTable3.Rows[0]["ArriveAfternoonSignTime"].ToString()).ToString("HH:mm") + "</span><span style='padding-left:10px;font-size:12px; color:#999999;'>正常</span>\"},";
													}
												}
												else
												{
													text3 += "\"ArriveAfternoon\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>请假</span>\"},";
												}
											}
											else
											{
												string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(dataTable3.Rows[0]["ArriveAfternoonTime"].ToString()), Convert.ToDateTime(dataTable3.Rows[0]["ArriveAfternoonSignTime"].ToString()));
												string text11 = text3;
												text3 = string.Concat(new string[]
												{
													text11,
													"\"ArriveAfternoon\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'>",
													Convert.ToDateTime(dataTable3.Rows[0]["ArriveAfternoonSignTime"].ToString()).ToString("HH:mm"),
													"</span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>迟到",
													timeD_Value,
													"</span>\"},"
												});
											}
										}
										else
										{
											text3 += "\"ArriveAfternoon\":{\"color\":\"#FF0000\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>缺勤</span>\"},";
										}
									}
								}
								if (!string.IsNullOrEmpty(dataTable3.Rows[0]["OutAfternoon"].ToString()))
								{
									string text10 = dataTable3.Rows[0]["OutAfternoon"].ToString();
									if (text10 != null)
									{
										if (!(text10 == "1"))
										{
											if (!(text10 == "2"))
											{
												if (!(text10 == "3"))
												{
													if (text10 == "4")
													{
														text3 = text3 + "\"OutAfternoon\":{\"color\":\"#05BD5F\",\"Content\":\"<span style='padding-left:10px;'>" + Convert.ToDateTime(dataTable3.Rows[0]["OutAfternoonSignTime"].ToString()).ToString("HH:mm") + "</span><span style='padding-left:10px;font-size:12px; color:#999999;'>正常</span>\"},";
													}
												}
												else
												{
													text3 += "\"OutAfternoon\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>请假</span>\"},";
												}
											}
											else
											{
												string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(dataTable3.Rows[0]["OutAfternoonSignTime"].ToString()), Convert.ToDateTime(dataTable3.Rows[0]["OutAfternoonTime"].ToString()));
												string text11 = text3;
												text3 = string.Concat(new string[]
												{
													text11,
													"\"OutAfternoon\":{\"color\":\"#FEAE02\",\"Content\":\"<span style='padding-left:10px;'>",
													Convert.ToDateTime(dataTable3.Rows[0]["OutAfternoonSignTime"].ToString()).ToString("HH:mm"),
													"</span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>早退",
													timeD_Value,
													"</span>\"},"
												});
											}
										}
										else
										{
											text3 += "\"OutAfternoon\":{\"color\":\"#FF0000\",\"Content\":\"<span style='padding-left:10px;'></span><span style='padding-left:10px;font-size:12px; color:#ff0000;'>缺勤</span>\"},";
										}
									}
								}
							}
						}
						if (text3 != "{")
						{
							text3 = text3.Substring(0, text3.Length - 1);
							text3 += "},";
							text9 = text9 + "\"inschool\":" + text3;
						}
						DataTable dataTable4 = new ECB.API.BLL.api_kq_inout_history().GetStuClassDayList(text, text2, num, model.ClassID, (dataTable2.Rows.Count > 0) ? Convert.ToInt32(dataTable2.Rows[0]["StartPoint"].ToString()) : 0).Tables[0];
						if (dataTable4 != null && dataTable4.Rows.Count > 0)
						{
							bool flag = false;
							foreach (object obj in dataTable4.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (Convert.ToInt32(dataRow["Status"]) == 1)
								{
									object obj2 = text5;
									text5 = string.Concat(new object[]
									{
										obj2,
										"\"第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"),
										")\","
									});
								}
								else if (Convert.ToInt32(dataRow["Status"]) == 2)
								{
									string timeD_Value = this.GetTimeD_Value(Convert.ToDateTime(Convert.ToDateTime(dataRow["SignTime"]).ToString("yyyy-MM-dd " + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"))), Convert.ToDateTime(dataRow["SignTime"]));
									object obj2 = text6;
									text6 = string.Concat(new object[]
									{
										obj2,
										"\"<div style='width:70%;float:left;'>第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"),
										")</div><div style='width:30%;float:left;font-size:12px; color:#FF0000;'>迟到",
										timeD_Value,
										"</div>\","
									});
								}
								else if (Convert.ToInt32(dataRow["Status"]) == 3 && !flag)
								{
									string text12 = "共请假" + this.GetTimeD_Value(Convert.ToDateTime(dataRow["BeginTime"]), Convert.ToDateTime(dataRow["leaveEndTime"]));
									string text11 = text7;
									text7 = string.Concat(new string[]
									{
										text11,
										"\"<div style='width:100%;'>",
										Convert.ToDateTime(dataRow["BeginTime"]).ToString("yyyy-M-d H:mm"),
										" 至 ",
										Convert.ToDateTime(dataRow["leaveEndTime"]).ToString("yyyy-M-d H:mm"),
										"</div><span style='color:#FEAE02;font-size:12px;'>",
										text12,
										"</span>\","
									});
									flag = true;
								}
								else if (Convert.ToInt32(dataRow["Status"]) == 4)
								{
									object obj2 = text8;
									text8 = string.Concat(new object[]
									{
										obj2,
										"\"<div style='width:70%;float:left;'>第",
										dataRow["Number"],
										"节(",
										Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"),
										"-",
										Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"),
										")</div><div style='width:30%;float:left;font-size:12px; color:#999999;'>",
										Convert.ToDateTime(dataRow["SignTime"].ToString()).ToString("HH:mm"),
										"  正常</div>\","
									});
								}
							}
						}
						if (text5 != "[")
						{
							text5 = text5.Substring(0, text5.Length - 1);
							text5 += "],";
							text4 = text4 + "\"lack\":" + text5;
						}
						if (text6 != "[")
						{
							text6 = text6.Substring(0, text6.Length - 1);
							text6 += "],";
							text4 = text4 + "\"late\":" + text6;
						}
						if (text7 != "[")
						{
							text7 = text7.Substring(0, text7.Length - 1);
							text7 += "],";
							text4 = text4 + "\"leave\":" + text7;
						}
						if (text8 != "[")
						{
							text8 = text8.Substring(0, text8.Length - 1);
							text8 += "],";
							text4 = text4 + "\"normal\":" + text8;
						}
						if (text4 != "{")
						{
							text4 = text4.Substring(0, text4.Length - 1);
							text9 = text9 + "\"inclass\":" + text4 + "},";
						}
						DataSet timeConfigList = new ECB.API.BLL.JC_TimetableConfig().GetTimeConfigList(num, curTerm.ID);
						string str = string.Concat(new string[]
						{
							Convert.ToDateTime(text2).ToString("M月d日"),
							"&nbsp;&nbsp;周",
							this.GetCHINEName(num),
							"&nbsp;&nbsp;&nbsp;&nbsp;时间：&nbsp;",
							Convert.ToDateTime(timeConfigList.Tables[0].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"-",
							Convert.ToDateTime(timeConfigList.Tables[1].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"&nbsp;&nbsp;",
							Convert.ToDateTime(timeConfigList.Tables[2].Rows[0]["ClassTime"].ToString()).ToString("H:mm"),
							"-",
							Convert.ToDateTime(timeConfigList.Tables[3].Rows[0]["ClassTime"].ToString()).ToString("H:mm")
						});
						text9 = text9 + "\"today\":[\"" + str + "\"],";
						actionResult.code = true;
						text9 = text9.Substring(0, text9.Length - 1);
						text9 += "}";
						actionResult.data = text9;
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "学期设置失效，请重新登录";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600025F RID: 607 RVA: 0x000315A8 File Offset: 0x0002F7A8
		private DateTime GetMonthFirstDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day));
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000315CC File Offset: 0x0002F7CC
		private DateTime GetMonthLastDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day)).AddMonths(1).AddSeconds(-1.0);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0003160C File Offset: 0x0002F80C
		private string GetCHINEName(int weekDay)
		{
			string result = "";
			switch (weekDay)
			{
			case 0:
				result = "日";
				break;
			case 1:
				result = "一";
				break;
			case 2:
				result = "二";
				break;
			case 3:
				result = "三";
				break;
			case 4:
				result = "四";
				break;
			case 5:
				result = "五";
				break;
			case 6:
				result = "六";
				break;
			case 7:
				result = "日";
				break;
			}
			return result;
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00031690 File Offset: 0x0002F890
		private string GetTimeD_Value(DateTime beginTime, DateTime endTime)
		{
			string text = "";
			TimeSpan timeSpan = endTime - beginTime;
			if (timeSpan.TotalDays > 1.0)
			{
				text = text + Math.Floor(timeSpan.TotalDays) + "天";
				endTime = endTime.AddDays(-Math.Floor(timeSpan.TotalDays));
				timeSpan = endTime - beginTime;
			}
			if (timeSpan.TotalHours > 1.0)
			{
				text = text + Math.Floor(timeSpan.TotalHours) + "小时";
				endTime = endTime.AddHours(-Math.Floor(timeSpan.TotalHours));
				timeSpan = endTime - beginTime;
			}
			if (timeSpan.TotalMinutes > 1.0)
			{
				text = text + Math.Floor(timeSpan.TotalMinutes) + "分钟";
			}
			return text;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00031798 File Offset: 0x0002F998
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000115 RID: 277
		private ECB.API.BLL.ecb_kq_class_teacher bll_kq_class_teacher = new ECB.API.BLL.ecb_kq_class_teacher();

		// Token: 0x04000116 RID: 278
		private ECB.API.BLL.ecb_kq_class_student bll_kq_class_student = new ECB.API.BLL.ecb_kq_class_student();
	}
}
