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
	// Token: 0x0200000B RID: 11
	public class gongwen_handle : IHttpHandler
	{
		// Token: 0x06000048 RID: 72 RVA: 0x0000B5AC File Offset: 0x000097AC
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
				if (!(a == "check"))
				{
					return;
				}
				this.GongwenCheck(context);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000B614 File Offset: 0x00009814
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
					dictionary["title"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveTitle);
					dictionary["no"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveNo);
					dictionary["recive_unit"] = YunEdu.Common.StringHelper.ToHtml(model.ReciveUnit);
					dictionary["content"] = model.GongWenConent;
					dictionary["NiBan"] = "";
					OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.nibanren, 1, model.Creator, "LevelIssued");
					if (model2 != null)
					{
						dictionary["NiBan"] = YunEdu.Common.StringHelper.ToHtml(model2.Mark);
					}
					OA.Model.OA_GongWen_View_Record model3 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.lingdao, 1, new Guid(this._ac.UserId), "1");
					if (model3 != null && model3.IsRead == 1)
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
						2.ToString(),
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

		// Token: 0x0600004A RID: 74 RVA: 0x0000B93C File Offset: 0x00009B3C
		protected void GongwenCheck(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.Form["id"], out guid))
			{
				string mark = YunEdu.Common.StringHelper.ToText(context.Request.Form["txtContent"].Trim());
				try
				{
					OA.Model.OA_GongWen_New model = this.bll_gongwen.GetModel(guid);
					if (model != null)
					{
						OA.Model.OA_GongWen_View_Record model2 = this.bll_view_record.GetModel(model.Id, CommonEnum.ViewerType.lingdao, 1, new Guid(this._ac.UserId), "1");
						if (model2 != null)
						{
							if (model2.IsRead == 0 && string.IsNullOrEmpty(model2.Mark))
							{
								model2.Mark = mark;
								model2.CheckResult = new int?(1);
								model2.IsRead = 1;
								model2.UpdateTime = new DateTime?(DateTime.Now);
								if (model.IssuedCode == Convert.ToInt32(CommonEnum.Issued.ToAudit).ToString())
								{
									model.IssuedCode = Convert.ToInt32(CommonEnum.Issued.ToBanLi).ToString();
									model.LevelIssued++;
								}
								List<OA.Model.OA_GongWen_View_Record> viewers = this.GetViewers(context);
								List<OA.Model.OA_GongWen_Files_New> files = this.GetFiles(model.Id, context);
								bool flag = this.bll_gongwen.UpdateIssuedGongWen(model, model2, viewers, files);
								if (flag)
								{
									OA.Model.OA_GongWen_Operations oa_GongWen_Operations = new OA.Model.OA_GongWen_Operations();
									oa_GongWen_Operations.Id = Guid.NewGuid();
									oa_GongWen_Operations.ColumnId = this._ac.modelAreaUser.ColumnID;
									oa_GongWen_Operations.ColumnPath = this._ac.modelAreaUser.ColumnPath;
									oa_GongWen_Operations.GongWenId = guid;
									oa_GongWen_Operations.KeyId = model2.Id.ToString();
									oa_GongWen_Operations.OperationCode = Convert.ToInt32(CommonEnum.OperationCode_issued.resevice).ToString();
									oa_GongWen_Operations.Issued = true;
									oa_GongWen_Operations.CreateTime = DateTime.Now;
									oa_GongWen_Operations.Creator = new Guid(this._ac.UserId);
									new OA.BLL.OA_GongWen_Operations().Add(oa_GongWen_Operations);
									try
									{
										QySendMessageApi qySendMessageApi = new QySendMessageApi();
										aspnet_Modules_m aspnet_Modules_m = new aspnet_Modules_m();
										YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
										string text = DESEncrypt.Encrypt(aspnet_Modules_m.GetList("ModuleUrl like '/m/oa/gongwen/gongwen_batchrun_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
										IEnumerable<OA.Model.OA_GongWen_View_Record> source = from n in viewers
										where n.ViewerType == 8.ToString()
										select n;
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										qyArticlesNews.title = "新公文批办";
										qyArticlesNews.description = "公文\"" + model.Title + "\"，请查收并批办！";
										qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
										qyArticlesNews.url = string.Concat(new object[]
										{
											"http://",
											context.Request.Url.Authority,
											"/m/oa/gongwen/gongwen_batchrun_edit.html?category=yun&MenuId=",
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
							dictionary["code"] = "0";
							dictionary["msg"] = "签收完成！";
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
					dictionary["msg"] = "签收失败！";
					goto IL_444;
				}
			}
			dictionary["code"] = "1";
			dictionary["msg"] = "获取信息失败！";
			IL_444:
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x0000BDD4 File Offset: 0x00009FD4
		private List<OA.Model.OA_GongWen_View_Record> GetViewers(HttpContext context)
		{
			string empty = string.Empty;
			List<OA.Model.OA_GongWen_View_Record> list = new List<OA.Model.OA_GongWen_View_Record>();
			string text = context.Request.Form["rRecivers"].Trim();
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(new OA.Model.OA_GongWen_View_Record
				{
					Id = Guid.NewGuid(),
					Viewer = new Guid(text),
					ViewerType = 8.ToString(),
					IsRead = 0,
					LevelIssued = 3,
					CreatTime = DateTime.Now,
					Creator = new Guid(this._ac.UserId),
					ColumnId = this._ac.modelAreaUser.ColumnID,
					ColumnPath = this._ac.modelAreaUser.ColumnPath
				});
			}
			return list;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		private List<OA.Model.OA_GongWen_Files_New> GetFiles(Guid id, HttpContext context)
		{
			List<OA.Model.OA_GongWen_Files_New> list = new List<OA.Model.OA_GongWen_Files_New>();
			DataSet list2 = this.bll_gongwen_file.GetList(string.Concat(new object[]
			{
				"GongWenId='",
				id,
				"'  and TypeCode='",
				2.ToString(),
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

		// Token: 0x0600004D RID: 77 RVA: 0x0000C094 File Offset: 0x0000A294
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
					new DataColumn("NiBan"),
					new DataColumn("PiBan"),
					new DataColumn("IssuedCodeName"),
					new DataColumn("CanEdit")
				});
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					Guid guid = new Guid(dataRow["Id"].ToString());
					string value = (dataRow["IssuedCode"] != null) ? dataRow["IssuedCode"].ToString() : "";
					dataRow["IssuedCodeName"] = CommonEnum.GetIssuedDescription(value);
					dataRow["CanEdit"] = "0";
					if (!this.bll_view_record.Exists(string.Concat(new object[]
					{
						"GongWenId='",
						guid,
						"' AND Viewer='",
						this._ac.UserId,
						"' AND ViewerType='",
						Convert.ToInt32(CommonEnum.ViewerType.lingdao),
						"' AND IsRead=1"
					})))
					{
						dataRow["CanEdit"] = "1";
					}
					dataRow["NiBan"] = this.bll_view_record.GetNameStringLast(guid, CommonEnum.ViewerType.nibanren, "LevelIssued");
					dataRow["PiBan"] = this.bll_view_record.GetNameStringLast(guid, CommonEnum.ViewerType.pibanren, "LevelIssued");
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["code"] = "0";
			dictionary["data"] = list.Tables[0];
			dictionary["totalPages"] = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600004E RID: 78 RVA: 0x0000C38C File Offset: 0x0000A58C
		private string GetWhere(HttpContext context)
		{
			string text = context.Request.QueryString["ddlStatus"];
			string text2 = context.Request.QueryString["txtKeyword"];
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"Id in (select GongWenId from OA_GongWen_View_Record where ViewerType='",
				Convert.ToInt32(CommonEnum.ViewerType.lingdao).ToString(),
				"' and Viewer='",
				this._ac.UserId,
				"')"
			}));
			if (text != "-1")
			{
				stringBuilder.Append(" and IssuedCode='" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "'");
			}
			if (!string.IsNullOrEmpty(text2.Trim()))
			{
				stringBuilder.AppendFormat(" and (a.ReciveTitle like '%{0}%' or a.ReciveNo like '%{0}%')", YunEdu.Common.DataSecurity.FilteSQLStrAll(text2.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000C468 File Offset: 0x0000A668
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000047 RID: 71
		private OA.BLL.OA_GongWen_New bll_gongwen = new OA.BLL.OA_GongWen_New();

		// Token: 0x04000048 RID: 72
		private OA.BLL.OA_GongWen_View_Record bll_view_record = new OA.BLL.OA_GongWen_View_Record();

		// Token: 0x04000049 RID: 73
		private OA.BLL.OA_GongWen_Files_New bll_gongwen_file = new OA.BLL.OA_GongWen_Files_New();

		// Token: 0x0400004A RID: 74
		private AdminCommonJC _ac = new AdminCommonJC();
	}
}
