using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000058 RID: 88
	public class teacher_timetable : IHttpHandler
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x0004A8EC File Offset: 0x00048AEC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getClassTimetable"))
				{
					if (!(text2 == "getTeacherTimetable"))
					{
						if (!(text2 == "getFreeTeacher"))
						{
							if (text2 == "getStudentTimetable")
							{
								this.getStudentTimetable(context);
							}
						}
						else
						{
							this.GetFreeTeacher(context);
						}
					}
					else
					{
						this.getTeacherTimetable(context);
					}
				}
				else
				{
					this.GetClassTimetable(context);
				}
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0004A978 File Offset: 0x00048B78
		private void GetClassTimetable(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["classId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (empty != Guid.Empty)
			{
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				DataSet classTimetable = ecb_TimeTable.GetClassTimetable(empty);
				if (classTimetable != null && classTimetable.Tables.Count > 0 && classTimetable.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = classTimetable.Tables[0];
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

		// Token: 0x060003B5 RID: 949 RVA: 0x0004AA80 File Offset: 0x00048C80
		private void getTeacherTimetable(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			int num = 0;
			int weekday = 0;
			string text = context.Request.QueryString["userName"];
			string g = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["columnId"];
			string text3 = context.Request.QueryString["weekday"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out weekday);
			}
			if (num > 0)
			{
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				DataSet teacherTimetableLess = ecb_TimeTable.GetTeacherTimetableLess(new Guid(g), num, weekday);
				if (teacherTimetableLess != null && teacherTimetableLess.Tables.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = teacherTimetableLess.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到教师课表信息";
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

		// Token: 0x060003B6 RID: 950 RVA: 0x0004AC10 File Offset: 0x00048E10
		private void getStudentTimetable(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			int num = 0;
			int weekday = 0;
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["columnId"];
			string text3 = context.Request.QueryString["weekday"];
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out weekday);
			}
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (num > 0 && empty != Guid.Empty)
			{
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				DataSet studentTimetableLess = ecb_TimeTable.GetStudentTimetableLess(empty, num, weekday);
				if (studentTimetableLess != null && studentTimetableLess.Tables.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = studentTimetableLess.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到教师课表信息";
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

		// Token: 0x060003B7 RID: 951 RVA: 0x0004ADA8 File Offset: 0x00048FA8
		private void GetFreeTeacher(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			int num = 0;
			int weekday = 0;
			int num2 = 0;
			string text = context.Request.QueryString["columnId"];
			string teacherNo = context.Request.QueryString["userName"];
			string g = context.Request.QueryString["classId"];
			string text2 = context.Request.QueryString["weekday"];
			string text3 = context.Request.QueryString["classNum"];
			if (!string.IsNullOrEmpty(text) && text != "0")
			{
				int.TryParse(text, out num);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				int.TryParse(text2, out weekday);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				int.TryParse(text3, out num2);
			}
			if (num > 0)
			{
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				ECB.API.BLL.JC_TermInfos jc_TermInfos = new ECB.API.BLL.JC_TermInfos();
				ECB.API.Model.JC_TermInfos curTerm = jc_TermInfos.GetCurTerm(num);
				if (curTerm != null)
				{
					DataSet freeTeacher = ecb_TimeTable.GetFreeTeacher(num, teacherNo, weekday, num2, new ECB.API.BLL.JC_ClassInfos().GetModel(new Guid(g)).GradeId);
					if (freeTeacher != null && freeTeacher.Tables.Count > 0)
					{
						foreach (object obj in freeTeacher.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							if (!string.IsNullOrEmpty(dataRow["MobilePhone"].ToString()))
							{
								dataRow["MobilePhone"] = DESEncrypt.Decrypt(dataRow["MobilePhone"].ToString());
							}
						}
						actionResult.code = true;
						actionResult.data = freeTeacher.Tables[0];
					}
					else
					{
						actionResult.code = false;
						actionResult.msg = "未获取到可调课教师";
					}
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到学期信息";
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x0004B05C File Offset: 0x0004925C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
