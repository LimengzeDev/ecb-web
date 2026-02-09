using System;
using System.Data;
using System.Web;
using System.Web.Security;
using ECB.API.BLL;
using ECB.API.Common;
using ECB.API.Common.DEncrypt;
using ECB.API.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ECB.API.Web.api.app
{
	// Token: 0x0200005E RID: 94
	public class user_manager : IHttpHandler
	{
		// Token: 0x060003E7 RID: 999 RVA: 0x0004F9D4 File Offset: 0x0004DBD4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getList"))
				{
					if (text2 == "unLock")
					{
						this.UnLock(context);
					}
				}
				else
				{
					this.GetUserList(context);
				}
			}
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0004FA30 File Offset: 0x0004DC30
		private void GetUserList(HttpContext context)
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
				string showField = "a.ColumnID,b.AreaName,a.ColumnPath,a.UserId,a.UserName,a.Photo,a.CName,a.LastLoginDate";
				string text5 = "aspnet_Membership a left join BM_Areas b on a.ColumnID=b.ColumnID";
				string strWhere = "";
				if (!string.IsNullOrEmpty(text4))
				{
					strWhere = string.Format("(a.CName like '{0}%' or a.UserName like '{0}%' or a.MobilePhone like '{1}%' or a.IDCardNo like '{0}%')", text4, DESEncrypt.Encrypt(text4));
				}
				string orderField = "a.CreateDate desc";
				int count = GetRecordByPageOrder.GetCount(text5, strWhere, null);
				int pageCount = (int)Math.Ceiling((double)count / (double)num);
				DataTable dataTable = GetRecordByPageOrder.GetList(text5, num, pageIndex, showField, strWhere, orderField, null).Tables[0];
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

		// Token: 0x060003E9 RID: 1001 RVA: 0x0004FC2C File Offset: 0x0004DE2C
		private void UnLock(HttpContext context)
		{
			ActionResult actionResult = new ActionResult();
			Guid empty = Guid.Empty;
			string input = context.Request.QueryString["userId"];
			if (Guid.TryParse(input, out empty))
			{
				MembershipUser user = Membership.GetUser(empty);
				if (user != null)
				{
					user.UnlockUser();
					actionResult.code = true;
					actionResult.msg = "解锁成功";
				}
				else
				{
					actionResult.code = false;
					actionResult.msg = "未找到用户";
				}
			}
			else
			{
				actionResult.code = false;
				actionResult.msg = "未找到用户";
			}
			context.Response.Write(JsonConvert.SerializeObject(actionResult));
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x0004FCE4 File Offset: 0x0004DEE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
