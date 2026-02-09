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
	// Token: 0x02000019 RID: 25
	public class gongwen_outer_yueshi : IHttpHandler
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x00014C6C File Offset: 0x00012E6C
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
				if (!(a == "yueshi"))
				{
					return;
				}
				this.GongwenYueShi(context);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00014CBC File Offset: 0x00012EBC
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
					OA.Model.OA_GongWen_Outer_View viewers2 = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi, new Guid(this._ac.UserId));
					if (viewers2 != null && viewers2.IsRead == 1)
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

		// Token: 0x060000BA RID: 186 RVA: 0x00014F94 File Offset: 0x00013194
		private void GongwenYueShi(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			bool flag = false;
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_Outer model = this.bll_gongwen_out.GetModel(id);
				if (model != null && model.Node == 2)
				{
					List<OA.Model.OA_GongWen_Outer_View> nextViewers = this.GetNextViewers(context);
					List<OA.Model.OA_GongWen_Outer_Files> files = this.GetFiles(model.Id, context);
					OA.Model.OA_GongWen_Outer_View viewers = this.bll_gongwen_out_view.GetViewers(model.Id, CommonEnum.OuterNode.YueShi, new Guid(this._ac.UserId));
					viewers.JZMark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtYueShi"].Trim());
					viewers.IsRead = 1;
					viewers.UpdateTime = new DateTime?(DateTime.Now);
					model.Node = 3;
					flag = this.bll_gongwen_out.MoveNext(model, viewers, nextViewers, files);
					if (flag)
					{
						try
						{
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
							YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
							string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_outer_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
							string str = string.Empty;
							int num = 0;
							foreach (OA.Model.OA_GongWen_Outer_View oa_GongWen_Outer_View in nextViewers)
							{
								num++;
								str = str + aspnet_Users.GetUserName(oa_GongWen_Outer_View.Viewer) + "|";
								if (num % 100 == 0 || num == nextViewers.Count<OA.Model.OA_GongWen_Outer_View>())
								{
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									qyArticlesNews.title = "新的外部来文";
									qyArticlesNews.description = "新的外部来文\"" + model.Title + "\"，请批办！";
									qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
									qyArticlesNews.url = string.Concat(new object[]
									{
										"http://",
										context.Request.Url.Authority,
										"/m/oa/gongwen/gongwen_outer_piban_edit.html?category=yun&MenuId=",
										text,
										"&id=",
										model.Id,
										"&IsPush=1"
									});
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId((AgentList)34, "");
									qyNewsMessage.touser = aspnet_Users.GetUserName(nextViewers.First<OA.Model.OA_GongWen_Outer_View>().Viewer);
									qyNewsMessage.toparty = null;
									qyNewsMessage.totag = null;
									qySendMessageApi.SendMessage(qyNewsMessage);
									str = "";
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
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00015318 File Offset: 0x00013518
		private List<OA.Model.OA_GongWen_Outer_View> GetNextViewers(HttpContext context)
		{
			string text = context.Request.Form["rUser"];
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
						ViewerType = 3.ToString(),
						Node = 3,
						IsRead = 0,
						CreatTime = DateTime.Now,
						Creator = new Guid(this._ac.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00015414 File Offset: 0x00013614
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
						Node = 2,
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000155CC File Offset: 0x000137CC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000086 RID: 134
		private OA.BLL.OA_GongWen_Outer bll_gongwen_out = new OA.BLL.OA_GongWen_Outer();

		// Token: 0x04000087 RID: 135
		private OA.BLL.OA_GongWen_Outer_View bll_gongwen_out_view = new OA.BLL.OA_GongWen_Outer_View();

		// Token: 0x04000088 RID: 136
		private OA.BLL.OA_GongWen_Outer_Files bll_gongwen_file = new OA.BLL.OA_GongWen_Outer_Files();

		// Token: 0x04000089 RID: 137
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
