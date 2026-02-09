using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000089 RID: 137
	public class ZouBan
	{
		// Token: 0x06000541 RID: 1345 RVA: 0x0008073C File Offset: 0x0007E93C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getTswkSubjectList"))
				{
					if (!(text2 == "getAttendanceInfo"))
					{
						if (!(text2 == "getThreeSubjectList"))
						{
							if (!(text2 == "getCurrentSubject"))
							{
								if (text2 == "submitKQ")
								{
									this.submitKQ(context);
								}
							}
							else
							{
								this.getCurrentSubject(context);
							}
						}
						else
						{
							this.getThreeSubjectList(context);
						}
					}
					else
					{
						this.getAttendanceInfo(context);
					}
				}
				else
				{
					this.getTswkSubjectList(context);
				}
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000807DC File Offset: 0x0007E9DC
		private void getTswkSubjectList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Dictionary<int, List<Timetable>> dictionary = new Dictionary<int, List<Timetable>>();
			List<Timetable> list = new List<Timetable>();
			List<string> list2 = new List<string>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["date"];
			DateTime dateTime = DateTime.Now.AddDays((double)(1 - Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))));
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			Guid guid = Guid.Empty;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelStudent = this.bllStudent.GetModel(id);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						DataTable maxNumberTimeTableConfig = this.bll_TimeTable_stu.GetMaxNumberTimeTableConfig(this.modelStudent.ID, guid, "");
						foreach (object obj in maxNumberTimeTableConfig.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
							{
								list2.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())) + "-" + string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString())));
							}
						}
						actionResult.listTimes = list2;
						int num = Convert.ToInt32(dateTime.DayOfWeek);
						num = ((num == 0) ? 6 : (num - 1));
						int num2 = -1 * num;
						DateTime dateTime2 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 00:00:00"));
						int num3 = Convert.ToInt32(dateTime.DayOfWeek);
						num3 = ((num3 == 0) ? 7 : num3);
						num2 = 7 - num3;
						DateTime dateTime3 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 23:59:59"));
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime2,
							"' AND StaDate<='",
							dateTime3,
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DataTable studentTimetable = this.bll_TimeTable_stu.GetStudentTimetable(this.modelStudent.ColumnId.Value, this.modelStudent.ID.ToString());
						if (studentTimetable.Rows.Count > 0)
						{
							for (int i = 1; i <= 7; i++)
							{
								DataRow[] array = studentTimetable.Select("Weekday='" + i + "'");
								if (dataTable.Rows.Count > 0)
								{
									DataRow[] array2 = dataTable.Select("StaDate='" + dateTime.AddDays((double)(i - 1)).ToString("yyyy-MM-dd") + "'");
									if (array2.Length > 0 && !string.IsNullOrEmpty(array2[0]["EndDate"].ToString()))
									{
										array = studentTimetable.Select("Weekday='" + (int)((Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek) + "'");
									}
								}
								if (array.Length > 0)
								{
									list = new List<Timetable>();
									foreach (DataRow dataRow in array)
									{
										Timetable timetable = new Timetable();
										timetable.subjectName = dataRow["SubjectName"].ToString();
										timetable.teacherName = "";
										if (!string.IsNullOrEmpty(dataRow["UpTime"].ToString()))
										{
											timetable.startTime = Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString("yyyy-MM-dd HH:mm");
										}
										if (!string.IsNullOrEmpty(dataRow["DnTime"].ToString()))
										{
											timetable.endTime = Convert.ToDateTime(dataRow["DnTime"].ToString()).ToString("yyyy-MM-dd HH:mm");
										}
										timetable.number = Convert.ToInt32(dataRow["Class"].ToString());
										timetable.week = i;
										timetable.className = dataRow["ClassName"].ToString();
										list.Add(timetable);
									}
									dictionary.Add(i, list);
								}
							}
							actionResult.data = dictionary;
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00080E1C File Offset: 0x0007F01C
		private void getAttendanceInfo(HttpContext context)
		{
			Guid empty = Guid.Empty;
			Guid guid = Guid.Empty;
			DateTime dateTime = DateTime.Now;
			DateTime t = DateTime.Now;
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
					DateTime.TryParse(text3, out t);
				}
				dateTime = Convert.ToDateTime(dateTime.ToString("yyyy-MM-dd"));
				t = Convert.ToDateTime(t.ToString("yyyy-MM-dd"));
				DateTime dateTime2 = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd"));
				this.modelStudent = this.bllStudent.GetModel(empty);
				if (this.modelStudent != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelStudent.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						int num = 0;
						string a = "-1";
						DataTable dataTable = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + this.modelStudent.ColumnId + "'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							num = Convert.ToInt32(dataTable.Rows[0]["StartPoint"].ToString());
							a = dataTable.Rows[0]["IsContinuousSignOnce"].ToString();
						}
						DataTable studentTimetable = this.bll_TimeTable_stu.GetStudentTimetable(this.modelStudent.ColumnId.Value, this.modelStudent.ID.ToString());
						int num2 = Convert.ToInt32(dateTime.DayOfWeek);
						num2 = ((num2 == 0) ? 6 : (num2 - 1));
						int num3 = -1 * num2;
						DateTime dateTime3 = Convert.ToDateTime(dateTime.AddDays((double)num3).ToString("yyyy-MM-dd 00:00:00"));
						int num4 = Convert.ToInt32(dateTime.DayOfWeek);
						num4 = ((num4 == 0) ? 7 : num4);
						num3 = 7 - num4;
						DateTime dateTime4 = Convert.ToDateTime(dateTime.AddDays((double)num3).ToString("yyyy-MM-dd 23:59:59"));
						DataTable dataTable2 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime3,
							"' AND StaDate<='",
							dateTime4,
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DateTime t2 = dateTime;
						while (t2 <= t)
						{
							int num5 = 1;
							int num6 = Convert.ToInt32(t2.DayOfWeek);
							if (num6 == 0)
							{
								num6 = 7;
							}
							DataRow[] array = studentTimetable.Select("Weekday='" + num6 + "'");
							if (dataTable2.Rows.Count > 0)
							{
								DataRow[] array2 = dataTable2.Select("StaDate='" + t2.ToString("yyyy-MM-dd") + "'");
								if (array2.Length > 0 && !string.IsNullOrEmpty(array2[0]["EndDate"].ToString()))
								{
									array = studentTimetable.Select("Weekday='" + (int)((Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek) + "'");
								}
							}
							if (array.Length > 0)
							{
								string text4 = t2.ToString("yyyy-MM-dd");
								Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
								Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
								foreach (DataRow dataRow in array)
								{
									string text5 = Convert.ToDateTime(dataRow["UpTime"].ToString()).ToString(text4 + " HH:mm:ss");
									string text6 = Convert.ToDateTime(dataRow["DnTime"].ToString()).ToString(text4 + " HH:mm:ss");
									if (Convert.ToDateTime(text5) < DateTime.Now)
									{
										int num7 = Convert.ToInt32(dataRow["Class"].ToString());
										if (a != "-1")
										{
											text5 = Convert.ToDateTime(text5).AddMinutes((double)(-(double)num)).ToString("yyyy-MM-dd HH:mm:ss");
										}
										DataTable dataTable3 = new ECB.API.BLL.ecb_kq_class_student().GetList(string.Concat(new object[]
										{
											"ClassId='",
											this.modelStudent.ClassID,
											"' and UserId='",
											this.modelStudent.ID,
											"' and SignTime >='",
											text5,
											"' AND SignTime <='",
											text6,
											"'  AND ClassNum='",
											dataRow["Class"].ToString(),
											"'"
										})).Tables[0];
										if (dataTable3.Rows.Count > 0)
										{
											if (dataTable3.Rows[0]["Status"].ToString() == "1")
											{
												dictionary3.Add(num7.ToString(), "正常");
											}
											else
											{
												dictionary3.Add(num7.ToString(), "迟到");
											}
											dictionary4.Add(num7.ToString(), DateTime.Parse(dataTable3.Rows[0]["SignTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"));
										}
										else if (new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
										{
											"UserID='",
											this.modelStudent.ID,
											"' AND BeginTime<='",
											text5,
											"' AND EndTime >='",
											text6,
											"'"
										})) > 0)
										{
											dictionary3.Add(num7.ToString(), "请假");
											dictionary4.Add(num7.ToString(), "");
										}
										else
										{
											dictionary3.Add(num7.ToString(), "缺卡");
											dictionary4.Add(num7.ToString(), "");
										}
										if (num5 == 1)
										{
											DataTable dataTable4 = new ECB.API.BLL.ecb_kq_class_student().GetList(string.Concat(new object[]
											{
												"ClassId='",
												this.modelStudent.ClassID,
												"' and UserId='",
												this.modelStudent.ID,
												"' and SignTime >='",
												t2.ToString("yyyy-MM-dd"),
												"' AND SignTime <='",
												t2.ToString("yyyy-MM-dd 23:59:59"),
												"'"
											})).Tables[0];
											if (dataTable4.Rows.Count <= 0 && new ECB.API.BLL.JC_Leaves().GetRecordCount(string.Concat(new object[]
											{
												"UserID='",
												this.modelStudent.ID,
												"' AND BeginTime<='",
												t2.ToString("yyyy-MM-dd"),
												"' AND EndTime >='",
												t2.ToString("yyyy-MM-dd 23:59:59"),
												"'"
											})) > 0)
											{
												list.Add("请假");
											}
											else if (dataTable4.Rows.Count <= 0)
											{
												list.Add("缺卡");
											}
											else if (dataTable4.Rows.Count > 0)
											{
												if (dataTable4.Rows[0]["ClassNum"].ToString() == "1" && dataTable4.Rows[0]["Status"].ToString() == "1")
												{
													list.Add("正常");
												}
												else
												{
													list.Add("迟到");
												}
											}
										}
										num5++;
									}
								}
								if (dictionary3.Count > 0)
								{
									dictionary.Add(text4, dictionary3);
									dictionary2.Add(text4, dictionary4);
								}
							}
							t2 = t2.AddDays(1.0);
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

		// Token: 0x06000544 RID: 1348 RVA: 0x00081890 File Offset: 0x0007FA90
		private void getThreeSubjectList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<List<Timetable>> list = new List<List<Timetable>>();
			string text = context.Request.QueryString["id"];
			Guid guid = Guid.Empty;
			int num = 0;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelPlace = this.bllPlace.GetModel(id);
				if (this.modelPlace != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelPlace.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList("Type=2 AND RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='" + guid + "')").Tables[0];
						int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
						DataRow[] array = dataTable.Select("StaDate='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
						{
							num2 = Convert.ToInt32(Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek);
						}
						int num3 = Convert.ToInt32(DateTime.Now.AddDays(1.0).DayOfWeek);
						array = dataTable.Select("StaDate='" + DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd") + "'");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
						{
							num3 = Convert.ToInt32(Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek);
						}
						int num4 = Convert.ToInt32(DateTime.Now.AddDays(2.0).DayOfWeek);
						array = dataTable.Select("StaDate='" + DateTime.Now.AddDays(2.0).ToString("yyyy-MM-dd") + "'");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
						{
							num4 = Convert.ToInt32(Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek);
						}
						List<int> list2 = new List<int>
						{
							(num2 == 0) ? 7 : num2,
							(num3 == 0) ? 7 : num3,
							(num4 == 0) ? 7 : num4
						};
						List<string> list3 = new List<string>();
						List<int> list4 = new List<int>();
						DataTable maxNumberTimeTableConfig = this.bll_TimeTable_stu.GetMaxNumberTimeTableConfig(this.modelPlace.Id, guid, string.Concat(new object[]
						{
							" a.Weekday in (",
							num2,
							",",
							num3,
							",",
							num4,
							")"
						}));
						foreach (object obj in maxNumberTimeTableConfig.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()))
							{
								list3.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())));
								list4.Add(Convert.ToInt32(dataRow["Number"].ToString()));
							}
						}
						actionResult.listTimes = list3;
						actionResult.listNum = list4;
						for (int i = 0; i < list2.Count; i++)
						{
							List<Timetable> list5 = new List<Timetable>();
							DataTable timeTableByWeek = this.bll_TimeTable_stu.GetTimeTableByWeek(this.modelPlace.Id, guid, list2[i]);
							if (dataTable.Rows.Count > 0)
							{
								array = dataTable.Select("StaDate='" + DateTime.Now.AddDays((double)i).ToString("yyyy-MM-dd") + "'");
								if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
								{
									timeTableByWeek = this.bll_TimeTable_stu.GetTimeTableByWeek(this.modelPlace.Id, guid, (int)((Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek));
								}
							}
							foreach (object obj2 in timeTableByWeek.Rows)
							{
								DataRow dataRow = (DataRow)obj2;
								Timetable timetable = new Timetable();
								string text2 = dataRow["SubjectNo"].ToString();
								if (!string.IsNullOrEmpty(text2))
								{
									DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=28 AND DictValue ='" + text2 + "'").Tables[0];
									if (dataTable2.Rows.Count > 0 && dataTable2 != null)
									{
										timetable.subjectName = dataTable2.Rows[0]["DictText"].ToString();
									}
									DataTable dataTable3 = this.bll_Subject.GetList(string.Concat(new object[]
									{
										"TermID='",
										guid,
										"' AND ClassID='",
										dataRow["ClassId"],
										"' AND SubjectCode='",
										text2,
										"' AND StatusCode=1"
									})).Tables[0];
									if (dataTable3.Rows.Count > 0 && dataTable3 != null)
									{
										timetable.teacherName = dataTable3.Rows[0]["TName"].ToString();
									}
									if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()))
									{
										timetable.startTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
									}
									if (!string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
									{
										timetable.endTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
									}
									timetable.week = Convert.ToInt32(dataRow["Weekday"]);
									timetable.number = Convert.ToInt32(dataRow["Number"]);
									if (Convert.ToInt32(dataRow["Number"]) > num)
									{
										num = Convert.ToInt32(dataRow["Number"]);
									}
									list5.Add(timetable);
								}
							}
							list.Add(list5);
						}
						actionResult.maxLenght = num;
						actionResult.data = list;
						if (list.Count > 0)
						{
							actionResult.code = true;
						}
						else
						{
							actionResult.code = false;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00082174 File Offset: 0x00080374
		private void getCurrentSubject(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid guid = Guid.Empty;
			DateTime now = DateTime.Now;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				this.modelPlace = this.bllPlace.GetModel(id);
				if (this.modelPlace != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelPlace.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						int week = (Convert.ToInt32(now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(now.DayOfWeek);
						DataTable timeTableByWeek = this.bll_TimeTable_stu.GetTimeTableByWeek(this.modelPlace.Id, guid, week);
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate='",
							DateTime.Now.ToString("yyyy-MM-dd"),
							"'  AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataRow[] array = dataTable.Select("StaDate='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
							if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
							{
								timeTableByWeek = this.bll_TimeTable_stu.GetTimeTableByWeek(this.modelPlace.Id, guid, (int)((Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek));
							}
						}
						if (timeTableByWeek.Rows.Count > 0 && timeTableByWeek != null)
						{
							foreach (object obj in timeTableByWeek.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								DateTime dateTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
								DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
								if (dateTime < now && now < t)
								{
									Timetable timetable = new Timetable();
									DataTable dataTable2 = this.bll_Subject.GetList(string.Concat(new object[]
									{
										"TermID='",
										guid,
										"' AND ClassID='",
										dataRow["ClassId"],
										"' AND SubjectCode='",
										dataRow["SubjectCode"].ToString(),
										"' AND StatusCode=1"
									})).Tables[0];
									if (dataTable2.Rows.Count > 0 && dataTable2 != null)
									{
										timetable.teacherName = dataTable2.Rows[0]["TName"].ToString();
									}
									DataTable dataTable3 = this.bll_Dictionary.GetList("DictTypeId=28 AND DictValue ='" + dataRow["SubjectCode"].ToString() + "'").Tables[0];
									if (dataTable3.Rows.Count > 0 && dataTable3 != null)
									{
										timetable.subjectName = dataTable3.Rows[0]["DictText"].ToString();
									}
									timetable.subjectNo = dataRow["SubjectCode"].ToString();
									timetable.startTime = dateTime.ToString();
									timetable.endTime = t.ToString();
									timetable.week = Convert.ToInt32(dataRow["Weekday"]);
									timetable.number = Convert.ToInt32(dataRow["Number"]);
									actionResult.obj = timetable;
									actionResult.code = true;
								}
								if (DateTime.Now < dateTime)
								{
									Timetable timetable = new Timetable();
									DataTable dataTable2 = this.bll_Subject.GetList(string.Concat(new object[]
									{
										"TermID='",
										guid,
										"' AND ClassID='",
										dataRow["ClassId"],
										"' AND SubjectCode='",
										dataRow["SubjectCode"].ToString(),
										"' AND StatusCode=1"
									})).Tables[0];
									if (dataTable2.Rows.Count > 0 && dataTable2 != null)
									{
										timetable.teacherName = dataTable2.Rows[0]["TName"].ToString();
									}
									DataTable dataTable3 = this.bll_Dictionary.GetList("DictTypeId=28 AND DictValue ='" + dataRow["SubjectCode"].ToString() + "'").Tables[0];
									if (dataTable3.Rows.Count > 0 && dataTable3 != null)
									{
										timetable.subjectName = dataTable3.Rows[0]["DictText"].ToString();
									}
									timetable.subjectNo = dataRow["SubjectCode"].ToString();
									timetable.startTime = dateTime.ToString();
									timetable.endTime = t.ToString();
									timetable.week = Convert.ToInt32(dataRow["Weekday"]);
									timetable.number = Convert.ToInt32(dataRow["Number"]);
									actionResult.obj1 = timetable;
									actionResult.code = true;
									break;
								}
							}
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000828A8 File Offset: 0x00080AA8
		private void submitKQ(HttpContext context)
		{
			ECB.API.BLL.ecb_kq_class_student ecb_kq_class_student = new ECB.API.BLL.ecb_kq_class_student();
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			Guid empty = Guid.Empty;
			Guid empty2 = Guid.Empty;
			string text = context.Request.QueryString["submitType"];
			string text2 = context.Request.QueryString["no"];
			string text3 = context.Request.QueryString["classId"];
			string text4 = context.Request.QueryString["placeId"];
			string a = context.Request.QueryString["isSubstitute"];
			DateTime now = DateTime.Now;
			DateTime dateTime = DateTime.Now;
			bool flag = true;
			if (!string.IsNullOrEmpty(text3) && Guid.TryParse(text3, out empty) && !string.IsNullOrEmpty(text4) && Guid.TryParse(text4, out empty2))
			{
				Guid termId = Guid.Empty;
				this.modelPlace = this.bllPlace.GetModel(empty);
				ECB.API.Model.JC_ClassInfos model = new ECB.API.BLL.JC_ClassInfos().GetModel(empty2);
				if (this.modelPlace != null && model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelPlace.ColumnId));
					if (curTerm != null)
					{
						termId = curTerm.ID;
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
				if (flag)
				{
					if (!string.IsNullOrEmpty(text2))
					{
						string text5 = text;
						if (text5 != null)
						{
							if (!(text5 == "4"))
							{
								if (!(text5 == "1") && !(text5 == "3"))
								{
									if (text5 == "2")
									{
										Guid guid;
										if (Guid.TryParse(text2, out guid))
										{
											this.modelStudent = this.bllStudent.GetModel(guid);
											this.model_Membership = this.bll_Membership.GetModel(guid);
										}
										else if (text2.Split(new char[]
										{
											'|'
										}).Length == 2)
										{
											string username = text2.Split(new char[]
											{
												'|'
											})[0];
											string password = text2.Split(new char[]
											{
												'|'
											})[1];
											if (Membership.ValidateUser(username, password))
											{
												MembershipUser user = Membership.GetUser(username);
												this.modelStudent = this.bllStudent.GetModel(new Guid(user.ProviderUserKey.ToString()));
												this.model_Membership = this.bll_Membership.GetModel(new Guid(user.ProviderUserKey.ToString()));
											}
											else
											{
												actionResult.msg = "用户名密码错误！";
											}
										}
									}
								}
								else
								{
									DataTable dataTable2 = new ECB.API.BLL.ecb_iccard_bind().GetList("CardNo='" + text2 + "'").Tables[0];
									if (dataTable2.Rows.Count > 0)
									{
										this.modelStudent = this.bllStudent.GetModel(new Guid(dataTable2.Rows[0]["UserId"].ToString()));
										this.model_Membership = this.bll_Membership.GetModel(new Guid(dataTable2.Rows[0]["UserId"].ToString()));
									}
								}
							}
							else
							{
								this.modelStudent = this.bllStudent.GetModel(new Guid(text2.Replace("_", "-")));
								this.model_Membership = this.bll_Membership.GetModel(new Guid(text2.Replace("_", "-")));
							}
						}
					}
					if (this.modelPlace != null)
					{
						ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.modelPlace.ColumnId));
						if (curTerm != null)
						{
							Guid id = curTerm.ID;
							int num = 10;
							string a2 = "-1";
							DataTable dataTable3 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + this.modelPlace.ColumnId + "'").Tables[0];
							int num2 = Convert.ToInt32(dateTime.DayOfWeek);
							if (num2 == 0)
							{
								num2 = 7;
							}
							DataTable dataTable4 = this.bll_TimeTableConfig.GetList(0, string.Concat(new object[]
							{
								"TermID='",
								id,
								"' AND Weekday=",
								num2
							}), "Number").Tables[0];
							if (dataTable4.Rows.Count > 0)
							{
								if (this.modelStudent != null)
								{
									DataTable dataTable5 = this.bll_TimeTable_stu.GetList(string.Concat(new object[]
									{
										"PlaceId='",
										this.modelPlace.Id,
										"' and StudentId='",
										this.modelStudent.ID,
										"' AND TermID='",
										id,
										"' AND Weekday=",
										num2
									})).Tables[0];
									if (dataTable5.Rows.Count > 0)
									{
										bool flag2 = false;
										bool flag3 = true;
										foreach (object obj in dataTable4.Rows)
										{
											DataRow dataRow = (DataRow)obj;
											if (dataTable3.Rows.Count > 0)
											{
												num = Convert.ToInt32(dataTable3.Rows[0]["StartPoint"].ToString());
												a2 = dataTable3.Rows[0]["IsContinuousSignOnce"].ToString();
											}
											DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											DateTime dateTime3 = Convert.ToDateTime(Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											int num3 = Convert.ToInt32(dataRow["LessonType"].ToString());
											if (flag3)
											{
												flag3 = false;
												num = 60;
											}
											dateTime2 = dateTime2.AddMinutes((double)(-(double)num));
											if (dateTime2 <= now && dateTime3 >= now)
											{
												flag2 = true;
												if (new ECB.API.BLL.ecb_kq_class_student().GetRecordCount(string.Concat(new object[]
												{
													"UserId='",
													this.modelStudent.ID,
													"' and SignTime >='",
													dateTime2,
													"' AND SignTime <='",
													dateTime3,
													"'  AND ClassNum='",
													dataRow["Number"].ToString(),
													"'"
												})) <= 0)
												{
													int num4 = Convert.ToInt32(dataRow["Number"].ToString());
													string photo = this.SaveImg(this.modelStudent.ColumnId.Value, context.Request.Form["img"], this.modelStudent.ID);
													DataRow[] array = dataTable5.Select("Number=" + num4);
													string text6 = (array.Length > 0) ? array[0]["SubjectNo"].ToString() : "";
													for (int i = num4; i <= dataTable4.Rows.Count; i++)
													{
														try
														{
															string value = dataTable4.Select("Number='" + i + "'")[0]["StartTime"].ToString();
															DateTime dateTime4 = dateTime2.AddMinutes((double)num);
															if (!string.IsNullOrEmpty(value))
															{
																dateTime4 = Convert.ToDateTime(Convert.ToDateTime(value).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
															}
															string a3 = (dataTable5.Select("Number=" + i).Length > 0) ? dataTable5.Select("Number=" + i)[0]["SubjectCode"].ToString() : "";
															int num5 = Convert.ToInt32(dataTable4.Select("Number='" + i + "'")[0]["LessonType"].ToString());
															if (!(a3 == text6) || num3 != num5)
															{
																break;
															}
															ECB.API.Model.ecb_kq_class_student ecb_kq_class_student2 = new ECB.API.Model.ecb_kq_class_student();
															ecb_kq_class_student2.Id = Guid.NewGuid();
															ecb_kq_class_student2.ColumnId = this.modelStudent.ColumnId.Value;
															ecb_kq_class_student2.ColumnPath = this.modelStudent.ColumnPath;
															ecb_kq_class_student2.UserId = this.modelStudent.ID;
															if (i == num4)
															{
																ecb_kq_class_student2.SignTime = new DateTime?(now);
															}
															else
															{
																ecb_kq_class_student2.SignTime = new DateTime?(dateTime4);
															}
															ecb_kq_class_student2.ClassId = empty;
															ecb_kq_class_student2.PlaceId = this.modelPlace.Id;
															ecb_kq_class_student2.SubjectCode = text6;
															if (now > dateTime4)
															{
																ecb_kq_class_student2.Status = 2;
															}
															else
															{
																ecb_kq_class_student2.Status = 1;
															}
															ecb_kq_class_student2.ClassNum = i;
															ecb_kq_class_student2.Photo = photo;
															if (ecb_kq_class_student.Add(ecb_kq_class_student2))
															{
																if (ecb_kq_class_student.GetRecordCount(string.Format("UserId='{0}' and datediff(day,SignTime,getdate())=0", this.modelStudent.ID)) == 1)
																{
																	this.SendParent(this.modelStudent, ecb_kq_class_student2.Id);
																}
															}
															actionResult.msg = this.modelStudent.StudentName + "：打卡成功！";
															actionResult.code = true;
															if (a2 != "1")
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
													actionResult.msg = this.modelStudent.StudentName + "：您已打卡！";
												}
												break;
											}
										}
										if (!flag2)
										{
											actionResult.msg = "您在【" + this.modelPlace.Name + "】当前时间无需打卡！";
										}
									}
									else
									{
										actionResult.msg = "您在【" + this.modelPlace.Name + "】没有课程安排！";
									}
								}
								else if (this.model_Membership != null)
								{
									if (a != "1" && new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
									{
										"UserId='",
										this.model_Membership.UserId,
										"' AND SignTime>='",
										DateTime.Now.ToString("yyyy-MM-dd 00:00:00"),
										"'"
									})) <= 0 && dataTable3.Rows.Count > 0 && dataTable3.Rows[0]["IsArriveSchoolAttendance"].ToString() == "1")
									{
										string str = "23:59";
										ECB.API.Model.ecb_kq_class_teacher ecb_kq_class_teacher = new ECB.API.Model.ecb_kq_class_teacher();
										ecb_kq_class_teacher.ColumnId = this.model_Membership.ColumnID;
										ecb_kq_class_teacher.ColumnPath = this.model_Membership.ColumnPath;
										ecb_kq_class_teacher.UserId = this.model_Membership.UserId;
										ecb_kq_class_teacher.SignTime = new DateTime?(DateTime.Now);
										ecb_kq_class_teacher.ClassId = empty;
										if (dataTable3.Rows.Count > 0)
										{
											str = dataTable3.Rows[0]["TeaWorkTime"].ToString();
										}
										ecb_kq_class_teacher.Status = 1;
										if (DateTime.Now > Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + str)))
										{
											ecb_kq_class_teacher.Status = 2;
										}
										ecb_kq_class_teacher.SubjectCode = "0";
										ecb_kq_class_teacher.IsSubstitute = 0;
										ecb_kq_class_teacher.ClassNum = 0;
										ecb_kq_class_teacher.PlaceId = this.modelPlace.Id;
										ecb_kq_class_teacher.Photo = this.SaveImg(this.model_Membership.ColumnID, context.Request.Form["img"], this.model_Membership.UserId);
										new ECB.API.BLL.ecb_kq_class_teacher().Add(ecb_kq_class_teacher);
										actionResult.msg = this.model_Membership.CName + "：到校考勤打卡成功！";
									}
									string a4 = "";
									DataTable dataTable5 = this.bll_TimeTable_stu.GetList(string.Concat(new object[]
									{
										"PlaceId='",
										this.modelPlace.Id,
										"'  AND TermID='",
										id,
										"' AND Weekday=",
										num2
									})).Tables[0];
									if (dataTable5.Rows.Count > 0)
									{
										foreach (object obj2 in dataTable4.Rows)
										{
											DataRow dataRow = (DataRow)obj2;
											if (dataTable3.Rows.Count > 0)
											{
												num = Convert.ToInt32(dataTable3.Rows[0]["StartPoint"].ToString());
											}
											DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											DateTime dateTime3 = Convert.ToDateTime(Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
											dateTime2 = dateTime2.AddMinutes((double)(-(double)num));
											if (dateTime2 <= now && dateTime3 >= now)
											{
												int num4 = Convert.ToInt32(dataRow["Number"].ToString());
												a4 = ((dataTable5.Select("Number=" + num4).Length > 0) ? dataTable5.Select("Number=" + num4)[0]["TeacherId"].ToString() : "");
												break;
											}
										}
									}
									if (a4 != "")
									{
										if (dataTable4.Rows.Count > 0 && dataTable5.Rows.Count > 0)
										{
											foreach (object obj3 in dataTable4.Rows)
											{
												DataRow dataRow = (DataRow)obj3;
												DateTime dateTime2 = Convert.ToDateTime(Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
												DateTime dateTime3 = Convert.ToDateTime(Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
												int num3 = Convert.ToInt32(dataRow["LessonType"].ToString());
												if (dataTable3.Rows.Count > 0)
												{
													num = Convert.ToInt32(dataTable3.Rows[0]["StartPoint"].ToString());
													a2 = dataTable3.Rows[0]["IsContinuousSignOnce"].ToString();
												}
												dateTime2 = dateTime2.AddMinutes((double)(-(double)num));
												if (dateTime2 <= now && dateTime3 >= now)
												{
													if (new ECB.API.BLL.ecb_kq_class_teacher().GetRecordCount(string.Concat(new object[]
													{
														"ClassId='",
														this.modelPlace.Id,
														"' and SignTime >='",
														dateTime2,
														"' AND SignTime <='",
														dateTime3,
														"'  AND ClassNum='",
														dataRow["Number"].ToString(),
														"'"
													})) <= 0)
													{
														int num4 = Convert.ToInt32(dataRow["Number"].ToString());
														string photo = this.SaveImg(this.model_Membership.ColumnID, context.Request.Form["img"], this.model_Membership.UserId);
														DataRow[] array = dataTable5.Select("Number=" + num4);
														string text6 = (array.Length > 0) ? array[0]["SubjectNo"].ToString() : "";
														for (int i = num4; i <= dataTable4.Rows.Count; i++)
														{
															try
															{
																string value = dataTable4.Select("Number='" + i + "'")[0]["StartTime"].ToString();
																DateTime dateTime4 = dateTime2.AddMinutes((double)num);
																if (!string.IsNullOrEmpty(value))
																{
																	dateTime4 = Convert.ToDateTime(Convert.ToDateTime(value).ToString(now.ToString("yyyy-MM-dd") + " HH:mm"));
																}
																string a3 = (dataTable5.Select("Number=" + i).Length > 0) ? dataTable5.Select("Number=" + i)[0]["SubjectCode"].ToString() : "";
																int num5 = Convert.ToInt32(dataTable4.Select("Number='" + i + "'")[0]["LessonType"].ToString());
																if (!(a3 == text6) || num3 != num5)
																{
																	break;
																}
																ECB.API.Model.ecb_kq_class_teacher ecb_kq_class_teacher2 = new ECB.API.Model.ecb_kq_class_teacher();
																ecb_kq_class_teacher2.Id = Guid.NewGuid();
																ecb_kq_class_teacher2.ColumnId = this.model_Membership.ColumnID;
																ecb_kq_class_teacher2.ColumnPath = this.model_Membership.ColumnPath;
																ecb_kq_class_teacher2.UserId = this.model_Membership.UserId;
																if (i == num4)
																{
																	ecb_kq_class_teacher2.SignTime = new DateTime?(now);
																}
																else
																{
																	ecb_kq_class_teacher2.SignTime = new DateTime?(dateTime4);
																}
																ecb_kq_class_teacher2.ClassId = empty;
																ecb_kq_class_teacher2.PlaceId = this.modelPlace.Id;
																ecb_kq_class_teacher2.SubjectCode = text6;
																if (now > dateTime4)
																{
																	ecb_kq_class_teacher2.Status = 2;
																}
																else
																{
																	ecb_kq_class_teacher2.Status = 1;
																}
																ecb_kq_class_teacher2.ClassNum = i;
																if (a == "1")
																{
																	ecb_kq_class_teacher2.IsSubstitute = 1;
																}
																else
																{
																	ecb_kq_class_teacher2.IsSubstitute = 0;
																}
																ecb_kq_class_teacher2.Photo = photo;
																new ECB.API.BLL.ecb_kq_class_teacher().Add(ecb_kq_class_teacher2);
																actionResult.msg = this.model_Membership.CName + "：打卡成功！";
																actionResult.code = true;
																if (a2 != "1")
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
														DataTable dataTable6 = new ECB.API.BLL.ecb_kq_class_teacher().GetList(string.Concat(new object[]
														{
															"ClassId='",
															this.modelPlace.Id,
															"' and SignTime >='",
															dateTime2,
															"' AND SignTime <='",
															dateTime3,
															"'  AND ClassNum='",
															dataRow["Number"].ToString(),
															"'"
														})).Tables[0];
														if (dataTable6.Rows.Count > 0 && this.model_Membership.UserId != new Guid(dataTable6.Rows[0]["UserId"].ToString()))
														{
															actionResult.msg = "已有老师代课！";
														}
														else
														{
															actionResult.msg = this.model_Membership.CName + "：您已打卡！";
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
									else
									{
										actionResult.msg = "当前时间无需打卡！";
									}
								}
								else
								{
									actionResult.msg = "当前用户不存在或已被删除！";
								}
							}
							else
							{
								actionResult.msg = "当前学期星期" + num2 + "没有课表时间配置！";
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
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0008421C File Offset: 0x0008241C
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

		// Token: 0x06000548 RID: 1352 RVA: 0x000843C0 File Offset: 0x000825C0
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

		// Token: 0x040002CC RID: 716
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x040002CD RID: 717
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x040002CE RID: 718
		private ECB.API.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x040002CF RID: 719
		private ECB.API.BLL.ecb_TimeTable_stu bll_TimeTable_stu = new ECB.API.BLL.ecb_TimeTable_stu();

		// Token: 0x040002D0 RID: 720
		private ECB.API.BLL.JC_Subjects bll_Subject = new ECB.API.BLL.JC_Subjects();

		// Token: 0x040002D1 RID: 721
		private ECB.API.BLL.Site_Dictionary bll_Dictionary = new ECB.API.BLL.Site_Dictionary();

		// Token: 0x040002D2 RID: 722
		private Interface bllInterface = new Interface();

		// Token: 0x040002D3 RID: 723
		private ECB.API.Model.ecb_place modelPlace = new ECB.API.Model.ecb_place();

		// Token: 0x040002D4 RID: 724
		private ECB.API.BLL.ecb_place bllPlace = new ECB.API.BLL.ecb_place();

		// Token: 0x040002D5 RID: 725
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x040002D6 RID: 726
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x040002D7 RID: 727
		private ECB.API.BLL.ecb_FunctionRoom bll_functionRoom = new ECB.API.BLL.ecb_FunctionRoom();

		// Token: 0x040002D8 RID: 728
		private ECB.API.Model.ecb_FunctionRoom model_functionRoom = new ECB.API.Model.ecb_FunctionRoom();
	}
}
