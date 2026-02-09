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
	// Token: 0x02000035 RID: 53
	public class message : IHttpHandler
	{
		// Token: 0x0600026D RID: 621 RVA: 0x000321B4 File Offset: 0x000303B4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getPreList"))
				{
					if (!(text2 == "getNoReadCount"))
					{
						if (text2 == "readMsg")
						{
							this.ReadMessage(context);
						}
					}
					else
					{
						this.GetNoReadMsgCount(context);
					}
				}
				else
				{
					this.GetPreList(context);
				}
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00032228 File Offset: 0x00030428
		private void GetPreList(HttpContext context)
		{
			Guid empty = Guid.Empty;
			int count = 10;
			ActionResult actionResult = new ActionResult();
			string text = context.Request.QueryString["userId"];
			string text2 = context.Request.QueryString["pageSize"];
			string text3 = context.Request.QueryString["id"];
			string text4 = context.Request.QueryString["cateId"];
			if (string.IsNullOrEmpty(text4))
			{
				text4 = "";
			}
			int isRead = 0;
			string text5 = context.Request.QueryString["isRead"];
			if (!string.IsNullOrEmpty(text5))
			{
				int.TryParse(text5, out isRead);
			}
			if (!string.IsNullOrEmpty(text2) && text2 != "0")
			{
				int.TryParse(text2, out count);
			}
			if (!string.IsNullOrEmpty(text3))
			{
				Guid.TryParse(text3, out empty);
			}
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId))
			{
				DateTime endTime = DateTime.Now.AddHours(1.0);
				ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
				if (empty != Guid.Empty)
				{
					ECB.API.Model.xy_app_msg_receive model = xy_app_msg_receive.GetModel(empty);
					if (model != null && model.push_time != null)
					{
						endTime = model.push_time.Value;
					}
				}
				DataTable dataTable = xy_app_msg_receive.GetPreList(count, userId, empty, endTime, text4, isRead).Tables[0];
				if (dataTable.Rows.Count > 0)
				{
					string text6 = ",01,11,";
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string str = string.Empty;
						if (dataRow["cateId"] != null)
						{
							str = dataRow["cateId"].ToString();
						}
						if (text6.IndexOf("," + str + ",") == -1)
						{
							Guid id = new Guid(dataRow["id"].ToString());
							xy_app_msg_receive.ReadMessageById(id);
							dataRow["isRead"] = true;
							dataRow["read_time"] = DateTime.Now;
						}
					}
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

		// Token: 0x0600026F RID: 623 RVA: 0x00032568 File Offset: 0x00030768
		private void GetNoReadMsgCount(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
			string input = context.Request.QueryString["userId"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				int noReadCount = xy_app_msg_receive.GetNoReadCount(empty);
				actionResult.code = true;
				actionResult.data = noReadCount;
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "信息不正确";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000325FC File Offset: 0x000307FC
		private void ReadMessage(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			string text = context.Request.Form["userId"];
			string text2 = context.Request.Form["ids"];
			Guid userId;
			if (!string.IsNullOrEmpty(text) && Guid.TryParse(text, out userId) && !string.IsNullOrEmpty(text2))
			{
				ECB.API.BLL.xy_app_msg_receive xy_app_msg_receive = new ECB.API.BLL.xy_app_msg_receive();
				text2 = DataSecurity.FilteSQLStr(text2);
				text2 = "'" + text2.Replace(",", "','") + "'";
				actionResult.code = xy_app_msg_receive.ReadMessage(userId, text2);
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000271 RID: 625 RVA: 0x000326B0 File Offset: 0x000308B0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
