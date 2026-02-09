using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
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

namespace OA.Web.m.oa.ajax
{
	// Token: 0x02000002 RID: 2
	public class approve_record : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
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
				return;
			case "issued":
				this.IsSued(context);
				break;

				return;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002150 File Offset: 0x00000350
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

		// Token: 0x06000003 RID: 3 RVA: 0x000022A8 File Offset: 0x000004A8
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

		// Token: 0x06000004 RID: 4 RVA: 0x000023C8 File Offset: 0x000005C8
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

		// Token: 0x06000005 RID: 5 RVA: 0x00002F2C File Offset: 0x0000112C
		private void getchecklist(HttpContext context)
		{
			string text = this.ac.UserId.ToString();
			int num = 10;
			if (!string.IsNullOrEmpty(context.Request.Form["pageSize"]))
			{
				int.TryParse(context.Request.Form["pageSize"], out num);
			}
			int pageIndex = 1;
			if (!string.IsNullOrEmpty(context.Request.Form["page"]))
			{
				int.TryParse(context.Request.Form["page"], out pageIndex);
			}
			string a = context.Request.Form["check"];
			string text2 = string.Empty;
			if (a == "1")
			{
				object obj = text2;
				text2 = string.Concat(new object[]
				{
					obj,
					"a.Status in (",
					4,
					",",
					5,
					",",
					3,
					")"
				});
			}
			else
			{
				text2 = text2 + "a.Status=" + 2;
			}
			string text3 = text2;
			text2 = string.Concat(new string[]
			{
				text3,
				" and (exists(select * from OA_Flow_InApproval  where  OA_Flow_InApproval.FlowCode = a.FlowCode  and a.FlowGroupId  = OA_Flow_InApproval.FlowGroupId and  OA_Flow_InApproval.applyId = a.Id  and  CHARINDEX('",
				text,
				"',OA_Flow_InApproval.CheckUser)>0 ) or exists( select * from OA_Flow_ApprovalRecord d where  d.CheckId  =a.Id  and d.Lasteditor  = '",
				text,
				"' ))"
			});
			approve_record.ListInfos listInfos = new approve_record.ListInfos();
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount("OA_Flow_ApplyInfo a", text2, null);
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetList("OA_Flow_ApplyInfo a ", num, pageIndex, "*", text2, "Applilertime desc", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("title");
				dataTable.Columns.Add("statustext");
				dataTable.Columns.Add("checkusername");
				dataTable.Columns.Add("checkuser");
				foreach (object obj2 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj2;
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

		// Token: 0x06000006 RID: 6 RVA: 0x0000332C File Offset: 0x0000152C
		private void getapplyinfolist(HttpContext context)
		{
			string text = context.Request.Form["userId"];
			string text2 = "Appliler='" + this.ac.UserId + "'";
			if (!string.IsNullOrEmpty(context.Request.Form["Keyword"]))
			{
				text2 += string.Format(" and  FormData like '%{0}%'", YunEdu.Common.DataSecurity.FilteSQLStrAll(context.Request.Form["Keyword"]));
			}
			int num = int.Parse(context.Request.Form["status"]);
			if (num == 0)
			{
				object obj = text2;
				text2 = string.Concat(new object[]
				{
					obj,
					" AND Status not in (",
					4,
					",",
					5,
					" )"
				});
			}
			else if (num == 1)
			{
				object obj2 = text2;
				text2 = string.Concat(new object[]
				{
					obj2,
					" AND Status in (",
					4,
					",",
					5,
					" )"
				});
			}
			if (!string.IsNullOrEmpty(context.Request.Form["issued"]))
			{
				text2 += " AND FlowGroupId IN (SELECT Id FROM dbo.OA_Flow WHERE CategoryId IN (SELECT ID FROM dbo.OA_Flow_Category WHERE code=6))";
			}
			else
			{
				text2 += " AND FlowGroupId not IN (SELECT Id FROM dbo.OA_Flow WHERE CategoryId IN (SELECT ID FROM dbo.OA_Flow_Category WHERE code=6))";
			}
			int num2 = 5;
			approve_record.ListInfos listInfos = new approve_record.ListInfos();
			int pageIndex = int.Parse(context.Request.Form["page"]);
			int count = YunEdu.Common.GetRecordByPageOrder.GetCount("OA_Flow_ApplyInfo", text2, null);
			if (count > 6)
			{
				num2 = 6;
			}
			DataTable dataTable = YunEdu.Common.GetRecordByPageOrder.GetList("OA_Flow_ApplyInfo ", num2, pageIndex, "*", text2, "Applilertime desc", null).Tables[0];
			if (dataTable.Rows.Count > 0)
			{
				dataTable.Columns.Add("title");
				dataTable.Columns.Add("statustext");
				dataTable.Columns.Add("checkusername");
				dataTable.Columns.Add("checkuser");
				foreach (object obj3 in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj3;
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
			listInfos.totalPages = (int)Math.Ceiling((double)count / (double)num2);
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00003748 File Offset: 0x00001948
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

		// Token: 0x06000008 RID: 8 RVA: 0x000038F8 File Offset: 0x00001AF8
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

		// Token: 0x06000009 RID: 9 RVA: 0x00003AD4 File Offset: 0x00001CD4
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
				if (!string.IsNullOrEmpty(context.Request.Form["issued"]))
				{
					OA.Model.OA_Flow_ApplyInfo model = this.bll_approveRecord.GetModel(new Guid(context.Request.Form["issued"]));
					if (model != null)
					{
						model.IsSued = 1;
						this.bll_approveRecord.Update(model);
					}
				}
				OA.Model.OA_Flow model2 = new OA.BLL.OA_Flow().GetModel(new Guid(text3));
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
				if (model2 != null)
				{
					bool flag = false;
					string range = model2.Range;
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
					OA.Model.OA_Flow_Category model3 = new OA.BLL.OA_Flow_Category().GetModel(int.Parse(model2.CategoryId));
					if (model3 != null)
					{
						this.model_approveRecord.Applytype = model3.code;
					}
					if (model2.Mode == 0)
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
				this.model_approveRecord.FlowCode = "1";
				this.model_approveRecord.FlowGroupId = new Guid(text3);
				this.model_approveRecord.Status = 2.ToString();
				this.model_approveRecord.FormData = text;
				this.model_approveRecord.IsSued = 0;
				if (!string.IsNullOrEmpty(context.Request.Form["issued"]))
				{
					this.model_approveRecord.IsSued = 1;
				}
				if (!string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(context.Request.Form["issued"]))
				{
					this.bll_approveRecord.Update(this.model_approveRecord);
					this.bll_checkrecord.DeleteApprovalRecord(this.model_approveRecord.Id);
				}
				else
				{
					string text5 = "";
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
							foreach (string text6 in array)
							{
								string rulespanDescription = CommonEnum.GetRulespanDescription(text6);
								string a;
								if ((a = text6) != null)
								{
									if (!(a == "1"))
									{
										if (!(a == "2"))
										{
											if (!(a == "3"))
											{
												if (a == "4")
												{
													text5 = text5 + dataTable2.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
												}
											}
											else
											{
												if (dataTable.Rows.Count > 0)
												{
													num = int.Parse(dataTable.Rows[0]["ApplyNo"].ToString().Substring(text5.Length, int.Parse(dataTable2.Rows[0][rulespanDescription].ToString().Split(new char[]
													{
														'|'
													})[0])));
												}
												text5 = text5 + (num + int.Parse(dataTable2.Rows[0][rulespanDescription].ToString().Split(new char[]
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
											text5 = text5 + dataTable2.Rows[0][rulespanDescription].ToString() + this.model_numrule.Joinchar;
										}
									}
									else
									{
										text5 = text5 + DateTime.Now.ToString(dataTable2.Rows[0][rulespanDescription].ToString()) + this.model_numrule.Joinchar;
									}
								}
							}
							if (this.model_numrule.Joinchar != "")
							{
								text5 = text5.Substring(0, text5.Length - 1);
							}
						}
					}
					this.model_approveRecord.ApplyNo = text5;
					this.bll_approveRecord.Add(this.model_approveRecord);
				}
				if (model2.Mode == 0)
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
					string.Concat(new object[]
					{
						"/FlowManager/formCheck.html?id=",
						this.model_approveRecord.Id,
						"&flowId=",
						this.model_approveRecord.FlowGroupId
					});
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

		// Token: 0x0600000A RID: 10 RVA: 0x00004A50 File Offset: 0x00002C50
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

		// Token: 0x0600000B RID: 11 RVA: 0x0000503C File Offset: 0x0000323C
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

		// Token: 0x0600000C RID: 12 RVA: 0x000050E0 File Offset: 0x000032E0
		private void IsSued(HttpContext context)
		{
			approve_record.ListInfos listInfos = new approve_record.ListInfos();
			DataTable dataTable = new OA.BLL.OA_Flow().GetList("CategoryId IN (SELECT Id FROM OA_Flow_Category WHERE code=6) AND  ColumnPath+'|' LIKE '" + this.ac.modelAreaUser.ColumnPath + "%|'").Tables[0];
			YunEdu.BLL.JC_TeacherDept jc_TeacherDept = new YunEdu.BLL.JC_TeacherDept();
			DataSet teacherDepts = jc_TeacherDept.GetTeacherDepts(this.ac.UserName);
			List<string> list = new List<string>();
			if (teacherDepts != null && teacherDepts.Tables[0].Rows.Count > 0)
			{
				foreach (object obj in teacherDepts.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					list.Add(dataRow["ID"].ToString());
				}
			}
			DataTable dataTable2 = dataTable.Clone();
			foreach (object obj2 in dataTable.Rows)
			{
				DataRow dataRow2 = (DataRow)obj2;
				bool flag = false;
				string value = dataRow2["Range"].ToString();
				if (!string.IsNullOrEmpty(value))
				{
					List<OA_Flow_Range> list2 = JsonConvert.DeserializeObject<List<OA_Flow_Range>>(value);
					foreach (OA_Flow_Range oa_Flow_Range in list2)
					{
						if (this.ac.UserId.ToLower().Equals(oa_Flow_Range.userid.ToLower()))
						{
							flag = true;
							break;
						}
						if (list.Contains(oa_Flow_Range.deptId))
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
				if (flag)
				{
					dataTable2.Rows.Add(dataRow2.ItemArray);
				}
			}
			listInfos.dt = dataTable2;
			context.Response.Write(JsonConvert.SerializeObject(listInfos));
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00005370 File Offset: 0x00003570
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private OA.Model.OA_Flow_ApplyInfo model_approveRecord = new OA.Model.OA_Flow_ApplyInfo();

		// Token: 0x04000002 RID: 2
		private OA.BLL.OA_Flow_ApplyInfo bll_approveRecord = new OA.BLL.OA_Flow_ApplyInfo();

		// Token: 0x04000003 RID: 3
		private YunEdu.Model.aspnet_Membership model_user = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000004 RID: 4
		private YunEdu.BLL.aspnet_Membership bll_user = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000005 RID: 5
		private OA.Model.OA_Flow_Category model_category = new OA.Model.OA_Flow_Category();

		// Token: 0x04000006 RID: 6
		private OA.BLL.OA_Flow_Category bll_category = new OA.BLL.OA_Flow_Category();

		// Token: 0x04000007 RID: 7
		private OA.Model.OA_Flow_InApproval model_checkusing = new OA.Model.OA_Flow_InApproval();

		// Token: 0x04000008 RID: 8
		private OA.BLL.OA_Flow_InApproval bll_checkusing = new OA.BLL.OA_Flow_InApproval();

		// Token: 0x04000009 RID: 9
		private OA.Model.OA_Flow_ApprovalRecord model_checkrecord = new OA.Model.OA_Flow_ApprovalRecord();

		// Token: 0x0400000A RID: 10
		private OA.BLL.OA_Flow_ApprovalRecord bll_checkrecord = new OA.BLL.OA_Flow_ApprovalRecord();

		// Token: 0x0400000B RID: 11
		private OA.Model.OA_Flow_NumRule model_numrule = new OA.Model.OA_Flow_NumRule();

		// Token: 0x0400000C RID: 12
		private OA.BLL.OA_Flow_NumRule bll_numrule = new OA.BLL.OA_Flow_NumRule();

		// Token: 0x0400000D RID: 13
		private OA.Model.OA_Flow_CheckUser model_checkuser = new OA.Model.OA_Flow_CheckUser();

		// Token: 0x0400000E RID: 14
		private OA.BLL.OA_Flow_CheckUser bll_checkuser = new OA.BLL.OA_Flow_CheckUser();

		// Token: 0x0400000F RID: 15
		private YunEdu.BLL.UserGroup bll_userGroup = new YunEdu.BLL.UserGroup();

		// Token: 0x04000010 RID: 16
		private YunEdu.BLL.UserGroup_detail bll_userGroupDetail = new YunEdu.BLL.UserGroup_detail();

		// Token: 0x04000011 RID: 17
		private YunEdu.BLL.JC_Department bll_dept = new YunEdu.BLL.JC_Department();

		// Token: 0x04000012 RID: 18
		private AdminCommonJC ac = new AdminCommonJC();

		// Token: 0x02000003 RID: 3
		private class ListInfos
		{
			// Token: 0x04000013 RID: 19
			public DataTable dt;

			// Token: 0x04000014 RID: 20
			public int totalPages;

			// Token: 0x04000015 RID: 21
			public int totalCount;
		}
	}
}
