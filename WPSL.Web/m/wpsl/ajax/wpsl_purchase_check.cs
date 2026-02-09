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
	// Token: 0x02000006 RID: 6
	public class wpsl_purchase_check : IHttpHandler
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00007004 File Offset: 0x00005204
		public void ProcessRequest(HttpContext context)
		{
			this._type = context.Request.Form["type"];
			string type = this._type;
			switch (type)
			{
			case "purchase_info":
				this.getapplyinfo(context);
				break;
			case "purchase_check":
				this.purchaseCheck(context);
				break;
			case "purchase_checkrect":
				this.purchaseCheckrect(context);
				break;
			case "purchase_flowview":
				this.getflowview(context);
				break;
			case "procurement_flowview":
				this.getflowview1(context);
				break;
			case "purchase_list":
				this.getPurchaseListInfo(context);
				break;
			case "Retract":
				this.Retract(context);
				break;
			case "userinfo":
				this.setUserinfo(context);
				break;
			case "addpurchase":
				this.addpurchase(context);
				break;
			case "procurement_check":
				this.procurementCheck(context);
				break;
			case "procurement_checkrect":
				this.procurementCheckrect(context);
				break;
			case "purchas_check_list":
				this.getPurchaseCheckList(context);
				break;
			case "procurement_list":
				this.getprocurementListInfo(context);
				break;
			case "procurement_check_list":
				this.getprocurementcheckList(context);
				break;
			case "del":
				this.Delpurchase(context);
				break;
			case "purchase_abandon":
				this.purchaseAbandon(context);
				break;
			case "procurement_abandon":
				this.procurementAbandon(context);
				break;
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00007244 File Offset: 0x00005444
		private void procurementAbandon(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["PurchaseNo"];
			string reason = context.Request.Form["remark"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_purchase.FlowId;
					this.model_record.FlowCode = this.model_purchase.FlowCode;
					this.model_record.Checker = new Guid(this._ac.UserId);
					this.model_record.CheckResult = new int?(0);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_purchase.PurchaseNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_purchase.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
							this.model_purchase_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_purchase_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_purchase_recods.FlowCode = this.model_purchase.FlowCode;
							this.model_purchase_recods.FlowId = this.model_purchase.FlowId;
							this.model_purchase_recods.Modifier = new Guid(this._ac.UserId);
							this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_purchase_recods.StatusCode = Convert.ToString(5);
							this.model_purchase_recods.CheckId = this.model_record.Id;
							this.bll_purchase_records.Add(this.model_purchase_recods);
							this.model_purchase.StatusCode = Convert.ToString(0);
							this.bll_purchase.UpdatePurchase(this.model_purchase);
							s = "废弃成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_purchase.Purchaser);
							if (model2 != null)
							{
								string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申购审核结果";
								qyArticlesNews.description = "您的申购物品被废弃！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_purchase_list.html?MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_purchase.Purchaser);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "废弃失败！";
						}
					}
					else
					{
						s = "废弃失败，流程未启用！";
					}
				}
				else
				{
					s = "废弃失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00007664 File Offset: 0x00005864
		private void purchaseAbandon(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["PurchaseNo"];
			string reason = context.Request.Form["remark"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_purchase.FlowId;
					this.model_record.FlowCode = this.model_purchase.FlowCode;
					this.model_record.Checker = new Guid(this._ac.UserId);
					this.model_record.CheckResult = new int?(0);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_purchase.PurchaseNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_purchase.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
							this.model_purchase_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_purchase_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_purchase_recods.FlowCode = this.model_purchase.FlowCode;
							this.model_purchase_recods.FlowId = this.model_purchase.FlowId;
							this.model_purchase_recods.Modifier = new Guid(this._ac.UserId);
							this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_purchase_recods.StatusCode = Convert.ToString(5);
							this.model_purchase_recods.CheckId = this.model_record.Id;
							this.bll_purchase_records.Add(this.model_purchase_recods);
							this.model_purchase.StatusCode = Convert.ToString(0);
							this.bll_purchase.UpdatePurchase(this.model_purchase);
							s = "废弃成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_purchase.Creator);
							if (model2 != null)
							{
								string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申购审核结果";
								qyArticlesNews.description = "您的申购物品被废弃！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_purchase_list.html?MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_purchase.Creator);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "废弃失败！";
						}
					}
					else
					{
						s = "废弃失败，流程未启用！";
					}
				}
				else
				{
					s = "废弃失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00007A84 File Offset: 0x00005C84
		private void Delpurchase(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string s = "";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					if (this.model_purchase.StatusCode == 2.ToString() || this.model_purchase.StatusCode == 0.ToString() || this.model_purchase.StatusCode == 5.ToString())
					{
						this.bll_purchase.Delete(this.model_purchase.PurchaseNo);
						s = "删除成功！";
					}
					else
					{
						s = "删除失败，该状态下不可删除！";
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00007B74 File Offset: 0x00005D74
		private void procurementCheckrect(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string text2 = context.Request.Form["remark"];
			bool flag = false;
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string s = "审核失败！";
			if (!string.IsNullOrEmpty(text))
			{
				WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(text);
				if (model != null)
				{
					WPSL.Model.wpsl_check_records wpsl_check_records = new WPSL.Model.wpsl_check_records();
					wpsl_check_records.ColumnId = this._ac.modelAreaUser.ColumnID;
					wpsl_check_records.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					wpsl_check_records.FlowId = model.FlowId;
					wpsl_check_records.FlowCode = model.FlowCode;
					wpsl_check_records.Checker = new Guid(this._ac.UserId);
					wpsl_check_records.CheckResult = new int?(0);
					wpsl_check_records.CheckTime = new DateTime?(DateTime.Now);
					wpsl_check_records.MapNo = model.PurchaseNo;
					wpsl_check_records.Reason = text2.Trim();
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, wpsl_check_records.FlowCode);
					WPSL.Model.wpsl_purchase_records wpsl_purchase_records = new WPSL.Model.wpsl_purchase_records();
					wpsl_purchase_records.ColumnId = wpsl_check_records.ColumnId;
					wpsl_purchase_records.ColumnPath = wpsl_check_records.ColumnPath;
					wpsl_purchase_records.PurchaseNo = model.PurchaseNo;
					wpsl_purchase_records.Modifier = wpsl_check_records.Checker;
					wpsl_purchase_records.ModifTime = wpsl_check_records.CheckTime;
					wpsl_purchase_records.FlowCode = wpsl_check_records.FlowCode;
					wpsl_purchase_records.FlowId = wpsl_check_records.FlowId;
					model.StatusCode = 8.ToString();
					this.bll_purchase.UpdatePurchase(model);
					this.bll_record.Add(wpsl_check_records);
					wpsl_purchase_records.StatusCode = 12.ToString();
					wpsl_purchase_records.CheckId = wpsl_check_records.Id;
					this.bll_purchase_records.Add(wpsl_purchase_records);
					flag = true;
				}
				if (flag)
				{
					s = "驳回成功！";
					YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(model.Purchaser);
					if (model2 != null)
					{
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_procurement_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "物品采购审核结果";
						qyArticlesNews.description = "您的采购审核被驳回！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_procurement_list.html?MenuId=" + str;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						string userName = new YunEdu.BLL.aspnet_Users().GetUserName(model.Purchaser);
						qyNewsMessage.touser = userName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00007ED8 File Offset: 0x000060D8
		private void procurementCheck(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string text2 = context.Request.Form["remark"];
			bool flag = false;
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string s = "审核失败！";
			if (!string.IsNullOrEmpty(text))
			{
				WPSL.Model.wpsl_purchase model = this.bll_purchase.GetModel(text);
				if (model != null)
				{
					WPSL.Model.wpsl_check_records wpsl_check_records = new WPSL.Model.wpsl_check_records();
					wpsl_check_records.ColumnId = this._ac.modelAreaUser.ColumnID;
					wpsl_check_records.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					wpsl_check_records.FlowId = model.FlowId;
					wpsl_check_records.FlowCode = model.FlowCode;
					wpsl_check_records.Checker = new Guid(this._ac.UserId);
					wpsl_check_records.CheckResult = new int?(1);
					wpsl_check_records.CheckTime = new DateTime?(DateTime.Now);
					wpsl_check_records.MapNo = model.PurchaseNo;
					wpsl_check_records.Reason = text2.Trim();
					WPSL.Model.wpsl_flow_detail modelByflowIdCode = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, wpsl_check_records.FlowCode);
					WPSL.Model.wpsl_purchase_records wpsl_purchase_records = new WPSL.Model.wpsl_purchase_records();
					wpsl_purchase_records.ColumnId = wpsl_check_records.ColumnId;
					wpsl_purchase_records.ColumnPath = wpsl_check_records.ColumnPath;
					wpsl_purchase_records.PurchaseNo = model.PurchaseNo;
					wpsl_purchase_records.Modifier = wpsl_check_records.Checker;
					wpsl_purchase_records.ModifTime = wpsl_check_records.CheckTime;
					wpsl_purchase_records.FlowCode = wpsl_check_records.FlowCode;
					wpsl_purchase_records.FlowId = wpsl_check_records.FlowId;
					wpsl_purchase_records.StatusCode = 9.ToString();
					if (modelByflowIdCode.FlowCode != "202")
					{
						if (model.TotalPrice != null)
						{
							if (modelByflowIdCode.PriceLine == null)
							{
								s = "审核失败，未设置审批金额上限！";
							}
							else if (model.TotalPrice.Value > modelByflowIdCode.PriceLine.Value)
							{
								WPSL.Model.wpsl_flow_detail modelByflowIdCode2 = this.bll_flow_detail.GetModelByflowIdCode(wpsl_check_records.FlowId, (int.Parse(wpsl_check_records.FlowCode) + 1).ToString());
								if (modelByflowIdCode2 != null)
								{
									WPSL.Model.wpsl_flows model2 = new WPSL.BLL.wpsl_flows().GetModel(modelByflowIdCode2.FlowId);
									if (model2 != null && model2.IsEnable)
									{
										model.FlowId = modelByflowIdCode2.FlowId;
										model.FlowCode = modelByflowIdCode2.FlowCode;
										this.bll_purchase.UpdatePurchase(model);
										this.bll_record.Add(wpsl_check_records);
										wpsl_purchase_records.CheckId = wpsl_check_records.Id;
										this.bll_purchase_records.Add(wpsl_purchase_records);
										flag = true;
										DataTable dataTable = this.bll_flowcheck.GetdataList(model.FlowId, int.Parse(model.FlowCode).ToString()).Tables[0];
										if (dataTable != null && dataTable.Rows.Count > 0)
										{
											string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_procurement_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
											string text3 = string.Empty;
											int num = 0;
											foreach (object obj in dataTable.Rows)
											{
												DataRow dataRow = (DataRow)obj;
												num++;
												text3 = text3 + dataRow["UserName"].ToString() + "|";
												if (num % 100 == 0 || num == dataTable.Rows.Count)
												{
													QyNewsMessage qyNewsMessage = new QyNewsMessage();
													QyArticlesNews qyArticlesNews = new QyArticlesNews();
													text3 = text3.Substring(0, text3.Length - 1);
													qyArticlesNews.title = "物品采购审核";
													qyArticlesNews.description = "您有一个物品采购待审核！";
													qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
													qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_procurement_check_list.html?MenuId=" + str;
													qyNewsMessage.news.articles.Add(qyArticlesNews);
													qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
													qyNewsMessage.touser = text3;
													qyNewsMessage.toparty = null;
													qyNewsMessage.totag = null;
													QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
													text3 = "";
												}
											}
										}
									}
									else
									{
										s = "审核失败，没有可用的审核流程！";
									}
								}
								else
								{
									s = "审核失败，超出审核金额上限，但无法提交至上级审核！";
								}
							}
							else
							{
								this.bll_record.Add(wpsl_check_records);
								wpsl_purchase_records.CheckId = wpsl_check_records.Id;
								this.bll_purchase_records.Add(wpsl_purchase_records);
								model.StatusCode = 6.ToString();
								this.bll_purchase.UpdatePurchase(model);
								flag = true;
							}
						}
						else
						{
							this.bll_record.Add(wpsl_check_records);
							wpsl_purchase_records.CheckId = wpsl_check_records.Id;
							this.bll_purchase_records.Add(wpsl_purchase_records);
							model.StatusCode = 6.ToString();
							this.bll_purchase.UpdatePurchase(model);
							flag = true;
						}
					}
					else
					{
						this.bll_record.Add(wpsl_check_records);
						wpsl_purchase_records.CheckId = wpsl_check_records.Id;
						this.bll_purchase_records.Add(wpsl_purchase_records);
						model.StatusCode = 6.ToString();
						this.bll_purchase.UpdatePurchase(model);
						flag = true;
					}
				}
				if (flag)
				{
					s = "审核成功！";
					YunEdu.Model.aspnet_Users model3 = new YunEdu.BLL.aspnet_Users().GetModel(model.Creator);
					if (model3 != null)
					{
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_procurement_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "物品采购审核结果";
						qyArticlesNews.description = "您的采购已经审核通过！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_procurement_list.html?MenuId=" + str;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						string userName = new YunEdu.BLL.aspnet_Users().GetUserName(model.Creator);
						qyNewsMessage.touser = userName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00008688 File Offset: 0x00006888
		private void addpurchase(HttpContext context)
		{
			string text = context.Request.Form["txtTitle"];
			string text2 = context.Request.Form["txtReason"];
			string value = context.Request.Form["hidGoods"];
			string text3 = context.Request.Form["PurchaseNo"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string empty = string.Empty;
			string empty2 = string.Empty;
			bool flag = false;
			string s = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
			decimal num = 0m;
			bool flag2 = true;
			try
			{
				if (text3 != "null")
				{
					this.model_purchase = this.bll_purchase.GetModel(text3);
					if (this.model_purchase != null)
					{
						this.model_purchase.Creator = new Guid(this._ac.UserId);
						this.model_purchase.CreateTime = new DateTime?(DateTime.Now);
						this.model_purchase.Reason = text2.Trim();
						this.model_purchase.Title = text.Trim();
						foreach (KeyValuePair<string, string> keyValuePair in dictionary)
						{
							WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail = new WPSL.Model.wpsl_purchase_detail();
							wpsl_purchase_detail.ColumnId = this.model_purchase.ColumnId;
							wpsl_purchase_detail.ColumnPath = this.model_purchase.ColumnPath;
							wpsl_purchase_detail.SerialNo = keyValuePair.Key;
							wpsl_purchase_detail.Num = new int?(int.Parse(keyValuePair.Value.Split(new char[]
							{
								'|'
							})[0]));
							wpsl_purchase_detail.EstimatePrice = new decimal?(decimal.Parse(keyValuePair.Value.Split(new char[]
							{
								'|'
							})[1]));
							wpsl_purchase_detail.EstimateTotalPrice = new decimal?(decimal.Parse(keyValuePair.Value.Split(new char[]
							{
								'|'
							})[0]) * decimal.Parse(keyValuePair.Value.Split(new char[]
							{
								'|'
							})[1]));
							if (wpsl_purchase_detail.EstimatePrice > new decimal(999999.99) || wpsl_purchase_detail.EstimateTotalPrice > new decimal(99999999.99))
							{
								flag2 = false;
								s = "提交失败，" + keyValuePair.Key + "：申购金额过大！";
								break;
							}
							num += wpsl_purchase_detail.EstimateTotalPrice.Value;
							this.model_purchase.GoodsList.Add(wpsl_purchase_detail);
						}
					}
					if (flag2)
					{
						if (num > new decimal(99999999.99))
						{
							s = "保存失败，申购总额过大！";
						}
						else
						{
							this.model_purchase.EstimateTotalPrice = new decimal?(num);
							if (this.model_purchase.StatusCode == 2.ToString() || this.model_purchase.StatusCode == 5.ToString())
							{
								WPSL.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 2.ToString(), num);
								if (flow != null)
								{
									this.model_purchase.FlowId = flow.FlowId;
									this.model_purchase.FlowCode = flow.FlowCode;
									this.model_purchase.StatusCode = 1.ToString();
									flag = this.bll_purchase.Update(this.model_purchase);
									this.model_purchase_recods.ColumnId = this.model_purchase.ColumnId.Value;
									this.model_purchase_recods.ColumnPath = this.model_purchase.ColumnPath;
									this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
									this.model_purchase_recods.Modifier = this.model_purchase.Creator;
									this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
									this.model_purchase_recods.FlowCode = "";
									this.model_purchase_recods.FlowId = Guid.Empty;
									this.model_purchase_recods.StatusCode = 1.ToString();
									this.bll_purchase_records.Add(this.model_purchase_recods);
								}
								else
								{
									s = "提交失败，未设置申购审核流程或申购额度超出审核额度！";
								}
							}
							else
							{
								flag = this.bll_purchase.Update(this.model_purchase);
							}
						}
					}
				}
				else
				{
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						WPSL.Model.wpsl_purchase_detail wpsl_purchase_detail = new WPSL.Model.wpsl_purchase_detail();
						wpsl_purchase_detail.ColumnId = this.model_purchase.ColumnId;
						wpsl_purchase_detail.ColumnPath = this.model_purchase.ColumnPath;
						wpsl_purchase_detail.SerialNo = keyValuePair.Key;
						wpsl_purchase_detail.Num = new int?(int.Parse(keyValuePair.Value.Split(new char[]
						{
							'|'
						})[0]));
						wpsl_purchase_detail.EstimatePrice = new decimal?(decimal.Parse(keyValuePair.Value.Split(new char[]
						{
							'|'
						})[1]));
						wpsl_purchase_detail.EstimateTotalPrice = new decimal?(decimal.Parse(keyValuePair.Value.Split(new char[]
						{
							'|'
						})[0]) * decimal.Parse(keyValuePair.Value.Split(new char[]
						{
							'|'
						})[1]));
						if (wpsl_purchase_detail.EstimatePrice > new decimal(999999.99) || wpsl_purchase_detail.EstimateTotalPrice > new decimal(99999999.99))
						{
							flag2 = false;
							s = "提交失败，" + keyValuePair.Key + "：申购金额过大！";
							break;
						}
						num += wpsl_purchase_detail.EstimateTotalPrice.Value;
						this.model_purchase.GoodsList.Add(wpsl_purchase_detail);
					}
					if (flag2)
					{
						if (num > new decimal(99999999.99))
						{
							s = "保存失败，申购总额过大！";
						}
						else
						{
							WPSL.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 2.ToString(), num);
							if (flow != null)
							{
								this.model_purchase.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
								this.model_purchase.ColumnPath = this._ac.modelAreaUser.ColumnPath;
								this.model_purchase.CreateTime = new DateTime?(DateTime.Now);
								this.model_purchase.Creator = new Guid(this._ac.UserId);
								this.model_purchase.FlowId = flow.FlowId;
								this.model_purchase.FlowCode = flow.FlowCode;
								this.model_purchase.IsPrint = false;
								this.model_purchase.Reason = text2;
								this.model_purchase.Title = text;
								this.model_purchase.StatusCode = 1.ToString();
								this.model_purchase.IsPrint = false;
								flag = this.bll_purchase.Add(this.model_purchase);
								this.model_purchase_recods.ColumnId = this.model_purchase.ColumnId.Value;
								this.model_purchase_recods.ColumnPath = this.model_purchase.ColumnPath;
								this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
								this.model_purchase_recods.Modifier = this.model_purchase.Creator;
								this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
								this.model_purchase_recods.FlowCode = "";
								this.model_purchase_recods.FlowId = Guid.Empty;
								this.model_purchase_recods.StatusCode = 1.ToString();
								this.bll_purchase_records.Add(this.model_purchase_recods);
							}
							else
							{
								s = "提交失败，未设置申购审核流程或申购额度超出审核额度！";
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			if (flag)
			{
				s = "提交成功！";
				DataTable dataTable = this.bll_flowcheck.GetdataList(this.model_purchase.FlowId, this.model_purchase.FlowCode).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					string text4 = string.Empty;
					int num2 = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num2++;
						text4 = text4 + dataRow["UserName"].ToString() + "|";
						if (num2 % 100 == 0 || num2 == dataTable.Rows.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text4 = text4.Substring(0, text4.Length - 1);
							qyArticlesNews.title = "物品申购审核";
							qyArticlesNews.description = "您有一个物品申购待审核！";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_purchase_check_list.html?MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
							qyNewsMessage.touser = text4;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							text4 = "";
						}
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000929C File Offset: 0x0000749C
		private void setUserinfo(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			this.model_mbp = this.bll_mbp.GetModel(new Guid(this._ac.UserId));
			if (this.model_mbp != null)
			{
				dictionary.Add("username", this.model_mbp.CName);
				dictionary.Add("Title", this.model_mbp.CName + DateTime.Now.ToString("yyyy年MM月dd日的申购单"));
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00009340 File Offset: 0x00007540
		private void Retract(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string s = "";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					this.model_purchase_recods = new WPSL.Model.wpsl_purchase_records();
					this.model_purchase_recods.PurchaseNo = text;
					this.model_purchase_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_purchase_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_purchase_recods.Id = Guid.NewGuid();
					this.model_purchase_recods.Modifier = new Guid(this._ac.UserId);
					this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
					this.model_purchase_recods.StatusCode = 8.ToString();
					if (this.model_purchase.StatusCode == 1.ToString() || this.model_purchase.StatusCode == 2.ToString())
					{
						this.model_purchase.StatusCode = 5.ToString();
						this.bll_purchase.UpdatePurchase(this.model_purchase);
						this.bll_purchase_records.Add(this.model_purchase_recods);
						s = "撤回成功！";
					}
					else
					{
						s = "撤回失败，该状态下不可撤回！";
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000094DC File Offset: 0x000076DC
		private void getPurchaseListInfo(HttpContext context)
		{
			int columnID = this._ac.modelAreaUser.ColumnID;
			string userId = this._ac.UserId;
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			string s = string.Empty;
			s = this.GetPurchaseList(userId, page, columnID);
			context.Response.Write(s);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00009544 File Offset: 0x00007744
		private string GetPurchaseList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_purchase_check.applylist applylist = new wpsl_purchase_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" ColumnID =",
					_columnId,
					" and Creator='",
					_userId,
					"'"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_purchase", 5, _page, "*", stringBuilder.ToString(), "CreateTime DESC", null).Tables[0];
			List<wpsl_purchase_check.purchaselistinfo> list = new List<wpsl_purchase_check.purchaselistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					wpsl_purchase_check.purchaselistinfo purchaselistinfo = new wpsl_purchase_check.purchaselistinfo();
					purchaselistinfo.Title = dataRow["Title"].ToString();
					purchaselistinfo.purchaseno = dataRow["PurchaseNo"].ToString();
					purchaselistinfo.purchasedate = dataRow["CreateTime"].ToString();
					purchaselistinfo.StatusCode = dataRow["StatusCode"].ToString();
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1) && dataRow["StatusCode"].ToString() != Convert.ToString(7))
					{
						purchaselistinfo.checkitem = "";
						if (dataRow["StatusCode"].ToString() == 0.ToString() || dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 3.ToString() || dataRow["StatusCode"].ToString() == 2.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["PurchaseNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								purchaselistinfo.checkuser = cname;
							}
						}
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							purchaselistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					list.Add(purchaselistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._purchaselist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_purchase", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000099A4 File Offset: 0x00007BA4
		private void getPurchaseCheckList(HttpContext context)
		{
			int columnID = this._ac.modelAreaUser.ColumnID;
			string userId = this._ac.UserId;
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			string s = string.Empty;
			s = this.GetPurchaseCheckList(userId, page, columnID);
			context.Response.Write(s);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00009A0C File Offset: 0x00007C0C
		private string GetPurchaseCheckList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_purchase_check.applylist applylist = new wpsl_purchase_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" a.ColumnId=",
					_columnId,
					" and a.StatusCode<>",
					5.ToString(),
					"and (EXISTS(SELECT * FROM wpsl_flow_checker b WHERE b.FlowId=a.FlowId AND b.FlowCode=a.FlowCode AND b.CheckUserId='",
					_userId,
					"') OR EXISTS (SELECT * FROM dbo.wpsl_check_records c WHERE c.MapNo=a.PurchaseNo AND c.ColumnId=a.ColumnId AND c.Checker='",
					_userId,
					"'))"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail d on a.FlowId=d.FlowId AND a.FlowCode=d.FlowCode LEFT JOIN dbo.aspnet_Membership e ON a.Creator=e.UserId AND a.ColumnId=e.ColumnID", 5, _page, "a.*,d.FlowName,e.CName CreatorName", stringBuilder.ToString(), "a.CreateTime DESC", null).Tables[0];
			List<wpsl_purchase_check.purchaselistinfo> list = new List<wpsl_purchase_check.purchaselistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string flg;
					if (this.bll_flowcheck.ExistsbyFlowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString(), new Guid(this._ac.UserId)))
					{
						flg = "true";
					}
					else
					{
						flg = "false";
					}
					wpsl_purchase_check.purchaselistinfo purchaselistinfo = new wpsl_purchase_check.purchaselistinfo();
					purchaselistinfo.Title = dataRow["Title"].ToString();
					purchaselistinfo.purchaseno = dataRow["PurchaseNo"].ToString();
					purchaselistinfo.purchasedate = dataRow["CreateTime"].ToString();
					purchaselistinfo.StatusCode = dataRow["StatusCode"].ToString();
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1) && dataRow["StatusCode"].ToString() != Convert.ToString(7))
					{
						if (dataRow["StatusCode"].ToString() == 0.ToString() || dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 3.ToString() || dataRow["StatusCode"].ToString() == 2.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["PurchaseNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								purchaselistinfo.checkuser = cname;
							}
						}
						purchaselistinfo.checkitem = "";
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							purchaselistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					purchaselistinfo.flg = flg;
					list.Add(purchaselistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._purchaselist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail d on a.FlowId=d.FlowId AND a.FlowCode=d.FlowCode LEFT JOIN dbo.aspnet_Membership e ON a.Creator=e.UserId AND a.ColumnId=e.ColumnID", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00009F00 File Offset: 0x00008100
		private void getprocurementListInfo(HttpContext context)
		{
			int columnID = this._ac.modelAreaUser.ColumnID;
			string userId = this._ac.UserId;
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			string s = string.Empty;
			s = this.GetprocurementList(userId, page, columnID);
			context.Response.Write(s);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00009F68 File Offset: 0x00008168
		private string GetprocurementList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_purchase_check.applylist applylist = new wpsl_purchase_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					"ColumnId=",
					_columnId,
					" and((StatusCode='",
					3.ToString(),
					"'AND (Purchaser IS NULL OR Purchaser='00000000-0000-0000-0000-000000000000'))OR Purchaser='",
					_userId,
					"')"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_purchase", 5, _page, "*", stringBuilder.ToString(), "CreateTime DESC", null).Tables[0];
			List<wpsl_purchase_check.purchaselistinfo> list = new List<wpsl_purchase_check.purchaselistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					wpsl_purchase_check.purchaselistinfo purchaselistinfo = new wpsl_purchase_check.purchaselistinfo();
					purchaselistinfo.Title = dataRow["Title"].ToString();
					purchaselistinfo.purchaseno = dataRow["PurchaseNo"].ToString();
					purchaselistinfo.purchasedate = dataRow["CreateTime"].ToString();
					purchaselistinfo.StatusCode = dataRow["StatusCode"].ToString();
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1) && dataRow["StatusCode"].ToString() != Convert.ToString(7))
					{
						if (dataRow["StatusCode"].ToString() == 0.ToString() || dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 8.ToString() || dataRow["StatusCode"].ToString() == 6.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["PurchaseNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								purchaselistinfo.checkuser = cname;
							}
						}
						purchaselistinfo.checkitem = "";
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							purchaselistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					list.Add(purchaselistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._purchaselist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_purchase", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000A3E0 File Offset: 0x000085E0
		private void getprocurementcheckList(HttpContext context)
		{
			int columnID = this._ac.modelAreaUser.ColumnID;
			string userId = context.Request.Form["userId"];
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			string s = string.Empty;
			s = this.GetprocurementCheckList(userId, page, columnID);
			context.Response.Write(s);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000A450 File Offset: 0x00008650
		private string GetprocurementCheckList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_purchase_check.applylist applylist = new wpsl_purchase_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" a.ColumnId=",
					_columnId,
					" AND f.TypeCode = ",
					3.ToString(),
					"  and a.StatusCode<>",
					5.ToString(),
					" and (EXISTS(SELECT * FROM wpsl_flow_checker b WHERE b.FlowId=a.FlowId AND b.FlowCode=a.FlowCode AND b.CheckUserId='",
					_userId,
					"') OR EXISTS (SELECT * FROM dbo.wpsl_check_records c WHERE c.MapNo=a.PurchaseNo AND c.ColumnId=a.ColumnId AND c.Checker='",
					_userId,
					"'))"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail d on a.FlowId=d.FlowId AND a.FlowCode=d.FlowCode LEFT JOIN dbo.aspnet_Membership e ON a.Creator=e.UserId AND a.ColumnId=e.ColumnID LEFT JOIN wpsl_flows f ON a.FlowId=f.Id", 5, _page, "a.*,d.FlowName,e.CName CreatorName", stringBuilder.ToString(), "a.CreateTime DESC", null).Tables[0];
			List<wpsl_purchase_check.purchaselistinfo> list = new List<wpsl_purchase_check.purchaselistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string flg;
					if (this.bll_flowcheck.ExistsbyFlowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString(), new Guid(this._ac.UserId)))
					{
						flg = "true";
					}
					else
					{
						flg = "false";
					}
					wpsl_purchase_check.purchaselistinfo purchaselistinfo = new wpsl_purchase_check.purchaselistinfo();
					purchaselistinfo.Title = dataRow["Title"].ToString();
					purchaselistinfo.purchaseno = dataRow["PurchaseNo"].ToString();
					purchaselistinfo.purchasedate = dataRow["CreateTime"].ToString();
					purchaselistinfo.StatusCode = dataRow["StatusCode"].ToString();
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1) && dataRow["StatusCode"].ToString() != Convert.ToString(7))
					{
						if (dataRow["StatusCode"].ToString() == 0.ToString() || dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 8.ToString() || dataRow["StatusCode"].ToString() == 6.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["PurchaseNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								purchaselistinfo.checkuser = cname;
							}
						}
						purchaselistinfo.checkitem = "";
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							purchaselistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					purchaselistinfo.flg = flg;
					list.Add(purchaselistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._purchaselist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_purchase a LEFT JOIN dbo.wpsl_flow_detail d on a.FlowId=d.FlowId AND a.FlowCode=d.FlowCode LEFT JOIN dbo.aspnet_Membership e ON a.Creator=e.UserId AND a.ColumnId=e.ColumnID LEFT JOIN wpsl_flows f ON a.FlowId=f.Id", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000A960 File Offset: 0x00008B60
		private void getflowview(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_purchase_records.GetRecordinfo(text).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("<h5>审批流程</h5>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						stringBuilder.Append("<div class='col-xs-12' style='padding-left:0;'>");
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["Modifier"].ToString()));
						if (model != null)
						{
							if (dataRow["StatusCode"].ToString() == Convert.ToString(3) || dataRow["StatusCode"].ToString() == Convert.ToString(4) || dataRow["StatusCode"].ToString() == Convert.ToString(5))
							{
								if (dataRow["StatusCode"].ToString() == Convert.ToString(3))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								}
								else
								{
									stringBuilder.Append("<li><span class='npic'>&nbsp！</span>");
								}
								stringBuilder.Append("<span>" + model.CName + "·");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(3))
								{
									stringBuilder.Append("已同意</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(4))
								{
									stringBuilder.Append("已驳回</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(5))
								{
									stringBuilder.Append("已废弃</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.model_record = this.bll_record.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.model_record != null)
									{
										stringBuilder.AppendLine("<li style='padding-left: 20px;'><span>" + this.model_record.Reason + "</span></li>");
									}
								}
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(9) || dataRow["StatusCode"].ToString() == Convert.ToString(12) || dataRow["StatusCode"].ToString() == Convert.ToString(5))
							{
								if (dataRow["StatusCode"].ToString() == Convert.ToString(9))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								}
								else
								{
									stringBuilder.Append("<li><span class='npic'>&nbsp！</span>");
								}
								stringBuilder.Append("<span>" + model.CName + "·");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(9))
								{
									stringBuilder.Append("采购已同意</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(12))
								{
									stringBuilder.Append("采购已驳回</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(5))
								{
									stringBuilder.Append("采购已废弃</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.model_record = this.bll_record.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.model_record != null)
									{
										stringBuilder.AppendLine("<li style='padding-left: 20px;'><span>" + this.model_record.Reason + "</span></li>");
									}
								}
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(1))
							{
								stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								stringBuilder.Append("<span>" + model.CName + "·");
								if (num > 1)
								{
									stringBuilder.Append("提交</span>");
								}
								else
								{
									stringBuilder.Append("开始</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(11))
							{
								stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								stringBuilder.Append("<span>" + model.CName + "·");
								stringBuilder.Append("采购提交</span>");
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(7) || dataRow["StatusCode"].ToString() == Convert.ToString(8))
							{
								if (dataRow["StatusCode"].ToString() == Convert.ToString(7))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
									stringBuilder.Append("<span>" + model.CName + "·");
									stringBuilder.Append("入库结束</span>");
									stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
									stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(8))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
									stringBuilder.Append("<span>" + model.CName + "·");
									stringBuilder.Append("已撤回</span>");
									stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
									stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
								}
							}
						}
						stringBuilder.Append("</div>");
						stringBuilder.Append("<div class='line'>&nbsp</div>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000B1C4 File Offset: 0x000093C4
		private void getflowview1(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_purchase_records.GetRecordinfo(text).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("<h5>审批流程</h5>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["Modifier"].ToString()));
						if (model != null)
						{
							if (dataRow["StatusCode"].ToString() == Convert.ToString(9) || dataRow["StatusCode"].ToString() == Convert.ToString(12) || dataRow["StatusCode"].ToString() == Convert.ToString(5))
							{
								stringBuilder.Append("<div class='col-xs-12' style='padding-left:0;'>");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(9))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								}
								else
								{
									stringBuilder.Append("<li><span class='npic'>&nbsp！</span>");
								}
								stringBuilder.Append("<span>" + model.CName + "·");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(9))
								{
									stringBuilder.Append("已同意</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(12))
								{
									stringBuilder.Append("已驳回</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(5))
								{
									stringBuilder.Append("已废弃</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.model_record = this.bll_record.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.model_record != null)
									{
										stringBuilder.AppendLine("<li style='padding-left: 20px;'><span>" + this.model_record.Reason + "</span></li>");
									}
								}
								stringBuilder.Append("</div>");
								stringBuilder.Append("<div class='line'>&nbsp</div>");
							}
						}
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000B530 File Offset: 0x00009730
		private void purchaseCheckrect(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["PurchaseNo"];
			string reason = context.Request.Form["remark"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_purchase.FlowId;
					this.model_record.FlowCode = this.model_purchase.FlowCode;
					this.model_record.Checker = new Guid(this._ac.UserId);
					this.model_record.CheckResult = new int?(0);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_purchase.PurchaseNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_purchase.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
							this.model_purchase_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_purchase_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_purchase_recods.FlowCode = this.model_purchase.FlowCode;
							this.model_purchase_recods.FlowId = this.model_purchase.FlowId;
							this.model_purchase_recods.Modifier = new Guid(this._ac.UserId);
							this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_purchase_recods.StatusCode = Convert.ToString(4);
							this.model_purchase_recods.CheckId = this.model_record.Id;
							this.bll_purchase_records.Add(this.model_purchase_recods);
							this.model_purchase.StatusCode = Convert.ToString(2);
							this.bll_purchase.UpdatePurchase(this.model_purchase);
							s = "驳回成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_purchase.Creator);
							if (model2 != null)
							{
								string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申购审核结果";
								qyArticlesNews.description = "您的申购物品被驳回！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_purchase_list.html?MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_purchase.Creator);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "驳回失败！";
						}
					}
					else
					{
						s = "驳回失败，流程未启用！";
					}
				}
				else
				{
					s = "驳回失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000B950 File Offset: 0x00009B50
		private void purchaseCheck(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["PurchaseNo"];
			string g = context.Request.Form["userId"];
			string reason = context.Request.Form["remark"];
			string a = context.Request.Form["ischeck"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_purchase.FlowId;
					this.model_record.FlowCode = this.model_purchase.FlowCode;
					this.model_record.Checker = new Guid(g);
					this.model_record.CheckResult = new int?(1);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_purchase.PurchaseNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_purchase.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_purchase_recods.PurchaseNo = this.model_purchase.PurchaseNo;
							this.model_purchase_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_purchase_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_purchase_recods.FlowCode = this.model_purchase.FlowCode;
							this.model_purchase_recods.FlowId = this.model_purchase.FlowId;
							this.model_purchase_recods.Modifier = new Guid(g);
							this.model_purchase_recods.ModifTime = new DateTime?(DateTime.Now);
							if (this.bll_flow_detail.ExistsbyFlowIdCode(this.model_purchase.FlowId, (int.Parse(this.model_purchase.FlowCode) + 1).ToString()))
							{
								if (a == "true")
								{
									this.model_purchase.FlowCode = (int.Parse(this.model_purchase.FlowCode) + 1).ToString();
									this.model_purchase_recods.StatusCode = Convert.ToString(3);
									this.model_purchase_recods.CheckId = this.model_record.Id;
									this.bll_purchase_records.Add(this.model_purchase_recods);
									DataTable dataTable = this.bll_flowcheck.GetdataList(this.model_purchase.FlowId, int.Parse(this.model_purchase.FlowCode).ToString()).Tables[0];
									if (dataTable != null && dataTable.Rows.Count > 0)
									{
										string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_check_detial.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
										string text3 = string.Empty;
										int num = 0;
										foreach (object obj in dataTable.Rows)
										{
											DataRow dataRow = (DataRow)obj;
											num++;
											text3 = text3 + dataRow["UserName"].ToString() + "|";
											if (num % 100 == 0 || num == dataTable.Rows.Count)
											{
												QyNewsMessage qyNewsMessage = new QyNewsMessage();
												QyArticlesNews qyArticlesNews = new QyArticlesNews();
												text3 = text3.Substring(0, text3.Length - 1);
												qyArticlesNews.title = "物品申购审核";
												qyArticlesNews.description = "您有一个物品申购待审核！";
												qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
												qyArticlesNews.url = string.Concat(new string[]
												{
													context.Request.Url.Authority,
													"/m/wpsl/wpsl_purchase_check_detial.html?PuechaseNo=",
													text,
													"&MenuId=",
													text2
												});
												qyNewsMessage.news.articles.Add(qyArticlesNews);
												qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
												qyNewsMessage.touser = text3;
												qyNewsMessage.toparty = null;
												qyNewsMessage.totag = null;
												QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
												text3 = "";
											}
										}
									}
								}
								else
								{
									this.model_purchase_recods.StatusCode = Convert.ToString(3);
									this.model_purchase_recods.CheckId = this.model_record.Id;
									this.bll_purchase_records.Add(this.model_purchase_recods);
									this.model_purchase.StatusCode = Convert.ToString(3);
								}
							}
							else
							{
								this.model_purchase_recods.StatusCode = Convert.ToString(3);
								this.model_purchase_recods.CheckId = this.model_record.Id;
								this.bll_purchase_records.Add(this.model_purchase_recods);
								this.model_purchase.StatusCode = Convert.ToString(3);
							}
							this.bll_purchase.UpdatePurchase(this.model_purchase);
							s = "审核成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_purchase.Creator);
							if (model2 != null)
							{
								string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_purchase_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申购审核结果";
								qyArticlesNews.description = "您的申购已经审核通过！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_purchase_list.html?MenuId=" + text2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_purchase.Creator);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "审核失败！";
						}
					}
					else
					{
						s = "审核失败，流程未启用！";
					}
				}
				else
				{
					s = "审核失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000C100 File Offset: 0x0000A300
		private void getapplyinfo(HttpContext context)
		{
			string text = context.Request.Form["PurchaseNo"];
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string value = "0";
			string value2 = "0";
			string s = "";
			string text6 = "";
			string value3 = "false";
			string value4 = "true";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_purchase = this.bll_purchase.GetModel(text);
				if (this.model_purchase != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (this.bll_flowcheck.ExistsbyFlowIdCode(this.model_purchase.FlowId, this.model_purchase.FlowCode, new Guid(this._ac.UserId)))
					{
						value3 = "true";
					}
					else
					{
						value3 = "false";
					}
					if (!this.bll_flow_detail.ExistsbyFlowIdCode(this.model_purchase.FlowId, (int.Parse(this.model_purchase.FlowCode) + 1).ToString()))
					{
						value4 = "false";
					}
					dictionary.Add("Title", this.model_purchase.Title);
					this.model_mbp = this.bll_mbp.GetModel(this.model_purchase.Creator);
					if (this.model_mbp != null)
					{
						dictionary.Add("username", this.model_mbp.CName);
					}
					dictionary.Add("purchaseno", text);
					dictionary.Add("purchasedate", this.model_purchase.CreateTime.Value.ToString("yyyy/MM/dd HH:mm"));
					dictionary.Add("reason", this.model_purchase.Reason);
					DataTable dataTable = this.bll_purchase_detail.GetList(this._ac.modelAreaUser.ColumnID, text).Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.model_goodsimage = this.bll_goodsimage.GetModel(dataRow["SerialNo"].ToString());
							if (this.model_goodsimage != null)
							{
								if (this.model_goodsimage.Image != "")
								{
									text2 = text2 + this.model_goodsimage.Image + "|";
								}
								else
								{
									text2 += "/m/wpsl/images/timg.jpg|";
								}
							}
							else
							{
								text2 += "/m/wpsl/images/timg.jpg|";
							}
							this.model_goods = this.bll_goods.GetModel(dataRow["SerialNo"].ToString());
							if (this.model_goods != null)
							{
								text4 = text4 + this.model_goods.Name + "|";
								string text7 = text6;
								text6 = string.Concat(new string[]
								{
									text7,
									dataRow["SerialNo"].ToString(),
									",",
									this.model_goods.Name,
									",",
									dataRow["Num"].ToString(),
									",",
									dataRow["EstimatePrice"].ToString(),
									"|"
								});
							}
							text3 = text3 + dataRow["SerialNo"].ToString() + "|";
							text5 = text5 + dataRow["Num"].ToString() + "|";
							value = (Convert.ToInt32(value) + Convert.ToInt32(dataRow["Num"].ToString())).ToString();
							if (!string.IsNullOrEmpty(dataRow["TotalPrice"].ToString()))
							{
								value2 = (Convert.ToDecimal(value2) + Convert.ToDecimal(dataRow["TotalPrice"].ToString())).ToString();
							}
						}
					}
					dictionary.Add("flg", value3);
					dictionary.Add("flag", value4);
					dictionary.Add("images", text2);
					dictionary.Add("goodsName", text4);
					dictionary.Add("serialNo", text3);
					dictionary.Add("purchaseNum", text5);
					dictionary.Add("totalnum", value);
					dictionary.Add("totlalprice", value2);
					dictionary.Add("StatusCode", this.model_purchase.StatusCode);
					dictionary.Add("PurchaseGoods", text6);
					s = JsonConvert.SerializeObject(dictionary);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000C67C File Offset: 0x0000A87C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000038 RID: 56
		private const int PageSize = 5;

		// Token: 0x04000039 RID: 57
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400003A RID: 58
		private WPSL.Model.wpsl_purchase model_purchase = new WPSL.Model.wpsl_purchase();

		// Token: 0x0400003B RID: 59
		private WPSL.BLL.wpsl_purchase bll_purchase = new WPSL.BLL.wpsl_purchase();

		// Token: 0x0400003C RID: 60
		private WPSL.Model.wpsl_check_records model_record = new WPSL.Model.wpsl_check_records();

		// Token: 0x0400003D RID: 61
		private WPSL.BLL.wpsl_check_records bll_record = new WPSL.BLL.wpsl_check_records();

		// Token: 0x0400003E RID: 62
		private WPSL.Model.wpsl_flow_detail model_flow_detail = new WPSL.Model.wpsl_flow_detail();

		// Token: 0x0400003F RID: 63
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000040 RID: 64
		private WPSL.Model.wpsl_purchase_records model_purchase_recods = new WPSL.Model.wpsl_purchase_records();

		// Token: 0x04000041 RID: 65
		private WPSL.BLL.wpsl_purchase_records bll_purchase_records = new WPSL.BLL.wpsl_purchase_records();

		// Token: 0x04000042 RID: 66
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000043 RID: 67
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000044 RID: 68
		private WPSL.Model.wpsl_purchase_files model_puechase_detial = new WPSL.Model.wpsl_purchase_files();

		// Token: 0x04000045 RID: 69
		private WPSL.BLL.wpsl_purchase_detail bll_purchase_detail = new WPSL.BLL.wpsl_purchase_detail();

		// Token: 0x04000046 RID: 70
		private WPSL.Model.wpsl_good_images model_goodsimage = new WPSL.Model.wpsl_good_images();

		// Token: 0x04000047 RID: 71
		private WPSL.BLL.wpsl_good_images bll_goodsimage = new WPSL.BLL.wpsl_good_images();

		// Token: 0x04000048 RID: 72
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000049 RID: 73
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x0400004A RID: 74
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x0400004B RID: 75
		private WPSL.Model.wpsl_flow_checker model_flowcheck = new WPSL.Model.wpsl_flow_checker();

		// Token: 0x0400004C RID: 76
		private WPSL.BLL.wpsl_flow_checker bll_flowcheck = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x0400004D RID: 77
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400004E RID: 78
		private string _type = "";

		// Token: 0x02000007 RID: 7
		public class purchaselistinfo
		{
			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000048 RID: 72 RVA: 0x0000C798 File Offset: 0x0000A998
			// (set) Token: 0x06000049 RID: 73 RVA: 0x0000C7AF File Offset: 0x0000A9AF
			public string Title { get; set; }

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600004A RID: 74 RVA: 0x0000C7B8 File Offset: 0x0000A9B8
			// (set) Token: 0x0600004B RID: 75 RVA: 0x0000C7CF File Offset: 0x0000A9CF
			public string purchaseno { get; set; }

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600004C RID: 76 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
			// (set) Token: 0x0600004D RID: 77 RVA: 0x0000C7EF File Offset: 0x0000A9EF
			public string purchasedate { get; set; }

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x0600004E RID: 78 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
			// (set) Token: 0x0600004F RID: 79 RVA: 0x0000C80F File Offset: 0x0000AA0F
			public string StatusCode { get; set; }

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000050 RID: 80 RVA: 0x0000C818 File Offset: 0x0000AA18
			// (set) Token: 0x06000051 RID: 81 RVA: 0x0000C82F File Offset: 0x0000AA2F
			public string checkitem { get; set; }

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000052 RID: 82 RVA: 0x0000C838 File Offset: 0x0000AA38
			// (set) Token: 0x06000053 RID: 83 RVA: 0x0000C84F File Offset: 0x0000AA4F
			public string checkuser { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000054 RID: 84 RVA: 0x0000C858 File Offset: 0x0000AA58
			// (set) Token: 0x06000055 RID: 85 RVA: 0x0000C86F File Offset: 0x0000AA6F
			public string flg { get; set; }
		}

		// Token: 0x02000008 RID: 8
		public class applylist
		{
			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000057 RID: 87 RVA: 0x0000C880 File Offset: 0x0000AA80
			// (set) Token: 0x06000058 RID: 88 RVA: 0x0000C897 File Offset: 0x0000AA97
			public List<wpsl_purchase_check.purchaselistinfo> _purchaselist { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000059 RID: 89 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
			// (set) Token: 0x0600005A RID: 90 RVA: 0x0000C8B7 File Offset: 0x0000AAB7
			public int totalPages { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600005B RID: 91 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
			// (set) Token: 0x0600005C RID: 92 RVA: 0x0000C8D7 File Offset: 0x0000AAD7
			public int totalCount { get; set; }
		}
	}
}
