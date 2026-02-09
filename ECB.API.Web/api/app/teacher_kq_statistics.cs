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
	// Token: 0x02000055 RID: 85
	public class teacher_kq_statistics : IHttpHandler
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00046190 File Offset: 0x00044390
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "getTeacherKQweek":
					this.getTeacherKQweek(context);
					break;
				case "getTeacherKQdetail":
					this.getTeacherKQdetail(context);
					break;
				case "getTeacherClassAttendanceDetail":
					this.getTeacherClassAttendanceDetail(context);
					break;
				case "getTeacherClassAttendance":
					this.getTeacherClassAttendance(context);
					break;
				case "getTeacherClassAttendanceForWeek":
					this.getTeacherClassAttendanceForWeek(context);
					break;
				case "getTeacherClassAttendanceForMonth":
					this.getTeacherClassAttendanceForMonth(context);
					break;
				case "getTeacherClassAttendanceForTerm":
					this.getTeacherClassAttendanceForTerm(context);
					break;
				case "getTeacherClassAttendanceDetailList":
					this.getTeacherClassAttendanceDetailList(context);
					break;
				case "getStudentSchoolAttendance":
					this.getStudentSchoolAttendance(context);
					break;
				case "getStudentSchoolAttendanceForWeek":
					this.getStudentSchoolAttendanceForWeek(context);
					break;
				case "getStudentSchoolAttendanceForMonth":
					this.getStudentSchoolAttendanceForMonth(context);
					break;
				case "getStudentSchoolAttendanceForTerm":
					this.getStudentSchoolAttendanceForTerm(context);
					break;
				case "getStudentSchoolAttendanceDetail":
					this.getStudentSchoolAttendanceDetail(context);
					break;
				case "getAttendCode":
					this.getAttendCode(context);
					break;
				case "getTeacherPersonalAttendSchoolForDay":
					this.GetTeacherPersonalAttendSchoolForDay(context);
					break;
				case "getTeacherPersonalAttendSchoolForDays":
					this.GetTeacherPersonalAttendSchoolForDays(context);
					break;
				case "getTeacherPersonalAttendSchoolLackList":
					this.GetTeacherPersonalAttendSchoolLackList(context);
					break;
				case "getTeacherPersonalAttendSchoolLateList":
					this.GetTeacherPersonalAttendSchoolLateList(context);
					break;
				case "getTeacherPersonalAttendSchoolNormalList":
					this.GetTeacherPersonalAttendSchoolNormalList(context);
					break;
				}
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00046410 File Offset: 0x00044610
		private void getTeacherKQweek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["userName"];
			string a = context.Request.QueryString["isTeacher"];
			string text3 = context.Request.QueryString["columnId"];
			string text4 = context.Request.QueryString["mode"];
			string text5 = context.Request.QueryString["date"];
			int num;
			if (!string.IsNullOrEmpty(text3) && int.TryParse(text3, out num))
			{
				if (!string.IsNullOrEmpty(text))
				{
					int[] array = new int[7];
					actionResult.maxLenght = 0;
					DateTime dateStart = DateTime.Parse(text5.Split(new char[]
					{
						','
					})[0]);
					DateTime dateTime = DateTime.Parse(text5.Split(new char[]
					{
						','
					})[1]);
					int num2 = this.DateDiff(dateStart, dateTime) + 1;
					if (DateTime.Compare(DateTime.Now, DateTime.Parse(text5.Split(new char[]
					{
						','
					})[1])) < 0)
					{
						dateTime = DateTime.Now;
					}
					string strWhere = string.Concat(new object[]
					{
						"ColumnId =",
						num,
						" and UserId ='",
						text,
						"' and SignTime>='",
						dateStart.ToString("yyyy-MM-dd HH:mm:ss:fff"),
						"' and SignTime<='",
						dateTime.ToString("yyyy-MM-dd HH:mm:ss:fff"),
						"' "
					});
					List<teacher_kq_statistics.CollapseEntity> list = new List<teacher_kq_statistics.CollapseEntity>();
					if (!(a == "true"))
					{
						this.model_StudentInfos = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(text));
					}
					int i = 0;
					while (i < num2)
					{
						string text6 = dateStart.AddDays((double)i).DayOfWeek.ToString();
						int weekday = 0;
						string text7 = text6;
						switch (text7)
						{
						case "Monday":
							array[0]++;
							weekday = 1;
							break;
						case "Tuesday":
							array[1]++;
							weekday = 2;
							break;
						case "Wednesday":
							array[2]++;
							weekday = 3;
							break;
						case "Thursday":
							array[3]++;
							weekday = 4;
							break;
						case "Friday":
							array[4]++;
							weekday = 5;
							break;
						case "Saturday":
							array[5]++;
							weekday = 6;
							break;
						case "Sunday":
							array[6]++;
							weekday = 7;
							break;
						}
						IL_3A1:
						if (DateTime.Compare(dateStart.AddDays((double)i), dateTime) <= 0)
						{
							DataTable dataTable;
							if (a == "true")
							{
								dataTable = this.bll_kq_class_teacher.GetQueQinList(weekday, dateStart.AddDays((double)i).ToString("yyyy-MM-dd"), text2).Tables[0];
							}
							else
							{
								dataTable = this.bll_kq_class_teacher.GetQueQinList(weekday, dateStart.AddDays((double)i).ToString("yyyy-MM-dd"), text, this.model_StudentInfos.ClassID.ToString()).Tables[0];
							}
							DataRow[] array2 = dataTable.Select("StartTime<='" + dateTime.ToString("yyyy-MM-dd HH:mm:ss:fff") + "'");
							foreach (DataRow dataRow in array2)
							{
								teacher_kq_statistics.CollapseEntity item = new teacher_kq_statistics.CollapseEntity
								{
									ClassNum = (int)dataRow["Number"],
									Photo = dataRow["Photo"].ToString(),
									ClassName = dataRow["ClassName"].ToString(),
									DictText = dataRow["DictText"].ToString(),
									SignTime = dataRow["StartTime"].ToString()
								};
								list.Add(item);
							}
						}
						i++;
						continue;
						goto IL_3A1;
					}
					list.Reverse();
					DataTable dataTable2;
					DataTable dataTable3;
					if (a == "true")
					{
						dataTable2 = this.bll_kq_class_teacher.GetTimeTableList(text2, num).Tables[0];
						dataTable3 = this.bll_kq_class_teacher.Getusercount(strWhere).Tables[0];
					}
					else
					{
						dataTable2 = this.bll_kq_class_teacher.GetTimeTableList(this.model_StudentInfos.ClassID, num).Tables[0];
						dataTable3 = this.bll_kq_class_teacher.Getusercount_stu(strWhere).Tables[0];
					}
					for (i = 0; i < array.Count<int>(); i++)
					{
						if (dataTable2.Select("Weekday=" + (i + 1)).Count<DataRow>() > 0)
						{
							actionResult.maxLenght += int.Parse(dataTable2.Select("Weekday=" + (i + 1))[0]["WeekdayCount"].ToString()) * array[i];
						}
					}
					if (dataTable3.Rows.Count > 0 || list.Count > 0)
					{
						dataTable3.Columns.Add("statustext");
						foreach (object obj in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							dataRow2["statustext"] = CommonEnums.Getkq_Status(dataRow2["Status"].ToString());
						}
						actionResult.code = true;
						actionResult.data = dataTable3;
						actionResult.obj = list;
						actionResult.pageCount = list.Count;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600037E RID: 894 RVA: 0x00046BE4 File Offset: 0x00044DE4
		private void getTeacherKQdetail(HttpContext context)
		{
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["pageSize"];
			string text2 = context.Request.QueryString["userId"];
			string a = context.Request.QueryString["isTeacher"];
			string text3 = context.Request.QueryString["columnId"];
			string text4 = context.Request.QueryString["status"];
			string text5 = context.Request.QueryString["date"];
			int num;
			if (!string.IsNullOrEmpty(text3) && int.TryParse(text3, out num))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					string showField = "a.*,b.ClassName,c.DictText,CONVERT(varchar(10),SignTime,120) as day";
					string text6 = "ecb_kq_class_teacher a left join JC_ClassInfos b on a.ClassId=b.ID ";
					if (a != "true")
					{
						text6 = "ecb_kq_class_student a left join JC_ClassInfos b on a.ClassId=b.ID ";
					}
					text6 += "left join Site_Dictionary c on c.DictTypeId=28 and a.SubjectCode=c.DictValue ";
					string strWhere = string.Concat(new object[]
					{
						"ColumnId =",
						num,
						" and UserId ='",
						text2,
						"' and Status=",
						text4,
						" and CONVERT(varchar(10),SignTime,120)>='",
						text5.Split(new char[]
						{
							','
						})[0],
						"' and CONVERT(varchar(10),SignTime,120)<='",
						text5.Split(new char[]
						{
							','
						})[1],
						"' "
					});
					string orderField = "a.SignTime desc,a.Status desc";
					int count = GetRecordByPageOrder.GetCount(text6, strWhere, null);
					DataTable dataTable = GetRecordByPageOrder.GetList(text6, count, pageIndex, showField, strWhere, orderField, null).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.code = true;
						actionResult.data = dataTable;
					}
					else
					{
						actionResult.code = false;
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "用户身份失效，请重新登录";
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

		// Token: 0x0600037F RID: 895 RVA: 0x00046E48 File Offset: 0x00045048
		private void getTeacherClassAttendanceDetail(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int columnID = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnID);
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
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
			if (model != null)
			{
				if (dateTime == DateTime.MinValue)
				{
					dateTime = DateTime.Now;
				}
				int num = Convert.ToInt32(dateTime.DayOfWeek);
				if (num == 0)
				{
					num = 7;
				}
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				DataTable dataTable = this.bll_kq_class_teacher.GetTeacherClassAttendanceDetail(model.ColumnID, curTerm.ID, classNum, num, dateTime).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string value = string.Empty;
					if (!string.IsNullOrEmpty(dataRow["attendUserId"].ToString()) && dataRow["attendUserId"].ToString() != dataRow["UserId"].ToString())
					{
						ECB.API.Model.aspnet_Membership model2 = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(dataRow["attendUserId"].ToString()));
						dataRow["UserId"] = dataRow["attendUserId"];
						dataRow["CName"] = dataRow["sCName"];
						dataRow["Photo"] = dataRow["sPhoto"];
						dataRow["DictText"] = dataRow["sDictText"];
						if (!string.IsNullOrEmpty(model2.MobilePhone))
						{
							value = DESEncrypt.Decrypt(model2.MobilePhone);
						}
					}
					else if (dataRow["MobilePhone"] != null && !string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
					{
						value = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
					}
					dataRow["MobilePhone"] = value;
				}
				actionResult.code = true;
				actionResult.data = dataTable;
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

		// Token: 0x06000380 RID: 896 RVA: 0x000471BC File Offset: 0x000453BC
		private void getTeacherClassAttendance(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string teacherNO = context.Request.QueryString["userNo"];
			int columnID = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out columnID);
			}
			DateTime dateTime = DateTime.MinValue;
			string text2 = context.Request.QueryString["date"];
			if (!string.IsNullOrEmpty(text2))
			{
				DateTime.TryParse(text2, out dateTime);
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(columnID);
			if (model != null)
			{
				if (dateTime == DateTime.MinValue)
				{
					dateTime = DateTime.Now;
				}
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(model.ColumnID);
				DataTable data = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacherDay(model.ColumnID, dateTime, teacherNO).Tables[0];
				actionResult.code = true;
				actionResult.data = data;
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

		// Token: 0x06000381 RID: 897 RVA: 0x0004731C File Offset: 0x0004551C
		private void getTeacherClassAttendanceForWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string teacherNO = context.Request.QueryString["userNo"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (model != null)
			{
				DateTime dateTime = this.GetWeekFirstDay(date);
				DateTime dateTime2 = this.GetWeekLastDay(date);
				if (dateTime < curTerm.BeginDate)
				{
					dateTime = curTerm.BeginDate;
				}
				if (dateTime2 > curTerm.EndDate)
				{
					dateTime2 = curTerm.EndDate;
				}
				DataSet myAttendSchoolForTeacher = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacher(num, dateTime, dateTime2, teacherNO);
				if (myAttendSchoolForTeacher != null && myAttendSchoolForTeacher.Tables.Count > 0)
				{
					DataTable dataTable = myAttendSchoolForTeacher.Tables[0];
					int num2 = 5;
					int num3 = 5;
					DataTable dataTable2 = this.bll_TimetableConfig.GetTimeConfigList(num).Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						num2 = (int)dataTable2.Compute("max(Number)", "");
					}
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						num3 = (((int)dataTable.Compute("max(Weekday)", "") > 5) ? ((int)dataTable.Compute("max(Weekday)", "")) : 5);
					}
					actionResult.code = true;
					actionResult.data = dataTable2;
					actionResult.obj = dataTable;
					actionResult.obj1 = dateTime.ToString("yyyy-MM-dd");
					actionResult.obj2 = num2;
					actionResult.obj3 = num3;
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
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00047AAC File Offset: 0x00045CAC
		private void getTeacherClassAttendanceForMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string teacherNO = context.Request.QueryString["userNo"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (model != null)
			{
				DateTime dateTime = this.GetMonthFirstDay(date);
				DateTime dateTime2 = this.GetMonthLastDay(date);
				if (dateTime < curTerm.BeginDate)
				{
					dateTime = curTerm.BeginDate;
				}
				if (dateTime2 > curTerm.EndDate)
				{
					dateTime2 = curTerm.EndDate;
				}
				DataSet myAttendSchoolForTeacher = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacher(num, dateTime, dateTime2, teacherNO);
				if (myAttendSchoolForTeacher != null && myAttendSchoolForTeacher.Tables.Count > 0)
				{
					DataTable dataTable = myAttendSchoolForTeacher.Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						var source = from c in dataTable.AsEnumerable()
						group c by new
						{
							num = c.Field("Number")
						} into s
						select new
						{
							num = s.Key.num,
							total = s.Count<DataRow>(),
							lack = s.Sum((DataRow p) => p.Field("lack")),
							late = s.Sum((DataRow p) => p.Field("late")),
							normal = s.Sum((DataRow p) => p.Field("normal"))
						};
						DataTable dtAttend = new DataTable();
						dtAttend.Columns.Add(new DataColumn("num", typeof(int)));
						dtAttend.Columns.Add(new DataColumn("total", typeof(int)));
						dtAttend.Columns.Add(new DataColumn("lack", typeof(int)));
						dtAttend.Columns.Add(new DataColumn("late", typeof(int)));
						dtAttend.Columns.Add(new DataColumn("normal", typeof(int)));
						source.ToList().ForEach(delegate(p)
						{
							dtAttend.Rows.Add(new object[]
							{
								p.num,
								p.total,
								p.lack,
								p.late,
								p.normal
							});
						});
						actionResult.code = true;
						actionResult.data = dtAttend;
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
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00047F5C File Offset: 0x0004615C
		private void getTeacherClassAttendanceForTerm(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string teacherNO = context.Request.QueryString["userNo"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			if (model != null)
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				if (curTerm != null)
				{
					DateTime beginDate = curTerm.BeginDate;
					DateTime endDate = curTerm.EndDate;
					DataSet myAttendSchoolForTeacher = this.bll_kq_class_teacher.GetMyAttendSchoolForTeacher(num, beginDate, endDate, teacherNO);
					if (myAttendSchoolForTeacher != null && myAttendSchoolForTeacher.Tables.Count > 0)
					{
						DataTable dataTable = null;
						if (myAttendSchoolForTeacher.Tables.Count > 1)
						{
							if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0 && myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
							{
								myAttendSchoolForTeacher.Tables[0].Merge(myAttendSchoolForTeacher.Tables[1]);
								dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
							}
							else
							{
								if (myAttendSchoolForTeacher.Tables[1].Rows.Count > 0)
								{
									dataTable = myAttendSchoolForTeacher.Tables[1].Copy();
								}
								if (myAttendSchoolForTeacher.Tables[0].Rows.Count > 0)
								{
									dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
								}
							}
						}
						else
						{
							dataTable = myAttendSchoolForTeacher.Tables[0].Copy();
						}
						if (dataTable != null && dataTable.Rows.Count > 0)
						{
							var source = from c in dataTable.AsEnumerable()
							group c by new
							{
								num = c.Field("Number")
							} into s
							select new
							{
								num = s.Key.num,
								total = s.Count<DataRow>(),
								lack = s.Sum((DataRow p) => p.Field("lack")),
								late = s.Sum((DataRow p) => p.Field("late")),
								normal = s.Sum((DataRow p) => p.Field("normal"))
							};
							DataTable dtAttend = new DataTable();
							dtAttend.Columns.Add(new DataColumn("num", typeof(int)));
							dtAttend.Columns.Add(new DataColumn("total", typeof(int)));
							dtAttend.Columns.Add(new DataColumn("lack", typeof(int)));
							dtAttend.Columns.Add(new DataColumn("late", typeof(int)));
							dtAttend.Columns.Add(new DataColumn("normal", typeof(int)));
							source.ToList().ForEach(delegate(p)
							{
								dtAttend.Rows.Add(new object[]
								{
									p.num,
									p.total,
									p.lack,
									p.late,
									p.normal
								});
							});
							actionResult.code = true;
							actionResult.data = dtAttend;
						}
						else
						{
							actionResult.code = false;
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
					DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
				};
				context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
				{
					isoDateTimeConverter
				}));
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00048334 File Offset: 0x00046534
		private void getTeacherClassAttendanceDetailList(HttpContext context)
		{
			ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
			ActionResult actionResult = new ActionResult();
			string teacherNO = context.Request.QueryString["teacherNo"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["date"];
			string a = context.Request.QueryString["dateType"];
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			if (model != null)
			{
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
				DataTable myAttendClassForTeacherStatis = this.bll_kq_class_teacher.GetMyAttendClassForTeacherStatis(num, dateTime, dateTime2, teacherNO);
				actionResult.code = true;
				actionResult.data = myAttendClassForTeacherStatis;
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

		// Token: 0x06000385 RID: 901 RVA: 0x00048554 File Offset: 0x00046754
		private void getStudentSchoolAttendance(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			string text = context.Request.QueryString["studentId"];
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["columnId"];
			int.TryParse(s, out num);
			string s2 = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s2, out date))
			{
				date = DateTime.Now;
			}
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
			Guid studentId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out studentId))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
				DataTable dataTable = api_kq_inout.GetMyAttendSchoolByStudent(num, curTerm.ID, studentId, CommonEnums.AttendStage.morning, CommonEnums.AttendanceType.IN, date, num2).Tables[0];
				DataTable table = api_kq_inout.GetMyAttendSchoolByStudent(num, curTerm.ID, studentId, CommonEnums.AttendStage.morning, CommonEnums.AttendanceType.OUT, date, num2).Tables[0];
				DataTable dataTable2 = api_kq_inout.GetMyAttendSchoolByStudent(num, curTerm.ID, studentId, CommonEnums.AttendStage.afternoon, CommonEnums.AttendanceType.IN, date, num2).Tables[0];
				DataTable table2 = api_kq_inout.GetMyAttendSchoolByStudent(num, curTerm.ID, studentId, CommonEnums.AttendStage.afternoon, CommonEnums.AttendanceType.OUT, date, num2).Tables[0];
				dataTable.Merge(table);
				dataTable2.Merge(table2);
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.obj = dataTable2;
					actionResult.code = true;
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

		// Token: 0x06000386 RID: 902 RVA: 0x000487A4 File Offset: 0x000469A4
		private void getStudentSchoolAttendanceForWeek(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["studentId"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (model != null)
			{
				DateTime dateTime = this.GetWeekFirstDay(date);
				DateTime dateTime2 = this.GetWeekLastDay(date);
				if (dateTime < curTerm.BeginDate)
				{
					dateTime = curTerm.BeginDate;
				}
				if (dateTime2 > curTerm.EndDate)
				{
					dateTime2 = curTerm.EndDate;
				}
				DataTable myAttendSchoolForStudentStatis = this.bll_kq_class_teacher.GetMyAttendSchoolForStudentStatis(num, dateTime, dateTime2, new Guid(g));
				int count = this.bll_kq_class_teacher.getStudentLeaveAttend(new Guid(g), dateTime.ToString("yyyy-MM-dd 00:00:00"), dateTime2.ToString("yyyy-MM-dd 23:59:59")).Tables[0].Rows.Count;
				if (myAttendSchoolForStudentStatis != null && myAttendSchoolForStudentStatis.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = myAttendSchoolForStudentStatis;
					actionResult.pageCount = count;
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
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0004899C File Offset: 0x00046B9C
		private void getStudentSchoolAttendanceForMonth(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["studentId"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["date"];
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
			if (model != null)
			{
				DateTime dateTime = this.GetMonthFirstDay(date);
				DateTime dateTime2 = this.GetMonthLastDay(date);
				if (dateTime < curTerm.BeginDate)
				{
					dateTime = curTerm.BeginDate;
				}
				if (dateTime2 > curTerm.EndDate)
				{
					dateTime2 = curTerm.EndDate;
				}
				DataTable myAttendSchoolForStudentStatis = this.bll_kq_class_teacher.GetMyAttendSchoolForStudentStatis(num, dateTime, dateTime2, new Guid(g));
				int count = this.bll_kq_class_teacher.getStudentLeaveAttend(new Guid(g), dateTime.ToString("yyyy-MM-dd 00:00:00"), dateTime2.ToString("yyyy-MM-dd 23:59:59")).Tables[0].Rows.Count;
				if (myAttendSchoolForStudentStatis != null && myAttendSchoolForStudentStatis.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = myAttendSchoolForStudentStatis;
					actionResult.pageCount = count;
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
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00048B94 File Offset: 0x00046D94
		private void getStudentSchoolAttendanceForTerm(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["studentId"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			if (model != null)
			{
				DateTime begin = DateTime.Now;
				DateTime end = DateTime.Now;
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(num);
				begin = curTerm.BeginDate;
				end = curTerm.EndDate;
				DataTable myAttendSchoolForStudentStatis = this.bll_kq_class_teacher.GetMyAttendSchoolForStudentStatis(num, begin, end, new Guid(g));
				int count = this.bll_kq_class_teacher.getStudentLeaveAttend(new Guid(g), begin.ToString("yyyy-MM-dd 00:00:00"), end.ToString("yyyy-MM-dd 23:59:59")).Tables[0].Rows.Count;
				if (myAttendSchoolForStudentStatis != null && myAttendSchoolForStudentStatis.Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = myAttendSchoolForStudentStatis;
					actionResult.pageCount = count;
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
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00048D1C File Offset: 0x00046F1C
		private void getStudentSchoolAttendanceDetail(HttpContext context)
		{
			ECB.API.BLL.api_kq_inout api_kq_inout = new ECB.API.BLL.api_kq_inout();
			ActionResult actionResult = new ActionResult();
			string g = context.Request.QueryString["studentId"];
			int num = 0;
			string text = context.Request.QueryString["columnId"];
			if (!string.IsNullOrEmpty(text))
			{
				int.TryParse(text, out num);
			}
			DateTime date = DateTime.MinValue;
			string s = context.Request.QueryString["date"];
			string a = context.Request.QueryString["dateType"];
			string attendanceType = context.Request.QueryString["attendanceType"];
			string attendStage = context.Request.QueryString["attendStage"];
			if (!DateTime.TryParse(s, out date))
			{
				date = DateTime.Now;
			}
			ECB.API.Model.BM_Areas model = new ECB.API.BLL.BM_Areas().GetModel(num);
			if (model != null)
			{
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
				DataTable data = this.bll_kq_class_teacher.getStudentAnomalyAttend(new Guid(g), attendanceType, attendStage, dateTime.ToString("yyyy-MM-dd 00:00:00"), dateTime2.ToString("yyyy-MM-dd 23:59:59"), curTerm.ID, 1).Tables[0];
				DataSet myAttendSchoolForStudent_lack = this.bll_kq_class_teacher.GetMyAttendSchoolForStudent_lack(num, dateTime, dateTime2, new Guid(g));
				DataTable dataTable = null;
				if (myAttendSchoolForStudent_lack.Tables.Count > 1)
				{
					if (myAttendSchoolForStudent_lack.Tables[0].Rows.Count > 0 && myAttendSchoolForStudent_lack.Tables[1].Rows.Count > 0)
					{
						myAttendSchoolForStudent_lack.Tables[0].Merge(myAttendSchoolForStudent_lack.Tables[1]);
						dataTable = myAttendSchoolForStudent_lack.Tables[0].Copy();
					}
					else
					{
						if (myAttendSchoolForStudent_lack.Tables[1].Rows.Count > 0)
						{
							dataTable = myAttendSchoolForStudent_lack.Tables[1].Copy();
						}
						if (myAttendSchoolForStudent_lack.Tables[0].Rows.Count > 0)
						{
							dataTable = myAttendSchoolForStudent_lack.Tables[0].Copy();
						}
					}
				}
				else
				{
					dataTable = myAttendSchoolForStudent_lack.Tables[0].Copy();
				}
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					dataTable.DefaultView.Sort = "RecordDate desc";
					dataTable = dataTable.DefaultView.ToTable();
				}
				DataTable obj = this.bll_kq_class_teacher.getStudentLeaveAttend(new Guid(g), dateTime.ToString("yyyy-MM-dd 00:00:00"), dateTime2.ToString("yyyy-MM-dd 23:59:59")).Tables[0];
				DataTable obj2 = this.bll_kq_class_teacher.getStudentAnomalyAttend(new Guid(g), attendanceType, attendStage, dateTime.ToString("yyyy-MM-dd 00:00:00"), dateTime2.ToString("yyyy-MM-dd 23:59:59"), curTerm.ID, 0).Tables[0];
				actionResult.code = true;
				actionResult.data = data;
				actionResult.obj = dataTable;
				actionResult.obj1 = obj;
				actionResult.obj2 = obj2;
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

		// Token: 0x0600038A RID: 906 RVA: 0x000491AC File Offset: 0x000473AC
		private void getAttendCode(HttpContext context)
		{
			string s = string.Empty;
			string text = context.Request.QueryString["userId"];
			ECB.API.Model.aspnet_Membership model = new ECB.API.BLL.aspnet_Membership().GetModel(new Guid(text));
			if (model != null)
			{
				DateTime now = DateTime.Now;
				string text2 = text + "|" + DateTime.Now.AddSeconds(60.0).ToString("yyyy-MM-dd HH:mm:ss");
				s = DESEncrypt.Encrypt(text2, now.ToString("yyyyMMdd"));
			}
			context.Response.Write(s);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00049474 File Offset: 0x00047674
		private void GetTeacherPersonalAttendSchoolForDay(HttpContext context)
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
			DataSet teacherPersonalAttendSchoolForDay = this.bll_kq_class_teacher.GetTeacherPersonalAttendSchoolForDay(columnId, empty, day);
			if (teacherPersonalAttendSchoolForDay != null && teacherPersonalAttendSchoolForDay.Tables.Count > 0)
			{
				if (teacherPersonalAttendSchoolForDay.Tables[0].Rows.Count > 0)
				{
					DataRow dataRow = teacherPersonalAttendSchoolForDay.Tables[0].Rows[0];
					string text = dataRow["Status"].ToString();
					if (text == "3")
					{
						actionResult.data = "缺勤";
					}
					else if (text == "0")
					{
						actionResult.data = "暂无打卡";
					}
					else
					{
						string signTime = DateTime.Parse(dataRow["SignTime"].ToString()).ToString("yyyy-MM-dd HH:mm:ss");
						string teaWorkTime = dataRow["TeaWorkTime"].ToString();
						string orderId = dataRow["OrderId"].ToString();
						actionResult.data = new
						{
							SignTime = signTime,
							Status = text,
							TeaWorkTime = teaWorkTime,
							OrderId = orderId
						};
					}
				}
				if (teacherPersonalAttendSchoolForDay.Tables.Count > 1)
				{
					actionResult.obj = teacherPersonalAttendSchoolForDay.Tables[1];
				}
			}
			else
			{
				actionResult.data = "暂无打卡";
			}
			actionResult.code = true;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000496C4 File Offset: 0x000478C4
		private void GetTeacherPersonalAttendSchoolForDays(HttpContext context)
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
			DataSet teacherPersonalAttendSchoolForDays = this.bll_kq_class_teacher.GetTeacherPersonalAttendSchoolForDays(columnId, empty, begin, end);
			if (teacherPersonalAttendSchoolForDays != null && teacherPersonalAttendSchoolForDays.Tables.Count > 0)
			{
				actionResult.code = true;
				DataRow dataRow;
				if (teacherPersonalAttendSchoolForDays.Tables[0].Rows.Count == 0)
				{
					dataRow = teacherPersonalAttendSchoolForDays.Tables[0].NewRow();
					teacherPersonalAttendSchoolForDays.Tables[0].Rows.Add(dataRow);
					dataRow["total"] = 0;
					dataRow["lack"] = 0;
					dataRow["late"] = 0;
					dataRow["normal"] = 0;
				}
				else
				{
					dataRow = teacherPersonalAttendSchoolForDays.Tables[0].Rows[0];
				}
				if (teacherPersonalAttendSchoolForDays.Tables.Count > 1)
				{
					if (teacherPersonalAttendSchoolForDays.Tables[1].Rows.Count > 0)
					{
						DataRow dataRow2 = teacherPersonalAttendSchoolForDays.Tables[1].Rows[0];
						string a = dataRow2["Status"].ToString();
						if (a != "0")
						{
							dataRow["total"] = dataRow.Field("total") + 1;
						}
						if (a == "1")
						{
							dataRow["normal"] = dataRow.Field("normal") + 1;
						}
						if (a == "2")
						{
							dataRow["late"] = dataRow.Field("late") + 1;
						}
						if (a == "3")
						{
							dataRow["lack"] = dataRow.Field("lack") + 1;
						}
					}
				}
				actionResult.data = teacherPersonalAttendSchoolForDays.Tables[0];
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00049A00 File Offset: 0x00047C00
		private void GetTeacherPersonalAttendSchoolLackList(HttpContext context)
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
			DataSet teacherPersonalAttendSchoolLackList = this.bll_kq_class_teacher.GetTeacherPersonalAttendSchoolLackList(columnId, empty, begin, end);
			if (teacherPersonalAttendSchoolLackList != null && teacherPersonalAttendSchoolLackList.Tables.Count > 0)
			{
				actionResult.data = teacherPersonalAttendSchoolLackList.Tables[0];
				if (teacherPersonalAttendSchoolLackList.Tables.Count > 1)
				{
					teacherPersonalAttendSchoolLackList.Tables[0].Rows.Add(teacherPersonalAttendSchoolLackList.Tables[1].Rows[0].ItemArray);
				}
			}
			actionResult.code = true;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00049BA4 File Offset: 0x00047DA4
		private void GetTeacherPersonalAttendSchoolLateList(HttpContext context)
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
			DataSet teacherPersonalAttendSchoolLateList = this.bll_kq_class_teacher.GetTeacherPersonalAttendSchoolLateList(columnId, empty, begin, end);
			if (teacherPersonalAttendSchoolLateList != null && teacherPersonalAttendSchoolLateList.Tables.Count > 0)
			{
				actionResult.data = teacherPersonalAttendSchoolLateList.Tables[0];
				if (teacherPersonalAttendSchoolLateList.Tables.Count > 1)
				{
					teacherPersonalAttendSchoolLateList.Tables[0].Rows.Add(teacherPersonalAttendSchoolLateList.Tables[1].Rows[0].ItemArray);
				}
			}
			actionResult.code = true;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00049D48 File Offset: 0x00047F48
		private void GetTeacherPersonalAttendSchoolNormalList(HttpContext context)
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
			DataSet teacherPersonalAttendSchoolNormalList = this.bll_kq_class_teacher.GetTeacherPersonalAttendSchoolNormalList(columnId, empty, begin, end);
			if (teacherPersonalAttendSchoolNormalList != null && teacherPersonalAttendSchoolNormalList.Tables.Count > 0)
			{
				actionResult.data = teacherPersonalAttendSchoolNormalList.Tables[0];
				if (teacherPersonalAttendSchoolNormalList.Tables.Count > 1)
				{
					teacherPersonalAttendSchoolNormalList.Tables[0].Rows.Add(teacherPersonalAttendSchoolNormalList.Tables[1].Rows[0].ItemArray);
				}
			}
			actionResult.code = true;
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm:ss"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00049EEC File Offset: 0x000480EC
		private DateTime GetWeekFirstDay(DateTime date)
		{
			int num = Convert.ToInt32(date.DayOfWeek);
			num = ((num == 0) ? 6 : (num - 1));
			int num2 = -1 * num;
			string value = date.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00049F40 File Offset: 0x00048140
		public DateTime GetWeekLastDay(DateTime date)
		{
			int num = Convert.ToInt32(date.DayOfWeek);
			num = ((num == 0) ? 7 : num);
			int num2 = 7 - num;
			string value = date.AddDays((double)num2).ToString("yyyy-MM-dd");
			return Convert.ToDateTime(value);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00049F90 File Offset: 0x00048190
		private DateTime GetMonthFirstDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day));
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00049FB4 File Offset: 0x000481B4
		private DateTime GetMonthLastDay(DateTime date)
		{
			return date.AddDays((double)(1 - date.Day)).AddMonths(1).AddSeconds(-1.0);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00049FF4 File Offset: 0x000481F4
		public string checkTime(TimeSpan time)
		{
			string text = "";
			int days = time.Days;
			int hours = time.Hours;
			int minutes = time.Minutes;
			int seconds = time.Seconds;
			if (days > 0)
			{
				text = text + days + "天";
			}
			if (hours > 0)
			{
				text = text + hours + "时";
			}
			if (minutes > 0)
			{
				text = text + minutes + "分";
			}
			if (minutes <= 0 && seconds > 0)
			{
				text = text + seconds + "秒";
			}
			return text;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0004A0C0 File Offset: 0x000482C0
		private int DateDiff(DateTime dateStart, DateTime dateEnd)
		{
			DateTime value = Convert.ToDateTime(dateStart.ToShortDateString());
			return Convert.ToDateTime(dateEnd.ToShortDateString()).Subtract(value).Days;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000396 RID: 918 RVA: 0x0004A0FC File Offset: 0x000482FC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000186 RID: 390
		private ECB.API.BLL.JC_TimetableConfig bll_TimetableConfig = new ECB.API.BLL.JC_TimetableConfig();

		// Token: 0x04000187 RID: 391
		private ECB.API.BLL.ecb_TimeTable bll_TimeTable = new ECB.API.BLL.ecb_TimeTable();

		// Token: 0x04000188 RID: 392
		private ECB.API.BLL.ecb_kq_class_teacher bll_kq_class_teacher = new ECB.API.BLL.ecb_kq_class_teacher();

		// Token: 0x04000189 RID: 393
		private ECB.API.Model.JC_StudentInfos model_StudentInfos = new ECB.API.Model.JC_StudentInfos();

		// Token: 0x0400018A RID: 394
		private Interface bllInterface = new Interface();

		// Token: 0x02000056 RID: 86
		private class CollapseEntity
		{
			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x060003A2 RID: 930 RVA: 0x0004A150 File Offset: 0x00048350
			// (set) Token: 0x060003A3 RID: 931 RVA: 0x0004A167 File Offset: 0x00048367
			public int ClassNum { get; set; }

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x060003A4 RID: 932 RVA: 0x0004A170 File Offset: 0x00048370
			// (set) Token: 0x060003A5 RID: 933 RVA: 0x0004A187 File Offset: 0x00048387
			public string Photo { get; set; }

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x060003A6 RID: 934 RVA: 0x0004A190 File Offset: 0x00048390
			// (set) Token: 0x060003A7 RID: 935 RVA: 0x0004A1A7 File Offset: 0x000483A7
			public string ClassName { get; set; }

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x060003A8 RID: 936 RVA: 0x0004A1B0 File Offset: 0x000483B0
			// (set) Token: 0x060003A9 RID: 937 RVA: 0x0004A1C7 File Offset: 0x000483C7
			public string DictText { get; set; }

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x060003AA RID: 938 RVA: 0x0004A1D0 File Offset: 0x000483D0
			// (set) Token: 0x060003AB RID: 939 RVA: 0x0004A1E7 File Offset: 0x000483E7
			public string SignTime { get; set; }
		}
	}
}
