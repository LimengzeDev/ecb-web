using System;
using System.Data;
using System.Text;
using System.Web;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web.Admin.ajax
{
	// Token: 0x0200003C RID: 60
	public class Handler1 : IHttpHandler
	{
		// Token: 0x06000151 RID: 337 RVA: 0x000147B8 File Offset: 0x000129B8
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request["type"] == "getDay")
			{
				context.Response.Write(this.GetDayByMonth(context));
				return;
			}
			if (context.Request["type"] == "saveDay")
			{
				context.Response.Write(this.SaveDayByMonth(context));
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00014834 File Offset: 0x00012A34
		private string GetDayByMonth(HttpContext context)
		{
			int month = 0;
			StringBuilder stringBuilder = new StringBuilder();
			Guid gradeId;
			if (!string.IsNullOrEmpty(context.Request["gradeId"]) && Guid.TryParse(context.Request["gradeId"], out gradeId) && context.Request["month"] != null && int.TryParse(context.Request["month"].ToString(), out month))
			{
				DataSet daysByMonth = this.bllHoliday.GetDaysByMonth(gradeId, month);
				if (daysByMonth != null && daysByMonth.Tables.Count > 0 && daysByMonth.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in daysByMonth.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append(Convert.ToDateTime(dataRow["Holiday"].ToString()).ToString("yyyy-MM-dd") + ",");
					}
				}
				return "{\"code\":\"0\",\"msg\":\"" + stringBuilder.ToString() + "\"}";
			}
			return "{\"code\":\"1\",\"msg\":\"参数错误,请重试\"}";
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001499C File Offset: 0x00012B9C
		private string SaveDayByMonth(HttpContext context)
		{
			int month = 0;
			new StringBuilder();
			Guid guid;
			if (context.Request["daylist"] != null && !string.IsNullOrEmpty(context.Request["gradeId"]) && Guid.TryParse(context.Request["gradeId"], out guid) && context.Request["month"] != null && int.TryParse(context.Request["month"].ToString(), out month))
			{
				this.modelGrade = this.bllGradeInfo.GetModel(guid);
				if (this.modelGrade != null && this.modelGrade.SchoolColumnId != null)
				{
					if (this.bllHoliday.SetHoliday(this.modelGrade.SchoolColumnId.Value, this.modelGrade.SchoolColumnPath, guid, month, context.Request["daylist"]) > 0)
					{
						return "{\"code\":\"0\",\"msg\":\"保存成功!\"}";
					}
					return "{\"code\":\"2\",\"msg\":\"数据库执行出错,数据回滚\"}";
				}
			}
			return "{\"code\":\"1\",\"msg\":\"参数错误,请重试\"}";
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00014AAD File Offset: 0x00012CAD
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400029D RID: 669
		private YunEdu.BLL.JC_HoliDay bllHoliday = new YunEdu.BLL.JC_HoliDay();

		// Token: 0x0400029E RID: 670
		private YunEdu.BLL.JC_GradeInfos bllGradeInfo = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400029F RID: 671
		private YunEdu.Model.JC_GradeInfos modelGrade = new YunEdu.Model.JC_GradeInfos();
	}
}
