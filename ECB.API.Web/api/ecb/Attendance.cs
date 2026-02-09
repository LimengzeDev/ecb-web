using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000061 RID: 97
	public class Attendance
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x0005185C File Offset: 0x0004FA5C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getAttendance":
				this.getAttendance(context);
				break;
			case "getAttendanceInfo":
				this.getAttendanceInfo(context);
				break;
			case "submitKQ":
			{
				string submitType = context.Request.QueryString["submitType"];
				string strId = context.Request.QueryString["no"];
				string placeId = context.Request.QueryString["placeId"];
				string isSubstitute = context.Request.QueryString["isSubstitute"];
				string img = context.Request.Form["img"];
				context.Response.Write(this.submitKQ(submitType, placeId, strId, isSubstitute, img));
				break;
			}
			case "getAttendanceByFirstCourse":
				this.getAttendanceByFirstCourse(context);
				break;
			case "submitExamKQ":
				this.submitExamKQ(context);
				break;
			case "getKQList":
				this.getKQList(context);
				break;
			case "getExamKQList":
				this.getExamKQList(context);
				break;
			case "getAttendanceBySchool":
				this.getAttendanceBySchool(context);
				break;
			case "getStudentAttendanceHighcharts":
				this.getStudentAttendanceHighcharts(context);
				break;
			case "getAttendanceByFunctionRoom":
				this.getAttendanceByFunctionRoom(context);
				break;
			case "getFunctionRoomUtilization":
				this.getFunctionRoomUtilization(context);
				break;
			case "getSchoolWarn":
				this.getSchoolWarn(context);
				break;
			case "getEverySchoolWarn":
				this.getEverySchoolWarn(context);
				break;
			case "getCityAttendance":
				this.getCityAttendance(context);
				break;
			case "getCityAttendanceInfo":
				this.getCityAttendanceInfo(context);
				break;
			case "getSchoolAttendanceInfo":
				this.getSchoolAttendanceInfo(context);
				break;
			case "getTeacherAttendanceStatic":
				this.getTeacherAttendanceStatic(context);
				break;
			case "getTeacherAttendanceHighcharts":
				this.getTeacherAttendanceHighcharts(context);
				break;
			case "getTeacherAttendanceInfo":
				this.getTeacherAttendanceInfo(context);
				break;
			case "getWarnInfo":
				this.getWarnInfo(context);
				break;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x00051B70 File Offset: 0x0004FD70
		private void getAttendance(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			Guid guid = Guid.Empty;
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["datetime"];
			string text3 = context.Request.QueryString["classid"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(empty);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						if (!string.IsNullOrEmpty(text2))
						{
							DateTime.TryParse(text2, out now);
						}
						int num = Convert.ToInt32(now.DayOfWeek);
						ECB.API.Model.ecb_Record modelByTermId = new ECB.API.BLL.ecb_Record().GetModelByTermId(guid);
						if (modelByTermId != null)
						{
							DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
							{
								"RecordId='",
								modelByTermId.Id,
								"' AND StaDate='",
								now.ToString("yyyy-MM-dd"),
								"' AND Type=2"
							})).Tables[0];
							if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
							{
								num = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
							}
						}
						if (num == 0)
						{
							num = 7;
						}
						DataTable dataTable2 = new ECB.API.BLL.JC_TimetableConfig().GetList(string.Concat(new object[]
						{
							"TermID='",
							guid,
							"' and Weekday=",
							num,
							" and ((CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,GETDATE()),23)+' '+CONVERT(nvarchar(100),StartTime,24)),120)<'",
							now.ToString("yyyy-MM-dd HH:mm"),
							"'   and CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), EndTime, 24)), 120) > '",
							now.ToString("yyyy-MM-dd HH:mm"),
							"') or CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), StartTime, 24)), 120)>'",
							now.ToString("yyyy-MM-dd HH:mm"),
							"')  ORDER BY Number"
						})).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							DateTime dateTime = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["StartTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
							DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["EndTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
							int num2 = Convert.ToInt32(dataTable2.Rows[0]["Number"].ToString());
							DataTable dataTable3 = new DataTable();
							DataTable dataTable4 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnId + "'").Tables[0];
							if (!string.IsNullOrEmpty(text2) || (dataTable4.Rows.Count > 0 && dataTable4.Rows[0]["InClassAttendType"].ToString() == "1"))
							{
								dataTable3 = new Interface().GetList(" a.ID,StudentName,mem.Photo,ISNULL(c.IsPass,0) as leave,case when ISNULL(b.Status,0)=0 then 3 else b.Status end as attendStatus", string.Concat(new object[]
								{
									" (select * from ecb_TimeTable_stu where  PlaceId='",
									model.Id,
									"' and Weekday='",
									num,
									"' and  Number='",
									num2,
									"')T  left join JC_StudentInfos a on a.ID=t.StudentId  left join ecb_kq_class_student b on a.ID=b.UserId   AND ClassNum='",
									num2,
									"'  and datediff(day,'",
									dateTime.ToString("yyyyMMdd"),
									"',b.SignTime)=0 and Status<>3 left join JC_Leaves c on a.ID=c.UserID and IsPass=1 and  BeginTime<='",
									dateTime,
									"' and EndTime>='",
									dateTime2,
									"' left join aspnet_Membership mem on a.ID=mem.UserId"
								}), " 1=1 ", " StudentName").Tables[0];
							}
							else if (!string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out empty2) && dataTable4.Rows.Count > 0 && dataTable4.Rows[0]["InClassAttendType"].ToString() != "1")
							{
								if (dataTable4.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
								{
									dataTable3 = new ECB.API.BLL.api_kq_inout().getInClasskqInout(now, empty2).Tables[0];
								}
								else
								{
									dataTable3 = new ECB.API.BLL.ecb_kq_class_student().getInClassAttend(now, empty2).Tables[0];
								}
							}
							else
							{
								dataTable3 = new Interface().GetList(" a.ID,StudentName,mem.Photo,ISNULL(c.IsPass,0) as leave,case when ISNULL(b.Status,0)=0 then 3 else b.Status end as attendStatus", string.Concat(new object[]
								{
									" (select * from ecb_TimeTable_stu where  PlaceId='",
									model.Id,
									"' and Weekday='",
									num,
									"' and  Number='",
									num2,
									"')T  left join JC_StudentInfos a on a.ID=t.StudentId  left join ecb_kq_class_student b on a.ID=b.UserId   AND ClassNum='",
									num2,
									"'  and datediff(day,'",
									dateTime.ToString("yyyyMMdd"),
									"',b.SignTime)=0 and Status<>3 left join JC_Leaves c on a.ID=c.UserID and IsPass=1 and  BeginTime<='",
									dateTime,
									"' and EndTime>='",
									dateTime2,
									"' left join aspnet_Membership mem on a.ID=mem.UserId"
								}), " 1=1 ", " StudentName").Tables[0];
							}
							actionResult.data = dataTable3;
							if (dataTable3.Rows.Count > 0)
							{
								actionResult.code = true;
								DataTable dataTable5 = this.bll_TimeTable.GetList(1, string.Concat(new object[]
								{
									"TermID='",
									guid,
									"' AND PlaceId='",
									model.Id,
									"' AND Weekday='",
									num,
									"' And Number=",
									num2
								}), "Number").Tables[0];
								if (dataTable5.Rows.Count > 0)
								{
									string g = dataTable5.Rows[0]["TeacherId"].ToString();
									ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(g));
									if (model2 != null)
									{
										DataTable dataTable6 = new ECB.API.BLL.ecb_kq_class_teacher().GetList(string.Concat(new object[]
										{
											"PlaceId='",
											model.Id,
											"' and Status<>3 and datediff(day,SignTime,getdate())=0  AND ClassNum='",
											num2,
											"'"
										})).Tables[0];
										if (dataTable6.Rows.Count > 0)
										{
											Teachers teachers = new Teachers();
											ECB.API.Model.UserInfos_Summarys model3 = new ECB.API.BLL.UserInfos_Summarys().GetModel(model2.UserId);
											if (model3 != null)
											{
												teachers.UserSummary = model3.UserSummary;
											}
											teachers.photo = model2.Photo;
											teachers.teacherName = model2.CName;
											if (dataTable6.Rows[0]["IsSubstitute"].ToString() == "1")
											{
												teachers.ClassStatus = "代课";
												actionResult.obj1 = teachers;
											}
											else if (dataTable6.Rows[0]["Status"].ToString() == "1")
											{
												teachers.ClassStatus = "准时";
												actionResult.obj1 = teachers;
											}
											else
											{
												teachers.ClassStatus = "迟到";
												actionResult.obj1 = teachers;
											}
										}
										else
										{
											Teachers teachers = new Teachers();
											ECB.API.Model.UserInfos_Summarys model3 = new ECB.API.BLL.UserInfos_Summarys().GetModel(model2.UserId);
											if (model3 != null)
											{
												teachers.UserSummary = model3.UserSummary;
											}
											teachers.photo = model2.Photo;
											teachers.teacherName = model2.CName;
											teachers.ClassStatus = "缺卡";
											actionResult.obj1 = teachers;
										}
									}
								}
							}
							else
							{
								actionResult.code = false;
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00052524 File Offset: 0x00050724
		private void getAttendanceInfo(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
			Dictionary<string, Dictionary<string, string>> dictionary2 = new Dictionary<string, Dictionary<string, string>>();
			List<string> list = new List<string>();
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["begintime"];
			string text3 = context.Request.QueryString["endtime"];
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					DateTime.TryParse(text2, out dateTime);
				}
				if (!string.IsNullOrEmpty(text3))
				{
					DateTime.TryParse(text3, out dateTime2);
				}
				dateTime = Convert.ToDateTime(dateTime.ToString("yyyy-MM-dd"));
				dateTime2 = Convert.ToDateTime(dateTime2.ToString("yyyy-MM-dd"));
				DateTime dateTime3 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
				this.modelStudent = this.bllStudent.GetModel(empty);
				this.model_Membership = this.bll_Membership.GetModel(empty);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						ECB.API.Model.ecb_config model = new ECB.API.BLL.ecb_config().GetModel(Convert.ToInt32(this.modelStudent.ColumnId));
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime,
							"' AND StaDate<='",
							dateTime2,
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DateTime dateTime4 = dateTime;
						while (dateTime4 <= Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
						{
							string text4 = dateTime4.ToString("yyyy-MM-dd");
							int num = Convert.ToInt32(dateTime4.DayOfWeek);
							if (dataTable.Rows.Count > 0)
							{
								DataRow[] array = dataTable.Select("StaDate='" + dateTime4.ToString("yyyy-MM-dd") + "'");
								if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
								{
									num = (int)Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek;
								}
							}
							if (num == 0)
							{
								num = 7;
							}
							DataTable dataTable2 = new ECB.API.BLL.JC_TeacherTimetable().GetStudentAttend(this.modelStudent.ColumnId.Value, empty.ToString(), dateTime4, num, guid);
							if (dataTable2.Rows.Count > 0)
							{
								Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
								Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
								int num2 = 1;
								foreach (object obj in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									string text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString(text4 + " HH:mm:ss");
									string text6 = Convert.ToDateTime(dataRow["DnTime"].ToString()).ToString(text4 + " HH:mm:ss");
									if (model != null && !string.IsNullOrEmpty(model.StartPoint.ToString()))
									{
										text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).AddMinutes((double)model.StartPoint.Value).ToString(text4 + " HH:mm:ss");
									}
									if (num2 == 1)
									{
										text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).AddMinutes(60.0).ToString(text4 + " HH:mm:ss");
									}
									if (Convert.ToDateTime(text5) < DateTime.Now || Convert.ToDateTime(Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString(text4 + " HH:mm:ss")) < DateTime.Now)
									{
										if (dataRow["Status"].ToString() == "1")
										{
											dictionary3.Add(dataRow["Class"].ToString(), "正常");
										}
										else if (dataRow["Status"].ToString() == "2")
										{
											dictionary3.Add(dataRow["Class"].ToString(), "迟到");
										}
										else if (dataRow["Status"].ToString() == "3")
										{
											if (Convert.ToInt32(dataRow["isleave"]) > 0)
											{
												dictionary3.Add(dataRow["Class"].ToString().ToString(), "请假");
												dictionary4.Add(dataRow["Class"].ToString().ToString(), "");
											}
											else
											{
												dictionary3.Add(dataRow["Class"].ToString().ToString(), "缺卡");
												dictionary4.Add(dataRow["Class"].ToString().ToString(), "");
											}
										}
										if (num2 == 1)
										{
											if (dataRow["Status"].ToString() == "1")
											{
												list.Add("正常");
											}
											else if (dataRow["Status"].ToString() == "2")
											{
												list.Add("迟到");
											}
											else if (dataRow["Status"].ToString() == "3")
											{
												if (new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
												{
													"UserID='",
													this.modelStudent.ID,
													"' AND IsPass=1 AND BeginTime<='",
													dateTime4.ToString("yyyy-MM-dd"),
													"' AND EndTime >='",
													dateTime4.ToString("yyyy-MM-dd 23:59:59"),
													"'"
												})) > 0)
												{
													list.Add("请假");
												}
												else
												{
													list.Add("缺卡");
												}
											}
										}
										num2++;
									}
								}
								dictionary.Add(text4, dictionary3);
								dictionary2.Add(text4, dictionary4);
							}
							dateTime4 = dateTime4.AddDays(1.0);
						}
					}
				}
				else if (this.model_Membership != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_Membership.ColumnID));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						ECB.API.Model.ecb_config model = new ECB.API.BLL.ecb_config().GetModel(Convert.ToInt32(this.model_Membership.ColumnID));
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime,
							"' AND StaDate<='",
							dateTime2,
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DateTime dateTime4 = dateTime;
						while (dateTime4 <= Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")))
						{
							string text4 = dateTime4.ToString("yyyy-MM-dd");
							int num = Convert.ToInt32(dateTime4.DayOfWeek);
							if (dataTable.Rows.Count > 0)
							{
								DataRow[] array = dataTable.Select("StaDate='" + dateTime4.ToString("yyyy-MM-dd") + "'");
								if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
								{
									num = (int)Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek;
								}
							}
							if (num == 0)
							{
								num = 7;
							}
							DataTable dataTable2 = new ECB.API.BLL.JC_TeacherTimetable().GetTeacherAttend(this.model_Membership.ColumnID, empty.ToString(), dateTime4, num, guid);
							if (dataTable2.Rows.Count > 0)
							{
								Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
								Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
								foreach (object obj2 in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									if (!string.IsNullOrEmpty(dataRow["UpTime"].ToString()) && !string.IsNullOrEmpty(dataRow["DnTime"].ToString()))
									{
										string text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString(text4 + " HH:mm:ss");
										string text6 = Convert.ToDateTime(dataRow["DnTime"].ToString()).ToString(text4 + " HH:mm:ss");
										if (model != null && !string.IsNullOrEmpty(model.StartPoint.ToString()))
										{
											text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).AddMinutes((double)model.StartPoint.Value).ToString(text4 + " HH:mm:ss");
										}
										if (Convert.ToDateTime(text5) < DateTime.Now || Convert.ToDateTime(Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString(text4 + " HH:mm:ss")) < DateTime.Now)
										{
											if (dataRow["Status"].ToString() == "1")
											{
												dictionary3.Add(dataRow["Class"].ToString(), "正常");
											}
											else if (dataRow["Status"].ToString() == "2")
											{
												dictionary3.Add(dataRow["Class"].ToString(), "迟到");
											}
											else if (dataRow["Status"].ToString() == "3")
											{
												DataTable dataTable3 = new ECB.API.BLL.ecb_kq_class_teacher().GetList(string.Concat(new string[]
												{
													"ClassId='",
													dataRow["ClassId"].ToString(),
													"' and Status<>3 and SignTime >='",
													text5,
													"' AND SignTime <='",
													text6,
													"' AND IsSubstitute='1'  AND ClassNum='",
													dataRow["Class"].ToString(),
													"' "
												})).Tables[0];
												if (dataTable3.Rows.Count > 0)
												{
													if (dataTable3.Rows[0]["Status"].ToString() == "1")
													{
														dictionary3.Add(dataRow["Class"].ToString(), "正常(代课)");
													}
													else
													{
														dictionary3.Add(dataRow["Class"].ToString(), "迟到(代课)");
													}
													dictionary4.Add(dataRow["Class"].ToString(), DateTime.Parse(dataTable3.Rows[0]["SignTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"));
												}
												else
												{
													dictionary3.Add(dataRow["Class"].ToString().ToString(), "缺卡");
													dictionary4.Add(dataRow["Class"].ToString().ToString(), "");
												}
											}
										}
									}
								}
								if (dictionary3.Count > 0)
								{
									dictionary.Add(text4, dictionary3);
									dictionary2.Add(text4, dictionary4);
								}
							}
							dateTime4 = dateTime4.AddDays(1.0);
						}
					}
				}
				if (dictionary.Count > 0)
				{
					actionResult.data = dictionary;
					actionResult.obj = dictionary2;
					actionResult.obj1 = list;
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0005343C File Offset: 0x0005163C
		public string submitKQ(string _submitType, string _placeId, string _strId, string _isSubstitute, string _img)
		{
			ECB.API.BLL.ecb_kq_class_student ecb_kq_class_student = new ECB.API.BLL.ecb_kq_class_student();
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid empty = Guid.Empty;
			DateTime now = DateTime.Now;
			DateTime dateTime = DateTime.Now;
			ECB.API.Model.JC_TermInfos jc_TermInfos = new ECB.API.Model.JC_TermInfos();
			bool flag = true;
			if (!string.IsNullOrEmpty(_placeId) && Guid.TryParse(_placeId, out empty))
			{
				Guid termId = Guid.Empty;
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(empty);
				if (model != null)
				{
					jc_TermInfos = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (jc_TermInfos != null)
					{
						termId = jc_TermInfos.ID;
					}
				}
				ECB.API.Model.ecb_Record modelByTermId = new ECB.API.BLL.ecb_Record().GetModelByTermId(termId);
				if (modelByTermId != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId='",
						modelByTermId.Id,
						"' AND StaDate='",
						now.ToString("yyyy-MM-dd"),
						"' AND Type=2"
					})).Tables[0];
					if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
					{
						dateTime = Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString());
					}
					dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId='",
						modelByTermId.Id,
						"' AND StaDate<='",
						now.ToString("yyyy-MM-dd"),
						"' AND EndDate>='",
						now.ToString("yyyy-MM-dd"),
						"' AND Type!=2"
					})).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.msg = "今日放假,无需打卡！";
						flag = false;
					}
				}
				if (flag && model != null)
				{
					if (!string.IsNullOrEmpty(_strId))
					{
						if (_submitType != null)
						{
							if (!(_submitType == "4"))
							{
								if (!(_submitType == "1") && !(_submitType == "3"))
								{
									if (_submitType == "2")
									{
										Guid guid;
										if (Guid.TryParse(_strId, out guid))
										{
											this.modelStudent = this.bllStudent.GetModel(guid);
											if (this.modelStudent == null)
											{
												this.model_Membership = this.bll_Membership.GetModel(guid);
											}
										}
										else if (_strId.Split(new char[]
										{
											'|'
										}).Length == 2)
										{
											string username = _strId.Split(new char[]
											{
												'|'
											})[0];
											string password = _strId.Split(new char[]
											{
												'|'
											})[1];
											if (Membership.ValidateUser(username, password))
											{
												MembershipUser user = Membership.GetUser(username);
												this.modelStudent = this.bllStudent.GetModel(new Guid(user.ProviderUserKey.ToString()));
												if (this.modelStudent == null)
												{
													this.model_Membership = this.bll_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
												}
											}
											else
											{
												actionResult.msg = "用户名密码错误！";
											}
										}
										else
										{
											actionResult.msg = "请使用学云班牌APP扫码考勤！";
										}
									}
								}
								else
								{
									DataTable dataTable2 = new ECB.API.BLL.ecb_iccard_bind().GetList("CardNo='" + _strId + "'").Tables[0];
									if (dataTable2.Rows.Count > 0)
									{
										this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable2.Rows[0]["UserId"].ToString()));
										if (this.modelStudent == null)
										{
											this.model_Membership = this.bll_Membership.GetModel(new Guid(dataTable2.Rows[0]["UserId"].ToString()));
											if (this.model_Membership == null)
											{
												actionResult.msg = "当前用户不存在或已被删除！";
											}
										}
									}
									else
									{
										Guid empty2 = Guid.Empty;
										Guid.TryParse(_strId, out empty2);
										if (empty2 == Guid.Empty)
										{
											actionResult.msg = "卡号【" + _strId + "】不存在！";
										}
									}
								}
							}
							else
							{
								Guid empty3 = Guid.Empty;
								if (Guid.TryParse(_strId.Replace("_", "-"), out empty3))
								{
									this.modelStudent = this.bllStudent.GetModel(empty3);
									if (this.modelStudent == null)
									{
										this.model_Membership = this.bll_Membership.GetModel(empty3);
										if (this.model_Membership == null)
										{
											actionResult.msg = "当前用户不存在或已被删除！";
										}
									}
								}
							}
						}
					}
					if (this.modelStudent != null)
					{
						DataTable dataTable3 = new ECB.API.BLL.ecb_kq_class_student().StudentSubmitAttendance(this.modelStudent.ColumnId.Value, this.modelStudent.ID, empty, this.SaveImg(this.modelStudent.ColumnId.Value, _img, this.modelStudent.ID)).Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							actionResult.msg = dataTable3.Rows[0]["msg"].ToString();
							if (!string.IsNullOrEmpty(dataTable3.Rows[0]["code"].ToString()) && Convert.ToInt32(dataTable3.Rows[0]["code"].ToString()) != 0)
							{
								actionResult.code = true;
							}
						}
					}
					else if (this.model_Membership != null)
					{
						if (jc_TermInfos != null)
						{
							Guid id = jc_TermInfos.ID;
							int num = 10;
							string a = "-1";
							DataTable dataTable4 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnId + "'").Tables[0];
							int num2 = Convert.ToInt32(dateTime.DayOfWeek);
							if (num2 == 0)
							{
								num2 = 7;
							}
							if (this.bllInterface.GetRecordCount("aspnet_Roles a left join aspnet_UsersInRoles b on a.RoleId=b.RoleId", string.Concat(new object[]
							{
								"a.ColumnID='",
								model.ColumnId,
								"' and UserId='",
								this.model_Membership.UserId,
								"' and a.ColumnDepth<=7"
							})) > 0)
							{
								if (new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
								{
									"Status<>3 AND UserId='",
									this.model_Membership.UserId,
									"' AND SignTime>='",
									DateTime.Now.ToString("yyyy-MM-dd 00:00:00"),
									"'"
								})) <= 0 && dataTable4.Rows.Count > 0 && dataTable4.Rows[0]["IsArriveSchoolAttendance"].ToString() == "1")
								{
									string str = "23:59";
									ECB.API.Model.ecb_kq_class_teacher ecb_kq_class_teacher = new ECB.API.Model.ecb_kq_class_teacher();
									ecb_kq_class_teacher.ColumnId = this.model_Membership.ColumnID;
									ecb_kq_class_teacher.ColumnPath = this.model_Membership.ColumnPath;
									ecb_kq_class_teacher.UserId = this.model_Membership.UserId;
									ecb_kq_class_teacher.SignTime = new DateTime?(DateTime.Now);
									ecb_kq_class_teacher.ClassId = Guid.Empty;
									if (dataTable4.Rows.Count > 0)
									{
										str = dataTable4.Rows[0]["TeaWorkTime"].ToString();
									}
									ecb_kq_class_teacher.Status = 1;
									if (DateTime.Now > Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + str)))
									{
										ecb_kq_class_teacher.Status = 2;
									}
									ecb_kq_class_teacher.SubjectCode = "0";
									ecb_kq_class_teacher.IsSubstitute = 0;
									ecb_kq_class_teacher.ClassNum = 0;
									ecb_kq_class_teacher.PlaceId = model.Id;
									ecb_kq_class_teacher.Photo = this.SaveImg(this.model_Membership.ColumnID, _img, this.model_Membership.UserId);
									new ECB.API.BLL.ecb_kq_class_teacher().Add(ecb_kq_class_teacher);
									actionResult.msg = this.model_Membership.CName + "：到校考勤打卡成功！";
									actionResult.code = true;
								}
								Guid guid2 = Guid.Empty;
								DataTable dataTable5 = this.bll_TimeTable.GetList(string.Concat(new object[]
								{
									"PlaceId='",
									model.Id,
									"' AND TermID='",
									id,
									"' AND Weekday=",
									num2
								})).Tables[0];
								DataTable dataTable6 = this.bll_TimeTableConfig.GetList(0, string.Concat(new object[]
								{
									"TermID='",
									id,
									"' AND Weekday=",
									num2
								}), "Number").Tables[0];
								if (dataTable5.Rows.Count > 0 && dataTable6.Rows.Count > 0)
								{
									foreach (object obj in dataTable6.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										if (dataTable4.Rows.Count > 0)
										{
											num = Convert.ToInt32(dataTable4.Rows[0]["StartPoint"].ToString());
										}
										if (dataRow["Number"].ToString() == "1")
										{
											num = 60;
										}
										DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
										DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
										dateTime2 = dateTime2.AddMinutes((double)(-(double)num));
										if (dateTime2 <= now && t >= now)
										{
											DataRow[] array = dataTable5.Select("Number='" + dataRow["Number"] + "'");
											if (array.Length > 0)
											{
												string g = array[0]["TeacherId"].ToString();
												guid2 = new Guid(g);
												break;
											}
										}
									}
								}
								if (guid2 != Guid.Empty && (guid2 == this.model_Membership.UserId || _isSubstitute == "1"))
								{
									if (dataTable6.Rows.Count > 0 && dataTable5.Rows.Count > 0)
									{
										foreach (object obj2 in dataTable6.Rows)
										{
											DataRow dataRow = (DataRow)obj2;
											DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											DateTime t = Convert.ToDateTime(Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											int num3 = Convert.ToInt32(dataRow["LessonType"].ToString());
											if (dataTable4.Rows.Count > 0)
											{
												num = Convert.ToInt32(dataTable4.Rows[0]["StartPoint"].ToString());
												a = dataTable4.Rows[0]["IsContinuousSignOnce"].ToString();
											}
											if (dataRow["Number"].ToString() == "1")
											{
												num = 60;
											}
											dateTime2 = dateTime2.AddMinutes((double)(-(double)num));
											if (dateTime2 <= now && t >= now)
											{
												if (_isSubstitute == "1" && guid2 != this.model_Membership.UserId)
												{
													if (new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
													{
														"Status<>3 and SubstituteUserId='",
														this.model_Membership.UserId,
														"' and datediff(day,SignTime,'",
														dateTime2,
														"')=0 AND ClassNum='",
														dataRow["Number"].ToString(),
														"'"
													})) > 0)
													{
														actionResult.msg = this.model_Membership.CName + "：您已打卡！";
														break;
													}
												}
												else if (new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
												{
													"Status<>3 and UserId='",
													this.model_Membership.UserId,
													"' and datediff(day,SignTime,'",
													dateTime2,
													"')=0 AND ClassNum='",
													dataRow["Number"].ToString(),
													"'"
												})) > 0)
												{
													actionResult.msg = this.model_Membership.CName + "：您已打卡！";
													break;
												}
												string text = (dataTable5.Select("Number=" + dataRow["Number"].ToString()).Length > 0) ? dataTable5.Select("Number=" + dataRow["Number"].ToString())[0]["PlaceId"].ToString() : "";
												if (_placeId == "" || _placeId.ToUpper() == text.ToUpper())
												{
													if (new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
													{
														"Status<>3 and PlaceId='",
														empty,
														"' and datediff(day,SignTime,'",
														dateTime2,
														"')=0 AND ClassNum='",
														dataRow["Number"].ToString(),
														"'"
													})) <= 0)
													{
														int num4 = Convert.ToInt32(dataRow["Number"].ToString());
														string photo = this.SaveImg(this.model_Membership.ColumnID, _img, this.model_Membership.UserId);
														string text2 = (dataTable5.Select("Number=" + num4).Length > 0) ? dataTable5.Select("Number=" + num4)[0]["SubjectCode"].ToString() : "";
														for (int i = num4; i <= dataTable6.Rows.Count; i++)
														{
															try
															{
																string value = dataTable6.Select("Number='" + i + "'")[0]["StartTime"].ToString();
																DateTime dateTime3 = dateTime2.AddMinutes((double)num);
																if (!string.IsNullOrEmpty(value))
																{
																	dateTime3 = Convert.ToDateTime(Convert.ToDateTime(value).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
																}
																string a2 = (dataTable5.Select("Number=" + i).Length > 0) ? dataTable5.Select("Number=" + i)[0]["SubjectCode"].ToString() : "";
																int num5 = Convert.ToInt32(dataTable6.Select("Number='" + i + "'")[0]["LessonType"].ToString());
																_placeId = ((dataTable5.Select("Number=" + i).Length > 0) ? dataTable5.Select("Number=" + i)[0]["PlaceId"].ToString() : "");
																if (!(a2 == text2) || num3 != num5 || (!(_placeId == "") && !(_placeId == text)))
																{
																	break;
																}
																ECB.API.Model.ecb_kq_class_teacher ecb_kq_class_teacher2 = new ECB.API.Model.ecb_kq_class_teacher();
																ecb_kq_class_teacher2.Id = Guid.NewGuid();
																ecb_kq_class_teacher2.ColumnId = this.model_Membership.ColumnID;
																ecb_kq_class_teacher2.ColumnPath = this.model_Membership.ColumnPath;
																ecb_kq_class_teacher2.UserId = guid2;
																if (i == num4)
																{
																	ecb_kq_class_teacher2.SignTime = new DateTime?(now);
																}
																else
																{
																	ecb_kq_class_teacher2.SignTime = new DateTime?(dateTime3);
																}
																ecb_kq_class_teacher2.ClassId = ((dataTable5.Select("Number=" + dataRow["Number"].ToString()).Length > 0) ? new Guid(dataTable5.Select("Number=" + dataRow["Number"].ToString())[0]["ClassId"].ToString()) : Guid.Empty);
																ecb_kq_class_teacher2.PlaceId = model.Id;
																ecb_kq_class_teacher2.SubjectCode = text2;
																if (now > dateTime3)
																{
																	ecb_kq_class_teacher2.Status = 2;
																}
																else
																{
																	ecb_kq_class_teacher2.Status = 1;
																}
																ecb_kq_class_teacher2.ClassNum = i;
																if (_isSubstitute == "1" && guid2 != this.model_Membership.UserId)
																{
																	ecb_kq_class_teacher2.IsSubstitute = 1;
																	ecb_kq_class_teacher2.SubstituteUserId = this.model_Membership.UserId;
																}
																else
																{
																	ecb_kq_class_teacher2.IsSubstitute = 0;
																}
																ecb_kq_class_teacher2.Photo = photo;
																new ECB.API.BLL.ecb_kq_class_teacher().Delete(model.Id, i, Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")));
																new ECB.API.BLL.ecb_kq_class_teacher().Add(ecb_kq_class_teacher2);
																actionResult.msg = this.model_Membership.CName + "：打卡成功！";
																actionResult.code = true;
																if (a != "1")
																{
																	break;
																}
															}
															catch (Exception)
															{
																actionResult.msg = "打卡失败！";
															}
														}
													}
													else
													{
														DataTable dataTable7 = new ECB.API.BLL.ecb_kq_class_teacher().GetList(string.Concat(new object[]
														{
															"Status<>3 AND PlaceId='",
															_placeId,
															"' and datediff(day,SignTime,'",
															dateTime2,
															"')=0   AND ClassNum='",
															dataRow["Number"].ToString(),
															"'"
														})).Tables[0];
														if (dataTable7.Rows.Count > 0 && this.model_Membership.UserId != new Guid(dataTable7.Rows[0]["UserId"].ToString()))
														{
															actionResult.msg = "已有老师代课！";
														}
														else
														{
															actionResult.msg = this.model_Membership.CName + "：您已打卡！";
														}
													}
												}
												else if (text == "")
												{
													actionResult.msg = "当前时间无需打卡！";
												}
												else
												{
													ECB.API.Model.ecb_place model2 = new ECB.API.BLL.ecb_place().GetModel(new Guid(_placeId));
													if (model2 != null)
													{
														actionResult.msg = "请到达“" + model2.Name + "”进行考勤！";
													}
												}
												break;
											}
										}
									}
									else
									{
										actionResult.msg = "当前时间无需打卡！";
									}
								}
								else if (!actionResult.code)
								{
									actionResult.msg = "当前时间无需打卡！";
								}
							}
							else
							{
								actionResult.msg = "无权限,考勤失败！";
							}
						}
						else
						{
							actionResult.msg = "当前学校没有配置学期！";
						}
					}
				}
			}
			else
			{
				actionResult.msg = "请设置班级！";
			}
			return JsonConvert.SerializeObject(actionResult);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00054BA4 File Offset: 0x00052DA4
		public void SendParent(ECB.API.Model.JC_StudentInfos modelStu, Guid KqId)
		{
			DataTable dataTable = new ECB.API.BLL.JC_FamilyInfos().GetListByStudentId(modelStu.ID).Tables[0];
			List<string> list = new List<string>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				list.Add(dataRow["UserId"].ToString());
			}
			if (list.Count > 0)
			{
				string msg_content = modelStu.StudentName + "已在" + DateTime.Now.ToString("HH:mm") + "到班！";
				ECB.API.Model.xy_app_msg xy_app_msg = new ECB.API.Model.xy_app_msg();
				xy_app_msg.businessId = KqId.ToString();
				xy_app_msg.cateId = "09";
				xy_app_msg.catePath = "09";
				xy_app_msg.msg_content = msg_content;
				xy_app_msg.msg_title = "考勤";
				xy_app_msg.msg_type = new int?(1);
				xy_app_msg.receive_type = new int?(3);
				xy_app_msg.send_time = new DateTime?(DateTime.Now);
				xy_app_msg.send_userId = modelStu.ID;
				xy_app_msg.id = Guid.NewGuid();
				xy_app_msg.receive_num = new int?(list.Count);
				new ECB.API.BLL.xy_app_msg().SendMsgToPrents(xy_app_msg, list, "", "");
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x00054D48 File Offset: 0x00052F48
		public string SaveImg(int columnid, string base64img, Guid UserId)
		{
			string result;
			if (string.IsNullOrEmpty(base64img))
			{
				result = "";
			}
			else
			{
				string text = string.Format("/userfiles/{0}/{1}/{2}/{3}/{4}/", new object[]
				{
					CodeTable.FileType.attendance,
					columnid,
					UserId,
					DateTime.Now.ToString("yyyy"),
					DateTime.Now.ToString("MM")
				});
				string text2 = ConfigHelper.GetConfigString("UPLOADROOT") + text;
				if (!Directory.Exists(text2))
				{
					Directory.CreateDirectory(text2);
				}
				string text3 = DateTime.Now.ToString("MMddHHmmssff") + ".jpg";
				string text4 = Path.Combine(text2, text3);
				if (File.Exists(text4))
				{
					int num = 2;
					while (File.Exists(text2 + text3))
					{
						text3 = num.ToString() + "_" + text3;
						num++;
					}
					text4 = Path.Combine(text2, text3);
				}
				byte[] buffer = Convert.FromBase64String(base64img.Replace("data:image/png;base64,", "").Replace("data:image/jgp;base64,", "").Replace("data:image/jpg;base64,", "").Replace("data:image/jpeg;base64,", ""));
				try
				{
					using (MemoryStream memoryStream = new MemoryStream(buffer))
					{
						Bitmap bitmap = new Bitmap(memoryStream);
						bitmap.Save(text4, ImageFormat.Jpeg);
						result = Path.Combine(text, text3);
					}
				}
				catch (Exception)
				{
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00054F1C File Offset: 0x0005311C
		private void getAttendanceByFirstCourse(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			DateTime dateTime = DateTime.TryParse(context.Request.QueryString["date"], out dateTime) ? dateTime : DateTime.Now;
			actionResult.code = false;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.JC_ClassInfos model = new ECB.API.BLL.JC_ClassInfos().GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId=" + model.SchoolId).Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
					{
						Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
						DataTable dataTable2 = new ECB.API.BLL.api_kq_inout().getClasskqInout_ToDay(dateTime, empty).Tables[0];
						attendanceInfo.All = dataTable2.Rows.Count;
						attendanceInfo.Leave = dataTable2.Select("AttendanceStatus=3").Length;
						attendanceInfo.Late = dataTable2.Select("AttendanceStatus=2").Length;
						attendanceInfo.Lack = dataTable2.Select("AttendanceStatus=1").Length;
						attendanceInfo.Actual = dataTable2.Select("AttendanceStatus=4").Length + attendanceInfo.Late;
						actionResult.data = attendanceInfo;
						string text2 = "";
						string text3 = "";
						string text4 = "";
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataRow["AttendanceStatus"].ToString() == "1")
							{
								text2 = text2 + "'" + dataRow["ID"].ToString() + "',";
							}
							if (dataRow["AttendanceStatus"].ToString() == "2")
							{
								text3 = text3 + "'" + dataRow["ID"].ToString() + "',";
							}
							if (dataRow["AttendanceStatus"].ToString() == "3")
							{
								text4 = text4 + "'" + dataRow["ID"].ToString() + "',";
							}
						}
						List<string> list = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text2 != "")
						{
							DataTable dataTable3 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text2.Substring(0, text2.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								list.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj = list;
						List<string> list2 = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text3 != "")
						{
							DataTable dataTable4 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text3.Substring(0, text3.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj3 in dataTable4.Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								list2.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj2 = list2;
						List<string> list3 = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text4 != "")
						{
							DataTable dataTable5 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text4.Substring(0, text4.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj4 in dataTable5.Rows)
							{
								DataRow dataRow = (DataRow)obj4;
								list3.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj3 = list3;
						actionResult.code = true;
					}
					else
					{
						DataTable dataTable6 = new ECB.API.BLL.ecb_kq_class_student().getClassAttend_ToDay(dateTime, empty).Tables[0];
						Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
						attendanceInfo.All = this.isNull(dataTable6.Compute("sum(_count)", "1=1").ToString());
						attendanceInfo.Leave = this.isNull(dataTable6.Compute("sum(_count)", "InClassStatus=3").ToString());
						attendanceInfo.Late = this.isNull(dataTable6.Compute("sum(_count)", "InClassStatus=2").ToString());
						attendanceInfo.Lack = this.isNull(dataTable6.Compute("sum(_count)", "InClassStatus=1").ToString());
						attendanceInfo.Actual = this.isNull(dataTable6.Compute("sum(_count)", "InClassStatus=4").ToString()) + attendanceInfo.Late;
						actionResult.data = attendanceInfo;
						string text2 = "";
						string text3 = "";
						string text4 = "";
						foreach (object obj5 in dataTable6.Rows)
						{
							DataRow dataRow = (DataRow)obj5;
							if (dataRow["InClassStatus"].ToString() == "1")
							{
								text2 = text2 + "'" + dataRow["ID"].ToString() + "',";
							}
							if (dataRow["InClassStatus"].ToString() == "2")
							{
								text3 = text3 + "'" + dataRow["ID"].ToString() + "',";
							}
							if (dataRow["InClassStatus"].ToString() == "3")
							{
								text4 = text4 + "'" + dataRow["ID"].ToString() + "',";
							}
						}
						List<string> list = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text2 != "")
						{
							DataTable dataTable3 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text2.Substring(0, text2.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj6 in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj6;
								list.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj = list;
						List<string> list2 = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text3 != "")
						{
							DataTable dataTable4 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text3.Substring(0, text3.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj7 in dataTable4.Rows)
							{
								DataRow dataRow = (DataRow)obj7;
								list2.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj2 = list2;
						List<string> list3 = new List<string>();
						if (dateTime.Day <= DateTime.Now.Day && text4 != "")
						{
							DataTable dataTable5 = this.bllStudent.GetList(string.Concat(new object[]
							{
								"ClassID='",
								empty,
								"' AND ID  IN (",
								text4.Substring(0, text4.Length - 1),
								")"
							})).Tables[0];
							foreach (object obj8 in dataTable5.Rows)
							{
								DataRow dataRow = (DataRow)obj8;
								list3.Add(dataRow["StudentName"].ToString());
							}
						}
						actionResult.obj3 = list3;
						actionResult.code = true;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00055B80 File Offset: 0x00053D80
		private void submitExamKQ(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["no"];
			string text2 = context.Request.QueryString["classId"];
			DateTime now = DateTime.Now;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out empty))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(empty);
				if (this.model_ClassInfos != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						text = text.Replace('_', '-');
						DataTable dataTable = new ECB.API.BLL.ecb_iccard_bind().GetList("CardNo='" + text + "'").Tables[0];
						Guid id;
						if (dataTable.Rows.Count > 0)
						{
							this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable.Rows[0]["UserId"].ToString()));
						}
						else if (Guid.TryParse(text, out id))
						{
							this.modelStudent = this.bllStudent.GetModel(id);
						}
						else
						{
							actionResult.msg = "无相关用户信息！";
						}
						if (this.modelStudent != null)
						{
							ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
							if (curTerm != null)
							{
								string schoolYear = curTerm.SchoolYear;
								DataTable dataTable2 = this.bllInterface.GetList(1, "*", "PKC_Tests", string.Concat(new object[]
								{
									"GradeId='",
									this.modelStudent.GradeID,
									"' AND  TestStartDate<='",
									DateTime.Now,
									"' AND '",
									DateTime.Now,
									"' <=TestEndDate"
								}), "TestStartDate").Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									Guid guid = new Guid(dataTable2.Rows[0]["TestId"].ToString());
									Guid empty2 = Guid.Empty;
									ECB.API.Model.PKC_Tests model = new ECB.API.BLL.PKC_Tests().GetModel(guid);
									if (model != null)
									{
										DataTable dataTable3 = new ECB.API.BLL.PKC_Rooms().GetList(string.Concat(new object[]
										{
											"TestId='",
											model.TestId,
											"' AND ClassId='",
											this.model_ClassInfos.ID,
											"'"
										})).Tables[0];
										if (dataTable3.Rows.Count > 0)
										{
											empty2 = new Guid(dataTable3.Rows[0]["RoomId"].ToString());
											if (new ECB.API.BLL.PKC_TestUsers().GetList(string.Concat(new object[]
											{
												"TestId='",
												model.TestId,
												"' AND RoomId='",
												empty2,
												"' AND UserId='",
												this.modelStudent.ID,
												"'"
											})).Tables[0].Rows.Count > 0)
											{
												DataTable dataTable4 = this.bllInterface.GetList(1, "*", "PKC_Subjects", string.Concat(new object[]
												{
													" TestId ='",
													guid,
													"' AND StartTime<='",
													DateTime.Now.AddMinutes(30.0),
													"' AND '",
													DateTime.Now.AddMinutes(-10.0),
													"' <=EndTime AND SchoolYear='",
													schoolYear,
													"'"
												}), "StartTime").Tables[0];
												if (dataTable4.Rows.Count > 0)
												{
													string text3 = dataTable4.Rows[0]["SubjectCode"].ToString();
													DataTable dataTable5 = new ECB.API.BLL.ecb_kq_exam().GetList(string.Concat(new object[]
													{
														"TestId='",
														guid,
														"' AND  PlaceId='",
														empty2,
														"' AND SubjectCode='",
														text3,
														"' AND UserId='",
														this.modelStudent.ID,
														"' "
													})).Tables[0];
													string text4 = this.SaveImg(this.modelStudent.ColumnId.Value, context.Request.Form["img"], this.modelStudent.ID);
													if (dataTable5.Rows.Count > 0)
													{
														if (DateTime.Now <= Convert.ToDateTime(dataTable4.Rows[0]["EndTime"].ToString()).AddMinutes(10.0))
														{
															if (DateTime.Now >= Convert.ToDateTime(dataTable4.Rows[0]["StartTime"].ToString()).AddMinutes(30.0))
															{
																ECB.API.Model.ecb_kq_exam ecb_kq_exam = new ECB.API.BLL.ecb_kq_exam().GetModel(new Guid(dataTable5.Rows[0]["Id"].ToString()));
																ecb_kq_exam.SignOutTime = new DateTime?(DateTime.Now);
																ecb_kq_exam.SignOutPhoto = text4;
																if (new ECB.API.BLL.ecb_kq_exam().Update(ecb_kq_exam))
																{
																	actionResult.msg = this.modelStudent.StudentName + "签退成功！";
																	actionResult.code = true;
																	Dictionary<string, int> dictionary = new Dictionary<string, int>();
																	int recordCount = new ECB.API.BLL.PKC_TestUsers().GetRecordCount(string.Concat(new object[]
																	{
																		"TestId='",
																		guid,
																		"' AND RoomId='",
																		empty2,
																		"'"
																	}));
																	int recordCount2 = new ECB.API.BLL.ecb_kq_exam().GetRecordCount(string.Concat(new object[]
																	{
																		"TestId='",
																		guid,
																		"' AND  PlaceId='",
																		empty2,
																		"' AND SubjectCode='",
																		text3,
																		"'"
																	}));
																	int value = recordCount - recordCount2;
																	dictionary.Add("应到", recordCount);
																	dictionary.Add("实到", recordCount2);
																	dictionary.Add("未到", value);
																	actionResult.data = dictionary;
																}
																else
																{
																	actionResult.msg = this.modelStudent.StudentName + "签退失败！";
																}
															}
															else
															{
																actionResult.msg = "距离考试结束还未到半小时,不许签退！";
															}
														}
														else
														{
															actionResult.msg = "已过了签退时间！";
														}
													}
													else
													{
														ECB.API.Model.ecb_kq_exam ecb_kq_exam = new ECB.API.Model.ecb_kq_exam();
														ecb_kq_exam.Id = Guid.NewGuid();
														ecb_kq_exam.ColumnId = this.modelStudent.ColumnId.Value;
														ecb_kq_exam.ColumnPath = this.modelStudent.ColumnPath;
														ecb_kq_exam.TestId = guid;
														ecb_kq_exam.PlaceId = empty2;
														ecb_kq_exam.SubjectCode = text3;
														ecb_kq_exam.UserId = this.modelStudent.ID;
														ecb_kq_exam.SignInTime = new DateTime?(DateTime.Now);
														ecb_kq_exam.SignInPhoto = text4;
														if (DateTime.Now <= Convert.ToDateTime(dataTable4.Rows[0]["StartTime"].ToString()))
														{
															ecb_kq_exam.Status = 1;
														}
														else
														{
															ecb_kq_exam.Status = 2;
														}
														if (new ECB.API.BLL.ecb_kq_exam().Add(ecb_kq_exam))
														{
															actionResult.msg = this.modelStudent.StudentName + "签到成功！";
															actionResult.code = true;
															Dictionary<string, int> dictionary = new Dictionary<string, int>();
															int recordCount = new ECB.API.BLL.PKC_TestUsers().GetRecordCount(string.Concat(new object[]
															{
																"TestId='",
																guid,
																"' AND RoomId='",
																empty2,
																"'"
															}));
															int recordCount2 = new ECB.API.BLL.ecb_kq_exam().GetRecordCount(string.Concat(new object[]
															{
																"TestId='",
																guid,
																"' AND  PlaceId='",
																empty2,
																"' AND SubjectCode='",
																text3,
																"'"
															}));
															int value = recordCount - recordCount2;
															dictionary.Add("应到", recordCount);
															dictionary.Add("实到", recordCount2);
															dictionary.Add("未到", value);
															actionResult.data = dictionary;
														}
														else
														{
															actionResult.msg = this.modelStudent.StudentName + "签到失败！";
														}
													}
												}
												else
												{
													actionResult.msg = "当前时间不存在科目考试！";
												}
											}
											else
											{
												actionResult.msg = "您不是" + dataTable3.Rows[0]["RoomTitle"].ToString() + "的考生！";
											}
										}
										else
										{
											actionResult.msg = "该班级不存在考场！";
										}
									}
									else
									{
										actionResult.msg = "考试不存在！";
									}
								}
								else
								{
									actionResult.msg = "该年级在当前时间不存在考试！";
								}
							}
							else
							{
								actionResult.msg = "学期有误！请检查";
							}
						}
						else
						{
							actionResult.msg = "该卡号绑定用户不是学生！";
						}
					}
					else
					{
						actionResult.msg = "卡号有误！";
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00056654 File Offset: 0x00054854
		private void getAttendanceBySchool(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			int num;
			if (int.TryParse(context.Request.QueryString["columnId"], out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId=" + num).Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
					{
						Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
						DataTable dataTable2 = new ECB.API.BLL.api_kq_inout().getSchoolkqInout_ToDay(DateTime.Now, num, 0).Tables[0];
						attendanceInfo.All = dataTable2.Rows.Count;
						attendanceInfo.Actual = dataTable2.Select("AttendanceStatus=4").Length;
						attendanceInfo.Leave = dataTable2.Select("AttendanceStatus=3").Length;
						attendanceInfo.Late = dataTable2.Select("AttendanceStatus=2").Length;
						attendanceInfo.Lack = dataTable2.Select("AttendanceStatus=1").Length;
						actionResult.data = attendanceInfo;
						actionResult.code = true;
					}
					else
					{
						DataTable dataTable3 = new ECB.API.BLL.ecb_kq_class_student().getSchoolAttend_ToDay(DateTime.Now, num, 0).Tables[0];
						actionResult.data = new Attendance.AttendanceInfo
						{
							All = this.isNull(dataTable3.Compute("sum(_count)", "1=1").ToString()),
							Actual = this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=4").ToString()),
							Leave = this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=3").ToString()),
							Late = this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=2").ToString()),
							Lack = this.isNull(dataTable3.Compute("sum(_count)", "InClassStatus=1").ToString())
						};
						actionResult.code = true;
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000568D0 File Offset: 0x00054AD0
		private void getSchoolWarn(HttpContext context)
		{
			string text = context.Request.QueryString["columnId"];
			string text2 = "";
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
					DataTable dataTable = this.bll_ClassInfos.GetList("GradeId in (select  ID from JC_GradeInfos where TermID='" + curTerm.ID + "')").Tables[0];
					DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId=" + num).Tables[0];
					if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
					{
						DataTable dataTable3 = new ECB.API.BLL.api_kq_inout().getSchoolkqInout_ToDay(DateTime.Now, num, 2).Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataTable3.Select("AttendanceStatus=2 and ClassID='" + dataRow["ID"] + "'").Length > 10)
							{
								text2 = text2 + dataRow["ClassName"].ToString() + "迟到学生超过10人，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000";
							}
							if (dataTable3.Select("AttendanceStatus=3 and ClassID='" + dataRow["ID"] + "'").Length > 10)
							{
								text2 = text2 + dataRow["ClassName"].ToString() + "请病假学生超过10人，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000";
							}
						}
					}
					else
					{
						DataTable dataTable4 = new ECB.API.BLL.ecb_kq_class_student().getSchoolAttend_ToDay(DateTime.Now, num, 2).Tables[0];
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (this.isNull(dataTable4.Compute("sum(_count)", "InClassStatus=2 and ClassID='" + dataRow["ID"] + "'").ToString()) > 10)
							{
								text2 = text2 + dataRow["ClassName"].ToString() + "迟到学生超过10人，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000";
							}
							if (this.isNull(dataTable4.Compute("sum(_count)", "InClassStatus=3 and ClassID='" + dataRow["ID"] + "'").ToString()) > 10)
							{
								text2 = text2 + dataRow["ClassName"].ToString() + "请病假学生超过10人，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000";
							}
						}
					}
					int num2 = (int)DateTime.Now.DayOfWeek;
					DataTable dataTable5 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId =(select TOP 1 ID from ecb_Record where TermId='",
						curTerm.ID,
						"') AND StaDate='",
						DateTime.Now.ToString("yyyy-MM-dd"),
						"' and EndDate is not null and Type=2"
					})).Tables[0];
					if (dataTable5 != null && dataTable5.Rows.Count > 0)
					{
						num2 = (int)Convert.ToDateTime(dataTable5.Rows[0]["EndDate"].ToString()).DayOfWeek;
					}
					if (num2 == 0)
					{
						num2 = 7;
					}
					DataTable dataTable6 = new ECB.API.BLL.JC_TimetableConfig().GetList(string.Concat(new object[]
					{
						"TermID='",
						curTerm.ID,
						"' and Weekday=",
						num2,
						" and (CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,GETDATE()),23)+' '+CONVERT(nvarchar(100),StartTime,24)),120)<GETDATE()  and CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), EndTime, 24)), 120) > GETDATE())    ORDER BY Number"
					})).Tables[0];
					if (dataTable6.Rows.Count > 0)
					{
						DataTable dataTable7 = new ECB.API.BLL.ecb_kq_class_teacher().getTeacherSubjectAttendStatic(num, Convert.ToInt32(dataTable6.Rows[0]["Number"].ToString())).Tables[0];
						foreach (object obj3 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							DataRow[] array = dataTable7.Select("ClassId='" + dataRow["ID"] + "'");
							if (array.Length > 0)
							{
								foreach (DataRow dataRow2 in array)
								{
									if (dataRow2["ClassNum"].ToString() == dataTable6.Rows[0]["Number"].ToString() && dataRow2["Status"].ToString() == "3")
									{
										object obj4 = text2;
										text2 = string.Concat(new object[]
										{
											obj4,
											dataRow["ClassName"].ToString(),
											"  ",
											dataRow2["CName"],
											"老师第",
											dataRow2["ClassNum"].ToString(),
											"节课 缺勤，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000"
										});
									}
									else if (dataRow2["ClassNum"].ToString() == dataTable6.Rows[0]["Number"].ToString() && dataRow2["Status"].ToString() == "2")
									{
										object obj4 = text2;
										text2 = string.Concat(new object[]
										{
											obj4,
											dataRow["ClassName"].ToString(),
											"  ",
											dataRow2["CName"],
											"老师第",
											dataRow2["ClassNum"].ToString(),
											"节课 迟到，请予关注！\u3000\u3000\u3000\u3000\u3000\u3000\u3000"
										});
									}
								}
							}
						}
					}
				}
			}
			context.Response.Write(text2);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00057060 File Offset: 0x00055260
		private void getEverySchoolWarn(HttpContext context)
		{
			string text = "";
			string value = context.Request.QueryString["columnId"].ToString();
			string text2 = context.Request.QueryString["webUrl"];
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(Convert.ToInt32(value));
				if (model != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_abnormal_config().GetList("ColumnId = '" + model.ColumnID + "'").Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						string text3 = "";
						string text4 = "";
						string text5 = "";
						string text6 = "";
						text2 = text2.Replace("http://", "").Replace("https://", "").Replace("/", "");
						string domainName = DESEncrypt.Encrypt(text2, "Xue@Yun%66");
						ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
						ECB.API.Model.JC_Config model2 = jc_Config.GetModel(model.ColumnPath, domainName);
						string text7 = "";
						if (model2 != null && !string.IsNullOrEmpty(model2.SchoolIds))
						{
							string[] array = model2.SchoolIds.Split(new char[]
							{
								','
							});
							foreach (string str in array)
							{
								text7 = text7 + "'" + str + "',";
							}
							if (text7 != "")
							{
								text7 = text7.Substring(0, text7.Length - 1);
							}
							DataTable dataTable2 = new ECB.API.BLL.BM_Areas().GetList("ColumnID IN (" + text7 + ")").Tables[0];
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								int recordCount = this.bllStudent.GetRecordCount("ColumnPath+'|' LIKE '" + dataRow["ColumnPath"].ToString() + "|%'");
								int recordCount2 = new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
								{
									" SchoolColumnPath +'|' LIKE '",
									dataRow["ColumnPath"].ToString(),
									"|%'   AND UserTypeCode=4 AND  IsPass=1 AND BeginTime<='",
									DateTime.Now,
									"' AND EndTime>='",
									DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
									"' "
								}));
								int count = this.bllInterface.GetAttendsStudentList("set datefirst 1 SELECT  UserId", "ecb_kq_class_student a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID left join JC_TermInfos t on b.SchoolYear=t.SchoolYear and b.SchoolId=t.SchoolColumnId and t.IsCurrentTerm=1 LEFT JOIN dbo.JC_TimetableConfig c ON t.ID=c.TermID AND  Weekday=datepart(weekday, SignTime)", string.Concat(new object[]
								{
									"a.ColumnPath +'|' LIKE '",
									dataRow["ColumnPath"].ToString(),
									"|%'  AND SignTime<='",
									DateTime.Now,
									"' AND SignTime>='",
									DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
									"' group by UserId,b.GradeId,CONVERT(varchar(100), SignTime, 111) having min(CONVERT(varchar(100), SignTime, 114))>min(CONVERT(varchar(100), c.StartTime, 114))"
								}), "").Tables[0].Rows.Count;
								int num = this.bllStudent.GetRecordCount(string.Concat(new object[]
								{
									"ID NOT IN (SELECT UserId FROM ecb_kq_class_student WHERE ColumnPath+'|' LIKE '",
									dataRow["ColumnPath"].ToString(),
									"|%' AND SignTime<='",
									DateTime.Now,
									"' AND SignTime>='",
									DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
									"') AND ColumnPath+'|' LIKE '",
									dataRow["ColumnPath"].ToString(),
									"|%'"
								})) - recordCount2;
								int num2 = recordCount - recordCount2 - count - num;
								int recordCount3 = new ECB.API.BLL.ecb_classbrands().GetRecordCount("ColumnPath +'|' LIKE '" + dataRow["ColumnPath"].ToString() + "|%'");
								int recordCount4 = new ECB.API.BLL.ecb_classbrands().GetRecordCount("ColumnPath +'|' LIKE '" + dataRow["ColumnPath"].ToString() + "|%' AND IsOnline=1");
								int recordCount5 = this.bll_ClassInfos.GetRecordCount("SchoolColumnPath +'|' LIKE '" + dataRow["ColumnPath"].ToString() + "|%'");
								int count2 = this.bllInterface.GetList("COUNT(1) _count", "ecb_TimeTable", "ColumnPath+'|' LIKE '" + dataRow["ColumnPath"].ToString() + "|%' GROUP BY ClassId").Tables[0].Rows.Count;
								double num3 = Math.Round(Convert.ToDouble((double)(num2 + count) / (double)recordCount * 100.0), 2);
								if (num3 < Convert.ToDouble(dataTable.Rows[0]["Attendance"]))
								{
									string text8 = text3;
									text3 = string.Concat(new string[]
									{
										text8,
										"\"",
										dataRow["AreaName"].ToString(),
										"&nbsp;&nbsp;今日出勤率低于",
										Convert.ToDouble(dataTable.Rows[0]["Attendance"]).ToString("0.##"),
										"%！\","
									});
								}
								double num4 = Math.Round(Convert.ToDouble((double)recordCount2 / (double)recordCount * 100.0), 2);
								if (num4 > Convert.ToDouble(dataTable.Rows[0]["Leave"]))
								{
									string text8 = text4;
									text4 = string.Concat(new string[]
									{
										text8,
										"\"",
										dataRow["AreaName"].ToString(),
										"&nbsp;&nbsp;今日请假率高于",
										Convert.ToDouble(dataTable.Rows[0]["Leave"]).ToString("0.##"),
										"%！\","
									});
								}
								double num5 = Math.Round(Convert.ToDouble((double)recordCount4 / (double)recordCount3 * 100.0), 2);
								if (num5 > Convert.ToDouble(dataTable.Rows[0]["Device"]))
								{
									string text8 = text5;
									text5 = string.Concat(new string[]
									{
										text8,
										"\"",
										dataRow["AreaName"].ToString(),
										"&nbsp;&nbsp;今日班牌开机比例低于",
										Convert.ToDouble(dataTable.Rows[0]["Device"]).ToString("0.##"),
										"%！\","
									});
								}
								double num6 = Math.Round(Convert.ToDouble((double)count2 / (double)recordCount5 * 100.0), 2);
								if (num6 < Convert.ToDouble(dataTable.Rows[0]["TimeTable"]))
								{
									string text8 = text6;
									text6 = string.Concat(new string[]
									{
										text8,
										"\"",
										dataRow["AreaName"].ToString(),
										"&nbsp;&nbsp;班级课表上传低于",
										Convert.ToDouble(dataTable.Rows[0]["TimeTable"]).ToString("0.##"),
										"%！\","
									});
								}
							}
						}
						text = string.Concat(new string[]
						{
							"{\"Attendance\":[",
							this.Substring(text3),
							"],\"Leave\":[",
							this.Substring(text4),
							"],\"Device\":[",
							this.Substring(text5),
							"],\"TimeTable\":[",
							this.Substring(text6),
							"]}"
						});
					}
					context.Response.Write(text.ToString());
				}
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0005792C File Offset: 0x00055B2C
		private void getCityAttendance(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string value = context.Request.QueryString["columnId"].ToString();
			string text = context.Request.QueryString["webUrl"];
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
			{
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(Convert.ToInt32(value), domainName);
				string text2 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str in array)
					{
						text2 = text2 + "'" + str + "',";
					}
					if (text2 != "")
					{
						text2 = text2.Substring(0, text2.Length - 1);
					}
					int recordCount = this.bllStudent.GetRecordCount("ColumnID IN (" + text2 + ")");
					int recordCount2 = new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
					{
						" SchoolColumnID IN (",
						text2,
						") AND UserTypeCode=4 AND  IsPass=1 AND BeginTime<='",
						DateTime.Now,
						"' AND EndTime>='",
						DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
						"' "
					}));
					int count = this.bllInterface.GetAttendsStudentList("set datefirst 1 SELECT  UserId", "ecb_kq_class_student a LEFT JOIN dbo.JC_ClassInfos b ON a.ClassId=b.ID left join JC_TermInfos t on b.SchoolYear=t.SchoolYear and b.SchoolId=t.SchoolColumnId and t.IsCurrentTerm=1 LEFT JOIN dbo.JC_TimetableConfig c ON t.ID=c.TermID AND  Weekday=datepart(weekday, SignTime)", string.Concat(new object[]
					{
						"a.ColumnId IN (",
						text2,
						")  AND SignTime<='",
						DateTime.Now,
						"' AND SignTime>='",
						DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
						"' group by UserId,b.GradeId,CONVERT(varchar(100), SignTime, 111) having min(CONVERT(varchar(100), SignTime, 114))>min(CONVERT(varchar(100), c.StartTime, 114))"
					}), "").Tables[0].Rows.Count;
					int num = this.bllStudent.GetRecordCount(string.Concat(new object[]
					{
						"ID NOT IN (SELECT UserId FROM ecb_kq_class_student WHERE ColumnId IN (",
						text2,
						") and Status <>3 AND SignTime<='",
						DateTime.Now,
						"' AND SignTime>='",
						DateTime.Now.ToString("yyyy-MM-dd 0:0:0"),
						"') AND  ColumnId IN (",
						text2,
						")"
					})) - recordCount2;
					int num2 = recordCount - recordCount2 - count - num;
					double num3 = Math.Round(Convert.ToDouble((double)recordCount2 / (double)recordCount * 100.0), 2);
					double num4 = Math.Round(Convert.ToDouble((double)count / (double)recordCount * 100.0), 2);
					double num5 = Math.Round(Convert.ToDouble((double)num / (double)recordCount * 100.0), 2);
					double num6 = Math.Round(Convert.ToDouble((double)num2 / (double)recordCount * 100.0), 2);
					string text3 = string.Concat(new object[]
					{
						"{\"all\":\"",
						recordCount,
						"\",\"leave\":\"",
						recordCount2,
						"\",\"late\":\"",
						count,
						"\",\"lack\":\"",
						num,
						"\",\"normal\":\"",
						num2,
						"\",\"leavestrip\":\"",
						num3,
						"\",\"latetsrip\":\"",
						num4,
						"\",\"lackstrip\":\"",
						num5,
						"\",\"normalstrip\":\"",
						num6,
						"\"}"
					});
					context.Response.Write(text3.ToString());
				}
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00057D98 File Offset: 0x00055F98
		private void getCityAttendanceInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			bool flag = false;
			int num = 0;
			string value = context.Request.QueryString["columnId"].ToString();
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["webUrl"];
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
			{
				string text2 = "";
				string text3 = "";
				DateTime staTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
				DateTime endTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 23:59:59"));
				switch (num)
				{
				case 1:
				{
					int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num2 = ((num2 == 0) ? 6 : (num2 - 1));
					int num3 = -1 * num2;
					staTime = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00"));
					int num4 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num4 = ((num4 == 0) ? 7 : num4);
					num3 = 7 - num4;
					endTime = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59"));
					break;
				}
				case 2:
					staTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date;
					endTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date.AddMonths(1).AddSeconds(-1.0);
					break;
				}
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(Convert.ToInt32(value), domainName);
				string text4 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str in array)
					{
						text4 = text4 + "'" + str + "',";
					}
					if (text4 != "")
					{
						text4 = text4.Substring(0, text4.Length - 1);
					}
					DataTable dataTable = new ECB.API.BLL.BM_Areas().GetList("ColumnID IN (" + text4 + ")").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable2 = new ECB.API.BLL.ecb_kq_class_student().getCountyAttend(dataRow["ColumnID"].ToString(), staTime, endTime).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							int num5 = this.isNull(dataTable2.Rows[0]["ALL"].ToString());
							int num6 = this.isNull(dataTable2.Rows[0]["Late"].ToString());
							int num7 = this.isNull(dataTable2.Rows[0]["Lack"].ToString());
							int num8 = this.isNull(dataTable2.Rows[0]["Normal"].ToString());
							double num9 = Math.Round(Convert.ToDouble((double)(num6 + num8) / (double)num5 * 100.0), 2);
							if (num5 == 0)
							{
								num9 = 0.0;
							}
							text2 = text2 + "\"" + dataRow["AreaName"].ToString() + "\",";
							object obj2 = text3;
							text3 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num9,
								",\"all\":",
								num5,
								",\"lack\":",
								num7,
								"},"
							});
							flag = true;
						}
					}
					string text5 = string.Concat(new object[]
					{
						"{\"xdata\":[",
						this.Substring(text2),
						"],\"ydata\":[",
						this.Substring(text3),
						"],\"code\":\"",
						flag,
						"\"}"
					});
					context.Response.Write(text5.ToString());
				}
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00058338 File Offset: 0x00056538
		private void getSchoolAttendanceInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			bool flag = false;
			int num = 0;
			string value = context.Request.QueryString["columnId"].ToString();
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["webUrl"];
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
			{
				string text2 = "";
				string text3 = "";
				DateTime staTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
				DateTime endTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 23:59:59"));
				switch (num)
				{
				case 1:
				{
					int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num2 = ((num2 == 0) ? 6 : (num2 - 1));
					int num3 = -1 * num2;
					staTime = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00"));
					int num4 = Convert.ToInt32(DateTime.Now.DayOfWeek);
					num4 = ((num4 == 0) ? 7 : num4);
					num3 = 7 - num4;
					endTime = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59"));
					break;
				}
				case 2:
					staTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date;
					endTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date.AddMonths(1).AddSeconds(-1.0);
					break;
				}
				text = text.Replace("http://", "").Replace("https://", "").Replace("/", "");
				string domainName = DESEncrypt.Encrypt(text, "Xue@Yun%66");
				ECB.API.BLL.JC_Config jc_Config = new ECB.API.BLL.JC_Config();
				ECB.API.Model.JC_Config model = jc_Config.GetModel(Convert.ToInt32(value), domainName);
				string text4 = "";
				if (model != null && !string.IsNullOrEmpty(model.SchoolIds))
				{
					string[] array = model.SchoolIds.Split(new char[]
					{
						','
					});
					foreach (string str in array)
					{
						text4 = text4 + "'" + str + "',";
					}
					if (text4 != "")
					{
						text4 = text4.Substring(0, text4.Length - 1);
					}
					string text5 = "";
					string text6 = "";
					string text7 = "";
					DataTable dataTable = new ECB.API.BLL.BM_Areas().GetList("ColumnID IN (" + text4 + ")").Tables[0];
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable2 = new ECB.API.BLL.ecb_kq_class_student().getCountyAttend(dataRow["ColumnID"].ToString(), staTime, endTime).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							int num5 = this.isNull(dataTable2.Rows[0]["Lack"].ToString());
							int num6 = this.isNull(dataTable2.Rows[0]["Leave"].ToString());
							int num7 = this.isNull(dataTable2.Rows[0]["Late"].ToString());
							text2 = text2 + "\"" + dataRow["AreaName"].ToString() + "\",";
							text5 = text5 + num5 + ",";
							text6 = text6 + num6 + ",";
							text7 = text7 + num7 + ",";
							flag = true;
						}
					}
					text3 = text3 + "{\"name\":\"请假\",\"data\":[" + this.Substring(text6) + "]},";
					text3 = text3 + "{\"name\":\"迟到\",\"data\":[" + this.Substring(text7) + "]},";
					text3 = text3 + "{\"name\":\"缺卡\",\"data\":[" + this.Substring(text5) + "]}";
					string text8 = string.Concat(new object[]
					{
						"{\"xdata\":[",
						this.Substring(text2),
						"],\"ydata\":[",
						text3,
						"],\"code\":\"",
						flag,
						"\"}"
					});
					context.Response.Write(text8.ToString());
				}
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000588B8 File Offset: 0x00056AB8
		private void getStudentAttendanceHighcharts(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string s = context.Request.QueryString["timeType"];
			string text = context.Request.QueryString["gradeId"];
			int.TryParse(s, out num);
			actionResult.code = true;
			string text2 = "";
			string text3 = "";
			DateTime dateTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
			DateTime dateTime2 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd 23:59:59"));
			switch (num)
			{
			case 1:
			{
				int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
				num2 = ((num2 == 0) ? 6 : (num2 - 1));
				int num3 = -1 * num2;
				dateTime = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00"));
				int num4 = Convert.ToInt32(DateTime.Now.DayOfWeek);
				num4 = ((num4 == 0) ? 7 : num4);
				num3 = 7 - num4;
				dateTime2 = Convert.ToDateTime(DateTime.Now.AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59"));
				break;
			}
			case 2:
				dateTime = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date;
				dateTime2 = DateTime.Now.AddDays((double)(1 - DateTime.Now.Day)).Date.AddMonths(1).AddSeconds(-1.0);
				break;
			}
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(empty);
				if (model != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.SchoolColumnId + "'").Tables[0];
					if (dataTable.Rows.Count > 0 && dataTable.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
					{
						DataSet classkqInout = new ECB.API.BLL.api_kq_inout().getClasskqInout(dateTime, dateTime2, model.ID);
						DataTable dataTable2 = classkqInout.Tables[0];
						DataTable dataTable3 = classkqInout.Tables[1];
						DataTable dataTable4 = this.bll_ClassInfos.GetList(string.Concat(new object[]
						{
							"GradeId='",
							model.ID,
							"' and ClassTypeCode<>4 AND ID in (select ClassId from ecb_TimeTable where TermID='",
							model.TermID,
							"')"
						})).Tables[0];
						foreach (object obj in dataTable4.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							text2 = text2 + "\"" + dataRow["ClassName"].ToString() + "\",";
							int num5 = 0;
							int num6 = 0;
							int num7 = 0;
							int num8 = 0;
							int num9 = 0;
							if (dataTable2.Rows.Count > 0)
							{
								DataRow[] array = dataTable2.Select("ClassID='" + dataRow["ID"] + "'");
								if (array.Length > 0)
								{
									num5 += this.isNull(array.Length.ToString());
									num8 += this.isNull(dataTable2.Select("ClassID='" + dataRow["ID"] + "' and AttendanceStatus=1").Length.ToString());
									num7 += this.isNull(dataTable2.Select("ClassID='" + dataRow["ID"] + "' and AttendanceStatus=2").Length.ToString());
									num6 += this.isNull(dataTable2.Select("ClassID='" + dataRow["ID"] + "' and AttendanceStatus=3").Length.ToString());
									num9 += this.isNull(dataTable2.Select("ClassID='" + dataRow["ID"] + "' and AttendanceStatus=4").Length.ToString());
								}
							}
							if (dataTable3.Rows.Count > 0)
							{
								DataRow[] array2 = dataTable3.Select("ClassID='" + dataRow["ID"] + "'");
								if (array2.Length > 0)
								{
									num5 += this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "'").ToString());
									num8 += this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and ArriveMorning=1").ToString());
									num7 += this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and ArriveMorning=2").ToString());
									num6 += this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and ArriveMorning=3").ToString());
									num9 += this.isNull(dataTable3.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and ArriveMorning=4").ToString());
								}
							}
							object obj2 = text4;
							text4 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num8,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text5;
							text5 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num7,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text6;
							text6 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num6,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text7;
							text7 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num9,
								",\"all\":",
								num5,
								"},"
							});
						}
					}
					else
					{
						DataSet gradeAttend = new ECB.API.BLL.ecb_kq_class_student().getGradeAttend(dateTime, dateTime2, model.ID);
						DataTable dataTable5 = gradeAttend.Tables[0];
						DataTable dataTable6 = gradeAttend.Tables[1];
						DataTable dataTable4 = this.bll_ClassInfos.GetList(string.Concat(new object[]
						{
							"GradeId='",
							model.ID,
							"' and ClassTypeCode<>4 AND ID in (select ClassId from ecb_TimeTable where TermID='",
							model.TermID,
							"')"
						})).Tables[0];
						foreach (object obj3 in dataTable4.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							int num5 = 0;
							int num7 = 0;
							int num8 = 0;
							int num6 = 0;
							int num9 = 0;
							text2 = text2 + "\"" + dataRow["ClassName"].ToString() + "\",";
							if (dataTable5.Rows.Count > 0)
							{
								DataRow[] array3 = dataTable5.Select("ClassID='" + dataRow["ID"] + "'");
								if (array3.Length > 0)
								{
									num5 += this.isNull(dataTable5.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "'").ToString());
									num8 += this.isNull(dataTable5.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and InClassStatus=1").ToString());
									num7 += this.isNull(dataTable5.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and InClassStatus=2").ToString());
									num6 += this.isNull(dataTable5.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and InClassStatus=3").ToString());
									num9 += this.isNull(dataTable5.Compute("sum(_count)", "ClassID='" + dataRow["ID"] + "' and InClassStatus=4").ToString());
								}
							}
							if (dataTable6.Rows.Count > 0)
							{
								DataRow[] array4 = dataTable6.Select("ClassID='" + dataRow["ID"] + "'");
								if (array4.Length > 0)
								{
									num5 += this.isNull(array4[0]["ALL"].ToString());
									num8 += this.isNull(array4[0]["Late"].ToString());
									num7 += this.isNull(array4[0]["Lack"].ToString());
									num6 += this.isNull(array4[0]["Leave"].ToString());
									num9 += this.isNull(array4[0]["Normal"].ToString());
								}
							}
							object obj2 = text4;
							text4 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num8,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text5;
							text5 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num7,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text6;
							text6 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num6,
								",\"all\":",
								num5,
								"},"
							});
							obj2 = text7;
							text7 = string.Concat(new object[]
							{
								obj2,
								"{\"y\":",
								num9,
								",\"all\":",
								num5,
								"},"
							});
						}
					}
				}
			}
			text3 = text3 + "{\"type\":\"column\",\"name\":\"迟到\",\"data\":[" + this.Substring(text5) + "]},";
			text3 = text3 + "{\"type\":\"column\",\"name\":\"缺卡\",\"data\":[" + this.Substring(text4) + "]},";
			text3 = text3 + "{\"type\":\"column\",\"name\":\"请假\",\"data\":[" + this.Substring(text6) + "]},";
			text3 = text3 + "{\"type\":\"column\",\"name\":\"正常\",\"data\":[" + this.Substring(text7) + "]}";
			stringBuilder.Append(string.Concat(new string[]
			{
				"{\"xdata\":[",
				this.Substring(text2),
				"],\"ydata\":[",
				text3,
				"]}"
			}));
			actionResult.data = JsonConvert.SerializeObject(stringBuilder.ToString());
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00059620 File Offset: 0x00057820
		private void getFunctionRoomUtilization(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			actionResult.code = true;
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			int num = 0;
			int num2 = 0;
			string str = "";
			try
			{
				int num3;
				if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num3))
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num3);
					if (curTerm != null)
					{
						Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
						DataTable dataTable = this.bll_functionRoom.GetList("ColumnId='" + num3 + "'").Tables[0];
						DataTable dataTable2 = this.bllInterface.GetList("PlaceId,Weekday", "ecb_TimeTable ", string.Concat(new object[]
						{
							"PlaceId in (select PlaceId from ecb_FunctionRoom where ColumnId='",
							num3,
							"') AND TermID='",
							curTerm.ID,
							"' AND ColumnId='",
							num3,
							"'"
						})).Tables[0];
						DateTime dateTime = curTerm.BeginDate;
						DateTime dateTime2 = DateTime.Now;
						if (DateTime.Now >= curTerm.EndDate)
						{
							dateTime2 = curTerm.EndDate;
						}
						int num4 = Convert.ToInt32(curTerm.BeginDate.DayOfWeek);
						if (num4 == 0)
						{
							num4 = 7;
						}
						if (num4 != 1)
						{
							dateTime = dateTime.AddDays((double)(7 - num4 + 1));
						}
						int num5 = Convert.ToInt32(dateTime2.DayOfWeek);
						if (num5 == 0)
						{
							num5 = 7;
						}
						if (num5 != 7)
						{
							dateTime2 = dateTime2.AddDays((double)(-(double)num5));
						}
						TimeSpan timeSpan = new TimeSpan(dateTime.Ticks);
						TimeSpan ts = new TimeSpan(dateTime2.Ticks);
						int num6 = timeSpan.Subtract(ts).Duration().Days / 7;
						int num7 = 0;
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (num4 != 1)
							{
								for (int i = num4; i <= 7; i++)
								{
									if (!dictionary.ContainsKey(new Guid(dataRow["PlaceId"].ToString())))
									{
										dictionary.Add(new Guid(dataRow["PlaceId"].ToString()), dataTable2.Select(string.Concat(new object[]
										{
											"PlaceId='",
											dataRow["PlaceId"].ToString(),
											"' AND Weekday='",
											i,
											"'"
										})).Length);
									}
									else
									{
										Dictionary<Guid, int> dictionary2;
										Guid key;
										(dictionary2 = dictionary)[key = new Guid(dataRow["PlaceId"].ToString())] = dictionary2[key] + dataTable2.Select(string.Concat(new object[]
										{
											"PlaceId='",
											dataRow["PlaceId"].ToString(),
											"' AND Weekday='",
											i,
											"'"
										})).Length;
									}
								}
							}
							if (num5 != 7)
							{
								for (int i = num5; i >= 1; i--)
								{
									if (!dictionary.ContainsKey(new Guid(dataRow["PlaceId"].ToString())))
									{
										dictionary.Add(new Guid(dataRow["PlaceId"].ToString()), dataTable2.Select(string.Concat(new object[]
										{
											"PlaceId='",
											dataRow["PlaceId"].ToString(),
											"' AND Weekday='",
											i,
											"'"
										})).Length);
									}
									else
									{
										Dictionary<Guid, int> dictionary2;
										Guid key;
										(dictionary2 = dictionary)[key = new Guid(dataRow["PlaceId"].ToString())] = dictionary2[key] + dataTable2.Select(string.Concat(new object[]
										{
											"PlaceId='",
											dataRow["PlaceId"].ToString(),
											"' AND Weekday='",
											i,
											"'"
										})).Length;
									}
								}
							}
							if (!dictionary.ContainsKey(new Guid(dataRow["PlaceId"].ToString())))
							{
								if (dataTable2.Select("PlaceId='" + dataRow["PlaceId"].ToString() + "'").Length > 0)
								{
									dictionary.Add(new Guid(dataRow["PlaceId"].ToString()), dataTable2.Select("PlaceId='" + dataRow["PlaceId"].ToString() + "'").Length * num6);
								}
								else
								{
									dictionary.Add(new Guid(dataRow["PlaceId"].ToString()), 0);
								}
							}
							else if (dataTable2.Select("PlaceId='" + dataRow["PlaceId"].ToString() + "'").Length > 0)
							{
								Dictionary<Guid, int> dictionary2;
								Guid key;
								(dictionary2 = dictionary)[key = new Guid(dataRow["PlaceId"].ToString())] = dictionary2[key] + dataTable2.Select("PlaceId='" + dataRow["PlaceId"].ToString() + "'").Length * num6;
							}
							num7++;
						}
						DataTable dataTable3 = this.bllInterface.GetList(" COUNT(b.Id) _count,a.RoomName,a.PlaceId", "ecb_FunctionRoom a left join ecb_kq_class_student b on a.PlaceId=b.PlaceId and Status<>3  and SignTime<=GETDATE() AND SignTime>='" + curTerm.BeginDate + "' ", "a.ColumnId='" + num3 + "'  group by a.PlaceId,a.RoomName").Tables[0];
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							text2 = text2 + "\"" + dataRow["RoomName"].ToString() + "\",";
							text4 = text4 + Convert.ToInt32(dataRow["_count"].ToString()) + ",";
							num += Convert.ToInt32(dataRow["_count"].ToString());
							if (dictionary.ContainsKey(new Guid(dataRow["PlaceId"].ToString())))
							{
								if (Convert.ToInt32(dictionary[new Guid(dataRow["PlaceId"].ToString())]) != 0)
								{
									text5 = text5 + Math.Round(Convert.ToDecimal(dataRow["_count"].ToString()) * 100m / Convert.ToInt32(dictionary[new Guid(dataRow["PlaceId"].ToString())]), 2) + ",";
								}
								else
								{
									text5 += "0,";
								}
								num2 += Convert.ToInt32(dictionary[new Guid(dataRow["PlaceId"].ToString())]);
							}
							else
							{
								text5 += "0,";
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				str = ex.Message;
			}
			if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && !string.IsNullOrEmpty(text2) && num >= 0 && num2 > 0)
			{
				text3 = text3 + "{\"type\":\"column\",\"name\":\"使用次数\",\"yAxis\":1,\"data\":[" + this.Substring(text4) + "]},";
				text3 = text3 + "{\"type\":\"areaspline\",\"name\":\"使用率\",\"data\":[" + this.Substring(text5) + "],\"tooltip\":{\"valueSuffix\":\"%\"}}";
				stringBuilder.Append(string.Concat(new object[]
				{
					"{\"xdata\":[",
					this.Substring(text2),
					"],\"ydata\":[",
					text3,
					"],\"leijiCount\":",
					num,
					",\"leijiSum\":",
					Math.Round(Convert.ToDecimal(num * 100) / num2, 2),
					",\"code\":1}"
				}));
			}
			else
			{
				stringBuilder.Append("{\"xdata\":[],\"ydata\":[],\"code\":\"" + str + "\"}");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0005A060 File Offset: 0x00058260
		private void getKQList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["placeId"];
			string text3 = context.Request.QueryString["columnId"];
			Guid guid;
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text2) && Guid.TryParse(text2, out guid) && !string.IsNullOrEmpty(text3) && int.TryParse(text3, out schoolColumnId))
			{
				DateTime dateTime = DateTime.Now;
				DateTime dateTime2 = DateTime.Now;
				int num = (int)DateTime.Now.DayOfWeek;
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(schoolColumnId);
				if (curTerm != null)
				{
					DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"RecordId =(select TOP 1 ID from ecb_Record where TermId='",
						curTerm.ID,
						"') AND StaDate='",
						DateTime.Now.ToString("yyyy-MM-dd"),
						"' and EndDate is not null and Type=2"
					})).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						num = (int)Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek;
					}
					if (num == 0)
					{
						num = 7;
					}
					DataTable dataTable2 = new ECB.API.BLL.JC_TimetableConfig().GetList(string.Concat(new object[]
					{
						"TermID='",
						curTerm.ID,
						"' and Weekday=",
						num,
						" and ((CONVERT(nvarchar(100),(CONVERT(nvarchar(100),CONVERT(datetime,GETDATE()),23)+' '+CONVERT(nvarchar(100),StartTime,24)),120)<GETDATE()  and CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), EndTime, 24)), 120) > GETDATE()) or CONVERT(nvarchar(100), (CONVERT(nvarchar(100), CONVERT(datetime, GETDATE()), 23) + ' ' + CONVERT(nvarchar(100), StartTime, 24)), 120)>GETDATE())   ORDER BY Number"
					})).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						DateTime dateTime3 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["StartTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
						DateTime dateTime4 = Convert.ToDateTime(Convert.ToDateTime(dataTable2.Rows[0]["EndTime"].ToString()).ToString(DateTime.Now.ToString("yyyy-MM-dd") + " HH:mm"));
						dateTime = dateTime3;
						dateTime2 = dateTime4;
						int num2 = Convert.ToInt32(dataTable2.Rows[0]["Number"].ToString());
						DataTable dataTable3 = new Interface().GetList(" a.ID,StudentName,a.Photo,ISNULL(c.IsPass,0) as leave,case when ISNULL(b.Status,0)=0 then 3 else b.Status end as attendStatus", string.Concat(new object[]
						{
							" (select * from ecb_TimeTable_stu where  PlaceId='",
							guid,
							"' and Weekday='",
							num,
							"' and  Number='",
							num2,
							"')T  left join JC_StudentInfos a on a.ID=t.StudentId  left join ecb_kq_class_student b on a.ID=b.UserId   AND ClassNum='",
							num2,
							"'  and datediff(day,'",
							dateTime.ToString("yyyyMMdd"),
							"',b.SignTime)=0 and Status<>3 left join JC_Leaves c on a.ID=c.UserID and IsPass=1 and  BeginTime<='",
							dateTime,
							"' and EndTime>='",
							dateTime2,
							"'"
						}), " 1=1 ", " StudentName").Tables[0];
						actionResult.data = dataTable3;
						if (dataTable3.Rows.Count > 0)
						{
							actionResult.obj = dateTime2;
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
					context.Response.Write(JsonConvert.SerializeObject(actionResult));
				}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0005A468 File Offset: 0x00058668
		private void getExamKQList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["id"];
			DateTime now = DateTime.Now;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				this.model_ClassInfos = this.bll_ClassInfos.GetModel(empty);
				if (this.model_ClassInfos != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_ClassInfos.SchoolId));
					if (curTerm != null)
					{
						string schoolYear = curTerm.SchoolYear;
						DataTable dataTable = this.bllInterface.GetList(1, "*", "PKC_Tests", string.Concat(new object[]
						{
							"GradeId='",
							this.model_ClassInfos.GradeId,
							"' AND  TestStartDate<='",
							DateTime.Now,
							"' AND '",
							DateTime.Now,
							"' <=TestEndDate"
						}), "TestStartDate").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							Guid guid = new Guid(dataTable.Rows[0]["TestId"].ToString());
							Guid empty2 = Guid.Empty;
							ECB.API.Model.PKC_Tests model = new ECB.API.BLL.PKC_Tests().GetModel(guid);
							if (model != null)
							{
								DataTable dataTable2 = new ECB.API.BLL.PKC_Rooms().GetList(string.Concat(new object[]
								{
									"TestId='",
									model.TestId,
									"' AND ClassId='",
									this.model_ClassInfos.ID,
									"'"
								})).Tables[0];
								if (dataTable2.Rows.Count > 0)
								{
									empty2 = new Guid(dataTable2.Rows[0]["RoomId"].ToString());
									DataTable dataTable3 = this.bllInterface.GetList(1, "*", "PKC_Subjects", string.Concat(new object[]
									{
										" TestId ='",
										guid,
										"' AND StartTime<='",
										DateTime.Now.AddMinutes(30.0),
										"' AND '",
										DateTime.Now.AddMinutes(-10.0),
										"' <=EndTime AND SchoolYear='",
										schoolYear,
										"'"
									}), "StartTime").Tables[0];
									if (dataTable3.Rows.Count > 0)
									{
										string text2 = dataTable3.Rows[0]["SubjectCode"].ToString();
										DataTable dataTable4 = new Interface().GetList(" a.ID,StudentName,a.Photo,ISNULL(c.IsPass,0) as leave,case when ISNULL(b.Status,0)=0 then 3 else b.Status end as attendStatus", string.Concat(new object[]
										{
											"JC_StudentInfos a left join ecb_kq_exam b on a.ID=b.UserId  and SignInTime>='",
											Convert.ToDateTime(dataTable3.Rows[0]["StartTime"].ToString()).AddMinutes(-30.0),
											"' and SignInTime<='",
											Convert.ToDateTime(dataTable3.Rows[0]["EndTime"].ToString()).AddMinutes(10.0),
											"' and Status<>0 left join JC_Leaves c on a.ID=c.UserID and IsPass=1 and BeginTime<='",
											Convert.ToDateTime(dataTable3.Rows[0]["StartTime"].ToString()).AddMinutes(-30.0),
											"' and EndTime>='",
											Convert.ToDateTime(dataTable3.Rows[0]["EndTime"].ToString()),
											"'"
										}), string.Concat(new object[]
										{
											"  a.ID IN (select UserId from PKC_TestUsers where TestId='",
											guid,
											"' and RoomId= '",
											empty2,
											"')  "
										}), "StudentName").Tables[0];
										actionResult.data = dataTable4;
										if (dataTable4.Rows.Count > 0)
										{
											actionResult.code = true;
										}
										else
										{
											actionResult.code = false;
										}
									}
									else
									{
										actionResult.msg = "当前时间不存在科目考试！";
									}
								}
								else
								{
									actionResult.msg = "该班级不存在考场！";
								}
							}
							else
							{
								actionResult.msg = "考试不存在！";
							}
						}
						else
						{
							actionResult.msg = "该年级在当前时间不存在考试！";
						}
					}
					else
					{
						actionResult.msg = "学期有误！请检查";
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0005A9E8 File Offset: 0x00058BE8
		private void getAttendanceByFunctionRoom(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			DateTime now = DateTime.Now;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["number"];
			string text3 = context.Request.QueryString["week"];
			string s = context.Request.QueryString["columnId"];
			int num;
			int.TryParse(s, out num);
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out empty))
			{
				ECB.API.Model.ecb_FunctionRoom model = new ECB.API.BLL.ecb_FunctionRoom().GetModel(empty);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						string fldName = "a.*,b.StartTime,b.EndTime";
						string tbName = "ecb_TimeTable a left join JC_TimetableConfig b on a.TermID=b.TermID and a.Weekday=b.Weekday and a.Number=b.Number";
						string strWhere = string.Format("PlaceId='{0}' and a.Weekday={1} and a.Number={2} and a.TermID='{3}'", new object[]
						{
							empty,
							text3,
							text2,
							curTerm.ID
						});
						DataTable dataTable = GetRecordByPageOrder.GetModel(tbName, fldName, strWhere, null).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							actionResult.code = true;
							DateTime dateTime = Convert.ToDateTime(Convert.ToDateTime(dataTable.Rows[0]["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
							DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataTable.Rows[0]["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
							int num2 = 0;
							string a = "-1";
							DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + dataTable.Rows[0]["ColumnId"].ToString() + "'").Tables[0];
							if (dataTable2.Rows.Count > 0)
							{
								num2 = Convert.ToInt32(dataTable2.Rows[0]["StartPoint"].ToString());
								a = dataTable2.Rows[0]["IsContinuousSignOnce"].ToString();
							}
							if (a != "-1")
							{
								dateTime = dateTime.AddMinutes((double)(-(double)num2));
							}
							DataTable dataTable3 = new ECB.API.BLL.ecb_kq_class_student().GetList(0, string.Concat(new object[]
							{
								"PlaceId='",
								empty,
								"' AND SignTime >='",
								dateTime,
								"' AND SignTime <='",
								dateTime2,
								"' AND ClassNum='",
								text2,
								"' "
							}), "SignTime desc").Tables[0];
							if (dataTable3.Rows.Count > 0)
							{
								Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
								DataTable dataTable4 = this.bllStudent.GetListByClass(0, "ID,StudentName", new Guid(dataTable.Rows[0]["ClassId"].ToString())).Tables[0];
								attendanceInfo.All = dataTable4.Rows.Count;
								attendanceInfo.Actual = dataTable3.Rows.Count;
								attendanceInfo.Punctual = dataTable3.Select("Status='1'").Length;
								attendanceInfo.Late = dataTable3.Select("Status<>'1'").Length;
								attendanceInfo.Lack = attendanceInfo.All - attendanceInfo.Actual;
								attendanceInfo.Leave = new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
								{
									"ClassID='",
									dataTable.Rows[0]["ClassId"].ToString(),
									"' AND UserTypeCode=4 AND BeginTime<='",
									now,
									"' AND  EndTime>='",
									now,
									"' AND IsPass=1"
								}));
								actionResult.data = attendanceInfo;
							}
							else
							{
								Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
								attendanceInfo.All = this.bllStudent.GetRecordCount("ClassID='" + dataTable.Rows[0]["ClassId"].ToString() + "'");
								attendanceInfo.Leave = new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
								{
									"ClassID='",
									dataTable.Rows[0]["ClassId"].ToString(),
									"' AND UserTypeCode=4 AND BeginTime<='",
									now,
									"' AND  EndTime>='",
									now,
									"' AND IsPass=1"
								}));
								attendanceInfo.Actual = 0;
								attendanceInfo.Punctual = 0;
								attendanceInfo.Late = 0;
								attendanceInfo.Lack = attendanceInfo.All - attendanceInfo.Leave;
								actionResult.data = attendanceInfo;
							}
							List<string> list = new List<string>();
							if (dateTime.Day <= DateTime.Now.Day)
							{
								DataTable dataTable5 = this.bllStudent.GetList(string.Concat(new object[]
								{
									"ClassID='",
									dataTable.Rows[0]["ClassId"].ToString(),
									"' AND ID NOT IN (SELECT UserId FROM ecb_kq_class_student WHERE  PlaceId='",
									empty,
									"' and SignTime >='",
									dateTime,
									"' AND SignTime <='",
									dateTime2,
									"'  AND ClassNum='",
									text2,
									"')"
								})).Tables[0];
								foreach (object obj in dataTable5.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									list.Add(dataRow["StudentName"].ToString());
								}
							}
							actionResult.obj = list;
							List<string> list2 = new List<string>();
							if (dateTime.Day <= DateTime.Now.Day)
							{
								DataTable dataTable6 = this.bllStudent.GetList(string.Concat(new object[]
								{
									"ClassID='",
									dataTable.Rows[0]["ClassId"].ToString(),
									"' AND ID IN (SELECT UserId FROM ecb_kq_class_student WHERE  PlaceId='",
									empty,
									"' and SignTime >='",
									dateTime,
									"' AND SignTime <='",
									dateTime2,
									"' AND Status<>'1'  AND ClassNum='",
									text2,
									"')"
								})).Tables[0];
								foreach (object obj2 in dataTable6.Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									list2.Add(dataRow["StudentName"].ToString());
								}
							}
							actionResult.obj2 = list2;
							List<string> list3 = new List<string>();
							if (dateTime.Day <= DateTime.Now.Day)
							{
								DataTable dataTable7 = new ECB.API.BLL.JC_Leaves().GetList("a.ID,a.UserID,b.CName", string.Concat(new object[]
								{
									"ClassID='",
									dataTable.Rows[0]["ClassId"].ToString(),
									"' AND UserTypeCode=4 AND BeginTime<='",
									now,
									"' AND  EndTime>='",
									now,
									"' AND IsPass=1"
								})).Tables[0];
								foreach (object obj3 in dataTable7.Rows)
								{
									DataRow dataRow = (DataRow)obj3;
									list3.Add(dataRow["CName"].ToString());
								}
							}
							actionResult.obj3 = list3;
							DataTable dataTable8 = this.bll_TimeTable.GetList(1, string.Concat(new object[]
							{
								"TermID='",
								curTerm.ID,
								"' AND ClassID='",
								dataTable.Rows[0]["ClassId"].ToString(),
								"' AND Weekday='",
								text3,
								"' And Number=",
								text2
							}), "Number").Tables[0];
							if (dataTable8.Rows.Count > 0)
							{
								string g = dataTable8.Rows[0]["TeacherId"].ToString();
								ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(g));
								if (model2 != null)
								{
									DataTable dataTable9 = new ECB.API.BLL.ecb_kq_class_teacher().GetList(string.Concat(new object[]
									{
										"ClassId='",
										dataTable.Rows[0]["ClassId"].ToString(),
										"' and Status<>3 and SignTime >='",
										dateTime,
										"' AND SignTime <='",
										dateTime2,
										"'  AND ClassNum='",
										text2,
										"'"
									})).Tables[0];
									if (dataTable9.Rows.Count > 0)
									{
										Teachers teachers = new Teachers();
										ECB.API.Model.UserInfos_Summarys model3 = new ECB.API.BLL.UserInfos_Summarys().GetModel(model2.UserId);
										if (model3 != null)
										{
											teachers.UserSummary = model3.UserSummary;
										}
										teachers.photo = model2.Photo;
										teachers.teacherName = model2.CName;
										if (dataTable9.Rows[0]["IsSubstitute"].ToString() == "1")
										{
											teachers.ClassStatus = "代课";
											actionResult.obj1 = teachers;
										}
										else if (dataTable9.Rows[0]["Status"].ToString() == "1")
										{
											teachers.ClassStatus = "准时";
											actionResult.obj1 = teachers;
										}
										else
										{
											teachers.ClassStatus = "迟到";
											actionResult.obj1 = teachers;
										}
									}
									else
									{
										Teachers teachers = new Teachers();
										if (model2 != null)
										{
											ECB.API.Model.UserInfos_Summarys model3 = new ECB.API.BLL.UserInfos_Summarys().GetModel(model2.UserId);
											if (model3 != null)
											{
												teachers.UserSummary = model3.UserSummary;
											}
											teachers.photo = model2.Photo;
											teachers.teacherName = model2.CName;
										}
										teachers.ClassStatus = "缺卡";
										actionResult.obj1 = teachers;
									}
								}
							}
						}
						else
						{
							actionResult.code = false;
							actionResult.msg = "课表数据有误";
						}
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "学期有误";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "功能室Id有误";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0005B6C8 File Offset: 0x000598C8
		private void getTeacherAttendanceStatic(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			int num;
			if (int.TryParse(context.Request.QueryString["columnId"], out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				actionResult.obj1 = new ECB.API.BLL.UserInfos().GetCountByStr("ColumnId=" + num);
				DataTable dataTable = new ECB.API.BLL.ecb_kq_class_teacher().getTeacherSubjectAttendStatic(num).Tables[0];
				Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
				attendanceInfo.All = dataTable.Rows.Count;
				attendanceInfo.Punctual = dataTable.Select("Status=1").Length;
				attendanceInfo.Late = dataTable.Select("Status=2").Length;
				attendanceInfo.Lack = dataTable.Select("Status=3").Length;
				attendanceInfo.Actual = attendanceInfo.Punctual + attendanceInfo.Late;
				actionResult.data = attendanceInfo;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
					DateTime t2 = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
					if (t < DateTime.Now && DateTime.Now < t2)
					{
						actionResult.obj = new Attendance.AttendanceInfo
						{
							All = dataTable.Select("ClassNum=" + dataRow["ClassNum"]).Length,
							Punctual = dataTable.Select("Status=1 and ClassNum=" + dataRow["ClassNum"]).Length,
							Late = dataTable.Select("Status=2 and ClassNum=" + dataRow["ClassNum"]).Length,
							Lack = dataTable.Select("Status=3 and ClassNum=" + dataRow["ClassNum"]).Length
						};
						actionResult.obj2 = dataRow["ClassNum"];
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0005B9E0 File Offset: 0x00059BE0
		private void getTeacherAttendanceHighcharts(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			int columnId = 0;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["gradeId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			string text2 = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out columnId);
			}
			actionResult.code = true;
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string text6 = "";
			string text7 = "";
			string text8 = "";
			DataTable dataTable = new ECB.API.BLL.ecb_kq_class_teacher().getTeacherSubjectAttend(columnId, empty).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				string b = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text9 = dataRow["date"].ToString();
					if (text9 != b)
					{
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						int num4 = 0;
						text3 = text3 + "\"" + Convert.ToDateTime(text9).ToString("MM-dd") + "\",";
						int num5 = this.isNull(dataTable.Compute("sum(count)", "date='" + text9 + "'").ToString());
						DataRow[] array = dataTable.Select("date='" + text9 + "' and Status=3");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["count"].ToString()))
						{
							num2 = int.Parse(array[0]["count"].ToString());
						}
						DataRow[] array2 = dataTable.Select("date='" + text9 + "' and Status=2");
						if (array2.Length > 0 && !string.IsNullOrEmpty(array2[0]["count"].ToString()))
						{
							num = int.Parse(array2[0]["count"].ToString());
						}
						DataRow[] array3 = dataTable.Select("date='" + text9 + "' and Status=1");
						if (array3.Length > 0 && !string.IsNullOrEmpty(array3[0]["count"].ToString()))
						{
							num4 = int.Parse(array3[0]["count"].ToString());
						}
						object obj2 = text5;
						text5 = string.Concat(new object[]
						{
							obj2,
							"{\"y\":",
							num2,
							",\"all\":",
							num5,
							",\"date\":\"",
							text9,
							"\"},"
						});
						obj2 = text6;
						text6 = string.Concat(new object[]
						{
							obj2,
							"{\"y\":",
							num,
							",\"all\":",
							num5,
							",\"date\":\"",
							text9,
							"\"},"
						});
						obj2 = text7;
						text7 = string.Concat(new object[]
						{
							obj2,
							"{\"y\":",
							num3,
							",\"all\":",
							num5,
							",\"date\":\"",
							text9,
							"\"},"
						});
						obj2 = text8;
						text8 = string.Concat(new object[]
						{
							obj2,
							"{\"y\":",
							num4,
							",\"all\":",
							num5,
							",\"date\":\"",
							text9,
							"\"},"
						});
						b = text9;
					}
				}
			}
			text4 = text4 + "{\"type\":\"column\",\"name\":\"缺卡\",\"data\":[" + this.Substring(text5) + "]},";
			text4 = text4 + "{\"type\":\"column\",\"name\":\"迟到\",\"data\":[" + this.Substring(text6) + "]},";
			text4 = text4 + "{\"type\":\"column\",\"name\":\"正常\",\"data\":[" + this.Substring(text8) + "]}";
			stringBuilder.Append(string.Concat(new string[]
			{
				"{\"xdata\":[",
				this.Substring(text3),
				"],\"ydata\":[",
				text4,
				"]}"
			}));
			actionResult.data = JsonConvert.SerializeObject(stringBuilder.ToString());
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0005BF10 File Offset: 0x0005A110
		private void getTeacherAttendanceInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			Guid empty = Guid.Empty;
			int columnId = 0;
			ActionResult actionResult = new ActionResult();
			DateTime dateTime = DateTime.TryParse(context.Request.QueryString["date"], out dateTime) ? dateTime : DateTime.Now;
			string text = context.Request.QueryString["gradeId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			string text2 = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out columnId);
			}
			DataTable dataTable = new ECB.API.BLL.ecb_kq_class_teacher().getTeacherSubjectAttendDetail(columnId, empty, dateTime).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				string a = "";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (a == "")
					{
						stringBuilder.Append("<div class='kejie'> <div class='classNum'>第" + dataRow["ClassNum"].ToString() + "节：</div>");
						DataRow[] array = dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=3");
						if (array.Length > 0)
						{
							stringBuilder.Append(" <div class='fl type lack'>缺勤</div> <div class='fl teaName'>");
							foreach (DataRow dataRow2 in array)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<span class='fl' style='margin-right: 42px;    display: block;'> ",
									dataRow2["TName"].ToString(),
									" 、<span style='color:#888888;'>",
									dataRow2["Name"].ToString(),
									"</span></span>"
								}));
							}
							stringBuilder.Append(" </div>");
						}
						DataRow[] array3 = dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=2");
						if (dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=2").Length > 0)
						{
							stringBuilder.Append(" <div class='fl type late'>迟到</div> <div class='fl teaName'>");
							foreach (DataRow dataRow3 in array3)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<span class='fl' style='margin-right: 42px;    display: block;'> ",
									dataRow3["TName"].ToString(),
									" 、<span style='color:#888888;'>",
									dataRow3["Name"].ToString(),
									"</span></span>"
								}));
							}
							stringBuilder.Append(" </div>");
						}
					}
					else if (a != dataRow["ClassNum"].ToString())
					{
						stringBuilder.Append("</div>");
						stringBuilder.Append("<div class='kejie'> <div class='classNum'>第" + dataRow["ClassNum"].ToString() + "节：</div>");
						DataRow[] array = dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=3");
						if (array.Length > 0)
						{
							stringBuilder.Append(" <div class='fl type lack'>缺勤</div> <div class='fl teaName'>");
							foreach (DataRow dataRow2 in array)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<span class='fl' style='margin-right: 42px;    display: block;'> ",
									dataRow2["TName"].ToString(),
									" 、<span style='color:#888888;'>",
									dataRow2["Name"].ToString(),
									"</span></span>"
								}));
							}
							stringBuilder.Append(" </div>");
						}
						DataRow[] array3 = dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=2");
						if (dataTable.Select("ClassNum='" + dataRow["ClassNum"] + "' AND Status=2").Length > 0)
						{
							stringBuilder.Append(" <div class='fl type late'>迟到</div> <div class='fl teaName'>");
							foreach (DataRow dataRow3 in array3)
							{
								stringBuilder.Append(string.Concat(new string[]
								{
									"<span class='fl' style='margin-right: 42px;    display: block;'> ",
									dataRow3["TName"].ToString(),
									" 、<span style='color:#888888;'>",
									dataRow3["Name"].ToString(),
									"</span></span>"
								}));
							}
							stringBuilder.Append(" </div>");
						}
					}
					a = dataRow["ClassNum"].ToString();
				}
				stringBuilder.Append(" </div>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0005C4CC File Offset: 0x0005A6CC
		private void getWarnInfo(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = "";
			string text3 = "";
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					Attendance.AttendanceInfo attendanceInfo = new Attendance.AttendanceInfo();
					DataTable dataTable = this.bll_ClassInfos.GetList("GradeId in (select  ID from JC_GradeInfos where TermID='" + curTerm.ID + "')").Tables[0];
					DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId=" + num).Tables[0];
					if (dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["IsArriveSchoolAttendance_stu"].ToString() == "1")
					{
						DataTable dataTable3 = new ECB.API.BLL.api_kq_inout().getSchoolkqInout_ToDay(DateTime.Now, num, 2).Tables[0];
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (dataTable3.Select("AttendanceStatus=2 and ClassID='" + dataRow["ID"] + "'").Length > 10)
							{
								text2 = text2 + "<li><span>" + dataRow["ClassName"].ToString() + "迟到学生超过10人，请予关注！</span></li>";
							}
							if (dataTable3.Select("AttendanceStatus=3 and ClassID='" + dataRow["ID"] + "'").Length > 10)
							{
								text2 = text2 + "<li><span>" + dataRow["ClassName"].ToString() + "请病假学生超过10人，请予关注！</span></li>";
							}
						}
					}
					else
					{
						DataTable dataTable4 = new ECB.API.BLL.ecb_kq_class_student().getSchoolAttend_ToDay(DateTime.Now, num, 2).Tables[0];
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							if (this.isNull(dataTable4.Compute("sum(_count)", "InClassStatus=2 and ClassID='" + dataRow["ID"] + "'").ToString()) > 10)
							{
								text2 = text2 + "<li><span>" + dataRow["ClassName"].ToString() + "迟到学生超过10人，请予关注！</span></li>";
							}
							if (this.isNull(dataTable4.Compute("sum(_count)", "InClassStatus=3 and ClassID='" + dataRow["ID"] + "'").ToString()) > 10)
							{
								text2 = text2 + "<li><span>" + dataRow["ClassName"].ToString() + "请病假学生超过10人，请予关注！</span></li>";
							}
						}
					}
					actionResult.data = text2;
					DataTable dataTable5 = new ECB.API.BLL.ecb_kq_class_teacher().getTeacherSubjectAttendStatic(num, 0).Tables[0];
					foreach (object obj3 in dataTable5.Rows)
					{
						DataRow dataRow2 = (DataRow)obj3;
						if (dataRow2["Status"].ToString() == "3")
						{
							object obj4 = text3;
							text3 = string.Concat(new object[]
							{
								obj4,
								"<li><span>",
								dataRow2["ClassName"].ToString(),
								"  ",
								dataRow2["CName"],
								"老师第",
								dataRow2["ClassNum"].ToString(),
								"节课 缺勤，请予关注！</span></li>"
							});
						}
						else if (dataRow2["Status"].ToString() == "2")
						{
							object obj4 = text3;
							text3 = string.Concat(new object[]
							{
								obj4,
								"<li><span>",
								dataRow2["ClassName"].ToString(),
								"  ",
								dataRow2["CName"],
								"老师第",
								dataRow2["ClassNum"].ToString(),
								"节课 迟到",
								dataRow2["miCount"],
								"分钟，请予关注！</span></li>"
							});
						}
					}
					actionResult.obj = text3;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0005CA88 File Offset: 0x0005AC88
		public string Substring(string _text)
		{
			string text = _text;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0005CABC File Offset: 0x0005ACBC
		public int isNull(string value)
		{
			int result = 0;
			if (!string.IsNullOrEmpty(value))
			{
				result = Convert.ToInt32(value);
			}
			return result;
		}

		// Token: 0x040001AD RID: 429
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x040001AE RID: 430
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x040001AF RID: 431
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040001B0 RID: 432
		private ECB.API.Model.aspnet_Membership model_Membership;

		// Token: 0x040001B1 RID: 433
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x040001B2 RID: 434
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x040001B3 RID: 435
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x040001B4 RID: 436
		private ECB.API.Model.JC_StudentInfos modelStudent;

		// Token: 0x040001B5 RID: 437
		private Interface bllInterface = new Interface();

		// Token: 0x040001B6 RID: 438
		private ECB.API.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x040001B7 RID: 439
		private ECB.API.BLL.ecb_TimeTable bll_TimeTable = new ECB.API.BLL.ecb_TimeTable();

		// Token: 0x040001B8 RID: 440
		private ECB.API.BLL.JC_Subjects bll_Subject = new ECB.API.BLL.JC_Subjects();

		// Token: 0x040001B9 RID: 441
		private ECB.API.BLL.ecb_FunctionRoom bll_functionRoom = new ECB.API.BLL.ecb_FunctionRoom();

		// Token: 0x040001BA RID: 442
		private ECB.API.Model.ecb_FunctionRoom model_functionRoom = new ECB.API.Model.ecb_FunctionRoom();

		// Token: 0x02000062 RID: 98
		public class AttendanceInfo
		{
			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000414 RID: 1044 RVA: 0x0005CB7C File Offset: 0x0005AD7C
			// (set) Token: 0x06000415 RID: 1045 RVA: 0x0005CB93 File Offset: 0x0005AD93
			public int All { get; set; }

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000416 RID: 1046 RVA: 0x0005CB9C File Offset: 0x0005AD9C
			// (set) Token: 0x06000417 RID: 1047 RVA: 0x0005CBB3 File Offset: 0x0005ADB3
			public int Actual { get; set; }

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000418 RID: 1048 RVA: 0x0005CBBC File Offset: 0x0005ADBC
			// (set) Token: 0x06000419 RID: 1049 RVA: 0x0005CBD3 File Offset: 0x0005ADD3
			public int Punctual { get; set; }

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x0005CBDC File Offset: 0x0005ADDC
			// (set) Token: 0x0600041B RID: 1051 RVA: 0x0005CBF3 File Offset: 0x0005ADF3
			public int Late { get; set; }

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x0600041C RID: 1052 RVA: 0x0005CBFC File Offset: 0x0005ADFC
			// (set) Token: 0x0600041D RID: 1053 RVA: 0x0005CC13 File Offset: 0x0005AE13
			public int Lack { get; set; }

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x0600041E RID: 1054 RVA: 0x0005CC1C File Offset: 0x0005AE1C
			// (set) Token: 0x0600041F RID: 1055 RVA: 0x0005CC33 File Offset: 0x0005AE33
			public int Leave { get; set; }

			// Token: 0x040001BB RID: 443
			public DataTable AllList = new DataTable();

			// Token: 0x040001BC RID: 444
			public DataTable LateList = new DataTable();

			// Token: 0x040001BD RID: 445
			public DataTable LackList = new DataTable();

			// Token: 0x040001BE RID: 446
			public DataTable LeaveList = new DataTable();
		}
	}
}
