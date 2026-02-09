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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000012 RID: 18
	public class gongwen_outer_niban : IHttpHandler
	{
		// Token: 0x06000081 RID: 129 RVA: 0x000107D0 File Offset: 0x0000E9D0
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
				if (!(a == "niban"))
				{
					return;
				}
				this.GongwenNiBan(context);
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00010820 File Offset: 0x0000EA20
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
					string[] viewersString = this.bll_gongwen_out_view.GetViewersString(model.Id, CommonEnum.OuterNode.PiBan);
					dictionary2.Add("checker", viewersString[1]);
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan, new Guid(this._ac.UserId));
					if (viewers != null && viewers.IsRead == 1)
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

		// Token: 0x06000083 RID: 131 RVA: 0x00010AD4 File Offset: 0x0000ECD4
		private void GongwenNiBan(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			string text = context.Request.Form["rbtSendType"];
			bool flag = false;
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				if (text.Equals("1") || text.Equals("2"))
				{
					OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
					if (model != null && model.Node == 1)
					{
						List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers(context);
						List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(model.Id, context);
						string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNiBan"].Trim());
						OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.NiBan, new Guid(this._ac.UserId));
						viewers.Mark = mark;
						viewers.IsRead = 1;
						viewers.UpdateTime = new DateTime?(DateTime.Now);
						model.Node = ((text == "1") ? 2 : 3);
						flag = true;
						flag = this.bll_gongwen_out.MoveNext(model, viewers, nextViewers, files);
						if (flag)
						{
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string description = string.Empty;
								string text2 = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								string url = string.Empty;
								if (text == "1")
								{
									description = "新的外部来文\"" + model.Title + "\"，请阅示！";
									url = string.Concat(new object[]
									{
										"http://",
										context.Request.Url.Authority,
										"/m/oa/gongwen/gongwen_outer_yueshi_edit.html?category=yun&MenuId=",
										text2,
										"&id=",
										model.Id,
										"&IsPush=1"
									});
								}
								else
								{
									description = "新的外部来文\"" + model.Title + "\"，请批办！";
									url = string.Concat(new object[]
									{
										"http://",
										context.Request.Url.Authority,
										"/m/oa/gongwen/gongwen_outer_piban_edit.html?category=yun&MenuId=",
										text2,
										"&id=",
										model.Id,
										"&IsPush=1"
									});
								}
								string text3 = string.Empty;
								int num = 0;
								foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
								{
									num++;
									text3 = text3 + aspnet_Users.GetUserName(oa_GongWen_Outer_View.Viewer) + "|";
									if (num % 100 == 0 || num == nextViewers.Count<OA.Model.OA_GongWen_Outer_View>())
									{
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										qyArticlesNews.title = "新的外部来文";
										qyArticlesNews.description = description;
										qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
										qyArticlesNews.url = url;
										qyNewsMessage.news.articles.Add(qyArticlesNews);
										qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
										qyNewsMessage.touser = text3;
										qyNewsMessage.toparty = null;
										qyNewsMessage.totag = null;
										qySendMessageApi.SendMessage(qyNewsMessage);
										text3 = "";
									}
								}
							}
							catch (Exception)
							{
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
				}
				else
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "提交数据异常！";
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00010F34 File Offset: 0x0000F134
		private List<OA.Model.OA_GongWen_Outer_View> GetNextViewers(HttpContext context)
		{
			string text = context.Request.Form["rUser"];
			string a = context.Request.Form["rbtSendType"];
			List<OA.Model.OA_GongWen_Outer_View> list = new List<OA.Model.OA_GongWen_Outer_View>();
			if (!string.IsNullOrEmpty(text))
			{
				foreach (string g in text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					list.Add(new OA.Model.OA_GongWen_Outer_View
					{
						Id = Guid.NewGuid(),
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath,
						Viewer = new Guid(g),
						ViewerType = ((a == "1") ? 2.ToString() : 3.ToString()),
						Node = ((a == "1") ? 2 : 3),
						IsRead = 0,
						CreatTime = DateTime.Now,
						Creator = new Guid(this._ac.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0001107C File Offset: 0x0000F27C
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
						Node = 1,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00011234 File Offset: 0x0000F434
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000067 RID: 103
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000068 RID: 104
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000069 RID: 105
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x0400006A RID: 106
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
