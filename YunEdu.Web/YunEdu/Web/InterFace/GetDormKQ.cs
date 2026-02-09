using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000EC RID: 236
	public class GetDormKQ : IHttpHandler
	{
		// Token: 0x0600065C RID: 1628 RVA: 0x0008B3D8 File Offset: 0x000895D8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string a;
				if ((a = context.Request["type"]) != null)
				{
					if (!(a == "detail"))
					{
						return;
					}
					this.GetDormKQInfo(context);
					return;
				}
			}
			else
			{
				context.Response.Write("{\"msg\":\"参数错误\"}");
			}
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0008B448 File Offset: 0x00089648
		private void GetDormKQInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(context.Request.Cookies["UserId"].Value))
			{
				context.Response.Write("{\"msg\":\"无用户信息\"}");
				return;
			}
			string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(g));
			if (modelByUserId == null || modelByUserId.UserNo == "")
			{
				context.Response.Write("{\"msg\":\"无教师信息\"}");
				return;
			}
			DateTime date;
			if (!string.IsNullOrEmpty(context.Request["date"]) && DateTime.TryParse(context.Request["date"], out date))
			{
				DataTable dataTable = this.bllSendConfig.GetList(string.Format("IsSendSS=1 and TeacherNo='{0}'", modelByUserId.UserNo)).Tables[0];
				DataTable daysSendInfos = this.bllDormKq.GetDaysSendInfos(modelByUserId.ColumnId, date);
				stringBuilder.Append("[");
				foreach (object obj in daysSendInfos.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (dataTable.Select(string.Format("GradeId='{0}' or GradeId='00000000-0000-0000-0000-000000000000'", dataRow["GradeId"])).Length > 0 || dataRow["TeacherNo"].ToString() == modelByUserId.UserNo)
					{
						if (stringBuilder.Length > 1)
						{
							stringBuilder.Append(",");
						}
						stringBuilder.Append("{");
						stringBuilder.Append("\"GradeId\":\"");
						stringBuilder.Append(dataRow["GradeId"].ToString());
						stringBuilder.Append("\",\"GradeName\":\"");
						stringBuilder.Append(dataRow["GradeName"].ToString());
						stringBuilder.Append("\",\"ClassId\":\"");
						stringBuilder.Append(dataRow["ClassId"].ToString());
						stringBuilder.Append("\",\"ClassName\":\"");
						stringBuilder.Append(dataRow["ClassName"].ToString());
						stringBuilder.Append("\",\"SendNum\":\"");
						stringBuilder.Append(dataRow["SendNum"].ToString());
						stringBuilder.Append("\",\"Students\":");
						stringBuilder.Append(dataRow["Students"].ToString());
						stringBuilder.Append("}");
					}
				}
				stringBuilder.Append("]");
			}
			else
			{
				stringBuilder.Append("[]");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0008B738 File Offset: 0x00089938
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000CBB RID: 3259
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000CBC RID: 3260
		private YunEdu.BLL.Cards_DormKQ bllDormKq = new YunEdu.BLL.Cards_DormKQ();

		// Token: 0x04000CBD RID: 3261
		private YunEdu.BLL.Cards_SendConfig bllSendConfig = new YunEdu.BLL.Cards_SendConfig();

		// Token: 0x04000CBE RID: 3262
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000CBF RID: 3263
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();
	}
}
