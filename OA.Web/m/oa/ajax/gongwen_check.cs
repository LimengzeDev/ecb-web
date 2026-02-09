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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000009 RID: 9
	public class gongwen_check : IHttpHandler
	{
		// Token: 0x06000031 RID: 49 RVA: 0x0000879C File Offset: 0x0000699C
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
				if (a == "getlist")
				{
					this.GetList(context);
					return;
				}
				if (a == "check")
				{
					this.GongwenCheck(context);
					return;
				}
				if (!(a == "reject"))
				{
					return;
				}
				this.GongwenReject(context);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00008A4C File Offset: 0x00006C4C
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
					string[] viewerInfoStrLast = this.bll_view_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.zhusongren, true);
					dictionary["zhusong"] = viewerInfoStrLast[1];
					string[] viewerInfoStrLast2 = this.bll_view_record.GetViewerInfoStrLast(model.Id, CommonEnum.ViewerType.chaosongren, true);
					dictionary["chaosong"] = viewerInfoStrLast2[1];
					if (model.InsidenCode != Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString())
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
					DataSet list4 = this.bll_operations.GetList(0, string.Concat(new object[]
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

		// Token: 0x06000033 RID: 51 RVA: 0x0000907C File Offset: 0x0000727C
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
			string text = "OA_GongWen_New a left join aspnet_Membership b on a.Creator=b.UserId";
			string showField = "a.*,b.CName";
			string orderField = "a.CreateTime DESC";
			string where = this.GetWhere(context);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = YunEdu.Common.GetRecordByPageOrder.GetList(text, num, num2, showField, where, orderField, null);
			if (list != null && list.Tables[0].Rows.Count > 0)
			{
				list.Tables[0].Columns.AddRange(new DataColumn[]
				{
					new DataColumn("HeGao"),
					new DataColumn("QianFa"),
					new DataColumn("InsidenCodeName"),
					new DataColumn("CanCheck")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					string text2 = (dataRow["InsidenCode"] != null) ? dataRow["InsidenCode"].ToString() : "";
					dataRow["InsidenCodeName"] = CommonEnum.GetInsideDescription(text2);
					bool flag = false;
					if (dataRow["Issued"] != null && dataRow["Issued"].ToString() != "")
					{
						flag = (dataRow["Issued"].ToString() == "1" || dataRow["Issued"].ToString().ToLower() == "true");
					}
					dataRow["CanCheck"] = "0";
					if (!flag && text2 == 1.ToString())
					{
						OA.Model.OA_GongWen_View_Record viewer = this.bll_view_record.GetViewer(gongwenId, CommonEnum.ViewerType.hegaoren, true);
						if (viewer != null && viewer.Viewer.Equals(new Guid(this._ac.UserId)))
						{
							dataRow["CanCheck"] = "1";
						}
					}
					dataRow["HeGao"] = this.bll_view_record.GetViewerInfoStrLast(gongwenId, CommonEnum.ViewerType.hegaoren, true)[0];
					if (text2 == 4.ToString() || text2 == 5.ToString() || text2 == 3.ToString())
					{
						dataRow["QianFa"] = this.bll_view_record.GetViewerInfoStrLast(gongwenId, CommonEnum.ViewerType.qianfa, true)[0];
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000093FC File Offset: 0x000075FC
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder("a.ColumnID='" + this._ac.modelAreaUser.ColumnID + "'");
			stringBuilder.AppendFormat(" and Issued = '0' AND EXISTS(SELECT * FROM OA_GongWen_View_Record WHERE GongWenId = a.Id AND Viewer ='" + this._ac.UserId + "')  ", new object[0]);
			if (text != "-1")
			{
				stringBuilder.Append(" and InsidenCode='" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "'");
			}
			if (!string.IsNullOrEmpty(text2.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.Title like '%{0}%' or a.GongWenNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(text2.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00009524 File Offset: 0x00007724
		private void GongwenCheck(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtHeGaoContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(guid, CommonEnum.ViewerType.hegaoren, model.LevelInside, new Guid(this._ac.UserId), "LevelInside");
						if (model2 != null)
						{
							if (model2.IsRead == 0 && string.IsNullOrEmpty(model2.Mark))
							{
								model2.Mark = mark;
								model2.CheckResult = new int?(1);
								model2.IsRead = 1;
								model2.UpdateTime = new DateTime?(DateTime.Now);
								string text = context.Request.Form["hidIsQianFa"];
								if (text.Equals("1"))
								{
									model.InsidenCode = Convert.ToInt32(CommonEnum.Inside.ToQianFa).ToString();
								}
								else
								{
									model.InsidenCode = Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString();
								}
								model.LevelInside = Convert.ToInt32(model.LevelInside + 1);
								model.Num = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNum"].Trim());
								model.Proofing = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtProofing"].Trim());
								model.Range = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtRange"].Trim());
								List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
								List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
								bool flag = this.bll_gongwen.UpdateIssideGongWen(model, model2, viewers, files, true);
								if (flag)
								{
									OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
									oa_GongWen_Operations.Id = Guid.NewGuid();
									oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
									oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
									oa_GongWen_Operations.GongWenId = guid;
									oa_GongWen_Operations.KeyId = model2.Id.ToString();
									oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.auditpass).ToString();
									oa_GongWen_Operations.Issued = false;
									oa_GongWen_Operations.CreateTime = DateTime.Now;
									oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
									new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
									try
									{
										QySendMessageApi qySendMessageApi = new QySendMessageApi();
										aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
										YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
										string text2 = string.Empty;
										string url = string.Empty;
										string description = string.Empty;
										string title = string.Empty;
										OA.Model.OA_GongWen_View_Record oa_GongWen_View_Record = new OA.Model.OA_GongWen_View_Record();
										if (model.InsidenCode == Convert.ToInt32(CommonEnum.Inside.ToAudit).ToString())
										{
											text2 = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
											url = string.Concat(new object[]
											{
												"http://",
												context.Request.Url.Authority,
												"/m/oa/gongwen/gongwen_check_edit.html?category=yun&MenuId=",
												text2,
												"&id=",
												model.Id,
												"&IsPush=1"
											});
											oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 1.ToString());
											title = "公文审核";
											description = "您有新的公文\"" + model.Title + "\"需要审核！";
										}
										else
										{
											text2 = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_sign_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
											url = string.Concat(new object[]
											{
												"http://",
												context.Request.Url.Authority,
												"/m/oa/gongwen/gongwen_sign_edit.html?category=yun&MenuId=",
												text2,
												"&id=",
												model.Id,
												"&IsPush=1"
											});
											oa_GongWen_View_Record = viewers.Find((OA.Model.OA_GongWen_View_Record n) => n.ViewerType == 4.ToString());
											title = "公文签发";
											description = "您有新的公文\"" + model.Title + "\"请签发！";
										}
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										qyArticlesNews.title = title;
										qyArticlesNews.description = description;
										qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
										qyArticlesNews.url = url;
										qyNewsMessage.news.articles.Add(qyArticlesNews);
										qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
										qyNewsMessage.touser = aspnet_Users.GetUserName(oa_GongWen_View_Record.Viewer);
										qyNewsMessage.toparty = null;
										qyNewsMessage.totag = null;
										qySendMessageApi.SendMessage(qyNewsMessage);
									}
									catch (Exception)
									{
									}
								}
							}
							dictionary["code"] = "0";
							dictionary["msg"] = "审核成功！";
						}
						else
						{
							dictionary["code"] = "2";
							dictionary["msg"] = "获取信息失败！";
						}
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "获取信息失败！";
					}
					goto IL_606;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "审核失败！";
					goto IL_606;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_606:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00009B7C File Offset: 0x00007D7C
		private List<OA.Model.OA_GongWen_View_Record> GetViewers(HttpContext context)
		{
			string empty = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			string text = context.Request.Form["hidIsQianFa"];
			if (text.Equals("1"))
			{
				string text2 = context.Request.Form["rQianFa"];
				if (!string.IsNullOrEmpty(text2))
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(text2),
						ViewerType = 4.ToString(),
						IsRead = 0,
						Creator = new Guid(this._ac.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			else
			{
				string text3 = context.Request.Form["rHeGao"];
				if (!string.IsNullOrEmpty(text3))
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(text3),
						ViewerType = 1.ToString(),
						IsRead = 0,
						Creator = new Guid(this._ac.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			string text4 = context.Request.Form["rZhuSong"];
			if (!string.IsNullOrEmpty(text4))
			{
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Viewer = new Guid(text4),
					ViewerType = 2.ToString(),
					IsRead = 0,
					Creator = new Guid(this._ac.UserId),
					CreatTime = DateTime.Now
				});
			}
			string text5 = context.Request.Form["rChaoSong"];
			if (!string.IsNullOrEmpty(text5))
			{
				string[] array = text5.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string g in array)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(g),
						ViewerType = 3.ToString(),
						IsRead = 0,
						Creator = new Guid(this._ac.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			return list;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00009DD4 File Offset: 0x00007FD4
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

		// Token: 0x06000038 RID: 56 RVA: 0x00009F6C File Offset: 0x0000816C
		private void GongwenReject(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtHeGaoContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(guid, CommonEnum.ViewerType.hegaoren, model.LevelInside, new Guid(this._ac.UserId), "LevelInside");
						if (model2 != null && model2 != null)
						{
							model2.Mark = mark;
							model2.CheckResult = new int?(2);
							model2.IsRead = 1;
							model2.UpdateTime = new DateTime?(DateTime.Now);
							model.InsidenCode = Convert.ToInt32(CommonEnum.Inside.Reject).ToString();
							model.LevelInside = Convert.ToInt32(model.LevelInside + 1);
							model.Num = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNum"].Trim());
							model.Proofing = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtProofing"].Trim());
							model.Range = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtRange"].Trim());
							List<OA.Model.OA_GongWen_View_Record> viewers = new List<OA.Model.OA_GongWen_View_Record>();
							List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
							this.bll_gongwen.UpdateIssideGongWen(model, model2, viewers, files, true);
							OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
							oa_GongWen_Operations.Id = Guid.NewGuid();
							oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
							oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							oa_GongWen_Operations.GongWenId = guid;
							oa_GongWen_Operations.KeyId = model2.Id.ToString();
							oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.Reject).ToString();
							oa_GongWen_Operations.Issued = false;
							oa_GongWen_Operations.CreateTime = DateTime.Now;
							oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
							new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
							try
							{
								QySendMessageApi qySendMessageApi = new QySendMessageApi();
								aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
								YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
								string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "公文被驳回";
								qyArticlesNews.description = "核稿人" + aspnet_Users.GetCName(new Guid(this._ac.UserId)) + "驳回了你的公文！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
								qyArticlesNews.url = string.Concat(new object[]
								{
									"http://",
									context.Request.Url.Authority,
									"/m/oa/gongwen/gongwen_edit.html?category=yun&MenuId=",
									text,
									"&id=",
									model.Id,
									"&IsPush=1"
								});
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
								qyNewsMessage.touser = aspnet_Users.GetUserName(model.Creator);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage);
							}
							catch (Exception)
							{
							}
						}
						dictionary["code"] = "0";
						dictionary["msg"] = "驳回完成！";
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "驳回失败！";
					}
					goto IL_43B;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "驳回失败！";
					goto IL_43B;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_43B:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000A3FC File Offset: 0x000085FC
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000038 RID: 56
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000039 RID: 57
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x0400003A RID: 58
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400003B RID: 59
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x0400003C RID: 60
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x0400003D RID: 61
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
