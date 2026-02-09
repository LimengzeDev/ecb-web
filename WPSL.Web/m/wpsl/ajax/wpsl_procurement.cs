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
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace WPSL.Web.m.wpsl.ajax
{
	// Token: 0x02000005 RID: 5
	public class wpsl_procurement : IHttpHandler
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00005AA4 File Offset: 0x00003CA4
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string text2 = text;
			switch (text2)
			{
			case "show":
				try
				{
					this.show(context);
				}
				catch (Exception)
				{
					throw;
				}
				break;
			case "showEdit":
				this.showEdit(context);
				break;
			case "Edit":
				this.editSave(context);
				break;
			case "save":
				this.save(context);
				break;
			case "receiveShow":
				this.recevieInfo(context);
				break;
			case "received":
				this.checkRecevie(context);
				break;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00005BB8 File Offset: 0x00003DB8
		private void show(HttpContext context)
		{
			string str = context.Request.Form["PurchaseNo"];
			DataTable dataTable = this.bll_purchase_detail.GetMobleshow("PurchaseNo='" + str + "'").Tables[0];
			StringBuilder stringBuilder = new StringBuilder();
			decimal num = 0m;
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					try
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							"<div class='goods_details row'><div class='col-xs-12'><div class='row_right col-xs-8'><div class='row_1'><span class='goods_name'>",
							dataTable.Rows[i]["Gname"],
							"</span><span class='SerialNo'>",
							dataTable.Rows[i]["SerialNo"],
							"</span></div><div class='row_2'><span class=''>采购数量：<span class='goods_num'>",
							dataTable.Rows[i]["Num"],
							"</span><span class='goods_unit'>",
							dataTable.Rows[i]["Unit"],
							"</span></div><span class='goods_price'>",
							dataTable.Rows[i]["TotalPrice"],
							"</span></div>"
						}));
						if (!string.IsNullOrEmpty(dataTable.Rows[i]["TotalPrice"].ToString()))
						{
							num += (decimal)dataTable.Rows[i]["TotalPrice"];
						}
						else
						{
							num = num;
						}
						DataTable dataTable2 = this.bll_purchase_detail.GetImaList("SerialNo='" + dataTable.Rows[i]["SerialNo"] + "'").Tables[0];
						if (dataTable2 != null && dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["Image"].ToString() != "")
						{
							for (int j = 0; j < dataTable2.Rows.Count; j++)
							{
								if (j >= 4)
								{
									break;
								}
								if (j == 0 && dataTable2.Rows.Count == 1)
								{
									stringBuilder.Append("<div class='row_left col-xs-4'><img class='t_image' src='" + dataTable2.Rows[j]["Image"] + "'></div></div><div style='clear:both'></div></div>");
								}
								else if (j == 0 && dataTable2.Rows.Count >= 2)
								{
									stringBuilder.Append("<div class='row_left col-xs-4'><img class='t_image' src='" + dataTable2.Rows[j]["Image"] + "'></div></div><div style='clear:both'></div><div class='ima_list col-xs-12'><ul class='row'>");
								}
								else
								{
									stringBuilder.Append("<li class='col-xs-4'><img src='" + dataTable2.Rows[j]["Image"] + "'></li>");
								}
							}
							if (dataTable2.Rows.Count > 1)
							{
								stringBuilder.Append("<li style='clear:both'></li></ul></div></div>");
							}
						}
						else
						{
							stringBuilder.Append("<div class='row_left col-xs-4'><img class='t_image' src='./images/timg.jpg'></div></div></div>");
						}
					}
					catch (Exception ex)
					{
						throw ex;
					}
				}
			}
			stringBuilder.Append(string.Concat(new object[]
			{
				"|",
				num,
				"|",
				dataTable.Rows.Count
			}));
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00005FCC File Offset: 0x000041CC
		private void showEdit(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string text2 = context.Request.Form["SerialNo"];
			DataTable dataTable = this.bll_purchase_detail.GetMobleshow(string.Concat(new string[]
			{
				"PurchaseNo='",
				text,
				"' and a.SerialNo='",
				text2,
				"'"
			})).Tables[0];
			List<string> list = new List<string>();
			if (dataTable.Rows.Count > 0)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["Gname"].ToString());
					list.Add(dataRow["SerialNo"].ToString());
					list.Add(dataRow["Num"].ToString());
					list.Add(dataRow["Unit"].ToString());
					if (dataRow["Price"].ToString() != "")
					{
						list.Add(dataRow["Price"].ToString());
					}
					else
					{
						list.Add("");
					}
					DataTable dataTable2 = this.bll_purchase_detail.GetTopImaList("SerialNo='" + dataRow["SerialNo"] + "'").Tables[0];
					if (dataTable2.Rows.Count > 0)
					{
						list.Add(dataTable2.Rows[0]["Image"].ToString());
					}
					else
					{
						list.Add("./images/timg.jpg");
					}
				}
			}
			string s = JsonConvert.SerializeObject(list);
			context.Response.Write(s);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00006228 File Offset: 0x00004428
		private void editSave(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string text2 = context.Request.Form["SerialNo"];
			string s = context.Request.Form["Price"];
			string s2 = context.Request.Form["Num"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase_detail = this.bll_purchase_detail.GetModel(text, text2);
				this.model_purchase_detail.Price = new decimal?(decimal.Parse(s));
				this.model_purchase_detail.Num = new int?(int.Parse(s2));
				this.model_purchase_detail.TotalPrice = new decimal?(decimal.Parse(s) * int.Parse(s2));
				this.bll_purchase_detail.Update(this.model_purchase_detail);
			}
			if (!string.IsNullOrEmpty(text2))
			{
				this.model_goods_images = new WPSL.Model.wpsl_good_images();
				string text3 = context.Request.Form["hidImgMediaId"];
				try
				{
					QyUploadFileApi qyUploadFileApi = new QyUploadFileApi();
					List<string> list = new List<string>();
					string directory = CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, CodeTable.FileType.images);
					if (!string.IsNullOrEmpty(text3))
					{
						foreach (string media_id in text3.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string text4 = qyUploadFileApi.DownLoadFile(directory, media_id);
							if (!string.IsNullOrEmpty(text4))
							{
								this.model_goods_images.SerialNo = text2;
								this.model_goods_images.Image = text4;
								this.bll_good_images.Add(this.model_goods_images);
							}
						}
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
			context.Response.Write("提交成功");
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00006440 File Offset: 0x00004640
		private void save(HttpContext context)
		{
			string purchaseNo = context.Request.Form["PurchaseNo"];
			string s = context.Request.Form["TotalPrice"];
			string text = context.Request.Form["Num"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string s2 = "";
			this.model_purchase = this.bll_purchase.GetModel(purchaseNo);
			YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(this._ac.UserId));
			this.model_flow_detail = this.bll_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 3.ToString());
			if (this.model_flow_detail != null)
			{
				this.model_purchase.TotalPrice = new decimal?(decimal.Parse(s));
				this.model_purchase.StatusCode = 7.ToString();
				this.model_purchase.Purchaser = new Guid(this._ac.UserId);
				this.model_purchase.FlowCode = this.model_flow_detail.FlowCode;
				this.model_purchase.FlowId = this.model_flow_detail.FlowId;
				this.model_purchase.PurchaserPhone = model.MobilePhone;
				this.model_purchase.PurchaseTime = new DateTime?(DateTime.Now);
				this.bll_purchase.UpdatePurchase(this.model_purchase);
				WPSL.Model.wpsl_purchase_records wpsl_purchase_records = new WPSL.Model.wpsl_purchase_records();
				wpsl_purchase_records.PurchaseNo = this.model_purchase.PurchaseNo;
				wpsl_purchase_records.ColumnId = this.model_purchase.ColumnId.Value;
				wpsl_purchase_records.ColumnPath = this.model_purchase.ColumnPath;
				wpsl_purchase_records.StatusCode = 11.ToString();
				wpsl_purchase_records.Modifier = new Guid(this._ac.UserId);
				wpsl_purchase_records.ModifTime = new DateTime?(DateTime.Now);
				new WPSL.BLL.wpsl_purchase_records().Add(wpsl_purchase_records);
				s2 = "提交成功";
				DataTable dataTable = this.bll_flowcheck.GetdataList(this.model_purchase.FlowId, int.Parse(this.model_purchase.FlowCode).ToString()).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_procurement_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					string text2 = string.Empty;
					int num = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num++;
						text2 = text2 + dataRow["UserName"].ToString() + "|";
						if (num % 100 == 0 || num == dataTable.Rows.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text2 = text2.Substring(0, text2.Length - 1);
							qyArticlesNews.title = "物品采购审核";
							qyArticlesNews.description = "您有一个物品采购待审核！";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_procurement_check_list.html?MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
							qyNewsMessage.touser = text2;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							text2 = "";
						}
					}
				}
			}
			else
			{
				s2 = "提交失败，未设置采购审核流程！";
			}
			context.Response.Write(s2);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000068B0 File Offset: 0x00004AB0
		private void recevieInfo(HttpContext context)
		{
			string text = context.Request.Form["ApplyNo"];
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_applygoods.GetSendInfo(text).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						"<dl><dd class='col-xs-12'><span class='font-color'>申领单号：</span><span class='applyNo'>",
						dataTable.Rows[0]["ApplyNo"],
						"</span></dd><dd  class='col-xs-12'><span class='font-color'>申领人：</span><span class='applier'>",
						dataTable.Rows[0]["CreatorName"],
						"</span></dd><dd class='col-xs-6'><b>申领明细单>></b></dd><dd class='col-xs-12'><span class='font-color'>申领物品：</span>"
					}));
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						DataTable dataTable2 = this.bll_good_images.GetList(1, "SerialNo='" + dataRow["SerialNo"] + "'", "SerialNo").Tables[0];
						if (dataTable2 != null && dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["Image"].ToString() != "")
						{
							stringBuilder.Append("<div class='wupin'><div class='img-list'><img class='img' src='" + dataTable2.Rows[0]["Image"] + "'></div>");
						}
						else
						{
							stringBuilder.Append("<div class='wupin'><div class='img-list'><img class='img' src='./images/timg.jpg'></div>");
						}
						stringBuilder.Append(string.Concat(new object[]
						{
							"<div class='info_list'><ul><li><span class='content-span goods-name'>",
							dataRow["Name"],
							"</span><span class='content-span apply-num'>x",
							dataRow["num"],
							"</span></li><li><span class='content-span goods-no'>",
							dataRow["SerialNo"],
							"</span></li></ul></div></div>"
						}));
					}
					stringBuilder.Append("</dd></dl>|");
					WPSL.Model.wpsl_delivery modelbyDeliveryNo = new WPSL.BLL.wpsl_delivery().GetModelbyDeliveryNo(text);
					stringBuilder.Append("<p  class='col-xs-6'><b>出库明细单>></b></p><dl><dd class='col-xs-12'><span class='font-color'>出库物品：</span>");
					if (modelbyDeliveryNo != null)
					{
						DataTable dataTable3 = this.bll_delivery_detail.GetListbyDeliveryNo(modelbyDeliveryNo.DeliveryNo).Tables[0];
						if (dataTable3.Rows.Count > 0)
						{
							foreach (object obj2 in dataTable3.Rows)
							{
								DataRow dataRow2 = (DataRow)obj2;
								DataTable dataTable2 = this.bll_good_images.GetList(1, "SerialNo='" + dataRow2["SerialNo"] + "'", "SerialNo").Tables[0];
								if (dataTable2 != null && dataTable2.Rows.Count > 0 && dataTable2.Rows[0]["Image"].ToString() != "")
								{
									stringBuilder.Append("<div class='wupin'><div class='img-list'><img class='img' src='" + dataTable2.Rows[0]["Image"] + "'></div>");
								}
								else
								{
									stringBuilder.Append("<div class='wupin'><div class='img-list'><img class='img' src='./images/timg.jpg'></div>");
								}
								stringBuilder.Append(string.Concat(new object[]
								{
									"<div class='info_list'><ul><li><span class='content-span goods-name'>",
									dataRow2["Name"],
									"</span><span class='content-span apply-num'>x",
									dataRow2["num"],
									"</span></li><li><span class='content-span goods-no'>",
									dataRow2["SerialNo"],
									"</span></li></ul></div></div>"
								}));
							}
							stringBuilder.Append("</dd></dl>");
						}
					}
				}
				context.Response.Write(stringBuilder);
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00006D3C File Offset: 0x00004F3C
		private void checkRecevie(HttpContext context)
		{
			this.model_apply_record = new WPSL.Model.wpsl_apply_records();
			string applyNo = context.Request.Form["ApplyNo"];
			this.model_apply = this.bll_apply.GetModel(applyNo);
			string s = "";
			if (this.model_apply != null)
			{
				if (this.model_apply.StatusCode != 5.ToString())
				{
					if (this.model_apply.Applier == new Guid(this._ac.UserId))
					{
						this.model_apply_record.Id = Guid.NewGuid();
						this.model_apply_record.ApplyNo = applyNo;
						this.model_apply_record.ColumnId = this._ac.modelAreaUser.ColumnID;
						this.model_apply_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						this.model_apply_record.StatusCode = 9.ToString();
						this.model_apply_record.Modifier = new Guid(this._ac.UserId);
						this.model_apply_record.ModifTime = new DateTime?(DateTime.Now);
						if (this.bll_apply_record.Add(this.model_apply_record))
						{
							this.model_apply.StatusCode = 5.ToString();
							if (this.bll_apply.UpdateApply(this.model_apply))
							{
								s = "success";
							}
						}
						else
						{
							s = "fail";
						}
					}
					else
					{
						s = "byother";
					}
				}
				else
				{
					s = "reclaim";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00006F00 File Offset: 0x00005100
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000024 RID: 36
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000025 RID: 37
		private WPSL.Model.wpsl_purchase_detail model_purchase_detail = new WPSL.Model.wpsl_purchase_detail();

		// Token: 0x04000026 RID: 38
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x04000027 RID: 39
		private WPSL.Model.wpsl_good_images model_goods_images = new WPSL.Model.wpsl_good_images();

		// Token: 0x04000028 RID: 40
		private WPSL.BLL.wpsl_good_images bll_good_images = new WPSL.BLL.wpsl_good_images();

		// Token: 0x04000029 RID: 41
		private WPSL.Model.wpsl_purchase model_purchase = new WPSL.Model.wpsl_purchase();

		// Token: 0x0400002A RID: 42
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x0400002B RID: 43
		private WPSL.Model.wpsl_flow_detail model_flow_detail = new WPSL.Model.wpsl_flow_detail();

		// Token: 0x0400002C RID: 44
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x0400002D RID: 45
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x0400002E RID: 46
		private WPSL.Model.wpsl_flow_checker model_flowcheck = new WPSL.Model.wpsl_flow_checker();

		// Token: 0x0400002F RID: 47
		private WPSL.BLL.wpsl_flow_checker bll_flowcheck = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000030 RID: 48
		private WPSL.Model.wpsl_apply_goods model_applygoods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x04000031 RID: 49
		private WPSL.BLL.wpsl_apply_goods bll_applygoods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x04000032 RID: 50
		private WPSL.Model.wpsl_delivery_detail model_delivery_detail = new WPSL.Model.wpsl_delivery_detail();

		// Token: 0x04000033 RID: 51
		private WPSL.BLL.wpsl_delivery_detail bll_delivery_detail = new WPSL.BLL.wpsl_delivery_detail();

		// Token: 0x04000034 RID: 52
		private WPSL.Model.wpsl_apply_records model_apply_record = new WPSL.Model.wpsl_apply_records();

		// Token: 0x04000035 RID: 53
		private WPSL.BLL.wpsl_apply_records bll_apply_record = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x04000036 RID: 54
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000037 RID: 55
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();
	}
}
