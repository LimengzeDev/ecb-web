using System;
using System.Data;
using System.Web;
using OA.BLL;
using OA.Model;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Wechat.Web.InterFace.oa
{
	// Token: 0x0200003C RID: 60
	public class WeiXinApi : IHttpHandler
	{
		// Token: 0x06000171 RID: 369 RVA: 0x0001E898 File Offset: 0x0001CA98
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string text2 = text;
				if (text2 != null)
				{
					if (!(text2 == "GoodsRepair"))
					{
						if (!(text2 == "GoodsRepairCheck"))
						{
							if (text2 == "GoodsFix")
							{
								this.GoodsRepairFix(context);
							}
						}
						else
						{
							this.GoodsRepairCheck(context);
						}
					}
					else
					{
						this.GoodsRepairApply(context);
					}
				}
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0001E93C File Offset: 0x0001CB3C
		private void GoodsRepairApply(HttpContext context)
		{
			int num = int.Parse(context.Request.QueryString["ColumnID"]);
			string str = context.Request.QueryString["BxUser"];
			string str2 = context.Request.QueryString["wupin"];
			string value = context.Request.QueryString["StyleId"];
			string text = context.Request.QueryString["RepairId"];
			OA.Model.OA_Goods_RepairType model = this.bll_repairType.GetModel(Convert.ToInt32(value));
			string strWhere = "";
			if (model.StyleID.Value == 1)
			{
				strWhere = "o.Type=" + 12;
			}
			else if (model.StyleID.Value == 2)
			{
				strWhere = "o.Type=" + 22;
			}
			DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(strWhere);
			if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
			{
				string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text3 = string.Empty;
				int num2 = 0;
				foreach (object obj in listByUser.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num2++;
					text3 = text3 + dataRow["UserName"].ToString() + "|";
					if (num2 % 100 == 0 || num2 == listByUser.Tables[0].Rows.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						text3 = text3.Substring(0, text3.Length - 1);
						qyArticlesNews.title = "物品维修申请";
						qyArticlesNews.description = str + "申请维修" + str2 + "，待审核！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = string.Concat(new string[]
						{
							context.Request.Url.Authority,
							"/m/oa/goods/goods_repair_detail.html?category=oa&MenuId=",
							text2,
							"&id=",
							text
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = text3;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
						text3 = "";
					}
				}
			}
			string text4 = "{\"code\":\"ok\"}";
			string str3 = context.Request.QueryString["jsoncallback"];
			text4 = str3 + "(" + text4 + ")";
			context.Response.Write(text4);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0001ECF8 File Offset: 0x0001CEF8
		private void GoodsRepairCheck(HttpContext context)
		{
			string input = context.Request.QueryString["Creator"];
			string text = context.Request.QueryString["MaintenanceId"];
			string str = context.Request.QueryString["wupin"];
			string a = context.Request.QueryString["check"];
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
				if (model != null)
				{
					string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = "物品维修申报结果";
					if (a == "false")
					{
						qyArticlesNews.description = "您申请维修的" + str + "，管理员已经退回！";
					}
					else
					{
						qyArticlesNews.description = "您申请维修的" + str + "，管理员已经审核通过！";
					}
					qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
					qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str2;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage.touser = model.UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
				}
				if (a == "true" && !string.IsNullOrEmpty(text))
				{
					Guid userId = new Guid(text);
					YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(userId);
					string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = "新的物品维修";
					qyArticlesNews.description = "有一个新的物品：" + str + "需要维修，请查看！";
					qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
					qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str2;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage.touser = model2.UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
				}
			}
			string text2 = "{\"code\":\"ok\"}";
			string str3 = context.Request.QueryString["jsoncallback"];
			text2 = str3 + "(" + text2 + ")";
			context.Response.Write(text2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0001F06C File Offset: 0x0001D26C
		private void GoodsRepairFix(HttpContext context)
		{
			string input = context.Request.QueryString["creator"];
			string text = context.Request.QueryString["wupin"];
			string value = context.Request.QueryString["StyleId"];
			int num = int.Parse(context.Request.QueryString["columnId"]);
			Guid empty = Guid.Empty;
			if (Guid.TryParse(input, out empty))
			{
				YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
				if (model != null)
				{
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = "物品维修申报结果";
					qyArticlesNews.description = "您申请维修的" + text + "，维修员已经维修完成，请查看结果！";
					qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
					qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage.touser = model.UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
				}
				string cname = this.bllUser.GetCName(empty);
				OA.Model.OA_Goods_RepairType model2 = this.bll_repairType.GetModel(Convert.ToInt32(value));
				string strWhere = "";
				if (model2.StyleID.Value == 1)
				{
					strWhere = "o.Type=" + 12;
				}
				else if (model2.StyleID.Value == 2)
				{
					strWhere = "o.Type=" + 22;
				}
				DataSet listByUser = new OA.BLL.OA_Goods_UserConfig().GetListByUser(strWhere);
				if (listByUser != null && listByUser.Tables.Count > 0 && listByUser.Tables[0].Rows.Count > 0)
				{
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					string text2 = string.Empty;
					int num2 = 0;
					foreach (object obj in listByUser.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num2++;
						text2 = text2 + dataRow["UserName"].ToString() + "|";
						if (num2 % 100 == 0 || num2 == listByUser.Tables[0].Rows.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text2 = text2.Substring(0, text2.Length - 1);
							qyArticlesNews.title = "物品维修申报结果";
							qyArticlesNews.description = cname + "申请维修的" + text + "，维修员已经维修完成，请查看结果！";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
							qyNewsMessage.touser = text2;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
							text2 = "";
						}
					}
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0001F508 File Offset: 0x0001D708
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000101 RID: 257
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000102 RID: 258
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000103 RID: 259
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000104 RID: 260
		private OA.BLL.OA_Goods_RepairType bll_repairType = new OA.BLL.OA_Goods_RepairType();

		// Token: 0x04000105 RID: 261
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x0200003D RID: 61
		private class SendInfo
		{
			// Token: 0x1700003E RID: 62
			// (get) Token: 0x06000177 RID: 375 RVA: 0x0001F55C File Offset: 0x0001D75C
			// (set) Token: 0x06000178 RID: 376 RVA: 0x0001F573 File Offset: 0x0001D773
			public string BxUserId { get; set; }

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x06000179 RID: 377 RVA: 0x0001F57C File Offset: 0x0001D77C
			// (set) Token: 0x0600017A RID: 378 RVA: 0x0001F593 File Offset: 0x0001D793
			public string BxUserName { get; set; }

			// Token: 0x17000040 RID: 64
			// (get) Token: 0x0600017B RID: 379 RVA: 0x0001F59C File Offset: 0x0001D79C
			// (set) Token: 0x0600017C RID: 380 RVA: 0x0001F5B3 File Offset: 0x0001D7B3
			public string WuPin { get; set; }

			// Token: 0x17000041 RID: 65
			// (get) Token: 0x0600017D RID: 381 RVA: 0x0001F5BC File Offset: 0x0001D7BC
			// (set) Token: 0x0600017E RID: 382 RVA: 0x0001F5D3 File Offset: 0x0001D7D3
			public int ColumnId { get; set; }
		}
	}
}
