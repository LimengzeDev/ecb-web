using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using JsonHelper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.FlowManager.ajax
{
	// Token: 0x020000E9 RID: 233
	public class approve_record : IHttpHandler
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x0006A84C File Offset: 0x00068A4C
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.QueryString["action"];
			string key;
			switch (key = text)
			{
			case "save":
				this.ApproveSave(context);
				return;
			case "getRecord":
				this.GetApproveRecord(context);
				return;
			case "getapplyinfolist":
				this.getapplyinfolist(context);
				return;
			case "getchecklist":
				this.getchecklist(context);
				return;
			case "checksave":
				this.checksave(context);
				return;
			case "cehui":
				this.Revoke(context);
				break;

				return;
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0006A934 File Offset: 0x00068B34
		private void PushWithWechart(HttpContext context, string url, string title, string description, List<string> receivers)
		{
			try
			{
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				YunEdu.BLL.aspnet_Users aspnet_Users = new YunEdu.BLL.aspnet_Users();
				string text = string.Empty;
				int num = 0;
				foreach (string g in receivers)
				{
					num++;
					text = text + aspnet_Users.GetUserName(new Guid(g)) + "|";
					if (num % 100 == 0 || num == receivers.Count<string>())
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = title;
						qyArticlesNews.description = description;
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/gongwen.jpg";
						qyArticlesNews.url = url;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
						qyNewsMessage.touser = text;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text = "";
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0006AA8C File Offset: 0x00068C8C
		private void Revoke(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = context.Request.Form["id"];
			this.model_approveRecord = this.bll_approveRecord.GetModel(new Guid(text));
			if (this.model_approveRecord != null)
			{
				int recordCount = this.bll_checkrecord.GetRecordCount("CheckId='" + text + "'");
				if (recordCount > 0)
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "撤回失败，已在审核中！";
				}
				else
				{
					this.model_approveRecord.Status = 6.ToString();
					this.bll_approveRecord.Update(this.model_approveRecord);
					this.bll_checkusing.Deletebyapplyid(this.model_approveRecord.Id);
					dictionary["code"] = "0";
					dictionary["msg"] = "撤回成功！";
				}
			}
			else
			{
				dictionary["code"] = "2";
				dictionary["msg"] = "撤回失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0006ABAC File Offset: 0x00068DAC
		private void checksave(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = context.Request.Form["checkerid"];
			string text2 = context.Request.Form["id"];
			string text3 = context.Request.Form["reason"];
			string a = context.Request.Form["flag"];
			this.model_approveRecord = this.bll_approveRecord.GetModel(new Guid(text2));
			if (this.model_approveRecord != null)
			{
				int recordCount = this.bll_checkrecord.GetRecordCount(string.Concat(new string[]
				{
					" Lasteditor='",
					this.ac.UserId,
					"' and CheckId='",
					text2,
					"' and Flowcode ='",
					this.model_approveRecord.FlowCode,
					"' AND Checkresult = 1 "
				}));
				if (recordCount > 0)
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "你已经审核过了！";
					context.Response.Write(JsonConvert.SerializeObject(dictionary));
					return;
				}
				this.model_checkrecord = new OA.Model.OA_Flow_ApprovalRecord();
				this.model_checkrecord.CheckId = new Guid(text2);
				this.model_checkrecord.CheckTime = DateTime.Now;
				this.model_checkrecord.Lasteditor = new Guid(this.ac.UserId);
				this.model_checkrecord.Reason = text3.Trim();
				this.model_checkrecord.Flowcode = this.model_approveRecord.FlowCode;
				OA.Model.OA_Flow_Category modelByCode = this.bll_category.GetModelByCode(this.model_approveRecord.Applytype);
				if (a == "0")
				{
					this.model_checkrecord.Checkresult = true;
					this.model_checkrecord.Status = 4.ToString();
					bool flag = false;
					bool flag2 = true;
					List<string> list = new List<string>();
					OA.Model.OA_Flow model = new OA.BLL.OA_Flow().GetModel(this.model_approveRecord.FlowGroupId);
					if (model != null)
					{
						if (model.Mode == 0)
						{
							if (!string.IsNullOrEmpty(text))
							{
								this.model_approveRecord.FlowCode = (int.Parse(this.model_approveRecord.FlowCode) + 1).ToString();
								this.model_checkusing = new OA.Model.OA_Flow_InApproval();
								this.model_checkusing.Checktype = 1;
								this.model_checkusing.CheckUser = text;
								this.model_checkusing.FlowCode = this.model_approveRecord.FlowCode;
								this.model_checkusing.FlowGroupId = this.model_approveRecord.FlowGroupId;
								this.model_checkusing.LastEditor = new Guid(this.ac.UserId);
								this.model_checkusing.LastEditTime = DateTime.Now;
								this.model_checkusing.Title = "第" + this.ReturnStr(this.model_approveRecord.FlowCode) + "级审核";
								this.model_checkusing.Id = Guid.NewGuid();
								this.model_checkusing.applyId = new Guid(text2);
								this.bll_checkusing.Add(this.model_checkusing);
								list.Add(this.model_checkusing.LastEditor.ToString());
							}
							else
							{
								flag = true;
								this.model_approveRecord.Status = 4.ToString();
								list.Add(this.model_approveRecord.Appliler.ToString());
							}
						}
						else
						{
							DataTable dataTable = this.bll_checkusing.GetList(string.Concat(new object[]
							{
								"applyId='",
								new Guid(text2),
								"' and FlowGroupId ='",
								this.model_approveRecord.FlowGroupId,
								"' and  FlowCode='",
								this.model_approveRecord.FlowCode,
								"'"
							})).Tables[0];
							if (dataTable.Rows.Count > 0)
							{
								string a2 = dataTable.Rows[0]["Checktype"].ToString();
								if (a2 == "1")
								{
									bool flag3 = true;
									foreach (string text4 in dataTable.Rows[0]["CheckUser"].ToString().Split(new char[]
									{
										'|'
									}))
									{
										if (text4 != "" && text4 != this.ac.UserId.ToString() && this.bll_checkrecord.GetRecordCount(string.Concat(new string[]
										{
											" Lasteditor='",
											text4,
											"' and CheckId='",
											text2,
											"' and Flowcode ='",
											this.model_approveRecord.FlowCode,
											"' AND Checkresult = 1 "
										})) == 0)
										{
											flag3 = false;
											break;
										}
									}
									if (flag3)
									{
										this.model_approveRecord.Status = 4.ToString();
										DataTable dataTable2 = this.bll_checkusing.GetList(string.Concat(new object[]
										{
											"applyId='",
											new Guid(text2),
											"' and FlowGroupId ='",
											this.model_approveRecord.FlowGroupId,
											"' and  FlowCode='",
											(int.Parse(this.model_approveRecord.FlowCode) + 1).ToString(),
											"'"
										})).Tables[0];
										if (dataTable2.Rows.Count == 0)
										{
											flag = true;
											list.Add(this.model_approveRecord.Appliler.ToString());
										}
										else
										{
											this.model_approveRecord.FlowCode = (int.Parse(this.model_approveRecord.FlowCode) + 1).ToString();
											list = dataTable2.Rows[0]["CheckUser"].ToString().Split(new char[]
											{
												'|'
											}).ToList<string>();
										}
									}
									else
									{
										this.model_approveRecord.Status = 3.ToString();
									}
								}
								else
								{
									DataTable dataTable3 = this.bll_checkusing.GetList(string.Concat(new object[]
									{
										"applyId='",
										new Guid(text2),
										"' and FlowGroupId ='",
										this.model_approveRecord.FlowGroupId,
										"' and  FlowCode='",
										(int.Parse(this.model_approveRecord.FlowCode) + 1).ToString(),
										"'"
									})).Tables[0];
									if (dataTable3.Rows.Count == 0)
									{
										flag = true;
										this.model_approveRecord.Status = 4.ToString();
										list.Add(this.model_approveRecord.Appliler.ToString());
									}
									else
									{
										this.model_approveRecord.FlowCode = (int.Parse(this.model_approveRecord.FlowCode) + 1).ToString();
										list = dataTable3.Rows[0]["CheckUser"].ToString().Split(new char[]
										{
											'|'
										}).ToList<string>();
									}
								}
							}
							else
							{
								flag2 = false;
								dictionary["code"] = "2";
								dictionary["msg"] = "未找到审核人信息！";
							}
						}
					}
					else
					{
						flag2 = false;
						dictionary["code"] = "2";
						dictionary["msg"] = "未找到相关审批流程信息，请联系管理员查看审批流程设置！";
					}
					if (flag2)
					{
						if (flag)
						{
							list.Add(this.model_approveRecord.Appliler.ToString());
							string title = modelByCode.value + "审核";
							string description = "你的" + modelByCode.value + "申请已通过，请知晓";
							string url = string.Concat(new object[]
							{
								"http://",
								context.Request.Url.Authority,
								"/m/oa/FlowManager/apply-info.html?id=",
								this.model_approveRecord.Id
							});
							this.PushWithWechart(context, url, title, description, list);
						}
						else
						{
							string title2 = modelByCode.value + "审核";
							string description2 = "你有一个" + modelByCode.value + "申请待审核";
							string url2 = string.Concat(new object[]
							{
								"http://",
								context.Request.Url.Authority,
								"/m/oa/FlowManager/apply-check.html?id=",
								this.model_approveRecord.Id,
								"&flowId=",
								this.model_approveRecord.FlowGroupId
							});
							this.PushWithWechart(context, url2, title2, description2, list);
						}
						this.bll_approveRecord.Update(this.model_approveRecord);
						this.bll_checkrecord.Add(this.model_checkrecord);
						dictionary["code"] = "0";
						dictionary["msg"] = "审核通过！";
					}
				}
				else if (text3 != "")
				{
					dictionary["code"] = "1";
					dictionary["msg"] = "审核驳回！";
					this.model_approveRecord.Status = 5.ToString();
					this.bll_approveRecord.Update(this.model_approveRecord);
					this.model_checkrecord.Checkresult = false;
					this.model_checkrecord.Status = 5.ToString();
					this.bll_checkrecord.Add(this.model_checkrecord);
					List<string> list2 = new List<string>();
					list2.Add(this.model_approveRecord.Appliler.ToString());
					string title3 = modelByCode.value + "审核";
					string description3 = "你的" + modelByCode.value + "申请审核不通过，请知晓";
					string url3 = string.Concat(new object[]
					{
						"http://",
						context.Request.Url.Authority,
						"/m/oa/FlowManager/apply-add.html?id=",
						this.model_approveRecord.Id,
						"&flowId=",
						this.model_approveRecord.FlowGroupId
					});
					this.PushWithWechart(context, url3, title3, description3, list2);
				}
				else
				{
					dictionary["code"] = "2";
					dictionary["msg"] = "必须填写原因！";
				}
			}
			else
			{
				dictionary["code"] = "2";
				dictionary["msg"] = "提交失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0006B710 File Offset: 0x00069910
		private void getchecklist(HttpContext context)
		{
			string text = this.ac.UserId.ToString();
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.Form["where"]))
			{
				DataTable data_where = JsonHelper.Json.JsonToDataTable(context.Request.Form["where"]);
				strWhere = this.strWhere1(data_where, text);
			}
			else
			{
				strWhere = string.Concat(new string[]
				{
					" a.Status<>6  and (exists(select * from OA_Flow_InApproval  where  OA_Flow_InApproval.FlowCode = a.FlowCode  and a.FlowGroupId  = OA_Flow_InApproval.FlowGroupId and  OA_Flow_InApproval.applyId = a.Id  and  CHARINDEX('",
					text,
					"',OA_Flow_InApproval.CheckUser)>0 ) or exists( select * from OA_Flow_ApprovalRecord d where  d.CheckId  =a.Id  and d.Lasteditor  = '",
					text,
					"' ))"
				});
			}
			int num = int.Parse(context.Request.Form["display"]);
			approve_record.ListInfos listInfos = new approve_record.ListInfos();
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount("OA_Flow_ApplyInfo a", strWhere, null);
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetList("OA_Flow_ApplyInfo a ", num, pageIndex, "*", strWhere, "Applilertime desc", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("title");
				dataTable.Columns.Add("statustext");
				dataTable.Columns.Add("checkusername");
				dataTable.Columns.Add("checkuser");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.model_user = this.bll_user.GetModel(new Guid(dataRow["Appliler"].ToString()));
					if (this.model_user != null)
					{
						DataTable dataTable2 = this.bll_category.GetList(" code =" + int.Parse(dataRow["Applytype"].ToString())).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							dataRow["title"] = string.Concat(new object[]
							{
								this.model_user.CName,
								"的",
								dataTable2.Rows[0]["value"],
								"申请"
							});
						}
					}
					dataRow["statustext"] = CommonEnum.GetApplyStatusDescription(dataRow["Status"].ToString());
					string[] array = this.bll_checkusing.getcheckUser(new Guid(dataRow["FlowGroupId"].ToString()), dataRow["FlowCode"].ToString(), new Guid(dataRow["Id"].ToString()));
					dataRow["checkusername"] = array[0];
					dataRow["checkuser"] = array[1];
				}
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0006BA70 File Offset: 0x00069C70
		private void getapplyinfolist(HttpContext context)
		{
			string userId = context.Request.Form["userId"];
			string strWhere = string.Empty;
			if (!string.IsNullOrEmpty(context.Request.Form["where"]))
			{
				DataTable data_where = JsonHelper.Json.JsonToDataTable(context.Request.Form["where"]);
				strWhere = this.strWhere(data_where, userId);
			}
			else
			{
				strWhere = "1=1";
			}
			int num = int.Parse(context.Request.Form["display"]);
			approve_record.ListInfos listInfos = new approve_record.ListInfos();
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount("OA_Flow_ApplyInfo", strWhere, null);
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetList("OA_Flow_ApplyInfo ", num, pageIndex, "*", strWhere, "Applilertime desc", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("title");
				dataTable.Columns.Add("statustext");
				dataTable.Columns.Add("checkusername");
				dataTable.Columns.Add("checkuser");
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					this.model_user = this.bll_user.GetModel(new Guid(dataRow["Appliler"].ToString()));
					if (this.model_user != null)
					{
						DataTable dataTable2 = this.bll_category.GetList(" code =" + int.Parse(dataRow["Applytype"].ToString())).Tables[0];
						if (dataTable2.Rows.Count > 0)
						{
							dataRow["title"] = string.Concat(new object[]
							{
								this.model_user.CName,
								"的",
								dataTable2.Rows[0]["value"],
								"申请"
							});
						}
					}
					dataRow["statustext"] = CommonEnum.GetApplyStatusDescription(dataRow["Status"].ToString());
					string[] array = this.bll_checkusing.getcheckUser(new Guid(dataRow["FlowGroupId"].ToString()), dataRow["FlowCode"].ToString(), new Guid(dataRow["Id"].ToString()));
					dataRow["checkusername"] = array[0];
					dataRow["checkuser"] = array[1];
				}
			}
			listInfos.dt = dataTable;
			listInfos.totalCount = count;
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0006BDA8 File Offset: 0x00069FA8
		private string strWhere(DataTable data_where, string _userId)
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 ");
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["categoryId"].ToString() != "0")
				{
					this.model_category = this.bll_category.GetModel(int.Parse(dataRow["categoryId"].ToString()));
					if (this.model_category != null)
					{
						stringBuilder.Append(" and Applytype ='" + this.model_category.code + "'");
					}
				}
				if (dataRow["flowId"].ToString() != "0")
				{
					stringBuilder.Append(" and FlowGroupId ='" + new Guid(dataRow["flowId"].ToString()) + "'");
				}
				if (dataRow["status"].ToString() != "0")
				{
					stringBuilder.Append(" and Status ='" + dataRow["status"].ToString() + "'");
				}
				if (dataRow["keywords"].ToString() != "")
				{
					stringBuilder.Append(" and CHARINDEX('" + dataRow["keywords"].ToString() + "',ApplyNo)>0");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0006BF58 File Offset: 0x0006A158
		private string strWhere1(DataTable data_where, string _userId)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Concat(new string[]
			{
				"a.Status<>6  and (exists(select * from OA_Flow_InApproval  where  OA_Flow_InApproval.FlowCode = a.FlowCode  and a.FlowGroupId  = OA_Flow_InApproval.FlowGroupId and  OA_Flow_InApproval.applyId = a.Id  and  CHARINDEX('",
				_userId,
				"',OA_Flow_InApproval.CheckUser)>0 ) or exists( select * from OA_Flow_ApprovalRecord d where  d.CheckId  =a.Id  and d.Lasteditor  = '",
				_userId,
				"' ))"
			}));
			foreach (object obj in data_where.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (dataRow["categoryId"].ToString() != "0")
				{
					this.model_category = this.bll_category.GetModel(int.Parse(dataRow["categoryId"].ToString()));
					if (this.model_category != null)
					{
						stringBuilder.Append(" and a.Applytype ='" + this.model_category.code + "'");
					}
				}
				if (dataRow["flowId"].ToString() != "0")
				{
					stringBuilder.Append(" and a.FlowGroupId ='" + new Guid(dataRow["flowId"].ToString()) + "'");
				}
				if (dataRow["status"].ToString() != "0")
				{
					stringBuilder.Append(" and a.Status ='" + dataRow["status"].ToString() + "'");
				}
				if (dataRow["keywords"].ToString() != "")
				{
					stringBuilder.Append(" and CHARINDEX('" + dataRow["keywords"].ToString() + "',a.ApplyNo)>0");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0006C134 File Offset: 0x0006A334
		private void ApproveSave(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = context.Request.Form["formData"];
			string text2 = context.Request.Form["id"];
			string text3 = context.Request.Form["flowId"];
			string g = this.ac.UserId.ToString();
			string text4 = context.Request.Form["checkerid"];
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(text))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					this.model_approveRecord = this.bll_approveRecord.GetModel(new Guid(text2));
				}
				else
				{
					this.model_approveRecord.Appliler = new Guid(g);
					this.model_approveRecord.Applilertime = DateTime.Now;
					this.model_approveRecord.ColumnId = this.ac.modelAreaUser.ColumnID;
					this.model_approveRecord.ColumnPath = this.ac.modelAreaUser.ColumnPath;
				}
				OA.Model.OA_Flow model = new OA.BLL.OA_Flow().GetModel(new Guid(text3));
				YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
				DataSet teacherDepts = jc_TeacherDept.GetTeacherDepts(this.ac.UserName);
				List<string> list2 = new List<string>();
				if (teacherDepts != null && teacherDepts.Tables[0].Rows.Count > 0)
				{
					foreach (object obj in teacherDepts.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list2.Add(dataRow["ID"].ToString());
					}
				}
				if (model != null)
				{
					bool flag = false;
					string range = model.Range;
					if (!string.IsNullOrEmpty(range))
					{
						List<OA_Flow_Range> list3 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(range);
						foreach (OA_Flow_Range oa_Flow_Range in list3)
						{
							if (this.ac.UserId.ToLower().Equals(oa_Flow_Range.userid.ToLower()))
							{
								flag = true;
								break;
							}
							if (list2.Contains(oa_Flow_Range.deptId))
							{
								flag = true;
								break;
							}
							if (string.IsNullOrEmpty(oa_Flow_Range.deptId) && string.IsNullOrEmpty(oa_Flow_Range.userid) && oa_Flow_Range.columnid.Equals(this.ac.modelAreaUser.ColumnID.ToString()))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						dictionary["code"] = "1";
						dictionary["msg"] = "你不在该流程适用范围内！";
						context.Response.Write(JsonConvert.SerializeObject(dictionary));
						return;
					}
					OA.Model.OA_Flow_Category model2 = new OA.BLL.OA_Flow_Category().GetModel(int.Parse(model.CategoryId));
					if (model2 != null)
					{
						this.model_approveRecord.Applytype = model2.code;
					}
					if (model.Mode == 0)
					{
						if (text4 == "")
						{
							dictionary["code"] = "1";
							dictionary["msg"] = "请选择一个审核人";
							context.Response.Write(JsonConvert.SerializeObject(dictionary));
							return;
						}
						this.bll_checkuser.Deletebyflowid(new Guid(text3));
					}
				}
				string text5 = context.Request.Form["issuedId"];
				if (!string.IsNullOrEmpty(text5))
				{
					OA.Model.OA_Flow_ApplyInfo model3 = this.bll_approveRecord.GetModel(new Guid(text5));
					model3.IsSued = 1;
					this.bll_approveRecord.Update(model3);
					this.model_approveRecord.IsSued = 1;
				}
				this.model_approveRecord.FlowCode = "1";
				this.model_approveRecord.FlowGroupId = new Guid(text3);
				this.model_approveRecord.Status = 2.ToString();
				this.model_approveRecord.FormData = text;
				this.model_approveRecord.IsSued = 0;
				if (!string.IsNullOrEmpty(text2))
				{
					this.bll_approveRecord.Update(this.model_approveRecord);
					this.bll_checkrecord.DeleteApprovalRecord(this.model_approveRecord.Id);
				}
				else
				{
					string text6 = "";
					OA.Model.OA_Flow model4 = new OA.BLL.OA_Flow().GetModel(new Guid(text3));
					if (model4 != null)
					{
						this.model_numrule = this.bll_numrule.GetModel(model4.NumruleId);
						int num = 0;
						DataTable dataTable = new OA.BLL.OA_Flow_ApplyInfo().GetList(1, "FlowGroupId='" + text3 + "'  and ApplyNo !='' ", "Applilertime desc").Tables[0];
						if (this.model_numrule != null)
						{
							string[] array = this.model_numrule.Order.Split(new char[]
							{
								'|'
							});
							DataTable dataTable2 = this.bll_numrule.GetList("Id='" + model4.NumruleId + "'").Tables[0];
							foreach (string text7 in array)
							{
								string rulespanDescription = CommonEnum.GetRulespanDescription(text7);
								string a;
								if ((a = text7) != null)
								{
									if (!(a == "1"))
									{
										if (!(a == "2"))
										{
											if (!(a == "3"))
											{
												if (a == "4")
												{
													text6 = text6 + dataTable2.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
												}
											}
											else
											{
												if (dataTable.Rows.Count > 0)
												{
													num = int.Parse(dataTable.Rows[0]["ApplyNo"].ToString().Substring(text6.Length, int.Parse(dataTable2.Rows[0][rulespanDescription].ToString().Split(new char[]
													{
														'|'
													})[0])));
												}
												text6 = text6 + (num + int.Parse(dataTable2.Rows[0][rulespanDescription].ToString().Split(new char[]
												{
													'|'
												})[2])).ToString().PadLeft(int.Parse(dataTable2.Rows[0][rulespanDescription].ToString().Split(new char[]
												{
													'|'
												})[0]), '0') + this.model_numrule.Joinchar;
											}
										}
										else
										{
											text6 = text6 + dataTable2.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
										}
									}
									else
									{
										text6 = text6 + DateTime.Now.ToString(dataTable2.Rows[0][rulespanDescription].ToString()) + this.model_numrule.Joinchar;
									}
								}
							}
							if (this.model_numrule.Joinchar != "")
							{
								text6 = text6.Substring(0, text6.Length - 1);
							}
						}
					}
					this.model_approveRecord.ApplyNo = text6;
					this.bll_approveRecord.Add(this.model_approveRecord);
				}
				if (model.Mode == 0)
				{
					this.model_checkusing = new OA.Model.OA_Flow_InApproval();
					this.model_checkusing.Checktype = 1;
					this.model_checkusing.CheckUser = text4;
					this.model_checkusing.FlowCode = "1";
					this.model_checkusing.FlowGroupId = new Guid(text3);
					this.model_checkusing.applyId = this.model_approveRecord.Id;
					this.model_checkusing.LastEditor = new Guid(g);
					this.model_checkusing.LastEditTime = DateTime.Now;
					this.model_checkusing.Title = "第一级审核";
					this.model_checkusing.Id = Guid.NewGuid();
					if (this.bll_checkusing.Add(this.model_checkusing))
					{
						list.Add(text4.ToString());
						string title = "第一级审核";
						string description = "你有一份待审核的公文，请知晓";
						string url = string.Concat(new object[]
						{
							"http://",
							context.Request.Url.Authority,
							"/m/oa/FlowManager/apply-check.html?id=",
							this.model_approveRecord.Id,
							"&flowId=",
							text3
						});
						this.PushWithWechart(context, url, title, description, list);
					}
				}
				else
				{
					DataTable dataTable3 = new OA.BLL.OA_Flow_CheckUser().GetList("FlowGroupId ='" + text3 + "'").Tables[0];
					if (dataTable3.Rows.Count > 0)
					{
						List<string> list4 = new List<string>();
						foreach (object obj2 in dataTable3.Rows)
						{
							DataRow dataRow2 = (DataRow)obj2;
							string value = dataRow2["CheckUser"].ToString();
							if (!string.IsNullOrEmpty(value))
							{
								List<OA_Flow_Range> list5 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value);
								foreach (OA_Flow_Range oa_Flow_Range2 in list5)
								{
									if (!string.IsNullOrEmpty(oa_Flow_Range2.userid) && oa_Flow_Range2.userid != "0")
									{
										if (!list4.Contains(oa_Flow_Range2.userid))
										{
											list4.Add(oa_Flow_Range2.userid);
										}
									}
									else
									{
										if (!string.IsNullOrEmpty(oa_Flow_Range2.groupId))
										{
											DataSet listByGroupId = this.bll_userGroupDetail.GetListByGroupId(new Guid(oa_Flow_Range2.groupId));
											using (IEnumerator enumerator3 = listByGroupId.Tables[0].Rows.GetEnumerator())
											{
												while (enumerator3.MoveNext())
												{
													object obj3 = enumerator3.Current;
													DataRow dataRow3 = (DataRow)obj3;
													if (!list4.Contains(dataRow3["UserId"].ToString()))
													{
														list4.Add(dataRow3["UserId"].ToString());
													}
												}
												continue;
											}
										}
										if (!string.IsNullOrEmpty(oa_Flow_Range2.deptId))
										{
											YunEdu.Model.JC_Department model5 = this.bll_dept.GetModel(int.Parse(oa_Flow_Range2.deptId));
											if (model5 == null)
											{
												continue;
											}
											DataTable dataTable4 = jc_TeacherDept.GetDeptUsers(model5.ColumnId.Value, model5.DeptPath).Tables[0];
											using (IEnumerator enumerator3 = dataTable4.Rows.GetEnumerator())
											{
												while (enumerator3.MoveNext())
												{
													object obj4 = enumerator3.Current;
													DataRow dataRow4 = (DataRow)obj4;
													if (!list4.Contains(dataRow4["UserId"].ToString()))
													{
														list4.Add(dataRow4["UserId"].ToString());
													}
												}
												continue;
											}
										}
										if (!string.IsNullOrEmpty(oa_Flow_Range2.columnid) && oa_Flow_Range2.columnid != "null")
										{
											DataTable dataTable5 = jc_TeacherDept.GetTeacherBySchoolId(int.Parse(oa_Flow_Range2.columnid)).Tables[0];
											foreach (object obj5 in dataTable5.Rows)
											{
												DataRow dataRow5 = (DataRow)obj5;
												if (!list4.Contains(dataRow5["UserId"].ToString()))
												{
													list4.Add(dataRow5["UserId"].ToString());
												}
											}
										}
									}
								}
							}
							this.model_checkusing = new OA.Model.OA_Flow_InApproval();
							this.model_checkusing.Carboncopy = dataRow2["Carboncopy"].ToString();
							this.model_checkusing.Checktype = int.Parse(dataRow2["Checktype"].ToString());
							this.model_checkusing.CheckUser = string.Join("|", list4);
							this.model_checkusing.FlowCode = dataRow2["FlowCode"].ToString();
							this.model_checkusing.FlowGroupId = new Guid(dataRow2["FlowGroupId"].ToString());
							this.model_checkusing.applyId = this.model_approveRecord.Id;
							this.model_checkusing.LastEditor = new Guid(dataRow2["LastEditor"].ToString());
							this.model_checkusing.LastEditTime = Convert.ToDateTime(dataRow2["LastEditTime"].ToString());
							this.model_checkusing.Title = dataRow2["Title"].ToString();
							this.model_checkusing.Id = Guid.NewGuid();
							if (this.bll_checkusing.Add(this.model_checkusing))
							{
								list.Add(text4.ToString());
								string title2 = "第一级审核";
								string description2 = "你有一份待审核的公文，请知晓";
								string url2 = string.Concat(new object[]
								{
									"http://",
									context.Request.Url.Authority,
									"/m/oa/FlowManager/apply-check.html?id=",
									this.model_approveRecord.Id,
									"&flowId=",
									text3
								});
								this.PushWithWechart(context, url2, title2, description2, list);
							}
						}
					}
				}
				dictionary["code"] = "0";
				dictionary["msg"] = "提交成功！";
			}
			else
			{
				dictionary["code"] = "1";
				dictionary["msg"] = "提交保存失败！";
			}
			context.Response.Write(JsonConvert.SerializeObject(dictionary));
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0006D018 File Offset: 0x0006B218
		private void GetApproveRecord(HttpContext context)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Guid guid;
			if (Guid.TryParse(context.Request.QueryString["id"], out guid))
			{
				this.model_approveRecord = this.bll_approveRecord.GetModel(guid);
				if (this.model_approveRecord != null)
				{
					this.model_user = this.bll_user.GetModel(this.model_approveRecord.Appliler);
					if (this.model_user != null)
					{
						DataTable dataTable = this.bll_category.GetList(" code =" + this.model_approveRecord.Applytype).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							dictionary["title"] = string.Concat(new object[]
							{
								this.model_user.CName,
								"的",
								dataTable.Rows[0]["value"],
								"申请"
							});
						}
					}
					DataTable dataTable2 = this.bll_checkusing.GetList(0, string.Concat(new object[]
					{
						"applyId='",
						guid,
						"' and FlowGroupId ='",
						this.model_approveRecord.FlowGroupId,
						"'"
					}), "FlowCode").Tables[0];
					string text = "[";
					if (dataTable2.Rows.Count > 0)
					{
						foreach (object obj in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							string text2 = "";
							string text3 = "";
							string text4 = "";
							string text5 = "";
							string text6 = "";
							string[] array = this.bll_checkusing.getcheckUser(this.model_approveRecord.FlowGroupId, dataRow["FlowCode"].ToString(), guid);
							DataTable dataTable3 = this.bll_checkrecord.GetList(1, string.Concat(new object[]
							{
								"CheckId ='",
								guid,
								"' and Flowcode ='",
								dataRow["FlowCode"].ToString(),
								"'"
							}), "CheckTime desc").Tables[0];
							if (array.Length > 0)
							{
								text2 = array[0];
								string text7 = array[1];
								JArray jarray = (JArray)JsonConvert.DeserializeObject(text7.TrimEnd(new char[]
								{
									','
								}));
								if (jarray != null)
								{
									for (int i = 0; i < jarray.Count; i++)
									{
										JObject jobject = (JObject)jarray[i];
										string[] array2 = jobject["UserId"].ToString().Split(new char[]
										{
											'|'
										});
										foreach (string text8 in array2)
										{
											if (text8 != "")
											{
												this.model_user = this.bll_user.GetModel(new Guid(text8));
												if (this.model_user != null)
												{
													text6 = text6 + this.model_user.Photo.Trim() + "|";
												}
											}
										}
									}
								}
							}
							if (dataTable3.Rows.Count > 0)
							{
								text3 = dataTable3.Rows[0]["Reason"].ToString();
								text5 = CommonEnum.GetApplyStatusDescription(dataTable3.Rows[0]["Status"].ToString());
								text4 = Convert.ToDateTime(dataTable3.Rows[0]["CheckTime"].ToString()).ToString("yyyy-MM-dd HH:mm");
							}
							else if (dataRow["FlowCode"].ToString() == this.model_approveRecord.FlowCode)
							{
								text5 = CommonEnum.GetApplyStatusDescription(this.model_approveRecord.Status);
							}
							string text9 = dataRow["Title"].ToString();
							object obj2 = text;
							text = string.Concat(new object[]
							{
								obj2,
								"{\"mark\":\"",
								text3,
								"\",\"text\":\"",
								text9,
								"\",\"name\":\"",
								text2,
								"\",\"id\":\"",
								dataTable2.Rows[0]["CheckUser"],
								"\",\"status\":\"",
								text5,
								"\",\"time\":\"",
								text4,
								"\",\"img\":\"",
								text6,
								"\"},"
							});
						}
						text = text.Substring(0, text.Length - 1);
						text += "]";
					}
					dictionary["statustext"] = CommonEnum.GetApplyStatusDescription(this.model_approveRecord.Status);
					dictionary["applyno"] = this.model_approveRecord.ApplyNo;
					dictionary["code"] = "0";
					dictionary["msg"] = this.model_approveRecord.FormData;
					dictionary["flowdata"] = text;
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

		// Token: 0x0600056B RID: 1387 RVA: 0x0006D604 File Offset: 0x0006B804
		public string ReturnStr(string inputNum)
		{
			string[] array = new string[]
			{
				"零",
				"一",
				"二",
				"三",
				"四",
				"五",
				"六",
				"七",
				"八",
				"九"
			};
			char[] array2 = inputNum.ToString().ToArray<char>();
			string text = "";
			for (int i = 0; i < array2.Length; i++)
			{
				text += array[(int)(array2[i] - '0')];
			}
			return text;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0006D6A8 File Offset: 0x0006B8A8
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000A7D RID: 2685
		private OA.Model.OA_Flow_ApplyInfo model_approveRecord = new OA.Model.OA_Flow_ApplyInfo();

		// Token: 0x04000A7E RID: 2686
		private OA.BLL.OA_Flow_ApplyInfo bll_approveRecord = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000A7F RID: 2687
		private YunEdu.Model.aspnet_Membership model_user = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000A80 RID: 2688
		private YunEdu.BLL.aspnet_Membership bll_user = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000A81 RID: 2689
		private OA.Model.OA_Flow_Category model_category = new OA.Model.OA_Flow_Category();

		// Token: 0x04000A82 RID: 2690
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000A83 RID: 2691
		private OA.Model.OA_Flow_InApproval model_checkusing = new OA.Model.OA_Flow_InApproval();

		// Token: 0x04000A84 RID: 2692
		private OA.BLL.OA_Flow_InApproval bll_checkusing = new OA.BLL.OA_Flow_InApproval();

		// Token: 0x04000A85 RID: 2693
		private OA.Model.OA_Flow_ApprovalRecord model_checkrecord = new OA.Model.OA_Flow_ApprovalRecord();

		// Token: 0x04000A86 RID: 2694
		private OA.BLL.OA_Flow_ApprovalRecord bll_checkrecord = new OA.BLL.OA_Flow_ApprovalRecord();

		// Token: 0x04000A87 RID: 2695
		private OA.Model.OA_Flow_NumRule model_numrule = new OA.Model.OA_Flow_NumRule();

		// Token: 0x04000A88 RID: 2696
		private OA.BLL.OA_Flow_NumRule bll_numrule = new OA.BLL.OA_Flow_NumRule();

		// Token: 0x04000A89 RID: 2697
		private OA.Model.OA_Flow_CheckUser model_checkuser = new OA.Model.OA_Flow_CheckUser();

		// Token: 0x04000A8A RID: 2698
		private OA.BLL.OA_Flow_CheckUser bll_checkuser = new OA.BLL.OA_Flow_CheckUser();

		// Token: 0x04000A8B RID: 2699
		private YunEdu.BLL.UserGroup bll_userGroup = new YunEdu.BLL.UserGroup();

		// Token: 0x04000A8C RID: 2700
		private YunEdu.BLL.UserGroup_detail bll_userGroupDetail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000A8D RID: 2701
		private YunEdu.BLL.JC_Department bll_dept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000A8E RID: 2702
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x020000EA RID: 234
		private class ListInfos
		{
			// Token: 0x04000A8F RID: 2703
			public DataTable dt;

			// Token: 0x04000A90 RID: 2704
			public int totalPages;

			// Token: 0x04000A91 RID: 2705
			public int totalCount;
		}
	}
}
