using System;
using System.Data;
using System.Web;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace.oa
{
	// Token: 0x0200020E RID: 526
	public class WeiXinApi : IHttpHandler
	{
		// Token: 0x06000F66 RID: 3942 RVA: 0x001430A0 File Offset: 0x001412A0
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.QueryString["type"] != null)
			{
				string text = context.Request.QueryString["type"];
				string a;
				if ((a = text) != null)
				{
					if (a == "GoodsRepair")
					{
						this.GoodsRepairApply(context);
						return;
					}
					if (a == "GoodsRepairCheck")
					{
						this.GoodsRepairCheck(context);
						return;
					}
					if (!(a == "GoodsFix"))
					{
						return;
					}
					this.GoodsRepairFix(context);
				}
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00143130 File Offset: 0x00141330
		private void GoodsRepairApply(HttpContext context)
		{
			int columnId = int.Parse(context.Request.QueryString["ColumnID"]);
			string str = context.Request.QueryString["BxUser"];
			string str2 = context.Request.QueryString["wupin"];
			string roleName = "oaSchoolAdmin";
			Guid applicationId = this.bll_application.GetApplicationId("OA");
			DataSet list = this.bllUser.GetList(applicationId, columnId, roleName);
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				string str3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text = string.Empty;
				int num = 0;
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					num++;
					text = text + dataRow["UserName"].ToString() + "|";
					if (num % 100 == 0 || num == list.Tables[0].Rows.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						text = text.Substring(0, text.Length - 1);
						qyArticlesNews.title = "物品维修申请";
						qyArticlesNews.description = str + "申请维修" + str2 + "，待审核！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str3;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = text;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						this._messageApi.SendMessage(qyNewsMessage);
						text = "";
					}
				}
			}
			string text2 = "{\"code\":\"ok\"}";
			string str4 = context.Request.QueryString["jsoncallback"];
			text2 = str4 + "(" + text2 + ")";
			context.Response.Write(text2);
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00143400 File Offset: 0x00141600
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
					qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str2;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage.touser = model.UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					this._messageApi.SendMessage(qyNewsMessage);
				}
				if (a == "true" && !string.IsNullOrEmpty(text))
				{
					Guid userId = new Guid(text);
					YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(userId);
					string str3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
					QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
					qyArticlesNews2.title = "新的物品维修";
					qyArticlesNews2.description = "有一个新的物品：" + str + "需要维修，请查看！";
					qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
					qyArticlesNews2.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str3;
					qyNewsMessage2.news.articles.Add(qyArticlesNews2);
					qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage2.touser = model2.UserName;
					qyNewsMessage2.toparty = null;
					qyNewsMessage2.totag = null;
					this._messageApi.SendMessage(qyNewsMessage2);
				}
			}
			string text2 = "{\"code\":\"ok\"}";
			string str4 = context.Request.QueryString["jsoncallback"];
			text2 = str4 + "(" + text2 + ")";
			context.Response.Write(text2);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x00143738 File Offset: 0x00141938
		private void GoodsRepairFix(HttpContext context)
		{
			string input = context.Request.QueryString["creator"];
			string text = context.Request.QueryString["wupin"];
			int columnId = int.Parse(context.Request.QueryString["columnId"]);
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
					qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
					qyNewsMessage.touser = model.UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					this._messageApi.SendMessage(qyNewsMessage);
				}
				string cname = this.bllUser.GetCName(empty);
				string roleName = "oaSchoolAdmin";
				Guid applicationId = this.bll_application.GetApplicationId("OA");
				DataSet list = this.bllUser.GetList(applicationId, columnId, roleName);
				if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
				{
					string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					string text2 = string.Empty;
					int num = 0;
					foreach (object obj in list.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num++;
						text2 = text2 + dataRow["UserName"].ToString() + "|";
						if (num % 100 == 0 || num == list.Tables[0].Rows.Count)
						{
							QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
							QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
							text2 = text2.Substring(0, text2.Length - 1);
							qyArticlesNews2.title = "物品维修申报结果";
							qyArticlesNews2.description = cname + "申请维修的" + text + "，维修员已经维修完成，请查看结果！";
							qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews2.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str2;
							qyNewsMessage2.news.articles.Add(qyArticlesNews2);
							qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
							qyNewsMessage2.touser = text2;
							qyNewsMessage2.toparty = null;
							qyNewsMessage2.totag = null;
							this._messageApi.SendMessage(qyNewsMessage2);
							text2 = "";
						}
					}
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00143B0C File Offset: 0x00141D0C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001F75 RID: 8053
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001F76 RID: 8054
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04001F77 RID: 8055
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04001F78 RID: 8056
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x0200020F RID: 527
		private class SendInfo
		{
			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x06000F6C RID: 3948 RVA: 0x00143B43 File Offset: 0x00141D43
			// (set) Token: 0x06000F6D RID: 3949 RVA: 0x00143B4B File Offset: 0x00141D4B
			public string BxUserId { get; set; }

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00143B54 File Offset: 0x00141D54
			// (set) Token: 0x06000F6F RID: 3951 RVA: 0x00143B5C File Offset: 0x00141D5C
			public string BxUserName { get; set; }

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00143B65 File Offset: 0x00141D65
			// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00143B6D File Offset: 0x00141D6D
			public string WuPin { get; set; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00143B76 File Offset: 0x00141D76
			// (set) Token: 0x06000F73 RID: 3955 RVA: 0x00143B7E File Offset: 0x00141D7E
			public int ColumnId { get; set; }
		}
	}
}
