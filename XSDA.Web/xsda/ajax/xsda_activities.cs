using System;
using System.Data;
using System.Web;
using Newtonsoft.Json;
using XSDA.BLL;

namespace XSDA.Web.xsda.ajax
{
	// Token: 0x0200000B RID: 11
	public class xsda_activities : IHttpHandler
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00006670 File Offset: 0x00004870
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["type"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "GetAvtivites"))
				{
					return;
				}
				this.GetAvtivites(context);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000066C0 File Offset: 0x000048C0
		private void GetAvtivites(HttpContext context)
		{
			if (!string.IsNullOrEmpty(context.Request.QueryString["TermId"]))
			{
				Guid.TryParse(context.Request.QueryString["TermId"], out this.TermId);
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["ClassId"]))
			{
				Guid.TryParse(context.Request.QueryString["ClassId"], out this.ClassId);
			}
			DataSet listById = this._bllFeaturedActivities.GetListById(this.TermId.ToString(), this.ClassId.ToString());
			string s = JsonConvert.SerializeObject(listById);
			context.Response.Write(s);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00006788 File Offset: 0x00004988
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400004F RID: 79
		private DA_XS_FeaturedActivities _bllFeaturedActivities = new DA_XS_FeaturedActivities();

		// Token: 0x04000050 RID: 80
		private Guid ClassId = Guid.Empty;

		// Token: 0x04000051 RID: 81
		private Guid TermId = Guid.Empty;
	}
}
