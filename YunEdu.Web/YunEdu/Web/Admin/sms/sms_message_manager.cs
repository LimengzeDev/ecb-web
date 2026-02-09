using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.sms
{
	// Token: 0x02000090 RID: 144
	public class sms_message_manager : AdminCommonJC
	{
		// Token: 0x06000373 RID: 883 RVA: 0x0003CF31 File Offset: 0x0003B131
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0003CF34 File Offset: 0x0003B134
		protected void btnSend_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidSendType.Value) && !string.IsNullOrEmpty(this.txtMsgContent.Text.Trim()))
			{
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("Name");
				dataTable.Columns.Add("UserName");
				string[] array = this.hidAllUsers.Value.Split(new char[]
				{
					','
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string[] array2 = array[i].Split(new char[]
					{
						':'
					}, StringSplitOptions.None);
					DataRow dataRow = dataTable.NewRow();
					dataRow["Name"] = array2[1];
					dataRow["UserName"] = array2[0];
					dataTable.Rows.Add(dataRow);
				}
				if (dataTable.Rows.Count <= 0 && string.IsNullOrEmpty(this.txtInputNumber.Text.Trim()))
				{
					MessageBox.Show(this, "请选择联系人!");
					return;
				}
				if (this.hidSendType.Value.Contains("1"))
				{
					this.modelStationSMS.ID = Guid.NewGuid();
					this.modelStationSMS.IsEnabled = true;
					this.modelStationSMS.NoteContent = DataSecurity.FilteSQLStr(this.txtMsgContent.Text.Trim());
					this.modelStationSMS.NoteDate = new DateTime?(DateTime.Now);
					this.modelStationSMS.NoteTitle = this.txtMsgTitle.Text;
					this.modelStationSMS.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modelStationSMS.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this.modelStationSMS.UserID = new Guid(base.UserId);
					this.modelStationSMS.SmsType = new int?(0);
					if (!this.bllStationSMS.Add(this.modelStationSMS))
					{
						MessageBox.Show(this, "发送失败");
						return;
					}
					if (!this.bllSmsUsers.BatAdd(this.modelStationSMS.ID, dataTable))
					{
						this.bllStationSMS.Delete(this.modelStationSMS.ID);
						MessageBox.Show(this, "发送失败!");
						return;
					}
					if (this.hidSendType.Value.Contains("2"))
					{
						QySendMessageApi qySendMessageApi = new QySendMessageApi();
						new QyDeptApi();
						DataTable dataTable2 = new YunEdu.BLL.aspnet_Modules_m().GetList("ModuleUrl like '/m/yun/m_schoolNotes_list.html%'").Tables[0];
						string url = string.Empty;
						if (dataTable2.Rows.Count > 0)
						{
							string text = DESEncrypt.Encrypt(dataTable2.Rows[0]["ModuleId"].ToString());
							url = string.Concat(new object[]
							{
								HttpContext.Current.Request.Url.Host,
								"/m/yun/m_stationSms_detail.html?back=false&ctlId=btnDetail&MenuId=",
								text,
								"&id=",
								this.modelStationSMS.ID
							});
						}
						string noteTitle = this.modelStationSMS.NoteTitle;
						int num = 0;
						string text2 = "";
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow2 = (DataRow)obj;
							if (dataRow2["UserName"].ToString() != "")
							{
								num++;
								text2 = text2 + dataRow2["UserName"].ToString() + "|";
								if (num % 1000 == 0 || num == dataTable.Rows.Count)
								{
									QyNewsMessage qyNewsMessage = new QyNewsMessage();
									QyArticlesNews qyArticlesNews = new QyArticlesNews();
									text2 = text2.Substring(0, text2.Length - 1);
									qyArticlesNews.title = noteTitle;
									qyArticlesNews.description = "微信消息推送";
									qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolstation.jpg";
									qyArticlesNews.url = url;
									qyNewsMessage.news.articles.Add(qyArticlesNews);
									qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
									qyNewsMessage.touser = text2;
									qyNewsMessage.toparty = null;
									qyNewsMessage.totag = null;
									qySendMessageApi.SendMessage(qyNewsMessage);
									text2 = "";
								}
							}
						}
						if (!this.hidSendType.Value.Contains("3"))
						{
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>alert('发送成功!'); ClearAll();</script>");
							return;
						}
					}
					else if (!this.hidSendType.Value.Contains("3"))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>alert('发送成功!'); ClearAll();</script>");
						return;
					}
				}
				else if (this.hidSendType.Value.Contains("2"))
				{
					this.modelStationSMS.ID = Guid.NewGuid();
					this.modelStationSMS.IsEnabled = true;
					this.modelStationSMS.NoteContent = DataSecurity.FilteSQLStr(this.txtMsgContent.Text.Trim());
					this.modelStationSMS.NoteDate = new DateTime?(DateTime.Now);
					this.modelStationSMS.NoteTitle = "微信消息推送";
					this.modelStationSMS.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modelStationSMS.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this.modelStationSMS.UserID = new Guid(base.UserId);
					this.modelStationSMS.SmsType = new int?(1);
					if (!this.bllStationSMS.Add(this.modelStationSMS))
					{
						MessageBox.Show(this, "发送失败!");
						return;
					}
					if (!this.bllSmsUsers.BatAdd(this.modelStationSMS.ID, dataTable))
					{
						this.bllStationSMS.Delete(this.modelStationSMS.ID);
						MessageBox.Show(this, "发送失败!");
						return;
					}
					QySendMessageApi qySendMessageApi2 = new QySendMessageApi();
					new QyDeptApi();
					DataTable dataTable3 = new YunEdu.BLL.aspnet_Modules_m().GetList("ModuleUrl like '/m/yun/m_schoolNotes_list.html%'").Tables[0];
					string url2 = string.Empty;
					if (dataTable3.Rows.Count > 0)
					{
						string text3 = DESEncrypt.Encrypt(dataTable3.Rows[0]["ModuleId"].ToString());
						url2 = string.Concat(new object[]
						{
							HttpContext.Current.Request.Url.Host,
							"/m/yun/m_stationSms_detail.html?back=false&ctlId=btnStation&MenuId=",
							text3,
							"&id=",
							this.modelStationSMS.ID
						});
					}
					string noteTitle2 = this.modelStationSMS.NoteTitle;
					int num2 = 0;
					string text4 = "";
					foreach (object obj2 in dataTable.Rows)
					{
						DataRow dataRow3 = (DataRow)obj2;
						if (dataRow3["UserName"].ToString() != "")
						{
							num2++;
							text4 = text4 + dataRow3["UserName"].ToString() + "|";
							if (num2 % 1000 == 0 || num2 == dataTable.Rows.Count)
							{
								QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
								QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
								text4 = text4.Substring(0, text4.Length - 1);
								qyArticlesNews2.title = noteTitle2;
								qyArticlesNews2.description = "微信消息推送";
								qyArticlesNews2.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolstation.jpg";
								qyArticlesNews2.url = url2;
								qyNewsMessage2.news.articles.Add(qyArticlesNews2);
								qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
								qyNewsMessage2.touser = text4;
								qyNewsMessage2.toparty = null;
								qyNewsMessage2.totag = null;
								qySendMessageApi2.SendMessage(qyNewsMessage2);
								text4 = "";
							}
						}
					}
					if (!this.hidSendType.Value.Contains("3"))
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>alert('发送成功!'); ClearAll();</script>");
						return;
					}
				}
				if (this.hidSendType.Value.Contains("3"))
				{
					DataTable dataTable4 = new DataTable();
					List<string> list = new List<string>();
					dataTable4.Columns.Add("UserId");
					dataTable4.Columns.Add("Phone");
					dataTable4.Columns.Add("Name");
					dataTable4.Columns.Add("UserName");
					if (!string.IsNullOrEmpty(this.txtInputNumber.Text.Trim()))
					{
						string[] array3 = this.txtInputNumber.Text.Trim().Split(new char[]
						{
							','
						});
						for (int j = 0; j < array3.Length; j++)
						{
							if (PageValidate.IsMobilePhone(array3[j]) && !list.Contains(array3[j]))
							{
								DataRow dataRow4 = dataTable4.NewRow();
								dataRow4["UserId"] = Guid.Empty;
								dataRow4["Name"] = "自选用户";
								dataRow4["Phone"] = array3[j];
								dataRow4["UserName"] = "";
								dataTable4.Rows.Add(dataRow4);
								list.Add(array3[j]);
							}
						}
					}
					if (!string.IsNullOrEmpty(this.hidSendUsers.Value))
					{
						string[] array4 = this.hidSendUsers.Value.Split(new char[]
						{
							','
						});
						for (int k = 0; k < array4.Length; k++)
						{
							string[] array5 = array4[k].Split(new char[]
							{
								':'
							});
							string text5 = array5[0];
							if (array5.Length > 2 && PageValidate.IsMobilePhone(array5[1]))
							{
								string text6 = array5[1];
								string value = array5[2];
								MembershipUser user = Membership.GetUser(text5);
								if (user != null && !list.Contains(text6))
								{
									string value2 = user.ProviderUserKey.ToString();
									DataRow dataRow5 = dataTable4.NewRow();
									dataRow5["UserId"] = value2;
									dataRow5["Phone"] = text6;
									dataRow5["Name"] = value;
									dataRow5["UserName"] = text5;
									dataTable4.Rows.Add(dataRow5);
									list.Add(text6);
								}
							}
						}
					}
					string text7 = string.Empty;
					string content = DataSecurity.FilteSQLStr(this.txtMsgContent.Text.Trim());
					text7 = sms_send.PrepareSend(base.modelAreaUser, "短信管理发送信息", base.UserId, dataTable4, content, false);
					YunEdu.BLL.aspnet_Modules aspnet_Modules = new YunEdu.BLL.aspnet_Modules();
					string arg = "/admin/sms/sms_message_list.aspx";
					DataSet list2 = aspnet_Modules.GetList(string.Format(" charindex(lower(ModuleUrl), '{0}')>0 and IsButton=0 ", arg));
					string text8 = string.Empty;
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
					{
						text8 = list2.Tables[0].Rows[0]["ModuleId"].ToString();
						text8 = DESEncrypt.Encrypt(text8);
					}
					this.hidSendUsers.Value = "";
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
					{
						"<script>viewSmsSend('",
						text8,
						"','",
						text7,
						"');</script>"
					}));
					return;
				}
			}
			else
			{
				MessageBox.Show(this, "请选择输入发送内容!");
			}
		}

		// Token: 0x04000717 RID: 1815
		private YunEdu.Model.JC_StationSMS_Info modelStationSMS = new YunEdu.Model.JC_StationSMS_Info();

		// Token: 0x04000718 RID: 1816
		private YunEdu.BLL.JC_StationSMS_Info bllStationSMS = new YunEdu.BLL.JC_StationSMS_Info();

		// Token: 0x04000719 RID: 1817
		private YunEdu.BLL.JC_StationSMS_Users bllSmsUsers = new YunEdu.BLL.JC_StationSMS_Users();

		// Token: 0x0400071A RID: 1818
		protected HtmlForm form1;

		// Token: 0x0400071B RID: 1819
		protected TextBox txtInputNumber;

		// Token: 0x0400071C RID: 1820
		protected TextBox txtMsgTitle;

		// Token: 0x0400071D RID: 1821
		protected TextBox txtMsgContent;

		// Token: 0x0400071E RID: 1822
		protected Button btnSend;

		// Token: 0x0400071F RID: 1823
		protected HiddenField hidSendUsers;

		// Token: 0x04000720 RID: 1824
		protected HiddenField hidDxPush;

		// Token: 0x04000721 RID: 1825
		protected HiddenField hidAllUsers;

		// Token: 0x04000722 RID: 1826
		protected HiddenField hidSendType;
	}
}
