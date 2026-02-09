using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000006 RID: 6
	public class class_kq_statistics : IHttpHandler
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00003FA0 File Offset: 0x000021A0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			this._type = context.Request.QueryString["type"];
			string type = this._type;
			switch (type)
			{
			case "GetClasskqstu":
				this.GetClassKQStudent(context);
				break;
			case "GetKQClassDayDetail":
				this.GetKQClassDayDetail(context);
				break;
			case "GetKQClassDaoBanDetail":
				this.GetKQClassDaoBanDetail(context);
				break;
			case "Getkqdetail":
				this.Getkqdetail(context);
				break;
			case "Getcurrentclass":
				this.Getcurrentclass(context);
				break;
			case "SelectGradeClass":
				this.SelectGradeClass(context);
				break;
			case "getStudentAttendanceStat":
				this.GetStudentAttendanceStat(context);
				break;
			case "getStudentAttendSchoolStat":
				this.GetStudentAttendSchoolStat(context);
				break;
			case "getGrades":
				this.GetGrades(context);
				break;
			case "getStudentClassAttendanceStat":
				this.GetStudentClassAttendanceStat(context);
				break;
			case "getStudentClassAttendanceDetail":
				this.getStudentClassAttendanceDetail(context);
				break;
			case "getStudentAttendSchoolDetail":
				this.getStudentAttendSchoolDetail(context);
				break;
			case "getStudentAttendSchoolDetailList":
				this.getStudentAttendSchoolDetailList(context);
				break;
			case "getStudentClassAttendanceForDays":
				this.getStudentClassAttendanceForDays(context);
				break;
			case "getStudentSubjectAttendanceDetailForDay":
				this.getStudentSubjectAttendanceDetailForDay(context);
				break;
			case "GetDaoBanKQDetail":
				this.GetDaoBanKQDetail(context);
				break;
			case "getStudentSubjectAttendanceListForDays":
				this.getStudentSubjectAttendanceListForDays(context);
				break;
			case "getStudentAttendClassDetailList":
				this.getStudentAttendClassDetailList(context);
				break;
			case "getStudentAttendInClass":
				this.GetStudentAttendInClass(context);
				break;
			case "getStudentAttendInClassByGrade":
				this.GetStudentAttendInClassByGrade(context);
				break;
			case "getStudentAttendInClassByClass":
				this.GetStudentAttendInClassByClass(context);
				break;
			case "getStudentAttendInClassListForDay":
				this.GetStudentAttendInClassListForDay(context);
				break;
			case "getStudentAttendInClassListForDays":
				this.GetStudentAttendInClassListForDays(context);
				break;
			case "getStudentAttendInClassDetailList":
				this.GetStudentAttendInClassDetailList(context);
				break;
			case "getTeacherAttendSchoolStatForDay":
				this.GetTeacherAttendSchoolStatForDay(context);
				break;
			case "getTeacherAttendSchoolStatForDays":
				this.GetTeacherAttendSchoolStatForDays(context);
				break;
			case "getTeacherSchoolAttendanceDetail":
				this.getTeacherSchoolAttendanceDetail(context);
				break;
			case "GetTeacherTotalStatForWeekDetail":
				this.GetTeacherTotalStatForWeekDetail(context);
				break;
			case "GetTeacherStatForWeekDetail":
				this.GetTeacherStatForWeekDetail(context);
				break;
			case "getStudentAttendanceDetail":
				this.GetStudentAttendanceDetail(context);
				break;
			case "getAbsentList":
				this.GetAbsentList(context);
				break;
			case "getTeacherAttendClassSchoolStatDay":
				this.GetTeacherAttendClassSchoolStatDay(context);
				break;
			case "getTeacherAttendClassSchoolStatWeek":
				this.GetTeacherAttendClassSchoolStatWeek(context);
				break;
			case "getTeacherAttendClassSchoolStatMonth":
				this.GetTeacherAttendClassSchoolStatMonth(context);
				break;
			case "getTeacherAttendClassSchoolStatTerm":
				this.GetTeacherAttendClassSchoolStatTerm(context);
				break;
			case "getSchoolCalendar":
				this.GetSchoolCalendar(context);
				break;
			case "getTeacherSubjectGradeStatDay":
				this.GetTeacherAttendClassGradeStatDay(context);
				break;
			case "getTeacherSubjectGradeStatWeek":
				this.GetTeacherAttendClassGradeStatWeek(context);
				break;
			case "getTeacherAttendClassGradeStatWeekDetail":
				this.GetTeacherAttendClassGradeStatWeekDetail(context);
				break;
			case "getTeacherSubjectGradeStatMonth":
				this.GetTeacherAttendClassGradeStatMonth(context);
				break;
			case "getTeacherAttendClassGradeStatTerm":
				this.GetTeacherAttendClassGradeStatTerm(context);
				break;
			case "getTeacherAttendClassGradeNormal":
				this.GetTeacherAttendClassGradeNormal(context);
				break;
			case "getTeacherAttendClassGradeLack":
				this.GetTeacherAttendClassGradeLack(context);
				break;
			case "getTeacherAttendClassGradeLate":
				this.GetTeacherAttendClassGradeLate(context);
				break;
			case "getTeacherAttendClassGradeNormalList":
				this.GetTeacherAttendClassGradeNormalList(context);
				break;
			case "getTeacherAttendClassGradeLackList":
				this.GetTeacherAttendClassGradeLackList(context);
				break;
			case "getTeacherAttendClassGradeLateList":
				this.GetTeacherAttendClassGradeLateList(context);
				break;
			case "getTeacherAttendClassSchoolLate":
				this.GetTeacherAttendClassSchoolLate(context);
				break;
			case "getTeacherAttendClassSchoolLateList":
				this.GetTeacherAttendClassSchoolLateList(context);
				break;
			case "getTeacherAttendClassSchoolLack":
				this.GetTeacherAttendClassSchoolLack(context);
				break;
			case "getTeacherAttendClassSchoolLackList":
				this.GetTeacherAttendClassSchoolLackList(context);
				break;
			case "getTeacherAttendClassSchoolNormal":
				this.GetTeacherAttendClassSchoolNormal(context);
				break;
			case "getTeacherAttendClassSchoolNormalList":
				this.GetTeacherAttendClassSchoolNormalList(context);
				break;
			case "getArriveSchoolAttendanceStudentConfig":
				this.GetArriveSchoolAttendanceStudentConfig(context);
				break;
			case "getstudentAttendClassList":
				this.GetstudentAttendClassList(context);
				break;
			case "updatestudentAttendClassStatus":
				this.UpdatestudentAttendClassStatus(context);
				break;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00004684 File Offset: 0x00002884
		private void GetArriveSchoolAttendanceStudentConfig(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			ECB.API.BLL.ecb_config ecb_config = new ECB.API.BLL.ecb_config();
			ECB.API.Model.ecb_config model = ecb_config.GetModel(columnId);
			if (model != null)
			{
				actionResult.code = true;
				actionResult.data = (model.IsArriveSchoolAttendance_stu == 1);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00004708 File Offset: 0x00002908
		private void SelectGradeClass(HttpContext context)
		{
			string text = context.Request.Form["ColumnId"];
			string teacherNo = context.Request.Form["TeacherNo"];
			string text2 = context.Request.Form["RoleLevel"];
			string text3 = string.Empty;
			DataTable dataTable = new DataTable();
			if (text2.Contains(4.ToString()))
			{
				dataTable = new ECB.API.BLL.JC_GradeInfos().GetGradeBySchoolId(text).Tables[0];
			}
			else
			{
				dataTable = new ECB.API.BLL.JC_Subjects().GetGradeByTeacher(int.Parse(text), teacherNo).Tables[0];
			}
			if (dataTable.Rows.Count > 0)
			{
				text3 = "[";
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					text3 += "{";
					text3 = text3 + "\"id\":\"" + dataRow["ID"].ToString() + "\",";
					text3 = text3 + "\"text\":\"" + dataRow["GradeName"].ToString() + "\",";
					DataTable dataTable2 = new ECB.API.BLL.JC_ClassInfos().GetClassList(" b.GradeId='" + dataRow["ID"].ToString() + "'").Tables[0];
					text3 += "\"children\":[";
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						text3 = text3 + "{\"id\":\"" + dataRow2["ID"].ToString() + "\",";
						text3 = text3 + "\"text\":\"" + dataRow2["ClassName"].ToString() + "\"},";
					}
					if (dataTable2.Rows.Count > 0)
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					text3 += "]},";
				}
				text3 = text3.Substring(0, text3.Length - 1);
				text3 += "]";
			}
			context.Response.Write(text3);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000049EC File Offset: 0x00002BEC
		private void Getcurrentclass(HttpContext context)
		{
			string text = context.Request.QueryString["ColumnId"];
			string teacherNo = context.Request.QueryString["TeacherNo"];
			string text2 = context.Request.QueryString["RoleLevel"];
			DataTable dataTable = this.bll_classkqstu.Getclass(int.Parse(text), teacherNo).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				context.Response.Write(JsonConvert.SerializeObject(dataTable));
			}
			else
			{
				DataTable dataTable2 = new DataTable();
				if (text2.Contains(4.ToString()))
				{
					dataTable2 = new ECB.API.BLL.JC_ClassInfos().GetClassBySchoolId(text, 1).Tables[0];
				}
				else
				{
					dataTable2 = new ECB.API.BLL.JC_Subjects().GetTeachClass(int.Parse(text), teacherNo, "").Tables[0];
				}
				DataTable dataTable3 = dataTable2.Clone();
				if (dataTable2.Rows.Count > 0)
				{
					DataRow dataRow = dataTable2.AsEnumerable().First<DataRow>();
					dataTable3.Rows.Add(dataRow.ItemArray);
					context.Response.Write(JsonConvert.SerializeObject(dataTable3));
				}
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00004B48 File Offset: 0x00002D48
		private void Getkqdetail(HttpContext context)
		{
			string text = context.Request.QueryString["status"];
			string text2 = context.Request.QueryString["ColumnId"];
			string text3 = context.Request.QueryString["ClassId"];
			string a = context.Request.QueryString["mode"];
			string s = context.Request.QueryString["date"];
			string text4 = context.Request.QueryString["classnum"];
			string strWhere;
			if (a == "day")
			{
				strWhere = string.Concat(new object[]
				{
					"a.ColumnId =",
					text2,
					" and a.ClassId = '",
					text3,
					"' and DATEDIFF(day,SignTime,'",
					DateTime.Parse(s),
					"') =0 and a.Status =",
					text,
					" and ClassNum = ",
					text4
				});
			}
			else if (a == "month")
			{
				strWhere = string.Concat(new object[]
				{
					"a.ColumnId =",
					text2,
					" and a.ClassId = '",
					text3,
					"' and DATEDIFF(month,SignTime,'",
					DateTime.Parse(s),
					"') =0 and a.Status =",
					text,
					" and ClassNum = ",
					text4
				});
			}
			else
			{
				strWhere = string.Concat(new object[]
				{
					"a.ColumnId =",
					text2,
					" and a.ClassId = '",
					text3,
					"' and DATEDIFF(week,SignTime,'",
					DateTime.Parse(s),
					"') =0 and a.Status =",
					text,
					" and ClassNum = ",
					text4
				});
			}
			DataTable value = this.bll_classkqstu.GetDetail(strWhere).Tables[0];
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy'-'MM'-'dd HH':'mm':'ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(value, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00004DA0 File Offset: 0x00002FA0
		private void GetClassKQStudent(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["ClassId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			if (empty != Guid.Empty)
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_classInfo.GetModel(empty);
				if (model != null)
				{
					if (dateTime == DateTime.MinValue)
					{
						dateTime = DateTime.Now;
					}
					ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
					ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(int.Parse(model.SchoolId), dateTime);
					int num;
					if (replaceSubject != null && replaceSubject.EndDate != null)
					{
						num = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
					}
					else
					{
						num = Convert.ToInt32(dateTime.DayOfWeek);
					}
					if (num == 0)
					{
						num = 7;
					}
					int recordCount = new ECB.API.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + empty + "'");
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(Convert.ToInt32(model.SchoolId));
					ECB.API.Model.JC_TimetableConfig model2 = this.bll_timeTableConfig.GetModel(curTerm.ID, num, 1);
					if (model2 != null)
					{
						DateTime dateTime2 = DateTime.Parse(model2.StartTime.ToString(dateTime.ToString("yyyy-MM-dd") + " HH:mm:ss"));
						int count = this.bllInterface.GetList("distinct UserId", "ecb_kq_class_student", string.Concat(new object[]
						{
							"  ClassId='",
							model.ID,
							"' and SignTime<'",
							dateTime2.Date.AddDays(1.0),
							"' AND SignTime>'",
							dateTime2.Date,
							"' "
						}), "").Tables[0].Rows.Count;
						int count2 = this.bllInterface.GetList("UserId", string.Format("ecb_kq_class_student WHERE  ClassId='{0}' and SignTime >='{1}' AND SignTime <='{2}' group by UserId having min(SignTime)>'{3}'", new object[]
						{
							model.ID,
							dateTime2.Date,
							dateTime2.Date.AddDays(1.0),
							dateTime2
						}), "", "").Tables[0].Rows.Count;
						int attendanceLeaveCount = this.bll_leave.GetAttendanceLeaveCount(model.ID, dateTime2);
						int value = recordCount - count - attendanceLeaveCount;
						Dictionary<string, int> dictionary = new Dictionary<string, int>();
						dictionary["daobanLate"] = count2;
						dictionary["daobanLeave"] = attendanceLeaveCount;
						dictionary["daobanLack"] = value;
						actionResult.obj1 = dictionary;
					}
					DataTable dataTable = new ECB.API.BLL.ecb_TimeTable().GetStateByDay(empty, dateTime, num, int.Parse(model.SchoolId)).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = dataTable;
						actionResult.obj = recordCount;
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "未获取到信息";
					}
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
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

		// Token: 0x06000025 RID: 37 RVA: 0x000051F4 File Offset: 0x000033F4
		private void GetKQClassDayDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			int classNum = 0;
			string text3 = context.Request.QueryString["classNum"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out classNum);
			}
			if (empty != Guid.Empty)
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_classInfo.GetModel(empty);
				if (model != null)
				{
					if (dateTime == DateTime.MinValue)
					{
						dateTime = DateTime.Now;
					}
					ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
					ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(int.Parse(model.SchoolId), dateTime);
					int num;
					if (replaceSubject != null && replaceSubject.EndDate != null)
					{
						num = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
					}
					else
					{
						num = Convert.ToInt32(dateTime.DayOfWeek);
					}
					if (num == 0)
					{
						num = 7;
					}
					DataTable data = this.bll_classkqstu.GetkqStudentList(model.ID, classNum, dateTime, int.Parse(model.SchoolId), num).Tables[0];
					actionResult.code = true;
					actionResult.data = data;
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00005408 File Offset: 0x00003608
		private void GetKQClassDaoBanDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime d = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out d);
			}
			int num = 0;
			string text3 = context.Request.QueryString["classNum"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out num);
			}
			if (empty != Guid.Empty)
			{
				if (d == DateTime.MinValue)
				{
					d = DateTime.Now;
				}
				int num2 = Convert.ToInt32(d.DayOfWeek);
				if (num2 == 0)
				{
				}
				ECB.API.Model.JC_ClassInfos model = this.bll_classInfo.GetModel(empty);
				if (model == null)
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00005568 File Offset: 0x00003768
		private void GetStudentAttendanceStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
			ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(num, dateTime);
			int num2;
			if (replaceSubject != null && replaceSubject.EndDate != null)
			{
				num2 = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
			}
			else
			{
				num2 = Convert.ToInt32(dateTime.DayOfWeek);
			}
			if (num2 == 0)
			{
				num2 = 7;
			}
			ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
			if (ecb_TimeTable.GetList(string.Concat(new object[]
			{
				" ColumnId=",
				num,
				" and Weekday=",
				num2
			})).Tables[0].Rows.Count > 0 && ecb_Event.GetHolidayCount(num, dateTime) <= 0)
			{
				ECB.API.Model.JC_TermInfos curTerm = this.bll_termInfo.GetCurTerm(num);
				ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
				DataTable dataTable = api_kq_inout.GetAttendSchoolStudentStat(num, curTerm.ID, CommonEnums.AttendStage.morning, CommonEnums.AttendanceType.IN, dateTime, num2).Tables[0];
				DataTable table = api_kq_inout.GetAttendSchoolStudentStat(num, curTerm.ID, CommonEnums.AttendStage.morning, CommonEnums.AttendanceType.OUT, dateTime, num2).Tables[0];
				DataTable table2 = api_kq_inout.GetAttendSchoolStudentStat(num, curTerm.ID, CommonEnums.AttendStage.afternoon, CommonEnums.AttendanceType.IN, dateTime, num2).Tables[0];
				DataTable table3 = api_kq_inout.GetAttendSchoolStudentStat(num, curTerm.ID, CommonEnums.AttendStage.afternoon, CommonEnums.AttendanceType.OUT, dateTime, num2).Tables[0];
				dataTable.Merge(table);
				dataTable.Merge(table2);
				dataTable.Merge(table3);
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.code = true;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000057C4 File Offset: 0x000039C4
		private void GetStudentAttendSchoolStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataTable dataTable;
			if (a == "1")
			{
				dataTable = this.bll_kq_class_teacher.GetStudentAttendSchoolForDay(num, date).Tables[0];
			}
			else
			{
				dataTable = this.bll_kq_class_teacher.GetStudentAttendSchoolForDaysStatis(num, dateTime, dateTime2);
			}
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = dataTable;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000059B0 File Offset: 0x00003BB0
		private void GetStudentClassAttendanceStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			Guid empty = Guid.Empty;
			DateTime dateTime = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			ECB.API.Model.JC_TermInfos curTerm2 = this.bll_termInfo.GetCurTerm(num);
			ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
			DataTable studentAttendSchoolGradeStatis;
			if (a == "1")
			{
				studentAttendSchoolGradeStatis = api_kq_inout.GetStudentAttendSchoolGradeStatis(num, stage, attendanceType, dateTime, dateTime, empty);
			}
			else
			{
				studentAttendSchoolGradeStatis = api_kq_inout.GetStudentAttendSchoolGradeStatis(num, stage, attendanceType, dateTime2, dateTime3, empty);
			}
			if (studentAttendSchoolGradeStatis != null && studentAttendSchoolGradeStatis.Rows.Count > 0)
			{
				actionResult.data = studentAttendSchoolGradeStatis;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00005C30 File Offset: 0x00003E30
		private void GetGrades(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			ECB.API.Model.JC_TermInfos curTerm2 = this.bll_termInfo.GetCurTerm(num);
			ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
			DataTable studentAttendSchoolGradeStatis;
			if (a == "1")
			{
				studentAttendSchoolGradeStatis = api_kq_inout.GetStudentAttendSchoolGradeStatis(num, stage, attendanceType, dateTime, dateTime, Guid.Empty);
			}
			else
			{
				studentAttendSchoolGradeStatis = api_kq_inout.GetStudentAttendSchoolGradeStatis(num, stage, attendanceType, dateTime2, dateTime3, Guid.Empty);
			}
			if (studentAttendSchoolGradeStatis != null && studentAttendSchoolGradeStatis.Rows.Count > 0)
			{
				actionResult.data = studentAttendSchoolGradeStatis;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005E8C File Offset: 0x0000408C
		private void getStudentClassAttendanceDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime minValue = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out minValue);
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			if (empty != Guid.Empty)
			{
				ECB.API.Model.JC_ClassInfos model = this.bll_classInfo.GetModel(empty);
				if (model != null)
				{
					DataSet studentAttendSchoolDayDetail = this.bll_Api_kq_inout.GetStudentAttendSchoolDayDetail(int.Parse(model.SchoolId), stage, attendanceType, minValue, model.ID);
					if (studentAttendSchoolDayDetail.Tables.Count > 0)
					{
						DataTable data = studentAttendSchoolDayDetail.Tables[0];
						DataTable obj = studentAttendSchoolDayDetail.Tables[1];
						DataTable obj2 = studentAttendSchoolDayDetail.Tables[2];
						DataTable obj3 = studentAttendSchoolDayDetail.Tables[3];
						actionResult.code = true;
						actionResult.data = data;
						actionResult.obj = obj3;
						actionResult.obj1 = obj2;
						actionResult.obj2 = obj;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000060B8 File Offset: 0x000042B8
		private void getStudentAttendSchoolDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			DataSet studentAttendSchoolLack = this.bll_Api_kq_inout.GetStudentAttendSchoolLack(num, stage, attendanceType, dateTime, dateTime2, empty);
			DataTable obj = studentAttendSchoolLack.Tables[0];
			DataTable obj2 = studentAttendSchoolLack.Tables[1];
			DataTable data = studentAttendSchoolLack.Tables[2];
			DataTable obj3 = studentAttendSchoolLack.Tables[3];
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj = obj2;
			actionResult.obj1 = obj3;
			actionResult.obj2 = obj;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000633C File Offset: 0x0000453C
		private void getStudentAttendSchoolDetailList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			DataSet studentAttendSchoolList = this.bll_Api_kq_inout.GetStudentAttendSchoolList(num, stage, attendanceType, dateTime, dateTime2, empty);
			actionResult.code = true;
			actionResult.data = studentAttendSchoolList.Tables[0];
			actionResult.obj = studentAttendSchoolList.Tables[1];
			actionResult.obj1 = studentAttendSchoolList.Tables[2];
			actionResult.obj2 = studentAttendSchoolList.Tables[3];
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000065DC File Offset: 0x000047DC
		private void getStudentClassAttendanceForDays(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime dateTime = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			if (a == "1")
			{
				DataSet dataSet = this.bll_classkqstu.GetStudentAttendClassForDay(num, dateTime, empty);
				if (dataSet != null && dataSet.Tables.Count > 0)
				{
					actionResult.code = true;
					actionResult.obj = dataSet.Tables[0];
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				DataSet dataSet = this.bll_classkqstu.GetStudentAttendClassForWeek(num, dateTime2, dateTime3, empty);
				if (dataSet != null && dataSet.Tables.Count > 0)
				{
					actionResult.code = true;
					actionResult.obj = dataSet.Tables[0];
					if (dataSet.Tables.Count > 1)
					{
						if (dataSet.Tables[1].Rows.Count > 0 && dataSet.Tables[0].Rows.Count == 0)
						{
							actionResult.obj = dataSet.Tables[1];
						}
						else
						{
							foreach (object obj in dataSet.Tables[1].Rows)
							{
								DataRow row = (DataRow)obj;
								int number = row.Field("num");
								int num2 = row.Field("total");
								int num3 = row.Field("normal");
								int num4 = row.Field("late");
								int num5 = row.Field("lack");
								int num6 = row.Field("leave");
								EnumerableRowCollection<DataRow> source = from stat in dataSet.Tables[0].AsEnumerable()
								where stat.Field("num") == number
								select stat;
								if (source.Count<DataRow>() > 0)
								{
									source.First<DataRow>()["total"] = source.First<DataRow>().Field("total") + num2;
									source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + num3;
									source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + num4;
									source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + num5;
									source.First<DataRow>()["leave"] = source.First<DataRow>().Field("leave") + num6;
								}
							}
						}
					}
				}
				else
				{
					actionResult.code = false;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00006AC8 File Offset: 0x00004CC8
		private void GetDaoBanKQDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime day = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out day))
			{
				day = DateTime.Now;
			}
			DataSet studentAttendClassForDay = this.bll_classkqstu.GetStudentAttendClassForDay(columnId, day, Guid.Empty);
			actionResult.code = true;
			actionResult.obj = studentAttendClassForDay.Tables[2];
			actionResult.obj1 = studentAttendClassForDay.Tables[4];
			actionResult.obj2 = studentAttendClassForDay.Tables[3];
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00006B9C File Offset: 0x00004D9C
		private void getStudentSubjectAttendanceDetailForDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnId);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			string s = context.Request.QueryString["num"];
			int pageIndex = 0;
			string text3 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out pageIndex);
			}
			int num = 0;
			string text4 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text4))
			{
				int.TryParse(text4, out num);
			}
			string a = context.Request.QueryString["tabIndex"];
			if (dateTime == DateTime.MinValue)
			{
				dateTime = DateTime.Now;
			}
			Guid empty = Guid.Empty;
			string text5 = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text5))
			{
				Guid.TryParse(text5, out empty);
			}
			DataTable obj = null;
			DataTable data = null;
			DataTable obj2 = null;
			int pageCount = 0;
			if (a == "0" || a == "1")
			{
				DataSet studentAttendClassForDayLackList = this.bll_classkqstu.GetStudentAttendClassForDayLackList(columnId, int.Parse(s), dateTime, num, pageIndex, empty);
				data = studentAttendClassForDayLackList.Tables[0];
				pageCount = (int)Math.Ceiling((double)int.Parse(studentAttendClassForDayLackList.Tables[1].Rows[0]["count"].ToString()) / (double)num);
			}
			if (a == "0" || a == "2")
			{
				DataSet studentAttendClassForDayLateList = this.bll_classkqstu.GetStudentAttendClassForDayLateList(columnId, int.Parse(s), dateTime, num, pageIndex, empty);
				obj = studentAttendClassForDayLateList.Tables[0];
				pageCount = (int)Math.Ceiling((double)int.Parse(studentAttendClassForDayLateList.Tables[1].Rows[0]["count"].ToString()) / (double)num);
			}
			DataSet studentAttendClassForDayNormalList = this.bll_classkqstu.GetStudentAttendClassForDayNormalList(columnId, int.Parse(s), dateTime, num, pageIndex, empty);
			if (a == "0" || a == "4")
			{
				obj2 = studentAttendClassForDayNormalList.Tables[0];
				pageCount = (int)Math.Ceiling((double)int.Parse(studentAttendClassForDayNormalList.Tables[1].Rows[0]["count"].ToString()) / (double)num);
			}
			DataTable obj3 = studentAttendClassForDayNormalList.Tables[2];
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj1 = obj;
			actionResult.obj2 = obj3;
			actionResult.obj3 = obj2;
			actionResult.pageCount = pageCount;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00006F28 File Offset: 0x00005128
		private void getStudentSubjectAttendanceListForDays(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			string text2 = context.Request.QueryString["startTime"];
			string text3 = context.Request.QueryString["endTime"];
			string text4 = context.Request.QueryString["num"];
			string s = context.Request.QueryString["date"];
			int pageIndex = 0;
			string text5 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text5))
			{
				int.TryParse(text5, out pageIndex);
			}
			int num2 = 0;
			string text6 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text6))
			{
				int.TryParse(text6, out num2);
			}
			string a = context.Request.QueryString["tabIndex"];
			DateTime date = DateTime.MinValue;
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			string a2 = context.Request.QueryString["dateType"];
			Guid empty = Guid.Empty;
			string text7 = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text7))
			{
				Guid.TryParse(text7, out empty);
			}
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a2 == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a2 == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a2 == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataTable data = null;
			DataTable obj = null;
			DataTable obj2 = null;
			DataTable obj3 = null;
			int pageCount = 0;
			if (!string.IsNullOrEmpty(text4))
			{
				if (int.Parse(text4) == 0)
				{
					DataSet dataSet = this.bll_classkqstu.GetStudentAttendInClassLackList(num, dateTime, dateTime2);
					data = dataSet.Tables[0];
					obj = dataSet.Tables[1];
					obj2 = dataSet.Tables[2];
				}
				else
				{
					DataSet dataSet = this.bll_classkqstu.GetStudentAttendClassLackList(num, int.Parse(text4), dateTime, dateTime2, num2, pageIndex, empty);
					if (a == "0" || a == "1")
					{
						data = dataSet.Tables[0];
						pageCount = (int)Math.Ceiling((double)int.Parse(dataSet.Tables[1].Rows[0]["count"].ToString()) / (double)num2);
					}
					obj2 = dataSet.Tables[2];
					if (a == "0" || a == "2")
					{
						DataSet studentAttendClassLateList = this.bll_classkqstu.GetStudentAttendClassLateList(num, int.Parse(text4), dateTime, dateTime2, num2, pageIndex, empty);
						obj = studentAttendClassLateList.Tables[0];
						pageCount = (int)Math.Ceiling((double)int.Parse(studentAttendClassLateList.Tables[1].Rows[0]["count"].ToString()) / (double)num2);
					}
					if (a == "0" || a == "4")
					{
						DataSet studentAttendClassNormalList = this.bll_classkqstu.GetStudentAttendClassNormalList(num, int.Parse(text4), dateTime, dateTime2, num2, pageIndex, empty);
						obj3 = studentAttendClassNormalList.Tables[0];
						pageCount = (int)Math.Ceiling((double)int.Parse(studentAttendClassNormalList.Tables[1].Rows[0]["count"].ToString()) / (double)num2);
					}
				}
			}
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj = obj;
			actionResult.obj1 = obj2;
			actionResult.obj2 = obj3;
			actionResult.pageCount = pageCount;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00007434 File Offset: 0x00005634
		private void getStudentAttendClassDetailList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			string text2 = context.Request.QueryString["num"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataTable data = null;
			DataTable dataTable = null;
			DataTable obj = null;
			DataTable obj2 = null;
			if (!string.IsNullOrEmpty(text2))
			{
				if (int.Parse(text2) == 0)
				{
					DataSet studentPersonalAttendClassLackList = this.bll_classkqstu.GetStudentPersonalAttendClassLackList(num, empty, dateTime, dateTime2);
					data = studentPersonalAttendClassLackList.Tables[0];
					if (studentPersonalAttendClassLackList.Tables.Count > 1)
					{
						if (studentPersonalAttendClassLackList.Tables[0].Rows.Count == 0 && studentPersonalAttendClassLackList.Tables[1].Rows.Count > 0)
						{
							data = studentPersonalAttendClassLackList.Tables[1];
						}
						else
						{
							studentPersonalAttendClassLackList.Tables[0].Merge(studentPersonalAttendClassLackList.Tables[1]);
							data = studentPersonalAttendClassLackList.Tables[0].Copy();
						}
					}
					DataSet studentPersonalAttendClassLateList = this.bll_classkqstu.GetStudentPersonalAttendClassLateList(num, empty, dateTime, dateTime2);
					dataTable = studentPersonalAttendClassLateList.Tables[0];
					if (studentPersonalAttendClassLateList.Tables.Count > 1)
					{
						if (studentPersonalAttendClassLateList.Tables[0].Rows.Count == 0 && studentPersonalAttendClassLateList.Tables[1].Rows.Count > 0)
						{
							dataTable = studentPersonalAttendClassLateList.Tables[1];
						}
						else
						{
							foreach (object obj3 in studentPersonalAttendClassLateList.Tables[1].Rows)
							{
								DataRow dataRow = (DataRow)obj3;
								DataRow dataRow2 = dataTable.NewRow();
								dataRow2["Weekday"] = dataRow["Weekday"];
								dataRow2["RecordDate"] = dataRow["RecordDate"];
								dataRow2["SignTime"] = Convert.ToDateTime(dataRow["RecordDate"]).ToString("yyyy-MM-dd " + dataRow["SignTime"].ToString());
								dataRow2["StartTime"] = dataRow["StartTime"].ToString();
								dataTable.Rows.Add(dataRow2);
							}
						}
					}
					DataSet studentPersonalAttendClassLeaveList = this.bll_classkqstu.GetStudentPersonalAttendClassLeaveList(num, empty, dateTime, dateTime2);
					obj = studentPersonalAttendClassLeaveList.Tables[0];
					if (studentPersonalAttendClassLeaveList.Tables.Count > 1)
					{
						if (studentPersonalAttendClassLeaveList.Tables[0].Rows.Count == 0 && studentPersonalAttendClassLeaveList.Tables[1].Rows.Count > 0)
						{
							obj = studentPersonalAttendClassLeaveList.Tables[1];
						}
						else
						{
							studentPersonalAttendClassLeaveList.Tables[0].Merge(studentPersonalAttendClassLeaveList.Tables[1]);
							obj = studentPersonalAttendClassLeaveList.Tables[0].Copy();
						}
					}
				}
				else
				{
					DataSet studentAttendClassList = this.bll_classkqstu.GetStudentAttendClassList(num, int.Parse(text2), dateTime, dateTime2, empty);
					data = studentAttendClassList.Tables[0];
					dataTable = studentAttendClassList.Tables[1];
					obj = studentAttendClassList.Tables[2];
					obj2 = studentAttendClassList.Tables[3];
				}
			}
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj = dataTable;
			actionResult.obj1 = obj;
			actionResult.obj2 = obj2;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000079F0 File Offset: 0x00005BF0
		private void GetStudentAttendInClass(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime dateTime = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "1")
			{
				dateTime3 = (dateTime2 = dateTime);
			}
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			DataSet studentAttendInClassStat = this.bll_classkqstu.GetStudentAttendInClassStat(num, dateTime2, dateTime3, empty);
			if (studentAttendInClassStat != null && studentAttendInClassStat.Tables.Count > 0)
			{
				actionResult.data = studentAttendInClassStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00007BF8 File Offset: 0x00005DF8
		private void GetStudentAttendInClassByGrade(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "1")
			{
				dateTime3 = (dateTime2 = dateTime);
			}
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			DataTable dataTable = this.bll_classkqstu.GetStudentAttendInClassByGradeStat(num, dateTime2, dateTime3).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00007DD4 File Offset: 0x00005FD4
		private void GetStudentAttendInClassByClass(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			DateTime dateTime = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["gradeId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "1")
			{
				dateTime3 = (dateTime2 = dateTime);
			}
			if (a == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			DataTable dataTable = this.bll_classkqstu.GetStudentAttendInClassByClassStat(num, dateTime2, dateTime3, empty).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.code = true;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00007FE4 File Offset: 0x000061E4
		private void GetStudentAttendInClassListForDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnId);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			int pageIndex = 0;
			string text3 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out pageIndex);
			}
			int num = 0;
			string text4 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text4))
			{
				int.TryParse(text4, out num);
			}
			string a = context.Request.QueryString["tabIndex"];
			if (dateTime == DateTime.MinValue)
			{
				dateTime = DateTime.Now;
			}
			Guid empty = Guid.Empty;
			string text5 = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text5))
			{
				Guid.TryParse(text5, out empty);
			}
			DataTable obj = null;
			DataTable data = null;
			DataTable obj2 = null;
			DataTable obj3 = null;
			int num2 = 0;
			int pageCount = 0;
			if (a == "0" || a == "1")
			{
				data = this.bll_classkqstu.GetStudentAttendInClassDayList(columnId, empty, 3, dateTime, num, pageIndex, out num2).Tables[0];
				pageCount = (int)Math.Ceiling((double)num2 / (double)num);
			}
			if (a == "0" || a == "2")
			{
				obj = this.bll_classkqstu.GetStudentAttendInClassDayList(columnId, empty, 2, dateTime, num, pageIndex, out num2).Tables[0];
				pageCount = (int)Math.Ceiling((double)num2 / (double)num);
			}
			if (a == "0" || a == "3")
			{
				obj2 = this.bll_classkqstu.GetStudentAttendInClassDayList(columnId, empty, 4, dateTime, num, pageIndex, out num2).Tables[0];
				pageCount = (int)Math.Ceiling((double)num2 / (double)num);
			}
			if (a == "0" || a == "4")
			{
				obj3 = this.bll_classkqstu.GetStudentAttendInClassDayList(columnId, empty, 1, dateTime, num, pageIndex, out num2).Tables[0];
				pageCount = (int)Math.Ceiling((double)num2 / (double)num);
			}
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj1 = obj;
			actionResult.obj2 = obj2;
			actionResult.obj3 = obj3;
			actionResult.pageCount = pageCount;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00008314 File Offset: 0x00006514
		private void GetStudentAttendInClassListForDays(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			string s = context.Request.QueryString["date"];
			int pageIndex = 0;
			string text2 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out pageIndex);
			}
			int num2 = 0;
			string text3 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out num2);
			}
			string a = context.Request.QueryString["tabIndex"];
			DateTime dateTime = DateTime.MinValue;
			if (!DateTime.TryParse(s, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			string a2 = context.Request.QueryString["dateType"];
			Guid empty = Guid.Empty;
			string text4 = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text4))
			{
				Guid.TryParse(text4, out empty);
			}
			DateTime dateTime2 = DateTime.Now;
			DateTime dateTime3 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a2 == "1")
			{
				dateTime3 = (dateTime2 = dateTime);
			}
			if (a2 == "2")
			{
				dateTime2 = this.GetWeekFirstDay(dateTime);
				dateTime3 = this.GetWeekLastDay(dateTime);
			}
			if (a2 == "3")
			{
				dateTime2 = this.GetMonthFirstDay(dateTime);
				dateTime3 = this.GetMonthLastDay(dateTime);
			}
			if (a2 == "4")
			{
				dateTime2 = curTerm.BeginDate;
				dateTime3 = curTerm.EndDate;
			}
			if (dateTime2 < curTerm.BeginDate)
			{
				dateTime2 = curTerm.BeginDate;
			}
			if (dateTime3 > curTerm.EndDate)
			{
				dateTime3 = curTerm.EndDate;
			}
			DataTable obj = null;
			DataTable data = null;
			DataTable obj2 = null;
			DataTable obj3 = null;
			int num3 = 0;
			int pageCount = 0;
			if (a == "0" || a == "1")
			{
				data = this.bll_classkqstu.GetStudentAttendInClassDaysList(num, empty, 3, dateTime2, dateTime3, num2, pageIndex, out num3).Tables[0];
				pageCount = (int)Math.Ceiling((double)num3 / (double)num2);
			}
			if (a == "0" || a == "2")
			{
				obj = this.bll_classkqstu.GetStudentAttendInClassDaysList(num, empty, 2, dateTime2, dateTime3, num2, pageIndex, out num3).Tables[0];
				pageCount = (int)Math.Ceiling((double)num3 / (double)num2);
			}
			if (a == "0" || a == "3")
			{
				obj2 = this.bll_classkqstu.GetStudentAttendInClassDaysList(num, empty, 4, dateTime2, dateTime3, num2, pageIndex, out num3).Tables[0];
				pageCount = (int)Math.Ceiling((double)num3 / (double)num2);
			}
			if (a == "0" || a == "4")
			{
				obj3 = this.bll_classkqstu.GetStudentAttendInClassDaysList(num, empty, 1, dateTime2, dateTime3, num2, pageIndex, out num3).Tables[0];
				pageCount = (int)Math.Ceiling((double)num3 / (double)num2);
			}
			actionResult.code = true;
			actionResult.data = data;
			actionResult.obj = obj;
			actionResult.obj1 = obj2;
			actionResult.obj2 = obj3;
			actionResult.pageCount = pageCount;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00008744 File Offset: 0x00006944
		private void GetStudentAttendInClassDetailList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["userId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			string text2 = context.Request.QueryString["tabIndex"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			int status = 3;
			string text3 = text2;
			if (text3 != null)
			{
				if (!(text3 == "1"))
				{
					if (!(text3 == "2"))
					{
						if (!(text3 == "3"))
						{
							if (text3 == "4")
							{
								status = 1;
							}
						}
						else
						{
							status = 4;
						}
					}
					else
					{
						status = 2;
					}
				}
				else
				{
					status = 3;
				}
			}
			DataTable data = this.bll_classkqstu.GetStudentAttendInClassDetailList(num, empty, status, dateTime, dateTime2).Tables[0];
			actionResult.code = true;
			actionResult.data = data;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000089B8 File Offset: 0x00006BB8
		private void GetStudentAttendanceDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			int pageIndex = 0;
			string text2 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out pageIndex);
			}
			int pageSize = 0;
			string text3 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out pageSize);
			}
			DateTime dateTime = DateTime.MinValue;
			string text4 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text4))
			{
				DateTime.TryParse(text4, out dateTime);
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage attendStage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendanceType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			if (num != 0)
			{
				if (dateTime == DateTime.MinValue)
				{
					dateTime = DateTime.Now;
				}
				int num2 = Convert.ToInt32(dateTime.DayOfWeek);
				if (num2 == 0)
				{
					num2 = 7;
				}
				ECB.API.Model.JC_TermInfos curTerm = this.bll_termInfo.GetCurTerm(num);
				DataTable dataTable = this.bllInterface.GetList("convert(nvarchar(100),min(StartTime),24) startTime,convert(nvarchar(100),max(endtime),24)  endTime", string.Concat(new object[]
				{
					"(select case LessonType when 0 then 1 else LessonType end LessonType,StartTime,endtime from JC_TimetableConfig where TermID='",
					curTerm.ID,
					"' and Weekday=",
					num2,
					") a"
				}), " a.LessonType='" + (int)attendStage + "' group by LessonType", "").Tables[0];
				DataTable obj = this.bll_Api_kq_inout.GetStudentLeaveList(curTerm.ID, num, attendStage, attendanceType, dateTime, num2).Tables[0];
				DataTable dataTable2 = this.bllInterface.GetList("b.UserId,b.Photo,b.CName,a.*,d.ClassName", string.Format("(SELECT UserId,case AttendanceType when 1 then MIN(ReadDateTime) else MAX(ReadDateTime) end ReadDateTime FROM api_kq_inout WHERE AttendanceStatus=1 AND AttendStage={0} AND AttendanceType={1} and datediff(day,ReadDateTime,'{2}')=0  AND UserId IN (SELECT ID FROM dbo.JC_StudentInfos WHERE ColumnId='{3}' and AttendSchoolCode<>'2') GROUP BY UserId,AttendanceType) a LEFT  JOIN dbo.aspnet_Membership b ON a.UserId=b.UserId left join JC_StudentInfos c on a.UserId=c.ID left join JC_ClassInfos d on c.ClassID=d.ID", new object[]
				{
					(int)attendStage,
					(int)attendanceType,
					dateTime,
					num
				}), "", "a.ReadDateTime desc").Tables[0];
				dataTable2.Columns.Add("time", typeof(string));
				if (dataTable2.Rows.Count > 0)
				{
					string text5 = dateTime.ToString("yyyy-MM-dd " + dataTable.Rows[0]["startTime"].ToString());
					string text6 = dateTime.ToString("yyyy-MM-dd " + dataTable.Rows[0]["endTime"].ToString());
					string value3 = (attendanceType == CommonEnums.AttendanceType.IN) ? text5 : text6;
					foreach (object obj2 in dataTable2.Rows)
					{
						DataRow dataRow = (DataRow)obj2;
						dataRow["time"] = value3;
					}
				}
				ActionResult studentAttendanceAbsent = this.GetStudentAttendanceAbsent(num, dateTime, (int)attendStage, (int)attendanceType, pageIndex, pageSize, num2);
				actionResult.code = true;
				actionResult.obj = obj;
				if (studentAttendanceAbsent.code)
				{
					actionResult.obj1 = studentAttendanceAbsent.data;
					actionResult.pageCount = studentAttendanceAbsent.pageCount;
				}
				actionResult.obj2 = dataTable2;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00008E1C File Offset: 0x0000701C
		private void GetAbsentList(HttpContext context)
		{
			int columnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnId);
			}
			int pageIndex = 0;
			string text2 = context.Request.QueryString["pageIndex"];
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out pageIndex);
			}
			int pageSize = 0;
			string text3 = context.Request.QueryString["pageSize"];
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out pageSize);
			}
			DateTime minValue = DateTime.MinValue;
			string text4 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text4))
			{
				DateTime.TryParse(text4, out minValue);
			}
			string value = context.Request.QueryString["stage"];
			CommonEnums.AttendStage stage = (CommonEnums.AttendStage)Enum.Parse(typeof(CommonEnums.AttendStage), value);
			string value2 = context.Request.QueryString["attendType"];
			CommonEnums.AttendanceType attendType = (CommonEnums.AttendanceType)Enum.Parse(typeof(CommonEnums.AttendanceType), value2);
			ActionResult studentAttendanceAbsent = this.GetStudentAttendanceAbsent(columnId, minValue, (int)stage, (int)attendType, pageIndex, pageSize, 0);
			context.Response.Write(JsonConvert.SerializeObject(studentAttendanceAbsent));
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00008F70 File Offset: 0x00007170
		private ActionResult GetStudentAttendanceAbsent(int columnId, DateTime date, int stage, int attendType, int pageIndex, int pageSize, int weekDay = 0)
		{
			ActionResult actionResult = new ActionResult();
			string showField = "UserId,CName,a.Photo,c.ClassName";
			string text = "aspnet_Membership a left join JC_StudentInfos b on a.UserId=b.ID left join JC_ClassInfos c on b.ClassID=c.ID";
			string text2 = string.Concat(new object[]
			{
				" UserId in (select ID from JC_StudentInfos a where a.ColumnId='",
				columnId,
				"' and a.AttendSchoolCode<>'2' and not exists(select * from api_kq_inout b where b.UserId=a.ID and datediff(day,b.ReadDateTime,'",
				date,
				"')=0 and b.AttendStage='",
				stage,
				"' and b.AttendanceType='",
				attendType,
				"')"
			});
			if (weekDay != 0)
			{
				object obj = text2;
				text2 = string.Concat(new object[]
				{
					obj,
					" and exists (SELECT * from ecb_TimeTable where ClassId=a.ClassID and Weekday=",
					weekDay,
					")"
				});
			}
			text2 += ")";
			string orderField = "CName";
			int count = GetRecordByPageOrder.GetCount(text, text2, null);
			int pageCount = (int)Math.Ceiling((double)count / (double)pageSize);
			DataTable dataTable = GetRecordByPageOrder.GetList(text, pageSize, pageIndex, showField, text2, orderField, null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				actionResult.data = dataTable;
				actionResult.pageCount = pageCount;
				actionResult.code = true;
			}
			else
			{
				actionResult.code = false;
			}
			return actionResult;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000090CC File Offset: 0x000072CC
		private void GetTeacherAttendClassSchoolStatDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DataSet teacherAttendClassSchoolStatForDay = this.bll_Api_kq_inout.GetTeacherAttendClassSchoolStatForDay(columnId, date);
			if (teacherAttendClassSchoolStatForDay != null && teacherAttendClassSchoolStatForDay.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassSchoolStatForDay.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00009194 File Offset: 0x00007394
		private void GetTeacherAttendClassSchoolStatWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DateTime weekFirstDay = this.GetWeekFirstDay(date);
			DateTime weekLastDay = this.GetWeekLastDay(date);
			DataSet teacherAttendClassSchoolStatForWeek = this.bll_Api_kq_inout.GetTeacherAttendClassSchoolStatForWeek(columnId, weekFirstDay, weekLastDay);
			if (teacherAttendClassSchoolStatForWeek != null && teacherAttendClassSchoolStatForWeek.Tables.Count > 0)
			{
				actionResult.code = true;
				int num = 0;
				if (teacherAttendClassSchoolStatForWeek.Tables[0].Rows.Count > 0)
				{
					num = (int)teacherAttendClassSchoolStatForWeek.Tables[0].Compute("max(Number)", "");
				}
				actionResult.data = teacherAttendClassSchoolStatForWeek.Tables[0];
				actionResult.obj = weekFirstDay.ToString("yyyy-MM-dd");
				actionResult.obj2 = num;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000092E0 File Offset: 0x000074E0
		private void GetTeacherAttendClassSchoolStatMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DateTime monthFirstDay = this.GetMonthFirstDay(date);
			DateTime monthLastDay = this.GetMonthLastDay(date);
			DataSet teacherAttendClassSchoolStatForMonth = this.bll_Api_kq_inout.GetTeacherAttendClassSchoolStatForMonth(columnId, monthFirstDay, monthLastDay);
			if (teacherAttendClassSchoolStatForMonth != null && teacherAttendClassSchoolStatForMonth.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassSchoolStatForMonth.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600003F RID: 63 RVA: 0x000093C0 File Offset: 0x000075C0
		private void GetTeacherAttendClassSchoolStatTerm(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassSchoolStatForMonth = this.bll_Api_kq_inout.GetTeacherAttendClassSchoolStatForMonth(columnId, begin, end);
			if (teacherAttendClassSchoolStatForMonth != null && teacherAttendClassSchoolStatForMonth.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassSchoolStatForMonth.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000094C0 File Offset: 0x000076C0
		private void GetTeacherAttendClassSchoolNormal(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassNormal = this.bll_Api_kq_inout.GetTeacherAttendClassNormal(columnId, number, begin, end);
			if (teacherAttendClassNormal != null && teacherAttendClassNormal.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassNormal.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassNormal.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000096B4 File Offset: 0x000078B4
		private void GetTeacherAttendClassSchoolNormalList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassNormalList = this.bll_Api_kq_inout.GetTeacherAttendClassNormalList(columnId, number, empty, begin, end);
			if (teacherAttendClassNormalList != null && teacherAttendClassNormalList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassNormalList.Tables[0];
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000983C File Offset: 0x00007A3C
		private void GetTeacherAttendClassSchoolLack(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLack = this.bll_Api_kq_inout.GetTeacherAttendClassLack(columnId, number, begin, end);
			if (teacherAttendClassLack != null && teacherAttendClassLack.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassLack.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassLack.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00009A30 File Offset: 0x00007C30
		private void GetTeacherAttendClassSchoolLackList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLackList = this.bll_Api_kq_inout.GetTeacherAttendClassLackList(columnId, number, empty, begin, end);
			if (teacherAttendClassLackList != null && teacherAttendClassLackList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassLackList.Tables[0];
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00009BB8 File Offset: 0x00007DB8
		private void GetTeacherAttendClassSchoolLate(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLate = this.bll_Api_kq_inout.GetTeacherAttendClassLate(columnId, number, begin, end);
			if (teacherAttendClassLate != null && teacherAttendClassLate.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassLate.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassLate.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00009DAC File Offset: 0x00007FAC
		private void GetTeacherAttendClassSchoolLateList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int number = 0;
			string s2 = context.Request.QueryString["number"];
			int.TryParse(s2, out number);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s3 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s3, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s4 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s4, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLateList = this.bll_Api_kq_inout.GetTeacherAttendClassLateList(columnId, number, empty, begin, end);
			if (teacherAttendClassLateList != null && teacherAttendClassLateList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassLateList.Tables[0];
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00009F34 File Offset: 0x00008134
		private void GetTeacherAttendClassGradeStatDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime dateTime = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			DataSet teacherAttendClassGradeStat = this.bll_Api_kq_inout.GetTeacherAttendClassGradeStat(columnId, dateTime, dateTime);
			if (teacherAttendClassGradeStat != null && teacherAttendClassGradeStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassGradeStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000A000 File Offset: 0x00008200
		private void GetTeacherAttendClassGradeStatWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DateTime weekFirstDay = this.GetWeekFirstDay(date);
			DateTime weekLastDay = this.GetWeekLastDay(date);
			DataSet teacherAttendClassGradeStat = this.bll_Api_kq_inout.GetTeacherAttendClassGradeStat(columnId, weekFirstDay, weekLastDay);
			if (teacherAttendClassGradeStat != null && teacherAttendClassGradeStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassGradeStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x0000A0E0 File Offset: 0x000082E0
		private void GetTeacherAttendClassGradeStatWeekDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DateTime weekFirstDay = this.GetWeekFirstDay(date);
			DateTime weekLastDay = this.GetWeekLastDay(date);
			DataSet teacherAttendClassSchoolStatForWeekDetail = this.bll_Api_kq_inout.GetTeacherAttendClassSchoolStatForWeekDetail(columnId, empty, weekFirstDay, weekLastDay);
			if (teacherAttendClassSchoolStatForWeekDetail != null && teacherAttendClassSchoolStatForWeekDetail.Tables.Count > 0)
			{
				teacherAttendClassSchoolStatForWeekDetail.Tables[0].PrimaryKey = new DataColumn[]
				{
					teacherAttendClassSchoolStatForWeekDetail.Tables[0].Columns["Weekday"],
					teacherAttendClassSchoolStatForWeekDetail.Tables[0].Columns["Number"]
				};
				if (teacherAttendClassSchoolStatForWeekDetail.Tables.Count > 1)
				{
					teacherAttendClassSchoolStatForWeekDetail.Tables[1].PrimaryKey = new DataColumn[]
					{
						teacherAttendClassSchoolStatForWeekDetail.Tables[1].Columns["Weekday"],
						teacherAttendClassSchoolStatForWeekDetail.Tables[1].Columns["Number"]
					};
					teacherAttendClassSchoolStatForWeekDetail.Tables[0].Merge(teacherAttendClassSchoolStatForWeekDetail.Tables[1]);
					foreach (object obj in teacherAttendClassSchoolStatForWeekDetail.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow["total"] == DBNull.Value)
						{
							dataRow["total"] = 0;
						}
						if (dataRow["normal"] == DBNull.Value)
						{
							dataRow["normal"] = 0;
						}
						if (dataRow["late"] == DBNull.Value)
						{
							dataRow["late"] = 0;
						}
					}
				}
				actionResult.code = true;
				int num = 0;
				if (teacherAttendClassSchoolStatForWeekDetail.Tables[0].Rows.Count > 0)
				{
					num = (int)teacherAttendClassSchoolStatForWeekDetail.Tables[0].Compute("max(Number)", "");
				}
				actionResult.data = teacherAttendClassSchoolStatForWeekDetail.Tables[0];
				actionResult.obj = weekFirstDay.ToString("yyyy-MM-dd");
				actionResult.obj2 = num;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000A454 File Offset: 0x00008654
		private void GetTeacherAttendClassGradeStatMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			DateTime monthFirstDay = this.GetMonthFirstDay(date);
			DateTime monthLastDay = this.GetMonthLastDay(date);
			DataSet teacherAttendClassGradeStat = this.bll_Api_kq_inout.GetTeacherAttendClassGradeStat(columnId, monthFirstDay, monthLastDay);
			if (teacherAttendClassGradeStat != null && teacherAttendClassGradeStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassGradeStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000A534 File Offset: 0x00008734
		private void GetTeacherAttendClassGradeStatTerm(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassGradeStat = this.bll_Api_kq_inout.GetTeacherAttendClassGradeStat(columnId, begin, end);
			if (teacherAttendClassGradeStat != null && teacherAttendClassGradeStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassGradeStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000A634 File Offset: 0x00008834
		private void GetTeacherAttendClassGradeNormal(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassNormal = this.bll_Api_kq_inout.GetTeacherAttendClassNormal(columnId, empty, begin, end);
			if (teacherAttendClassNormal != null && teacherAttendClassNormal.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassNormal.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassNormal.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000A82C File Offset: 0x00008A2C
		private void GetTeacherAttendClassGradeNormalList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			Guid empty2 = Guid.Empty;
			string input2 = context.Request.QueryString["userId"];
			Guid.TryParse(input2, out empty2);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassNormalList = this.bll_Api_kq_inout.GetTeacherAttendClassNormalList(columnId, empty, empty2, begin, end);
			if (teacherAttendClassNormalList != null && teacherAttendClassNormalList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassNormalList.Tables[0];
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

		// Token: 0x0600004D RID: 77 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		private void GetTeacherAttendClassGradeLack(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLack = this.bll_Api_kq_inout.GetTeacherAttendClassLack(columnId, empty, begin, end);
			if (teacherAttendClassLack != null && teacherAttendClassLack.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassLack.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassLack.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000ABB0 File Offset: 0x00008DB0
		private void GetTeacherAttendClassGradeLackList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			Guid empty2 = Guid.Empty;
			string input2 = context.Request.QueryString["userId"];
			Guid.TryParse(input2, out empty2);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLackList = this.bll_Api_kq_inout.GetTeacherAttendClassLackList(columnId, empty, empty2, begin, end);
			if (teacherAttendClassLackList != null && teacherAttendClassLackList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassLackList.Tables[0];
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

		// Token: 0x0600004F RID: 79 RVA: 0x0000AD3C File Offset: 0x00008F3C
		private void GetTeacherAttendClassGradeLate(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLate = this.bll_Api_kq_inout.GetTeacherAttendClassLate(columnId, empty, begin, end);
			if (teacherAttendClassLate != null && teacherAttendClassLate.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherAttendClassLate.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendClassLate.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000AF34 File Offset: 0x00009134
		private void GetTeacherAttendClassGradeLateList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["gradeId"];
			Guid.TryParse(input, out empty);
			Guid empty2 = Guid.Empty;
			string input2 = context.Request.QueryString["userId"];
			Guid.TryParse(input2, out empty2);
			DateTime begin = DateTime.MinValue;
			string s2 = context.Request.QueryString["firstDay"];
			if (!DateTime.TryParse(s2, out begin))
			{
				begin = DateTime.Now;
			}
			DateTime end = DateTime.MinValue;
			string s3 = context.Request.QueryString["lastDay"];
			if (!DateTime.TryParse(s3, out end))
			{
				end = DateTime.Now;
			}
			DataSet teacherAttendClassLateList = this.bll_Api_kq_inout.GetTeacherAttendClassLateList(columnId, empty, empty2, begin, end);
			if (teacherAttendClassLateList != null && teacherAttendClassLateList.Tables[0].Rows.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = teacherAttendClassLateList.Tables[0];
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000B0C0 File Offset: 0x000092C0
		private void GetTeacherAttendSchoolStatForDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime dateTime = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out dateTime))
			{
				dateTime = DateTime.Now;
			}
			ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
			ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(num, dateTime);
			int num2;
			if (replaceSubject != null && replaceSubject.EndDate != null)
			{
				num2 = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
			}
			else
			{
				num2 = Convert.ToInt32(dateTime.DayOfWeek);
			}
			if (num2 == 0)
			{
				num2 = 7;
			}
			ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
			if (ecb_TimeTable.GetList(string.Concat(new object[]
			{
				" ColumnId=",
				num,
				" and Weekday=",
				num2
			})).Tables[0].Rows.Count > 0 && ecb_Event.GetHolidayCount(num, dateTime) <= 0 && dateTime <= DateTime.Now)
			{
				DataSet teacherAttendSchoolStatForDay = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatForDay(num, dateTime);
				if (teacherAttendSchoolStatForDay != null && teacherAttendSchoolStatForDay.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = teacherAttendSchoolStatForDay.Tables[0];
					if (teacherAttendSchoolStatForDay.Tables.Count > 1)
					{
						actionResult.obj1 = teacherAttendSchoolStatForDay.Tables[1];
					}
				}
			}
			else
			{
				actionResult.code = false;
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000B304 File Offset: 0x00009504
		private void GetTeacherAttendSchoolStatForDays(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataSet teacherAttendSchoolStatForDays = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatForDays(num, dateTime, dateTime2);
			if (teacherAttendSchoolStatForDays != null && teacherAttendSchoolStatForDays.Tables[0].Rows.Count > 0)
			{
				if (teacherAttendSchoolStatForDays.Tables.Count > 1)
				{
					int num2 = teacherAttendSchoolStatForDays.Tables[1].Rows[0].Field("total");
					int num3 = teacherAttendSchoolStatForDays.Tables[1].Rows[0].Field("actual");
					int num4 = teacherAttendSchoolStatForDays.Tables[1].Rows[0].Field("absent");
					int num5 = teacherAttendSchoolStatForDays.Tables[1].Rows[0].Field("late");
					int num6 = teacherAttendSchoolStatForDays.Tables[1].Rows[0].Field("normal");
					if (teacherAttendSchoolStatForDays.Tables[0].Rows.Count == 0)
					{
						DataRow dataRow = teacherAttendSchoolStatForDays.Tables[0].NewRow();
						dataRow["total"] = num2;
						dataRow["actual"] = num3;
						dataRow["absent"] = num4;
						dataRow["late"] = num5;
						dataRow["normal"] = num6;
						teacherAttendSchoolStatForDays.Tables[0].Rows.Add(dataRow);
					}
					else
					{
						DataRow dataRow2 = teacherAttendSchoolStatForDays.Tables[0].Rows[0];
						dataRow2["total"] = dataRow2.Field("total") + num2;
						dataRow2["actual"] = dataRow2.Field("actual") + num3;
						dataRow2["absent"] = dataRow2.Field("absent") + num4;
						dataRow2["late"] = dataRow2.Field("late") + num5;
						dataRow2["normal"] = dataRow2.Field("normal") + num6;
					}
				}
				actionResult.code = true;
				actionResult.data = teacherAttendSchoolStatForDays.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000B720 File Offset: 0x00009920
		private void getTeacherSchoolAttendanceDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			int pageSize = int.Parse(context.Request.QueryString["PageSize"]);
			int pageIndex = int.Parse(context.Request.QueryString["PageIndex"]);
			string text3 = context.Request.QueryString["tabIndex"];
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			if (model != null)
			{
				if (dateTime == DateTime.MinValue)
				{
					dateTime = DateTime.Now;
				}
				ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
				ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(num, dateTime);
				int num2;
				if (replaceSubject != null && replaceSubject.EndDate != null)
				{
					num2 = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
				}
				else
				{
					num2 = Convert.ToInt32(dateTime.DayOfWeek);
				}
				if (num2 == 0)
				{
					num2 = 7;
				}
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				if (ecb_TimeTable.GetList(string.Concat(new object[]
				{
					" ColumnId=",
					num,
					" and Weekday=",
					num2
				})).Tables[0].Rows.Count > 0 && ecb_Event.GetHolidayCount(num, dateTime) <= 0)
				{
					ECB.API.BLL.ecb_config ecb_config = new ECB.API.BLL.ecb_config();
					ECB.API.Model.ecb_config model2 = ecb_config.GetModel(num);
					string obj = dateTime.ToString("yyyy-MM-dd " + model2.TeaWorkTime);
					ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
					DataTable obj2 = null;
					if (string.IsNullOrEmpty(text3) || text3 == "1")
					{
						obj2 = GetRecordByPageOrder.GetList(string.Concat(new object[]
						{
							"(select UserId,MIN(SignTime) SignTime from ecb_kq_class_teacher where ColumnId='",
							model.ColumnID,
							"' and DATEDIFF(DAY,SignTime,'",
							dateTime,
							"')=0 and ClassNum=0 and status=2 GROUP BY UserId) b  LEFT JOIN  dbo.aspnet_Membership a ON a.UserId=b.UserId left join UserInfos c on b.UserId=c.UserID where b.UserId is not null"
						}), pageSize, pageIndex, "a.CName,a.Photo,c.UserTypeName,b.*,c.UserNo", "", "b.SignTime desc", null).Tables[0];
					}
					DataTable obj3 = null;
					if (string.IsNullOrEmpty(text3) || text3 == "2")
					{
						obj3 = GetRecordByPageOrder.GetList(" aspnet_Membership a left join UserInfos b on a.UserId=b.UserId", pageSize, pageIndex, "a.UserId,CName,Photo,b.UserTypeName,b.UserNo", string.Concat(new object[]
						{
							"a.UserId in (SELECT UserID FROM  dbo.UserInfos b where ColumnID=",
							model.ColumnID,
							" and not exists (select * from ecb_kq_class_teacher c where c.UserId=b.UserId and datediff(day,c.SignTime,'",
							dateTime,
							"')=0 and c.ClassNum=0))"
						}), "CName", null).Tables[0];
					}
					DataTable obj4 = null;
					if (string.IsNullOrEmpty(text3) || text3 == "3")
					{
						obj4 = GetRecordByPageOrder.GetList(string.Concat(new object[]
						{
							"(select UserId,MIN(SignTime) SignTime from ecb_kq_class_teacher where ColumnId='",
							model.ColumnID,
							"' and DATEDIFF(DAY,SignTime,'",
							dateTime,
							"')=0 and ClassNum=0 and status=1 GROUP BY UserId) b  LEFT JOIN  dbo.aspnet_Membership a ON a.UserId=b.UserId where b.UserId is not null"
						}), pageSize, pageIndex, "a.CName,a.Photo,b.*", "", "b.SignTime", null).Tables[0];
					}
					ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
					DataTable data = api_kq_inout.GetTeacherAttendSchoolTotalStat(num, dateTime).Tables[0];
					actionResult.code = true;
					actionResult.obj1 = obj2;
					actionResult.obj2 = obj3;
					actionResult.obj3 = obj4;
					actionResult.data = data;
					actionResult.obj = obj;
				}
				else
				{
					actionResult.code = false;
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000BBC0 File Offset: 0x00009DC0
		private void GetTeacherTotalStatForWeekDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataTable dataTable = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLack(num, dateTime, dateTime2).Tables[0];
			DataTable dataTable2 = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLate(num, dateTime, dateTime2, 2).Tables[0];
			DataTable dataTable3 = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLate(num, dateTime, dateTime2, 1).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			if (dataTable2 != null && dataTable2.Rows.Count > 0)
			{
				foreach (object obj2 in dataTable2.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			if (dataTable3 != null && dataTable3.Rows.Count > 0)
			{
				foreach (object obj3 in dataTable3.Rows)
				{
					DataRow dataRow = (DataRow)obj3;
					if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
				}
			}
			ECB.API.BLL.ecb_config ecb_config = new ECB.API.BLL.ecb_config();
			ECB.API.Model.ecb_config model = ecb_config.GetModel(num);
			string teaWorkTime = model.TeaWorkTime;
			actionResult.code = true;
			actionResult.data = dataTable;
			actionResult.obj = dataTable2;
			actionResult.obj1 = dataTable3;
			actionResult.obj2 = teaWorkTime;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000C048 File Offset: 0x0000A248
		private void GetTeacherStatForWeekDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			string text = context.Request.QueryString["userId"];
			string a = context.Request.QueryString["dateType"];
			DateTime dateTime = DateTime.Now;
			DateTime dateTime2 = DateTime.Now;
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (a == "2")
			{
				dateTime = this.GetWeekFirstDay(date);
				dateTime2 = this.GetWeekLastDay(date);
			}
			if (a == "3")
			{
				dateTime = this.GetMonthFirstDay(date);
				dateTime2 = this.GetMonthLastDay(date);
			}
			if (a == "4")
			{
				dateTime = curTerm.BeginDate;
				dateTime2 = curTerm.EndDate;
			}
			if (dateTime < curTerm.BeginDate)
			{
				dateTime = curTerm.BeginDate;
			}
			if (dateTime2 > curTerm.EndDate)
			{
				dateTime2 = curTerm.EndDate;
			}
			DataTable dataTable = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLackList(num, dateTime, dateTime2, new Guid(text)).Tables[0];
			if (dateTime2 >= DateTime.Now && DateTime.Now >= dateTime)
			{
				DateTime now = DateTime.Now;
				ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
				ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(num, now);
				int num2;
				if (replaceSubject != null && replaceSubject.EndDate != null)
				{
					num2 = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
				}
				else
				{
					num2 = Convert.ToInt32(now.DayOfWeek);
				}
				if (num2 == 0)
				{
					num2 = 7;
				}
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				if (ecb_TimeTable.GetList(string.Concat(new object[]
				{
					" ColumnId=",
					num,
					" and Weekday=",
					num2
				})).Tables[0].Rows.Count > 0 && ecb_Event.GetHolidayCount(num, now) <= 0)
				{
					ECB.API.BLL.ecb_kq_class_teacher ecb_kq_class_teacher = new ECB.API.BLL.ecb_kq_class_teacher();
					if (ecb_kq_class_teacher.GetList(" UserId='" + text + "' and datediff(day,SignTime,GETDATE())=0 and ClassNum=0 ").Tables[0].Rows.Count == 0)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["RecordDate"] = DateTime.Now.ToString("yyyy-MM-dd");
						dataTable.Rows.Add(dataRow);
					}
				}
			}
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				dataTable.DefaultView.Sort = "RecordDate";
				dataTable = dataTable.DefaultView.ToTable();
			}
			DataTable obj = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLateList(num, dateTime, dateTime2, new Guid(text), 2).Tables[0];
			DataTable obj2 = this.bll_Api_kq_inout.GetTeacherAttendSchoolStatLateList(num, dateTime, dateTime2, new Guid(text), 1).Tables[0];
			actionResult.code = true;
			actionResult.data = dataTable;
			actionResult.obj = obj;
			actionResult.obj1 = obj2;
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000C448 File Offset: 0x0000A648
		private void GetSchoolCalendar(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int schoolColumnId = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out schoolColumnId);
			}
			ECB.API.BLL.JC_TermInfos jc_TermInfos = new ECB.API.BLL.JC_TermInfos();
			ECB.API.Model.JC_TermInfos curTerm = jc_TermInfos.GetCurTerm(schoolColumnId);
			if (curTerm != null)
			{
				actionResult.code = true;
				actionResult.obj = curTerm;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		private void GetstudentAttendClassList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["classid"];
			string s = context.Request.QueryString["number"];
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.JC_ClassInfos model = this.bll_classInfo.GetModel(new Guid(g));
			if (model != null)
			{
				int num = int.Parse(model.SchoolId);
				ECB.API.BLL.ecb_Event ecb_Event = new ECB.API.BLL.ecb_Event();
				ECB.API.Model.ecb_Event replaceSubject = ecb_Event.GetReplaceSubject(num, date);
				int num2;
				if (replaceSubject != null && replaceSubject.EndDate != null)
				{
					num2 = Convert.ToInt32(replaceSubject.EndDate.Value.DayOfWeek);
				}
				else
				{
					num2 = Convert.ToInt32(date.DayOfWeek);
				}
				if (num2 == 0)
				{
					num2 = 7;
				}
				DataTable data = this.bll_classkqstu.getClassAttendStudentList(num, num2, int.Parse(s), model.ID, date).Tables[0];
				actionResult.code = true;
				actionResult.data = data;
			}
			else
			{
				actionResult.code = false;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000C650 File Offset: 0x0000A850
		private void UpdatestudentAttendClassStatus(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["attendId"];
			int num = 0;
			string text = context.Request.QueryString["status"];
			string text2 = context.Request.QueryString["startTime"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			this.model_classkqstu = this.bll_classkqstu.GetModel(new Guid(g));
			if (this.model_classkqstu != null)
			{
				this.model_classkqstu.Status = num;
				if (num == 1)
				{
					this.model_classkqstu.SignTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text2)));
				}
				if (num == 2)
				{
					text2 = Convert.ToDateTime(text2).AddMinutes(1.0).ToString("HH:mm:ss");
					this.model_classkqstu.SignTime = new DateTime?(Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd " + text2)));
				}
				if (this.bll_classkqstu.Update(this.model_classkqstu))
				{
					actionResult.code = true;
					actionResult.msg = "更改成功！";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "更改失败！";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "更改失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0000C810 File Offset: 0x0000AA10
		private DateTime GetWeekFirstDay(DateTime date)
		{
			int num = Convert.ToInt32(date.DayOfWeek);
			num = ((num == 0) ? 6 : (num - 1));
			int num2 = -1 * num;
			string value = date.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000C864 File Offset: 0x0000AA64
		public DateTime GetWeekLastDay(DateTime date)
		{
			int num = Convert.ToInt32(date.DayOfWeek);
			num = ((num == 0) ? 7 : num);
			int num2 = 7 - num;
			string value = date.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000C8B4 File Offset: 0x0000AAB4
		private DateTime GetMonthFirstDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day));
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		private DateTime GetMonthLastDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day)).AddMonths(1).AddSeconds(-1.0);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600005D RID: 93 RVA: 0x0000C918 File Offset: 0x0000AB18
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000014 RID: 20
		private ECB.API.Model.ecb_kq_class_student model_classkqstu = new ECB.API.Model.ecb_kq_class_student();

		// Token: 0x04000015 RID: 21
		private Interface bllInterface = new Interface();

		// Token: 0x04000016 RID: 22
		private ECB.API.BLL.ecb_kq_class_student bll_classkqstu = new ECB.API.BLL.ecb_kq_class_student();

		// Token: 0x04000017 RID: 23
		private ECB.API.BLL.JC_ClassInfos bll_classInfo = new ECB.API.BLL.JC_ClassInfos();

		// Token: 0x04000018 RID: 24
		private ECB.API.BLL.JC_TimetableConfig bll_timeTableConfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x04000019 RID: 25
		private ECB.API.BLL.JC_TermInfos bll_termInfo = new ECB.API.BLL.JC_TermInfos();

		// Token: 0x0400001A RID: 26
		private ECB.API.BLL.JC_Leaves bll_leave = new ECB.API.BLL.JC_Leaves();

		// Token: 0x0400001B RID: 27
		private ECB.API.BLL.api_kq_inout bll_Api_kq_inout = new ECB.API.BLL.api_kq_inout();

		// Token: 0x0400001C RID: 28
		private ECB.API.BLL.ecb_kq_class_teacher bll_kq_class_teacher = new ECB.API.BLL.ecb_kq_class_teacher();

		// Token: 0x0400001D RID: 29
		private string _type = "";

		// Token: 0x02000007 RID: 7
		private class CollapseEntity
		{
			// Token: 0x1700000A RID: 10
			// (get) Token: 0x0600005F RID: 95 RVA: 0x0000C9B0 File Offset: 0x0000ABB0
			// (set) Token: 0x06000060 RID: 96 RVA: 0x0000C9C7 File Offset: 0x0000ABC7
			public string name { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000061 RID: 97 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
			// (set) Token: 0x06000062 RID: 98 RVA: 0x0000C9E7 File Offset: 0x0000ABE7
			public string id { get; set; }

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000063 RID: 99 RVA: 0x0000C9F0 File Offset: 0x0000ABF0
			// (set) Token: 0x06000064 RID: 100 RVA: 0x0000CA07 File Offset: 0x0000AC07
			public string no { get; set; }

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000065 RID: 101 RVA: 0x0000CA10 File Offset: 0x0000AC10
			// (set) Token: 0x06000066 RID: 102 RVA: 0x0000CA27 File Offset: 0x0000AC27
			public string parentId { get; set; }

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000067 RID: 103 RVA: 0x0000CA30 File Offset: 0x0000AC30
			// (set) Token: 0x06000068 RID: 104 RVA: 0x0000CA47 File Offset: 0x0000AC47
			public string path { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000069 RID: 105 RVA: 0x0000CA50 File Offset: 0x0000AC50
			// (set) Token: 0x0600006A RID: 106 RVA: 0x0000CA67 File Offset: 0x0000AC67
			public string normal { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600006B RID: 107 RVA: 0x0000CA70 File Offset: 0x0000AC70
			// (set) Token: 0x0600006C RID: 108 RVA: 0x0000CA87 File Offset: 0x0000AC87
			public string late { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600006D RID: 109 RVA: 0x0000CA90 File Offset: 0x0000AC90
			// (set) Token: 0x0600006E RID: 110 RVA: 0x0000CAA7 File Offset: 0x0000ACA7
			public string absent { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600006F RID: 111 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
			// (set) Token: 0x06000070 RID: 112 RVA: 0x0000CAC7 File Offset: 0x0000ACC7
			public string leave { get; set; }

			// Token: 0x0400001E RID: 30
			public List<class_kq_statistics.CollapseEntity> childs = new List<class_kq_statistics.CollapseEntity>();
		}
	}
}
