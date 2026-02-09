using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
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

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000174 RID: 372
	public class JC_SchoolNotes_edit : AdminCommonJC
	{
		// Token: 0x06000A91 RID: 2705 RVA: 0x000E643C File Offset: 0x000E463C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			if (!base.IsPostBack)
			{
				if (this._id != Guid.Empty)
				{
					this.InitPage(this._id);
					this.ShowInfo(this._id);
				}
				else
				{
					if (base.modelAreaUser == null)
					{
						throw new Exception("当前用户没有权限!");
					}
					this.InitPage(default(Guid));
					this.ShowInfo(default(Guid));
				}
			}
			this.Session["path"] = CodeTable.GetDirectory(base.modelAreaUser.ColumnPath, base.UserName, CodeTable.FileType.files);
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x000E6548 File Offset: 0x000E4748
		private void InitPage(Guid id = default(Guid))
		{
			DataTable dataTable = this.bllTeacherDept.GetTeacherDepts(base.UserName).Tables[0];
			string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			this.ddlCeator.Items.Add(new ListItem(cname));
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				this.ddlCeator.Items.Add(new ListItem(dataRow["DeptName"].ToString()));
			}
			if (id != Guid.Empty)
			{
				this.pnlAdd.Visible = false;
				return;
			}
			if (base.modelAreaUser.IsSchool > 0)
			{
				this.pnlCounty.Visible = false;
				this.sendAll.Style.Remove("display");
				this.rblListRole_school.Visible = true;
				this.chkListRole.Visible = false;
				return;
			}
			this.pnlCounty.Visible = true;
			this.rblListRole_school.Visible = false;
			this.chkListRole.Visible = true;
			this.sendUser.Style.Remove("display");
			this.txtUser.Text = "所有人员";
			this.hidModel.Value = "dept&self=1";
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000E66C8 File Offset: 0x000E48C8
		private void ShowInfo(Guid id = default(Guid))
		{
			if (id != Guid.Empty)
			{
				this.modelSchoolNotes = this.bllSchoolNotes.GetModel(id);
				this.lblSchool.Text = this.bllArea.GetModel(this.modelSchoolNotes.SchoolColumnID.Value).AreaName;
				this.txtTitle.Text = this.modelSchoolNotes.NoteTitle;
				this.txtContents.Text = this.modelSchoolNotes.NoteContent;
				this.cbIsEnabled.Checked = this.modelSchoolNotes.IsEnabled;
				this.ddlType.SelectedValue = ((this.modelSchoolNotes.NoteType == null) ? "1" : this.modelSchoolNotes.NoteType.Value.ToString());
				this.ddlCounty.SelectedValue = this.modelSchoolNotes.SendType.ToString();
				ListItem listItem = this.ddlCeator.Items.FindByText(this.modelSchoolNotes.Creator);
				if (listItem != null)
				{
					listItem.Selected = true;
					return;
				}
			}
			else
			{
				this.modeArea = this.bllArea.GetModel(base.modelAreaUser.ColumnID);
				if (this.modeArea != null)
				{
					this.lblSchool.Text = this.modeArea.AreaName;
				}
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000E682C File Offset: 0x000E4A2C
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.txtContents.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "layer.msg('请填写公告内容')");
				return;
			}
			if (!(this._id != Guid.Empty) || !(this._act == CodeTable.ActionType.Edit.ToString()))
			{
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					string text = "";
					if (base.modelAreaUser.IsSchool > 0)
					{
						if (this.rblListRole_school.SelectedValue == "")
						{
							MessageBox.ResponseScript(this, "layer.msg('请选择发送对象')");
							return;
						}
						text = this.rblListRole_school.SelectedValue;
						if (this.rblListRole_school.SelectedItem.Value == "6")
						{
							text = "1|2|3|";
							this.modelSchoolNotes.Ids = "0";
						}
						else
						{
							if (this.hidUser.Value.Length <= 0)
							{
								MessageBox.ResponseScript(this, "layer.msg('请选择发送范围')");
								return;
							}
							this.modelSchoolNotes.Ids = this.hidUser.Value;
						}
					}
					else if (this.ddlCounty.SelectedValue == "3")
					{
						for (int i = 0; i < this.chkListRole.Items.Count; i++)
						{
							if (this.chkListRole.Items[i].Selected)
							{
								text = text + this.chkListRole.Items[i].Value + "|";
								this.modelSchoolNotes.Ids = "0";
							}
						}
						if (text.Length == 0 && base.modelAreaUser.ColumnDepth > 3)
						{
							MessageBox.ResponseScript(this, "layer.msg('请选择发送对象')");
							return;
						}
					}
					else if (this.ddlCounty.SelectedValue == "2")
					{
						this.modelSchoolNotes.SendArea = "1|5|";
						if (this.hidArea.Value == "0")
						{
							this.modelSchoolNotes.Ids = "0";
						}
						else
						{
							if (this.hidArea.Value.Split(new char[]
							{
								','
							}).Length <= 0)
							{
								MessageBox.ResponseScript(this, "layer.msg('请选择下发区域')");
								return;
							}
							StringBuilder stringBuilder = new StringBuilder();
							foreach (string s in this.hidArea.Value.Split(new char[]
							{
								','
							}))
							{
								int columnId;
								if (int.TryParse(s, out columnId))
								{
									DataTable dataTable = this.bllUser.GetList(Guid.Empty, columnId, "shouwen").Tables[0];
									foreach (object obj in dataTable.Rows)
									{
										DataRow dataRow = (DataRow)obj;
										stringBuilder.Append(dataRow["UserId"].ToString() + ",");
									}
								}
							}
							if (stringBuilder.ToString().Length <= 0)
							{
								MessageBox.ResponseScript(this, "layer.msg('所选地区没有配置收文人')");
								return;
							}
							this.modelSchoolNotes.Ids = stringBuilder.ToString();
						}
					}
					else
					{
						if (this.hidUser.Value.Length <= 0)
						{
							MessageBox.ResponseScript(this, "layer.msg('请选择发送范围')");
							return;
						}
						this.modelSchoolNotes.Ids = this.hidUser.Value;
					}
					this.modelSchoolNotes.ID = Guid.NewGuid();
					this.modelSchoolNotes.UserID = new Guid(base.UserId);
					this.modelSchoolNotes.NoteContent = StringHelper.FilterIllegalWords(this.txtContents.Text);
					this.modelSchoolNotes.NoteTitle = StringHelper.FilterIllegalWords(this.txtTitle.Text);
					this.modelSchoolNotes.NoteDate = new DateTime?(DateTime.Now);
					this.modelSchoolNotes.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
					this.modelSchoolNotes.SchoolColumnPath = base.modelAreaUser.ColumnPath;
					this.modelSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
					this.modelSchoolNotes.IsRemind = this.cbIsRemind.Checked;
					this.modelSchoolNotes.SendType = Convert.ToInt32(this.ddlCounty.SelectedValue);
					this.modelSchoolNotes.Creator = this.ddlCeator.SelectedItem.Text;
					this.modelSchoolNotes.NoteType = new int?((this.ddlType.SelectedValue == "") ? 1 : Convert.ToInt32(this.ddlType.SelectedValue));
					this.modelSchoolNotes.SendArea = text;
					this.modelSchoolNotes.TermID = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).ID;
					this.modelSchoolNotes.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
					if (this.bllSchoolNotes.Add(this.modelSchoolNotes))
					{
						this.btnSubmit.Enabled = false;
						if (this.modelSchoolNotes.IsRemind && this.modelSchoolNotes.IsEnabled)
						{
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							new QyDeptApi();
							string text2 = "";
							DataTable dataTable2 = new YunEdu.BLL.aspnet_Modules_m().GetList("ModuleUrl like '/m/yun/m_schoolNotes_list.html%'").Tables[0];
							string url = string.Empty;
							if (dataTable2.Rows.Count > 0)
							{
								string text3 = DESEncrypt.Encrypt(dataTable2.Rows[0]["ModuleId"].ToString());
								url = string.Concat(new object[]
								{
									HttpContext.Current.Request.Url.Authority,
									"/m/yun/m_schoolNote_detail.html?back=false&ctlId=btnDetail&MenuId=",
									text3,
									"&id=",
									this.modelSchoolNotes.ID
								});
							}
							string title = (this.modelSchoolNotes.NoteTitle.Length > 18) ? (this.modelSchoolNotes.NoteTitle.Substring(0, 18) + "...") : this.modelSchoolNotes.NoteTitle;
							if (base.modelAreaUser.ColumnDepth > 3)
							{
								int num = 0;
								if (text.Contains('1'))
								{
									List<YunEdu.Model.UserInfos> modelList = new YunEdu.BLL.UserInfos().GetModelList(string.Format("UserStatus=0 and IsDelete=0 and ColumnId={0}", this.modelSchoolNotes.SchoolColumnID));
									foreach (YunEdu.Model.UserInfos userInfos in modelList)
									{
										num++;
										text2 = text2 + userInfos.UserNo + "|";
										if (num % 100 == 0 || num == modelList.Count)
										{
											QyNewsMessage qyNewsMessage = new QyNewsMessage();
											QyArticlesNews qyArticlesNews = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews.title = title;
											qyArticlesNews.description = "学校公告";
											qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews.url = url;
											qyNewsMessage.news.articles.Add(qyArticlesNews);
											qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage);
											text2 = "";
										}
									}
								}
								if (text.Contains('2'))
								{
									num = 0;
									List<YunEdu.Model.JC_FamilyInfos> modelList2 = new YunEdu.BLL.JC_FamilyInfos().GetModelList(string.Format("ColumnID={0}", this.modelSchoolNotes.SchoolColumnID));
									foreach (YunEdu.Model.JC_FamilyInfos jc_FamilyInfos in modelList2)
									{
										num++;
										text2 = text2 + jc_FamilyInfos.UserName + "|";
										if (num % 100 == 0 || num == modelList2.Count)
										{
											QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
											QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews2.title = title;
											qyArticlesNews2.description = "学校公告";
											qyArticlesNews2.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews2.url = url;
											qyNewsMessage2.news.articles.Add(qyArticlesNews2);
											qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage2.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage2);
											text2 = "";
										}
									}
								}
								if (text.Contains('3'))
								{
									num = 0;
									List<YunEdu.Model.JC_StudentInfos> modelList3 = new YunEdu.BLL.JC_StudentInfos().GetModelList(string.Format("ColumnId={0}", this.modelSchoolNotes.SchoolColumnID));
									foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos in modelList3)
									{
										num++;
										text2 = text2 + jc_StudentInfos.UserName + "|";
										if (num % 100 == 0 || num == modelList3.Count)
										{
											QyNewsMessage qyNewsMessage3 = new QyNewsMessage();
											QyArticlesNews qyArticlesNews3 = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews3.title = title;
											qyArticlesNews3.description = "学校公告";
											qyArticlesNews3.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews3.url = url;
											qyNewsMessage3.news.articles.Add(qyArticlesNews3);
											qyNewsMessage3.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage3.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage3);
											text2 = "";
										}
									}
								}
							}
							if (base.modelAreaUser.ColumnDepth < 4 && this.modelSchoolNotes.SendType != 2)
							{
								int num2 = 0;
								List<YunEdu.Model.UserInfos> modelList4 = new YunEdu.BLL.UserInfos().GetModelList(string.Format("IsOrg=1 and ColumnId={0}", base.modelAreaUser.ColumnID));
								foreach (YunEdu.Model.UserInfos userInfos2 in modelList4)
								{
									num2++;
									text2 = text2 + userInfos2.UserNo + "|";
									if (num2 % 100 == 0 || num2 == modelList4.Count)
									{
										QyNewsMessage qyNewsMessage4 = new QyNewsMessage();
										QyArticlesNews qyArticlesNews4 = new QyArticlesNews();
										text2 = text2.Substring(0, text2.Length - 1);
										qyArticlesNews4.title = title;
										qyArticlesNews4.description = "教育局公告";
										qyArticlesNews4.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
										qyArticlesNews4.url = url;
										qyNewsMessage4.news.articles.Add(qyArticlesNews4);
										qyNewsMessage4.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
										qyNewsMessage4.touser = text2;
										qySendMessageApi.SendMessage(qyNewsMessage4);
										text2 = "";
									}
								}
							}
							if (base.modelAreaUser.ColumnDepth == 3 && this.modelSchoolNotes.SendType != 1)
							{
								int num3 = 0;
								if (text.Contains('1'))
								{
									DataTable dataTable3 = new YunEdu.BLL.UserInfos().GetList(string.Format("IsOrg=0 and UserStatus=0 and IsDelete=0 and columnpath like '{0}|%'", base.modelAreaUser.ColumnPath)).Tables[0];
									foreach (object obj2 in dataTable3.Rows)
									{
										DataRow dataRow2 = (DataRow)obj2;
										num3++;
										text2 = text2 + dataRow2["UserNo"] + "|";
										if (num3 % 1000 == 0 || num3 == dataTable3.Rows.Count)
										{
											QyNewsMessage qyNewsMessage5 = new QyNewsMessage();
											QyArticlesNews qyArticlesNews5 = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews5.title = title;
											qyArticlesNews5.description = "教育局公告";
											qyArticlesNews5.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews5.url = url;
											qyNewsMessage5.news.articles.Add(qyArticlesNews5);
											qyNewsMessage5.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage5.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage5);
											text2 = "";
										}
									}
								}
								if (text.Contains('2'))
								{
									num3 = 0;
									DataTable dataTable3 = new YunEdu.BLL.JC_FamilyInfos().GetList(string.Format("columnpath like '{0}|%'", base.modelAreaUser.ColumnPath)).Tables[0];
									foreach (object obj3 in dataTable3.Rows)
									{
										DataRow dataRow3 = (DataRow)obj3;
										num3++;
										text2 = text2 + dataRow3["UserName"] + "|";
										if (num3 % 100 == 0 || num3 == dataTable3.Rows.Count)
										{
											QyNewsMessage qyNewsMessage6 = new QyNewsMessage();
											QyArticlesNews qyArticlesNews6 = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews6.title = title;
											qyArticlesNews6.description = "教育局公告";
											qyArticlesNews6.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews6.url = url;
											qyNewsMessage6.news.articles.Add(qyArticlesNews6);
											qyNewsMessage6.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage6.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage6);
											text2 = "";
										}
									}
								}
								if (text.Contains('3'))
								{
									num3 = 0;
									DataTable dataTable3 = new YunEdu.BLL.JC_StudentInfos().GetList(string.Format("columnpath like '{0}|%'", base.modelAreaUser.ColumnPath)).Tables[0];
									foreach (object obj4 in dataTable3.Rows)
									{
										DataRow dataRow4 = (DataRow)obj4;
										num3++;
										text2 = text2 + dataRow4["UserName"] + "|";
										if (num3 % 100 == 0 || num3 == dataTable3.Rows.Count)
										{
											QyNewsMessage qyNewsMessage7 = new QyNewsMessage();
											QyArticlesNews qyArticlesNews7 = new QyArticlesNews();
											text2 = text2.Substring(0, text2.Length - 1);
											qyArticlesNews7.title = title;
											qyArticlesNews7.description = "教育局公告";
											qyArticlesNews7.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews7.url = url;
											qyNewsMessage7.news.articles.Add(qyArticlesNews7);
											qyNewsMessage7.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage7.touser = text2;
											qySendMessageApi.SendMessage(qyNewsMessage7);
											text2 = "";
										}
									}
								}
							}
						}
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('保存成功!'); Reload();</script>");
					}
				}
				return;
			}
			this.modelSchoolNotes = this.bllSchoolNotes.GetModel(this._id);
			this.modelSchoolNotes.NoteTitle = StringHelper.FilterIllegalWords(this.txtTitle.Text);
			this.modelSchoolNotes.NoteContent = StringHelper.FilterIllegalWords(this.txtContents.Text);
			this.modelSchoolNotes.Creator = this.ddlCeator.SelectedItem.Text;
			this.modelSchoolNotes.IsEnabled = this.cbIsEnabled.Checked;
			this.modelSchoolNotes.NoteType = new int?((this.ddlType.SelectedValue == "") ? 1 : Convert.ToInt32(this.ddlType.SelectedValue));
			if (this.bllSchoolNotes.Update(this.modelSchoolNotes))
			{
				this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!');Reload();</script>");
				return;
			}
			this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存失败!');</script>");
		}

		// Token: 0x0400159C RID: 5532
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400159D RID: 5533
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400159E RID: 5534
		private YunEdu.BLL.JC_SchoolNotes bllSchoolNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x0400159F RID: 5535
		private YunEdu.Model.JC_SchoolNotes modelSchoolNotes = new YunEdu.Model.JC_SchoolNotes();

		// Token: 0x040015A0 RID: 5536
		private YunEdu.BLL.JC_Message bllMsg = new YunEdu.BLL.JC_Message();

		// Token: 0x040015A1 RID: 5537
		private YunEdu.BLL.JC_TeacherDept bllTeacherDept = new YunEdu.BLL.JC_TeacherDept();

		// Token: 0x040015A2 RID: 5538
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x040015A3 RID: 5539
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x040015A4 RID: 5540
		private Guid _id;

		// Token: 0x040015A5 RID: 5541
		protected HtmlForm form1;

		// Token: 0x040015A6 RID: 5542
		protected Label lblSchool;

		// Token: 0x040015A7 RID: 5543
		protected HiddenField hidSchoolId;

		// Token: 0x040015A8 RID: 5544
		protected TextBox txtTitle;

		// Token: 0x040015A9 RID: 5545
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x040015AA RID: 5546
		protected TextBox txtContents;

		// Token: 0x040015AB RID: 5547
		protected DropDownList ddlType;

		// Token: 0x040015AC RID: 5548
		protected DropDownList ddlCeator;

		// Token: 0x040015AD RID: 5549
		protected Panel pnlAdd;

		// Token: 0x040015AE RID: 5550
		protected Panel pnlCounty;

		// Token: 0x040015AF RID: 5551
		protected DropDownList ddlCounty;

		// Token: 0x040015B0 RID: 5552
		protected CheckBox cbIsRemind;

		// Token: 0x040015B1 RID: 5553
		protected CheckBox cbIsEnabled;

		// Token: 0x040015B2 RID: 5554
		protected HtmlTableRow sendAll;

		// Token: 0x040015B3 RID: 5555
		protected CheckBoxList chkListRole;

		// Token: 0x040015B4 RID: 5556
		protected RadioButtonList rblListRole_school;

		// Token: 0x040015B5 RID: 5557
		protected HtmlTableRow sendArea;

		// Token: 0x040015B6 RID: 5558
		protected TextBox txtArea;

		// Token: 0x040015B7 RID: 5559
		protected HiddenField hidArea;

		// Token: 0x040015B8 RID: 5560
		protected HtmlTableRow sendUser;

		// Token: 0x040015B9 RID: 5561
		protected TextBox txtUser;

		// Token: 0x040015BA RID: 5562
		protected HiddenField hidUser;

		// Token: 0x040015BB RID: 5563
		protected HiddenField hidModel;

		// Token: 0x040015BC RID: 5564
		protected Button btnSubmit;
	}
}
