using System;
using System.Data;
using System.Text;
using System.Web;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.BLL;
using YunEdu.Model;

namespace WXZB.Web.wxzb.zb.ajax
{
	// Token: 0x0200005A RID: 90
	public class Get_ZB_Insurance : IHttpHandler
	{
		// Token: 0x0600021C RID: 540 RVA: 0x00028FC4 File Offset: 0x000271C4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			this._columnId = context.Request.QueryString["columnId"].ToString();
			this.DateType = context.Request.QueryString["DateType"].ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (text2 == "Get_ZB_Insurance")
					{
						this.ZB_Insurance(context);
					}
				}
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00029054 File Offset: 0x00027254
		private void ZB_Insurance(HttpContext context)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.modelAreas = this.bllAreas.GetModel(Convert.ToInt32(this._columnId));
			if (this.modelAreas != null)
			{
				DataTable dataTable = this.bll_Device.GetInsuranceList(this.Where()).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					if (this.DateType == "year")
					{
						stringBuilder.Append("<tr><td colspan=\"4\" class=\" title\">过保预警名单（一年）</td></tr>");
					}
					else
					{
						stringBuilder.Append("<tr><td colspan=\"4\" class=\" title\">过保预警名单（半年）</td></tr>");
					}
					stringBuilder.Append("<tr>");
					stringBuilder.Append("<td>学校名称 </td>");
					stringBuilder.Append("<td>过保数量 </td>");
					stringBuilder.Append("<td>过保总价</td>");
					stringBuilder.Append("<td>操作</td>");
					stringBuilder.Append("</tr>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<tr>");
						stringBuilder.Append("<td class='typename'> <span>" + dataRow["AreaName"].ToString() + " </span></td>");
						stringBuilder.Append("<td class='typename'> <span>" + dataRow["Amount"].ToString() + " </span></td>");
						stringBuilder.Append("<td class='typename'> <span>" + dataRow["Total"].ToString() + " </span></td>");
						stringBuilder.Append(string.Concat(new string[]
						{
							"<td> <a class='aType' href='javascript:0;' onclick=\"Edit('",
							dataRow["ColumnID"].ToString(),
							"','",
							this.DateType.ToString(),
							"')\">详情</a></td>"
						}));
						stringBuilder.Append("</tr>");
					}
				}
				else
				{
					stringBuilder.Append("<tr><td colspan=\"4\">暂无信息</td></tr>");
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000292BC File Offset: 0x000274BC
		public string Where()
		{
			string text = "";
			this.modelAreas = this.bllAreas.GetModel(Convert.ToInt32(this._columnId));
			if (this.modelAreas != null)
			{
				text = this.modelAreas.ColumnPath;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Concat(new string[]
			{
				" (a.ColumnPath LIKE '",
				text,
				"|%'  OR a.ColumnID=",
				this._columnId,
				")"
			}));
			stringBuilder.Append("  and GuaranteePeriod >= GETDATE()");
			if (this.DateType == "year")
			{
				stringBuilder.Append("  and GuaranteePeriod <= DATEADD(YEAR,1,GetDate()) ");
			}
			else if (this.DateType == "month")
			{
				stringBuilder.Append("  and GuaranteePeriod <= DATEADD(MONTH,6,GetDate()) ");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000293B0 File Offset: 0x000275B0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040004CA RID: 1226
		private YunEdu.Model.BM_Areas modelAreas = new YunEdu.Model.BM_Areas();

		// Token: 0x040004CB RID: 1227
		private YunEdu.BLL.BM_Areas bllAreas = new YunEdu.BLL.BM_Areas();

		// Token: 0x040004CC RID: 1228
		private WXZB.Model.ZB_DeviceInfo model_Device = new WXZB.Model.ZB_DeviceInfo();

		// Token: 0x040004CD RID: 1229
		private WXZB.BLL.ZB_DeviceInfo bll_Device = new WXZB.BLL.ZB_DeviceInfo();

		// Token: 0x040004CE RID: 1230
		private string _columnId;

		// Token: 0x040004CF RID: 1231
		private string DateType;
	}
}
