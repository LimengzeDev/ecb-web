using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace Wechat.Web.InterFace
{
	// Token: 0x0200001C RID: 28
	public class GetSalarys : IHttpHandler
	{
		// Token: 0x06000090 RID: 144 RVA: 0x0000E348 File Offset: 0x0000C548
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.Form["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetMySalarys"))
					{
						if (text2 == "GetSalaryDetail")
						{
							this.GetSalaryDetail(context);
						}
					}
					else
					{
						this.GetMySalarys(context);
					}
				}
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
		private void GetMySalarys(HttpContext context)
		{
			string where = this.GetWhere(context);
			List<GetSalarys.SalaryInfo> list = new List<GetSalarys.SalaryInfo>();
			DataSet list2 = this.bllSalarys.GetList(where);
			string userId = this._ac.UserId;
			if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(new GetSalarys.SalaryInfo
					{
						Title = dataRow["SalaryTitle"].ToString(),
						id = dataRow["Id"].ToString()
					});
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000E500 File Offset: 0x0000C700
		private void GetSalaryDetail(HttpContext context)
		{
			GetSalarys.SalaryInfo salaryInfo = null;
			Guid id = Guid.Parse(context.Request.Form["id"]);
			YunEdu.Model.JC_Salarys model = this.bllSalarys.GetModel(id);
			string userId = this._ac.UserId;
			if (model != null && !string.IsNullOrEmpty(model.SalaryContent))
			{
				DataTable dataTable = JsonConvert.DeserializeObject<DataTable>(model.SalaryContent);
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					salaryInfo = new GetSalarys.SalaryInfo();
					salaryInfo.Title = model.SalaryTitle;
					salaryInfo.Info = dataTable.Select("UserId='" + userId + "'").CopyToDataTable<DataRow>();
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(salaryInfo));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000E5D8 File Offset: 0x0000C7D8
		private string GetWhere(HttpContext context)
		{
			string userId = this._ac.UserId;
			string text = context.Request.Form["Year"];
			string text2 = context.Request.Form["Month"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CHARINDEX('" + userId + "', SalaryContent)>0");
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and SalaryYear=" + text);
			}
			else
			{
				stringBuilder.Append(" and SalaryYear=" + DateTime.Now.Year.ToString());
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(" and SalaryMonth=" + text2);
			}
			else
			{
				stringBuilder.Append(" and SalaryMonth=" + DateTime.Now.Month.ToString());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000E6E0 File Offset: 0x0000C8E0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000082 RID: 130
		private YunEdu.BLL.JC_Salarys bllSalarys = new YunEdu.BLL.JC_Salarys();

		// Token: 0x04000083 RID: 131
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200001D RID: 29
		private class SalaryInfo
		{
			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000096 RID: 150 RVA: 0x0000E714 File Offset: 0x0000C914
			// (set) Token: 0x06000097 RID: 151 RVA: 0x0000E72B File Offset: 0x0000C92B
			public string id { get; set; }

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000098 RID: 152 RVA: 0x0000E734 File Offset: 0x0000C934
			// (set) Token: 0x06000099 RID: 153 RVA: 0x0000E74B File Offset: 0x0000C94B
			public string Title { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600009A RID: 154 RVA: 0x0000E754 File Offset: 0x0000C954
			// (set) Token: 0x0600009B RID: 155 RVA: 0x0000E76B File Offset: 0x0000C96B
			public DataTable Info { get; set; }
		}
	}
}
