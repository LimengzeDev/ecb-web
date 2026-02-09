using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using XWRZ.BLL;
using XWRZ.Model;
using YunEdu.BLL;

namespace XWRZ.Web.xwrz.ajax
{
	// Token: 0x02000002 RID: 2
	public class xwrz_records : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string a;
			if ((a = text) != null)
			{
				if (!(a == "getrecordsdetail"))
				{
					return;
				}
				this.GetRecordDetail(context);
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002090 File Offset: 0x00000290
		private void GetRecordDetail(HttpContext context)
		{
			int id;
			if (!string.IsNullOrEmpty(context.Request.QueryString["recordId"]) && int.TryParse(context.Request.QueryString["recordId"], out id))
			{
				XWRZ.BLL.xwrz_records xwrz_records = new XWRZ.BLL.xwrz_records();
				XWRZ.Model.xwrz_records model = xwrz_records.GetModel(id);
				if (model != null)
				{
					aspnet_Users aspnet_Users = new aspnet_Users();
					JC_GradeInfos jc_GradeInfos = new JC_GradeInfos();
					JC_ClassInfos jc_ClassInfos = new JC_ClassInfos();
					XWRZ.BLL.xwrz_items xwrz_items = new XWRZ.BLL.xwrz_items();
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("title", model.Title);
					dictionary.Add("grade", jc_GradeInfos.GetModel(model.GradeId).GradeName);
					dictionary.Add("class", jc_ClassInfos.GetModel(model.ClassId).ClassName);
					dictionary.Add("item", xwrz_items.GetModel(model.ItemId).Description);
					dictionary.Add("score", model.Score.ToString() + "分");
					dictionary.Add("description", model.Description);
					dictionary.Add("user", aspnet_Users.GetCName(model.UserId));
					dictionary.Add("date", model.CreateTime.Value.ToString("yyyy-MM-dd"));
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
				}
			}
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002209 File Offset: 0x00000409
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}
	}
}
