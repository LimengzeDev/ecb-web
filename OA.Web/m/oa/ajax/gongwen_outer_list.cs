using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000011 RID: 17
	public class gongwen_outer_list : IHttpHandler
	{
		// Token: 0x0600007A RID: 122 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getlist")
				{
					this.GetList(context);
					return;
				}
				if (a == "submit")
				{
					this.GongwenSubmit(context);
					return;
				}
				if (!(a == "guidang"))
				{
					return;
				}
				this.GongwenGuiDang(context);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000FE18 File Offset: 0x0000E018
		private void GetList(HttpContext context)
		{
			int num = 0;
			int num2 = 1;
			int.TryParse(context.Request.QueryString["pageSize"], out num);
			int.TryParse(context.Request.QueryString["pageIndex"], out num2);
			if (num == 0)
			{
				num = 5;
			}
			if (num2 == 0)
			{
				num2 = 1;
			}
			string text = "OA_GongWen_Outer a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere(context);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = YunEdu.Common.GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.AddRange(new DataColumn[]
				{
					new DataColumn("NodeName"),
					new DataColumn("IsCanSubmit"),
					new DataColumn("IsCanEdit"),
					new DataColumn("IsCanDelete"),
					new DataColumn("IsCanNiBan"),
					new DataColumn("IsCanYueShi"),
					new DataColumn("IsCanPiBan"),
					new DataColumn("IsCanChengBan"),
					new DataColumn("IsCanGuiDang")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					string text2 = dataRow["Node"].ToString();
					dataRow["NodeName"] = CommonEnum.GetOuterNodeDescription(text2);
					dataRow["IsCanSubmit"] = "0";
					dataRow["IsCanEdit"] = "0";
					dataRow["IsCanDelete"] = "0";
					dataRow["IsCanNiBan"] = "0";
					dataRow["IsCanYueShi"] = "0";
					dataRow["IsCanPiBan"] = "0";
					dataRow["IsCanChengBan"] = "0";
					dataRow["IsCanGuiDang"] = "0";
					if (text2 == 0.ToString())
					{
						if (new Guid(dataRow["Creator"].ToString()).Equals(new Guid(this._ac.UserId)))
						{
							dataRow["IsCanSubmit"] = "1";
							dataRow["IsCanEdit"] = "1";
							dataRow["IsCanDelete"] = "1";
						}
					}
					else if (text2 == 5.ToString())
					{
						if (new Guid(dataRow["Creator"].ToString()).Equals(new Guid(this._ac.UserId)))
						{
							dataRow["IsCanGuiDang"] = "1";
						}
					}
					else if (text2 == 1.ToString())
					{
						OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.NiBan, new Guid(this._ac.UserId));
						if (viewers != null && string.IsNullOrEmpty(viewers.Mark))
						{
							dataRow["IsCanNiBan"] = "1";
						}
					}
					else if (text2 == 2.ToString())
					{
						OA.Model.OA_GongWen_Outer_View viewers2 = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.YueShi, new Guid(this._ac.UserId));
						if (viewers2 != null && string.IsNullOrEmpty(viewers2.JZMark))
						{
							dataRow["IsCanYueShi"] = "1";
						}
					}
					else if (text2 == 3.ToString())
					{
						OA.Model.OA_GongWen_Outer_View viewers3 = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.PiBan, new Guid(this._ac.UserId));
						if (viewers3 != null && string.IsNullOrEmpty(viewers3.FJZMark))
						{
							dataRow["IsCanPiBan"] = "1";
						}
					}
					else if (text2 == 4.ToString())
					{
						OA.Model.OA_GongWen_Outer_View viewers4 = this.bll_gongwen_out_view.GetViewers(gongwenId, CommonEnum.OuterNode.ChengBan, new Guid(this._ac.UserId));
						if (viewers4 != null && string.IsNullOrEmpty(viewers4.Mark))
						{
							dataRow["IsCanChengBan"] = "1";
						}
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00010348 File Offset: 0x0000E548
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtBegin"];
			string text3 = context.Request.QueryString["txtEnd"];
			string text4 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" (a.Creator='{0}' or (a.Id in (SELECT GongWenId FROM dbo.OA_GongWen_Outer_View WHERE Viewer='{0}') and a.Node>0))", new Guid(this._ac.UserId));
			if (text != "-1")
			{
				stringBuilder.Append(" and a.Node=" + int.Parse(text));
			}
			if (!string.IsNullOrEmpty(text4))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.ReciveNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(text4));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00010420 File Offset: 0x0000E620
		private void GongwenSubmit(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					model.Node = 1;
					this.bll_gongwen_out.Update(model);
					dictionary["code"] = "0";
					dictionary["msg"] = "提交成功！";
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						OA.BLL.OA_GongWen_Outer_View oa_GongWen_Outer_View = new OA.BLL.OA_GongWen_Outer_View();
						List<OA.Model.OA_GongWen_Outer_View> viewers = oa_GongWen_Outer_View.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "新的外部来文";
						qyArticlesNews.description = aspnet_Users.GetCName(model.Creator) + "添加新的外部来文\"" + model.Title + "\"，待拟办！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/oa/gongwen/gongwen_outer_niban_edit.html?category=yun&MenuId=",
							text,
							"&id=",
							model.Id,
							"&IsPush=1"
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
						qyNewsMessage.touser = aspnet_Users.GetUserName(viewers.First<OA.Model.OA_GongWen_Outer_View>().Viewer);
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
					}
					catch (Exception)
					{
					}
					dictionary["status"] = CommonEnum.GetOuterNodeDescription(model.Node.ToString());
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000106B8 File Offset: 0x0000E8B8
		private void GongwenGuiDang(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					model.Node = 6;
					this.bll_gongwen_out.Update(model);
					dictionary["code"] = "0";
					dictionary["msg"] = "归档成功！";
					dictionary["status"] = CommonEnum.GetOuterNodeDescription(model.Node.ToString());
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "获取信息失败！";
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "获取信息失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000107A3 File Offset: 0x0000E9A3
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000064 RID: 100
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000065 RID: 101
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000066 RID: 102
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
