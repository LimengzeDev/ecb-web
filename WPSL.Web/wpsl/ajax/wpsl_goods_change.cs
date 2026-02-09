using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;

namespace WPSL.Web.wpsl.ajax
{
	// Token: 0x0200000E RID: 14
	public class wpsl_goods_change : IHttpHandler
	{
		// Token: 0x06000078 RID: 120 RVA: 0x0000D970 File Offset: 0x0000BB70
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "text/plain";
			string text = context.Request.QueryString["type"];
			string text2 = text;
			if (text2 != null)
			{
				if (!(text2 == "change"))
				{
					if (text2 == "save")
					{
						this.Save(context);
					}
				}
				else
				{
					this.Getchange(context);
				}
			}
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		private void Save(HttpContext context)
		{
			string value = context.Request.QueryString["object"];
			string value2 = context.Request.QueryString["object1"];
			string value3 = context.Request.QueryString["object2"];
			string text = context.Request.QueryString["applyNo"];
			string g = context.Request.QueryString["userId"];
			List<wpsl_goods_change.Goodsnum> list = new List<wpsl_goods_change.Goodsnum>();
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
			if (!string.IsNullOrEmpty(context.Request.QueryString["object"]))
			{
				list = JsonConvert.DeserializeObject<List<wpsl_goods_change.Goodsnum>>(value);
				if (list.Count > 0)
				{
					foreach (wpsl_goods_change.Goodsnum goodsnum in list)
					{
						dictionary.Add(goodsnum.SerialNo, goodsnum.GoodNum);
					}
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["object1"]))
			{
				list = JsonConvert.DeserializeObject<List<wpsl_goods_change.Goodsnum>>(value2);
				if (list.Count > 0)
				{
					foreach (wpsl_goods_change.Goodsnum goodsnum in list)
					{
						dictionary2.Add(goodsnum.SerialNo, goodsnum.GoodNum);
					}
				}
			}
			if (!string.IsNullOrEmpty(context.Request.QueryString["object2"]))
			{
				list = JsonConvert.DeserializeObject<List<wpsl_goods_change.Goodsnum>>(value3);
				if (list.Count > 0)
				{
					foreach (wpsl_goods_change.Goodsnum goodsnum in list)
					{
						dictionary3.Add(goodsnum.SerialNo, goodsnum.GoodNum);
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (this.bll_stock.StockNumSend(dictionary2, dictionary, dictionary3))
				{
					WPSL.Model.wpsl_goods wpsl_goods = new WPSL.Model.wpsl_goods();
					WPSL.BLL.wpsl_goods wpsl_goods2 = new WPSL.BLL.wpsl_goods();
					WPSL.Model.wpsl_apply wpsl_apply = new WPSL.Model.wpsl_apply();
					WPSL.BLL.wpsl_apply wpsl_apply2 = new WPSL.BLL.wpsl_apply();
					WPSL.Model.wpsl_delivery_detail wpsl_delivery_detail = new WPSL.Model.wpsl_delivery_detail();
					WPSL.BLL.wpsl_delivery_detail wpsl_delivery_detail2 = new WPSL.BLL.wpsl_delivery_detail();
					WPSL.Model.wpsl_delivery wpsl_delivery = new WPSL.Model.wpsl_delivery();
					WPSL.BLL.wpsl_delivery wpsl_delivery2 = new WPSL.BLL.wpsl_delivery();
					WPSL.Model.wpsl_apply_records wpsl_apply_records = new WPSL.Model.wpsl_apply_records();
					WPSL.BLL.wpsl_apply_records wpsl_apply_records2 = new WPSL.BLL.wpsl_apply_records();
					if (!string.IsNullOrEmpty(value3))
					{
						wpsl_apply = wpsl_apply2.GetModel(text);
						if (wpsl_apply != null)
						{
							string deliveryNo = "";
							foreach (KeyValuePair<string, int> keyValuePair in dictionary3)
							{
								wpsl_delivery_detail = new WPSL.Model.wpsl_delivery_detail();
								wpsl_delivery_detail.ColumnId = this.ac.modelAreaUser.ColumnID;
								wpsl_delivery_detail.ColumnPath = this.ac.modelAreaUser.ColumnPath;
								wpsl_delivery_detail.Num = new int?(Convert.ToInt32(keyValuePair.Value));
								wpsl_delivery_detail.SerialNo = keyValuePair.Key;
								DataTable dataTable = wpsl_delivery2.GetList(1, " DeliverTime  >= convert(varchar(11),getdate(),120)+'00:00:00' and DeliverTime <= convert(varchar(11),getdate(),120)+'23:59:59' ", "DeliverTime desc").Tables[0];
								if (dataTable.Rows.Count > 0)
								{
									foreach (object obj in dataTable.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										string text2 = dataRow["DeliveryNo"].ToString();
										string s = text2.Replace(text2.Substring(0, 10), "").Trim();
										int num = int.Parse(s) + 1;
										switch (num.ToString().Length)
										{
										case 1:
											wpsl_delivery_detail.DeliveryNo = string.Concat(new object[]
											{
												"CK",
												DateTime.Now.Year,
												DateTime.Now.Month,
												DateTime.Now.Day,
												"000",
												num
											});
											break;
										case 2:
											wpsl_delivery_detail.DeliveryNo = string.Concat(new object[]
											{
												"CK",
												DateTime.Now.Year,
												DateTime.Now.Month,
												DateTime.Now.Day,
												"00",
												num
											});
											break;
										case 3:
											wpsl_delivery_detail.DeliveryNo = string.Concat(new object[]
											{
												"CK",
												DateTime.Now.Year,
												DateTime.Now.Month,
												DateTime.Now.Day,
												"0",
												num
											});
											break;
										case 4:
											wpsl_delivery_detail.DeliveryNo = string.Concat(new object[]
											{
												"CK",
												DateTime.Now.Year,
												DateTime.Now.Month,
												DateTime.Now.Day,
												num
											});
											break;
										}
									}
								}
								else
								{
									wpsl_delivery_detail.DeliveryNo = string.Concat(new object[]
									{
										"CK",
										DateTime.Now.Year,
										DateTime.Now.Month,
										DateTime.Now.Day,
										"0001"
									});
								}
								if (!wpsl_delivery2.ExistsbycoloumnId(wpsl_delivery_detail.DeliveryNo))
								{
									wpsl_delivery_detail2.Add(wpsl_delivery_detail);
								}
								else
								{
									context.Response.Write("-1");
								}
								deliveryNo = wpsl_delivery_detail.DeliveryNo;
							}
							wpsl_delivery = new WPSL.Model.wpsl_delivery();
							wpsl_delivery.ApplyNo = wpsl_apply.ApplyNo;
							wpsl_delivery.ColumnId = this.ac.modelAreaUser.ColumnID;
							wpsl_delivery.ColumnPath = this.ac.modelAreaUser.ColumnPath;
							wpsl_delivery.Deliverer = new Guid(g);
							wpsl_delivery.DeliverTime = new DateTime?(DateTime.Now);
							wpsl_delivery.DeliveryNo = deliveryNo;
							wpsl_delivery.IsPrint = false;
							if (!wpsl_delivery2.ExistsbycoloumnId(wpsl_delivery_detail.DeliveryNo))
							{
								wpsl_delivery2.Add(wpsl_delivery);
							}
							wpsl_apply_records.ApplyNo = wpsl_apply.ApplyNo;
							wpsl_apply_records.ColumnId = this.ac.modelAreaUser.ColumnID;
							wpsl_apply_records.ColumnPath = this.ac.modelAreaUser.ColumnPath;
							wpsl_apply_records.Modifier = new Guid(g);
							wpsl_apply_records.ModifTime = new DateTime?(DateTime.Now);
							wpsl_apply_records.StatusCode = Convert.ToString(7);
							wpsl_apply_records2.Add(wpsl_apply_records);
							wpsl_apply.StatusCode = Convert.ToString(4);
							wpsl_apply2.UpdateApply(wpsl_apply);
						}
					}
					context.Response.Write("1");
				}
				else
				{
					context.Response.Write("-1");
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		private void Getchange(HttpContext context)
		{
			string text = context.Request.QueryString["Id"];
			string text2 = context.Request.QueryString["no"];
			string text3 = context.Request.QueryString["applyNo"];
			string text4 = context.Request.QueryString["goods"];
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(context.Request.QueryString["goods"]))
			{
				string[] array = text4.Trim().Split(new char[]
				{
					','
				});
				this.model_stock = this.bll_stock.GetModelbySerialNo(array[1]);
				if (this.model_stock != null)
				{
					this.model_apply_goods = this.bll_apply_goods.GetModel(new Guid(text));
					if (this.model_apply_goods != null)
					{
						int num = Convert.ToInt32(this.model_stock.StockNum);
						int num2 = Convert.ToInt32(this.model_apply_goods.Num);
						if (num >= num2)
						{
							DataTable dataTable = this.bll_apply_goods.GetList(string.Concat(new string[]
							{
								"ApplyNo='",
								text3,
								"'and SerialNo='",
								array[1],
								"'"
							})).Tables[0];
							if (dataTable != null && dataTable.Rows.Count > 0)
							{
								context.Response.Write("2");
							}
							else
							{
								stringBuilder.Append("<tr class='changeto' chagngeId='" + text + "' style='border: red;'>");
								stringBuilder.Append(string.Concat(new string[]
								{
									"<td align='center'><span serialno='",
									array[1],
									"'>",
									text2,
									"</span></td>"
								}));
								stringBuilder.Append("<td>" + array[0] + "</td>");
								stringBuilder.Append("<td align='center'>" + array[2] + "</td>");
								stringBuilder.Append("<td align='center'>" + num + "</td>");
								stringBuilder.Append("<td align='center' colspan='4'>" + num2 + "</td>");
								stringBuilder.Append("<td></td>");
								stringBuilder.Append("</tr>");
								context.Response.Write(stringBuilder.ToString());
							}
						}
						else
						{
							context.Response.Write("0");
						}
					}
				}
				else
				{
					context.Response.Write("0");
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600007B RID: 123 RVA: 0x0000E5A4 File Offset: 0x0000C7A4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000061 RID: 97
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x04000062 RID: 98
		private WPSL.Model.wpsl_apply_goods model_apply_goods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x04000063 RID: 99
		private WPSL.BLL.wpsl_apply_goods bll_apply_goods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x04000064 RID: 100
		private WPSL.Model.wpsl_goods_stock model_stock = new WPSL.Model.wpsl_goods_stock();

		// Token: 0x04000065 RID: 101
		private WPSL.BLL.wpsl_goods_stock bll_stock = new WPSL.BLL.wpsl_goods_stock();

		// Token: 0x0200000F RID: 15
		private class Goodsnum
		{
			// Token: 0x17000021 RID: 33
			// (get) Token: 0x0600007D RID: 125 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
			// (set) Token: 0x0600007E RID: 126 RVA: 0x0000E60F File Offset: 0x0000C80F
			public string SerialNo { get; set; }

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600007F RID: 127 RVA: 0x0000E618 File Offset: 0x0000C818
			// (set) Token: 0x06000080 RID: 128 RVA: 0x0000E62F File Offset: 0x0000C82F
			public int GoodNum { get; set; }
		}
	}
}
