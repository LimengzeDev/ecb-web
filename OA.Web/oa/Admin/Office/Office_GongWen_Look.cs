using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000086 RID: 134
	public class Office_GongWen_Look : AdminCommonJC
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0003AD08 File Offset: 0x00038F08
		protected void Page_Load(object sender, EventArgs e)
		{
			this._menuId = base.Request.QueryString["MenuId"];
			if (this._menuId.Equals("364A30C85857B76C"))
			{
				this._returnUrl = "/oa/admin/Office/Office_GongWen_Manager.aspx?t=110101&MenuId=" + this._menuId;
			}
			else
			{
				this._returnUrl = "/oa/Admin/office/Office_GongWen_Receive.aspx?MenuId=" + this._menuId;
			}
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0003AD80 File Offset: 0x00038F80
		private void DefaultDataBound()
		{
			this.hdUserName.Value = base.UserName;
			string text = base.Request.QueryString["id"];
			string text2 = base.Request.QueryString["CheckID"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text));
				if (this.modelgongwen != null)
				{
					string cname = new OA.BLL.aspnet_Users().GetCName(this.modelgongwen.SendUserID);
					if (this.modelgongwen.ReceiveUsers != "" && this.modelgongwen.CanForward)
					{
						this.nextStep.Visible = true;
					}
					this.Literal7.Text = this.modelgongwen.GongWenNO;
					this.Literal8.Text = this.modelgongwen.GongWenDept;
					this.Literal1.Text = this.modelgongwen.GongWenTitle;
					this.Literal2.Text = cname;
					this.Literal4.Text = this.modelgongwen.SendTime.Value.ToShortDateString();
					this.Literal3.Text = this.modelgongwen.GongWenContent;
					this.Literal6.Text = this.bllgongwen.GetGongWenLiuChengDetail(this.modelgongwen.GongWenID.ToString());
					this.BoundFiles(this.modelgongwen);
					this.CheckRead(this.modelgongwen, new OA.BLL.aspnet_Users().GetCName(new Guid(base.UserId)), text2);
					this.bllMessageRead.ReadMessage(CodeTable.MessageType.gong_wen, text, new Guid(base.UserId));
					string text3 = string.Concat(new string[]
					{
						"GongWenID=",
						text,
						" and CheckUser='",
						base.UserId,
						"'"
					});
					if (!string.IsNullOrEmpty(text2))
					{
						text3 = text3 + " and CheckID=" + text2;
					}
					List<OA.Model.OA_GongWen_Check> modelList = this.bllcheck.GetModelList(text3);
					if (modelList.Count > 0)
					{
						this.modelcheck = modelList[0];
						if (this.modelcheck.IsPassed)
						{
							this.Receipt.Visible = false;
						}
					}
				}
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0003AFC8 File Offset: 0x000391C8
		private void BoundFiles(OA.Model.OA_GongWen modelgongwen)
		{
			this.sb = new StringBuilder();
			DataSet list = this.bllfile.GetList("GongWenID=" + modelgongwen.GongWenID);
			foreach (object obj in list.Tables[0].Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.sb.Append("<dl>");
				this.sb.AppendFormat("<dt>{0}</dt>", dataRow["FileName"].ToString());
				this.sb.AppendFormat("<dt>{0}</dt>", FileConvert.GetFileSize(int.Parse(dataRow["Size"].ToString())));
				this.sb.AppendFormat("<dt><a href=\"{0}\" target=_blank>下载</a></dt>", dataRow["FilePath"].ToString());
				this.sb.Append("</dl>");
			}
			if (this.sb.Length == 0)
			{
				this.sb.Append("<dd><dl class=\"dl0\"><dt>暂无文件</dt></dl></dd>");
			}
			this.Literal5.Text = this.sb.ToString();
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0003B11C File Offset: 0x0003931C
		private void CheckRead(OA.Model.OA_GongWen modelgongwen, string userName, string CheckID = "")
		{
			string text = "";
			bool flag = false;
			if (!string.IsNullOrEmpty(CheckID))
			{
				this.modelcheck = this.bllcheck.GetModel(int.Parse(CheckID));
			}
			else
			{
				this.modelcheck = new OA.Model.OA_GongWen_Check();
				this.modelcheck.GongWenID = new int?(modelgongwen.GongWenID);
				this.modelcheck.CheckUser = new Guid(base.UserId);
				this.modelcheck.CheckName = userName;
				this.modelcheck.IsCheck = false;
				this.modelcheck.IsPassed = false;
				this.modelcheck.IsToOther = false;
			}
			this.modelcheck.CheckTime = new DateTime?(DateTime.Now);
			if (modelgongwen.IsGlobal)
			{
				flag = true;
				this.modelcheck.LiuChengID = new int?(0);
				text = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					base.UserId,
					"'"
				});
				this.operation.Visible = false;
			}
			else if (modelgongwen.LiuChengID > 0)
			{
				flag = this.bllliucheng.CheckLiuChengUsers(modelgongwen.LiuChengID.Value, base.UserId);
				this.modelcheck.LiuChengID = modelgongwen.NowNode;
				text = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					base.UserId,
					"' and LiuChengID=",
					modelgongwen.NowNode
				});
				this.operation.Visible = this.bllliucheng.CheckLiuChengUsers(modelgongwen.LiuChengID.Value, modelgongwen.NowNode.Value, base.UserId);
			}
			else if (!string.IsNullOrWhiteSpace(modelgongwen.ReceiveUsers))
			{
				flag = this.bllgongwen.CheckReviceUser(modelgongwen.GongWenID, base.UserId);
				this.modelcheck.LiuChengID = new int?(0);
				text = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					base.UserId,
					"'"
				});
				if (!string.IsNullOrEmpty(CheckID))
				{
					text = text + " and CheckID=" + CheckID;
				}
				this.operation.Visible = (this.bllcheck.GetRecordCount(text + " and IsPassed=1") < 1);
			}
			else if (modelgongwen.IsReceipt)
			{
				this.operation.Visible = false;
				this.Receipt.Visible = true;
				text = string.Concat(new object[]
				{
					"GongWenID=",
					modelgongwen.GongWenID,
					" and CheckUser='",
					base.UserId,
					"'"
				});
				flag = (this.bllcheck.GetRecordCount(text) > 0);
				if (!flag)
				{
					flag = modelgongwen.ReceiveUsers.Contains(base.UserId);
				}
			}
			if (flag)
			{
				if (this.bllcheck.GetRecordCount(text) == 0)
				{
					this.bllcheck.Add(this.modelcheck);
				}
				if (!string.IsNullOrEmpty(CheckID))
				{
					this.bllcheck.Update(this.modelcheck);
					return;
				}
			}
			else
			{
				if (modelgongwen.SendUserID.ToString().Equals(base.UserId))
				{
					this.operation.Visible = false;
					this.Receipt.Visible = false;
					return;
				}
				MessageBox.ShowAndRedirect(this, "您现在无权查看此公文。", this._returnUrl);
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0003B4F0 File Offset: 0x000396F0
		protected void Button1_Click(object sender, EventArgs e)
		{
			string text = "";
			string text2 = base.Request.QueryString["id"];
			string text3 = base.Request.QueryString["CheckID"];
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			List<string> list3 = new List<string>();
			if (!string.IsNullOrEmpty(text2))
			{
				this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text2));
				if (this.modelgongwen.LiuChengID > 0)
				{
					text = string.Concat(new object[]
					{
						"GongWenID=",
						this.modelgongwen.GongWenID,
						" and CheckUser='",
						base.UserId,
						"' and LiuChengID=",
						this.modelgongwen.NowNode
					});
				}
				else if (!string.IsNullOrWhiteSpace(this.modelgongwen.ReceiveUsers))
				{
					text = string.Concat(new object[]
					{
						"GongWenID=",
						this.modelgongwen.GongWenID,
						" and CheckUser='",
						base.UserId,
						"'"
					});
				}
				if (!string.IsNullOrEmpty(text3))
				{
					text = text + " and CheckID=" + text3;
				}
				List<OA.Model.OA_GongWen_Check> modelList = this.bllcheck.GetModelList(text);
				if (modelList.Count > 0)
				{
					this.modelcheck = modelList[0];
					this.modelcheck.IsCheck = true;
					this.modelcheck.IsPassed = (this.ddlCheckResult.SelectedValue == "1");
					this.modelcheck.Remark = this.txtYiJian.Value;
					if (this.modelcheck.IsPassed && this.RadioButton2.Checked && !string.IsNullOrEmpty(this.hfReceiveIDs.Value))
					{
						string value = "[" + this.hfReceiveIDs.Value + "]";
						List<AdminHomePage.Receive> list4 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(value);
						this.modelcheck.IsToOther = true;
						foreach (AdminHomePage.Receive receive in list4)
						{
							YunEdu.Model.aspnet_Users model = this.bll_user.GetModel(new Guid(receive.UserId));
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
							if (this.modelgongwen.ReceiveUsers.ToLower().Contains(oa_GongWen_Check.CheckUser.ToString().ToLower()) && this.bllcheck.GetRecordCount(string.Concat(new object[]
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
							list.Add(receive.UserId);
							list2.Add(model.UserName);
							list3.Add(this.bll_user.GetCName(model.UserId));
						}
						this.modelcheck.OtherID = string.Join(",", list);
					}
					if (this.bllcheck.Update(this.modelcheck))
					{
						this.bllgongwen.CheckLiuChengStatus(this.modelgongwen.GongWenID.ToString(), this.modelcheck.IsPassed);
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						string cname = this.bll_user.GetCName(new Guid(base.UserId));
						string str = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_manager_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						string str2 = DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						if (this.modelgongwen != null)
						{
							new QySendMessageResult();
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
							QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
							qyArticlesNews.title = this.modelgongwen.GongWenTitle;
							qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews.url = "http://" + base.Request.Url.Authority + "/m/oa/office/gongwen_manager_list.html?category=oa&MenuId=" + str;
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
							qyNewsMessage.touser = new OA.BLL.aspnet_Users().GetModel(this.modelgongwen.SendUserID).UserName;
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							qyArticlesNews2.title = this.modelgongwen.GongWenTitle;
							qyArticlesNews2.picurl = "http://" + base.Request.Url.Authority + "/m/images/evaluate.jpg";
							qyArticlesNews2.url = "http://" + base.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str2;
							qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
							qyNewsMessage2.touser = new OA.BLL.aspnet_Users().GetModel(this.modelgongwen.SendUserID).UserName;
							qyNewsMessage2.toparty = null;
							qyNewsMessage2.totag = null;
							if (this.RadioButton1.Checked)
							{
								if (this.modelcheck.IsPassed)
								{
									qyArticlesNews.description = cname + " 审核公文 通过！";
								}
								else
								{
									qyArticlesNews.description = cname + " 审核公文 不通过！";
								}
								qyNewsMessage.news.articles.Add(qyArticlesNews);
							}
							else
							{
								if (this.modelcheck.IsPassed)
								{
									qyArticlesNews.description = cname + " 审核公文 通过！转交至：" + string.Join(",", list3) + "处理。";
								}
								else
								{
									qyArticlesNews.description = cname + " 审核公文 不通过！转交至：" + string.Join(",", list3) + "处理。";
								}
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								if (list2.Count > 0)
								{
									qyNewsMessage2.touser = string.Join("|", list2);
									qyArticlesNews2.description = "您有一个新公文需要签收，[转发自： " + cname + "] ";
									qyNewsMessage2.news.articles.Add(qyArticlesNews2);
								}
							}
							qySendMessageApi.SendMessage(qyNewsMessage);
							qySendMessageApi.SendMessage(qyNewsMessage2);
						}
					}
				}
			}
			MessageBox.ShowAndRedirect(this, "操作成功", this._returnUrl);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0003BCBC File Offset: 0x00039EBC
		protected void Button2_Click(object sender, EventArgs e)
		{
			string text = base.Request.QueryString["id"];
			if (!string.IsNullOrEmpty(text))
			{
				this.modelgongwen = this.bllgongwen.GetModel(int.Parse(text));
				List<OA.Model.OA_GongWen_Check> modelList = this.bllcheck.GetModelList(string.Concat(new string[]
				{
					"GongWenID=",
					text,
					" and CheckUser='",
					base.UserId,
					"'"
				}));
				if (modelList.Count > 0)
				{
					this.modelcheck = modelList[0];
					foreach (string text2 in this.file_path.Value.Split(new char[]
					{
						','
					}))
					{
						if (!string.IsNullOrWhiteSpace(text2))
						{
							this.modelcheck.UpLoadFile = IO.UploadMoveFile(base.Server.MapPath("/"), text2, "/userfiles/" + base.UserName + "/files/gongwen/", base.UserName, "");
						}
						this.modelcheck.UpLoadFile = this.file_path.Value;
					}
					this.modelcheck.IsPassed = true;
					this.modelcheck.IsCheck = true;
					this.modelcheck.Remark = this.txtMessage.Value;
					if (this.bllcheck.Update(this.modelcheck))
					{
						this.bllgongwen.CheckLiuChengStatus(this.modelgongwen.GongWenID.ToString(), this.modelcheck.IsPassed);
					}
				}
				MessageBox.ShowAndRedirect(this, "操作成功", this._returnUrl);
			}
		}

		// Token: 0x04000685 RID: 1669
		private OA.BLL.UserInfos blluser = new OA.BLL.UserInfos();

		// Token: 0x04000686 RID: 1670
		private OA.Model.UserInfos modeluser = new OA.Model.UserInfos();

		// Token: 0x04000687 RID: 1671
		private YunEdu.BLL.aspnet_Users bll_user = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04000688 RID: 1672
		private OA.BLL.OA_GongWen bllgongwen = new OA.BLL.OA_GongWen();

		// Token: 0x04000689 RID: 1673
		private OA.Model.OA_GongWen modelgongwen = new OA.Model.OA_GongWen();

		// Token: 0x0400068A RID: 1674
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x0400068B RID: 1675
		private OA.Model.OA_GongWen_Check modelcheck = new OA.Model.OA_GongWen_Check();

		// Token: 0x0400068C RID: 1676
		private OA.BLL.OA_GongWen_Files bllfile = new OA.BLL.OA_GongWen_Files();

		// Token: 0x0400068D RID: 1677
		private OA.Model.OA_GongWen_Files modelfile = new OA.Model.OA_GongWen_Files();

		// Token: 0x0400068E RID: 1678
		private OA.BLL.OA_LiuCheng bllliucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x0400068F RID: 1679
		private StringBuilder sb = new StringBuilder();

		// Token: 0x04000690 RID: 1680
		private OA.BLL.JC_MessageRead bllMessageRead = new OA.BLL.JC_MessageRead();

		// Token: 0x04000691 RID: 1681
		private OA.Model.JC_MessageRead modelMessageRead = new OA.Model.JC_MessageRead();

		// Token: 0x04000692 RID: 1682
		private YunEdu.BLL.aspnet_Modules_m bllmodule_m = new YunEdu.BLL.aspnet_Modules_m();

		// Token: 0x04000693 RID: 1683
		private string _menuId = string.Empty;

		// Token: 0x04000694 RID: 1684
		private string _returnUrl = string.Empty;

		// Token: 0x04000695 RID: 1685
		protected HtmlForm form1;

		// Token: 0x04000696 RID: 1686
		protected HiddenField hdUserName;

		// Token: 0x04000697 RID: 1687
		protected Literal Literal7;

		// Token: 0x04000698 RID: 1688
		protected Literal Literal8;

		// Token: 0x04000699 RID: 1689
		protected Literal Literal1;

		// Token: 0x0400069A RID: 1690
		protected Literal Literal2;

		// Token: 0x0400069B RID: 1691
		protected Literal Literal4;

		// Token: 0x0400069C RID: 1692
		protected Literal Literal6;

		// Token: 0x0400069D RID: 1693
		protected Literal Literal5;

		// Token: 0x0400069E RID: 1694
		protected Literal Literal3;

		// Token: 0x0400069F RID: 1695
		protected HtmlGenericControl operation;

		// Token: 0x040006A0 RID: 1696
		protected DropDownList ddlCheckResult;

		// Token: 0x040006A1 RID: 1697
		protected HtmlTextArea txtYiJian;

		// Token: 0x040006A2 RID: 1698
		protected HtmlGenericControl nextStep;

		// Token: 0x040006A3 RID: 1699
		protected RadioButton RadioButton1;

		// Token: 0x040006A4 RID: 1700
		protected RadioButton RadioButton2;

		// Token: 0x040006A5 RID: 1701
		protected TextBox txtReceiveName;

		// Token: 0x040006A6 RID: 1702
		protected HiddenField hfReceiveIDs;

		// Token: 0x040006A7 RID: 1703
		protected HiddenField hidPhones;

		// Token: 0x040006A8 RID: 1704
		protected Button Button1;

		// Token: 0x040006A9 RID: 1705
		protected HtmlGenericControl Receipt;

		// Token: 0x040006AA RID: 1706
		protected HtmlInputHidden file_path;

		// Token: 0x040006AB RID: 1707
		protected HtmlTextArea txtMessage;

		// Token: 0x040006AC RID: 1708
		protected Button Button2;
	}
}
