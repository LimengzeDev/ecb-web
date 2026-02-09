using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000FF RID: 255
	public class GetSalarys : IHttpHandler
	{
		// Token: 0x060006CB RID: 1739 RVA: 0x00093CE4 File Offset: 0x00091EE4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.User.Identity.IsAuthenticated)
			{
				string text = context.Request.Form["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GetMySalarys")
					{
						this.GetMySalarys(context);
						return;
					}
					if (!(a == "GetSalaryDetail"))
					{
						return;
					}
					this.GetSalaryDetail(context);
				}
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00093D58 File Offset: 0x00091F58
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

		// Token: 0x060006CD RID: 1741 RVA: 0x00093E64 File Offset: 0x00092064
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

		// Token: 0x060006CE RID: 1742 RVA: 0x00093F1C File Offset: 0x0009211C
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

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0009400C File Offset: 0x0009220C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D1E RID: 3358
		private YunEdu.BLL.JC_Salarys bllSalarys = new YunEdu.BLL.JC_Salarys();

		// Token: 0x04000D1F RID: 3359
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x02000100 RID: 256
		private class SalaryInfo
		{
			// Token: 0x17000055 RID: 85
			// (get) Token: 0x060006D1 RID: 1745 RVA: 0x0009402D File Offset: 0x0009222D
			// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00094035 File Offset: 0x00092235
			public string id { get; set; }

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0009403E File Offset: 0x0009223E
			// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00094046 File Offset: 0x00092246
			public string Title { get; set; }

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0009404F File Offset: 0x0009224F
			// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00094057 File Offset: 0x00092257
			public DataTable Info { get; set; }
		}
	}
}
