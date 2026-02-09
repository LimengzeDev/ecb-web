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
	// Token: 0x0200001A RID: 26
	public class gongwen_sign : IHttpHandler
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00015604 File Offset: 0x00013804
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
				if (a == "sign")
				{
					this.GongwenSign(context);
					return;
				}
				if (!(a == "reject"))
				{
					return;
				}
				this.GongwenReject(context);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00015680 File Offset: 0x00013880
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
					if (model.InsidenCode != Convert.ToInt32(CommonEnum.Inside.ToQianFa).ToString())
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

		// Token: 0x060000C1 RID: 193 RVA: 0x00015CB0 File Offset: 0x00013EB0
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
					new DataColumn("BanGonShi"),
					new DataColumn("InsidenCodeName"),
					new DataColumn("CanSign")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					string text2 = (dataRow["InsidenCode"] != null) ? dataRow["InsidenCode"].ToString() : "";
					dataRow["InsidenCodeName"] = CommonEnum.GetInsideDescription(text2);
					dataRow["CanSign"] = "0";
					if (text2 == 3.ToString())
					{
						dataRow["CanSign"] = "1";
					}
					dataRow["HeGao"] = this.bll_view_record.GetViewerInfoStrLast(gongwenId, CommonEnum.ViewerType.hegaoren, true)[0];
					dataRow["QianFa"] = this.bll_view_record.GetViewerInfoStrLast(gongwenId, CommonEnum.ViewerType.qianfa, true)[0];
					dataRow["BanGonShi"] = this.bll_view_record.GetViewerInfoStrLast(gongwenId, CommonEnum.ViewerType.bangongshi, true)[0];
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00015F74 File Offset: 0x00014174
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				" Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.qianfa).ToString(),
				"' and Viewer='",
				this._ac.UserId,
				"')"
			}));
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

		// Token: 0x060000C3 RID: 195 RVA: 0x00016050 File Offset: 0x00014250
		private void GongwenReject(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtSignContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.qianfa, model.LevelInside, new Guid(this._ac.UserId), "LevelInside");
						if (model2 != null)
						{
							if (model2.IsRead == 0)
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
							dictionary["msg"] = "获取信息失败！";
						}
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "获取信息失败！";
					}
					goto IL_467;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "驳回失败！";
					goto IL_467;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_467:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00016530 File Offset: 0x00014730
		private void GongwenSign(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtSignContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.qianfa, model.LevelInside, new Guid(this._ac.UserId), "LevelInside");
						if (model2 != null)
						{
							model2.Mark = mark;
							model2.CheckResult = new int?(1);
							model2.IsRead = 1;
							model2.UpdateTime = new DateTime?(DateTime.Now);
							model.InsidenCode = Convert.ToInt32(CommonEnum.Inside.LiuZhuan).ToString();
							model.LevelInside = Convert.ToInt32(model.LevelInside + 1);
							model.DeliveryTime = new DateTime?(DateTime.Now);
							List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
							List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
							bool flag = this.bll_gongwen.UpdateIssideGongWen(model, model2, viewers, files, false);
							if (flag)
							{
								OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
								oa_GongWen_Operations.Id = Guid.NewGuid();
								oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
								oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
								oa_GongWen_Operations.GongWenId = model.Id;
								oa_GongWen_Operations.KeyId = model2.Id.ToString();
								oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.Toqianfa).ToString();
								oa_GongWen_Operations.Issued = false;
								oa_GongWen_Operations.CreateTime = DateTime.Now;
								oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
								new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
								try
								{
									QySendMessageApi qySendMessageApi = new QySendMessageApi();
									aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
									YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
									string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_office_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
									IEnumerable<OA.Model.OA_GongWen_View_Record> enumerable = from n in viewers
									where n.ViewerType == 5.ToString()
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
											qyArticlesNews.title = "公文查阅";
											qyArticlesNews.description = "公文\"" + model.Title + "\"已签发请查阅！";
											qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
											qyArticlesNews.url = string.Concat(new object[]
											{
												"http://",
												context.Request.Url.Authority,
												"/m/oa/gongwen/gongwen_office_check_edit.html?category=yun&MenuId=",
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
						dictionary["msg"] = "签发成功！";
					}
					else
					{
						dictionary["code"] = "2";
						dictionary["msg"] = "获取信息失败！";
					}
					goto IL_46C;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "签发失败！";
					goto IL_46C;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_46C:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00016A08 File Offset: 0x00014C08
		private List<OA.Model.OA_GongWen_View_Record> GetViewers(HttpContext context)
		{
			string empty = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			string text = context.Request.Form["rRecivers"];
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string g in array)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(g),
						ViewerType = 5.ToString(),
						IsRead = 0,
						Creator = new Guid(this._ac.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			string text2 = context.Request.Form["rZhuSong"];
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Viewer = new Guid(text2),
					ViewerType = 2.ToString(),
					IsRead = 0,
					Creator = new Guid(this._ac.UserId),
					CreatTime = DateTime.Now
				});
			}
			string text3 = context.Request.Form["rChaoSong"];
			if (!string.IsNullOrEmpty(text3))
			{
				string[] array3 = text3.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				foreach (string g2 in array3)
				{
					list.Add(new OA.Model.OA_GongWen_View_Record
					{
						Viewer = new Guid(g2),
						ViewerType = 3.ToString(),
						IsRead = 0,
						Creator = new Guid(this._ac.UserId),
						CreatTime = DateTime.Now
					});
				}
			}
			return list;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00016BFC File Offset: 0x00014DFC
		private List<OA.Model.OA_GongWen_Files_New> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			DataSet list2 = this.bll_gongwen_file.GetList(string.Concat(new object[]
			{
				"GongWenId='",
				id,
				"'  and TypeCode='",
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
			return list;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00016CE4 File Offset: 0x00014EE4
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400008A RID: 138
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x0400008B RID: 139
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x0400008C RID: 140
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400008D RID: 141
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x0400008E RID: 142
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x0400008F RID: 143
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
