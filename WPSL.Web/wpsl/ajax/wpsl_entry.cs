using System;
using System.Collections.Generic;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x0200000B RID: 11
	public class wpsl_entry : IHttpHandler
	{
		// Token: 0x06000068 RID: 104 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "save"))
				{
					if (text2 == "goods_save")
					{
						this.GoodsSaveEntry(context);
					}
				}
				else
				{
					this.SaveEntry(context);
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000D330 File Offset: 0x0000B530
		private void GoodsSaveEntry(HttpContext context)
		{
			string value = context.Request.Form["goodsList"];
			List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods> list = new List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods>();
			if (!string.IsNullOrEmpty(value))
			{
				list = JsonConvert.DeserializeObject<List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods>>(value);
			}
			if (list.Count > 0)
			{
				WPSL.Model.wpsl_entry wpsl_entry = new WPSL.Model.wpsl_entry();
				wpsl_entry.EntryTime = new DateTime?(DateTime.Now);
				wpsl_entry.EntryUser = new Guid(this._ac.UserId);
				wpsl_entry.ColumnId = this._ac.modelAreaUser.ColumnID;
				wpsl_entry.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				decimal num = 0m;
				foreach (WPSL.Web.wpsl.ajax.wpsl_entry.Goods goods in list)
				{
					if (goods.Num > 0)
					{
						WPSL.Model.wpsl_entry_detail wpsl_entry_detail = new WPSL.Model.wpsl_entry_detail();
						wpsl_entry_detail.ColumnId = this._ac.modelAreaUser.ColumnID;
						wpsl_entry_detail.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						wpsl_entry_detail.SerialNo = goods.SerialNo;
						wpsl_entry_detail.Num = new int?(goods.Num);
						wpsl_entry_detail.Price = new decimal?(goods.Price);
						num += (wpsl_entry_detail.TotalPrice = new decimal?(goods.Num * goods.Price)).Value;
						wpsl_entry.GoodsList.Add(wpsl_entry_detail);
					}
				}
				wpsl_entry.TotalPrice = new decimal?(num);
				if (this.bll_entry.Add(wpsl_entry))
				{
					context.Response.Write("1");
				}
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000D538 File Offset: 0x0000B738
		private void SaveEntry(HttpContext context)
		{
			string value = context.Request.Form["purchaseList"];
			Dictionary<string, List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods>> dictionary = new Dictionary<string, List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods>>();
			if (!string.IsNullOrEmpty(value))
			{
				dictionary = JsonConvert.DeserializeObject<Dictionary<string, List<WPSL.Web.wpsl.ajax.wpsl_entry.Goods>>>(value);
			}
			if (dictionary.Count > 0)
			{
				WPSL.Model.wpsl_entry wpsl_entry = new WPSL.Model.wpsl_entry();
				wpsl_entry.EntryTime = new DateTime?(DateTime.Now);
				wpsl_entry.EntryUser = new Guid(this._ac.UserId);
				wpsl_entry.ColumnId = this._ac.modelAreaUser.ColumnID;
				wpsl_entry.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				decimal num = 0m;
				string text = "";
				foreach (string text2 in dictionary.Keys)
				{
					text = text + text2 + ",";
					foreach (WPSL.Web.wpsl.ajax.wpsl_entry.Goods goods in dictionary[text2])
					{
						WPSL.Model.wpsl_entry_detail wpsl_entry_detail = new WPSL.Model.wpsl_entry_detail();
						wpsl_entry_detail.ColumnId = this._ac.modelAreaUser.ColumnID;
						wpsl_entry_detail.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						wpsl_entry_detail.SerialNo = goods.SerialNo;
						wpsl_entry_detail.Num = new int?(goods.Num);
						wpsl_entry_detail.Price = new decimal?(goods.Price);
						num += (wpsl_entry_detail.TotalPrice = new decimal?(goods.Num * goods.Price)).Value;
						wpsl_entry.GoodsList.Add(wpsl_entry_detail);
					}
				}
				wpsl_entry.PurchaseNos = text.Remove(text.Length - 1, 1);
				wpsl_entry.TotalPrice = new decimal?(num);
				if (this.bll_entry.Add(wpsl_entry))
				{
					context.Response.Write("1");
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000D7C4 File Offset: 0x0000B9C4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400005C RID: 92
		private WPSL.BLL.wpsl_entry bll_entry = new WPSL.BLL.wpsl_entry();

		// Token: 0x0400005D RID: 93
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0200000C RID: 12
		private class Goods
		{
			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600006D RID: 109 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
			// (set) Token: 0x0600006E RID: 110 RVA: 0x0000D80F File Offset: 0x0000BA0F
			public string SerialNo { get; set; }

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600006F RID: 111 RVA: 0x0000D818 File Offset: 0x0000BA18
			// (set) Token: 0x06000070 RID: 112 RVA: 0x0000D82F File Offset: 0x0000BA2F
			public int Num { get; set; }

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000071 RID: 113 RVA: 0x0000D838 File Offset: 0x0000BA38
			// (set) Token: 0x06000072 RID: 114 RVA: 0x0000D84F File Offset: 0x0000BA4F
			public decimal Price { get; set; }
		}
	}
}
