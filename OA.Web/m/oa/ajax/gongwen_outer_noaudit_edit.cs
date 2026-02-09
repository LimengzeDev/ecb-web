using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using Newtonsoft.Json;
using OA.BLL;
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

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000013 RID: 19
	public class gongwen_outer_noaudit_edit : IHttpHandler
	{
		// Token: 0x06000088 RID: 136 RVA: 0x0001126C File Offset: 0x0000F46C
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "save")
				{
					this.SaveGongWenOuter(context);
					return;
				}
				if (!(a == "getmodel"))
				{
					return;
				}
				this.GetGongwenOuterModel(context);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000112BC File Offset: 0x0000F4BC
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("content", model.Content);
					dictionary2.Add("isNeedReceipt", model.IsNeedReceipt.ToString());
					dictionary2.Add("isAllowForwarding", model.IsAllowForwarding.ToString());
					string[] viewerInfoStr = this.bll_gongwen_out_view.GetViewerInfoStr(model.Id);
					dictionary2["rUser"] = viewerInfoStr[1];
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Outer_NoAudit_Files oa_GongWen_Outer_NoAudit_Files = this.bll_gongwen_file.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Outer_NoAudit_Files.FileName,
								Path = oa_GongWen_Outer_NoAudit_Files.FilePath,
								Format = oa_GongWen_Outer_NoAudit_Files.FilePath.Substring(oa_GongWen_Outer_NoAudit_Files.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list;
					dictionary["code"] = "0";
					dictionary["msg"] = dictionary2;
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

		// Token: 0x0600008A RID: 138 RVA: 0x00011548 File Offset: 0x0000F748
		private void SaveGongWenOuter(HttpContext context)
		{
			string text = context.Request.Form["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.EditGongWen(text, context);
				return;
			}
			this.AddGongWen(context);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00011584 File Offset: 0x0000F784
		private void AddGongWen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			OA.Model.OA_GongWen_Outer_NoAudit oa_GongWen_Outer_NoAudit = new OA.Model.OA_GongWen_Outer_NoAudit();
			this.SetData(context, oa_GongWen_Outer_NoAudit);
			if (!string.IsNullOrEmpty(oa_GongWen_Outer_NoAudit.ReciveNo) && this.bll_gongwen_out.Exists(Guid.Empty, oa_GongWen_Outer_NoAudit.ReciveNo, this._ac.modelAreaUser.ColumnID))
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "来文字号已存在！";
			}
			else
			{
				oa_GongWen_Outer_NoAudit.ColumnId = this._ac.modelAreaUser.ColumnID;
				oa_GongWen_Outer_NoAudit.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				oa_GongWen_Outer_NoAudit.Creator = new Guid(this._ac.UserId);
				oa_GongWen_Outer_NoAudit.CreateTime = DateTime.Now;
				List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers = this.GetViewers(context);
				List<OA.Model.OA_GongWen_Outer_NoAudit_Files> files = this.GetFiles(oa_GongWen_Outer_NoAudit.Id, context);
				bool flag = this.bll_gongwen_out.Add(oa_GongWen_Outer_NoAudit, viewers, files);
				if (flag)
				{
					this.SendMessage(context, oa_GongWen_Outer_NoAudit, viewers);
					dictionary["code"] = "0";
					dictionary["msg"] = "保存成功！";
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "保存失败！";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000116D4 File Offset: 0x0000F8D4
		private void EditGongWen(string gongwenId, HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			bool flag = false;
			OA.Model.OA_GongWen_Outer_NoAudit model = this.bll_gongwen_out.GetModel(new Guid(gongwenId));
			if (model != null)
			{
				this.SetData(context, model);
				if (!string.IsNullOrEmpty(model.ReciveNo) && this.bll_gongwen_out.Exists(model.Id, model.ReciveNo, this._ac.modelAreaUser.ColumnID))
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "来文字号已存在！";
				}
				else
				{
					List<OA.Model.OA_GongWen_Outer_NoAudit_View> viewers = this.GetViewers(context);
					List<OA.Model.OA_GongWen_Outer_NoAudit_Files> files = this.GetFiles(model.Id, context);
					flag = this.bll_gongwen_out.Update(model, viewers, files);
					if (flag)
					{
						this.SendMessage(context, model, viewers);
					}
				}
			}
			if (flag)
			{
				dictionary["code"] = "0";
				dictionary["msg"] = "保存成功！";
			}
			else
			{
				dictionary["code"] = "2";
				dictionary["msg"] = "保存失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000117EC File Offset: 0x0000F9EC
		private void SendMessage(HttpContext context, OA.Model.OA_GongWen_Outer_NoAudit model, List<OA.Model.OA_GongWen_Outer_NoAudit_View> users)
		{
			try
			{
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_noaudit_receive_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				string text2 = string.Empty;
				int num = 0;
				foreach (OA.Model.OA_GongWen_Outer_NoAudit_View oa_GongWen_Outer_NoAudit_View in users)
				{
					num++;
					text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_Outer_NoAudit_View.Viewer) + "|";
					if (num % 100 == 0 || num == users.Count<OA.Model.OA_GongWen_Outer_NoAudit_View>())
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "新的外部来文";
						qyArticlesNews.description = "新的外部来文\"" + model.Title + "\"，请签收！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/oa/gongwen/gongwen_outer_noaudit_receive.html?category=yun&MenuId=",
							text,
							"&id=",
							model.Id,
							"&IsPush=1"
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
						qyNewsMessage.touser = text2;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text2 = "";
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000119F8 File Offset: 0x0000FBF8
		private void SetData(HttpContext context, OA.Model.OA_GongWen_Outer_NoAudit model)
		{
			model.Title = StringHelper.ToText(context.Request.Form["txtTitle"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = StringHelper.ToText(context.Request.Form["txtNo"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveUnit = StringHelper.ToText(context.Request.Form["txtUnit"].Trim().Replace("\n", "").Replace("\r", ""));
			model.Content = context.Request.Form["txtContent"];
			if (context.Request.Form["hidIsNeedReceipt"] == "1")
			{
				model.IsNeedReceipt = 1;
			}
			if (context.Request.Form["hidIsAllowForward"] == "1")
			{
				model.IsAllowForwarding = 1;
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00011B3C File Offset: 0x0000FD3C
		private List<OA.Model.OA_GongWen_Outer_NoAudit_View> GetViewers(HttpContext context)
		{
			List<OA.Model.OA_GongWen_Outer_NoAudit_View> list = new List<OA.Model.OA_GongWen_Outer_NoAudit_View>();
			string text = context.Request.Form["rUser"].Trim();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				foreach (string g in array)
				{
					YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(g));
					list.Add(new OA.Model.OA_GongWen_Outer_NoAudit_View
					{
						ColumnId = model.ColumnID,
						ColumnPath = model.ColumnPath,
						Viewer = model.UserId,
						IsRead = 0,
						CreatTime = DateTime.Now,
						Creator = new Guid(this._ac.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00011C2C File Offset: 0x0000FE2C
		private List<OA.Model.OA_GongWen_Outer_NoAudit_Files> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Outer_NoAudit_Files> list = new List<OA.Model.OA_GongWen_Outer_NoAudit_Files>();
			DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + id + "'");
			if (list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Outer_NoAudit_Files item = this.bll_gongwen_file.DataRowToModel(row);
					list.Add(item);
				}
			}
			string text = context.Request.Form["hidImgList"];
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string text2 in text.Split(new char[]
				{
					'|'
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					string text3 = text2.Substring(text2.LastIndexOf('/') + 1);
					string fileName = text3.Substring(0, text3.LastIndexOf('.'));
					list.Add(new OA.Model.OA_GongWen_Outer_NoAudit_Files
					{
						FileName = fileName,
						FilePath = text2,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00011DDC File Offset: 0x0000FFDC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006B RID: 107
		private OA.BLL.OA_GongWen_Outer_NoAudit bll_gongwen_out = new OA.BLL.OA_GongWen_Outer_NoAudit();

		// Token: 0x0400006C RID: 108
		private OA.BLL.OA_GongWen_Outer_NoAudit_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_NoAudit_View();

		// Token: 0x0400006D RID: 109
		private OA.BLL.OA_GongWen_Outer_NoAudit_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_NoAudit_Files();

		// Token: 0x0400006E RID: 110
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
