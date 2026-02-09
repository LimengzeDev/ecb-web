using System;
using System.Data;
using System.Linq;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000050 RID: 80
	public class student_kq_statistics : IHttpHandler
	{
		// Token: 0x0600034B RID: 843 RVA: 0x000406B0 File Offset: 0x0003E8B0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			string text2 = text;
			switch (text2)
			{
			case "getStudentKQConfig":
				this.GetStudentKQConfig(context);
				break;
			case "getStudentPersonalAttendClassForDay":
				this.GetStudentPersonalAttendClassForDay(context);
				break;
			case "getStudentPersonalAttendClassForWeek":
				this.GetStudentPersonalAttendClassForWeek(context);
				break;
			case "getStudentPersonalAttendClassForDays":
				this.GetStudentPersonalAttendClassForDays(context);
				break;
			case "getStudentAttendClassSubjectLateStat":
				this.GetStudentAttendClassSubjectLateStat(context);
				break;
			case "getStudentAttendClassSubjectLateList":
				this.GetStudentAttendClassSubjectLateList(context);
				break;
			case "getStudentAttendClassSubjectLackStat":
				this.GetStudentAttendClassSubjectLackStat(context);
				break;
			case "getStudentAttendClassSubjectLackList":
				this.GetStudentAttendClassSubjectLackList(context);
				break;
			case "getStudentAttendClassSubjectNormalStat":
				this.GetStudentAttendClassSubjectNormalStat(context);
				break;
			case "getStudentAttendClassSubjectNormalList":
				this.GetStudentAttendClassSubjectNormalList(context);
				break;
			case "getStudentAttendClassSubjectLeaveList":
				this.GetStudentAttendClassSubjectLeaveList(context);
				break;
			case "getStudentAttendClassLackList":
				this.GetStudentAttendClassLackList(context);
				break;
			case "getStudentAttendClassLateList":
				this.GetStudentAttendClassLateList(context);
				break;
			case "getStudentAttendClassLeaveList":
				this.GetStudentAttendClassLeaveList(context);
				break;
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0004088C File Offset: 0x0003EA8C
		private void GetStudentKQConfig(HttpContext context)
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
				actionResult.data = model.IsArriveSchoolAttendance_stu;
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0004090C File Offset: 0x0003EB0C
		private void GetStudentPersonalAttendClassForDay(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			Guid.TryParse(input, out empty);
			DateTime day = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out day))
			{
				day = DateTime.Now;
			}
			DataSet studentPersonalAttendClassForDay = this.bll_kq_class_student.GetStudentPersonalAttendClassForDay(columnId, empty, day);
			if (studentPersonalAttendClassForDay != null && studentPersonalAttendClassForDay.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassForDay.Tables[0];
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

		// Token: 0x0600034E RID: 846 RVA: 0x00040A6C File Offset: 0x0003EC6C
		private void GetStudentPersonalAttendClassForWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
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
			DataSet studentPersonalAttendClassForWeek = this.bll_kq_class_student.GetStudentPersonalAttendClassForWeek(columnId, empty, begin, end);
			if (studentPersonalAttendClassForWeek != null && studentPersonalAttendClassForWeek.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassForWeek.Tables[0];
				if (studentPersonalAttendClassForWeek.Tables.Count > 1)
				{
					foreach (object obj in studentPersonalAttendClassForWeek.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int weekday = dataRow.Field("Weekday");
						int number = dataRow.Field("Number");
						string a = dataRow["Status"].ToString();
						EnumerableRowCollection<DataRow> source = from stat in studentPersonalAttendClassForWeek.Tables[0].AsEnumerable()
						where stat.Field("Weekday") == weekday && stat.Field("num") == number
						select stat;
						if (source.Count<DataRow>() > 0)
						{
							if (a == "1")
							{
								source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + 1;
							}
							if (a == "2")
							{
								source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + 1;
							}
							else if (a == "3")
							{
								source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + 1;
							}
							else if (a == "4")
							{
								source.First<DataRow>()["leave"] = source.First<DataRow>().Field("leave") + 1;
							}
						}
						else
						{
							DataRow dataRow2 = studentPersonalAttendClassForWeek.Tables[0].NewRow();
							dataRow2["num"] = dataRow["Number"];
							dataRow2["late"] = 0;
							dataRow2["normal"] = 0;
							dataRow2["lack"] = 0;
							if (a == "1")
							{
								dataRow2["normal"] = 1;
							}
							if (a == "2")
							{
								dataRow2["late"] = 1;
							}
							else if (a == "3")
							{
								dataRow2["lack"] = 1;
							}
							else if (a == "4")
							{
								dataRow2["leave"] = 1;
							}
							dataRow2["StartTime"] = dataRow["StartTime"];
							dataRow2["EndTime"] = dataRow["EndTime"];
							dataRow2["RecordDate"] = dataRow["RecordDate"];
							dataRow2["Weekday"] = dataRow["Weekday"];
							dataRow2["SubjectName"] = dataRow["SubjectName"];
							dataRow2["SignTime"] = dataRow["SignTime"];
							studentPersonalAttendClassForWeek.Tables[0].Rows.Add(dataRow2);
						}
					}
				}
				int num = 0;
				int num2 = 0;
				if (studentPersonalAttendClassForWeek.Tables[0].Rows.Count > 0)
				{
					num = (int)studentPersonalAttendClassForWeek.Tables[0].Compute("max(num)", "");
					num2 = (int)studentPersonalAttendClassForWeek.Tables[0].Compute("max(Weekday)", "");
					num2 = ((num2 < 5) ? 5 : num2);
				}
				actionResult.obj = num;
				actionResult.obj2 = num2;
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

		// Token: 0x0600034F RID: 847 RVA: 0x00041074 File Offset: 0x0003F274
		private void GetStudentPersonalAttendClassForDays(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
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
			DataSet studentPersonalAttendClassForDays = this.bll_kq_class_student.GetStudentPersonalAttendClassForDays(columnId, empty, begin, end);
			if (studentPersonalAttendClassForDays != null && studentPersonalAttendClassForDays.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassForDays.Tables[0];
				if (studentPersonalAttendClassForDays.Tables.Count > 1)
				{
					foreach (object obj in studentPersonalAttendClassForDays.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						int number = dataRow.Field("Number");
						string a = dataRow["Status"].ToString();
						EnumerableRowCollection<DataRow> source = from stat in studentPersonalAttendClassForDays.Tables[0].AsEnumerable()
						where stat.Field("num") == number
						select stat;
						if (source.Count<DataRow>() > 0)
						{
							source.First<DataRow>()["total"] = source.First<DataRow>().Field("total") + 1;
							if (a == "1")
							{
								source.First<DataRow>()["normal"] = source.First<DataRow>().Field("normal") + 1;
							}
							if (a == "2")
							{
								source.First<DataRow>()["late"] = source.First<DataRow>().Field("late") + 1;
							}
							else if (a == "3")
							{
								source.First<DataRow>()["lack"] = source.First<DataRow>().Field("lack") + 1;
							}
							else if (a == "4")
							{
								source.First<DataRow>()["leave"] = source.First<DataRow>().Field("leave") + 1;
							}
						}
						else
						{
							DataRow dataRow2 = studentPersonalAttendClassForDays.Tables[0].NewRow();
							dataRow2["num"] = dataRow["Number"];
							dataRow2["late"] = 0;
							dataRow2["normal"] = 0;
							dataRow2["lack"] = 0;
							dataRow2["total"] = 1;
							if (a == "1")
							{
								dataRow2["normal"] = 1;
							}
							if (a == "2")
							{
								dataRow2["late"] = 1;
							}
							else if (a == "3")
							{
								dataRow2["lack"] = 1;
							}
							else if (a == "4")
							{
								dataRow2["leave"] = 1;
							}
							dataRow2["StartTime"] = dataRow["StartTime"];
							dataRow2["EndTime"] = dataRow["EndTime"];
							dataRow2["RecordDate"] = dataRow["RecordDate"];
							dataRow2["Weekday"] = dataRow["Weekday"];
							dataRow2["SubjectName"] = dataRow["SubjectName"];
							dataRow2["SignTime"] = dataRow["SignTime"];
							studentPersonalAttendClassForDays.Tables[0].Rows.Add(dataRow2);
						}
					}
				}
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

		// Token: 0x06000350 RID: 848 RVA: 0x000415E0 File Offset: 0x0003F7E0
		private void GetStudentAttendClassSubjectNormalStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectNormalStat = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectNormalStat(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectNormalStat != null && studentPersonalAttendClassSubjectNormalStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectNormalStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00041734 File Offset: 0x0003F934
		private void GetStudentAttendClassSubjectNormalList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectNormalList = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectNormalList(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectNormalList != null && studentPersonalAttendClassSubjectNormalList.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectNormalList.Tables[0];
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

		// Token: 0x06000352 RID: 850 RVA: 0x000418B0 File Offset: 0x0003FAB0
		private void GetStudentAttendClassSubjectLackStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectLackStat = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectLackStat(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectLackStat != null && studentPersonalAttendClassSubjectLackStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectLackStat.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00041A04 File Offset: 0x0003FC04
		private void GetStudentAttendClassSubjectLackList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectLackList = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectLackList(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectLackList != null && studentPersonalAttendClassSubjectLackList.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectLackList.Tables[0];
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

		// Token: 0x06000354 RID: 852 RVA: 0x00041B80 File Offset: 0x0003FD80
		private void GetStudentAttendClassSubjectLateStat(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectLateStat = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectLateStat(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectLateStat != null && studentPersonalAttendClassSubjectLateStat.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectLateStat.Tables[0];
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

		// Token: 0x06000355 RID: 853 RVA: 0x00041CFC File Offset: 0x0003FEFC
		private void GetStudentAttendClassSubjectLateList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			DataSet studentPersonalAttendClassSubjectLateList = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectLateList(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectLateList != null && studentPersonalAttendClassSubjectLateList.Tables.Count > 0)
			{
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectLateList.Tables[0];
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

		// Token: 0x06000356 RID: 854 RVA: 0x00041EAC File Offset: 0x000400AC
		private void GetStudentAttendClassSubjectLeaveList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			int classNum = 0;
			string s2 = context.Request.QueryString["classNum"];
			int.TryParse(s2, out classNum);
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
			begin = DateTime.Parse(begin.ToString("yyyy-MM-dd") + " 00:00:00");
			end = DateTime.Parse(end.ToString("yyyy-MM-dd") + " 23:59:59");
			DataSet studentPersonalAttendClassSubjectLeaveList = this.bll_kq_class_student.GetStudentPersonalAttendClassSubjectLeaveList(columnId, empty, classNum, begin, end);
			if (studentPersonalAttendClassSubjectLeaveList != null && studentPersonalAttendClassSubjectLeaveList.Tables.Count > 0)
			{
				if (studentPersonalAttendClassSubjectLeaveList.Tables.Count > 1)
				{
					foreach (object obj in studentPersonalAttendClassSubjectLeaveList.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string id = dataRow["ID"].ToString();
						EnumerableRowCollection<DataRow> source = from leave in studentPersonalAttendClassSubjectLeaveList.Tables[0].AsEnumerable()
						where leave["ID"].ToString() == id
						select leave;
						if (source.Count<DataRow>() == 0)
						{
							studentPersonalAttendClassSubjectLeaveList.Tables[0].Rows.Add(dataRow.ItemArray);
						}
					}
				}
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassSubjectLeaveList.Tables[0];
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

		// Token: 0x06000357 RID: 855 RVA: 0x00042168 File Offset: 0x00040368
		private void GetStudentAttendClassLackList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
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
			DataSet studentPersonalAttendClassLackList = this.bll_kq_class_student.GetStudentPersonalAttendClassLackList(columnId, empty, begin, end);
			if (studentPersonalAttendClassLackList != null && studentPersonalAttendClassLackList.Tables.Count > 0)
			{
				if (studentPersonalAttendClassLackList.Tables.Count > 1)
				{
					studentPersonalAttendClassLackList.Tables[0].Rows.Add(studentPersonalAttendClassLackList.Tables[1].Rows[0].ItemArray);
				}
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassLackList.Tables[0];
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

		// Token: 0x06000358 RID: 856 RVA: 0x0004230C File Offset: 0x0004050C
		private void GetStudentAttendClassLateList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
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
			DataSet studentPersonalAttendClassLateList = this.bll_kq_class_student.GetStudentPersonalAttendClassLateList(columnId, empty, begin, end);
			if (studentPersonalAttendClassLateList != null && studentPersonalAttendClassLateList.Tables.Count > 0)
			{
				if (studentPersonalAttendClassLateList.Tables.Count > 1)
				{
					studentPersonalAttendClassLateList.Tables[0].Rows.Add(studentPersonalAttendClassLateList.Tables[1].Rows[0].ItemArray);
				}
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassLateList.Tables[0];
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

		// Token: 0x06000359 RID: 857 RVA: 0x000424E4 File Offset: 0x000406E4
		private void GetStudentAttendClassLeaveList(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnId = 0;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out columnId);
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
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
			begin = DateTime.Parse(begin.ToString("yyyy-MM-dd") + " 00:00:00");
			end = DateTime.Parse(end.ToString("yyyy-MM-dd") + " 23:59:59");
			DataSet studentPersonalAttendClassLeaveList = this.bll_kq_class_student.GetStudentPersonalAttendClassLeaveList(columnId, empty, begin, end);
			if (studentPersonalAttendClassLeaveList != null && studentPersonalAttendClassLeaveList.Tables.Count > 0)
			{
				if (studentPersonalAttendClassLeaveList.Tables.Count > 1)
				{
					foreach (object obj in studentPersonalAttendClassLeaveList.Tables[1].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string id = dataRow["ID"].ToString();
						EnumerableRowCollection<DataRow> source = from leave in studentPersonalAttendClassLeaveList.Tables[0].AsEnumerable()
						where leave["ID"].ToString() == id
						select leave;
						if (source.Count<DataRow>() == 0)
						{
							studentPersonalAttendClassLeaveList.Tables[0].Rows.Add(dataRow.ItemArray);
						}
					}
				}
				actionResult.code = true;
				actionResult.data = studentPersonalAttendClassLeaveList.Tables[0];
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

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0004277C File Offset: 0x0004097C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400017C RID: 380
		private ECB.API.BLL.ecb_kq_class_student bll_kq_class_student = new ECB.API.BLL.ecb_kq_class_student();
	}
}
