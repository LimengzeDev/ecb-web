using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200013E RID: 318
	public class JC_ClassNotes_edit : AdminCommonJC
	{
		// Token: 0x060008C8 RID: 2248 RVA: 0x000BFD34 File Offset: 0x000BDF34
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.Request.QueryString["action"] != null && base.Request.QueryString["ID"] != null)
			{
				this._act = base.Request.QueryString["action"].ToString();
				this._id = new Guid(base.Request.QueryString["ID"]);
			}
			else if (base.Request.QueryString["action"] == CodeTable.ActionType.Add.ToString())
			{
				this._UserId = new Guid(base.UserId);
			}
			if (!base.IsPostBack)
			{
				if (this._id != Guid.Empty)
				{
					this.ShowInfo(this._id);
					return;
				}
				this.ShowInfo(this._UserId);
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000BFE1C File Offset: 0x000BE01C
		private void ShowInfo(Guid ID)
		{
			try
			{
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					if (this.bllUserInfos.GetList(string.Format("UserID='{0}'", ID)).Tables[0].Rows.Count == 0)
					{
						throw new Exception("当前用户不是教师,无权添加公告!");
					}
					string text = this.bllUserInfos.GetList(string.Format("UserID='{0}'", ID)).Tables[0].Rows[0]["ColumnId"].ToString();
					this.hidSchoolId.Value = text;
					this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + text).Tables[0].Rows[0]["AreaName"].ToString();
					if (this.bllTermInfos.GetList("SchoolColumnId=" + text + " and IsCurrentTerm=1").Tables[0].Rows.Count < 1)
					{
						throw new Exception("该学校没有当前学期!");
					}
					this.lblTerm.Text = this.bllTermInfos.GetList("SchoolColumnId=" + text + " and IsCurrentTerm=1").Tables[0].Rows[0]["FullTermName"].ToString();
					DataTable dt = new YunEdu.BLL.JC_Subjects().GetGradeByTeacher(int.Parse(text), base.UserName).Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择年级", " ");
				}
				else if (this._act == CodeTable.ActionType.Edit.ToString())
				{
					this.trSend.Visible = false;
					this.modeClassNotes = this.bllClassNotes.GetModel(ID);
					this.hidSchoolId.Value = this.modeClassNotes.SchoolColumnID.ToString();
					this.lblSchool.Text = this.bllArea.GetList("ColumnID=" + this.modeClassNotes.SchoolColumnID).Tables[0].Rows[0]["AreaName"].ToString();
					this.lblTerm.Text = this.bllTermInfos.GetList(string.Format("ID='{0}'", this.modeClassNotes.TermID)).Tables[0].Rows[0]["FullTermName"].ToString();
					this.ddlGrade.Items.Clear();
					this.ddlGrade.Items.Add(new ListItem(this.bllGradeInfos.GetList(string.Format("ID='{0}'", this.modeClassNotes.GradeID)).Tables[0].Rows[0]["GradeName"].ToString()));
					this.ddlGrade.Enabled = false;
					this.ddlClass.Items.Clear();
					this.ddlClass.Items.Add(new ListItem(this.bllClassInfos.GetList(string.Format("ID='{0}'", this.modeClassNotes.ClassID), "*", "OrderId").Tables[0].Rows[0]["ClassName"].ToString()));
					this.ddlClass.Enabled = false;
					this.txtTitle.Text = this.modeClassNotes.NoteTitle;
					this.txtContents.Text = this.modeClassNotes.NoteContent;
					this.cbIsSmsNote.Checked = this.modeClassNotes.IsSmsNote;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x000C0254 File Offset: 0x000BE454
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._id != Guid.Empty && this._act == CodeTable.ActionType.Edit.ToString())
			{
				this.modeClassNotes = this.bllClassNotes.GetModel(this._id);
				this.modeClassNotes.NoteTitle = this.txtTitle.Text;
				this.modeClassNotes.NoteContent = this.txtContents.Text;
				this.modeClassNotes.IsSmsNote = this.cbIsSmsNote.Checked;
				if (this.bllClassNotes.Update(this.modeClassNotes))
				{
					MessageBox.ShowAndRedirect(this, "保存成功", "JC_ClassNotes_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
					return;
				}
			}
			else if (this._act == CodeTable.ActionType.Add.ToString())
			{
				this.modeClassNotes.ID = Guid.NewGuid();
				this.modeClassNotes.UserID = new Guid(base.UserId);
				this.modeClassNotes.NoteContent = this.txtContents.Text;
				this.modeClassNotes.NoteTitle = this.txtTitle.Text;
				this.modeClassNotes.NoteDate = new DateTime?(DateTime.Now);
				this.modeClassNotes.TermID = base.ModelTermInfos(this.hidSchoolId.Value).ID;
				this.modeClassNotes.GradeID = new Guid(this.ddlGrade.SelectedValue);
				this.modeClassNotes.ClassID = new Guid(this.ddlClass.SelectedValue);
				this.modeClassNotes.SchoolColumnID = new int?(Convert.ToInt32(this.hidSchoolId.Value));
				this.modeClassNotes.SchoolColumnPath = this.bllArea.GetModel(this.modeClassNotes.SchoolColumnID.Value).ColumnPath;
				this.modeClassNotes.IsSmsNote = this.cbIsSmsNote.Checked;
				this.modeClassNotes.SchoolYear = base.ModelTermInfos(this.hidSchoolId.Value).SchoolYear;
				if (this.bllClassNotes.Add(this.modeClassNotes))
				{
					if (this.cbIsSmsNote.Checked && new YunEdu.BLL.JC_StudentInfos().GetRecordCount("ClassID='" + this.modeClassNotes.ClassID + "'") > 0)
					{
						YunEdu.BLL.JC_StudentInfos jc_StudentInfos = new YunEdu.BLL.JC_StudentInfos();
						List<YunEdu.Model.JC_StudentInfos> modelList = jc_StudentInfos.GetModelList(string.Format("ClassID='{0}'", this.modeClassNotes.ClassID));
						try
						{
							DataTable dataTable = new DataTable();
							dataTable.Columns.Add("Name", typeof(string));
							dataTable.Columns.Add("UserId", typeof(string));
							dataTable.Columns.Add("Phone", typeof(string));
							dataTable.Columns.Add("Content", typeof(string));
							foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos2 in modelList)
							{
								DataTable dataTable2 = new YunEdu.BLL.JC_FamilyInfos().GetList("StudentId='" + jc_StudentInfos2.ID.ToString() + "' AND isnull(TelPhone,'')<>'' AND UserId is not null").Tables[0];
								foreach (object obj in dataTable2.Rows)
								{
									DataRow dataRow = (DataRow)obj;
									DataRow dataRow2 = dataTable.NewRow();
									dataRow2["Name"] = dataRow["Name"];
									dataRow2["UserId"] = dataRow["UserId"];
									dataRow2["Phone"] = dataRow["TelPhone"];
									dataRow2["Content"] = string.Concat(new object[]
									{
										"尊敬的",
										dataRow["Name"],
										"家长，您有条孩子的班级公告通知：“",
										this.modeClassNotes.NoteTitle,
										"”。内容：",
										this.modeClassNotes.NoteContent
									});
									dataTable.Rows.Add(dataRow2);
								}
							}
							string text = sms_send.PrepareSend(CodeTable.PaymentModule.ClassNotes, "班级公告通知", base.modelAreaUser, base.UserId, dataTable, false, false);
							base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
							{
								"<script>viewSmsSend('",
								base.Request.QueryString["MenuId"],
								"','",
								text,
								"');</script>"
							}));
						}
						catch (Exception)
						{
						}
						try
						{
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							StringBuilder stringBuilder = new StringBuilder();
							string tname = this.bllUserInfos.GetModelByUserId(this.modeClassNotes.UserID).TName;
							DataTable dataTable3 = new YunEdu.BLL.aspnet_Modules_m().GetModule(CodeTable.AdminRoleLevel.Parents.ToString(), base.modelAreaUser.ColumnID, "ModuleUrl like '/m/yun/m_ClassNotes_detail.html%'").Tables[0];
							if (dataTable3.Rows.Count > 0)
							{
								string url = string.Concat(new string[]
								{
									base.Request.Url.Authority,
									"/m/yun/m_ClassNotes_detail.html?t=",
									dataTable3.Rows[0]["ParentModuleId"].ToString(),
									"&MenuId=",
									DESEncrypt.Encrypt(dataTable3.Rows[0]["ModuleId"].ToString()),
									"&category=yun&ctlId=btnDetail&id=",
									this.modeClassNotes.ID.ToString()
								});
								int num = 0;
								foreach (YunEdu.Model.JC_StudentInfos jc_StudentInfos3 in modelList)
								{
									num++;
									DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + jc_StudentInfos3.ID + "'");
									for (int i = 0; i < list.Tables[0].Rows.Count; i++)
									{
										stringBuilder.Append(list.Tables[0].Rows[i]["UserName"] + "|");
									}
									if (num % 100 == 0 || num == modelList.Count)
									{
										QyNewsMessage qyNewsMessage = new QyNewsMessage();
										QyArticlesNews qyArticlesNews = new QyArticlesNews();
										if (stringBuilder.Length > 0)
										{
											qyArticlesNews.title = "班级公告通知";
											qyArticlesNews.description = tname + "发布新的班级公告：" + this.modeClassNotes.NoteTitle;
											qyArticlesNews.picurl = "http://" + base.Request.Url.Authority + "/m/images/schoolnote.jpg";
											qyArticlesNews.url = url;
											qyNewsMessage.news.articles.Add(qyArticlesNews);
											qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
											qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
											qySendMessageApi.SendMessage(qyNewsMessage);
											stringBuilder.Clear();
										}
									}
								}
							}
							return;
						}
						catch (Exception)
						{
							return;
						}
					}
					MessageBox.ShowAndRedirect(this, "添加成功!", "JC_ClassNotes_list.aspx?MenuId=" + base.Request.QueryString["MenuId"]);
				}
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x000C0AC0 File Offset: 0x000BECC0
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (this.ddlGrade.SelectedValue == "")
			{
				return;
			}
			DataTable dt = new YunEdu.BLL.JC_Subjects().GetTeachClass(int.Parse(this.hidSchoolId.Value), base.UserName, this.ddlGrade.SelectedValue).Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlClass, dt, "", "ClassName", "ID", "请选择班级", " ");
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x000C0B41 File Offset: 0x000BED41
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x04001076 RID: 4214
		private YunEdu.BLL.JC_GradeInfos bllGradeInfos = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04001077 RID: 4215
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04001078 RID: 4216
		private YunEdu.BLL.JC_ClassInfos bllClassInfos = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x04001079 RID: 4217
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400107A RID: 4218
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x0400107B RID: 4219
		private YunEdu.BLL.UserInfos bllUserInfos = new YunEdu.BLL.UserInfos();

		// Token: 0x0400107C RID: 4220
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x0400107D RID: 4221
		private YunEdu.BLL.JC_ClassNotes bllClassNotes = new YunEdu.BLL.JC_ClassNotes();

		// Token: 0x0400107E RID: 4222
		private YunEdu.Model.JC_ClassNotes modeClassNotes = new YunEdu.Model.JC_ClassNotes();

		// Token: 0x0400107F RID: 4223
		private Guid _id;

		// Token: 0x04001080 RID: 4224
		private Guid _UserId;

		// Token: 0x04001081 RID: 4225
		protected HtmlForm form1;

		// Token: 0x04001082 RID: 4226
		protected Panel pnlAdminTop;

		// Token: 0x04001083 RID: 4227
		protected Label lblSchool;

		// Token: 0x04001084 RID: 4228
		protected HiddenField hidSchoolId;

		// Token: 0x04001085 RID: 4229
		protected Label lblTerm;

		// Token: 0x04001086 RID: 4230
		protected DropDownList ddlGrade;

		// Token: 0x04001087 RID: 4231
		protected CustomValidator CustomValidator2;

		// Token: 0x04001088 RID: 4232
		protected DropDownList ddlClass;

		// Token: 0x04001089 RID: 4233
		protected CustomValidator CustomValidator1;

		// Token: 0x0400108A RID: 4234
		protected TextBox txtTitle;

		// Token: 0x0400108B RID: 4235
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x0400108C RID: 4236
		protected TextBox txtContents;

		// Token: 0x0400108D RID: 4237
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x0400108E RID: 4238
		protected HtmlTableRow trSend;

		// Token: 0x0400108F RID: 4239
		protected CheckBox cbIsSmsNote;

		// Token: 0x04001090 RID: 4240
		protected Button btnSubmit;
	}
}
