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
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.m.oa.ajax
{
	// Token: 0x0200000E RID: 14
	public class gongwen_office_check : IHttpHandler
	{
		// Token: 0x06000062 RID: 98 RVA: 0x0000DBAC File Offset: 0x0000BDAC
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
				if (!(a == "officeCheck"))
				{
					return;
				}
				this.GongwenOfficeCheck(context);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000DC14 File Offset: 0x0000BE14
		private void GetGongwenModel(HttpContext context)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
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
					dictionary["lingdao"] = this.bll_view_record.GetViewerInfoStrLast(guid, CommonEnum.ViewerType.bangongshi, true)[0];
					dictionary["zhusong"] = this.bll_view_record.GetViewerInfoStrLast(guid, CommonEnum.ViewerType.zhusongren, true)[0];
					dictionary["chaosong"] = this.bll_view_record.GetViewerInfoStrLast(guid, CommonEnum.ViewerType.chaosongren, true)[0];
					dictionary["content"] = model.GongWenConent;
					if (this.bll_view_record.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						model.Id,
						"' AND Viewer='",
						this._ac.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.bangongshi),
						"' AND IsRead=1"
					})))
					{
						dictionary["IsRead"] = "1";
					}
					else
					{
						dictionary["IsRead"] = "0";
					}
					OA.BLL.OA_GongWen_Files_New oa_GongWen_Files_New = new OA.BLL.OA_GongWen_Files_New();
					List<OA_UploadFile_Info> list = new List<OA_UploadFile_Info>();
					DataSet list2 = oa_GongWen_Files_New.GetList(0, string.Concat(new object[]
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
							OA.Model.OA_GongWen_Files_New oa_GongWen_Files_New2 = oa_GongWen_Files_New.DataRowToModel(row);
							list.Add(new OA_UploadFile_Info
							{
								Name = oa_GongWen_Files_New2.FileName,
								Path = oa_GongWen_Files_New2.FilePath,
								Format = oa_GongWen_Files_New2.FilePath.Substring(oa_GongWen_Files_New2.FilePath.LastIndexOf('.'))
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

		// Token: 0x06000064 RID: 100 RVA: 0x0000E29C File Offset: 0x0000C49C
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
					new DataColumn("CanEdit")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid gongwenId = new Guid(dataRow["Id"].ToString());
					string text2 = (dataRow["InsidenCode"] != null) ? dataRow["InsidenCode"].ToString() : "";
					dataRow["InsidenCodeName"] = CommonEnum.GetInsideDescription(text2);
					dataRow["CanEdit"] = "0";
					if (text2 == 4.ToString())
					{
						dataRow["CanEdit"] = "1";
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

		// Token: 0x06000065 RID: 101 RVA: 0x0000E560 File Offset: 0x0000C760
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.bangongshi).ToString(),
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

		// Token: 0x06000066 RID: 102 RVA: 0x0000E63C File Offset: 0x0000C83C
		private void GongwenOfficeCheck(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid id;
			if (Guid.TryParse(context.Request.Form["id"], out id))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtOfficeContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(id);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.bangongshi, model.LevelInside, new Guid(this._ac.UserId), "LevelInside");
						if (model2 != null)
						{
							string gongWenNo = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtNo"].Trim().Replace("\n", "").Replace("\r", ""));
							if (this.bll_gongwen.Exists(model.Id, gongWenNo, this._ac.modelAreaUser.ColumnID))
							{
								dictionary["code"] = "4";
								dictionary["msg"] = "文件号已存在！";
							}
							else
							{
								if (model2.IsRead == 0)
								{
									model2.Mark = mark;
									model2.CheckResult = new int?(1);
									model2.IsRead = 1;
									model2.IsOver = new int?(1);
									model2.UpdateTime = new DateTime?(DateTime.Now);
									this.bll_view_record.Update(model2);
									if (model.InsidenCode != Convert.ToInt32(CommonEnum.Inside.End).ToString())
									{
										model.GongWenNo = gongWenNo;
										model.InsidenCode = Convert.ToInt32(CommonEnum.Inside.End).ToString();
										this.bll_gongwen.Update(model);
										OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
										oa_GongWen_Operations.Id = Guid.NewGuid();
										oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
										oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
										oa_GongWen_Operations.GongWenId = model.Id;
										oa_GongWen_Operations.KeyId = model2.Id.ToString();
										oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_inside.qianfapass).ToString();
										oa_GongWen_Operations.Issued = false;
										oa_GongWen_Operations.CreateTime = DateTime.Now;
										oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
										new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
										try
										{
											QySendMessageApi qySendMessageApi = new QySendMessageApi();
											new aspnet_Modules_m();
											YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
											QyNewsMessage qyNewsMessage = new QyNewsMessage();
											QyArticlesNews qyArticlesNews = new QyArticlesNews();
											qyArticlesNews.title = "公文流转结束";
											qyArticlesNews.description = "你添加的公文\"" + model.Title + "\"已流转结束，请查看！";
											qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
											qyArticlesNews.url = string.Concat(new object[]
											{
												"http://",
												context.Request.Url.Authority,
												"/m/oa/gongwen/gongwen_view.html?category=yun&id=",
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
								}
								dictionary["code"] = "0";
								dictionary["msg"] = "保存成功！";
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
						dictionary["code"] = "2";
						dictionary["msg"] = "获取信息失败！";
					}
					goto IL_444;
				}
				catch (Exception)
				{
					dictionary["code"] = "3";
					dictionary["msg"] = "保存失败！";
					goto IL_444;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_444:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000EAD4 File Offset: 0x0000CCD4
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000ECC8 File Offset: 0x0000CEC8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000057 RID: 87
		private OA.BLL.aspnet_Users bll_users = new OA.BLL.aspnet_Users();

		// Token: 0x04000058 RID: 88
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000059 RID: 89
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x0400005A RID: 90
		private OA.BLL.OA_GongWen_Operations bll_operations = new OA.BLL.OA_GongWen_Operations();

		// Token: 0x0400005B RID: 91
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
