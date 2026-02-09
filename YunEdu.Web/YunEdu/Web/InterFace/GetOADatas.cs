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
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.InterFace
{
	// Token: 0x020000FB RID: 251
	public class GetOADatas : IHttpHandler
	{
		// Token: 0x060006A8 RID: 1704 RVA: 0x00090BAC File Offset: 0x0008EDAC
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			if (context.Request.Cookies["UserId"] != null)
			{
				this.userId = DESEncrypt.Decrypt(context.Request.Cookies["UserId"].Value);
			}
			string text = context.Request.QueryString["type"];
			this.GetAppPath();
			string key;
			switch (key = text)
			{
			case "getservice":
				context.Response.Write(this._apiPath);
				return;
			case "getuser":
				this.GetUser(context);
				return;
			case "gongwen_search":
				this.GonWenSearch(context);
				return;
			case "gongwen_check":
				this.GonWenCheck(context);
				return;
			case "gongwencu":
				this.DoGongWenCu(context);
				return;
			case "workcheck":
				this.GetWorkCheck(context);
				return;
			case "worklevel":
				this.DoWorkLevel(context);
				return;
			case "mailcu":
				this.DoMailCu(context);
				return;
			case "goodscu":
				this.DoGoodInfoCu(context);
				return;
			case "goods_search":
				this.GoodsSearch(context);
				return;
			case "goods_repair":
				this.GoodsRepair(context);
				return;
			case "mail_search":
				this.DoMailSearch(context);
				return;
			case "repair_search":
				this.GoodsRepairSearch(context);
				return;
			case "repair_check":
				this.GoodsRepairCheck(context);
				return;
			case "repair_fixed":
				this.GoodsRepairFixed(context);
				break;

				return;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00090DD8 File Offset: 0x0008EFD8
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

		// Token: 0x060006AA RID: 1706 RVA: 0x00090E48 File Offset: 0x0008F048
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
						YunEdu.Model.UserInfos modelByUserId2 = new YunEdu.BLL.UserInfos().GetModelByUserId(new Guid(this.userId));
						DataSet list2 = new YunEdu.BLL.JC_TeacherDept().GetList("TeacherNo='" + modelByUserId2.UserNo + "'");
						text4 = ((list2.Tables[0].Rows.Count > 0) ? list2.Tables[0].Rows[0]["DeptId"].ToString() : string.Empty);
						if (!string.IsNullOrEmpty(modelByUserId2.MobilePhone))
						{
							text3 = DESEncrypt.Decrypt(modelByUserId2.MobilePhone);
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
					return;
				}
			}
			else
			{
				context.Response.Write("");
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00091208 File Offset: 0x0008F408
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

		// Token: 0x060006AC RID: 1708 RVA: 0x000912D0 File Offset: 0x0008F4D0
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
					this._messageApi.SendMessage(qyNewsMessage);
				}
				s = result.Content.ReadAsStringAsync().Result;
			}
			context.Response.Write(s);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x000916E4 File Offset: 0x0008F8E4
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
					new List<string>();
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
							this._messageApi.SendMessage(qyNewsMessage);
							text5 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00091AEC File Offset: 0x0008FCEC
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

		// Token: 0x060006AF RID: 1711 RVA: 0x00091BE0 File Offset: 0x0008FDE0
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
					new List<string>();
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
							qyArticlesNews.url = context.Request.Url.Host + "/m/oa/office/worklevel.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = text4;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							this._messageApi.SendMessage(qyNewsMessage);
							text4 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00091FA0 File Offset: 0x000901A0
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
					new List<string>();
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
							qyArticlesNews.url = context.Request.Url.Host + "/m/oa/mail/mail_list.html?category=oa&MenuId=" + str;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的邮件, "");
							qyNewsMessage.touser = text6;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							this._messageApi.SendMessage(qyNewsMessage);
							text6 = "";
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00092430 File Offset: 0x00090630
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

		// Token: 0x060006B2 RID: 1714 RVA: 0x00092630 File Offset: 0x00090830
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

		// Token: 0x060006B3 RID: 1715 RVA: 0x000926F8 File Offset: 0x000908F8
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
								qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage.touser = text3;
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								this._messageApi.SendMessage(qyNewsMessage);
								text3 = "";
							}
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00092B84 File Offset: 0x00090D84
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

		// Token: 0x060006B5 RID: 1717 RVA: 0x00092C78 File Offset: 0x00090E78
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
						qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str2;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						this._messageApi.SendMessage(qyNewsMessage);
					}
					if (text == "true" && !string.IsNullOrEmpty(text2))
					{
						Guid guid = new Guid(text2);
						YunEdu.Model.aspnet_Users model2 = this.bllUser.GetModel(guid);
						string str3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/goods/goods_repair_fixer.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
						QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
						qyArticlesNews2.title = "新的物品维修";
						qyArticlesNews2.description = "有一个新的物品：" + str + "需要维修，请查看！";
						qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews2.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_fixer.html?category=oa&MenuId=" + str3;
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
						qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage2.touser = model2.UserName;
						qyNewsMessage2.toparty = null;
						qyNewsMessage2.totag = null;
						this._messageApi.SendMessage(qyNewsMessage2);
					}
				}
			}
			else
			{
				s = "\"审核失败！\"";
			}
			context.Response.Write(s);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00093100 File Offset: 0x00091300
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
						qyArticlesNews.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_list.html?category=oa&MenuId=" + str;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
						qyNewsMessage.touser = model.UserName;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						this._messageApi.SendMessage(qyNewsMessage);
					}
					string cname = this.bllUser.GetCName(empty);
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
								QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
								QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
								text3 = text3.Substring(0, text3.Length - 1);
								qyArticlesNews2.title = "物品维修申请";
								qyArticlesNews2.description = cname + "申请维修的" + text2 + "，维修员已经维修完成，请查看结果！";
								qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews2.url = context.Request.Url.Host + "/m/oa/goods/goods_repair_manager.html?category=oa&MenuId=" + str2;
								qyNewsMessage2.news.articles.Add(qyArticlesNews2);
								qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.物品报修, "");
								qyNewsMessage2.touser = text3;
								qyNewsMessage2.toparty = null;
								qyNewsMessage2.totag = null;
								this._messageApi.SendMessage(qyNewsMessage2);
								text3 = "";
							}
						}
					}
				}
			}
			context.Response.Write(text);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000935D8 File Offset: 0x000917D8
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x000936A0 File Offset: 0x000918A0
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000D0A RID: 3338
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000D0B RID: 3339
		private YunEdu.BLL.aspnet_Applications bll_application = new YunEdu.BLL.aspnet_Applications();

		// Token: 0x04000D0C RID: 3340
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x04000D0D RID: 3341
		private QySendMessageApi _messageApi = new QySendMessageApi();

		// Token: 0x04000D0E RID: 3342
		private AdminCommonJC _adminComoon = new AdminCommonJC();

		// Token: 0x04000D0F RID: 3343
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000D10 RID: 3344
		private string _apiPath = "";

		// Token: 0x04000D11 RID: 3345
		private string _appkey = ConfigHelper.GetConfigString("OAapikey");

		// Token: 0x04000D12 RID: 3346
		private Dictionary<string, string> dict;

		// Token: 0x04000D13 RID: 3347
		private string userId = "";

		// Token: 0x020000FC RID: 252
		public class GongWen
		{
			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x0009371F File Offset: 0x0009191F
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x00093727 File Offset: 0x00091927
			public string GongWenID { get; set; }

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060006BC RID: 1724 RVA: 0x00093730 File Offset: 0x00091930
			// (set) Token: 0x060006BD RID: 1725 RVA: 0x00093738 File Offset: 0x00091938
			public string GongWenTitle { get; set; }

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060006BE RID: 1726 RVA: 0x00093741 File Offset: 0x00091941
			// (set) Token: 0x060006BF RID: 1727 RVA: 0x00093749 File Offset: 0x00091949
			public string SendUserId { get; set; }

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00093752 File Offset: 0x00091952
			// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0009375A File Offset: 0x0009195A
			public string SendUser { get; set; }
		}
	}
}
