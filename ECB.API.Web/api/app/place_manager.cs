using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000037 RID: 55
	public class place_manager : IHttpHandler
	{
		// Token: 0x06000277 RID: 631 RVA: 0x000330AC File Offset: 0x000312AC
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["type"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GetPlace"))
					{
						if (text2 == "GetPlaceTimeTible")
						{
							this.GetPlaceTimeTible(context);
						}
					}
					else
					{
						this.GetPlace(context);
					}
				}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00033114 File Offset: 0x00031314
		private void GetPlace(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			int schoolColumnId;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out schoolColumnId))
			{
				ECB.API.Model.JC_TermInfos curTerm = new ECB.API.BLL.JC_TermInfos().GetCurTerm(schoolColumnId);
				DataTable dataTable = this.bll_place.GetList("  Id in (select PlaceId from ecb_TimeTable where TermID='" + curTerm.ID + "') order by SortID").Tables[0];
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
			IsoDateTimeConverter isoDateTimeConverter = new IsoDateTimeConverter
			{
				DateTimeFormat = "yyyy-MM-dd HH:mm"
			};
			context.Response.Write(JsonConvert.SerializeObject(actionResult, Formatting.Indented, new JsonConverter[]
			{
				isoDateTimeConverter
			}));
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00033210 File Offset: 0x00031410
		private void GetPlaceTimeTible(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string text = context.Request.QueryString["placeId"];
			if (!string.IsNullOrEmpty(text))
			{
				Guid.TryParse(text, out empty);
			}
			if (empty != Guid.Empty)
			{
				ECB.API.BLL.ecb_TimeTable ecb_TimeTable = new ECB.API.BLL.ecb_TimeTable();
				DataSet placeTimetable = ecb_TimeTable.GetPlaceTimetable(empty);
				if (placeTimetable != null && placeTimetable.Tables.Count > 0 && placeTimetable.Tables[0].Rows.Count > 0)
				{
					actionResult.code = true;
					actionResult.data = placeTimetable.Tables[0];
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未获取到信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未获取到信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00033318 File Offset: 0x00031518
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000122 RID: 290
		private ECB.API.BLL.ecb_place bll_place = new ECB.API.BLL.ecb_place();

		// Token: 0x04000123 RID: 291
		private ECB.API.Model.ecb_place model_place = new ECB.API.Model.ecb_place();

		// Token: 0x04000124 RID: 292
		private ECB.API.BLL.ecb_TimeTable bll_TimeTable = new ECB.API.BLL.ecb_TimeTable();
	}
}
