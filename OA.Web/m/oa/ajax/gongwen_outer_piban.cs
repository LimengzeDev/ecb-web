using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000017 RID: 23
	public class gongwen_outer_piban : IHttpHandler
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x00013324 File Offset: 0x00011524
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getmodel")
				{
					this.GetGongwenOuterModel(context);
					return;
				}
				if (!(a == "piban"))
				{
					return;
				}
				this.GongwenPiBan(context);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00013374 File Offset: 0x00011574
		private void GetGongwenOuterModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					dictionary2.Add("id", id.ToString());
					dictionary2.Add("title", YunEdu.Common.StringHelper.ToHtml(model.Title));
					dictionary2.Add("no", YunEdu.Common.StringHelper.ToHtml(model.ReciveNo));
					dictionary2.Add("unit", YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit));
					dictionary2.Add("mark", YunEdu.Common.StringHelper.ToHtml(model.Mark));
					dictionary2["niban"] = "";
					List<OA.Model.OA_GongWen_Outer_View> viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan);
					if (viewers.Count > 0)
					{
						dictionary2["niban"] = viewers[0].Mark;
					}
					dictionary2["yueshi"] = "";
					dictionary2["yueshiReadOnly"] = "0";
					List<OA.Model.OA_GongWen_Outer_View> viewers2 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi);
					if (viewers2.Count > 0)
					{
						dictionary2["yueshi"] = viewers2[0].JZMark;
						dictionary2["yueshiReadOnly"] = "1";
					}
					OA.Model.OA_GongWen_Outer_View viewers3 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan, new Guid(this._ac.UserId));
					if (viewers3 != null && viewers3.IsRead == 1)
					{
						dictionary["IsRead"] = "1";
					}
					else
					{
						dictionary["IsRead"] = "0";
					}
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + model.Id + "'");
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Outer_Files oa_GongWen_Outer_Files = this.bll_gongwen_file.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Outer_Files.FileName,
								Path = oa_GongWen_Outer_Files.FilePath,
								Format = oa_GongWen_Outer_Files.FilePath.Substring(oa_GongWen_Outer_Files.FilePath.LastIndexOf('.'))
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

		// Token: 0x060000AB RID: 171 RVA: 0x000136B0 File Offset: 0x000118B0
		private void GongwenPiBan(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag = false;
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null && model.Node == 3)
				{
					List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers(context, model);
					if (this._isExits)
					{
						dictionary["code"] = "3";
						dictionary["msg"] = string.Join(",", this._exitsList) + "已接收到办理此公文的通知，请不要重复通知！";
					}
					else
					{
						List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(model.Id, context);
						OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.PiBan, new Guid(this._ac.UserId));
						if (this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi).Count == 0)
						{
							viewers.JZMark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtYueShi"].Trim());
						}
						viewers.FJZMark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtPiBan"].Trim());
						viewers.IsRead = 1;
						viewers.UpdateTime = new DateTime?(DateTime.Now);
						if (this.bll_gongwen_out_view.GetPiBanNotWriteCount(model.Id, new Guid(this._ac.UserId)) == 0)
						{
							model.Node = 4;
						}
						flag = this.bll_gongwen_out.MoveNext(model, viewers, nextViewers, files);
						if (flag)
						{
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								string text2 = string.Empty;
								int num = 0;
								foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
								{
									num++;
									text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_Outer_View.Viewer) + "|";
									if (num % 100 == 0 || num == nextViewers.Count<OA.Model.OA_GongWen_Outer_View>())
									{
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										qyArticlesNews.title = "新的外部来文";
										qyArticlesNews.description = "新的外部来文\"" + model.Title + "\"，请办理！";
										qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
										qyArticlesNews.url = string.Concat(new object[]
										{
											"http://",
											context.Request.Url.Authority,
											"/m/oa/gongwen/gongwen_outer_banli_edit.html?category=yun&MenuId=",
											text,
											"&id=",
											model.Id,
											"&IsPush=1"
										});
										qyNewsMessage.news.articles.Add(qyArticlesNews);
										qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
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
					if (dictionary["msg"] == null || string.IsNullOrEmpty(dictionary["msg"].ToString()))
					{
						dictionary["msg"] = "保存失败！";
					}
				}
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "提交数据异常！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00013AEC File Offset: 0x00011CEC
		private List<OA.Model.OA_GongWen_Outer_View> GetNextViewers(HttpContext context, OA.Model.OA_GongWen_Outer model_gongwen_out)
		{
			string text = context.Request.Form["rUser"];
			List<OA.Model.OA_GongWen_Outer_View> list = new List<OA.Model.OA_GongWen_Outer_View>();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				YunEdu.BLL.aspnet_Membership aspnet_Membership = new YunEdu.BLL.aspnet_Membership();
				foreach (string g in array)
				{
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model_gongwen_out.Id, CommonEnum.OuterNode.ChengBan, new Guid(g));
					if (viewers != null)
					{
						this._isExits = true;
						this._exitsList.Add(new YunEdu.BLL.aspnet_Users().GetCName(viewers.Viewer));
					}
					else
					{
						YunEdu.Model.aspnet_Membership model = aspnet_Membership.GetModel(new Guid(g));
						list.Add(new OA.Model.OA_GongWen_Outer_View
						{
							Id = Guid.NewGuid(),
							Viewer = model.UserId,
							ColumnId = model.ColumnID,
							ColumnPath = model.ColumnPath,
							ViewerType = 4.ToString(),
							Node = 4,
							IsRead = 0,
							CreatTime = DateTime.Now,
							Creator = new Guid(this._ac.UserId)
						});
					}
				}
			}
			return list;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00013C44 File Offset: 0x00011E44
		private List<OA.Model.OA_GongWen_Outer_Files> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Outer_Files> list = new List<OA.Model.OA_GongWen_Outer_Files>();
			DataSet list2 = this.bll_gongwen_file.GetList("GongWenId='" + id + "'");
			if (list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Outer_Files item = this.bll_gongwen_file.DataRowToModel(row);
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
					list.Add(new OA.Model.OA_GongWen_Outer_Files
					{
						FileName = fileName,
						FilePath = text2,
						Node = 3,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00013DFC File Offset: 0x00011FFC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400007B RID: 123
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x0400007C RID: 124
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x0400007D RID: 125
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x0400007E RID: 126
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x0400007F RID: 127
		private bool _isExits;

		// Token: 0x04000080 RID: 128
		private List<string> _exitsList = new List<string>();
	}
}
