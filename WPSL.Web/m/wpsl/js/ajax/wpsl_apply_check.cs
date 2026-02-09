using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using Newtonsoft.Json;
using WPSL.BLL;
using WPSL.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace WPSL.Web.m.wpsl.js.ajax
{
	// Token: 0x02000002 RID: 2
	public class wpsl_apply_check : IHttpHandler
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public void ProcessRequest(HttpContext context)
		{
			this._type = context.Request.Form["type"];
			string type = this._type;
			switch (type)
			{
			case "apply_info":
				this.getapplyinfo(context);
				break;
			case "apply_check":
				this.applyCheck(context);
				break;
			case "apply_checkrect":
				this.applyCheckrect(context);
				break;
			case "apply_flowview":
				this.getflowview(context);
				break;
			case "apply_list":
				this.getApplyListInfo(context);
				break;
			case "Retract":
				this.Retract(context);
				break;
			case "userinfo":
				this.setUserinfo(context);
				break;
			case "addapply":
				this.addApple(context);
				break;
			case "getApplyCheckList":
				this.getApplyCheckList(context);
				break;
			case "del":
				this.delapply(context);
				break;
			case "apply_abandon":
				this.applyAbandon(context);
				break;
			}
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000021E0 File Offset: 0x000003E0
		private void applyAbandon(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["ApplyNo"];
			string g = context.Request.Form["userId"];
			string reason = context.Request.Form["remark"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_apply.FlowId;
					this.model_record.FlowCode = this.model_apply.FlowCode;
					this.model_record.Checker = new Guid(g);
					this.model_record.CheckResult = new int?(1);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_apply.ApplyNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_apply.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
							this.model_apply_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_apply_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_apply_recods.FlowCode = this.model_apply.FlowCode;
							this.model_apply_recods.FlowId = this.model_apply.FlowId;
							this.model_apply_recods.Modifier = new Guid(g);
							this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_apply_recods.StatusCode = Convert.ToString(5);
							this.model_apply_recods.CheckId = this.model_record.Id;
							this.bll_apply_records.Add(this.model_apply_recods);
							this.model_apply.StatusCode = Convert.ToString(9);
							this.bll_apply.UpdateApply(this.model_apply);
							s = "废弃成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_apply.Applier);
							if (model2 != null)
							{
								string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_apply_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申领审核结果";
								qyArticlesNews.description = "您的申领物品被废弃！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_apply_list.html?MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_apply.Applier);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "废弃失败！";
						}
					}
					else
					{
						s = "废弃失败，流程未启用！";
					}
				}
				else
				{
					s = "废弃失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002608 File Offset: 0x00000808
		private void delapply(HttpContext context)
		{
			string text = context.Request.Form["ApplyNo"];
			string s = "";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					if (this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 9.ToString() || this.model_apply.StatusCode == 6.ToString())
					{
						this.bll_apply.Delete(text);
						s = "删除成功！";
					}
					else
					{
						s = "删除失败，该状态下不可删除！";
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000026EC File Offset: 0x000008EC
		private void addApple(HttpContext context)
		{
			string text = context.Request.Form["txtTitle"];
			string text2 = context.Request.Form["txtReason"];
			string value = context.Request.Form["hidGoods"];
			string text3 = context.Request.Form["ApplyNo"];
			string text4 = context.Request.Form["deptId"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string deptPath = string.Empty;
			bool flag = false;
			string s = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(value);
			try
			{
				if (text3 != "null")
				{
					this.model_apply = this.bll_apply.GetModel(text3);
					if (this.model_apply != null)
					{
						this.model_apply.Applier = new Guid(this._ac.UserId);
						this.model_apply.ApplyTime = new DateTime?(DateTime.Now);
						this.model_apply.Reason = text2.Trim();
						this.model_apply.Title = text.Trim();
						foreach (KeyValuePair<string, string> keyValuePair in dictionary)
						{
							WPSL.Model.wpsl_apply_goods wpsl_apply_goods = new WPSL.Model.wpsl_apply_goods();
							wpsl_apply_goods.ColumnId = this.model_apply.ColumnId;
							wpsl_apply_goods.ColumnPath = this.model_apply.ColumnPath;
							wpsl_apply_goods.SerialNo = keyValuePair.Key;
							wpsl_apply_goods.Num = new int?(int.Parse(keyValuePair.Value));
							this.model_apply.GoodsList.Add(wpsl_apply_goods);
						}
					}
					flag = this.bll_apply.Update(this.model_apply);
					if (this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 6.ToString())
					{
						WPSL.Model.wpsl_flow_detail flow = this.bll_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 1.ToString());
						if (flow != null)
						{
							this.model_apply.FlowId = flow.FlowId;
							this.model_apply.FlowCode = flow.FlowCode;
							this.model_apply.StatusCode = 1.ToString();
							flag = this.bll_apply.Update(this.model_apply);
							this.model_apply_recods.ColumnId = this.model_apply.ColumnId.Value;
							this.model_apply_recods.ColumnPath = this.model_apply.ColumnPath;
							this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
							this.model_apply_recods.Modifier = this.model_apply.Applier;
							this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_apply_recods.FlowCode = "";
							this.model_apply_recods.FlowId = Guid.Empty;
							this.model_apply_recods.StatusCode = 1.ToString();
							this.bll_apply_records.Add(this.model_apply_recods);
						}
						else
						{
							s = "提交失败，未设置申领审核流程！";
						}
					}
					else
					{
						flag = this.bll_apply.Update(this.model_apply);
					}
				}
				else
				{
					YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this._ac.UserId));
					YunEdu.Model.JC_Department model = new YunEdu.BLL.JC_Department().GetModel(Convert.ToInt32(text4));
					if (model != null)
					{
						deptPath = model.DeptPath;
					}
					this.model_flow_detail = this.bll_flow_detail.GetFlow(this._ac.modelAreaUser.ColumnID, 1.ToString());
					if (this.model_flow_detail != null)
					{
						this.model_apply.ColumnId = new int?(this._ac.modelAreaUser.ColumnID);
						this.model_apply.ColumnPath = this._ac.modelAreaUser.ColumnPath;
						this.model_apply.ApplyTime = new DateTime?(DateTime.Now);
						this.model_apply.Applier = new Guid(this._ac.UserId);
						this.model_apply.FlowId = this.model_flow_detail.FlowId;
						this.model_apply.FlowCode = this.model_flow_detail.FlowCode;
						this.model_apply.IsPrint = false;
						this.model_apply.Reason = text2;
						this.model_apply.DeptId = new int?(int.Parse(text4));
						this.model_apply.DeptPath = deptPath;
						this.model_apply.Title = text;
						this.model_apply.StatusCode = 1.ToString();
						this.model_apply.IsPrint = false;
						foreach (KeyValuePair<string, string> keyValuePair in dictionary)
						{
							WPSL.Model.wpsl_apply_goods wpsl_apply_goods = new WPSL.Model.wpsl_apply_goods();
							wpsl_apply_goods.ColumnId = this.model_apply.ColumnId;
							wpsl_apply_goods.ColumnPath = this.model_apply.ColumnPath;
							wpsl_apply_goods.SerialNo = keyValuePair.Key;
							wpsl_apply_goods.Num = new int?(int.Parse(keyValuePair.Value));
							this.model_apply.GoodsList.Add(wpsl_apply_goods);
						}
						flag = this.bll_apply.Add(this.model_apply);
						this.model_apply_recods.ColumnId = this.model_apply.ColumnId.Value;
						this.model_apply_recods.ColumnPath = this.model_apply.ColumnPath;
						this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
						this.model_apply_recods.Modifier = this.model_apply.Applier;
						this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
						this.model_apply_recods.FlowCode = "";
						this.model_apply_recods.FlowId = Guid.Empty;
						this.model_apply_recods.StatusCode = 1.ToString();
						this.bll_apply_records.Add(this.model_apply_recods);
					}
					else
					{
						s = "提交失败，未设置申购审核流程！";
					}
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			if (flag)
			{
				s = "提交成功！";
				DataTable dataTable = this.bll_flowcheck.GetdataList(this.model_apply.FlowId, int.Parse(this.model_apply.FlowCode).ToString()).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_apply_check_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					string text5 = string.Empty;
					int num = 0;
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num++;
						text5 = text5 + dataRow["UserName"].ToString() + "|";
						if (num % 100 == 0 || num == dataTable.Rows.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text5 = text5.Substring(0, text5.Length - 1);
							qyArticlesNews.title = "物品申领审核";
							qyArticlesNews.description = "您有一个物品申领待审核！";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_apply_check_list.html?MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
							qyNewsMessage.touser = text5;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							text5 = "";
						}
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00003068 File Offset: 0x00001268
		private void setUserinfo(HttpContext context)
		{
			string text = "";
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			this.model_mbp = this.bll_mbp.GetModel(new Guid(this._ac.UserId));
			if (this.model_mbp != null)
			{
				dictionary.Add("username", this.model_mbp.CName);
				dictionary.Add("Title", this.model_mbp.CName + DateTime.Now.ToString("yyyy年MM月dd日的申领单"));
				YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null)
				{
					DataTable dataTable = this.bll_apply.GetList("DeptName,b.ID", "dbo.JC_TeacherDept a left join dbo.JC_Department b on a.DeptId=b.ID", "TeacherNo='" + modelByUserId.UserNo + "'").Tables[0];
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							object obj2 = text;
							text = string.Concat(new object[]
							{
								obj2,
								"<option value ='",
								dataRow["ID"],
								"'>",
								dataRow["DeptName"],
								"</option>"
							});
						}
					}
					dictionary.Add("deptname", text);
				}
			}
			string s = JsonConvert.SerializeObject(dictionary);
			context.Response.Write(s);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000325C File Offset: 0x0000145C
		private void Retract(HttpContext context)
		{
			string text = context.Request.Form["ApplyNo"];
			string s = "";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					this.model_apply_recods = new WPSL.Model.wpsl_apply_records();
					this.model_apply_recods.ApplyNo = text;
					this.model_apply_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_apply_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_apply_recods.Id = Guid.NewGuid();
					this.model_apply_recods.Modifier = new Guid(this._ac.UserId);
					this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
					this.model_apply_recods.StatusCode = 10.ToString();
					if (this.model_apply.StatusCode == 1.ToString() || this.model_apply.StatusCode == 2.ToString() || this.model_apply.StatusCode == 3.ToString())
					{
						this.model_apply.StatusCode = 6.ToString();
						this.bll_apply.UpdateApply(this.model_apply);
						this.bll_apply_records.Add(this.model_apply_recods);
						s = "撤回成功！";
					}
					else
					{
						s = "撤回失败，该状态下不可撤回！";
					}
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00003414 File Offset: 0x00001614
		private void getApplyListInfo(HttpContext context)
		{
			try
			{
				int columnID = this._ac.modelAreaUser.ColumnID;
				string userId = this._ac.UserId;
				int page;
				int.TryParse(context.Request.Form["page"], out page);
				string s = string.Empty;
				s = this.GetApplyList(userId, page, columnID);
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00003494 File Offset: 0x00001694
		private void getApplyCheckList(HttpContext context)
		{
			try
			{
				int columnID = this._ac.modelAreaUser.ColumnID;
				string userId = this._ac.UserId;
				int page;
				int.TryParse(context.Request.Form["page"], out page);
				string s = string.Empty;
				s = this.GetApplyCheckList(userId, page, columnID);
				context.Response.Write(s);
			}
			catch (Exception)
			{
				throw;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00003514 File Offset: 0x00001714
		private string GetApplyCheckList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_apply_check.applylist applylist = new wpsl_apply_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" a.ColumnID =",
					_columnId,
					" and a.StatusCode<>",
					6.ToString(),
					"  and (exists(select * from wpsl_flow_checker  where FlowCode = a.FlowCode  and FlowId  =a.FlowId and  ColumnID='",
					this._ac.modelAreaUser.ColumnID,
					"'  and CheckUserId = '",
					_userId,
					"') or exists( select * from wpsl_check_records where  FlowId  =a.FlowId and ColumnID='",
					this._ac.modelAreaUser.ColumnID,
					"'  and Checker  = '",
					_userId,
					"' ))"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_apply a left join wpsl_flow_detail b on a.FlowCode = b.FlowCode and a.FlowId = b.FlowId left join aspnet_Membership c on a.Applier = c.UserId", 5, _page, "a.*,b.FlowName,c.CName", stringBuilder.ToString(), "ApplyTime DESC", null).Tables[0];
			List<wpsl_apply_check.applylistinfo> list = new List<wpsl_apply_check.applylistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string flg;
					if (this.bll_flowcheck.ExistsbyFlowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString(), new Guid(this._ac.UserId)))
					{
						flg = "true";
					}
					else
					{
						flg = "false";
					}
					wpsl_apply_check.applylistinfo applylistinfo = new wpsl_apply_check.applylistinfo();
					applylistinfo.Title = dataRow["Title"].ToString();
					applylistinfo.applyno = dataRow["ApplyNo"].ToString();
					applylistinfo.applydate = dataRow["ApplyTime"].ToString();
					applylistinfo.StatusCode = dataRow["StatusCode"].ToString();
					applylistinfo.flg = flg;
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1))
					{
						applylistinfo.checkitem = "";
						if (dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 9.ToString() || dataRow["StatusCode"].ToString() == 5.ToString() || dataRow["StatusCode"].ToString() == 2.ToString() || dataRow["StatusCode"].ToString() == 3.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["ApplyNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								applylistinfo.checkuser = cname;
							}
						}
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							applylistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					list.Add(applylistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._applylist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_apply a left join wpsl_flow_detail b on a.FlowCode = b.FlowCode and a.FlowId = b.FlowId left join aspnet_Membership c on a.Applier = c.UserId", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003A58 File Offset: 0x00001C58
		private string GetApplyList(string _userId, int _page, int _columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			wpsl_apply_check.applylist applylist = new wpsl_apply_check.applylist();
			if (!string.IsNullOrEmpty(_userId))
			{
				stringBuilder.Append(string.Concat(new object[]
				{
					" ColumnID =",
					_columnId,
					" and Applier='",
					_userId,
					"'"
				}));
			}
			DataTable dataTable = GetRecordByPageOrder.GetList("wpsl_apply", 5, _page, "*", stringBuilder.ToString(), "ApplyTime DESC", null).Tables[0];
			List<wpsl_apply_check.applylistinfo> list = new List<wpsl_apply_check.applylistinfo>();
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					wpsl_apply_check.applylistinfo applylistinfo = new wpsl_apply_check.applylistinfo();
					applylistinfo.Title = dataRow["Title"].ToString();
					applylistinfo.applyno = dataRow["ApplyNo"].ToString();
					applylistinfo.applydate = dataRow["ApplyTime"].ToString();
					applylistinfo.StatusCode = dataRow["StatusCode"].ToString();
					if (dataRow["StatusCode"].ToString() != Convert.ToString(1))
					{
						applylistinfo.checkitem = "";
						if (dataRow["StatusCode"].ToString() == 4.ToString() || dataRow["StatusCode"].ToString() == 9.ToString() || dataRow["StatusCode"].ToString() == 5.ToString() || dataRow["StatusCode"].ToString() == 2.ToString() || dataRow["StatusCode"].ToString() == 3.ToString())
						{
							DataSet list2 = this.bll_record.GetList(1, string.Concat(new object[]
							{
								"ColumnId=",
								_columnId,
								" AND MapNo ='",
								dataRow["ApplyNo"].ToString(),
								"' AND FlowId='",
								dataRow["FlowId"],
								"' AND FlowCode='",
								dataRow["FlowCode"],
								"'"
							}), "CheckTime desc");
							if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
							{
								string cname = this.bll_users.GetCName(new Guid(list2.Tables[0].Rows[0]["Checker"].ToString()));
								applylistinfo.checkuser = cname;
							}
						}
					}
					else
					{
						this.model_flow_detail = this.bll_flow_detail.GetModelByflowIdCode(new Guid(dataRow["FlowId"].ToString()), dataRow["FlowCode"].ToString());
						if (this.model_flow_detail != null)
						{
							applylistinfo.checkitem = this.model_flow_detail.FlowName;
						}
					}
					list.Add(applylistinfo);
				}
				catch (Exception)
				{
				}
			}
			applylist._applylist = list;
			applylist.totalCount = GetRecordByPageOrder.GetCount("wpsl_apply", stringBuilder.ToString(), null);
			applylist.totalPages = (applylist.totalCount + 5 - 1) / 5;
			if (applylist.totalPages == 0)
			{
				applylist.totalCount = 0;
				applylist.totalPages = 1;
			}
			return JsonConvert.SerializeObject(applylist);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00003EBC File Offset: 0x000020BC
		private void getflowview(HttpContext context)
		{
			string text = context.Request.Form["ApplyNo"];
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				DataTable dataTable = this.bll_apply_records.GetRecordinfo(text).Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					stringBuilder.Append("<h5>审批流程</h5>");
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						num++;
						stringBuilder.Append("<div class='col-xs-12' style='padding-left:0;'>");
						YunEdu.Model.aspnet_Membership model = new YunEdu.BLL.aspnet_Membership().GetModel(new Guid(dataRow["Modifier"].ToString()));
						if (model != null)
						{
							if (dataRow["StatusCode"].ToString() == Convert.ToString(3) || dataRow["StatusCode"].ToString() == Convert.ToString(4) || dataRow["StatusCode"].ToString() == Convert.ToString(5))
							{
								if (dataRow["StatusCode"].ToString() == Convert.ToString(3))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								}
								else
								{
									stringBuilder.Append("<li><span class='npic'>&nbsp！</span>");
								}
								stringBuilder.Append("<span>" + model.CName + "·");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(3))
								{
									stringBuilder.Append("已同意</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(4))
								{
									stringBuilder.Append("已驳回</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(5))
								{
									stringBuilder.Append("已废弃</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								if (dataRow["CheckId"] != null && !string.IsNullOrEmpty(dataRow["CheckId"].ToString()))
								{
									this.mdoel_checkrecord = this.bll_checkrecord.GetModel(new Guid(dataRow["CheckId"].ToString()));
									if (this.mdoel_checkrecord != null)
									{
										stringBuilder.AppendLine("<li style='padding-left: 20px;'><span>" + this.mdoel_checkrecord.Reason + "</span></li>");
									}
								}
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(8) || dataRow["StatusCode"].ToString() == Convert.ToString(10) || dataRow["StatusCode"].ToString() == Convert.ToString(6))
							{
								if (dataRow["StatusCode"].ToString() != Convert.ToString(10))
								{
									stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								}
								else
								{
									stringBuilder.Append("<li><span class='npic'>&nbsp！</span>");
								}
								stringBuilder.Append("<span>" + model.CName + "·");
								if (dataRow["StatusCode"].ToString() == Convert.ToString(8))
								{
									stringBuilder.Append("待领取</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(10))
								{
									stringBuilder.Append("已撤回</span>");
								}
								if (dataRow["StatusCode"].ToString() == Convert.ToString(6))
								{
									stringBuilder.Append("待发放</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(1))
							{
								stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								stringBuilder.Append("<span>" + model.CName + "·");
								if (num > 1)
								{
									stringBuilder.Append("提交</span>");
								}
								else
								{
									stringBuilder.Append("开始</span>");
								}
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(9))
							{
								stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								stringBuilder.Append("<span>" + model.CName + "·");
								stringBuilder.Append("领取结束</span>");
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
							else if (dataRow["StatusCode"].ToString() == Convert.ToString(7))
							{
								stringBuilder.Append("<li><span class='pic' >&nbsp√</span>");
								stringBuilder.Append("<span>" + model.CName + "·");
								stringBuilder.Append("已发放</span>");
								stringBuilder.Append("<span style='float:right;'>" + string.Format("{0:yyyy-MM-dd HH:mm:ss}", dataRow["ModifTime"]) + "</span></li>");
								stringBuilder.AppendLine("<li style='padding-left: 20px;'><span></span></li>");
							}
						}
						stringBuilder.Append("</div>");
						stringBuilder.Append("<div class='line'>&nbsp</div>");
					}
				}
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000045C4 File Offset: 0x000027C4
		private void applyCheckrect(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["ApplyNo"];
			string g = context.Request.Form["userId"];
			string reason = context.Request.Form["remark"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_apply.FlowId;
					this.model_record.FlowCode = this.model_apply.FlowCode;
					this.model_record.Checker = new Guid(g);
					this.model_record.CheckResult = new int?(1);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_apply.ApplyNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_apply.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
							this.model_apply_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_apply_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_apply_recods.FlowCode = this.model_apply.FlowCode;
							this.model_apply_recods.FlowId = this.model_apply.FlowId;
							this.model_apply_recods.Modifier = new Guid(g);
							this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
							this.model_apply_recods.StatusCode = Convert.ToString(4);
							this.model_apply_recods.CheckId = this.model_record.Id;
							this.bll_apply_records.Add(this.model_apply_recods);
							this.model_apply.StatusCode = Convert.ToString(2);
							this.bll_apply.UpdateApply(this.model_apply);
							s = "驳回成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_apply.Applier);
							if (model2 != null)
							{
								string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_apply_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申领审核结果";
								qyArticlesNews.description = "您的申领物品被驳回！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_apply_list.html?MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_apply.Applier);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "驳回失败！";
						}
					}
					else
					{
						s = "驳回失败，流程未启用！";
					}
				}
				else
				{
					s = "驳回失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000049E8 File Offset: 0x00002BE8
		private void applyCheck(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["ApplyNo"];
			string g = context.Request.Form["userId"];
			string reason = context.Request.Form["remark"];
			string a = context.Request.Form["ischeck"];
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					this.model_record.ColumnId = this._ac.modelAreaUser.ColumnID;
					this.model_record.ColumnPath = this._ac.modelAreaUser.ColumnPath;
					this.model_record.FlowId = this.model_apply.FlowId;
					this.model_record.FlowCode = this.model_apply.FlowCode;
					this.model_record.Checker = new Guid(g);
					this.model_record.CheckResult = new int?(1);
					this.model_record.CheckTime = new DateTime?(DateTime.Now);
					this.model_record.MapNo = this.model_apply.ApplyNo;
				}
				this.model_record.Reason = reason;
				WPSL.Model.wpsl_flows model = new WPSL.BLL.wpsl_flows().GetModel(this.model_apply.FlowId);
				if (model != null)
				{
					if (model.IsEnable)
					{
						if (this.bll_record.Add(this.model_record))
						{
							this.model_apply_recods.ApplyNo = this.model_apply.ApplyNo;
							this.model_apply_recods.ColumnId = this._ac.modelAreaUser.ColumnID;
							this.model_apply_recods.ColumnPath = this._ac.modelAreaUser.ColumnPath;
							this.model_apply_recods.FlowCode = this.model_apply.FlowCode;
							this.model_apply_recods.FlowId = this.model_apply.FlowId;
							this.model_apply_recods.Modifier = new Guid(g);
							this.model_apply_recods.ModifTime = new DateTime?(DateTime.Now);
							if (this.bll_flow_detail.ExistsbyFlowIdCode(this.model_apply.FlowId, (int.Parse(this.model_apply.FlowCode) + 1).ToString()))
							{
								if (a == "true")
								{
									this.model_apply.FlowCode = (int.Parse(this.model_apply.FlowCode) + 1).ToString();
									this.model_apply_recods.StatusCode = Convert.ToString(3);
									this.model_apply_recods.CheckId = this.model_record.Id;
									this.bll_apply_records.Add(this.model_apply_recods);
									DataTable dataTable = this.bll_flowcheck.GetdataList(this.model_apply.FlowId, int.Parse(this.model_apply.FlowCode).ToString()).Tables[0];
									if (dataTable != null && dataTable.Rows.Count > 0)
									{
										string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_apply_check_detial.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
										string text3 = string.Empty;
										int num = 0;
										foreach (object obj in dataTable.Rows)
										{
											DataRow dataRow = (DataRow)obj;
											num++;
											text3 = text3 + dataRow["UserName"].ToString() + "|";
											if (num % 100 == 0 || num == dataTable.Rows.Count)
											{
												QyNewsMessage qyNewsMessage = new QyNewsMessage();
												QyArticlesNews qyArticlesNews = new QyArticlesNews();
												text3 = text3.Substring(0, text3.Length - 1);
												qyArticlesNews.title = "物品申领审核";
												qyArticlesNews.description = "您有一个物品申领待审核！";
												qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
												qyArticlesNews.url = string.Concat(new string[]
												{
													context.Request.Url.Authority,
													"/m/wpsl/wpsl_apply_check_detial.html?ApplyNo=",
													text,
													"&MenuId=",
													text2
												});
												qyNewsMessage.news.articles.Add(qyArticlesNews);
												qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
												qyNewsMessage.touser = text3;
												qyNewsMessage.toparty = null;
												qyNewsMessage.totag = null;
												QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
												text3 = "";
											}
										}
									}
								}
								else
								{
									this.model_apply_recods.StatusCode = Convert.ToString(3);
									this.model_apply_recods.CheckId = this.model_record.Id;
									this.bll_apply_records.Add(this.model_apply_recods);
									this.model_apply.StatusCode = Convert.ToString(3);
								}
							}
							else
							{
								this.model_apply_recods.StatusCode = Convert.ToString(3);
								this.model_apply_recods.CheckId = this.model_record.Id;
								this.bll_apply_records.Add(this.model_apply_recods);
								this.model_apply.StatusCode = Convert.ToString(3);
							}
							this.bll_apply.UpdateApply(this.model_apply);
							s = "审核成功！";
							YunEdu.Model.aspnet_Users model2 = new YunEdu.BLL.aspnet_Users().GetModel(this.model_apply.Applier);
							if (model2 != null)
							{
								string text2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/wpsl/wpsl_apply_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								qyArticlesNews.title = "物品申领审核结果";
								qyArticlesNews.description = "您的申领已经审核通过！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/wpsl/wpsl_apply_list.html?MenuId=" + text2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_apply.Applier);
								qyNewsMessage.touser = userName;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
							}
						}
						else
						{
							s = "审核失败！";
						}
					}
					else
					{
						s = "审核失败，流程未启用！";
					}
				}
				else
				{
					s = "审核失败，流程已被删除！";
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00005198 File Offset: 0x00003398
		private void getapplyinfo(HttpContext context)
		{
			string text = context.Request.Form["ApplyNo"];
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			string s = "";
			string text6 = "";
			string text7 = "";
			string value = "false";
			string value2 = "true";
			if (!string.IsNullOrEmpty(text))
			{
				this.model_apply = this.bll_apply.GetModel(text);
				if (this.model_apply != null)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (this.bll_flowcheck.ExistsbyFlowIdCode(this.model_apply.FlowId, this.model_apply.FlowCode, new Guid(this._ac.UserId)))
					{
						value = "true";
					}
					else
					{
						value = "false";
					}
					if (!this.bll_flow_detail.ExistsbyFlowIdCode(this.model_apply.FlowId, (int.Parse(this.model_apply.FlowCode) + 1).ToString()))
					{
						value2 = "false";
					}
					if (this.model_apply.DeptId != null)
					{
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this._ac.UserId));
						DataSet list = new YunEdu.BLL.JC_TeacherDept().GetList("TeacherNo='" + modelByUserId.UserNo + "'");
						DataTable dataTable = this.bll_apply.GetList("DeptName,b.ID", "dbo.JC_TeacherDept a left join dbo.JC_Department b on a.DeptId=b.ID", "TeacherNo='" + modelByUserId.UserNo + "'").Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								object obj2 = text7;
								text7 = string.Concat(new object[]
								{
									obj2,
									"<option value ='",
									dataRow["ID"],
									"'>",
									dataRow["DeptName"],
									"</option>"
								});
							}
						}
						YunEdu.Model.JC_Department model = new YunEdu.BLL.JC_Department().GetModel(Convert.ToInt32(this.model_apply.DeptId));
						if (model != null)
						{
							dictionary.Add("deptCname", model.DeptName);
						}
						dictionary.Add("deptname", text7);
						dictionary.Add("_deptId", this.model_apply.DeptId.ToString());
					}
					dictionary.Add("Title", this.model_apply.Title);
					this.model_mbp = this.bll_mbp.GetModel(this.model_apply.Applier);
					if (this.model_mbp != null)
					{
						dictionary.Add("username", this.model_mbp.CName);
					}
					dictionary.Add("applyno", text);
					dictionary.Add("applydate", this.model_apply.ApplyTime.Value.ToString("yyyy/MM/dd HH:mm"));
					dictionary.Add("reason", this.model_apply.Reason);
					DataTable dataTable2 = this.bll_applygoods.GetListbyapplyNo(text).Tables[0];
					if (dataTable2 != null && dataTable2.Rows.Count > 0)
					{
						foreach (object obj3 in dataTable2.Rows)
						{
							DataRow dataRow = (DataRow)obj3;
							this.model_goodsimage = this.bll_goodsimage.GetModel(dataRow["SerialNo"].ToString());
							if (this.model_goodsimage != null)
							{
								if (this.model_goodsimage.Image != "")
								{
									text2 = text2 + this.model_goodsimage.Image + "|";
								}
								else
								{
									text2 += "/m/wpsl/images/timg.jpg|";
								}
							}
							else
							{
								text2 += "/m/wpsl/images/timg.jpg|";
							}
							this.model_goods = this.bll_goods.GetModel(dataRow["SerialNo"].ToString());
							if (this.model_goods != null)
							{
								text4 = text4 + this.model_goods.Name + "|";
								string text8 = text6;
								text6 = string.Concat(new string[]
								{
									text8,
									dataRow["SerialNo"].ToString(),
									",",
									this.model_goods.Name,
									",",
									dataRow["Num"].ToString(),
									"|"
								});
							}
							text3 = text3 + dataRow["SerialNo"].ToString() + "|";
							text5 = text5 + dataRow["Num"].ToString() + "|";
						}
					}
					dictionary.Add("flg", value);
					dictionary.Add("flag", value2);
					dictionary.Add("images", text2);
					dictionary.Add("goodsName", text4);
					dictionary.Add("serialNo", text3);
					dictionary.Add("applyNum", text5);
					dictionary.Add("StatusCode", this.model_apply.StatusCode);
					dictionary.Add("ApplyGoods", text6);
					s = JsonConvert.SerializeObject(dictionary);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00005824 File Offset: 0x00003A24
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000001 RID: 1
		private const int PageSize = 5;

		// Token: 0x04000002 RID: 2
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000003 RID: 3
		private WPSL.Model.wpsl_apply model_apply = new WPSL.Model.wpsl_apply();

		// Token: 0x04000004 RID: 4
		private WPSL.BLL.wpsl_apply bll_apply = new WPSL.BLL.wpsl_apply();

		// Token: 0x04000005 RID: 5
		private WPSL.Model.wpsl_check_records model_record = new WPSL.Model.wpsl_check_records();

		// Token: 0x04000006 RID: 6
		private WPSL.BLL.wpsl_check_records bll_record = new WPSL.BLL.wpsl_check_records();

		// Token: 0x04000007 RID: 7
		private WPSL.Model.wpsl_flow_detail model_flow_detail = new WPSL.Model.wpsl_flow_detail();

		// Token: 0x04000008 RID: 8
		private WPSL.BLL.wpsl_flow_detail bll_flow_detail = new WPSL.BLL.wpsl_flow_detail();

		// Token: 0x04000009 RID: 9
		private WPSL.Model.wpsl_apply_records model_apply_recods = new WPSL.Model.wpsl_apply_records();

		// Token: 0x0400000A RID: 10
		private WPSL.BLL.wpsl_apply_records bll_apply_records = new WPSL.BLL.wpsl_apply_records();

		// Token: 0x0400000B RID: 11
		private YunEdu.Model.aspnet_Membership model_mbp = new YunEdu.Model.aspnet_Membership();

		// Token: 0x0400000C RID: 12
		private YunEdu.BLL.aspnet_Membership bll_mbp = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x0400000D RID: 13
		private WPSL.Model.wpsl_apply_goods model_applygoods = new WPSL.Model.wpsl_apply_goods();

		// Token: 0x0400000E RID: 14
		private WPSL.BLL.wpsl_apply_goods bll_applygoods = new WPSL.BLL.wpsl_apply_goods();

		// Token: 0x0400000F RID: 15
		private WPSL.Model.wpsl_good_images model_goodsimage = new WPSL.Model.wpsl_good_images();

		// Token: 0x04000010 RID: 16
		private WPSL.BLL.wpsl_good_images bll_goodsimage = new WPSL.BLL.wpsl_good_images();

		// Token: 0x04000011 RID: 17
		private WPSL.Model.wpsl_goods model_goods = new WPSL.Model.wpsl_goods();

		// Token: 0x04000012 RID: 18
		private WPSL.BLL.wpsl_goods bll_goods = new WPSL.BLL.wpsl_goods();

		// Token: 0x04000013 RID: 19
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000014 RID: 20
		private WPSL.Model.wpsl_flow_checker model_flowcheck = new WPSL.Model.wpsl_flow_checker();

		// Token: 0x04000015 RID: 21
		private WPSL.BLL.wpsl_flow_checker bll_flowcheck = new WPSL.BLL.wpsl_flow_checker();

		// Token: 0x04000016 RID: 22
		private WPSL.Model.wpsl_check_records mdoel_checkrecord = new WPSL.Model.wpsl_check_records();

		// Token: 0x04000017 RID: 23
		private WPSL.BLL.wpsl_check_records bll_checkrecord = new WPSL.BLL.wpsl_check_records();

		// Token: 0x04000018 RID: 24
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000019 RID: 25
		private string _type = "";

		// Token: 0x02000003 RID: 3
		public class applylistinfo
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x06000011 RID: 17 RVA: 0x00005954 File Offset: 0x00003B54
			// (set) Token: 0x06000012 RID: 18 RVA: 0x0000596B File Offset: 0x00003B6B
			public string Title { get; set; }

			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000013 RID: 19 RVA: 0x00005974 File Offset: 0x00003B74
			// (set) Token: 0x06000014 RID: 20 RVA: 0x0000598B File Offset: 0x00003B8B
			public string applyno { get; set; }

			// Token: 0x17000004 RID: 4
			// (get) Token: 0x06000015 RID: 21 RVA: 0x00005994 File Offset: 0x00003B94
			// (set) Token: 0x06000016 RID: 22 RVA: 0x000059AB File Offset: 0x00003BAB
			public string applydate { get; set; }

			// Token: 0x17000005 RID: 5
			// (get) Token: 0x06000017 RID: 23 RVA: 0x000059B4 File Offset: 0x00003BB4
			// (set) Token: 0x06000018 RID: 24 RVA: 0x000059CB File Offset: 0x00003BCB
			public string StatusCode { get; set; }

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x06000019 RID: 25 RVA: 0x000059D4 File Offset: 0x00003BD4
			// (set) Token: 0x0600001A RID: 26 RVA: 0x000059EB File Offset: 0x00003BEB
			public string checkitem { get; set; }

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x0600001B RID: 27 RVA: 0x000059F4 File Offset: 0x00003BF4
			// (set) Token: 0x0600001C RID: 28 RVA: 0x00005A0B File Offset: 0x00003C0B
			public string checkuser { get; set; }

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x0600001D RID: 29 RVA: 0x00005A14 File Offset: 0x00003C14
			// (set) Token: 0x0600001E RID: 30 RVA: 0x00005A2B File Offset: 0x00003C2B
			public string flg { get; set; }
		}

		// Token: 0x02000004 RID: 4
		public class applylist
		{
			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000020 RID: 32 RVA: 0x00005A3C File Offset: 0x00003C3C
			// (set) Token: 0x06000021 RID: 33 RVA: 0x00005A53 File Offset: 0x00003C53
			public List<wpsl_apply_check.applylistinfo> _applylist { get; set; }

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000022 RID: 34 RVA: 0x00005A5C File Offset: 0x00003C5C
			// (set) Token: 0x06000023 RID: 35 RVA: 0x00005A73 File Offset: 0x00003C73
			public int totalPages { get; set; }

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000024 RID: 36 RVA: 0x00005A7C File Offset: 0x00003C7C
			// (set) Token: 0x06000025 RID: 37 RVA: 0x00005A93 File Offset: 0x00003C93
			public int totalCount { get; set; }
		}
	}
}
