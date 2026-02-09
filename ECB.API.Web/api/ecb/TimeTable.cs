using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200007A RID: 122
	public class TimeTable
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x0007320C File Offset: 0x0007140C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "getSubjectInfoByClassId":
				this.getSubjectInfoByClassId(context);
				break;
			case "getTswkSubjectList":
				this.getTswkSubjectList(context);
				break;
			case "getTeacherSubjectList":
				this.getTeacherSubjectList(context);
				break;
			case "getCurrentSubject":
				this.getCurrentSubject(context);
				break;
			case "getThreeSubjectList":
				this.getThreeSubjectList(context);
				break;
			case "getCurrentSubjectByGrade":
				this.getCurrentSubjectByGrade(context);
				break;
			case "getCurrentSubjectByFunctionRoom":
				this.getCurrentSubjectByFunctionRoom(context);
				break;
			case "getCurrentSubjectById":
				this.getCurrentSubjectById(context);
				break;
			case "getTswkStudentTimeTableList":
				this.getTswkStudentTimeTableList(context);
				break;
			case "getSchoolTimeConfig":
				this.getSchoolTimeConfig(context);
				break;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00073374 File Offset: 0x00071574
		private void getSubjectInfoByClassId(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<ECB.API.Model.Timetable> list = new List<ECB.API.Model.Timetable>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["datetime"];
			Guid guid = Guid.Empty;
			DateTime dateTime = DateTime.Now;
			int num = 0;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						if (!string.IsNullOrEmpty(text2))
						{
							DateTime.TryParse(text2, out dateTime);
						}
						ECB.API.Model.ecb_Record modelByTermId = new ECB.API.BLL.ecb_Record().GetModelByTermId(guid);
						if (modelByTermId != null)
						{
							DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
							{
								"RecordId='",
								modelByTermId.Id,
								"' AND StaDate='",
								dateTime.ToString("yyyy-MM-dd"),
								"' AND Type=2"
							})).Tables[0];
							if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
							{
								dateTime = Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString());
							}
						}
						int num2 = (Convert.ToInt32(dateTime.DayOfWeek) == 0) ? 7 : Convert.ToInt32(dateTime.DayOfWeek);
						DataTable dataTable2 = this.bll_TimeTable.GetList(string.Concat(new object[]
						{
							"PlaceId='",
							model.Id,
							"' AND TermID='",
							guid,
							"' AND Weekday=",
							num2
						})).Tables[0];
						DataTable placeTimeTableAllWeek = this.bll_TimeTable.GetPlaceTimeTableAllWeek(model.Id, guid, num2);
						if (dataTable2.Rows.Count > 0 && dataTable2 != null)
						{
							int num3 = 0;
							foreach (object obj in placeTimeTableAllWeek.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["Number"].ToString()))
								{
									DataRow[] array = dataTable2.Select("Number=" + dataRow["Number"].ToString());
									if (array.Length > 0)
									{
										ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
										timetable.subjectNo = array[0]["SubjectCode"].ToString();
										timetable.subjectName = dataRow["DictText"].ToString();
										timetable.className = dataRow["ClassName"].ToString();
										timetable.teacherName = dataRow["CName"].ToString();
										timetable.teacherUserId = new Guid(dataRow["TeacherId"].ToString());
										if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()))
										{
											timetable.startTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
										}
										if (!string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
										{
											timetable.endTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
										}
										timetable.week = Convert.ToInt32(dataRow["Weekday"]);
										num3 = Convert.ToInt32(dataRow["Number"]);
										timetable.number = Convert.ToInt32(dataRow["Number"]);
										if (Convert.ToInt32(dataRow["Number"]) > num)
										{
											num = Convert.ToInt32(dataRow["Number"]);
										}
										list.Add(timetable);
									}
								}
								else if (dataTable2.Select("Number>" + num3).Length > 0)
								{
									ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
									timetable.subjectNo = "";
									timetable.subjectName = "";
									timetable.className = "";
									timetable.teacherName = "";
									timetable.teacherUserId = Guid.Empty;
									if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()))
									{
										timetable.startTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
									}
									if (!string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
									{
										timetable.endTime = string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
									}
									list.Add(timetable);
								}
							}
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

		// Token: 0x060004DF RID: 1247 RVA: 0x000739C4 File Offset: 0x00071BC4
		private void getTswkSubjectList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Dictionary<int, List<ECB.API.Model.Timetable>> dictionary = new Dictionary<int, List<ECB.API.Model.Timetable>>();
			List<ECB.API.Model.Timetable> list = new List<ECB.API.Model.Timetable>();
			List<string> list2 = new List<string>();
			List<int> list3 = new List<int>();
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
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						DataTable dataTable = this.bll_TimeTable.GetList(0, " TermID='" + guid + "' ", "Number DESC,Weekday").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = this.bllInterface.GetList("StartTime,EndTime,LessonType", "JC_TimetableConfig", string.Concat(new object[]
							{
								"TermID='",
								guid,
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								" and Number<=(select MAX(Number) from ecb_TimeTable where PlaceId='",
								new Guid(dataTable.Rows[0]["PlaceId"].ToString()),
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								")"
							}), "Number").Tables[0];
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
								{
									list2.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())) + "-" + string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString())));
									list3.Add(int.Parse(dataRow["LessonType"].ToString()));
								}
							}
							actionResult.listTimes = list2;
							actionResult.obj = list3;
						}
						DataTable placeTimetable = new ECB.API.BLL.JC_TeacherTimetable().GetPlaceTimetable(model.ColumnId.Value, id.ToString());
						if (placeTimetable.Rows.Count > 0)
						{
							for (int i = 1; i <= 7; i++)
							{
								DataRow[] array = placeTimetable.Select("Weekday='" + i + "'");
								if (array.Length > 0)
								{
									list = new List<ECB.API.Model.Timetable>();
									foreach (DataRow dataRow in array)
									{
										ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
										timetable.subjectName = dataRow["SubjectName"].ToString();
										if (dataRow["ClassTypeCode"].ToString() == "4")
										{
											timetable.subjectName = dataRow["ClassName"].ToString();
										}
										timetable.teacherName = dataRow["CName"].ToString();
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
										if (!string.IsNullOrEmpty(dataRow["Name"].ToString()))
										{
											timetable.className = dataRow["Name"].ToString();
										}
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

		// Token: 0x060004E0 RID: 1248 RVA: 0x00073FDC File Offset: 0x000721DC
		private void getTswkStudentTimeTableList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Dictionary<int, List<ECB.API.Model.Timetable>> dictionary = new Dictionary<int, List<ECB.API.Model.Timetable>>();
			List<ECB.API.Model.Timetable> list = new List<ECB.API.Model.Timetable>();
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
				ECB.API.Model.JC_StudentInfos model = new ECB.API.BLL.JC_StudentInfos().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						DataTable dataTable = this.bll_TimeTable.GetList(0, " TermID='" + guid + "' ", "Number DESC,Weekday").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = this.bllInterface.GetList("StartTime,EndTime", "JC_TimetableConfig", string.Concat(new object[]
							{
								"TermID='",
								guid,
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								" and Number<=(select MAX(Number) from ecb_TimeTable where PlaceId='",
								new Guid(dataTable.Rows[0]["PlaceId"].ToString()),
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								")"
							}), "Number").Tables[0];
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
								{
									list2.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())) + "-" + string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString())));
								}
							}
							actionResult.listTimes = list2;
						}
						int num = Convert.ToInt32(dateTime.DayOfWeek);
						num = ((num == 0) ? 6 : (num - 1));
						int num2 = -1 * num;
						DateTime dateTime2 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 00:00:00"));
						int num3 = Convert.ToInt32(dateTime.DayOfWeek);
						num3 = ((num3 == 0) ? 7 : num3);
						num2 = 7 - num3;
						DateTime dateTime3 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 23:59:59"));
						DataTable dataTable3 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime2,
							"' AND StaDate<='",
							dateTime3,
							"' AND EndDate IS NOT NULL AND RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DataTable studentTimetable = new ECB.API.BLL.JC_TeacherTimetable().GetStudentTimetable(model.ColumnId.Value, id.ToString());
						if (studentTimetable.Rows.Count > 0)
						{
							for (int i = 1; i <= 7; i++)
							{
								DataRow[] array = studentTimetable.Select("Weekday='" + i + "'");
								if (dataTable3.Rows.Count > 0)
								{
									DataRow[] array2 = dataTable3.Select("StaDate='" + dateTime.AddDays((double)(i - 1)).ToString("yyyy-MM-dd") + "'");
									if (array2.Length > 0 && !string.IsNullOrEmpty(array2[0]["EndDate"].ToString()))
									{
										array = studentTimetable.Select("Weekday='" + (int)((Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek) + "'");
									}
								}
								if (array.Length > 0)
								{
									list = new List<ECB.API.Model.Timetable>();
									foreach (DataRow dataRow in array)
									{
										ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
										timetable.subjectName = dataRow["SubjectName"].ToString();
										timetable.teacherName = this.model_Membership.CName;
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
										if (!string.IsNullOrEmpty(dataRow["Name"].ToString()))
										{
											timetable.className = dataRow["Name"].ToString();
										}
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

		// Token: 0x060004E1 RID: 1249 RVA: 0x00074758 File Offset: 0x00072958
		private void getTeacherSubjectList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Dictionary<int, List<ECB.API.Model.Timetable>> dictionary = new Dictionary<int, List<ECB.API.Model.Timetable>>();
			List<ECB.API.Model.Timetable> list = new List<ECB.API.Model.Timetable>();
			List<string> list2 = new List<string>();
			string text = context.Request.QueryString["id"];
			string text2 = context.Request.QueryString["date"];
			DateTime dateTime = DateTime.Now.AddDays((double)(1 - Convert.ToInt32(DateTime.Now.DayOfWeek.ToString("d"))));
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			Guid guid = Guid.Empty;
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				this.model_Membership = this.bll_Membership.GetModel(userId);
				if (this.model_Membership != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(this.model_Membership.ColumnID));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						DataTable dataTable = this.bll_TimeTable.GetList(0, string.Concat(new object[]
						{
							"TeacherId='",
							this.model_Membership.UserId,
							"'  AND TermID='",
							guid,
							"' "
						}), "Number DESC,Weekday").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							DataTable dataTable2 = this.bllInterface.GetList("StartTime,EndTime", "JC_TimetableConfig", string.Concat(new object[]
							{
								"TermID='",
								guid,
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								" and Number<=(select MAX(Number) from ecb_TimeTable where PlaceId='",
								new Guid(dataTable.Rows[0]["PlaceId"].ToString()),
								"' and Weekday=",
								int.Parse(dataTable.Rows[0]["Weekday"].ToString()),
								")"
							}), "Number").Tables[0];
							foreach (object obj in dataTable2.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
								{
									list2.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())) + "-" + string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["EndTime"].ToString())));
								}
							}
							actionResult.listTimes = list2;
						}
						int num = Convert.ToInt32(dateTime.DayOfWeek);
						num = ((num == 0) ? 6 : (num - 1));
						int num2 = -1 * num;
						DateTime dateTime2 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 00:00:00"));
						int num3 = Convert.ToInt32(dateTime.DayOfWeek);
						num3 = ((num3 == 0) ? 7 : num3);
						num2 = 7 - num3;
						DateTime dateTime3 = Convert.ToDateTime(dateTime.AddDays((double)num2).ToString("yyyy-MM-dd 23:59:59"));
						DataTable dataTable3 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							dateTime2,
							"' AND StaDate<='",
							dateTime3,
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DataTable teacherTimetable = new ECB.API.BLL.JC_TeacherTimetable().GetTeacherTimetable(this.model_Membership.ColumnID, this.model_Membership.TeacherNo);
						if (teacherTimetable.Rows.Count > 0)
						{
							for (int i = 1; i <= 7; i++)
							{
								DataRow[] array = teacherTimetable.Select("Weekday='" + i + "'");
								if (dataTable3.Rows.Count > 0)
								{
									DataRow[] array2 = dataTable3.Select("StaDate='" + dateTime.AddDays((double)(i - 1)).ToString("yyyy-MM-dd") + "'");
									if (array2.Length > 0 && !string.IsNullOrEmpty(array2[0]["EndDate"].ToString()))
									{
										array = teacherTimetable.Select("Weekday='" + (int)((Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array2[0]["EndDate"].ToString()).DayOfWeek) + "'");
									}
								}
								if (array.Length > 0)
								{
									list = new List<ECB.API.Model.Timetable>();
									foreach (DataRow dataRow in array)
									{
										ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
										timetable.subjectName = dataRow["SubjectName"].ToString();
										timetable.teacherName = this.model_Membership.CName;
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
										if (!string.IsNullOrEmpty(dataRow["Name"].ToString()))
										{
											timetable.className = dataRow["Name"].ToString();
										}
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

		// Token: 0x060004E2 RID: 1250 RVA: 0x00074F08 File Offset: 0x00073108
		private void getCurrentSubject(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["id"];
			Guid termId = Guid.Empty;
			DateTime now = DateTime.Now;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						termId = curTerm.ID;
						int week = (Convert.ToInt32(now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(now.DayOfWeek);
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
								week = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
							}
						}
						DataTable placeTimeTableByWeek = this.bll_TimeTable.GetPlaceTimeTableByWeek(model.Id, termId, week);
						if (placeTimeTableByWeek.Rows.Count > 0 && placeTimeTableByWeek != null)
						{
							foreach (object obj in placeTimeTableByWeek.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								DateTime dateTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
								DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
								if (dateTime < now && now < t)
								{
									actionResult.obj = new ECB.API.Model.Timetable
									{
										teacherName = dataRow["CName"].ToString(),
										subjectName = dataRow["DictText"].ToString(),
										subjectNo = dataRow["SubjectCode"].ToString(),
										startTime = dateTime.ToString(),
										endTime = t.ToString(),
										week = Convert.ToInt32(dataRow["Weekday"]),
										number = Convert.ToInt32(dataRow["Number"])
									};
									actionResult.code = true;
								}
								if (DateTime.Now < dateTime)
								{
									ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
									ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(dataRow["TeacherId"].ToString()));
									if (model2 != null)
									{
										timetable.teacherName = model2.CName;
									}
									DataTable dataTable2 = this.bll_Dictionary.GetList("DictTypeId=28 AND DictValue ='" + dataRow["SubjectCode"].ToString() + "'").Tables[0];
									if (dataTable2.Rows.Count > 0 && dataTable2 != null)
									{
										timetable.subjectName = dataTable2.Rows[0]["DictText"].ToString();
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

		// Token: 0x060004E3 RID: 1251 RVA: 0x0007545C File Offset: 0x0007365C
		private void getThreeSubjectList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			List<List<ECB.API.Model.Timetable>> list = new List<List<ECB.API.Model.Timetable>>();
			string text = context.Request.QueryString["id"];
			Guid guid = Guid.Empty;
			int num = 0;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.ColumnId));
					if (curTerm != null)
					{
						guid = curTerm.ID;
						int num2 = Convert.ToInt32(DateTime.Now.DayOfWeek);
						int num3 = Convert.ToInt32(DateTime.Now.AddDays(1.0).DayOfWeek);
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate>='",
							DateTime.Now.ToString("yyyy-MM-dd"),
							"' AND StaDate<='",
							DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd"),
							"' AND  RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							guid,
							"')"
						})).Tables[0];
						DataRow[] array = dataTable.Select("StaDate='" + DateTime.Now.ToString("yyyy-MM-dd") + "'");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
						{
							num2 = (int)((Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek);
						}
						array = dataTable.Select("StaDate='" + DateTime.Now.AddDays(1.0).ToString("yyyy-MM-dd") + "'");
						if (array.Length > 0 && !string.IsNullOrEmpty(array[0]["EndDate"].ToString()))
						{
							num3 = (int)((Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : Convert.ToDateTime(array[0]["EndDate"].ToString()).DayOfWeek);
						}
						List<int> list2 = new List<int>
						{
							(num2 == 0) ? 7 : num2,
							(num3 == 0) ? 7 : num3
						};
						DataTable dataTable2 = this.bll_TimeTable.GetList(1, string.Concat(new object[]
						{
							"PlaceId='",
							model.Id,
							"' AND TermID='",
							guid,
							"' and Weekday in (",
							num2,
							",",
							num3,
							")"
						}), "Number DESC,Weekday").Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							List<string> list3 = new List<string>();
							List<int> list4 = new List<int>();
							DataTable dataTable3 = this.bll_TimeTableConfig.GetList(string.Concat(new object[]
							{
								"TermID='",
								guid,
								"' and  Weekday='",
								int.Parse(dataTable2.Rows[0]["Weekday"].ToString()),
								"' ORDER BY Number"
							})).Tables[0];
							foreach (object obj in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list3.Add(string.Format("{0:H:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())));
								list4.Add(Convert.ToInt32(dataRow["Number"].ToString()));
							}
							actionResult.listTimes = list3;
							actionResult.listNum = list4;
							for (int i = 0; i < list2.Count; i++)
							{
								List<ECB.API.Model.Timetable> list5 = new List<ECB.API.Model.Timetable>();
								DataTable placeTimeTableByWeek = this.bll_TimeTable.GetPlaceTimeTableByWeek(model.Id, guid, list2[i]);
								for (int j = 0; j < actionResult.listNum.Count; j++)
								{
									DataRow[] array2 = placeTimeTableByWeek.Select("Number=" + actionResult.listNum[j]);
									if (array2.Length > 0)
									{
										DataRow dataRow = array2[0];
										if (!string.IsNullOrEmpty(dataRow["DictText"].ToString()))
										{
											ECB.API.Model.Timetable timetable = new ECB.API.Model.Timetable();
											timetable.subjectName = dataRow["DictText"].ToString();
											timetable.teacherName = dataRow["CName"].ToString();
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
									else
									{
										list5.Add(new ECB.API.Model.Timetable
										{
											week = list2[i],
											startTime = "",
											endTime = "",
											subjectName = "",
											number = actionResult.listNum[j]
										});
									}
								}
								list.Add(list5);
							}
							actionResult.maxLenght = num;
							actionResult.data = list;
						}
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

		// Token: 0x060004E4 RID: 1252 RVA: 0x00075C0C File Offset: 0x00073E0C
		private void getCurrentSubjectByGrade(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.ecb_FunctionSubject ecb_FunctionSubject = new ECB.API.BLL.ecb_FunctionSubject();
			string text = context.Request.QueryString["id"];
			Guid termId = Guid.Empty;
			DateTime now = DateTime.Now;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				ECB.API.Model.JC_GradeInfos model = new ECB.API.BLL.JC_GradeInfos().GetModel(id);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.SchoolColumnId));
					if (curTerm != null)
					{
						termId = curTerm.ID;
						int num = (Convert.ToInt32(now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(now.DayOfWeek);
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
								num = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
							}
						}
						DataTable dataTable2 = ecb_FunctionSubject.getClassInfo("", model.SchoolColumnId.Value, model.ID.ToString()).Tables[0];
						List<TimeTable.Timetable> list = new List<TimeTable.Timetable>();
						DataTable dataTable3 = this.bll_TimeTableConfig.GetList("TermID='" + curTerm.ID + "'").Tables[0];
						int num2 = 0;
						foreach (object obj in dataTable3.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
							DateTime t2 = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
							if (t < now && now < t2)
							{
								num2 = Convert.ToInt32(dataRow["Number"]);
							}
						}
						if (num2 != 0)
						{
							foreach (object obj2 in dataTable2.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								string fldName = " a.*,d.DictText,g.CName,f.ClassName,g.Photo ";
								string text2 = " ecb_TimeTable a ";
								text2 += " left join Site_Dictionary d on d.DictTypeId=28 and d.DictValue=a.SubjectCode ";
								text2 += " left join JC_ClassInfos f on a.ClassId=f.ID ";
								text2 += " left join aspnet_Membership g on g.UserID=a.TeacherId ";
								string strWhere = string.Format(" a.TermID='{0}' and a.ClassId='{1}' and a.Weekday={2} and Number={3}", new object[]
								{
									curTerm.ID,
									dataRow2["ID"].ToString(),
									num,
									num2
								});
								DataTable dataTable4 = GetRecordByPageOrder.GetModel(text2, fldName, strWhere, null).Tables[0];
								if (dataTable4.Rows.Count > 0)
								{
									DataRow dataRow3 = dataTable4.Rows[0];
									list.Add(new TimeTable.Timetable
									{
										teacherName = dataRow3["CName"].ToString(),
										photo = dataRow3["Photo"].ToString(),
										subjectName = dataRow3["DictText"].ToString(),
										subjectNo = dataRow3["SubjectCode"].ToString(),
										week = Convert.ToInt32(dataRow3["Weekday"]),
										number = Convert.ToInt32(dataRow3["Number"]),
										classId = new Guid(dataRow2["ID"].ToString()),
										className = dataRow3["ClassName"].ToString()
									});
								}
							}
						}
						if (list.Count > 0)
						{
							actionResult.obj = list;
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

		// Token: 0x060004E5 RID: 1253 RVA: 0x000761F8 File Offset: 0x000743F8
		private void getCurrentSubjectByFunctionRoom(HttpContext context)
		{
			Guid empty = Guid.Empty;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			DateTime now = DateTime.Now;
			int num;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out num))
			{
				int num2 = (Convert.ToInt32(now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(now.DayOfWeek);
				DataTable dataTable = new ECB.API.BLL.ecb_FunctionRoom().GetList(0, "ColumnId=" + num, "RoomName").Tables[0];
				List<TimeTable.Timetable> list = new List<TimeTable.Timetable>();
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					DataTable dataTable2 = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
					{
						"Type=2 AND StaDate='",
						now.ToString("yyyy-MM-dd"),
						"' AND EndDate IS NOT NULL AND RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
						curTerm.ID,
						"')"
					})).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						num2 = ((Convert.ToInt32(Convert.ToDateTime(dataTable2.Rows[0]["EndDate"].ToString()).DayOfWeek) == 0) ? 7 : Convert.ToInt32(Convert.ToDateTime(dataTable2.Rows[0]["EndDate"].ToString()).DayOfWeek));
					}
					DataTable dataTable3 = this.bll_TimeTableConfig.GetList("TermID='" + curTerm.ID + "'").Tables[0];
					int num3 = 0;
					foreach (object obj in dataTable3.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
						DateTime t2 = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
						if (t < now && now < t2)
						{
							num3 = Convert.ToInt32(dataRow["Number"]);
						}
					}
					if (num3 != 0)
					{
						foreach (object obj2 in dataTable.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							string fldName = " a.*,d.DictText,g.UserID,g.CName,f.ClassName ";
							string text2 = " ecb_TimeTable a ";
							text2 += " left join Site_Dictionary d on d.DictTypeId=28 and d.DictValue=a.SubjectCode ";
							text2 += " left join aspnet_Membership g on g.UserID=a.TeacherId ";
							text2 += " left join JC_ClassInfos f on a.ClassId=f.ID ";
							string strWhere = string.Format(" a.TermID='{0}' and a.PlaceId='{1}' and a.Weekday={2} and Number={3}", new object[]
							{
								curTerm.ID,
								dataRow2["PlaceId"].ToString(),
								num2,
								num3
							});
							DataTable dataTable4 = GetRecordByPageOrder.GetModel(text2, fldName, strWhere, null).Tables[0];
							if (dataTable4.Rows.Count > 0)
							{
								DataRow dataRow3 = dataTable4.Rows[0];
								list.Add(new TimeTable.Timetable
								{
									teacherName = dataRow3["CName"].ToString(),
									subjectName = dataRow3["DictText"].ToString(),
									subjectNo = dataRow3["SubjectCode"].ToString(),
									week = Convert.ToInt32(dataRow3["Weekday"]),
									number = Convert.ToInt32(dataRow3["Number"]),
									classId = new Guid(dataRow2["ID"].ToString()),
									className = dataRow3["ClassName"].ToString()
								});
							}
						}
					}
				}
				if (list.Count > 0)
				{
					actionResult.obj = list;
					actionResult.code = true;
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00076778 File Offset: 0x00074978
		private void getCurrentSubjectById(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			string text = context.Request.QueryString["id"];
			DateTime now = DateTime.Now;
			Guid id;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out id))
			{
				int weekday = (Convert.ToInt32(now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(now.DayOfWeek);
				ECB.API.Model.ecb_place model = new ECB.API.BLL.ecb_place().GetModel(id);
				List<TimeTable.Timetable> list = new List<TimeTable.Timetable>();
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnId.Value);
					if (curTerm != null)
					{
						DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
						{
							"Type=2 AND StaDate='",
							now.ToString("yyyy-MM-dd"),
							"' AND EndDate IS NOT NULL AND RecordId=(SELECT TOP 1 Id FROM  dbo.ecb_Record WHERE TermId='",
							curTerm.ID,
							"')"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							weekday = ((Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek) == 0) ? 7 : Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek));
						}
						DataTable dataTable2 = new ECB.API.BLL.ecb_TimeTable().GetFunctionRoomCurrentSubject(curTerm.ID, model.Id, weekday).Tables[0];
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							DateTime dateTime = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["StartTime"].ToString()).ToString("HH:mm"));
							DateTime t = Convert.ToDateTime(DateTime.Now.Date.ToString("yyyy-MM-dd ") + Convert.ToDateTime(dataRow["EndTime"].ToString()).ToString("HH:mm"));
							if (dateTime < now && now < t)
							{
								actionResult.data = new TimeTable.Timetable
								{
									teacherName = dataRow["TName"].ToString(),
									subjectName = dataRow["DictText"].ToString(),
									subjectNo = dataRow["SubjectCode"].ToString(),
									startTime = dateTime.ToString(),
									endTime = t.ToString(),
									week = Convert.ToInt32(dataRow["Weekday"]),
									number = Convert.ToInt32(dataRow["Number"]),
									classId = Guid.Empty,
									className = dataRow["ClassName"].ToString()
								};
								actionResult.code = true;
							}
							if (DateTime.Now < dateTime)
							{
								actionResult.obj = new TimeTable.Timetable
								{
									teacherName = dataRow["TName"].ToString(),
									subjectName = dataRow["DictText"].ToString(),
									subjectNo = dataRow["SubjectCode"].ToString(),
									startTime = dateTime.ToString(),
									endTime = t.ToString(),
									week = Convert.ToInt32(dataRow["Weekday"]),
									number = Convert.ToInt32(dataRow["Number"]),
									classId = Guid.Empty,
									className = dataRow["ClassName"].ToString()
								};
								actionResult.code = true;
								break;
							}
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

		// Token: 0x060004E7 RID: 1255 RVA: 0x00076CA0 File Offset: 0x00074EA0
		private void getSchoolTimeConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			actionResult.code = false;
			List<string> list = new List<string>();
			string text = context.Request.QueryString["columnId"];
			Guid guid = Guid.Empty;
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
				if (model != null)
				{
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
					if (curTerm != null)
					{
						guid = curTerm.ID;
						int num = (Convert.ToInt32(DateTime.Now.DayOfWeek) == 0) ? 7 : Convert.ToInt32(DateTime.Now.DayOfWeek);
						ECB.API.Model.ecb_Record modelByTermId = new ECB.API.BLL.ecb_Record().GetModelByTermId(guid);
						if (modelByTermId != null)
						{
							DataTable dataTable = new ECB.API.BLL.ecb_Event().GetList(string.Concat(new object[]
							{
								"RecordId='",
								modelByTermId.Id,
								"' AND StaDate='",
								DateTime.Now.ToString("yyyy-MM-dd"),
								"' AND Type=2"
							})).Tables[0];
							if (dataTable.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable.Rows[0]["EndDate"].ToString()))
							{
								num = Convert.ToInt32(Convert.ToDateTime(dataTable.Rows[0]["EndDate"].ToString()).DayOfWeek);
							}
						}
						DataTable dataTable2 = new ECB.API.BLL.ecb_config().GetList("ColumnId='" + model.ColumnID + "'").Tables[0];
						DataTable dataTable3 = this.bll_TimeTableConfig.GetList(0, string.Concat(new object[]
						{
							" TermID='",
							guid,
							"' AND Weekday='",
							num,
							"' "
						}), "Number").Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							foreach (object obj in dataTable3.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								if (!string.IsNullOrEmpty(dataRow["StartTime"].ToString()) && !string.IsNullOrEmpty(dataRow["EndTime"].ToString()))
								{
									if (dataTable2.Rows.Count > 0 && !string.IsNullOrEmpty(dataTable2.Rows[0]["TimeSpan"].ToString()))
									{
										list.Add(string.Format("{0:HH:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString()).AddMinutes((double)Convert.ToInt32(dataTable2.Rows[0]["TimeSpan"].ToString()))));
									}
									else
									{
										list.Add(string.Format("{0:HH:mm}", Convert.ToDateTime(dataRow["StartTime"].ToString())));
									}
								}
							}
							actionResult.data = list;
							actionResult.code = true;
						}
					}
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0400025C RID: 604
		private ECB.API.BLL.JC_ClassInfos bll_ClassInfos = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x0400025D RID: 605
		private ECB.API.Model.JC_ClassInfos model_ClassInfos = new ECB.API.Model.JC_ClassInfos();

		// Token: 0x0400025E RID: 606
		private ECB.API.BLL.JC_StudentInfos bllStudent = new ECB.API.BLL.JC_StudentInfos();

		// Token: 0x0400025F RID: 607
		private ECB.API.Model.JC_StudentInfos modelStudent = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x04000260 RID: 608
		private Interface bllInterface = new Interface();

		// Token: 0x04000261 RID: 609
		private ECB.API.BLL.UserInfos bll_User = new ECB.API.BLL.UserInfos();

		// Token: 0x04000262 RID: 610
		private ECB.API.Model.UserInfos model_User = new ECB.API.Model.UserInfos();

		// Token: 0x04000263 RID: 611
		private ECB.API.BLL.aspnet_Membership bll_Membership = new ECB.API.BLL.aspnet_Membership();

		// Token: 0x04000264 RID: 612
		private ECB.API.Model.aspnet_Membership model_Membership = new ECB.API.Model.aspnet_Membership();

		// Token: 0x04000265 RID: 613
		private ECB.API.BLL.JC_TimetableConfig bll_TimeTableConfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x04000266 RID: 614
		private ECB.API.BLL.ecb_TimeTable bll_TimeTable = new ECB.API.BLL.ecb_TimeTable();

		// Token: 0x04000267 RID: 615
		private ECB.API.BLL.JC_Subjects bll_Subject = new ECB.API.BLL.JC_Subjects();

		// Token: 0x04000268 RID: 616
		private ECB.API.BLL.Site_Dictionary bll_Dictionary = new ECB.API.BLL.Site_Dictionary();

		// Token: 0x0200007B RID: 123
		public class Timetable
		{
			// Token: 0x04000269 RID: 617
			public string subjectNo;

			// Token: 0x0400026A RID: 618
			public string subjectName;

			// Token: 0x0400026B RID: 619
			public string teacherName;

			// Token: 0x0400026C RID: 620
			public Guid teacherUserId;

			// Token: 0x0400026D RID: 621
			public string photo;

			// Token: 0x0400026E RID: 622
			public string startTime;

			// Token: 0x0400026F RID: 623
			public string endTime;

			// Token: 0x04000270 RID: 624
			public int week;

			// Token: 0x04000271 RID: 625
			public int number;

			// Token: 0x04000272 RID: 626
			public string className;

			// Token: 0x04000273 RID: 627
			public Guid classId;
		}
	}
}
