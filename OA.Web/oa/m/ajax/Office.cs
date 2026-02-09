using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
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
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.m.ajax
{
	// Token: 0x02000109 RID: 265
	public class Office : IHttpHandler
	{
		// Token: 0x0600067B RID: 1659 RVA: 0x00077310 File Offset: 0x00075510
		public void ProcessRequest(HttpContext context)
		{
			string text = context.Request.Form["type"];
			string key;
			switch (key = text)
			{
			case "gongwencu":
				this.SendGongWen(context);
				return;
			case "managerlist":
				this.GetGongWenManagerList(context);
				return;
			case "mygongwen":
				this.GetMyGongWenList(context);
				return;
			case "gongweninfo":
				this.GetGongWenInfo(context);
				return;
			case "gongwen_check":
				this.GonWenCheck(context);
				return;
			case "checkrecords":
				this.GetCheckRecords(context);
				return;
			case "workcheck":
				this.GetWorkCheck(context);
				return;
			case "worklevel":
				this.WorkLeve(context);
				break;

				return;
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00077428 File Offset: 0x00075628
		private void SendGongWen(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["rUser"];
			string text2 = context.Request.Form["txtTitle"];
			string text3 = string.IsNullOrEmpty(context.Request.Form["canZhuanfa"]) ? "off" : context.Request.Form["canZhuanfa"];
			string gongWenContent = context.Request.Form["txtContent"];
			string text4 = context.Request.Form["hidImgMediaId"];
			try
			{
				this.model_gongwen = new OA.Model.OA_GongWen();
				this.model_gongwen.GongWenTitle = text2;
				this.model_gongwen.GongWenContent = gongWenContent;
				this.model_gongwen.IsGlobal = false;
				this.model_gongwen.LiuChengID = new int?(0);
				this.model_gongwen.ReceiveUsers = text;
				this.model_gongwen.Views = new int?(0);
				this.model_gongwen.SendTime = new DateTime?(DateTime.Now);
				this.model_gongwen.SendUserID = new Guid(this._ac.UserId);
				this.model_gongwen.UpdateTime = new DateTime?(DateTime.Now);
				this.model_gongwen.CanForward = ((text3.Equals("on") ? "1" : "0") == "1");
				this.model_gongwen.GongWenStatus = new int?(0);
				this.model_gongwen.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				this.model_gongwen.AreaPath = this._ac.modelAreaUser.ColumnPath;
				int num = this.bll_gongwen.Add(this.model_gongwen);
				try
				{
					new List<string>();
					string directory = YunEdu.Common.CodeTable.GetDirectory(this._ac.modelAreaUser.ColumnPath, this._ac.UserName, YunEdu.Common.CodeTable.FileType.images);
					if (!string.IsNullOrEmpty(text4))
					{
						foreach (string media_id in text4.Split(new char[]
						{
							'|'
						}, StringSplitOptions.RemoveEmptyEntries))
						{
							string text5 = this._uploadFileApi.DownLoadFile(directory, media_id);
							FileInfo fileInfo = new FileInfo(context.Server.MapPath(text5));
							if (!string.IsNullOrEmpty(text5))
							{
								OA.Model.OA_GongWen_Files oa_GongWen_Files = new OA.Model.OA_GongWen_Files();
								oa_GongWen_Files.FilePath = text5;
								oa_GongWen_Files.GongWenID = new int?(num);
								oa_GongWen_Files.FileName = Path.GetFileName(text5);
								oa_GongWen_Files.Size = new int?(int.Parse(fileInfo.Length.ToString()));
								oa_GongWen_Files.IsDelete = false;
								oa_GongWen_Files.CreateTime = new DateTime?(DateTime.Now);
								oa_GongWen_Files.CreateUser = new Guid(this._ac.UserId);
								this.bll_gongwenfiles.Add(oa_GongWen_Files);
							}
						}
					}
				}
				catch (Exception)
				{
				}
				string cname = new OA.BLL.aspnet_Users().GetCName(new Guid(this._ac.UserId));
				if (!this.bll_gongwen.GetCheckKey())
				{
					this.model_gongwen = this.bll_gongwen.GetModel(num);
					if (this.model_gongwen != null)
					{
						this.model_gongwen.GongWenStatus = new int?(1);
						if (this.model_gongwen.IsGlobal)
						{
							OA.BLL.OA_Messages.SendMessage(this._ac.UserId, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.model_gongwen.GongWenTitle, false, false);
						}
						else if (this.model_gongwen.ReceiveUsers != "")
						{
							OA.BLL.OA_Messages.SendMessage(this._ac.UserId, this.model_gongwen.ReceiveUsers, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.model_gongwen.GongWenTitle, false, false);
						}
						else if (this.model_gongwen.LiuChengID > 0 && this.model_gongwen.NowNode == 0)
						{
							string toUserList = "";
							this.model_gongwen.NowNode = new int?(this.bll_liucheng.FindNowNode(this.model_gongwen.LiuChengID.Value, out toUserList));
							OA.BLL.OA_Messages.SendMessage(this._ac.UserId, toUserList, "您有一个新公文需要签收", " [来自 " + cname + "] " + this.model_gongwen.GongWenTitle, false, false);
						}
						this.bll_gongwen.Update(this.model_gongwen);
					}
				}
				s = "success";
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				text = text.Substring(0, text.Length - 1);
				string[] array2 = text.Split(new char[]
				{
					','
				});
				string text6 = "";
				string text7 = "";
				string str = cname;
				string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
				new List<string>();
				foreach (string str3 in array2)
				{
					text7 = text7 + "'" + str3 + "',";
				}
				text7 = text7.Substring(0, text7.Length - 1);
				int num2 = 0;
				List<YunEdu.Model.aspnet_Users> modelList = this.bll_user.GetModelList(string.Format("UserId in ({0})", text7));
				foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
				{
					num2++;
					text6 = text6 + aspnet_Users.UserName + "|";
					if (num2 % 100 == 0 || num2 == modelList.Count)
					{
						QyNewsMessage qyNewsMessage = new QyNewsMessage();
						QyArticlesNews qyArticlesNews = new QyArticlesNews();
						text6 = text6.Substring(0, text6.Length - 1);
						if (text2.Length > 18)
						{
							text2 = text2.Substring(0, 18) + "...";
						}
						qyArticlesNews.title = text2;
						qyArticlesNews.description = str + "给您发送了一份公文。";
						qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
						qyArticlesNews.url = "http://" + context.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str2;
						qyNewsMessage.news.articles.Add(qyArticlesNews);
						qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
						qyNewsMessage.touser = text6;
						qyNewsMessage.toparty = null;
						qyNewsMessage.totag = null;
						qySendMessageApi.SendMessage(qyNewsMessage);
						text6 = "";
					}
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			context.Response.Write(s);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00077B9C File Offset: 0x00075D9C
		private void GetGongWenInfo(HttpContext context)
		{
			Office.GongWenReceive gongWenReceive = new Office.GongWenReceive();
			string text = context.Request.Form["gongwenId"];
			string text2 = context.Request.Form["checkId"];
			if (!string.IsNullOrEmpty(text))
			{
				this.model_gongwen = this.bll_gongwen.GetModel(int.Parse(text));
				if (this.model_gongwen != null)
				{
					this.CheckRead(this.model_gongwen, this._ac.UserId, new OA.BLL.aspnet_Users().GetCName(new Guid(this._ac.UserId)), text2);
					if (!string.IsNullOrEmpty(text2))
					{
						this.modelcheck = this.bllcheck.GetModel(int.Parse(text2));
					}
					else
					{
						this.modelcheck = this.bllcheck.GetModel(this.model_gongwen.GongWenID, new Guid(this._ac.UserId));
					}
					gongWenReceive.GongWenID = this.model_gongwen.GongWenID.ToString();
					gongWenReceive.GongWenTitle = this.model_gongwen.GongWenTitle.ToString();
					gongWenReceive.SendUserId = this.model_gongwen.SendUserID.ToString();
					gongWenReceive.SendUser = new OA.BLL.aspnet_Users().GetCName(this.model_gongwen.SendUserID);
					gongWenReceive.SendTime = this.model_gongwen.SendTime.Value.ToString();
					gongWenReceive.Status = this.bll_gongwen.GetGongWenLiuChengDetail(this.model_gongwen.GongWenID.ToString());
					gongWenReceive.GongWenContent = this.model_gongwen.GongWenContent;
					if (this.modelcheck != null)
					{
						gongWenReceive.IsPass = this.modelcheck.IsPassed;
						gongWenReceive.IsCheck = this.modelcheck.IsCheck;
					}
					gongWenReceive.CanForward = this.model_gongwen.CanForward;
					gongWenReceive.FileList = this.bll_gongwenfiles.GetModelList("GongWenID=" + this.model_gongwen.GongWenID);
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(gongWenReceive));
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00077DC8 File Offset: 0x00075FC8
		private void GonWenCheck(HttpContext context)
		{
			string s = "";
			string text = context.Request.Form["id"];
			string a = context.Request.Form["tongguo"];
			string remark = context.Request.Form["remark"];
			string text2 = context.Request.Form["checktype"];
			string text3 = context.Request.Form["rUser"];
			string text4 = context.Request.Form["checkId"];
			if (text3.Length > 0)
			{
				text3 = text3.Remove(text3.Length - 1, 1);
			}
			string str = context.Request.Form["rUserName"];
			string text5 = string.Empty;
			List<string> list = new List<string>();
			try
			{
				if (!string.IsNullOrEmpty(text))
				{
					this.model_gongwen = this.bll_gongwen.GetModel(int.Parse(text));
					if (this.model_gongwen.LiuChengID > 0)
					{
						text5 = string.Concat(new object[]
						{
							"GongWenID=",
							this.model_gongwen.GongWenID,
							" and CheckUser='",
							this._ac.UserId,
							"' and LiuChengID=",
							this.model_gongwen.NowNode
						});
					}
					else if (!string.IsNullOrWhiteSpace(this.model_gongwen.ReceiveUsers))
					{
						text5 = string.Concat(new object[]
						{
							"GongWenID=",
							this.model_gongwen.GongWenID,
							" and CheckUser='",
							this._ac.UserId,
							"'"
						});
					}
					if (!string.IsNullOrEmpty(text4))
					{
						if (!string.IsNullOrEmpty(text5))
						{
							text5 += " and ";
						}
						text5 = text5 + " CheckID=" + text4;
					}
					List<OA.Model.OA_GongWen_Check> modelList = this.bllcheck.GetModelList(text5);
					if (modelList.Count > 0)
					{
						this.modelcheck = modelList[0];
						this.modelcheck.IsPassed = (a == "1");
						this.modelcheck.Remark = remark;
						this.modelcheck.IsCheck = true;
						if (this.modelcheck.IsPassed && text2.Equals("2"))
						{
							this.modelcheck.IsToOther = true;
							this.modelcheck.OtherID = text3;
							string[] array = text3.Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							foreach (string g in array)
							{
								YunEdu.Model.aspnet_Users model = this.bll_user.GetModel(new Guid(g));
								list.Add(model.UserName);
								OA.Model.OA_GongWen_Check oa_GongWen_Check = new OA.Model.OA_GongWen_Check();
								oa_GongWen_Check.GongWenID = this.modelcheck.GongWenID;
								oa_GongWen_Check.CheckUser = model.UserId;
								oa_GongWen_Check.CheckName = this.bll_user.GetCName(oa_GongWen_Check.CheckUser);
								oa_GongWen_Check.LiuChengID = this.modelcheck.LiuChengID;
								oa_GongWen_Check.SchoolID = this.modelcheck.SchoolID;
								oa_GongWen_Check.SchoolPath = this.modelcheck.SchoolPath;
								oa_GongWen_Check.SchoolName = this.modelcheck.SchoolName;
								oa_GongWen_Check.CheckTime = null;
								oa_GongWen_Check.IsCheck = false;
								oa_GongWen_Check.IsPassed = false;
								oa_GongWen_Check.IsToOther = false;
								if (this.model_gongwen.ReceiveUsers.ToLower().Contains(oa_GongWen_Check.CheckUser.ToString().ToLower()) && this.bllcheck.GetRecordCount(string.Concat(new object[]
								{
									"GongWenID=",
									oa_GongWen_Check.GongWenID.ToString(),
									" and CheckUser='",
									oa_GongWen_Check.CheckUser,
									"'"
								})) == 0)
								{
									this.bllcheck.Add(oa_GongWen_Check);
								}
								this.bllcheck.Add(oa_GongWen_Check);
							}
						}
						if (this.bllcheck.Update(this.modelcheck))
						{
							this.bll_gongwen.CheckLiuChengStatus(this.model_gongwen.GongWenID.ToString(), this.modelcheck.IsPassed);
						}
						s = "操作成功";
					}
				}
			}
			catch (Exception ex)
			{
				s = ex.Message;
			}
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			string cname = this.bll_user.GetCName(new Guid(this._ac.UserId));
			string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_manager_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
			string str3 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
			if (this.model_gongwen != null)
			{
				new QySendMessageResult();
				QyNewsMessage qyNewsMessage = new QyNewsMessage();
				QyArticlesNews qyArticlesNews = new QyArticlesNews();
				QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
				QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
				qyArticlesNews.title = this.model_gongwen.GongWenTitle;
				qyArticlesNews.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
				qyArticlesNews.url = "http://" + context.Request.Url.Authority + "/m/oa/office/gongwen_manager_list.html?category=oa&MenuId=" + str2;
				qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
				qyNewsMessage.touser = new OA.BLL.aspnet_Users().GetModel(this.model_gongwen.SendUserID).UserName;
				qyNewsMessage.toparty = null;
				qyNewsMessage.totag = null;
				qyArticlesNews2.title = this.model_gongwen.GongWenTitle;
				qyArticlesNews2.picurl = "http://" + context.Request.Url.Authority + "/m/images/evaluate.jpg";
				qyArticlesNews2.url = "http://" + context.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str3;
				qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
				qyNewsMessage2.toparty = null;
				qyNewsMessage2.totag = null;
				if (text2 == "1")
				{
					if (a == "1")
					{
						qyArticlesNews.description = cname + " 审核公文 通过！";
					}
					else if (a == "0")
					{
						qyArticlesNews.description = cname + " 审核公文 不通过！";
					}
					qyNewsMessage.news.articles.Add(qyArticlesNews);
				}
				else if (text2 == "2")
				{
					if (a == "1")
					{
						qyArticlesNews.description = cname + " 审核公文 通过！转交至：" + str + "处理。";
					}
					else if (a == "0")
					{
						qyArticlesNews.description = cname + " 审核公文 不通过！转交至：" + str + "处理。";
					}
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					if (list.Count > 0)
					{
						qyNewsMessage2.touser = string.Join("|", list);
						qyArticlesNews2.description = "您有一个新公文需要签收，[转发自： " + cname + "] ";
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
					}
				}
				if (!string.IsNullOrEmpty(qyNewsMessage.touser))
				{
					qySendMessageApi.SendMessage(qyNewsMessage);
				}
				if (!string.IsNullOrEmpty(qyNewsMessage2.touser))
				{
					qySendMessageApi.SendMessage(qyNewsMessage2);
				}
			}
			context.Response.Write(s);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000785EC File Offset: 0x000767EC
		private void CheckRead(OA.Model.OA_GongWen model_gongwen, string uID, string userName, string CheckID = "")
		{
			string strWhere = "";
			bool flag = false;
			if (!string.IsNullOrEmpty(CheckID))
			{
				this.modelcheck = this.bllcheck.GetModel(int.Parse(CheckID));
			}
			else
			{
				this.modelcheck = new OA.Model.OA_GongWen_Check();
				this.modelcheck.GongWenID = new int?(model_gongwen.GongWenID);
				this.modelcheck.CheckUser = new Guid(uID);
				this.modelcheck.CheckName = userName;
				this.modelcheck.IsCheck = false;
				this.modelcheck.IsPassed = false;
				this.modelcheck.IsToOther = false;
			}
			this.modelcheck.CheckTime = new DateTime?(DateTime.Now);
			if (model_gongwen.IsGlobal)
			{
				flag = true;
				this.modelcheck.LiuChengID = new int?(0);
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					model_gongwen.GongWenID,
					" and CheckUser='",
					uID,
					"'"
				});
			}
			else if (model_gongwen.LiuChengID > 0)
			{
				flag = this.bll_liucheng.CheckLiuChengUsers(model_gongwen.LiuChengID.Value, uID);
				this.modelcheck.LiuChengID = model_gongwen.NowNode;
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					model_gongwen.GongWenID,
					" and CheckUser='",
					uID,
					"' and LiuChengID=",
					model_gongwen.NowNode
				});
			}
			else if (!string.IsNullOrWhiteSpace(model_gongwen.ReceiveUsers))
			{
				flag = this.bll_gongwen.CheckReviceUser(model_gongwen.GongWenID, uID);
				this.modelcheck.LiuChengID = new int?(0);
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					model_gongwen.GongWenID,
					" and CheckUser='",
					uID,
					"'"
				});
			}
			else if (model_gongwen.IsReceipt)
			{
				strWhere = string.Concat(new object[]
				{
					"GongWenID=",
					model_gongwen.GongWenID,
					" and CheckUser='",
					uID,
					"'"
				});
				flag = (this.bllcheck.GetRecordCount(strWhere) > 0);
				if (!flag)
				{
					flag = model_gongwen.ReceiveUsers.Contains(uID);
				}
			}
			if (flag)
			{
				if (this.bllcheck.GetRecordCount(strWhere) == 0)
				{
					this.bllcheck.Add(this.modelcheck);
					return;
				}
				if (!string.IsNullOrEmpty(CheckID))
				{
					this.bllcheck.Update(this.modelcheck);
				}
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000788AC File Offset: 0x00076AAC
		private void GetMyGongWenList(HttpContext context)
		{
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = context.Request.Form["keyword"];
			Office.GongWenReceiveList gongWenReceiveList = new Office.GongWenReceiveList();
			StringBuilder stringBuilder = new StringBuilder();
			Guid guid = Guid.Parse(this._ac.UserId);
			stringBuilder.Append(" (");
			stringBuilder.Append(" (a.LiuChengID > 0 and a.NowNode in (SELECT LiuChengID FROM OA_LiuCheng WHERE CheckUsers LIKE '%" + guid + "%'))");
			stringBuilder.Append(" or (a.ReceiveUsers LIKE '%" + guid + "%')");
			stringBuilder.Append(" or (b.CheckUser='" + guid + "')) ");
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and a.GongWenTitle LIKE '" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "%'");
			}
			string orderConditon = "a.GongWenID desc";
			string fieldShow = "a.[GongWenID],a.[GongWenTitle],a.[SendUserID],a.[SendTime],a.[GongWenStatus],b.CheckID";
			IList<Office.GongWenReceive> list = new List<Office.GongWenReceive>();
			foreach (object obj in OA.Common.GetRecordByPageOrder.GetListByPage("OA_GongWen a left join OA_GongWen_Check b on a.GongWenID=b.GongWenID and b.CheckUser='" + guid + "'", 5, pageIndex, fieldShow, stringBuilder.ToString(), orderConditon).Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string text2 = (dataRow["CheckID"] == null) ? "" : dataRow["CheckID"].ToString();
					string gongWenTitle = string.Empty;
					OA.Model.OA_GongWen_Check model = this.bllcheck.GetModel(int.Parse(dataRow["GongWenID"].ToString()), new Guid(this._ac.UserId), text2);
					if (model != null && model.IsCheck && !model.IsPassed)
					{
						gongWenTitle = "<font color=red>" + OA.Common.StringPlus.LeftWith(dataRow["GongWenTitle"].ToString(), 15) + "</font>";
					}
					else
					{
						gongWenTitle = OA.Common.StringPlus.LeftWith(dataRow["GongWenTitle"].ToString(), 15);
					}
					list.Add(new Office.GongWenReceive
					{
						GongWenID = dataRow["GongWenID"].ToString(),
						GongWenTitle = gongWenTitle,
						SendUser = new OA.BLL.aspnet_Users().GetCName(new Guid(dataRow["SendUserID"].ToString())),
						SendTime = dataRow["SendTime"].ToString(),
						Status = this.bll_gongwen.GetStatusOfMine(dataRow["GongWenID"].ToString(), guid.ToString(), text2),
						CheckID = text2
					});
				}
				catch (Exception)
				{
				}
			}
			gongWenReceiveList.GongWenReceive = list;
			gongWenReceiveList.totalCount = OA.Common.GetRecordByPageOrder.GetCount("OA_GongWen a left join OA_GongWen_Check b on a.GongWenID=b.GongWenID", stringBuilder.ToString());
			gongWenReceiveList.totalPages = (gongWenReceiveList.totalCount + 5 - 1) / 5;
			if (gongWenReceiveList.totalPages == 0)
			{
				gongWenReceiveList.totalCount = 0;
				gongWenReceiveList.totalPages = 1;
			}
			string s = JsonConvert.SerializeObject(gongWenReceiveList);
			context.Response.Write(s);
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00078C18 File Offset: 0x00076E18
		private void GetGongWenManagerList(HttpContext context)
		{
			int pageIndex = int.Parse(context.Request.Form["page"]);
			string text = context.Request.Form["keyword"];
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" SendUserID='" + this._ac.UserId + "' and IsOver=0");
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append(" and GongWenTitle like '" + YunEdu.Common.DataSecurity.FilteSQLStr(text) + "%'");
			}
			string orderConditon = "GongWenID desc";
			string fieldShow = "[GongWenID],[GongWenTitle],[SendUserID],[SendTime],[GongWenStatus]";
			string text2 = "OA_GongWen";
			IList<Office.GongWenReceive> list = new List<Office.GongWenReceive>();
			Office.GongWenReceiveList gongWenReceiveList = new Office.GongWenReceiveList();
			DataSet listByPage = OA.Common.GetRecordByPageOrder.GetListByPage(text2, 5, pageIndex, fieldShow, stringBuilder.ToString(), orderConditon);
			foreach (object obj in listByPage.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					string gongWenTitle = string.Empty;
					if (this.bllcheck.GetRecordCount("GongWenID=" + dataRow["GongWenID"].ToString() + " and IsCheck=1 and IsPassed=0") > 0)
					{
						gongWenTitle = "<font color=red>" + dataRow["GongWenTitle"].ToString() + "</font>";
					}
					else
					{
						gongWenTitle = dataRow["GongWenTitle"].ToString();
					}
					list.Add(new Office.GongWenReceive
					{
						GongWenID = dataRow["GongWenID"].ToString(),
						GongWenTitle = gongWenTitle,
						Receiver = this.bll_gongwen.GetGongWenLiuChengDetail(dataRow["GongWenID"].ToString()),
						SendTime = dataRow["SendTime"].ToString(),
						Status = this.bll_gongwen.GetStatus(dataRow["GongWenStatus"].ToString(), true)
					});
				}
				catch (Exception)
				{
				}
			}
			gongWenReceiveList.GongWenReceive = list;
			gongWenReceiveList.totalCount = OA.Common.GetRecordByPageOrder.GetCount(text2, stringBuilder.ToString());
			gongWenReceiveList.totalPages = (gongWenReceiveList.totalCount + 5 - 1) / 5;
			if (gongWenReceiveList.totalPages == 0)
			{
				gongWenReceiveList.totalCount = 0;
				gongWenReceiveList.totalPages = 1;
			}
			string s = JsonConvert.SerializeObject(gongWenReceiveList);
			context.Response.Write(s);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00078EBC File Offset: 0x000770BC
		private void GetCheckRecords(HttpContext context)
		{
			string text = context.Request.Form["gongwenId"];
			string filedOrder = "LiuChengID asc,CheckTime desc";
			string strWhere = "GongWenID=" + text;
			List<Office.GongWenCheck> list = new List<Office.GongWenCheck>();
			DataSet list2 = this.bllcheck.GetList(0, strWhere, filedOrder);
			this.model_gongwen = this.bll_gongwen.GetModel(int.Parse(text));
			foreach (object obj in list2.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				try
				{
					Office.GongWenCheck gongWenCheck = new Office.GongWenCheck();
					gongWenCheck.CheckName = dataRow["CheckName"].ToString();
					gongWenCheck.CheckTime = dataRow["CheckTime"].ToString();
					gongWenCheck.IsRecept = this.model_gongwen.IsReceipt;
					if (this.model_gongwen.IsReceipt)
					{
						gongWenCheck.Status = (dataRow["IsPassed"].ToString().ToLower().Equals("true") ? "已回执" : "未回执");
					}
					else if (dataRow["IsCheck"].ToString().ToLower().Equals("true"))
					{
						gongWenCheck.Status = (dataRow["IsPassed"].ToString().ToLower().Equals("true") ? "已通过" : "未通过");
					}
					else
					{
						gongWenCheck.Status = "未审核";
					}
					if (bool.Parse(dataRow["IsToOther"].ToString()))
					{
						gongWenCheck.Remark = dataRow["Remark"].ToString() + " (" + this.bll_gongwen.GetStatusOfMine(dataRow["GongWenID"].ToString(), dataRow["CheckUser"].ToString(), dataRow["CheckID"].ToString()) + ")";
					}
					else
					{
						gongWenCheck.Remark = dataRow["Remark"].ToString();
					}
					list.Add(gongWenCheck);
				}
				catch (Exception)
				{
				}
			}
			context.Response.Write(JsonConvert.SerializeObject(list));
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00079148 File Offset: 0x00077348
		private void GetWorkCheck(HttpContext context)
		{
			string text = context.Request.Form["star"];
			string text2 = context.Request.Form["end"];
			OA.BLL.OA_TimeSheets oa_TimeSheets = new OA.BLL.OA_TimeSheets();
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append("[");
				DataSet list = oa_TimeSheets.GetList(0, string.Concat(new string[]
				{
					"KaoQingTime BETWEEN '",
					text,
					"' AND '",
					text2,
					"' AND UserID='",
					this._ac.UserId,
					"'"
				}), "KaoQingTime asc");
				foreach (object obj in list.Tables[0].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string arg = "";
					DateTime dateTime = DateTime.Parse(dataRow["KaoQingTime"].ToString());
					string a;
					if ((a = dataRow["Type"].ToString()) == null)
					{
						goto IL_177;
					}
					string arg2;
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							goto IL_177;
						}
						arg2 = (dateTime.ToString("HH:mm") ?? "");
						arg = "#ff3300";
					}
					else
					{
						arg2 = (dateTime.ToString("HH:mm") ?? "");
						arg = "#3a87ad";
					}
					IL_17E:
					stringBuilder.Append("{");
					stringBuilder.AppendFormat("title:\"{0}\",start:\"{1}\",color:\"{2}\"", arg2, dateTime.ToShortDateString(), arg);
					stringBuilder.Append("},");
					continue;
					IL_177:
					arg2 = "";
					goto IL_17E;
				}
				if (stringBuilder.Length > 1)
				{
					stringBuilder = stringBuilder.Remove(stringBuilder.Length - 1, 1);
				}
				stringBuilder.Append("]");
			}
			context.Response.Write(stringBuilder.ToString());
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0007936C File Offset: 0x0007756C
		private void WorkLeve(HttpContext context)
		{
			string text = "";
			string leaveName = context.Request.Form["txtName"];
			string g = context.Request.Form["rUser"];
			string s = context.Request.Form["stLeaveType"];
			string s2 = context.Request.Form["txtBeginTime"];
			string s3 = context.Request.Form["txtEndTime"];
			string leaveReason = context.Request.Form["remark"];
			OA.BLL.OA_WorkLeave oa_WorkLeave = new OA.BLL.OA_WorkLeave();
			OA.Model.OA_WorkLeave oa_WorkLeave2 = new OA.Model.OA_WorkLeave();
			try
			{
				oa_WorkLeave2 = new OA.Model.OA_WorkLeave();
				oa_WorkLeave2.CreateTime = new DateTime?(DateTime.Now);
				oa_WorkLeave2.UserID = new Guid(this._ac.UserId);
				OA.BLL.JC_Department jc_Department = new OA.BLL.JC_Department();
				List<OA.Model.JC_Department> modelByUserId = jc_Department.GetModelByUserId(new Guid(this._ac.UserId));
				if (modelByUserId != null)
				{
					oa_WorkLeave2.DeptID = new int?(modelByUserId[0].ID);
				}
				oa_WorkLeave2.LeaveName = leaveName;
				oa_WorkLeave2.LeaveType = new int?(int.Parse(s));
				oa_WorkLeave2.LeaveReason = leaveReason;
				oa_WorkLeave2.BeginTime = new DateTime?(DateTime.Parse(s2));
				oa_WorkLeave2.EndTime = new DateTime?(DateTime.Parse(s3));
				oa_WorkLeave2.CheckUser = new Guid(g);
				oa_WorkLeave2.AreaId = new int?(this._ac.modelAreaUser.ColumnID);
				oa_WorkLeave2.AreaPath = this._ac.modelAreaUser.ColumnPath;
				oa_WorkLeave.Add(oa_WorkLeave2);
				text = "success";
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			text.Equals("success");
			context.Response.Write(text);
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0007955C File Offset: 0x0007775C
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000B5F RID: 2911
		private const int PageSize = 5;

		// Token: 0x04000B60 RID: 2912
		private OA.Model.OA_GongWen model_gongwen = new OA.Model.OA_GongWen();

		// Token: 0x04000B61 RID: 2913
		private OA.BLL.OA_GongWen bll_gongwen = new OA.BLL.OA_GongWen();

		// Token: 0x04000B62 RID: 2914
		private OA.BLL.OA_LiuCheng bll_liucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x04000B63 RID: 2915
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x04000B64 RID: 2916
		private OA.Model.OA_GongWen_Check modelcheck = new OA.Model.OA_GongWen_Check();

		// Token: 0x04000B65 RID: 2917
		private OA.BLL.OA_GongWen_Files bll_gongwenfiles = new OA.BLL.OA_GongWen_Files();

		// Token: 0x04000B66 RID: 2918
		private QyUploadFileApi _uploadFileApi = new QyUploadFileApi();

		// Token: 0x04000B67 RID: 2919
		private AdminCommonJC _ac = new AdminCommonJC();

		// Token: 0x04000B68 RID: 2920
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000B69 RID: 2921
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0200010A RID: 266
		public class GongWen
		{
			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000687 RID: 1671 RVA: 0x000795E1 File Offset: 0x000777E1
			// (set) Token: 0x06000688 RID: 1672 RVA: 0x000795E9 File Offset: 0x000777E9
			public string GongWenID { get; set; }

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000689 RID: 1673 RVA: 0x000795F2 File Offset: 0x000777F2
			// (set) Token: 0x0600068A RID: 1674 RVA: 0x000795FA File Offset: 0x000777FA
			public string GongWenTitle { get; set; }

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600068B RID: 1675 RVA: 0x00079603 File Offset: 0x00077803
			// (set) Token: 0x0600068C RID: 1676 RVA: 0x0007960B File Offset: 0x0007780B
			public string SendUserId { get; set; }

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600068D RID: 1677 RVA: 0x00079614 File Offset: 0x00077814
			// (set) Token: 0x0600068E RID: 1678 RVA: 0x0007961C File Offset: 0x0007781C
			public string SendUser { get; set; }
		}

		// Token: 0x0200010B RID: 267
		public class GongWenSend
		{
			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000690 RID: 1680 RVA: 0x0007962D File Offset: 0x0007782D
			// (set) Token: 0x06000691 RID: 1681 RVA: 0x00079635 File Offset: 0x00077835
			public string ReceiverId { get; set; }

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000692 RID: 1682 RVA: 0x0007963E File Offset: 0x0007783E
			// (set) Token: 0x06000693 RID: 1683 RVA: 0x00079646 File Offset: 0x00077846
			public string Title { get; set; }

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000694 RID: 1684 RVA: 0x0007964F File Offset: 0x0007784F
			// (set) Token: 0x06000695 RID: 1685 RVA: 0x00079657 File Offset: 0x00077857
			public string Content { get; set; }

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000696 RID: 1686 RVA: 0x00079660 File Offset: 0x00077860
			// (set) Token: 0x06000697 RID: 1687 RVA: 0x00079668 File Offset: 0x00077868
			public string IsZhuanfa { get; set; }

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000698 RID: 1688 RVA: 0x00079671 File Offset: 0x00077871
			// (set) Token: 0x06000699 RID: 1689 RVA: 0x00079679 File Offset: 0x00077879
			public string UserId { get; set; }
		}

		// Token: 0x0200010C RID: 268
		public class GongWenReceiveList
		{
			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x0007968A File Offset: 0x0007788A
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x00079692 File Offset: 0x00077892
			public IList<Office.GongWenReceive> GongWenReceive { get; set; }

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x0007969B File Offset: 0x0007789B
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x000796A3 File Offset: 0x000778A3
			public int totalPages { get; set; }

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x000796AC File Offset: 0x000778AC
			// (set) Token: 0x060006A0 RID: 1696 RVA: 0x000796B4 File Offset: 0x000778B4
			public int totalCount { get; set; }
		}

		// Token: 0x0200010D RID: 269
		public class GongWenReceive
		{
			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x060006A2 RID: 1698 RVA: 0x000796C5 File Offset: 0x000778C5
			// (set) Token: 0x060006A3 RID: 1699 RVA: 0x000796CD File Offset: 0x000778CD
			public string GongWenID { get; set; }

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x060006A4 RID: 1700 RVA: 0x000796D6 File Offset: 0x000778D6
			// (set) Token: 0x060006A5 RID: 1701 RVA: 0x000796DE File Offset: 0x000778DE
			public string GongWenTitle { get; set; }

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060006A6 RID: 1702 RVA: 0x000796E7 File Offset: 0x000778E7
			// (set) Token: 0x060006A7 RID: 1703 RVA: 0x000796EF File Offset: 0x000778EF
			public string SendUserId { get; set; }

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060006A8 RID: 1704 RVA: 0x000796F8 File Offset: 0x000778F8
			// (set) Token: 0x060006A9 RID: 1705 RVA: 0x00079700 File Offset: 0x00077900
			public string SendUser { get; set; }

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060006AA RID: 1706 RVA: 0x00079709 File Offset: 0x00077909
			// (set) Token: 0x060006AB RID: 1707 RVA: 0x00079711 File Offset: 0x00077911
			public string Receiver { get; set; }

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060006AC RID: 1708 RVA: 0x0007971A File Offset: 0x0007791A
			// (set) Token: 0x060006AD RID: 1709 RVA: 0x00079722 File Offset: 0x00077922
			public string SendTime { get; set; }

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060006AE RID: 1710 RVA: 0x0007972B File Offset: 0x0007792B
			// (set) Token: 0x060006AF RID: 1711 RVA: 0x00079733 File Offset: 0x00077933
			public string Status { get; set; }

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0007973C File Offset: 0x0007793C
			// (set) Token: 0x060006B1 RID: 1713 RVA: 0x00079744 File Offset: 0x00077944
			public string GongWenContent { get; set; }

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0007974D File Offset: 0x0007794D
			// (set) Token: 0x060006B3 RID: 1715 RVA: 0x00079755 File Offset: 0x00077955
			public bool IsPass { get; set; }

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0007975E File Offset: 0x0007795E
			// (set) Token: 0x060006B5 RID: 1717 RVA: 0x00079766 File Offset: 0x00077966
			public string CheckID { get; set; }

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0007976F File Offset: 0x0007796F
			// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00079777 File Offset: 0x00077977
			public bool IsCheck { get; set; }

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00079780 File Offset: 0x00077980
			// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00079788 File Offset: 0x00077988
			public bool CanForward { get; set; }

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060006BA RID: 1722 RVA: 0x00079791 File Offset: 0x00077991
			// (set) Token: 0x060006BB RID: 1723 RVA: 0x00079799 File Offset: 0x00077999
			public IList<OA.Model.OA_GongWen_Files> FileList { get; set; }
		}

		// Token: 0x0200010E RID: 270
		public class CheckGongWenFrom
		{
			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060006BD RID: 1725 RVA: 0x000797AA File Offset: 0x000779AA
			// (set) Token: 0x060006BE RID: 1726 RVA: 0x000797B2 File Offset: 0x000779B2
			public string ID { get; set; }

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060006BF RID: 1727 RVA: 0x000797BB File Offset: 0x000779BB
			// (set) Token: 0x060006C0 RID: 1728 RVA: 0x000797C3 File Offset: 0x000779C3
			public string Tongguo { get; set; }

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060006C1 RID: 1729 RVA: 0x000797CC File Offset: 0x000779CC
			// (set) Token: 0x060006C2 RID: 1730 RVA: 0x000797D4 File Offset: 0x000779D4
			public string Remark { get; set; }

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000797DD File Offset: 0x000779DD
			// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000797E5 File Offset: 0x000779E5
			public string Type { get; set; }

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000797EE File Offset: 0x000779EE
			// (set) Token: 0x060006C6 RID: 1734 RVA: 0x000797F6 File Offset: 0x000779F6
			public string CheckUser { get; set; }

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060006C7 RID: 1735 RVA: 0x000797FF File Offset: 0x000779FF
			// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00079807 File Offset: 0x00077A07
			public string UserId { get; set; }
		}

		// Token: 0x0200010F RID: 271
		public class GongWenCheck
		{
			// Token: 0x170000EA RID: 234
			// (get) Token: 0x060006CA RID: 1738 RVA: 0x00079818 File Offset: 0x00077A18
			// (set) Token: 0x060006CB RID: 1739 RVA: 0x00079820 File Offset: 0x00077A20
			public string CheckName { get; set; }

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060006CC RID: 1740 RVA: 0x00079829 File Offset: 0x00077A29
			// (set) Token: 0x060006CD RID: 1741 RVA: 0x00079831 File Offset: 0x00077A31
			public string CheckTime { get; set; }

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060006CE RID: 1742 RVA: 0x0007983A File Offset: 0x00077A3A
			// (set) Token: 0x060006CF RID: 1743 RVA: 0x00079842 File Offset: 0x00077A42
			public string Status { get; set; }

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0007984B File Offset: 0x00077A4B
			// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00079853 File Offset: 0x00077A53
			public string Remark { get; set; }

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0007985C File Offset: 0x00077A5C
			// (set) Token: 0x060006D3 RID: 1747 RVA: 0x00079864 File Offset: 0x00077A64
			public bool IsRecept { get; set; }
		}

		// Token: 0x02000110 RID: 272
		public class WorkCheck
		{
			// Token: 0x170000EF RID: 239
			// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00079875 File Offset: 0x00077A75
			// (set) Token: 0x060006D6 RID: 1750 RVA: 0x0007987D File Offset: 0x00077A7D
			public string star { get; set; }

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00079886 File Offset: 0x00077A86
			// (set) Token: 0x060006D8 RID: 1752 RVA: 0x0007988E File Offset: 0x00077A8E
			public string end { get; set; }

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00079897 File Offset: 0x00077A97
			// (set) Token: 0x060006DA RID: 1754 RVA: 0x0007989F File Offset: 0x00077A9F
			public string UserId { get; set; }
		}

		// Token: 0x02000111 RID: 273
		public class WorkLevelModel
		{
			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x060006DC RID: 1756 RVA: 0x000798B0 File Offset: 0x00077AB0
			// (set) Token: 0x060006DD RID: 1757 RVA: 0x000798B8 File Offset: 0x00077AB8
			public string Name { get; set; }

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x060006DE RID: 1758 RVA: 0x000798C1 File Offset: 0x00077AC1
			// (set) Token: 0x060006DF RID: 1759 RVA: 0x000798C9 File Offset: 0x00077AC9
			public string CheckUser { get; set; }

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x060006E0 RID: 1760 RVA: 0x000798D2 File Offset: 0x00077AD2
			// (set) Token: 0x060006E1 RID: 1761 RVA: 0x000798DA File Offset: 0x00077ADA
			public string Type { get; set; }

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x060006E2 RID: 1762 RVA: 0x000798E3 File Offset: 0x00077AE3
			// (set) Token: 0x060006E3 RID: 1763 RVA: 0x000798EB File Offset: 0x00077AEB
			public string BeginTime { get; set; }

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060006E4 RID: 1764 RVA: 0x000798F4 File Offset: 0x00077AF4
			// (set) Token: 0x060006E5 RID: 1765 RVA: 0x000798FC File Offset: 0x00077AFC
			public string EndTime { get; set; }

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00079905 File Offset: 0x00077B05
			// (set) Token: 0x060006E7 RID: 1767 RVA: 0x0007990D File Offset: 0x00077B0D
			public string ReMark { get; set; }

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00079916 File Offset: 0x00077B16
			// (set) Token: 0x060006E9 RID: 1769 RVA: 0x0007991E File Offset: 0x00077B1E
			public string UserId { get; set; }
		}
	}
}
