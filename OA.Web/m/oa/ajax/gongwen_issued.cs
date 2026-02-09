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
	// Token: 0x0200000C RID: 12
	public class gongwen_issued : IHttpHandler
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0000C4A0 File Offset: 0x0000A6A0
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
				if (!(a == "issued"))
				{
					return;
				}
				this.GongwenIssued(context);
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000C4F0 File Offset: 0x0000A6F0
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
					if (model.Issued)
					{
						dictionary["IsRead"] = "1";
					}
					else
					{
						dictionary["IsRead"] = "0";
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
					List<object> list3 = new List<object>();
					DataSet list4 = this.bll_operation.GetList(0, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and Issued = 0 and  OperationCode <> ",
						5
					}), "CreateTime");
					if (list4 != null && list4.Tables.Count > 0)
					{
						foreach (object obj2 in list4.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							string mark = string.Empty;
							bool hasMark = false;
							OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(new Guid(dataRow["KeyId"].ToString()));
							if (model2 != null)
							{
								mark = model2.Mark;
								hasMark = true;
							}
							list3.Add(new
							{
								user = this.bll_users.GetCName(new Guid(dataRow["Creator"].ToString())),
								status = CommonEnum.GetInsideoper_Description(dataRow["OperationCode"].ToString()),
								mark = mark,
								time = DateTime.Parse(dataRow["CreateTime"].ToString()).ToString("yyyy-MM-dd HH:mm"),
								hasMark = hasMark
							});
						}
					}
					dictionary["inside"] = list3;
					List<object> list5 = new List<object>();
					DataSet list6 = this.bll_view_record.GetList(1, string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' and ViewerType=",
						5,
						" and LevelInside = (SELECT ISNULL(max(LevelInside),0) FROM OA_GongWen_View_Record where GongWenId='",
						model.Id,
						"' and ViewerType=",
						5,
						" ) AND IsRead = 1 "
					}), "UpdateTime");
					if (list6 != null && list6.Tables[0].Rows.Count > 0)
					{
						foreach (object obj3 in list6.Tables[0].Rows)
						{
							DataRow dataRow2 = (DataRow)obj3;
							list5.Add(new
							{
								user = this.bll_users.GetCName(new Guid(dataRow2["Viewer"].ToString())),
								status = CommonEnum.GetInsideoper_Description(5.ToString()),
								mark = dataRow2["Mark"].ToString(),
								time = DateTime.Parse(dataRow2["UpdateTime"].ToString()).ToString("yyyy-MM-dd HH:mm"),
								hasMark = true
							});
						}
					}
					dictionary["insideEnd"] = list5;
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

		// Token: 0x06000054 RID: 84 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		private void GongwenIssued(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
				if (model != null)
				{
					if (!model.Issued)
					{
						this.SetData(context, model);
						List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
						List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
						model.IssuedCode = 2.ToString();
						model.LevelIssued = 2;
						bool flag = this.bll_gongwen.IssuedGongWen(model, viewers, files);
						if (flag)
						{
							OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
							oa_GongWen_Operations.Id = Guid.NewGuid();
							oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
							oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							oa_GongWen_Operations.GongWenId = model.Id;
							oa_GongWen_Operations.KeyId = viewers.Find((OA.Model.OA_GongWen_View_Record r) => r.ViewerType == 6.ToString()).Id.ToString();
							oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.issued).ToString();
							oa_GongWen_Operations.Issued = true;
							oa_GongWen_Operations.CreateTime = DateTime.Now;
							oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
							this.bll_operation.Add(oa_GongWen_Operations);
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								YunEdu.BLL.aspnet_Modules_m aspnet_Modules_m = new YunEdu.BLL.aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_handle_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								IEnumerable<OA.Model.OA_GongWen_View_Record> enumerable = from n in viewers
								where n.ViewerType == 7.ToString()
								select n;
								string text2 = string.Empty;
								int num = 0;
								foreach (OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record in enumerable)
								{
									num++;
									text2 = text2 + aspnet_Users.GetUserName(oa_GongWen_View_Record.Viewer) + "|";
									if (num % 100 == 0 || num == enumerable.Count<OA.Model.OA_GongWen_View_Record>())
									{
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										qyArticlesNews.title = "下发公文";
										qyArticlesNews.description = "公文\"" + model.Title + "\"已下发请签收！";
										qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
										qyArticlesNews.url = string.Concat(new object[]
										{
											"http://",
											context.Request.Url.Authority,
											"/m/oa/gongwen/gongwen_handle_edit.html?category=yun&MenuId=",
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
					}
					dictionary["code"] = "0";
					dictionary["msg"] = "下发成功！";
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

		// Token: 0x06000055 RID: 85 RVA: 0x0000CED8 File Offset: 0x0000B0D8
		private void SetData(HttpContext context, OA.Model.OA_GongWen_New model)
		{
			model.ReciveTitle = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtTitle"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveNo = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNo"].Trim().Replace("\n", "").Replace("\r", ""));
			model.ReciveUnit = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtUnit"].Trim().Replace("\n", "").Replace("\r", ""));
			model.DeliveryTime = new DateTime?(DateTime.Now);
			model.Issued = true;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000CFC8 File Offset: 0x0000B1C8
		private List<OA.Model.OA_GongWen_View_Record> GetViewers(HttpContext context)
		{
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			list.Add(new OA.Model.OA_GongWen_View_Record
			{
				Viewer = new Guid(this._ac.UserId),
				ViewerType = 6.ToString(),
				IsRead = 1,
				Mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtContent"]),
				UpdateTime = new DateTime?(DateTime.Now),
				LevelIssued = 1,
				CreatTime = DateTime.Now,
				Creator = new Guid(this._ac.UserId),
				ColumnId = this._ac.modelAreaUser.ColumnID,
				ColumnPath = this._ac.modelAreaUser.ColumnPath
			});
			string text = context.Request.Form["rRecivers"].Trim();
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
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = model.UserId,
						ColumnId = model.ColumnID,
						ColumnPath = model.ColumnPath,
						ViewerType = 7.ToString(),
						IsRead = 0,
						LevelIssued = 2,
						CreatTime = DateTime.Now,
						Creator = new Guid(this._ac.UserId)
					});
				}
			}
			return list;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000D19C File Offset: 0x0000B39C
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
					OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New = this.bll_gongwen_file.DataRowToModel(row);
					oa_GongWen_Files_New.TypeCode = 2.ToString();
					list.Add(oa_GongWen_Files_New);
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
						CreateUser = new Guid(this._ac.UserId),
						CreateTime = DateTime.Now,
						TypeCode = 2.ToString(),
						ColumnId = this._ac.modelAreaUser.ColumnID,
						ColumnPath = this._ac.modelAreaUser.ColumnPath
					});
				}
			}
			return list;
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000D39C File Offset: 0x0000B59C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400004C RID: 76
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x0400004D RID: 77
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400004E RID: 78
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400004F RID: 79
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x04000050 RID: 80
		private OA.BLL.OA_GongWen_Operations bll_operation = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x04000051 RID: 81
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
