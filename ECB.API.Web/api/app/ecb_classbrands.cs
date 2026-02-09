using System;
using System.Data;
using System.Web;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x02000010 RID: 16
	public class ecb_classbrands : IHttpHandler
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00012E00 File Offset: 0x00011000
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "getClassBrands"))
					{
						if (text2 == "deleteClassBrands")
						{
							this.DeleteClassBrands(context);
						}
					}
					else
					{
						this.GetClassBrands(context);
					}
				}
			}
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00012E68 File Offset: 0x00011068
		private void GetClassBrands(HttpContext context)
		{
			int num = 10;
			int pageIndex = 1;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["columnId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["page"];
			string text4 = DataSecurity.FilteSQLStr(context.Request.QueryString["keyword"]);
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out num);
			}
			if (!string.IsNullOrEmpty(text3) && text3 != "0")
			{
				int.TryParse(text3, out pageIndex);
			}
			int columnID;
			if (!string.IsNullOrEmpty(text) && int.TryParse(text, out columnID))
			{
				ECB.API.BLL.BM_Areas bm_Areas = new ECB.API.BLL.BM_Areas();
				ECB.API.Model.BM_Areas model = bm_Areas.GetModel(columnID);
				string showField = "a.Id,a.ColumnId,b.AreaName,a.SeriaNo,a.Name";
				string text5 = "ecb_classbrands a left join BM_Areas b on a.ColumnId=b.ColumnID";
				string text6 = "a.ColumnPath+'|' like '" + model.ColumnPath + "|%'";
				if (!string.IsNullOrEmpty(text4))
				{
					text6 = text6 + " and a.SeriaNo like '" + text4 + "%'";
				}
				string orderField = "a.ColumnId,a.SeriaNo";
				int count = GetRecordByPageOrder.GetCount(text5, text6, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text5, num, pageIndex, showField, text6, orderField, null).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					actionResult.data = dataTable;
					actionResult.pageCount = pageCount;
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

		// Token: 0x060000D2 RID: 210 RVA: 0x00013074 File Offset: 0x00011274
		private void DeleteClassBrands(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["id"];
			if (Guid.TryParse(input, out empty))
			{
				ECB.API.BLL.ecb_classbrands ecb_classbrands = new ECB.API.BLL.ecb_classbrands();
				ECB.API.Model.ecb_classbrands model = ecb_classbrands.GetModel(empty);
				if (model != null)
				{
					ecb_classbrands.Delete(model.Id);
					actionResult.code = true;
					actionResult.msg = "删除成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未找到班牌信息";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未找到班牌信息";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00013138 File Offset: 0x00011338
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
