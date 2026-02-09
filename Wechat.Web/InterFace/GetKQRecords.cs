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

namespace Wechat.Web.InterFace
{
	// Token: 0x0200000F RID: 15
	public class GetKQRecords : IHttpHandler
	{
		// Token: 0x06000043 RID: 67 RVA: 0x000080F0 File Offset: 0x000062F0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (!(text == "getlist"))
					{
						if (!(text == "getKQList"))
						{
							if (text == "getKQView")
							{
								context.Response.Write(this.GetKQView(context));
							}
						}
						else
						{
							try
							{
								context.Response.Write(this.GetKQList(context));
							}
							catch (Exception ex)
							{
								context.Response.Write(ex.ToString() + ex.StackTrace);
							}
						}
					}
					else
					{
						context.Response.Write(this.GetList(context));
					}
				}
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000081E4 File Offset: 0x000063E4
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

		// Token: 0x06000045 RID: 69 RVA: 0x000082C4 File Offset: 0x000064C4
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
					string text2 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo2.all = this.bllKq.GetRecordCount(text2);
					stageInfo2.late = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo2.lack = kqinfo.Total - stageInfo2.all;
					stageInfo2.normal = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo2.stage = 12;
					stageInfo2.lv = decimal.Round(stageInfo2.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo2);
					GetKQRecords.StageInfo stageInfo3 = new GetKQRecords.StageInfo();
					string text3 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo3.all = this.bllKq.GetRecordCount(text3);
					stageInfo3.late = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo3.lack = kqinfo.Total - stageInfo3.all;
					stageInfo3.normal = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=0", new object[0]));
					stageInfo3.stage = 21;
					stageInfo3.lv = decimal.Round(stageInfo3.all * 100 / kqinfo.Total, 2);
					list2.Add(stageInfo3);
					GetKQRecords.StageInfo stageInfo4 = new GetKQRecords.StageInfo();
					string text4 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=2", dateTime.Date, dateTime.Date.AddDays(1.0));
					stageInfo4.all = this.bllKq.GetRecordCount(text4);
					stageInfo4.late = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=1", new object[0]));
					stageInfo4.lack = kqinfo.Total - stageInfo4.all;
					stageInfo4.normal = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=0", new object[0]));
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
							DateTime.TryParse(array2[0]["StartTime"].ToString(), out minValue3);
							DateTime.TryParse(array2[0]["EndTime"].ToString(), out minValue4);
						}
						GetKQRecords.StageInfo stageInfo = new GetKQRecords.StageInfo();
						string text = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=1 and GradeId='{2}'", dateTime.Date, dateTime.Date.AddDays(1.0), dataRow["ID"]);
						stageInfo.all = this.bllKq.GetRecordCount(text);
						stageInfo.late = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo.lack = kqinfo2.Total - stageInfo.all;
						stageInfo.normal = this.bllKq.GetRecordCount(text + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo.stage = 11;
						stageInfo.lv = decimal.Round(stageInfo.all * 100 / kqinfo2.Total, 2);
						if (minValue != DateTime.MinValue)
						{
							stageInfo.time = minValue.ToString("HH:mm");
						}
						list3.Add(stageInfo);
						GetKQRecords.StageInfo stageInfo2 = new GetKQRecords.StageInfo();
						string text2 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=1 and AttendanceType=2 and GradeId='{2}'", dateTime.Date, dateTime.Date.AddDays(1.0), dataRow["ID"]);
						stageInfo2.all = this.bllKq.GetRecordCount(text2);
						stageInfo2.late = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo2.lack = kqinfo2.Total - stageInfo2.all;
						stageInfo2.normal = this.bllKq.GetRecordCount(text2 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo2.stage = 12;
						stageInfo2.lv = decimal.Round(stageInfo2.all * 100 / kqinfo2.Total, 2);
						if (minValue2 != DateTime.MinValue && minValue3 != DateTime.MinValue)
						{
							stageInfo2.time = minValue2.ToString("HH:mm") + "-" + minValue3.ToString("HH:mm");
						}
						list3.Add(stageInfo2);
						GetKQRecords.StageInfo stageInfo3 = new GetKQRecords.StageInfo();
						string text3 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=1 and GradeId='{2}'", dateTime.Date, dateTime.Date.AddDays(1.0), dataRow["ID"]);
						stageInfo3.all = this.bllKq.GetRecordCount(text3);
						stageInfo3.late = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo3.lack = kqinfo2.Total - stageInfo3.all;
						stageInfo3.normal = this.bllKq.GetRecordCount(text3 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo3.stage = 21;
						stageInfo3.lv = decimal.Round(stageInfo3.all * 100 / kqinfo2.Total, 2);
						stageInfo3.time = stageInfo2.time;
						list3.Add(stageInfo3);
						GetKQRecords.StageInfo stageInfo4 = new GetKQRecords.StageInfo();
						string text4 = string.Format("ReadDateTime>'{0}' and ReadDateTime<'{1}' and AttendStage=2 and AttendanceType=2 and GradeId='{2}'", dateTime.Date, dateTime.Date.AddDays(1.0), dataRow["ID"]);
						stageInfo4.all = this.bllKq.GetRecordCount(text4);
						stageInfo4.late = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=1", new object[0]));
						stageInfo4.lack = kqinfo2.Total - stageInfo4.all;
						stageInfo4.normal = this.bllKq.GetRecordCount(text4 + string.Format(" and AttendanceStatus=0", new object[0]));
						stageInfo4.stage = 22;
						stageInfo4.lv = decimal.Round(stageInfo4.all * 100 / kqinfo2.Total, 2);
						if (minValue4 != DateTime.MinValue)
						{
							stageInfo4.time = minValue4.ToString("HH:mm");
						}
						list3.Add(stageInfo4);
						kqinfo2.lstInfo = list3;
						list.Add(kqinfo2);
					}
				}
			}
			return JsonConvert.SerializeObject(list);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00008E3C File Offset: 0x0000703C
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000919C File Offset: 0x0000739C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400003F RID: 63
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000040 RID: 64
		private JC_StudentInfos bllStudent = new JC_StudentInfos();

		// Token: 0x04000041 RID: 65
		private api_kq_inout bllKq = new api_kq_inout();

		// Token: 0x04000042 RID: 66
		private JC_TimetableConfig bllTimeConfig = new JC_TimetableConfig();

		// Token: 0x02000010 RID: 16
		private class KQInfo
		{
			// Token: 0x04000043 RID: 67
			public int Total;

			// Token: 0x04000044 RID: 68
			public string Title;

			// Token: 0x04000045 RID: 69
			public string GradeId;

			// Token: 0x04000046 RID: 70
			public List<GetKQRecords.StageInfo> lstInfo;
		}

		// Token: 0x02000011 RID: 17
		private class StageInfo
		{
			// Token: 0x04000047 RID: 71
			public int stage;

			// Token: 0x04000048 RID: 72
			public int all;

			// Token: 0x04000049 RID: 73
			public int lack;

			// Token: 0x0400004A RID: 74
			public int normal;

			// Token: 0x0400004B RID: 75
			public int late;

			// Token: 0x0400004C RID: 76
			public string time;

			// Token: 0x0400004D RID: 77
			public decimal lv;
		}

		// Token: 0x02000012 RID: 18
		private class ListInfos
		{
			// Token: 0x0400004E RID: 78
			public DataTable dt;

			// Token: 0x0400004F RID: 79
			public int totalPages;

			// Token: 0x04000050 RID: 80
			public int totalCount;
		}
	}
}
