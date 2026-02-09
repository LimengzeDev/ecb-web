using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000009 RID: 9
	public class GetDormKQ : IHttpHandler
	{
		// Token: 0x06000021 RID: 33 RVA: 0x00004A28 File Offset: 0x00002C28
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request["type"]))
			{
				string text = context.Request["type"];
				if (text != null)
				{
					if (text == "detail")
					{
						this.GetDormKQInfo(context);
					}
				}
			}
			else
			{
				context.Response.Write("{\"msg\":\"参数错误\"}");
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00004AA4 File Offset: 0x00002CA4
		private void GetDormKQInfo(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(context.Request.Cookies["UserId"].Value))
			{
				string g = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(g));
				if (modelByUserId == null || modelByUserId.UserNo == "")
				{
					context.Response.Write("{\"msg\":\"无教师信息\"}");
				}
				else
				{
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
			}
			else
			{
				context.Response.Write("{\"msg\":\"无用户信息\"}");
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00004DE8 File Offset: 0x00002FE8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400001F RID: 31
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000020 RID: 32
		private YunEdu.BLL.Cards_DormKQ bllDormKq = new YunEdu.BLL.Cards_DormKQ();

		// Token: 0x04000021 RID: 33
		private YunEdu.BLL.Cards_SendConfig bllSendConfig = new YunEdu.BLL.Cards_SendConfig();

		// Token: 0x04000022 RID: 34
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000023 RID: 35
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();
	}
}
