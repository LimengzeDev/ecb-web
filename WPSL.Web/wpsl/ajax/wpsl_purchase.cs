using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x02000012 RID: 18
	public class wpsl_purchase : IHttpHandler
	{
		// Token: 0x0600008C RID: 140 RVA: 0x0000EB60 File Offset: 0x0000CD60
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "save"))
				{
					if (text2 == "purchase_detail_allinfo")
					{
						this.GetPurchase_detail_allinfo(context);
					}
				}
				else
				{
					this.SavePurchase(context);
				}
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		private void SavePurchase(HttpContext context)
		{
			WPSL.BLL.wpsl_purchase wpsl_purchase = new WPSL.BLL.wpsl_purchase();
			WPSL.BLL.wpsl_purchase_records wpsl_purchase_records = new WPSL.BLL.wpsl_purchase_records();
			WPSL.BLL.wpsl_check_records wpsl_check_records = new WPSL.BLL.wpsl_check_records();
			WPSL.BLL.wpsl_flow_detail wpsl_flow_detail = new WPSL.BLL.wpsl_flow_detail();
			bool flag = false;
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("code", "false");
			dictionary.Add("msg", "保存失败！");
			dictionary.Add("ico", "2");
			string text = context.Request.Form["purchaseNo"];
			string title = context.Request.Form["title"];
			string reason = context.Request.Form["reason"];
			string value = context.Request.Form["goodsList"];
			List<WPSL.Web.wpsl.ajax.wpsl_purchase.Goods> list = new List<WPSL.Web.wpsl.ajax.wpsl_purchase.Goods>();
			decimal num = 0m;
			bool flag2 = true;
			WPSL.Model.wpsl_purchase wpsl_purchase2 = new WPSL.Model.wpsl_purchase();
			if (!string.IsNullOrEmpty(value))
			{
				list = JsonConvert.DeserializeObject<List<WPSL.Web.wpsl.ajax.wpsl_purchase.Goods>>(value);
			}
			if (!string.IsNullOrEmpty(text))
			{
				wpsl_purchase2 = wpsl_purchase.GetModel(text);
				wpsl_purchase2.Title = title;
				wpsl_purchase2.Reason = reason;
				if (list.Count > 0)
				{
					foreach (WPSL.Web.wpsl.ajax.wpsl_purchase.Goods goods in list)
					{
						WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail = new WPSL.Model.wpsl_purchase_detail();
						wpsl_purchase_detail.ColumnId = wpsl_purchase2.ColumnId;
						wpsl_purchase_detail.ColumnPath = wpsl_purchase2.ColumnPath;
						wpsl_purchase_detail.SerialNo = goods.SerialNo;
						wpsl_purchase_detail.Num = new int?(goods.GoodNum);
						wpsl_purchase_detail.EstimatePrice = new decimal?(goods.GoodPrice);
						wpsl_purchase_detail.EstimateTotalPrice = new decimal?(goods.GoodPrice * goods.GoodNum);
						if (wpsl_purchase_detail.EstimatePrice > new decimal(999999.99) || wpsl_purchase_detail.EstimateTotalPrice > new decimal(99999999.99))
						{
							flag2 = false;
							dictionary["msg"] = "保存失败，" + goods.GoodName + "申购金额过大！";
							break;
						}
						num += wpsl_purchase_detail.EstimateTotalPrice.Value;
						wpsl_purchase2.GoodsList.Add(wpsl_purchase_detail);
					}
				}
				if (flag2)
				{
					if (num > new decimal(99999999.99))
					{
						dictionary["msg"] = "保存失败，申购总额过大！";
					}
					else
					{
						wpsl_purchase2.EstimateTotalPrice = new decimal?(num);
						WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 2.ToString(), num);
						if (flow != null)
						{
							if (wpsl_purchase2.StatusCode == 2.ToString() || wpsl_purchase2.StatusCode == 5.ToString())
							{
								wpsl_purchase2.FlowId = flow.FlowId;
								wpsl_purchase2.FlowCode = flow.FlowCode;
								wpsl_purchase2.StatusCode = 1.ToString();
								flag = wpsl_purchase.Update(wpsl_purchase2);
								wpsl_purchase_records.Add(new WPSL.Model.wpsl_purchase_records
								{
									ColumnId = wpsl_purchase2.ColumnId.Value,
									ColumnPath = wpsl_purchase2.ColumnPath,
									PurchaseNo = wpsl_purchase2.PurchaseNo,
									Modifier = wpsl_purchase2.Creator,
									ModifTime = new DateTime?(DateTime.Now),
									FlowCode = "",
									FlowId = Guid.Empty,
									StatusCode = 1.ToString()
								});
							}
							else if (wpsl_purchase2.StatusCode == 1.ToString())
							{
								if (!wpsl_check_records.ExitsRecord(wpsl_purchase2.ColumnId.Value, wpsl_purchase2.PurchaseNo))
								{
									wpsl_purchase2.FlowId = flow.FlowId;
									wpsl_purchase2.FlowCode = flow.FlowCode;
									wpsl_purchase2.StatusCode = 1.ToString();
									flag = wpsl_purchase.Update(wpsl_purchase2);
								}
								else
								{
									dictionary["msg"] = "保存失败，申购单已处于审核流程中！";
								}
							}
							else
							{
								dictionary["msg"] = "保存失败，申购单已处于审核流程中！";
							}
						}
						else
						{
							dictionary["msg"] = "保存失败，未设置申购审核流程或申购额度超出审核额度！";
						}
					}
				}
			}
			else
			{
				wpsl_purchase2.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
				wpsl_purchase2.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				if (list.Count > 0)
				{
					foreach (WPSL.Web.wpsl.ajax.wpsl_purchase.Goods goods in list)
					{
						WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail = new WPSL.Model.wpsl_purchase_detail();
						wpsl_purchase_detail.ColumnId = wpsl_purchase2.ColumnId;
						wpsl_purchase_detail.ColumnPath = wpsl_purchase2.ColumnPath;
						wpsl_purchase_detail.SerialNo = goods.SerialNo;
						wpsl_purchase_detail.Num = new int?(goods.GoodNum);
						wpsl_purchase_detail.EstimatePrice = new decimal?(goods.GoodPrice);
						wpsl_purchase_detail.EstimateTotalPrice = new decimal?(goods.GoodPrice * goods.GoodNum);
						if (wpsl_purchase_detail.EstimatePrice > new decimal(999999.99) || wpsl_purchase_detail.EstimateTotalPrice > new decimal(99999999.99))
						{
							flag2 = false;
							dictionary["msg"] = "保存失败，" + goods.GoodName + "申购金额过大！";
							break;
						}
						num += wpsl_purchase_detail.EstimateTotalPrice.Value;
						wpsl_purchase2.GoodsList.Add(wpsl_purchase_detail);
					}
				}
				if (flag2)
				{
					if (num > new decimal(99999999.99))
					{
						dictionary["msg"] = "保存失败，申购总额过大！";
					}
					else
					{
						WPSL.Model.wpsl_flow_detail flow = wpsl_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 2.ToString(), num);
						if (flow != null)
						{
							wpsl_purchase2.CreateTime = new DateTime?(DateTime.Now);
							wpsl_purchase2.Creator = new Guid(this._ac.UserId);
							wpsl_purchase2.FlowId = flow.FlowId;
							wpsl_purchase2.FlowCode = flow.FlowCode;
							wpsl_purchase2.IsPrint = false;
							wpsl_purchase2.Reason = reason;
							wpsl_purchase2.Title = title;
							wpsl_purchase2.StatusCode = 1.ToString();
							wpsl_purchase2.IsPrint = false;
							wpsl_purchase2.EstimateTotalPrice = new decimal?(num);
							flag = wpsl_purchase.Add(wpsl_purchase2);
							wpsl_purchase_records.Add(new WPSL.Model.wpsl_purchase_records
							{
								ColumnId = wpsl_purchase2.ColumnId.Value,
								ColumnPath = wpsl_purchase2.ColumnPath,
								PurchaseNo = wpsl_purchase2.PurchaseNo,
								Modifier = wpsl_purchase2.Creator,
								ModifTime = wpsl_purchase2.CreateTime,
								FlowCode = "",
								FlowId = Guid.Empty,
								StatusCode = 1.ToString()
							});
						}
						else
						{
							dictionary["msg"] = "保存失败，未找到申购审核流程或申购额度超出审核额度！";
						}
					}
				}
			}
			if (flag)
			{
				dictionary["code"] = "true";
				dictionary["msg"] = "保存成功！";
				dictionary["ico"] = "1";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0000F500 File Offset: 0x0000D700
		private void GetPurchase_detail_allinfo(HttpContext context)
		{
			string text = DataSecurity.FilteSQLStrAll(context.Request["PurchaseNo"]);
			WPSL.Model.wpsl_purchase model = new WPSL.BLL.wpsl_purchase().GetModel(text);
			DataTable value = new WPSL.BLL.wpsl_purchase_detail().GetGoogsList(0, "PurchaseNo='" + text + "'", "wpsl_purchase_detail.SerialNo", "wpsl_goods.SerialNo,ISNULL(Name,'')Name,ISNULL(Unit,'')Unit,Num,PurchaseNum,Price,TotalPrice").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append("\"PurchaseNo\":\"" + text + "\",");
			if (model != null)
			{
				stringBuilder.Append("\"Title\":\"" + model.Title + "\",");
				stringBuilder.Append("\"Reason\":\"" + model.Reason + "\",");
				stringBuilder.Append("\"Creator\":\"" + new aspnet_Users().GetCName(model.Creator) + "\",");
			}
			stringBuilder.Append("\"list\":" + JsonConvert.SerializeObject(value));
			stringBuilder.Append("}");
			context.Response.Write(stringBuilder.ToString());
			context.Response.End();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000F638 File Offset: 0x0000D838
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006A RID: 106
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x02000013 RID: 19
		private class Goods
		{
			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000091 RID: 145 RVA: 0x0000F660 File Offset: 0x0000D860
			// (set) Token: 0x06000092 RID: 146 RVA: 0x0000F677 File Offset: 0x0000D877
			public string GoodName { get; set; }

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x06000093 RID: 147 RVA: 0x0000F680 File Offset: 0x0000D880
			// (set) Token: 0x06000094 RID: 148 RVA: 0x0000F697 File Offset: 0x0000D897
			public string SerialNo { get; set; }

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000095 RID: 149 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
			// (set) Token: 0x06000096 RID: 150 RVA: 0x0000F6B7 File Offset: 0x0000D8B7
			public int GoodNum { get; set; }

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x06000097 RID: 151 RVA: 0x0000F6C0 File Offset: 0x0000D8C0
			// (set) Token: 0x06000098 RID: 152 RVA: 0x0000F6D7 File Offset: 0x0000D8D7
			public decimal GoodPrice { get; set; }
		}
	}
}
