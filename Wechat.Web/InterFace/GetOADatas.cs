using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using Newtonsoft.Json;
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

namespace Wechat.Web.InterFace
{
	// Token: 0x02000018 RID: 24
	public class GetOADatas : IHttpHandler
	{
		// Token: 0x0600006D RID: 109 RVA: 0x0000ACC4 File Offset: 0x00008EC4
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			}
			string text = context.Request.QueryString["type"];
			this.GetAppPath();
			string text2 = text;
			switch (text2)
			{
			case "getservice":
				context.Response.Write(this._apiPath);
				break;
			case "getuser":
				this.GetUser(context);
				break;
			case "gongwen_search":
				this.GonWenSearch(context);
				break;
			case "gongwen_check":
				this.GonWenCheck(context);
				break;
			case "gongwencu":
				this.DoGongWenCu(context);
				break;
			case "workcheck":
				this.GetWorkCheck(context);
				break;
			case "worklevel":
				this.DoWorkLevel(context);
				break;
			case "mailcu":
				this.DoMailCu(context);
				break;
			case "goodscu":
				this.DoGoodInfoCu(context);
				break;
			case "goods_search":
				this.GoodsSearch(context);
				break;
			case "goods_repair":
				this.GoodsRepair(context);
				break;
			case "mail_search":
				this.DoMailSearch(context);
				break;
			case "repair_search":
				this.GoodsRepairSearch(context);
				break;
			case "repair_check":
				this.GoodsRepairCheck(context);
				break;
			case "repair_fixed":
				this.GoodsRepairFixed(context);
				break;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000AF24 File Offset: 0x00009124
		private void GetAppPath()
		{
			YunEdu.BLL.OAuth_WebSites oauth_WebSites = new YunEdu.BLL.OAuth_WebSites();
			if (oauth_WebSites.GetRecordCount("AppKey='" + this._appkey + "'") > 0)
			{
				YunEdu.Model.OAuth_WebSites oauth_WebSites2 = oauth_WebSites.GetModelList("AppKey='" + this._appkey + "'")[0];
				string siteDomain = oauth_WebSites2.SiteDomain;
				if (siteDomain != "")
				{
					this._apiPath = siteDomain;
				}
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000AFA4 File Offset: 0x000091A4
		private void GetUser(HttpContext context)
		{
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = string.Empty;
				string text5 = string.Empty;
				if (!string.IsNullOrEmpty(this.userId))
				{
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(this.userId));
					DataSet areaInfo = new YunEdu.BLL.BM_Areas().GetAreaInfo(new Guid(this.userId));
					if (areaInfo.Tables[0].Rows.Count > 0)
					{
						text = areaInfo.Tables[0].Rows[0]["ColumnPath"].ToString();
						text2 = areaInfo.Tables[0].Rows[0]["ColumnId"].ToString();
					}
					if (this._adminComoon.RoleLevel.Contains(4.ToString()))
					{
						if (this._adminComoon.RoleLevel.Contains(6.ToString()))
						{
							YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this.userId));
							DataSet list = new YunEdu.BLL.JC_TeacherDept().GetList("TeacherNo='" + modelByUserId.UserNo + "'");
							text4 = ((list.Tables[0].Rows.Count > 0) ? list.Tables[0].Rows[0]["DeptId"].ToString() : string.Empty);
							if (!string.IsNullOrEmpty(modelByUserId.MobilePhone))
							{
								text3 = DESEncrypt.Decrypt(modelByUserId.MobilePhone);
							}
						}
						else if (areaInfo.Tables[0].Rows.Count > 0)
						{
							text3 = areaInfo.Tables[0].Rows[0]["Phone"].ToString();
						}
					}
					else if (this._adminComoon.RoleLevel.Contains(6.ToString()))
					{
						YunEdu.Model.UserInfos modelByUserId = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this.userId));
						DataSet list = new YunEdu.BLL.JC_TeacherDept().GetList("TeacherNo='" + modelByUserId.UserNo + "'");
						text4 = ((list.Tables[0].Rows.Count > 0) ? list.Tables[0].Rows[0]["DeptId"].ToString() : string.Empty);
						if (!string.IsNullOrEmpty(modelByUserId.MobilePhone))
						{
							text3 = DESEncrypt.Decrypt(modelByUserId.MobilePhone);
						}
					}
					if (!string.IsNullOrEmpty(text4))
					{
						YunEdu.Model.JC_Department model = new YunEdu.BLL.JC_Department().GetModel(int.Parse(text4));
						if (model != null)
						{
							text5 = model.DeptName;
						}
						else
						{
							text5 = "无部门";
						}
					}
					context.Response.Write(string.Concat(new string[]
					{
						"{\"userName\":\"",
						cname,
						"\",\"userId\":\"",
						this.userId,
						"\",\"columnPath\":\"",
						text,
						"\",\"columnId\":\"",
						text2,
						"\",\"deptName\":\"",
						text5,
						"\",\"Phone\":\"",
						text3,
						"\"}"
					}));
				}
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000B3BC File Offset: 0x000095BC
		private void GonWenSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/office/mydoc", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000B494 File Offset: 0x00009694
		private void GonWenCheck(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["id"];
			string text2 = context.Request.Form["tongguo"];
			string value = context.Request.Form["remark"];
			string text3 = context.Request.Form["type"];
			string value2 = context.Request.Form["rUser"];
			string str = context.Request.Form["rUserName"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("id", text);
			this.dict.Add("remark", value);
			this.dict.Add("tongguo", text2);
			this.dict.Add("UserId", this.userId);
			this.dict.Add("type", text3);
			this.dict.Add("CheckUser", value2);
			System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient();
			httpClient.BaseAddress = new Uri(this._apiPath);
			httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			HttpResponseMessage result = httpClient.PostAsJsonAsync("api/office/docinfo", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				string cname = this.bllUser.GetCName(new Guid(this.userId));
				GetOADatas.GongWen gongWen = JsonConvert.DeserializeObject<GetOADatas.GongWen>(httpClient.GetStringAsync("api/office/docinfo/" + this.userId + "/" + text).Result.Replace("\\\"", "\"").Replace("\"{", "{").Replace("}\"", "}"));
				string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				if (gongWen != null)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = gongWen.GongWenTitle;
					qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
					qyArticlesNews.url = "http://" + context.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str2;
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
					qyNewsMessage.touser = new YunEdu.BLL.aspnet_Users().GetModel(new Guid(gongWen.SendUserId)).UserName;
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
					if (text2 == "1" && text3 == "1")
					{
						qyArticlesNews.description = cname + " 审核公文 通过！";
						qyNewsMessage.news.articles.Add(qyArticlesNews);
					}
					else if (text2 == "1" && text3 == "2")
					{
						qyArticlesNews.description = cname + " 审核公文 通过！转交下一人处理：" + str + "。";
						qyNewsMessage.news.articles.Add(qyArticlesNews);
					}
					else if (text2 == "2" && text3 == "1")
					{
						qyArticlesNews.description = cname + " 审核公文 不通过！";
						qyNewsMessage.news.articles.Add(qyArticlesNews);
					}
					else if (text2 == "2" && text3 == "2")
					{
						qyArticlesNews.description = cname + " 审核公文 不通过！转交下一人处理：" + str + "。";
						qyNewsMessage.news.articles.Add(qyArticlesNews);
					}
					QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
				}
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000B908 File Offset: 0x00009B08
		private void DoGongWenCu(HttpContext context)
		{
			string text = "";
			string text2 = context.Request.Form["rUser"];
			string text3 = context.Request.Form["txtTitle"];
			string text4 = string.IsNullOrEmpty(context.Request.Form["canZhuanfa"]) ? "off" : context.Request.Form["canZhuanfa"];
			string value = context.Request.Form["txtContent"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("ReceiverId", text2);
			this.dict.Add("Title", text3);
			this.dict.Add("IsZhuanfa", text4.Equals("on") ? "1" : "0");
			this.dict.Add("Content", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/office/gongwencu", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				text = result.Content.ReadAsStringAsync().Result;
				if (text == "\"success\"")
				{
					text2 = text2.Substring(0, text2.Length - 1);
					string[] array = text2.Split(new char[]
					{
						','
					});
					string text5 = "";
					string text6 = "";
					string tname = this.bllUserInfos.GetModelByUserId(new Guid(this.userId)).TName;
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					List<string> list = new List<string>();
					foreach (string str2 in array)
					{
						text6 = text6 + "'" + str2 + "',";
					}
					text6 = text6.Substring(0, text6.Length - 1);
					int num = 0;
					List<YunEdu.Model.aspnet_Users> modelList = this.bllUser.GetModelList(string.Format("UserId in ({0})", text6));
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num++;
						text5 = text5 + aspnet_Users.UserName + "|";
						if (num % 100 == 0 || num == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text5 = text5.Substring(0, text5.Length - 1);
							if (text3.Length > 18)
							{
								text3 = text3.Substring(0, 18) + "...";
							}
							qyArticlesNews.title = text3;
							qyArticlesNews.description = tname + "给您发送了一份公文。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = "http://" + context.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
							qyNewsMessage.touser = text5;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
							text5 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000BD64 File Offset: 0x00009F64
		private void GetWorkCheck(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["star"];
			string value2 = context.Request.Form["end"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("star", value);
			this.dict.Add("end", value2);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/office/workcheck", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000BE68 File Offset: 0x0000A068
		private void DoWorkLevel(HttpContext context)
		{
			string text = "";
			string text2 = context.Request.Form["txtName"];
			string text3 = context.Request.Form["rUser"];
			string value = context.Request.Form["stLeaveType"];
			string value2 = context.Request.Form["txtBeginTime"];
			string value3 = context.Request.Form["txtEndTime"];
			string value4 = context.Request.Form["remark"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("name", text2);
			this.dict.Add("checkUser", text3);
			this.dict.Add("type", value);
			this.dict.Add("begintime", value2);
			this.dict.Add("endtime", value3);
			this.dict.Add("remark", value4);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/office/worklevel", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				text = result.Content.ReadAsStringAsync().Result;
				if (text == "\"success\"")
				{
					string text4 = "";
					string text5 = "";
					string tname = this.bllUserInfos.GetModelByUserId(new Guid(this.userId)).TName;
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/worklevel.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					List<string> list = new List<string>();
					text5 = text5 + "'" + text3 + "'";
					int num = 0;
					List<YunEdu.Model.aspnet_Users> modelList = this.bllUser.GetModelList(string.Format("UserId in ({0})", text5));
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num++;
						text4 = text4 + aspnet_Users.UserName + "|";
						if (num % 100 == 0 || num == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text4 = text4.Substring(0, text4.Length - 1);
							if (text2.Length > 18)
							{
								text2 = text2.Substring(0, 18) + "...";
							}
							qyArticlesNews.title = text2;
							qyArticlesNews.description = tname + "给您发送了一条请假申请。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/office/worklevel.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = text4;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
							text4 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000C274 File Offset: 0x0000A474
		private void DoMailCu(HttpContext context)
		{
			string text = "";
			string text2 = context.Request.Form["rUser"];
			string text3 = context.Request.Form["txtTitle"];
			string text4 = string.IsNullOrEmpty(context.Request.Form["isImportant"]) ? "off" : context.Request.Form["isImportant"];
			string text5 = string.IsNullOrEmpty(context.Request.Form["chIsHuizhi"]) ? "off" : context.Request.Form["chIsHuizhi"];
			string value = context.Request.Form["txtContent"];
			string value2 = context.Request.Form["flag"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("ReceiverId", text2);
			this.dict.Add("Title", text3);
			this.dict.Add("IsImportant", text4.Equals("on") ? "1" : "0");
			this.dict.Add("IsHuiZhi", text5.Equals("on") ? "1" : "0");
			this.dict.Add("Content", value);
			this.dict.Add("flag", value2);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/mail/sendmail", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				text = result.Content.ReadAsStringAsync().Result;
				if (text == "\"success\"")
				{
					text2 = text2.Substring(0, text2.Length - 1);
					string[] array = text2.Split(new char[]
					{
						','
					});
					string text6 = "";
					string text7 = "";
					string tname = this.bllUserInfos.GetModelByUserId(new Guid(this.userId)).TName;
					string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/mail/mail_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
					List<string> list = new List<string>();
					foreach (string str2 in array)
					{
						text7 = text7 + "'" + str2 + "',";
					}
					text7 = text7.Substring(0, text7.Length - 1);
					int num = 0;
					List<YunEdu.Model.aspnet_Users> modelList = this.bllUser.GetModelList(string.Format("UserId in ({0})", text7));
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num++;
						text6 = text6 + aspnet_Users.UserName + "|";
						if (num % 100 == 0 || num == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							text6 = text6.Substring(0, text6.Length - 1);
							if (text3.Length > 18)
							{
								text3 = text3.Substring(0, 18) + "...";
							}
							qyArticlesNews.title = text3;
							qyArticlesNews.description = tname + "给您发送了一封邮件。";
							qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/mail/mail_list.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的邮件, "");
							qyNewsMessage.touser = text6;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
							text6 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000C75C File Offset: 0x0000A95C
		private void DoGoodInfoCu(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["txtNo"];
			string value2 = context.Request.Form["txtGoodsName"];
			string value3 = context.Request.Form["txtSpecification"];
			string value4 = context.Request.Form["txtJiLiang"];
			string value5 = context.Request.Form["txtGoodsCount"];
			string value6 = context.Request.Form["txtGoodPrice"];
			string value7 = context.Request.Form["stLeaveType"];
			string value8 = context.Request.Form["txtBeizhu"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("GoodsID", "");
			this.dict.Add("No", value);
			this.dict.Add("GoodsName", value2);
			this.dict.Add("Specification", value3);
			this.dict.Add("JiLiang", value4);
			this.dict.Add("GoodsCount", value5);
			this.dict.Add("GoodPrice", value6);
			this.dict.Add("State", value7);
			this.dict.Add("Beizhu", value8);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodscu", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000C974 File Offset: 0x0000AB74
		private void GoodsSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodslist", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000CA4C File Offset: 0x0000AC4C
		private void GoodsRepair(HttpContext context)
		{
			string text = "";
			string value = context.Request.Form["txtNo"];
			string value2 = context.Request.Form["txtName"];
			string value3 = context.Request.Form["txtWuPin"];
			string text2 = context.Request.Form["txtBxUser"];
			string value4 = context.Request.Form["txtBxDate"];
			string value5 = context.Request.Form["txtJhDate"];
			string value6 = context.Request.Form["txtRemark"];
			string value7 = context.Request.Form["rUser"];
			string value8 = context.Request.Form["txtPlace"];
			string str = context.Request.Form["wupinName"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("UserId", this.userId);
			this.dict.Add("No", value);
			this.dict.Add("RepairName", value2);
			this.dict.Add("BxDate", value4);
			this.dict.Add("UserName", text2);
			this.dict.Add("JihuaDate", value5);
			this.dict.Add("Remark", value6);
			this.dict.Add("WuPin", value3);
			this.dict.Add("CheckUser", value7);
			this.dict.Add("Place", value8);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodsrepair", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				text = result.Content.ReadAsStringAsync().Result;
				if (text == "\"success\"")
				{
					string roleName = "oaSchoolAdmin";
					Guid applicationId = this.bll_application.GetApplicationId("OA");
					DataSet list = this.bllUser.GetList(applicationId, this._adminComoon.modelAreaUser.ColumnID, roleName);
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string text3 = string.Empty;
						int num = 0;
						foreach (object obj in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num++;
							text3 = text3 + dataRow["UserName"].ToString() + "|";
							if (num % 100 == 0 || num == list.Tables[0].Rows.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								text3 = text3.Substring(0, text3.Length - 1);
								qyArticlesNews.title = "物品维修申请";
								qyArticlesNews.description = text2 + "申请维修" + str + "，待审核！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage.touser = text3;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
								text3 = "";
							}
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000CF2C File Offset: 0x0000B12C
		private void GoodsRepairSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			string value2 = context.Request.Form["page"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			this.dict.Add("Page", value2);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodsrepairlist/", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000D030 File Offset: 0x0000B230
		private void GoodsRepairCheck(HttpContext context)
		{
			string a = "";
			string value = context.Request.Form["repairId"];
			string text = context.Request.Form["check"];
			string value2 = context.Request.Form["MaintenanceName"];
			string value3 = context.Request.Form["MaintenancePhone"];
			string text2 = context.Request.Form["MaintenanceUserId"];
			string value4 = context.Request.Form["remark"];
			string str = context.Request.Form["wupin"];
			string input = context.Request.Form["creator"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("RepairId", value);
			this.dict.Add("Check", text);
			this.dict.Add("MaintenanceName", value2);
			this.dict.Add("MaintenancePhone", value3);
			this.dict.Add("MaintenanceUserId", text2);
			this.dict.Add("Remark", value4);
			this.dict.Add("CheckUserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodsrepaircheck/", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				a = result.Content.ReadAsStringAsync().Result;
			}
			string s = string.Empty;
			if (a == "\"success\"")
			{
				s = "\"审核成功！\"";
				Guid empty = Guid.Empty;
				if (Guid.TryParse(input, out empty))
				{
					YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
					if (model != null)
					{
						string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "物品维修申报结果";
						if (text == "false")
						{
							qyArticlesNews.description = "您申请维修的" + str + "，管理员已经退回！";
						}
						else
						{
							qyArticlesNews.description = "您申请维修的" + str + "，管理员已经审核通过！";
						}
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str2;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
					}
					if (text == "true" && !string.IsNullOrEmpty(text2))
					{
						Guid guid = new Guid(text2);
						YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(guid);
						string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "新的物品维修";
						qyArticlesNews.description = "有一个新的物品：" + str + "需要维修，请查看！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str2;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model2.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
					}
				}
			}
			else
			{
				s = "\"审核失败！\"";
			}
			context.Response.Write(s);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000D510 File Offset: 0x0000B710
		private void GoodsRepairFixed(HttpContext context)
		{
			string text = "";
			string value = context.Request.Form["repairId"];
			string value2 = context.Request.Form["fix_result"];
			string value3 = context.Request.Form["fixdesc"];
			string text2 = context.Request.Form["wupin"];
			string input = context.Request.Form["creator"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("RepairId", value);
			this.dict.Add("FixResult", value2);
			this.dict.Add("MaintenanceDesc", value3);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/goods/goodsrepairfixer/", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				text = result.Content.ReadAsStringAsync().Result;
			}
			if (text.Contains("\\\"code\\\" : \\\"ok\\\""))
			{
				Guid empty = Guid.Empty;
				if (Guid.TryParse(input, out empty))
				{
					YunEdu.Model.aspnet_Users model = this.bllUser.GetModel(empty);
					if (model != null)
					{
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						qyArticlesNews.title = "物品维修申报结果";
						qyArticlesNews.description = "您申请维修的" + text2 + "，维修员已经维修完成，请查看结果！";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
					}
					string cname = this.bllUser.GetCName(empty);
					string roleName = "oaSchoolAdmin";
					Guid applicationId = this.bll_application.GetApplicationId("OA");
					DataSet list = this.bllUser.GetList(applicationId, this._adminComoon.modelAreaUser.ColumnID, roleName);
					if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
					{
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_manager.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string text3 = string.Empty;
						int num = 0;
						foreach (object obj in list.Tables[0].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							num++;
							text3 = text3 + dataRow["UserName"].ToString() + "|";
							if (num % 100 == 0 || num == list.Tables[0].Rows.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								text3 = text3.Substring(0, text3.Length - 1);
								qyArticlesNews.title = "物品维修申请";
								qyArticlesNews.description = cname + "申请维修的" + text2 + "，维修员已经维修完成，请查看结果！";
								qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = context.Request.Url.Authority + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage.touser = text3;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								QySendMessageResult qySendMessageResult = this._messageApi.SendMessage(qyNewsMessage);
								text3 = "";
							}
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000DA50 File Offset: 0x0000BC50
		private void DoMailSearch(HttpContext context)
		{
			string s = "";
			string value = context.Request.Form["keyword"];
			this.dict = new Dictionary<string, string>();
			this.dict.Add("KeyWord", value);
			this.dict.Add("UserId", this.userId);
			HttpResponseMessage result = new System.Net.Http.HttpClient
			{
				BaseAddress = new Uri(this._apiPath),
				DefaultRequestHeaders = 
				{
					Accept = 
					{
						new MediaTypeWithQualityHeaderValue("application/json")
					}
				}
			}.PostAsJsonAsync("api/mail/mailsearch", this.dict).Result;
			if (result.IsSuccessStatusCode)
			{
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000DB28 File Offset: 0x0000BD28
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400006E RID: 110
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400006F RID: 111
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000070 RID: 112
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000071 RID: 113
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000072 RID: 114
		private AdminCommonJC _adminComoon = new AdminCommonJC();

		// Token: 0x04000073 RID: 115
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000074 RID: 116
		private string _apiPath = "";

		// Token: 0x04000075 RID: 117
		private string _appkey = ConfigHelper.GetConfigString("OAapikey");

		// Token: 0x04000076 RID: 118
		private Dictionary<string, string> dict = null;

		// Token: 0x04000077 RID: 119
		private string userId = "";

		// Token: 0x02000019 RID: 25
		public class GongWen
		{
			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600007F RID: 127 RVA: 0x0000DBC0 File Offset: 0x0000BDC0
			// (set) Token: 0x06000080 RID: 128 RVA: 0x0000DBD7 File Offset: 0x0000BDD7
			public string GongWenID { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000081 RID: 129 RVA: 0x0000DBE0 File Offset: 0x0000BDE0
			// (set) Token: 0x06000082 RID: 130 RVA: 0x0000DBF7 File Offset: 0x0000BDF7
			public string GongWenTitle { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000083 RID: 131 RVA: 0x0000DC00 File Offset: 0x0000BE00
			// (set) Token: 0x06000084 RID: 132 RVA: 0x0000DC17 File Offset: 0x0000BE17
			public string SendUserId { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x06000085 RID: 133 RVA: 0x0000DC20 File Offset: 0x0000BE20
			// (set) Token: 0x06000086 RID: 134 RVA: 0x0000DC37 File Offset: 0x0000BE37
			public string SendUser { get; set; }
		}
	}
}
