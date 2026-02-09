using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using OA.BLL;
using OA.Common;
using OA.Common.DEncrypt;
using OA.Model;
using OA.Modules.Page;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace OA.Web.oa.Admin.Office
{
	// Token: 0x02000088 RID: 136
	public class Office_GongWen_cu : AdminCommonJC
	{
		// Token: 0x060002FB RID: 763 RVA: 0x0003BF44 File Offset: 0x0003A144
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this._columnId = base.modelAreaUser.ColumnID.ToString();
				this.DefaultDataBound();
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0003BF78 File Offset: 0x0003A178
		private void DefaultDataBound()
		{
			this.hdUserName.Value = base.UserName;
			this.txtDep.Value = base.modelAreaUser.AreaName;
			this.dropLiucheng.DataSource = this.bllliucheng.GetList("AreaPath='" + base.modelAreaUser.ColumnPath + "' and ParentID=0");
			this.dropLiucheng.DataTextField = "LiuChengName";
			this.dropLiucheng.DataValueField = "LiuChengID";
			this.dropLiucheng.DataBind();
			this.dropLiucheng.Items.Insert(0, new ListItem("内部流转", "0"));
			this.dropLiucheng.Items.Insert(1, new ListItem("下发公文", "-2"));
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0003C048 File Offset: 0x0003A248
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			new OA.BLL.aspnet_Membership();
			new OA.BLL.BM_Areas();
			string str = "";
			this.modelgongwen = new OA.Model.OA_GongWen();
			this.modelgongwen.GongWenTitle = this.txtBiaoti.Value;
			this.modelgongwen.GongWenContent = this.txtContent.Value;
			if (this.dropLiucheng.Value == "-1")
			{
				this.modelgongwen.IsGlobal = true;
				this.modelgongwen.LiuChengID = new int?(0);
				this.modelgongwen.ReceiveUsers = "";
			}
			else
			{
				if (this.dropLiucheng.Value == "0")
				{
					this.modelgongwen.IsGlobal = false;
					this.modelgongwen.LiuChengID = new int?(0);
					this.strJson = "[" + this.hfReceiveIDs.Value.Remove(this.hfReceiveIDs.Value.Length - 1) + "]";
					List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(this.strJson);
					using (List<AdminHomePage.Receive>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							AdminHomePage.Receive receive = enumerator.Current;
							OA.Model.OA_GongWen oa_GongWen = this.modelgongwen;
							oa_GongWen.ReceiveUsers = oa_GongWen.ReceiveUsers + receive.UserId + ",";
							str = str + receive.UserId + ",";
						}
						goto IL_200;
					}
				}
				if (this.dropLiucheng.Value == "-2")
				{
					this.modelgongwen.IsGlobal = false;
					this.modelgongwen.LiuChengID = new int?(0);
					this.modelgongwen.ReceiveUsers = "";
					this.modelgongwen.GongWenStatus = new int?(3);
				}
				else
				{
					this.modelgongwen.IsGlobal = false;
					this.modelgongwen.LiuChengID = new int?(int.Parse(this.dropLiucheng.Value));
					this.modelgongwen.ReceiveUsers = "";
				}
			}
			IL_200:
			this.modelgongwen.Views = new int?(0);
			this.modelgongwen.SendTime = new DateTime?(DateTime.Now);
			this.modelgongwen.SendUserID = new Guid(base.UserId);
			this.modelgongwen.UpdateTime = new DateTime?(DateTime.Now);
			this.modelgongwen.CanForward = this.chkZhuanFa.Checked;
			this.modelgongwen.IsReceipt = this.chkHuiZhi.Checked;
			this.modelgongwen.GongWenNO = this.txtNO.Value;
			this.modelgongwen.GongWenDept = this.txtDep.Value;
			this.modelgongwen.GongWenStatus = new int?(0);
			this.modelgongwen.AreaId = new int?(base.modelAreaUser.ColumnID);
			this.modelgongwen.AreaPath = base.modelAreaUser.ColumnPath;
			int num = this.bllgongwen.Add(this.modelgongwen);
			if (num > 0)
			{
				foreach (string text in this.file_path.Value.Split(new char[]
				{
					','
				}))
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						this.modelfile = new OA.Model.OA_GongWen_Files();
						this.modelfile.FilePath = IO.UploadMoveFile(base.Server.MapPath("/"), text, "/userfiles/" + base.UserName + "/files/gongwen/", base.UserName, "");
						FileInfo fileInfo = new FileInfo(base.Server.MapPath(this.modelfile.FilePath));
						if (fileInfo.Exists)
						{
							this.modelfile.GongWenID = new int?(num);
							this.modelfile.FileName = Path.GetFileName(text);
							this.modelfile.Size = new int?(int.Parse(fileInfo.Length.ToString()));
							this.modelfile.IsDelete = false;
							this.modelfile.CreateTime = new DateTime?(DateTime.Now);
							this.modelfile.CreateUser = new Guid(base.UserId);
							this.bllfile.Add(this.modelfile);
						}
					}
				}
				if (!this.bllgongwen.GetCheckKey())
				{
					this.modelgongwen = this.bllgongwen.GetModel(num);
					if (this.modelgongwen != null)
					{
						this.modelgongwen.GongWenStatus = new int?(1);
						if (this.modelgongwen.IsGlobal)
						{
							OA.BLL.OA_Messages.SendMessage(base.UserId, "您有一个新公文需要签收", " [来自 " + base.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						else if (this.modelgongwen.ReceiveUsers != "")
						{
							OA.BLL.OA_Messages.SendMessage(base.UserId, this.modelgongwen.ReceiveUsers, "您有一个新公文需要签收", " [来自 " + base.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						else if (this.modelgongwen.LiuChengID > 0 && this.modelgongwen.NowNode == 0)
						{
							string toUserList = "";
							this.modelgongwen.NowNode = new int?(this.bllliucheng.FindNowNode(this.modelgongwen.LiuChengID.Value, out toUserList));
							OA.BLL.OA_Messages.SendMessage(base.UserId, toUserList, "您有一个新公文需要签收", " [来自 " + base.UserName + "] " + this.modelgongwen.GongWenTitle, false, false);
						}
						this.bllgongwen.Update(this.modelgongwen);
					}
				}
				if (!string.IsNullOrEmpty(this.modelgongwen.ReceiveUsers))
				{
					this.modelmessage = new OA.Model.JC_Message();
					List<AdminHomePage.Receive> list2 = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(this.strJson);
					try
					{
						if (list2.Count == 1)
						{
							using (List<AdminHomePage.Receive>.Enumerator enumerator2 = list2.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									AdminHomePage.Receive receive2 = enumerator2.Current;
									this.bllmessage.AddMessage(new Guid(receive2.UserId), CodeTable.MessageType.gong_wen, this.modelgongwen.GongWenID.ToString());
								}
								goto IL_6F0;
							}
						}
						List<string> list3 = new List<string>();
						foreach (AdminHomePage.Receive receive3 in list2)
						{
							list3.Add(receive3.UserId);
						}
						this.bllmessage.AddMessage(list3, CodeTable.MessageType.gong_wen, this.modelgongwen.GongWenID.ToString());
						IL_6F0:
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						string text2 = this.modelgongwen.GongWenTitle;
						List<string> list4 = new List<string>();
						new List<string>();
						string cname = this.bll_users.GetCName(new Guid(base.UserId));
						string str2 = YunEdu.Common.DEncrypt.DESEncrypt.Encrypt(this.bllmodule_m.GetList("ModuleUrl like '/m/oa/office/gongwen_list.html%'").Tables[0].Rows[0]["ModuleId"].ToString());
						int num2 = 0;
						foreach (AdminHomePage.Receive receive4 in list2)
						{
							num2++;
							list4.Add(receive4.UserName);
							if (num2 % 100 == 0 || num2 == list2.Count)
							{
								QyNewsMessage qyNewsMessage = new QyNewsMessage();
								QyArticlesNews qyArticlesNews = new QyArticlesNews();
								if (text2.Length > 18)
								{
									text2 = text2.Substring(0, 18) + "...";
								}
								qyArticlesNews.title = text2;
								qyArticlesNews.description = cname + "给您发送了一份公文。";
								qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/evaluate.jpg";
								qyArticlesNews.url = "http://" + base.Request.Url.Authority + "/m/oa/office/gongwen_list.html?category=oa&MenuId=" + str2;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.公文流转, "");
								qyNewsMessage.touser = string.Join("|", list4);
								qyNewsMessage.toparty = null;
								qyNewsMessage.totag = null;
								qySendMessageApi.SendMessage(qyNewsMessage);
								list4.Clear();
							}
						}
					}
					catch (Exception)
					{
					}
				}
			}
			string text3 = YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]);
			string text4 = text3.Substring(0, 2);
			string str3 = YunEdu.Common.DEncrypt.DESEncrypt.Encrypt(this.bll_modules.GetList(string.Concat(new string[]
			{
				"ModuleId like '",
				text4,
				"%' and  IsShow=1 and ModuleUrl like '/oa/admin/Office/Office_GongWen_Manager.aspx?t=",
				text3,
				"%'"
			})).Tables[0].Rows[0]["ModuleId"].ToString());
			MessageBox.ShowAndRedirect(this, "公文添加成功！", "Office_GongWen_Manager.aspx?t=" + text3 + "&MenuId=" + str3, "succeed", "");
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0003CA48 File Offset: 0x0003AC48
		protected void btnSave_Click(object sender, EventArgs e)
		{
			this.modelgongwen = new OA.Model.OA_GongWen();
			this.modelgongwen.GongWenTitle = this.txtBiaoti.Value;
			this.modelgongwen.GongWenContent = this.txtContent.Value;
			if (this.dropLiucheng.Value == "-2")
			{
				this.modelgongwen.IsGlobal = false;
				this.modelgongwen.LiuChengID = new int?(0);
				this.modelgongwen.ReceiveUsers = "";
				this.modelgongwen.GongWenStatus = new int?(3);
				this.modelgongwen.Views = new int?(0);
				this.modelgongwen.SendTime = new DateTime?(DateTime.Now);
				this.modelgongwen.SendUserID = new Guid(base.UserId);
				this.modelgongwen.UpdateTime = new DateTime?(DateTime.Now);
				this.modelgongwen.CanForward = this.chkZhuanFa.Checked;
				this.modelgongwen.IsReceipt = this.chkHuiZhi.Checked;
				this.modelgongwen.GongWenNO = this.txtNO.Value;
				this.modelgongwen.GongWenDept = this.txtDep.Value;
				this.modelgongwen.AreaId = new int?(base.modelAreaUser.ColumnID);
				this.modelgongwen.AreaPath = base.modelAreaUser.ColumnPath;
				int num = this.bllgongwen.Add(this.modelgongwen);
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("UserId");
				dataTable.Columns.Add("Name");
				dataTable.Columns.Add("Phone");
				if (num > 0)
				{
					foreach (string text in this.file_path.Value.Split(new char[]
					{
						','
					}))
					{
						if (!string.IsNullOrWhiteSpace(text))
						{
							this.modelfile = new OA.Model.OA_GongWen_Files();
							this.modelfile.FilePath = IO.UploadMoveFile(base.Server.MapPath("/"), text, "/userfiles/" + base.UserName + "/files/gongwen/", base.UserName, "");
							FileInfo fileInfo = new FileInfo(base.Server.MapPath(this.modelfile.FilePath));
							if (fileInfo.Exists)
							{
								this.modelfile.GongWenID = new int?(num);
								this.modelfile.FileName = Path.GetFileName(text);
								this.modelfile.Size = new int?(int.Parse(fileInfo.Length.ToString()));
								this.modelfile.IsDelete = false;
								this.modelfile.CreateTime = new DateTime?(DateTime.Now);
								this.modelfile.CreateUser = new Guid(base.UserId);
								this.bllfile.Add(this.modelfile);
							}
						}
					}
					if (!string.IsNullOrEmpty(this.hfReceiveIDs.Value))
					{
						new OA.BLL.aspnet_Users();
						OA.BLL.BM_Areas bm_Areas = new OA.BLL.BM_Areas();
						OA.BLL.aspnet_Membership aspnet_Membership = new OA.BLL.aspnet_Membership();
						new OA.BLL.UserGroup_detail();
						this.strJson = "[" + this.hfReceiveIDs.Value.Remove(this.hfReceiveIDs.Value.Length - 1) + "]";
						List<AdminHomePage.Receive> list = JsonConvert.DeserializeObject<List<AdminHomePage.Receive>>(this.strJson);
						foreach (AdminHomePage.Receive receive in list)
						{
							this.modelcheck = new OA.Model.OA_GongWen_Check();
							Guid guid = new Guid(receive.UserId);
							string name = receive.Name;
							OA.Model.BM_Areas model = bm_Areas.GetModel(int.Parse(receive.ColumnId));
							this.modelcheck.CheckName = name;
							this.modelcheck.CheckTime = new DateTime?(DateTime.Now);
							this.modelcheck.CheckUser = guid;
							this.modelcheck.GongWenID = new int?(num);
							this.modelcheck.IsPassed = false;
							this.modelcheck.LiuChengID = new int?(0);
							this.modelcheck.IsToOther = false;
							this.modelcheck.SchoolID = new int?(model.ColumnID);
							this.modelcheck.SchoolName = model.AreaName;
							this.bllcheck.Add(this.modelcheck);
							DataRow dataRow = dataTable.NewRow();
							dataRow["UserId"] = guid;
							dataRow["Name"] = name;
							OA.Model.aspnet_Membership model2 = aspnet_Membership.GetModel(guid);
							if (model2 != null && !string.IsNullOrEmpty(model2.MobilePhone))
							{
								dataRow["Phone"] = OA.Common.DEncrypt.DESEncrypt.Decrypt(model2.MobilePhone);
							}
							dataTable.Rows.Add(dataRow);
							this.bllmessage.AddMessage(guid, CodeTable.MessageType.gong_wen, num.ToString());
						}
					}
				}
				string text2 = YunEdu.Common.DEncrypt.DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]);
				string text3 = text2.Substring(0, 2);
				string text4 = YunEdu.Common.DEncrypt.DESEncrypt.Encrypt(this.bll_modules.GetList(string.Concat(new string[]
				{
					"ModuleId like '",
					text3,
					"%' and  IsShow=1 and ModuleUrl like '/oa/admin/Office/Office_GongWen_Manager.aspx?t=",
					text2,
					"%'"
				})).Tables[0].Rows[0]["ModuleId"].ToString());
				string text5 = "art.dialog({icon: 'succeed',content: '公文下发成功！',title:''});";
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					text5 = string.Concat(new string[]
					{
						text5,
						"SmsSend('success','",
						num.ToString(),
						"','",
						this.modelgongwen.GongWenTitle,
						"','",
						base.UserId,
						"','",
						JsonConvert.SerializeObject(dataTable),
						"');"
					});
				}
				text5 = string.Concat(new string[]
				{
					text5,
					"Redirect('",
					text2,
					"','",
					text4,
					"');"
				});
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>" + text5 + "</script>");
			}
		}

		// Token: 0x040006B9 RID: 1721
		private OA.BLL.OA_LiuCheng bllliucheng = new OA.BLL.OA_LiuCheng();

		// Token: 0x040006BA RID: 1722
		private OA.Model.OA_LiuCheng modelliucheng = new OA.Model.OA_LiuCheng();

		// Token: 0x040006BB RID: 1723
		private OA.BLL.OA_GongWen bllgongwen = new OA.BLL.OA_GongWen();

		// Token: 0x040006BC RID: 1724
		private OA.Model.OA_GongWen modelgongwen = new OA.Model.OA_GongWen();

		// Token: 0x040006BD RID: 1725
		private OA.BLL.OA_GongWen_Check bllcheck = new OA.BLL.OA_GongWen_Check();

		// Token: 0x040006BE RID: 1726
		private OA.Model.OA_GongWen_Check modelcheck = new OA.Model.OA_GongWen_Check();

		// Token: 0x040006BF RID: 1727
		private OA.BLL.OA_GongWen_Files bllfile = new OA.BLL.OA_GongWen_Files();

		// Token: 0x040006C0 RID: 1728
		private OA.Model.OA_GongWen_Files modelfile = new OA.Model.OA_GongWen_Files();

		// Token: 0x040006C1 RID: 1729
		private OA.BLL.JC_Message bllmessage = new OA.BLL.JC_Message();

		// Token: 0x040006C2 RID: 1730
		private OA.Model.JC_Message modelmessage = new OA.Model.JC_Message();

		// Token: 0x040006C3 RID: 1731
		private YunEdu.BLL.aspnet_Modules bll_modules = new YunEdu.BLL.aspnet_Modules();

		// Token: 0x040006C4 RID: 1732
		private aspnet_Modules_m bllmodule_m = new aspnet_Modules_m();

		// Token: 0x040006C5 RID: 1733
		private YunEdu.BLL.aspnet_Users bll_users = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040006C6 RID: 1734
		private string strJson = "";

		// Token: 0x040006C7 RID: 1735
		public string _columnId = string.Empty;

		// Token: 0x040006C8 RID: 1736
		protected HtmlForm formGongWen_cu;

		// Token: 0x040006C9 RID: 1737
		protected Button btnSend;

		// Token: 0x040006CA RID: 1738
		protected HtmlSelect dropLiucheng;

		// Token: 0x040006CB RID: 1739
		protected HtmlInputText txtBiaoti;

		// Token: 0x040006CC RID: 1740
		protected HtmlInputText txtNO;

		// Token: 0x040006CD RID: 1741
		protected HtmlInputText txtDep;

		// Token: 0x040006CE RID: 1742
		protected HiddenField hfReceiveIDs;

		// Token: 0x040006CF RID: 1743
		protected HiddenField hidSchoolReceive;

		// Token: 0x040006D0 RID: 1744
		protected HtmlInputHidden file_path;

		// Token: 0x040006D1 RID: 1745
		protected HtmlTextArea txtContent;

		// Token: 0x040006D2 RID: 1746
		protected CheckBox chkZhuanFa;

		// Token: 0x040006D3 RID: 1747
		protected CheckBox chkHuiZhi;

		// Token: 0x040006D4 RID: 1748
		protected Button btnSubmit;

		// Token: 0x040006D5 RID: 1749
		protected Button btnSave;

		// Token: 0x040006D6 RID: 1750
		protected HiddenField hdUserName;
	}
}
