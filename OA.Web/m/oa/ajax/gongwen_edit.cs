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
	// Token: 0x0200000A RID: 10
	public class gongwen_edit : IHttpHandler
	{
		// Token: 0x0600003D RID: 61 RVA: 0x0000A458 File Offset: 0x00008658
		public void ProcessRequest(HttpContext context)
		{
			string a;
			if ((a = context.Request.QueryString["action"]) != null)
			{
				if (a == "getmodel")
				{
					this.GetGongwenModel(context);
					return;
				}
				if (a == "add")
				{
					this.AddGongwen(context);
					return;
				}
				if (!(a == "edit"))
				{
					return;
				}
				this.EditGongwen(context);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000A4C0 File Offset: 0x000086C0
		private void GetGongwenModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid id;
			if (Guid.TryParse(context.Request.QueryString["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					dictionary["code"] = "0";
					dictionary["id"] = model.Id.ToString();
					dictionary["title"] = YunEdu.Common.StringHelper.ToHtml(model.Title);
					dictionary["no"] = YunEdu.Common.StringHelper.ToHtml(model.GongWenNo);
					dictionary["service_unit"] = YunEdu.Common.StringHelper.ToHtml(model.ServiceUnit);
					dictionary["range"] = YunEdu.Common.StringHelper.ToHtml(model.Range);
					dictionary["proofing"] = YunEdu.Common.StringHelper.ToHtml(model.Proofing);
					dictionary["num"] = YunEdu.Common.StringHelper.ToHtml(model.Num);
					dictionary["content"] = model.GongWenConent;
					string[] viewerInfoStrLast = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.hegaoren, true);
					dictionary["hegao"] = viewerInfoStrLast[1];
					string[] viewerInfoStrLast2 = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.zhusongren, true);
					dictionary["zhusong"] = viewerInfoStrLast2[1];
					string[] viewerInfoStrLast3 = this.bll_viewer.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.chaosongren, true);
					dictionary["chaosong"] = viewerInfoStrLast3[1];
					if (model.InsidenCode == Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString())
					{
						if (model.LevelInside > 1)
						{
							dictionary["IsRead"] = "1";
						}
						else
						{
							dictionary["IsRead"] = "0";
						}
					}
					else
					{
						dictionary["IsRead"] = "1";
					}
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = this.bll_gongwen_file.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and TypeCode='",
						1.ToString(),
						"'"
					}), "CreateTime");
					if (list2.Tables[0].Rows.Count > 0)
					{
						foreach (object obj in list2.Tables[0].Rows)
						{
							DataRow row = (DataRow)obj;
							OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New = this.bll_gongwen_file.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Files_New.FileName,
								Path = oa_GongWen_Files_New.FilePath,
								Format = oa_GongWen_Files_New.FilePath.Substring(oa_GongWen_Files_New.FilePath.LastIndexOf('.'))
							});
						}
					}
					dictionary["files"] = list;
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

		// Token: 0x0600003F RID: 63 RVA: 0x0000A850 File Offset: 0x00008A50
		private void EditGongwen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					this.SetData(model, context);
					if (!string.IsNullOrEmpty(model.GongWenNo) && this.bll_gongwen.Exists(model.Id, model.GongWenNo, this._ac.modelAreaUser.ColumnID))
					{
						dictionary["code"] = "3";
						dictionary["msg"] = "文件号已存在！";
					}
					else
					{
						List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
						List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
						bool flag = false;
						if (model.InsidenCode == 1.ToString())
						{
							flag = this.bll_gongwen.UpdateGongWen(model, viewers, files, false);
						}
						else if (model.InsidenCode == 2.ToString())
						{
							model.InsidenCode = 1.ToString();
							model.LevelInside++;
							flag = this.bll_gongwen.UpdateGongWen(model, viewers, files, true);
							if (flag)
							{
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = model.Id;
								oa_GongWen_Operations.KeyId = model.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.summit).ToString();
								oa_GongWen_Operations.Issued = false;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
								this.bll_operation.Add(oa_GongWen_Operations);
								try
								{
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
									YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
									string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
									IEnumerable<OA.Model.OA_GongWen_View_Record> source = from n in viewers
									where n.ViewerType == 1.ToString()
									select n;
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									qyArticlesNews.title = "公文审核";
									qyArticlesNews.description = aspnet_Users.GetCName(model.Creator) + "修改了公文\"" + model.Title + "\"，待审核！";
									qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/repair.png";
									qyArticlesNews.url = string.Concat(new object[]
									{
										"http://",
										context.Request.Url.Authority,
										"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
										text,
										"&id=",
										model.Id,
										"&IsPush=1"
									});
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
									qyNewsMessage.touser = aspnet_Users.GetUserName(source.First<OA.Model.OA_GongWen_View_Record>().Viewer);
									qyNewsMessage.toparty = null;
									qyNewsMessage.totag = null;
									qySendMessageApi.SendMessage(qyNewsMessage);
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
							dictionary["code"] = "4";
							dictionary["msg"] = "保存失败！";
						}
					}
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

		// Token: 0x06000040 RID: 64 RVA: 0x0000ACC8 File Offset: 0x00008EC8
		private void AddGongwen(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			OA.Model.OA_GongWen_New oa_GongWen_New = new OA.Model.OA_GongWen_New();
			this.SetData(oa_GongWen_New, context);
			if (!string.IsNullOrEmpty(oa_GongWen_New.GongWenNo) && this.bll_gongwen.Exists(Guid.Empty, oa_GongWen_New.GongWenNo, this._ac.modelAreaUser.ColumnID))
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "文件号已存在！";
			}
			else
			{
				oa_GongWen_New.ColumnId = this._ac.modelAreaUser.ColumnID;
				oa_GongWen_New.ColumnPath = this._ac.modelAreaUser.ColumnPath;
				oa_GongWen_New.InsidenCode = 1.ToString();
				oa_GongWen_New.Creator = new Guid(this._ac.UserId);
				oa_GongWen_New.CreateTime = DateTime.Now;
				oa_GongWen_New.LevelInside = 1;
				List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
				List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(oa_GongWen_New.Id, context);
				bool flag = this.bll_gongwen.Add(oa_GongWen_New, viewers, files);
				if (flag)
				{
					OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
					oa_GongWen_Operations.Id = Guid.NewGuid();
					oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
					oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					oa_GongWen_Operations.GongWenId = oa_GongWen_New.Id;
					oa_GongWen_Operations.KeyId = oa_GongWen_New.Id.ToString();
					oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.summit).ToString();
					oa_GongWen_Operations.Issued = false;
					oa_GongWen_Operations.CreateTime = DateTime.Now;
					oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
					this.bll_operation.Add(oa_GongWen_Operations);
					try
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
						YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
						string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						IEnumerable<OA.Model.OA_GongWen_View_Record> source = from n in viewers
						where n.ViewerType == 1.ToString()
						select n;
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "公文审核";
						qyArticlesNews.description = aspnet_Users.GetCName(oa_GongWen_New.Creator) + "添加新的公文\"" + oa_GongWen_New.Title + "\"，待审核！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
						qyArticlesNews.url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
							text,
							"&id=",
							oa_GongWen_New.Id,
							"&IsPush=1"
						});
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
						qyNewsMessage.touser = aspnet_Users.GetUserName(source.First<OA.Model.OA_GongWen_View_Record>().Viewer);
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
					}
					catch (Exception)
					{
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
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000B0A4 File Offset: 0x000092A4
		private void SetData(OA.Model.OA_GongWen_New model, HttpContext context)
		{
			model.Title = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtTitle"].Trim().Replace("\n", "").Replace("\r", ""));
			model.GongWenNo = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNo"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ServiceUnit = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtUnit"].Trim().Replace("\n", "").Replace("\r", ""));
			model.Range = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtRange"].Trim().Replace("\n", "").Replace("\r", ""));
			model.Proofing = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtProofing"].Trim().Replace("\n", "").Replace("\r", ""));
			model.Num = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNum"].Trim().Replace("\n", "").Replace("\r", ""));
			model.GongWenConent = context.Request.Form["txtContent"];
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000B260 File Offset: 0x00009460
		private List<OA.Model.OA_GongWen_View_Record> GetViewers(HttpContext context)
		{
			string empty = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			try
			{
				string text = context.Request.Form["rHeGao"];
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(text),
						ViewerType = 1.ToString(),
						IsRead = 0
					});
				}
				string text2 = context.Request.Form["rZhuSong"];
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(text2),
						ViewerType = 2.ToString(),
						IsRead = 0
					});
				}
				string text3 = context.Request.Form["rChaoSong"];
				if (!string.IsNullOrEmpty(text3))
				{
					string[] array = text3.Split(new char[]
					{
						','
					}, StringSplitOptions.RemoveEmptyEntries);
					foreach (string g in array)
					{
						list.Add(new OA.Model.OA_GongWen_View_Record
						{
							Viewer = new Guid(g),
							ViewerType = 3.ToString(),
							IsRead = 0
						});
					}
				}
			}
			catch (Exception)
			{
				list.Clear();
			}
			return list;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000B3D0 File Offset: 0x000095D0
		private List<OA.Model.OA_GongWen_Files_New> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			DataSet list2 = this.bll_gongwen_file.GetList(string.Concat(new object[]
			{
				"GongWenId='",
				id,
				"' and TypeCode='",
				1.ToString(),
				"'"
			}));
			if (list2.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in list2.Tables[0].Rows)
				{
					DataRow row = (DataRow)obj;
					OA.Model.OA_GongWen_Files_New item = this.bll_gongwen_file.DataRowToModel(row);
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
					list.Add(new OA.Model.OA_GongWen_Files_New
					{
						FileName = fileName,
						FilePath = text2,
						TypeCode = 1.ToString()
					});
				}
			}
			return list;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000044 RID: 68 RVA: 0x0000B568 File Offset: 0x00009768
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000040 RID: 64
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000041 RID: 65
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000042 RID: 66
		private OA.BLL.OA_GongWen_View_Record bll_viewer = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000043 RID: 67
		private OA.BLL.OA_GongWen_Operations bll_operation = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000044 RID: 68
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
