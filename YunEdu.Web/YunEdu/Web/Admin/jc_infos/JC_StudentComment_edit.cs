using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using XYArea.Class;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000180 RID: 384
	public class JC_StudentComment_edit : AdminCommonJC
	{
		// Token: 0x06000ADC RID: 2780 RVA: 0x000EA0D8 File Offset: 0x000E82D8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Class1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.Area_Class1.UserId = base.UserId;
				this.Area_Class1.UserName = base.UserName;
				this.Area_Class1.RoleLevel = base.RoleLevel;
				this.PalComment.Visible = false;
			}
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x000EA144 File Offset: 0x000E8344
		private void InitClassStudent()
		{
			DataSet list = this.bllStudent.GetList(string.Concat(new string[]
			{
				"ClassID='",
				this.Area_Class1.ClassId,
				"'AND NOT EXISTS(SELECT * FROM JC_StudentComment A WHERE A.TermId='",
				this.Area_Class1.TermId,
				"'AND A.ClassId=JC_StudentInfos.ClassId AND JC_StudentInfos.Id=A.StudentId)"
			}));
			if (list != null && list.Tables.Count > 0 && list.Tables[0].Rows.Count > 0)
			{
				this.PalComment.Visible = true;
				this.cblistStudent.DataSource = list;
				this.cblistStudent.DataBind();
				return;
			}
			this.PalComment.Visible = false;
			this.lblMsg.Text = "暂无可评价的学生!";
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x000EA208 File Offset: 0x000E8408
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				MessageBox.Show(this, "请选择班级!");
				return;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < this.cblistStudent.Items.Count; i++)
			{
				if (this.cblistStudent.Items[i].Selected && this.cblistStudent.Items[i].Value != string.Empty)
				{
					list.Add(this.cblistStudent.Items[i].Value);
				}
			}
			if (list.Count > 0)
			{
				int num = 0;
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string text in list)
				{
					DataSet list2 = this.bllStudentComment.GetList(string.Format("StudentId='{0}' and TermId='{1}'", text, this.Area_Class1.TermId));
					string g = string.Empty;
					if (list2 != null && list2.Tables.Count > 0 && list2.Tables[0].Rows.Count > 0)
					{
						g = list2.Tables[0].Rows[0]["ID"].ToString();
						this.modeStudentComment = this.bllStudentComment.GetModel(new Guid(g));
						this.modeStudentComment.Contents = this.txtComment.Value;
						this.modeStudentComment.TeacherId = new Guid(base.UserId);
						this.modeStudentComment.CommentTime = new DateTime?(DateTime.Now);
						this.modeStudentComment.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
						this.bllStudentComment.Update(this.modeStudentComment);
						num++;
					}
					else
					{
						this.modeStudentComment.SchoolColumnID = this.Area_Class1.CurrentColumnId;
						this.modeStudentComment.SchoolColumnPath = this.Area_Class1.CurrentColumnPath;
						this.modeStudentComment.TermId = new Guid(this.Area_Class1.TermId);
						this.modeStudentComment.GradeId = new Guid(this.Area_Class1.GradeId);
						this.modeStudentComment.ClassId = new Guid(this.Area_Class1.ClassId);
						this.modeStudentComment.StudentId = new Guid(text);
						this.modeStudentComment.TeacherId = new Guid(base.UserId);
						this.modeStudentComment.CommentTime = new DateTime?(DateTime.Now);
						this.modeStudentComment.Contents = this.txtComment.Value;
						this.modeStudentComment.SchoolYear = this.Area_Class1.SchoolYear;
						this.modeStudentComment.ID = Guid.NewGuid();
						if (this.bllStudentComment.Add(this.modeStudentComment))
						{
							num++;
							stringBuilder.Append("'");
							stringBuilder.Append(this.modeStudentComment.StudentId);
							stringBuilder.Append("',");
							new YunEdu.BLL.JC_Message().AddMessage(this.modeStudentComment.StudentId, CodeTable.MessageType.xueqi_pingyu, this.modeStudentComment.ID.ToString());
						}
					}
				}
				if (stringBuilder.Length > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					StringBuilder stringBuilder3 = new StringBuilder();
					string text2 = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
					List<YunEdu.Model.aspnet_Users> modelList = new YunEdu.BLL.aspnet_Users().GetModelList(string.Format("UserId in ({0})", text2));
					string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.modeStudentComment.TeacherId);
					string url = HttpContext.Current.Request.Url.Authority + "/m/yun/m_StudentComment_detail.html?id=" + this.modeStudentComment.ID;
					int num2 = 0;
					foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
					{
						num2++;
						stringBuilder2.Append(aspnet_Users.UserName);
						stringBuilder2.Append("|");
						DataSet list3 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
						for (int j = 0; j < list3.Tables[0].Rows.Count; j++)
						{
							stringBuilder3.Append(list3.Tables[0].Rows[j]["UserName"] + "|");
						}
						if (num2 % 100 == 0 || num2 == modelList.Count)
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = "学期评语";
							qyArticlesNews.description = cname + "发布了学期评语。";
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/comment.jpg";
							qyArticlesNews.url = url;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
							qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
							qySendMessageApi.SendMessage(qyNewsMessage);
							stringBuilder2.Clear();
							if (stringBuilder3.Length > 0)
							{
								qyArticlesNews.url = url;
								qyNewsMessage.news.articles.Add(qyArticlesNews);
								qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
								qyNewsMessage.touser = stringBuilder3.ToString().Substring(0, stringBuilder3.Length - 1);
								qySendMessageApi.SendMessage(qyNewsMessage);
								stringBuilder3.Clear();
							}
						}
					}
					if (this.rblSms.SelectedValue == "1")
					{
						DataSet list4 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in(" + text2 + ")");
						list4.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
						string text3 = sms_send.PrepareSend(CodeTable.PaymentModule.StudentInfos, "学期评语", base.modelAreaUser, base.UserId, list4.Tables[0], cname + "添加了一条学期评语：" + this.txtComment.Value, false);
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
						{
							"<script>viewSmsSend('",
							base.Request.QueryString["MenuId"],
							"','",
							text3,
							"');</script>"
						}));
					}
				}
				if (num == list.Count)
				{
					MessageBox.Show(this, "添加成功!");
					if (this.rblSms.SelectedValue != "1" || stringBuilder.Length == 0)
					{
						this.Page.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg11", "<script>CloseBox();</script>");
					}
				}
			}
			else
			{
				MessageBox.Show(this, "请选择学生!");
			}
			base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", "<script>$('#divLoading').hide();</script>");
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x000EA9DC File Offset: 0x000E8BDC
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.lblMsg.Text = "";
			if (!string.IsNullOrEmpty(this.Area_Class1.ClassId))
			{
				this.InitClassStudent();
				return;
			}
			this.PalComment.Visible = false;
		}

		// Token: 0x0400163B RID: 5691
		private YunEdu.BLL.JC_ClassInfos bllClass = new YunEdu.BLL.JC_ClassInfos();

		// Token: 0x0400163C RID: 5692
		private YunEdu.BLL.JC_GradeInfos bllGrade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x0400163D RID: 5693
		private YunEdu.Model.JC_GradeInfos modeGradeInfos = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x0400163E RID: 5694
		private YunEdu.BLL.JC_StudentInfos bllStudent = new YunEdu.BLL.JC_StudentInfos();

		// Token: 0x0400163F RID: 5695
		private YunEdu.BLL.JC_StudentComment bllStudentComment = new YunEdu.BLL.JC_StudentComment();

		// Token: 0x04001640 RID: 5696
		private YunEdu.Model.JC_StudentComment modeStudentComment = new YunEdu.Model.JC_StudentComment();

		// Token: 0x04001641 RID: 5697
		private YunEdu.BLL.JC_TermInfos bllTermInfos = new YunEdu.BLL.JC_TermInfos();

		// Token: 0x04001642 RID: 5698
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001643 RID: 5699
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001644 RID: 5700
		protected HtmlForm form1;

		// Token: 0x04001645 RID: 5701
		protected Panel PnlAdminTop;

		// Token: 0x04001646 RID: 5702
		protected Area_Class Area_Class1;

		// Token: 0x04001647 RID: 5703
		protected Label lblMsg;

		// Token: 0x04001648 RID: 5704
		protected Panel PalComment;

		// Token: 0x04001649 RID: 5705
		protected CheckBoxList cblistStudent;

		// Token: 0x0400164A RID: 5706
		protected HtmlTextArea txtComment;

		// Token: 0x0400164B RID: 5707
		protected RadioButtonList rblSms;

		// Token: 0x0400164C RID: 5708
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400164D RID: 5709
		protected Button btnSubmit;
	}
}
