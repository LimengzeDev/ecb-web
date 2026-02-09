using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x02000010 RID: 16
	public class wpsl_goods_select : IHttpHandler
	{
		// Token: 0x06000082 RID: 130 RVA: 0x0000E640 File Offset: 0x0000C840
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "getGoodTypes"))
				{
					if (!(text2 == "getGoodBrands"))
					{
						if (text2 == "getGoods")
						{
							this.GetGoods(context);
						}
					}
					else
					{
						this.GetGoodBrands(context);
					}
				}
				else
				{
					this.GetGoodTypes(context);
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000E6B4 File Offset: 0x0000C8B4
		private void GetGoodTypes(HttpContext context)
		{
			WPSL.BLL.wpsl_goods_type wpsl_goods_type = new WPSL.BLL.wpsl_goods_type();
			DataSet list = wpsl_goods_type.GetList(0, "ColumnId=" + this._ac.modelAreaUser.ColumnID, "SortId");
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x0000E708 File Offset: 0x0000C908
		private void GetGoodBrands(HttpContext context)
		{
			WPSL.BLL.wpsl_goods_brand wpsl_goods_brand = new WPSL.BLL.wpsl_goods_brand();
			DataSet list = wpsl_goods_brand.GetList(0, "ColumnId=" + this._ac.modelAreaUser.ColumnID, "SortId");
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000E75C File Offset: 0x0000C95C
		private void GetGoods(HttpContext context)
		{
			WPSL.BLL.wpsl_goods wpsl_goods = new WPSL.BLL.wpsl_goods();
			WPSL.BLL.wpsl_goods_type wpsl_goods_type = new WPSL.BLL.wpsl_goods_type();
			WPSL.BLL.wpsl_goods_brand wpsl_goods_brand = new WPSL.BLL.wpsl_goods_brand();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int.TryParse(context.Request.QueryString["typeId"], out num);
			int.TryParse(context.Request.QueryString["brandId"], out num2);
			int.TryParse(context.Request.QueryString["pageSize"], out num3);
			int num4;
			int.TryParse(context.Request.QueryString["currentPageIndex"], out num4);
			num3 = ((num3 > 0) ? num3 : 10);
			num4 = ((num4 > 0) ? num4 : 1);
			string text = DataSecurity.FilteSQLStrAll(context.Request.QueryString["keyword"]);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("a.ColumnId=" + this._ac.modelAreaUser.ColumnID);
			if (num > 0)
			{
				WPSL.Model.wpsl_goods_type model = wpsl_goods_type.GetModel(num);
				stringBuilder.Append(" and charindex('|" + model.TypePath + "|','|'+b.TypePath+'|')>0");
			}
			if (num2 > 0)
			{
				WPSL.Model.wpsl_goods_brand model2 = wpsl_goods_brand.GetModel(num2);
				stringBuilder.Append(" and charindex('|" + model2.BrandPath + "|','|'+c.BrandPath+'|')>0");
			}
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(string.Concat(new string[]
				{
					" and (a.Name like '%",
					text,
					"%' or a.SerialNo='",
					text,
					"')"
				}));
			}
			string text2 = "dbo.wpsl_goods a LEFT JOIN dbo.wpsl_goods_type b ON a.TypeId=b.Id and a.ColumnId=b.ColumnId LEFT JOIN dbo.wpsl_goods_brand c ON a.BrandId=c.Id and a.ColumnId=c.ColumnId";
			string showField = "a.SerialNo,a.Name,isnull(b.TypeName,'') TypeName,isnull(c.BrandName,'') BrandName,a.Unit";
			string orderField = "a.SerialNo";
			int count = GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString(), null);
			DataSet list = GetRecordByPageOrder.GetList(text2, num3, num4, showField, stringBuilder.ToString(), orderField, null);
			int num5 = (int)Math.Ceiling((double)count / (double)num3);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("pages", num5);
			dictionary.Add("dt", list.Tables[0]);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000086 RID: 134 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000068 RID: 104
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
