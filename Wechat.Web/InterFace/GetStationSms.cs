using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x02000025 RID: 37
	public class GetStationSms : IHttpHandler
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x000116EC File Offset: 0x0000F8EC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (!string.IsNullOrEmpty(context.Request.Form["type"]))
			{
				string text = context.Request.Form["type"];
				if (text != null)
				{
					if (text == "detailinfo")
					{
						context.Response.Write(this.GetSmsDetail(context));
					}
				}
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0001176C File Offset: 0x0000F96C
		private string GetSmsDetail(HttpContext context)
		{
			string text = context.Request["id"];
			string result;
			if (!string.IsNullOrEmpty(text))
			{
				YunEdu.Model.JC_StationSMS_Users model = new YunEdu.BLL.JC_StationSMS_Users().GetModel(new Guid(text), this.ac.UserName);
				if (model == null)
				{
					result = "[]";
				}
				else
				{
					DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_StationSMS_Info a", 1, "a.ID,a.NoteTitle ,a.NoteContent,convert(varchar(255),a.NoteDate,20) NoteDate,a.UserId ", string.Format("a.ID='{0}'", text), "ID", null).Tables[0];
					dataTable.Columns.Add("User", typeof(string));
					if (dataTable.Rows[0]["UserId"] != DBNull.Value && dataTable.Rows[0]["UserId"].ToString() != "")
					{
						string value = string.Empty;
						value = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataTable.Rows[0]["UserId"].ToString()));
						dataTable.Rows[0]["User"] = value;
					}
					YunEdu.Model.JC_StationSMS_Users model2 = new YunEdu.BLL.JC_StationSMS_Users().GetModel(new Guid(text), this.ac.UserName);
					if (model2 != null && !model2.IsRead)
					{
						model2.IsRead = true;
						model2.ReadTime = new DateTime?(DateTime.Now);
						new YunEdu.BLL.JC_StationSMS_Users().Update(model2);
					}
					result = JsonConvert.SerializeObject(dataTable);
				}
			}
			else
			{
				result = "[]";
			}
			return result;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00011924 File Offset: 0x0000FB24
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000A1 RID: 161
		private string type = "";

		// Token: 0x040000A2 RID: 162
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
