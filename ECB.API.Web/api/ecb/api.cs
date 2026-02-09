using System;
using System.Web;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x0200006E RID: 110
	public class api : IHttpHandler
	{
		// Token: 0x06000486 RID: 1158 RVA: 0x0006921C File Offset: 0x0006741C
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string text2 = text;
			switch (text2)
			{
			case "Attendance":
				new Attendance().ProcessRequest(context);
				break;
			case "Exam":
				new Exam().ProcessRequest(context);
				break;
			case "ClassInfo":
				new ClassInfo().ProcessRequest(context);
				break;
			case "EcbInfo":
				new EcbInfo().ProcessRequest(context);
				break;
			case "HomeWorks":
				new HomeWorks().ProcessRequest(context);
				break;
			case "Leave":
				new Leave().ProcessRequest(context);
				break;
			case "News":
				new News().ProcessRequest(context);
				break;
			case "Notes":
				new Notes().ProcessRequest(context);
				break;
			case "Repair":
				new Repair().ProcessRequest(context);
				break;
			case "StudentInfo":
				new StudentInfo().ProcessRequest(context);
				break;
			case "TeacherInfo":
				new TeacherInfo().ProcessRequest(context);
				break;
			case "UserInfo":
				new UserInfo().ProcessRequest(context);
				break;
			case "TimeTable":
				new TimeTable().ProcessRequest(context);
				break;
			case "WJDC":
				new WJDC().ProcessRequest(context);
				break;
			case "WPSL":
				new WPSL().ProcessRequest(context);
				break;
			case "XWRZ":
				new XWRZ().ProcessRequest(context);
				break;
			case "Weather":
				new Weather().ProcessRequest(context);
				break;
			case "GuestBook":
				new GuestBook().ProcessRequest(context);
				break;
			case "School":
				new School().ProcessRequest(context);
				break;
			case "Duty":
				new Duty().ProcessRequest(context);
				break;
			case "Parise":
				new Parise().ProcessRequest(context);
				break;
			case "AppUseInfo":
				new AppUseInfo().ProcessRequest(context);
				break;
			case "ZouBan":
				new ZouBan().ProcessRequest(context);
				break;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0006957C File Offset: 0x0006777C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
