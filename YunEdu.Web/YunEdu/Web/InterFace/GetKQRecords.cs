using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000F2 RID: 242
	public class GetKQRecords : IHttpHandler
	{
		// Token: 0x0600067E RID: 1662 RVA: 0x0008E578 File Offset: 0x0008C778
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			string a;
			if (!string.IsNullOrEmpty(context.Request["type"]) && (a = context.Request["type"]) != null)
			{
				if (a == "getlist")
				{
					context.Response.Write(this.GetList(context));
					return;
				}
				if (!(a == "getKQList"))
				{
					if (!(a == "getKQView"))
					{
						return;
					}
				}
				else
				{
					try
					{
						context.Response.Write(this.GetKQList(context));
						return;
					}
					catch (Exception ex)
					{
						context.Response.Write(ex.ToString() + ex.StackTrace);
						return;
					}
				}
				context.Response.Write(this.GetKQView(context));
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0008E658 File Offset: 0x0008C858
		public string GetList(HttpContext context)
		{
			int num = 7;
			GetKQRecords.ListInfos listInfos = new GetKQRecords.ListInfos();
			int pageIndex = int.Parse(context.Request["page"]);
			StringBuilder stringBuilder = new StringBuilder();
			if (!this.ac.RoleLevel.Contains(4.ToString()))
			{
				stringBuilder.Append("class.TeacherNo='" + this.ac.UserName + "'");
			}
			int count = GetRecordByPageOrder.GetCount("Cards_Timeing a inner JOIN JC_ClassInfos class ON class.TeacherNo != '' AND class.TeacherNo IS NOT NULL inner JOIN JC_StudentInfos stu ON class.ID = stu.ClassID left join Cards_Personnel b on a.SalaryNo=b.SalaryNo AND stu.IdCardNo = b.IdCardNo AND b.IdCardNo !='' AND b.IdCardNo IS NOT NULL", stringBuilder.ToString(), null);
			DataTable dt = GetRecordByPageOrder.GetList("Cards_Timeing a inner JOIN JC_ClassInfos class ON class.TeacherNo != '' AND class.TeacherNo IS NOT NULL inner JOIN JC_StudentInfos stu ON class.ID = stu.ClassID left join Cards_Personnel b on a.SalaryNo=b.SalaryNo AND stu.IdCardNo = b.IdCardNo AND b.IdCardNo !='' AND b.IdCardNo IS NOT NULL", num, pageIndex, "(CASE WHEN a.LocationName LIKE '%进%' THEN'迟到：'+a.LocationName WHEN a.LocationName LIKE '%出%' THEN'早退：'+a.LocationName ELSE a.LocationName end)Title,a.DealDatetime Date,stu.StudentName,class.ClassName", stringBuilder.ToString(), "DealDatetime desc", null).Tables[0];
			listInfos.dt = dt;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			return JsonConvert.SerializeObject(listInfos);
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0008E72C File Offset: 0x0008C92C
		public string GetKQList(HttpContext context)
		{
			List<GetKQRecords.KQInfo> list = new List<GetKQRecords.KQInfo>();
			DateTime dateTime;
			if (DateTime.TryParse(context.Request.QueryString["date"], out dateTime) && this.ac.modelAreaUser.ColumnDepth > 3)
			{
				GetKQRecords.KQInfo kqinfo = new GetKQRecords.KQInfo();
				kqinfo.Total = this.bllStudent.GetRecordCount("ColumnId=" + this.ac.modelAreaUser.ColumnID);
				kqinfo.Title = this.ac.modelAreaUser.AreaName;
				kqinfo.GradeId = "";
				if (kqinfo.Total > 0)
				{
					List<GetKQRecords.StageInfo> list2 = new List<GetKQRecords.StageInfo>();
					GetKQRecords.StageInfo stageInfo = new GetKQRecords.StageInfo();
					string text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=1", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo.all = this.bllKq.GetRecordCount(text);
					stageInfo.late = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo.lack = kqinfo.Total - stageInfo.all;
					stageInfo.normal = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo.stage = 11;
					stageInfo.lv = decimal.Round(stageInfo.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo);
					GetKQRecords.StageInfo stageInfo2 = new GetKQRecords.StageInfo();
					string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo2.all = this.bllKq.GetRecordCount(text);
					stageInfo2.late = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo2.lack = kqinfo.Total - stageInfo.all;
					stageInfo2.normal = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo2.stage = 12;
					stageInfo2.lv = decimal.Round(stageInfo2.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo2);
					GetKQRecords.StageInfo stageInfo3 = new GetKQRecords.StageInfo();
					string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo3.all = this.bllKq.GetRecordCount(text);
					stageInfo3.late = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo3.lack = kqinfo.Total - stageInfo.all;
					stageInfo3.normal = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo3.stage = 21;
					stageInfo3.lv = decimal.Round(stageInfo3.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo3);
					GetKQRecords.StageInfo stageInfo4 = new GetKQRecords.StageInfo();
					string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo4.all = this.bllKq.GetRecordCount(text);
					stageInfo4.late = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo4.lack = kqinfo.Total - stageInfo.all;
					stageInfo4.normal = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo4.stage = 22;
					stageInfo4.lv = decimal.Round(stageInfo4.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo4);
					kqinfo.lstInfo = list2;
					list.Add(kqinfo);
				}
				DataTable dataTable = new JC_GradeInfos().GetGradeBySchoolId(this.ac.modelAreaUser.ColumnID.ToString()).Tables[0];
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					GetKQRecords.KQInfo kqinfo2 = new GetKQRecords.KQInfo();
					kqinfo2.Total = this.bllStudent.GetRecordCount("GradeId='" + dataRow["ID"].ToString() + "'");
					if (kqinfo2.Total != 0)
					{
						kqinfo2.Title = dataRow["GradeName"].ToString();
						kqinfo2.GradeId = dataRow["ID"].ToString();
						List<GetKQRecords.StageInfo> list3 = new List<GetKQRecords.StageInfo>();
						DataTable gradeAttendceTime = this.bllTimeConfig.GetGradeAttendceTime(new Guid(dataRow["ID"].ToString()), (int)((dateTime.DayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dateTime.DayOfWeek));
						DataRow[] array = gradeAttendceTime.Select("LessonType=1");
						DataRow[] array2 = gradeAttendceTime.Select("LessonType=2");
						DateTime minValue = DateTime.MinValue;
						DateTime minValue2 = DateTime.MinValue;
						DateTime minValue3 = DateTime.MinValue;
						DateTime minValue4 = DateTime.MinValue;
						if (array.Length > 0)
						{
							DateTime.TryParse(array[0]["StartTime"].ToString(), out minValue);
							DateTime.TryParse(array[0]["EndTime"].ToString(), out minValue2);
						}
						if (array2.Length > 0)
						{
							DateTime.TryParse(array[0]["StartTime"].ToString(), out minValue3);
							DateTime.TryParse(array[0]["EndTime"].ToString(), out minValue4);
						}
						GetKQRecords.StageInfo stageInfo5 = new GetKQRecords.StageInfo();
						string text2 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=1 and GradeId='{2}'", dateTime.Date, dateTime.Date.AddDays(1.0), dataRow["ID"]);
						stageInfo5.all = this.bllKq.GetRecordCount(text2);
						stageInfo5.late = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo5.lack = kqinfo2.Total - stageInfo5.all;
						stageInfo5.normal = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo5.stage = 11;
						stageInfo5.lv = decimal.Round(stageInfo5.all * 100 / kqinfo2.Total, 2);
						if (minValue != DateTime.MinValue)
						{
							stageInfo5.time = minValue.ToString("HH:mm");
						}
						list3.Add(stageInfo5);
						GetKQRecords.StageInfo stageInfo6 = new GetKQRecords.StageInfo();
						string text3 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
						stageInfo6.all = this.bllKq.GetRecordCount(text3);
						stageInfo6.late = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo6.lack = kqinfo2.Total - stageInfo5.all;
						stageInfo6.normal = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo6.stage = 12;
						stageInfo6.lv = decimal.Round(stageInfo6.all * 100 / kqinfo2.Total, 2);
						if (minValue2 != DateTime.MinValue && minValue3 != DateTime.MinValue)
						{
							stageInfo6.time = minValue2.ToString("HH:mm") + "-" + minValue3.ToString("HH:mm");
						}
						list3.Add(stageInfo6);
						GetKQRecords.StageInfo stageInfo7 = new GetKQRecords.StageInfo();
						string text4 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1", dateTime.Date, dateTime.Date.AddDays(1.0));
						stageInfo7.all = this.bllKq.GetRecordCount(text4);
						stageInfo7.late = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo7.lack = kqinfo2.Total - stageInfo5.all;
						stageInfo7.normal = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo7.stage = 21;
						stageInfo7.lv = decimal.Round(stageInfo7.all * 100 / kqinfo2.Total, 2);
						stageInfo7.time = stageInfo6.time;
						list3.Add(stageInfo7);
						GetKQRecords.StageInfo stageInfo8 = new GetKQRecords.StageInfo();
						string text5 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
						stageInfo8.all = this.bllKq.GetRecordCount(text5);
						stageInfo8.late = this.bllKq.GetRecordCount(text5 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo8.lack = kqinfo2.Total - stageInfo5.all;
						stageInfo8.normal = this.bllKq.GetRecordCount(text5 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo8.stage = 22;
						stageInfo8.lv = decimal.Round(stageInfo8.all * 100 / kqinfo2.Total, 2);
						if (minValue4 != DateTime.MinValue)
						{
							stageInfo8.time = minValue4.ToString("HH:mm");
						}
						list3.Add(stageInfo8);
						kqinfo2.lstInfo = list3;
						list.Add(kqinfo2);
					}
				}
			}
			return JsonConvert.SerializeObject(list);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0008F204 File Offset: 0x0008D404
		public string GetKQView(HttpContext context)
		{
			DataTable value = new DataTable();
			string input = context.Request.QueryString["gradeId"];
			string a = context.Request.QueryString["status"];
			int num;
			DateTime dateTime;
			if (int.TryParse(context.Request.QueryString["stage"], out num) && DateTime.TryParse(context.Request.QueryString["date"], out dateTime))
			{
				string text = "1=2";
				int num2 = num;
				switch (num2)
				{
				case 11:
					text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=1 and ColumnId={2}", dateTime.Date, dateTime.Date.AddDays(1.0), this.ac.modelAreaUser.ColumnID);
					break;
				case 12:
					text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=2 and ColumnId={2}", dateTime.Date, dateTime.Date.AddDays(1.0), this.ac.modelAreaUser.ColumnID);
					break;
				default:
					switch (num2)
					{
					case 21:
						text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1 and ColumnId={2}", dateTime.Date, dateTime.Date.AddDays(1.0), this.ac.modelAreaUser.ColumnID);
						break;
					case 22:
						text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1 and ColumnId={2}", dateTime.Date, dateTime.Date.AddDays(1.0), this.ac.modelAreaUser.ColumnID);
						break;
					}
					break;
				}
				Guid guid;
				if (Guid.TryParse(input, out guid))
				{
					text = string.Concat(new object[]
					{
						text,
						" and GradeId='",
						guid,
						"'"
					});
				}
				if (a == "late")
				{
					text += " and AttendanceStatus=1";
					value = GetRecordByPageOrder.GetListByVW("api_kq_inout", 0, "Name,ClassName,ClassId", text, "ClassName", null).Tables[0];
				}
				else if (a == "lack")
				{
					if (Guid.TryParse(input, out guid))
					{
						value = GetRecordByPageOrder.GetListByVW(string.Format("(SELECT * FROM JC_StudentInfos  WHERE ColumnId={1} AND GradeId='{2}' AND  id NOT IN( SELECT [UserId]\r\n                        FROM [ECB].[dbo].[api_kq_inout] where {0}))a LEFT JOIN JC_ClassInfos b ON a.ClassID=b.ID ", text, this.ac.modelAreaUser.ColumnID, guid), 0, "a.StudentName Name,b.ClassName,a.ClassId", "", "b.ClassName, b.OrderId", null).Tables[0];
					}
					else
					{
						value = GetRecordByPageOrder.GetListByVW(string.Format("(SELECT * FROM JC_StudentInfos  WHERE ColumnId={1} AND  id NOT IN( SELECT [UserId]\r\n                        FROM [ECB].[dbo].[api_kq_inout] where {0}))a LEFT JOIN JC_ClassInfos b ON a.ClassID=b.ID ", text, this.ac.modelAreaUser.ColumnID), 0, "a.StudentName Name,b.ClassName,a.ClassId", "", "b.ClassName, b.OrderId", null).Tables[0];
					}
				}
			}
			return JsonConvert.SerializeObject(value);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0008F527 File Offset: 0x0008D727
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CDB RID: 3291
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CDC RID: 3292
		private JC_StudentInfos bllStudent = new JC_StudentInfos();

		// Token: 0x04000CDD RID: 3293
		private api_kq_inout bllKq = new api_kq_inout();

		// Token: 0x04000CDE RID: 3294
		private JC_TimetableConfig bllTimeConfig = new JC_TimetableConfig();

		// Token: 0x020000F3 RID: 243
		private class KQInfo
		{
			// Token: 0x04000CDF RID: 3295
			public int Total;

			// Token: 0x04000CE0 RID: 3296
			public string Title;

			// Token: 0x04000CE1 RID: 3297
			public string GradeId;

			// Token: 0x04000CE2 RID: 3298
			public List<GetKQRecords.StageInfo> lstInfo;
		}

		// Token: 0x020000F4 RID: 244
		private class StageInfo
		{
			// Token: 0x04000CE3 RID: 3299
			public int stage;

			// Token: 0x04000CE4 RID: 3300
			public int all;

			// Token: 0x04000CE5 RID: 3301
			public int lack;

			// Token: 0x04000CE6 RID: 3302
			public int normal;

			// Token: 0x04000CE7 RID: 3303
			public int late;

			// Token: 0x04000CE8 RID: 3304
			public string time;

			// Token: 0x04000CE9 RID: 3305
			public decimal lv;
		}

		// Token: 0x020000F5 RID: 245
		private class ListInfos
		{
			// Token: 0x04000CEA RID: 3306
			public DataTable dt;

			// Token: 0x04000CEB RID: 3307
			public int totalPages;

			// Token: 0x04000CEC RID: 3308
			public int totalCount;
		}
	}
}
