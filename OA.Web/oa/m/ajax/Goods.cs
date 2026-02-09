using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.m.ajax
{
	// Token: 0x020000FC RID: 252
	public class Goods : IHttpHandler
	{
		// Token: 0x060005D7 RID: 1495 RVA: 0x00073B0C File Offset: 0x00071D0C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string key;
			switch (key = text)
			{
			case "GetGoodsInfos":
				this.GetGoodsInfos(context);
				return;
			case "Goodscu":
				this.GoodsCu(context);
				return;
			case "goodslist":
				this.GetGoodsList(context);
				return;
			case "goodsrepairlist":
				this.GetGoodsRepairList(context);
				return;
			case "RepairNo":
				this.GetRepairNo(context);
				return;
			case "RepairGoods":
				this.GetRepairGoods(context);
				return;
			case "RepairTypes":
				this.GetRepairTypes(context);
				return;
			case "Repair":
				this.Repair(context);
				return;
			case "goodsrepairdetail":
				this.GoodsRepairDetail(context);
				return;
			case "repairmanagerlist":
				this.GetGoodsRepairManagerList(context);
				return;
			case "goodsrepairfixlist":
				this.GetGoodsRepairFixList(context);
				return;
			case "repair_check":
				this.RepairCheck(context);
				return;
			case "repair_fixed":
				this.RepairFix(context);
				return;
			case "confirmrepair":
				this.ConfirmRepair(context);
				break;

				return;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00073CC0 File Offset: 0x00071EC0
		private void GetGoodsInfos(HttpContext context)
		{
			Goods.GoodsModel goodsModel = new Goods.GoodsModel();
			int goodsID;
			if (int.TryParse(context.Request.Form["id"], out goodsID))
			{
				this.model_goodsInfos = this.bll_goodsInfos.GetModel(goodsID);
				if (this.model_goodsInfos != null)
				{
					goodsModel.GoodsID = this.model_goodsInfos.GoodsID.ToString();
					goodsModel.GoodPrice = this.model_goodsInfos.GoodPrice.Value.ToString();
					goodsModel.No = this.model_goodsInfos.GoodsNo;
					goodsModel.GoodsName = this.model_goodsInfos.GoodsName;
					goodsModel.GoodsCount = this.model_goodsInfos.GoodsCount.Value.ToString();
					goodsModel.Specification = this.model_goodsInfos.Specification;
					goodsModel.JiLiang = this.model_goodsInfos.Unit;
					goodsModel.State = this.model_goodsInfos.State.ToString();
					goodsModel.Beizhu = this.model_goodsInfos.Summary;
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(goodsModel));
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00073DF8 File Offset: 0x00071FF8
		private void GoodsCu(HttpContext context)
		{
			string goodsNo = context.Request.Form["txtNo"];
			string goodsName = context.Request.Form["txtGoodsName"];
			string specification = context.Request.Form["txtSpecification"];
			string unit = context.Request.Form["txtJiLiang"];
			string s = context.Request.Form["txtGoodsCount"];
			string s2 = context.Request.Form["txtGoodPrice"];
			string s3 = context.Request.Form["stLeaveType"];
			string summary = context.Request.Form["remark"];
			string text = context.Request.Form["hidGoodsId"];
			string s4 = "";
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					this.model_goodsInfos = this.bll_goodsInfos.GetModel(int.Parse(text));
					this.model_goodsInfos.GoodsName = goodsName;
					this.model_goodsInfos.Specification = specification;
					this.model_goodsInfos.GoodsCount = new int?(int.Parse(s));
					this.model_goodsInfos.GoodPrice = new decimal?(decimal.Parse(s2));
					this.model_goodsInfos.State = new int?(int.Parse(s3));
					this.model_goodsInfos.Summary = summary;
					this.model_goodsInfos.UpdateTime = new DateTime?(DateTime.Now);
					this.model_goodsInfos.UpdateUser = new Guid(this._ac.UserId);
					this.model_goodsInfos.Unit = unit;
					this.bll_goodsInfos.Update(this.model_goodsInfos);
					s4 = "success";
				}
				else
				{
					this.model_goodsInfos = new OA.Model.OA_Goods_GoodsInfo();
					this.model_goodsInfos.GoodsNo = goodsNo;
					this.model_goodsInfos.GoodsName = goodsName;
					this.model_goodsInfos.Specification = specification;
					this.model_goodsInfos.GoodsCount = new int?(int.Parse(s));
					this.model_goodsInfos.GoodPrice = new decimal?(decimal.Parse(s2));
					this.model_goodsInfos.CreateTime = new DateTime?(DateTime.Now);
					this.model_goodsInfos.CreateUser = new Guid(this._ac.UserId);
					this.model_goodsInfos.State = new int?(int.Parse(s3));
					this.model_goodsInfos.Summary = summary;
					this.model_goodsInfos.Unit = unit;
					this.model_goodsInfos.AreaID = new int?(this._ac.modelAreaUser.ColumnID);
					this.model_goodsInfos.AreaPath = this._ac.modelAreaUser.ColumnPath;
					this.bll_goodsInfos.Add(this.model_goodsInfos);
					s4 = "success";
				}
			}
			catch (Exception ex)
			{
				s4 = ex.Message;
			}
			context.Response.Write(s4);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00074108 File Offset: 0x00072308
		private void GetGoodsList(HttpContext context)
		{
			Goods.GoodsList goodsList = new Goods.GoodsList();
			StringBuilder stringBuilder = new StringBuilder();
			string text = YunEdu.Common.DataSecurity.FilteSQLStr(context.Request.Form["KeyWord"]);
			int pageIndex;
			int.TryParse(context.Request.Form["page"], out pageIndex);
			stringBuilder.Append("AreaId=" + this._ac.modelAreaUser.ColumnID.ToString());
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and GoodsName LIKE '%" + text + "%'");
			}
			IList<Goods.GoodsModel> list = new List<Goods.GoodsModel>();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_Goods_GoodsInfo", 5, pageIndex, "*", stringBuilder.ToString(), "CreateTime desc").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					Goods.GoodsModel goodsModel = new Goods.GoodsModel();
					this.model_goodsInfos = this.bll_goodsInfos.GetModel(int.Parse(dataRow["GoodsID"].ToString()));
					if (this.model_goodsInfos != null)
					{
						goodsModel.GoodsID = this.model_goodsInfos.GoodsID.ToString();
						goodsModel.GoodPrice = this.model_goodsInfos.GoodPrice.Value.ToString();
						goodsModel.No = this.model_goodsInfos.GoodsNo;
						goodsModel.GoodsName = this.model_goodsInfos.GoodsName;
						goodsModel.GoodsCount = this.model_goodsInfos.GoodsCount.Value.ToString();
						list.Add(goodsModel);
					}
				}
				catch (Exception)
				{
				}
			}
			goodsList.GoodsInfo = list;
			goodsList.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_Goods_GoodsInfo", stringBuilder.ToString());
			goodsList.totalPages = (goodsList.totalCount + 5 - 1) / 5;
			if (goodsList.totalPages == 0)
			{
				goodsList.totalCount = 0;
				goodsList.totalPages = 1;
			}
			context.Response.Write(JsonConvert.SerializeObject(goodsList));
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00074354 File Offset: 0x00072554
		private void GetRepairNo(HttpContext context)
		{
			string autoNumber = OA.Common.GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
			context.Response.Write(autoNumber);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00074384 File Offset: 0x00072584
		private void GetRepairGoods(HttpContext context)
		{
			string strWhere = "columnid=" + this._ac.modelAreaUser.ColumnID.ToString();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.bll_repairType.GetList(0, strWhere, "SortID").Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				stringBuilder.Append("<label class=\"label_c3\">");
				stringBuilder.AppendFormat("<input type=\"radio\" id=\"radio_set_{0}\" name=\"radio-1-set\" class=\"radio_c3\" value=\"{1}\" wupin=\"{2}\">", dataRow["TypeID"].ToString(), dataRow["TypeID"].ToString(), dataRow["TypeName"].ToString());
				stringBuilder.AppendFormat("<span for=\"radio_set_{0}\" class=\"radioInput_c3\"></span>{1}", dataRow["TypeID"].ToString(), dataRow["TypeName"].ToString());
				stringBuilder.Append("</label>");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000744BC File Offset: 0x000726BC
		private void GetRepairTypes(HttpContext context)
		{
			string strWhere = "columnid=" + this._ac.modelAreaUser.ColumnID.ToString();
			new StringBuilder();
			DataSet list = this.bll_repairType.GetList(0, strWhere, "SortID");
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00074518 File Offset: 0x00072718
		public void GoodsRepairDetail(HttpContext context)
		{
			string s = "";
			int repairID;
			if (int.TryParse(context.Request.Form["id"], out repairID))
			{
				this.model_repair = this.bll_repair.GetModel(repairID);
				if (this.model_repair != null)
				{
					OA.BLL.OA_Goods_RepairType oa_Goods_RepairType = new OA.BLL.OA_Goods_RepairType();
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add("RepairID", this.model_repair.RepairID.ToString());
					dictionary.Add("RepairNo", this.model_repair.RepairNo);
					dictionary.Add("RepairName", this.model_repair.RepairName);
					dictionary.Add("RepairWuPinId", this.model_repair.RepairTypeID.Value.ToString());
					dictionary.Add("RepairWuPin", oa_Goods_RepairType.GetModel(this.model_repair.RepairTypeID.Value).TypeName);
					dictionary.Add("CreateTime", this.model_repair.CreateTime.Value.ToString("yyyy-MM-dd"));
					dictionary.Add("Place", this.model_repair.Place);
					dictionary.Add("CreateUser", this.model_repair.CreateUser.ToString());
					dictionary.Add("CreatorName", this.bllUser.GetCName(this.model_repair.CreateUser));
					dictionary.Add("CreatorPhone", this.model_repair.CreatorPhone);
					dictionary.Add("DeptName", this.model_repair.DeptName);
					dictionary.Add("PlanTime", this.model_repair.PlanTime.Value.ToString("yyyy-MM-dd"));
					dictionary.Add("MaintenanceName", this.model_repair.MaintenanceName);
					dictionary.Add("MaintenancePhone", this.model_repair.MaintenancePhone);
					dictionary.Add("RepairMarks", this.model_repair.RepairMarks);
					dictionary.Add("RepairImg", this.model_repair.RepairImg);
					YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_repair.CheckUser);
					if (model != null)
					{
						dictionary.Add("RepairUserNmae", model.CName);
					}
					dictionary.Add("Remark", this.model_repair.Remark);
					dictionary.Add("Status", this.model_repair.Status.ToString());
					dictionary.Add("IsCheckUser", new OA.BLL.OA_Goods_UserConfig().GetRecordCount(string.Concat(new object[]
					{
						"Type='",
						oa_Goods_RepairType.GetModel(this.model_repair.RepairTypeID.Value).StyleID,
						"'+'2' AND UserId='",
						this._ac.UserId,
						"'"
					})).ToString());
					if (!string.IsNullOrEmpty(this.model_repair.MaintenanceDate.ToString()))
					{
						dictionary.Add("MaintenanceDate", this.model_repair.MaintenanceDate.Value.ToString("yyyy-MM-dd"));
					}
					if (!string.IsNullOrEmpty(this.model_repair.ConfirmMaintenanceTime.ToString()))
					{
						dictionary.Add("ConfirmMaintenanceTime", this.model_repair.ConfirmMaintenanceTime.Value.ToString("yyyy-MM-dd"));
					}
					if (this.model_repair.MaintenanceResult.ToString() != null)
					{
						if (this.model_repair.IsMaintenance)
						{
							if (this.model_repair.MaintenanceResult)
							{
								dictionary.Add("MaintenanceResult", "维修完成");
							}
							else
							{
								dictionary.Add("MaintenanceResult", "维修失败");
							}
						}
						else
						{
							dictionary.Add("MaintenanceResult", "");
						}
					}
					dictionary.Add("MaintenanceDesc", this.model_repair.MaintenanceDesc);
					OA.Model.OA_Goods_RepairType model2 = oa_Goods_RepairType.GetModel(this.model_repair.RepairTypeID.Value);
					if (model2 != null)
					{
						dictionary.Add("StyleId", model2.StyleID.ToString());
					}
					dictionary.Add("userid", this._ac.UserId);
					s = JsonConvert.SerializeObject(dictionary);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000749B4 File Offset: 0x00072BB4
		private void Repair(HttpContext context)
		{
			bool flag = false;
			string s = "";
			string repairName = context.Request.Form["txtName"];
			string s2 = context.Request.Form["txtWuPin"];
			string str = context.Request.Form["txtBxUser"];
			string creatorPhone = context.Request.Form["txtPhone"];
			string text = context.Request.Form["txtBxDate"];
			string s3 = context.Request.Form["txtJhDate"];
			string repairMarks = context.Request.Form["txtRemark"];
			string text2 = context.Request.Form["rUser"];
			string place = context.Request.Form["txtPlace"];
			string str2 = context.Request.Form["wupinName"];
			string text3 = context.Request.Form["hidRepairId"];
			string text4 = context.Request.Form["hidImgMediaId"];
			string text5 = context.Request.Form["hidImgList"];
			try
			{
				Guid guid = new Guid(this._ac.UserId);
				if (string.IsNullOrEmpty(text3))
				{
					this.model_repair = new OA.Model.OA_Goods_Repair();
					string autoNumber = OA.Common.GetRecordByPageOrder.GetAutoNumber("RE", "OA_Goods_Repair", "RepairNo");
					this.model_repair.RepairNo = autoNumber;
					this.model_repair.CreateUser = guid;
				}
				else
				{
					this.model_repair = this.bll_repair.GetModel(int.Parse(text3));
				}
				this.model_repair.CreateTime = new DateTime?(DateTime.Now);
				this.model_repair.UserName = this.bllUser.GetCName(new Guid(this._ac.UserId));
				this.model_repair.CreatorPhone = creatorPhone;
				List<OA.Model.JC_Department> modelByUserId = this.bll_dept.GetModelByUserId(guid);
				if (modelByUserId != null && modelByUserId.Count > 0)
				{
					this.model_repair.DeptID = new int?(modelByUserId[0].ID);
					this.model_repair.DeptName = modelByUserId[0].DeptName;
				}
				this.model_repair.RepairName = repairName;
				this.model_repair.PlanTime = new DateTime?(DateTime.Parse(s3));
				this.model_repair.RepairMarks = repairMarks;
				this.model_repair.Status = new int?(0);
				this.model_repair.IsCheck = false;
				this.model_repair.IsMaintenance = false;
				this.model_repair.RepairTypeID = new int?(int.Parse(s2));
				this.model_repair.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.model_repair.AreaPath = this._ac.modelAreaUser.ColumnPath;
				this.model_repair.Place = place;
				this.model_repair.TotalCount = new int?(0);
				this.model_repair.TotalPrice = new decimal?(0m);
				try
				{
					QyUploadFileApi qyUploadFileApi = new QyUploadFileApi();
					List<string> list = new List<string>();
					string directory = YunEdu.Common.CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, YunEdu.Common.CodeTable.FileType.images);
					if (!string.IsNullOrEmpty(text4))
					{
						foreach (string media_id in text4.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string text6 = qyUploadFileApi.DownLoadFile(directory, media_id);
							if (!string.IsNullOrEmpty(text6))
							{
								list.Add(text6);
							}
						}
					}
					text5 += string.Join("|", list);
				}
				catch (Exception)
				{
					text5 = "";
				}
				this.model_repair.RepairImg = text5;
				if (string.IsNullOrEmpty(text3))
				{
					int num = this.bll_repair.Add(this.model_repair);
					if (num > 0)
					{
						flag = true;
						text3 = num.ToString();
					}
				}
				else
				{
					flag = this.bll_repair.Update(this.model_repair);
				}
				s = "success";
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			OA.Model.OA_Goods_RepairType model = this.bll_repairType.GetModel(this.model_repair.RepairTypeID.Value);
			try
			{
				if (flag)
				{
					string text7 = "ColumnID=" + this._ac.modelAreaUser.ColumnID;
					if (model.StyleID.Value == 1)
					{
						text7 = text7 + " and o.Type=" + 12;
					}
					else if (model.StyleID.Value == 2)
					{
						text7 = text7 + " and o.Type=" + 22;
					}
					DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(text7);
					if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
					{
						string text8 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string text9 = string.Empty;
						int num2 = 0;
						foreach (object obj in listByUser.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num2++;
							text9 = text9 + dataRow["UserName"].ToString() + "|";
							if (num2 % 100 == 0 || num2 == listByUser.Tables[0].Rows.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								text9 = text9.Substring(0, text9.Length - 1);
								qyArticlesNews.title = ((model.StyleID.Value == 1) ? "总务" : "电教") + "物品维修申请";
								qyArticlesNews.description = str + "申请维修" + str2 + "，待审核！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
								qyArticlesNews.url = string.Concat(new string[]
								{
									context.Request.Url.Authority,
									"/m/oa/goods/goods_repair_detail.html?category=oa&MenuId=",
									text8,
									"&id=",
									text3
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage.touser = text9;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage);
								text9 = "";
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				s = ex2.Message;
			}
			context.Response.Write(s);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00075154 File Offset: 0x00073354
		private void RepairCheck(HttpContext context)
		{
			string s = context.Request.Form["repairId"];
			string text = context.Request.Form["check"];
			string maintenanceName = context.Request.Form["MaintenanceName"];
			string maintenancePhone = context.Request.Form["MaintenancePhone"];
			string text2 = context.Request.Form["MaintenanceUserId"];
			string remark = context.Request.Form["remark"];
			string str = context.Request.Form["wupin"];
			string input = context.Request.Form["creator"];
			string value = context.Request.Form["TypeID"];
			this.model_repair = this.bll_repair.GetModel(int.Parse(s));
			bool flag;
			if (bool.Parse(text))
			{
				this.model_repair.IsCheck = true;
				this.model_repair.Status = new int?(1);
				this.model_repair.CheckTime = new DateTime?(DateTime.Now);
				this.model_repair.Remark = remark;
				if (!string.IsNullOrEmpty(value))
				{
					this.model_repair.RepairTypeID = new int?(Convert.ToInt32(value));
				}
				this.model_repair.MaintenanceName = maintenanceName;
				this.model_repair.MaintenancePhone = maintenancePhone;
				this.model_repair.MaintenanceUserId = new Guid(text2);
				this.model_repair.CheckUser = new Guid(this._ac.UserId);
				flag = this.bll_repair.Update(this.model_repair);
			}
			else
			{
				this.model_repair.IsCheck = false;
				this.model_repair.Status = new int?(-1);
				this.model_repair.CheckTime = new DateTime?(DateTime.Now);
				this.model_repair.Remark = remark;
				this.model_repair.MaintenanceName = "";
				this.model_repair.MaintenancePhone = "";
				this.model_repair.MaintenanceUserId = Guid.Empty;
				this.model_repair.CheckUser = new Guid(this._ac.UserId);
				flag = this.bll_repair.Update(this.model_repair);
			}
			string s2;
			if (flag)
			{
				Guid empty = Guid.Empty;
				if (Guid.TryParse(input, out empty))
				{
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
					if (model != null)
					{
						string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "物品维修申报结果";
						if (text == "false")
						{
							qyArticlesNews.description = "您申请维修的" + str + "，管理员已经退回！";
						}
						else
						{
							qyArticlesNews.description = "您申请维修的" + str + "，管理员已经审核通过！";
						}
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str2;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
					}
					if (text == "true" && !string.IsNullOrEmpty(text2))
					{
						Guid userId = new Guid(text2);
						YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(userId);
						string str3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
						QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
						qyArticlesNews2.title = "新的物品维修";
						qyArticlesNews2.description = "有一个新的物品：" + str + "需要维修，请查看！";
						qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
						qyArticlesNews2.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str3;
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
						qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage2.touser = model2.UserName;
						qyNewsMessage2.toparty = null;
						qyNewsMessage2.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage2);
					}
				}
				s2 = "审核成功";
			}
			else
			{
				s2 = "审核失败";
			}
			context.Response.Write(s2);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0007566C File Offset: 0x0007386C
		private void RepairFix(HttpContext context)
		{
			string text = context.Request.Form["repairId"];
			string value = context.Request.Form["fix_result"];
			string maintenanceDesc = context.Request.Form["fixdesc"];
			string text2 = context.Request.Form["wupin"];
			string input = context.Request.Form["creator"];
			this.model_repair = this.bll_repair.GetModel(int.Parse(text));
			this.model_repair.Status = new int?(2);
			this.model_repair.MaintenanceResult = bool.Parse(value);
			this.model_repair.MaintenanceDesc = maintenanceDesc;
			this.model_repair.IsMaintenance = true;
			this.model_repair.MaintenanceDate = new DateTime?(DateTime.Now);
			bool flag = this.bll_repair.Update(this.model_repair);
			string s;
			if (flag)
			{
				Guid empty = Guid.Empty;
				if (Guid.TryParse(input, out empty))
				{
					QySendMessageApi qySendMessageApi = new QySendMessageApi();
					YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
					if (model != null)
					{
						string text3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "您申请维修的" + text2 + "，维修员已经维修完成，请查看结果！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
						qyArticlesNews.url = string.Concat(new string[]
						{
							context.Request.Url.Authority,
							"/m/oa/goods/goods_repair_detail.html?category=oa&MenuId=",
							text3,
							"&id=",
							text
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
					}
					OA.Model.OA_Goods_RepairType model2 = this.bll_repairType.GetModel(this.model_repair.RepairTypeID.Value);
					string cname = this.bllUser.GetCName(empty);
					string text4 = "ColumnID=" + this._ac.modelAreaUser.ColumnID;
					if (model2.StyleID.Value == 1)
					{
						text4 = text4 + " and o.Type=" + 12;
					}
					else if (model2.StyleID.Value == 2)
					{
						text4 = text4 + " and o.Type=" + 22;
					}
					DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(text4);
					if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
					{
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string text5 = string.Empty;
						int num = 0;
						foreach (object obj in listByUser.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num++;
							text5 = text5 + dataRow["UserName"].ToString() + "|";
							if (num % 100 == 0 || num == listByUser.Tables[0].Rows.Count)
							{
								QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
								QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
								text5 = text5.Substring(0, text5.Length - 1);
								qyArticlesNews2.title = cname + "申请维修的" + text2 + "，维修员已经维修完成，请查看结果！";
								qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
								qyArticlesNews2.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str;
								qyNewsMessage2.news.articles.Add(qyArticlesNews2);
								qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage2.touser = text5;
								qyNewsMessage2.toparty = null;
								qyNewsMessage2.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage2);
								text5 = "";
							}
						}
					}
				}
				s = "{\"code\" : \"ok\",\"msg\":\"保存成功！\"}";
			}
			else
			{
				s = "{\"code\" : \"error\",\"msg\":\"保存失败！\"}";
			}
			context.Response.Write(s);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00075B90 File Offset: 0x00073D90
		private void ConfirmRepair(HttpContext context)
		{
			string s = context.Request.Form["id"];
			this.model_repair = this.bll_repair.GetModel(int.Parse(s));
			if (this.model_repair != null && this.model_repair.IsMaintenance)
			{
				this.model_repair.Status = new int?(9);
				this.model_repair.ConfirmMaintenanceTime = new DateTime?(DateTime.Now);
			}
			bool flag = this.bll_repair.Update(this.model_repair);
			string s2;
			if (flag)
			{
				s2 = "{\"code\" : \"ok\",\"msg\":\"确认成功！\"}";
			}
			else
			{
				s2 = "{\"code\" : \"error\",\"msg\":\"确认失败！\"}";
			}
			context.Response.Write(s2);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00075C3C File Offset: 0x00073E3C
		private void GetGoodsRepairList(HttpContext context)
		{
			string s = string.Empty;
			new StringBuilder();
			string keyword = context.Request.Form["keyword"];
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			s = this.GetRepairList(new Guid(this._ac.UserId), page, Goods.GetRepairType.Apply, keyword, "");
			context.Response.Write(s);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00075CB4 File Offset: 0x00073EB4
		private void GetGoodsRepairManagerList(HttpContext context)
		{
			string s = string.Empty;
			new StringBuilder();
			string keyword = context.Request.Form["keyword"];
			string status = context.Request.Form["status"];
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			s = this.GetRepairList(new Guid(this._ac.UserId), page, Goods.GetRepairType.Manager, keyword, status);
			context.Response.Write(s);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00075D40 File Offset: 0x00073F40
		private void GetGoodsRepairFixList(HttpContext context)
		{
			string s = string.Empty;
			string keyword = context.Request.Form["keyword"];
			int page;
			int.TryParse(context.Request.Form["page"], out page);
			s = this.GetRepairList(new Guid(this._ac.UserId), page, Goods.GetRepairType.Fix, keyword, "");
			context.Response.Write(s);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00075DB4 File Offset: 0x00073FB4
		private string GetRepairList(Guid userId, int page, Goods.GetRepairType type, string keyword = "", string status = "")
		{
			int columnID = this._ac.modelAreaUser.ColumnID;
			StringBuilder stringBuilder = new StringBuilder();
			Goods.GoodsRepairList goodsRepairList = new Goods.GoodsRepairList();
			switch (type)
			{
			case Goods.GetRepairType.Apply:
				stringBuilder.Append("a.CreateUser='" + this._ac.UserId + "'");
				break;
			case Goods.GetRepairType.Manager:
				stringBuilder.Append(string.Concat(new string[]
				{
					"a.AreaId=",
					columnID.ToString(),
					" and RepairTypeID IN (SELECT TypeID FROM dbo.OA_Goods_RepairType WHERE  StyleID IN (SELECT (CASE WHEN [type]=12 THEN 1  WHEN [type]=22 THEN 2 END) AS StyleID FROM OA_Goods_UserConfig WHERE UserId='",
					this._ac.UserId,
					"'))"
				}));
				break;
			case Goods.GetRepairType.Fix:
				stringBuilder.Append("a.MaintenanceUserId='" + userId + "' and a.Status not in (-1,0) ");
				break;
			}
			if (!string.IsNullOrEmpty(status))
			{
				stringBuilder.Append(" and  a.Status=" + YunEdu.Common.DataSecurity.FilteSQLStr(status));
			}
			if (!string.IsNullOrEmpty(keyword))
			{
				stringBuilder.Append(" and  b.TypeName like '" + keyword + "%'");
			}
			stringBuilder.Append(" and a.RepairTypeID in (SELECT TypeID FROM OA_Goods_RepairType)");
			string orderConditon = "RepairNo desc";
			string fieldShow = "b.TypeName,a.*";
			IList<Goods.GoodsRepairInfo> list = new List<Goods.GoodsRepairInfo>();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", 5, page, fieldShow, stringBuilder.ToString(), orderConditon).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					new OA.BLL.OA_Goods_RepairType();
					Goods.GoodsRepairInfo goodsRepairInfo = new Goods.GoodsRepairInfo();
					goodsRepairInfo.RepairID = dataRow["RepairID"].ToString();
					goodsRepairInfo.UserName = dataRow["UserName"].ToString();
					goodsRepairInfo.RepairWuPin = dataRow["TypeName"].ToString();
					goodsRepairInfo.StatusCode = dataRow["Status"].ToString();
					goodsRepairInfo.Place = dataRow["Place"].ToString();
					goodsRepairInfo.Status = this.bll_repair.GetStatus(dataRow["Status"].ToString(), true);
					goodsRepairInfo.RepairTime = dataRow["CreateTime"].ToString();
					goodsRepairInfo.MaintenanceName = dataRow["MaintenanceName"].ToString();
					goodsRepairInfo.MaintenancePhone = dataRow["MaintenancePhone"].ToString();
					goodsRepairInfo.CreatorUserId = dataRow["CreateUser"].ToString();
					goodsRepairInfo.MaintenanceDate = dataRow["MaintenanceDate"].ToString();
					goodsRepairInfo.ConfirmMaintenanceTime = dataRow["ConfirmMaintenanceTime"].ToString();
					OA.Model.OA_Goods_RepairType model = this.bll_repairType.GetModel(Convert.ToInt32(dataRow["RepairTypeID"].ToString()));
					if (model != null)
					{
						goodsRepairInfo.StyleId = model.StyleID.ToString();
					}
					list.Add(goodsRepairInfo);
				}
				catch (Exception)
				{
				}
			}
			goodsRepairList.GoodsRepairInfoList = list;
			goodsRepairList.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_Goods_Repair a left join OA_Goods_RepairType b on a.RepairTypeID=b.TypeID", stringBuilder.ToString());
			goodsRepairList.totalPages = (goodsRepairList.totalCount + 5 - 1) / 5;
			if (goodsRepairList.totalPages == 0)
			{
				goodsRepairList.totalCount = 0;
				goodsRepairList.totalPages = 1;
			}
			return JsonConvert.SerializeObject(goodsRepairList);
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00076158 File Offset: 0x00074358
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000B05 RID: 2821
		private const int PageSize = 5;

		// Token: 0x04000B06 RID: 2822
		private OA.BLL.OA_Goods_GoodsInfo bll_goodsInfos = new OA.BLL.OA_Goods_GoodsInfo();

		// Token: 0x04000B07 RID: 2823
		private OA.Model.OA_Goods_GoodsInfo model_goodsInfos = new OA.Model.OA_Goods_GoodsInfo();

		// Token: 0x04000B08 RID: 2824
		private OA.BLL.OA_Goods_RepairType bll_repairType = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000B09 RID: 2825
		private OA.BLL.OA_Goods_Repair bll_repair = new OA.BLL.OA_Goods_Repair();

		// Token: 0x04000B0A RID: 2826
		private OA.Model.OA_Goods_Repair model_repair = new OA.Model.OA_Goods_Repair();

		// Token: 0x04000B0B RID: 2827
		private OA.BLL.JC_Department bll_dept = new OA.BLL.JC_Department();

		// Token: 0x04000B0C RID: 2828
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000B0D RID: 2829
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000B0E RID: 2830
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000B0F RID: 2831
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x020000FD RID: 253
		private enum GetRepairType
		{
			// Token: 0x04000B11 RID: 2833
			Apply = 1,
			// Token: 0x04000B12 RID: 2834
			Manager,
			// Token: 0x04000B13 RID: 2835
			Fix
		}

		// Token: 0x020000FE RID: 254
		public class GoodsModel
		{
			// Token: 0x17000089 RID: 137
			// (get) Token: 0x060005E9 RID: 1513 RVA: 0x000761DD File Offset: 0x000743DD
			// (set) Token: 0x060005EA RID: 1514 RVA: 0x000761E5 File Offset: 0x000743E5
			public string GoodsID { get; set; }

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060005EB RID: 1515 RVA: 0x000761EE File Offset: 0x000743EE
			// (set) Token: 0x060005EC RID: 1516 RVA: 0x000761F6 File Offset: 0x000743F6
			public string No { get; set; }

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060005ED RID: 1517 RVA: 0x000761FF File Offset: 0x000743FF
			// (set) Token: 0x060005EE RID: 1518 RVA: 0x00076207 File Offset: 0x00074407
			public string GoodsName { get; set; }

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x060005EF RID: 1519 RVA: 0x00076210 File Offset: 0x00074410
			// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00076218 File Offset: 0x00074418
			public string Specification { get; set; }

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00076221 File Offset: 0x00074421
			// (set) Token: 0x060005F2 RID: 1522 RVA: 0x00076229 File Offset: 0x00074429
			public string JiLiang { get; set; }

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00076232 File Offset: 0x00074432
			// (set) Token: 0x060005F4 RID: 1524 RVA: 0x0007623A File Offset: 0x0007443A
			public string GoodsCount { get; set; }

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00076243 File Offset: 0x00074443
			// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0007624B File Offset: 0x0007444B
			public string GoodPrice { get; set; }

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00076254 File Offset: 0x00074454
			// (set) Token: 0x060005F8 RID: 1528 RVA: 0x0007625C File Offset: 0x0007445C
			public string State { get; set; }

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00076265 File Offset: 0x00074465
			// (set) Token: 0x060005FA RID: 1530 RVA: 0x0007626D File Offset: 0x0007446D
			public string Beizhu { get; set; }

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060005FB RID: 1531 RVA: 0x00076276 File Offset: 0x00074476
			// (set) Token: 0x060005FC RID: 1532 RVA: 0x0007627E File Offset: 0x0007447E
			public string UserId { get; set; }
		}

		// Token: 0x020000FF RID: 255
		public class GoodsList
		{
			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060005FE RID: 1534 RVA: 0x0007628F File Offset: 0x0007448F
			// (set) Token: 0x060005FF RID: 1535 RVA: 0x00076297 File Offset: 0x00074497
			public IList<Goods.GoodsModel> GoodsInfo { get; set; }

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000600 RID: 1536 RVA: 0x000762A0 File Offset: 0x000744A0
			// (set) Token: 0x06000601 RID: 1537 RVA: 0x000762A8 File Offset: 0x000744A8
			public int totalPages { get; set; }

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000602 RID: 1538 RVA: 0x000762B1 File Offset: 0x000744B1
			// (set) Token: 0x06000603 RID: 1539 RVA: 0x000762B9 File Offset: 0x000744B9
			public int totalCount { get; set; }
		}

		// Token: 0x02000100 RID: 256
		public class GoodsRepairInfo
		{
			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000605 RID: 1541 RVA: 0x000762CA File Offset: 0x000744CA
			// (set) Token: 0x06000606 RID: 1542 RVA: 0x000762D2 File Offset: 0x000744D2
			public string RepairID { get; set; }

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000607 RID: 1543 RVA: 0x000762DB File Offset: 0x000744DB
			// (set) Token: 0x06000608 RID: 1544 RVA: 0x000762E3 File Offset: 0x000744E3
			public string UserName { get; set; }

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000609 RID: 1545 RVA: 0x000762EC File Offset: 0x000744EC
			// (set) Token: 0x0600060A RID: 1546 RVA: 0x000762F4 File Offset: 0x000744F4
			public string RepairWuPin { get; set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600060B RID: 1547 RVA: 0x000762FD File Offset: 0x000744FD
			// (set) Token: 0x0600060C RID: 1548 RVA: 0x00076305 File Offset: 0x00074505
			public string Status { get; set; }

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x0600060D RID: 1549 RVA: 0x0007630E File Offset: 0x0007450E
			// (set) Token: 0x0600060E RID: 1550 RVA: 0x00076316 File Offset: 0x00074516
			public string StatusCode { get; set; }

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600060F RID: 1551 RVA: 0x0007631F File Offset: 0x0007451F
			// (set) Token: 0x06000610 RID: 1552 RVA: 0x00076327 File Offset: 0x00074527
			public string RepairTime { get; set; }

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x06000611 RID: 1553 RVA: 0x00076330 File Offset: 0x00074530
			// (set) Token: 0x06000612 RID: 1554 RVA: 0x00076338 File Offset: 0x00074538
			public string MaintenanceName { get; set; }

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000613 RID: 1555 RVA: 0x00076341 File Offset: 0x00074541
			// (set) Token: 0x06000614 RID: 1556 RVA: 0x00076349 File Offset: 0x00074549
			public string MaintenancePhone { get; set; }

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000615 RID: 1557 RVA: 0x00076352 File Offset: 0x00074552
			// (set) Token: 0x06000616 RID: 1558 RVA: 0x0007635A File Offset: 0x0007455A
			public string Place { get; set; }

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000617 RID: 1559 RVA: 0x00076363 File Offset: 0x00074563
			// (set) Token: 0x06000618 RID: 1560 RVA: 0x0007636B File Offset: 0x0007456B
			public string CreatorUserId { get; set; }

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000619 RID: 1561 RVA: 0x00076374 File Offset: 0x00074574
			// (set) Token: 0x0600061A RID: 1562 RVA: 0x0007637C File Offset: 0x0007457C
			public string StyleId { get; set; }

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x0600061B RID: 1563 RVA: 0x00076385 File Offset: 0x00074585
			// (set) Token: 0x0600061C RID: 1564 RVA: 0x0007638D File Offset: 0x0007458D
			public string MaintenanceDate { get; set; }

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x00076396 File Offset: 0x00074596
			// (set) Token: 0x0600061E RID: 1566 RVA: 0x0007639E File Offset: 0x0007459E
			public string ConfirmMaintenanceTime { get; set; }
		}

		// Token: 0x02000101 RID: 257
		public class GoodsRepairList
		{
			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000620 RID: 1568 RVA: 0x000763AF File Offset: 0x000745AF
			// (set) Token: 0x06000621 RID: 1569 RVA: 0x000763B7 File Offset: 0x000745B7
			public IList<Goods.GoodsRepairInfo> GoodsRepairInfoList { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06000622 RID: 1570 RVA: 0x000763C0 File Offset: 0x000745C0
			// (set) Token: 0x06000623 RID: 1571 RVA: 0x000763C8 File Offset: 0x000745C8
			public int totalPages { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000624 RID: 1572 RVA: 0x000763D1 File Offset: 0x000745D1
			// (set) Token: 0x06000625 RID: 1573 RVA: 0x000763D9 File Offset: 0x000745D9
			public int totalCount { get; set; }
		}

		// Token: 0x02000102 RID: 258
		public class GoodsRepairModel
		{
			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x06000627 RID: 1575 RVA: 0x000763EA File Offset: 0x000745EA
			// (set) Token: 0x06000628 RID: 1576 RVA: 0x000763F2 File Offset: 0x000745F2
			public string ID { get; set; }

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000629 RID: 1577 RVA: 0x000763FB File Offset: 0x000745FB
			// (set) Token: 0x0600062A RID: 1578 RVA: 0x00076403 File Offset: 0x00074603
			public string No { get; set; }

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x0600062B RID: 1579 RVA: 0x0007640C File Offset: 0x0007460C
			// (set) Token: 0x0600062C RID: 1580 RVA: 0x00076414 File Offset: 0x00074614
			public string RepairName { get; set; }

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x0600062D RID: 1581 RVA: 0x0007641D File Offset: 0x0007461D
			// (set) Token: 0x0600062E RID: 1582 RVA: 0x00076425 File Offset: 0x00074625
			public string BxDate { get; set; }

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x0600062F RID: 1583 RVA: 0x0007642E File Offset: 0x0007462E
			// (set) Token: 0x06000630 RID: 1584 RVA: 0x00076436 File Offset: 0x00074636
			public string UserName { get; set; }

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000631 RID: 1585 RVA: 0x0007643F File Offset: 0x0007463F
			// (set) Token: 0x06000632 RID: 1586 RVA: 0x00076447 File Offset: 0x00074647
			public string DeptName { get; set; }

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06000633 RID: 1587 RVA: 0x00076450 File Offset: 0x00074650
			// (set) Token: 0x06000634 RID: 1588 RVA: 0x00076458 File Offset: 0x00074658
			public string JihuaDate { get; set; }

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000635 RID: 1589 RVA: 0x00076461 File Offset: 0x00074661
			// (set) Token: 0x06000636 RID: 1590 RVA: 0x00076469 File Offset: 0x00074669
			public string Remark { get; set; }

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000637 RID: 1591 RVA: 0x00076472 File Offset: 0x00074672
			// (set) Token: 0x06000638 RID: 1592 RVA: 0x0007647A File Offset: 0x0007467A
			public string CheckUser { get; set; }

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000639 RID: 1593 RVA: 0x00076483 File Offset: 0x00074683
			// (set) Token: 0x0600063A RID: 1594 RVA: 0x0007648B File Offset: 0x0007468B
			public string WuPin { get; set; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x0600063B RID: 1595 RVA: 0x00076494 File Offset: 0x00074694
			// (set) Token: 0x0600063C RID: 1596 RVA: 0x0007649C File Offset: 0x0007469C
			public string UserId { get; set; }

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x0600063D RID: 1597 RVA: 0x000764A5 File Offset: 0x000746A5
			// (set) Token: 0x0600063E RID: 1598 RVA: 0x000764AD File Offset: 0x000746AD
			public string Place { get; set; }
		}
	}
}
