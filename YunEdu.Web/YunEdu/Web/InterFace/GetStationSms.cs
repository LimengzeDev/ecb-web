using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020001F7 RID: 503
	public class GetStationSms : IHttpHandler
	{
		// Token: 0x06000EBA RID: 3770 RVA: 0x001373AC File Offset: 0x001355AC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string a;
			if (!string.IsNullOrEmpty(context.Request.Form["type"]) && (a = context.Request.Form["type"]) != null)
			{
				if (!(a == "detailinfo"))
				{
					return;
				}
				context.Response.Write(this.GetSmsDetail(context));
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00137420 File Offset: 0x00135620
		private string GetSmsDetail(HttpContext context)
		{
			string text = context.Request["id"];
			if (string.IsNullOrEmpty(text))
			{
				return "[]";
			}
			if (new YunEdu.BLL.JC_StationSMS_Users().GetModel(new Guid(text), this.ac.UserName) == null)
			{
				return "[]";
			}
			DataTable dataTable = GetRecordByPageOrder.GetListByVW("JC_StationSMS_Info a", 1, "a.ID,a.NoteTitle ,a.NoteContent,convert(varchar(255),a.NoteDate,20) NoteDate,a.UserId ", string.Format("a.ID='{0}'", text), "ID", null).Tables[0];
			dataTable.Columns.Add("User", typeof(string));
			if (dataTable.Rows[0]["UserId"] != DBNull.Value && dataTable.Rows[0]["UserId"].ToString() != "")
			{
				string value = string.Empty;
				value = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(dataTable.Rows[0]["UserId"].ToString()));
				dataTable.Rows[0]["User"] = value;
			}
			YunEdu.Model.JC_StationSMS_Users model = new YunEdu.BLL.JC_StationSMS_Users().GetModel(new Guid(text), this.ac.UserName);
			if (model != null && !model.IsRead)
			{
				model.IsRead = true;
				model.ReadTime = new DateTime?(DateTime.Now);
				new YunEdu.BLL.JC_StationSMS_Users().Update(model);
			}
			return JsonConvert.SerializeObject(dataTable);
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x0013759E File Offset: 0x0013579E
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F16 RID: 7958
		private string type = "";

		// Token: 0x04001F17 RID: 7959
		private AdminCommonJC ac = new AdminCommonJC();
	}
}
