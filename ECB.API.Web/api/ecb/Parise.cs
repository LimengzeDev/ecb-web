using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.ecb
{
	// Token: 0x02000073 RID: 115
	public class Parise
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x0006C5F0 File Offset: 0x0006A7F0
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "getPraiseByStudent")
				{
					this.GetPraiseByStudent(context);
				}
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0006C634 File Offset: 0x0006A834
		public void GetPraiseByStudent(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["StudentId"];
			if (!string.IsNullOrEmpty(text))
			{
				ECB.API.Model.JC_StudentInfos model = new ECB.API.BLL.JC_StudentInfos().GetModel(new Guid(text));
				if (model != null)
				{
					DataTable dataTable = this.bll_Praise.GetPraiseByStudent(model.ColumnId.Value, model.ID.ToString()).Tables[0];
					if (dataTable.Rows.Count > 0)
					{
						actionResult.data = dataTable;
						actionResult.code = true;
					}
					else
					{
						actionResult.code = false;
					}
				}
			}
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x0400022E RID: 558
		private ECB.API.BLL.ecb_Praise bll_Praise = new ECB.API.BLL.ecb_Praise();
	}
}
