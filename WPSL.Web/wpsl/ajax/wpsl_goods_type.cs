using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using YunEdu.Authority;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x02000011 RID: 17
	public class wpsl_goods_type : IHttpHandler
	{
		// Token: 0x06000088 RID: 136 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (text2 == "deltype")
				{
					this.DeleteType(context);
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x0000EA1C File Offset: 0x0000CC1C
		private void DeleteType(HttpContext context)
		{
			wpsl_goods_type wpsl_goods_type = new wpsl_goods_type();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "false");
			dictionary.Add("msg", "删除失败！");
			dictionary.Add("ico", "2");
			int num = 0;
			if (int.TryParse(context.Request.QueryString["id"], out num))
			{
				if (wpsl_goods_type.ExistChild(num))
				{
					dictionary["msg"] = "删除失败,当前类型下有子类型！";
				}
				else if (wpsl_goods_type.ExistGoods(this._ac.modelAreaUser.ColumnID, num))
				{
					dictionary["msg"] = "删除失败,当前类型下存在物品！";
				}
				else
				{
					wpsl_goods_type.Delete(num);
					dictionary["code"] = "true";
					dictionary["msg"] = "删除成功！";
					dictionary["ico"] = "1";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600008A RID: 138 RVA: 0x0000EB38 File Offset: 0x0000CD38
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000069 RID: 105
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
