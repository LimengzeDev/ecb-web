using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;

namespace OA.Web.oa.Ajax
{
	// Token: 0x020000C8 RID: 200
	public class GetGroup : IHttpHandler
	{
		// Token: 0x06000469 RID: 1129 RVA: 0x0005517C File Offset: 0x0005337C
		public void ProcessRequest(HttpContext context)
		{
			if (context.Request.QueryString["type"] != null)
			{
				this._type = context.Request.QueryString["type"];
			}
			string type;
			if ((type = this._type) != null)
			{
				if (!(type == "GetCreator"))
				{
					return;
				}
				this.GetCreator(context);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000551DC File Offset: 0x000533DC
		private void GetCreator(HttpContext context)
		{
			string arg = "1";
			string arg2 = "获取数据成功";
			string arg3 = context.Request.QueryString["Id"];
			UserGroup userGroup = new UserGroup();
			string strWhere = string.Format(" Id='{0}' ", arg3);
			DataSet list = userGroup.GetList(1, strWhere, "Creator");
			string arg4 = JsonConvert.SerializeObject(list);
			string s = string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\",\"data\":{2}}}", arg, arg2, arg4);
			context.Response.Write(s);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00055260 File Offset: 0x00053460
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000997 RID: 2455
		private string _type = "";
	}
}
