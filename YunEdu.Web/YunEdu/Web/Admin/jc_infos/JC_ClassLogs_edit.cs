using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Web.Admin.sms;
using YunEdu.Web.Admin.UserControls;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200013B RID: 315
	public class JC_ClassLogs_edit : AdminCommonJC
	{
		// Token: 0x060008B0 RID: 2224 RVA: 0x000BEA80 File Offset: 0x000BCC80
		protected void Page_Load(object sender, EventArgs e)
		{
			this._t = base.Request.QueryString["t"];
			this._ctlId = base.Request.QueryString["preCtlId"];
			if (base.Request.QueryString["ID"] != null)
			{
				this.id = base.Request.QueryString["ID"].ToString();
			}
			if (!base.IsPostBack)
			{
				this.DropBind();
				if (!string.IsNullOrWhiteSpace(this.id))
				{
					this.Show();
					return;
				}
				this.UC_GetAreaList.DefaultTerm = true;
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000BEB28 File Offset: 0x000BCD28
		private void DropBind()
		{
			GetRecordByPageOrder.BindDropDownList(this.ddlType, new YunEdu.BLL.Site_Dictionary().GetList("DictTypeId=68").Tables[0], string.Empty, "DictText", "DictValue", "请选择类别", "");
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x000BEB68 File Offset: 0x000BCD68
		private void Show()
		{
			YunEdu.Model.JC_ClassLogs model = new YunEdu.BLL.JC_ClassLogs().GetModel(new Guid(this.id));
			if (model != null)
			{
				this.UC_GetAreaList.TermValue = model.TermId.ToString();
				this.UC_GetAreaList.ClassValue = model.ClassId.ToString();
				this.ddlType.SelectedValue = model.TypeCode;
				this.txtDate.Text = model.LogTime.ToString();
				this.txtContent.Text = model.Contents;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000BEC10 File Offset: 0x000BCE10
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_ClassLogs jc_ClassLogs = new YunEdu.Model.JC_ClassLogs();
			jc_ClassLogs.SchoolColumnID = new int?(int.Parse(this.UC_GetAreaList.SchoolValue));
			jc_ClassLogs.SchoolColumnPath = new YunEdu.BLL.BM_Areas().GetModel(jc_ClassLogs.SchoolColumnID.Value).ColumnPath;
			jc_ClassLogs.TermId = new Guid(this.UC_GetAreaList.TermValue);
			jc_ClassLogs.GradeId = new Guid(this.UC_GetAreaList.GradeValue);
			jc_ClassLogs.ClassId = new Guid(this.UC_GetAreaList.ClassValue);
			jc_ClassLogs.TeacherId = new Guid(base.UserId);
			jc_ClassLogs.TypeCode = this.ddlType.SelectedValue;
			jc_ClassLogs.LogTime = new DateTime?(DateTime.Parse(this.txtDate.Text));
			jc_ClassLogs.Contents = this.txtContent.Text;
			jc_ClassLogs.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
			if (!string.IsNullOrEmpty(this.id))
			{
				jc_ClassLogs.ID = new Guid(this.id);
				new YunEdu.BLL.JC_ClassLogs().Update(jc_ClassLogs);
				return;
			}
			QySendMessageApi qySendMessageApi = new QySendMessageApi();
			StringBuilder stringBuilder = new StringBuilder();
			new YunEdu.BLL.UserInfos();
			for (int i = 0; i < this.cblistStudent.Items.Count; i++)
			{
				if (this.cblistStudent.Items[i].Selected && !string.IsNullOrEmpty(this.cblistStudent.Items[i].Value))
				{
					jc_ClassLogs.StudentId = new Guid(this.cblistStudent.Items[i].Value);
					jc_ClassLogs.ID = Guid.NewGuid();
					if (new YunEdu.BLL.JC_ClassLogs().Add(jc_ClassLogs))
					{
						stringBuilder.Append("'");
						stringBuilder.Append(jc_ClassLogs.StudentId);
						stringBuilder.Append("',");
						new YunEdu.BLL.JC_Message().AddMessage(jc_ClassLogs.StudentId, CodeTable.MessageType.banwu_rizhi, jc_ClassLogs.ID.ToString());
					}
				}
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = new StringBuilder();
			string text = stringBuilder.ToString().Substring(0, stringBuilder.ToString().Length - 1);
			string cname = new YunEdu.BLL.aspnet_Users().GetCName(new Guid(base.UserId));
			string url = HttpContext.Current.Request.Url.Host + "/m/yun/m_classlog_list_detail.html?id=" + jc_ClassLogs.ID;
			int num = 0;
			List<YunEdu.Model.aspnet_Users> modelList = new YunEdu.BLL.aspnet_Users().GetModelList(string.Format("UserId in ({0})", text));
			foreach (YunEdu.Model.aspnet_Users aspnet_Users in modelList)
			{
				num++;
				stringBuilder2.Append(aspnet_Users.UserName);
				stringBuilder2.Append("|");
				DataSet list = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId='" + aspnet_Users.UserId + "'");
				for (int j = 0; j < list.Tables[0].Rows.Count; j++)
				{
					stringBuilder3.Append(list.Tables[0].Rows[j]["UserName"] + "|");
				}
				if (num % 100 == 0 || num == modelList.Count)
				{
					QyNewsMessage qyNewsMessage = new QyNewsMessage();
					QyArticlesNews qyArticlesNews = new QyArticlesNews();
					qyArticlesNews.title = "班级日志";
					qyArticlesNews.description = cname + "发布了班级日志。";
					qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/classlog.jpg";
					qyArticlesNews.url = url;
					qyNewsMessage.news.articles.Add(qyArticlesNews);
					qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的档案, "");
					qyNewsMessage.touser = stringBuilder2.ToString().Substring(0, stringBuilder2.Length - 1);
					qyNewsMessage.toparty = null;
					qyNewsMessage.totag = null;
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
			if (this.rblSms.SelectedValue == "1" && sms_send.IsSmsEnable(base.modelAreaUser))
			{
				DataSet list2 = new YunEdu.BLL.JC_FamilyInfos().GetList(" UserId IS NOT NULL AND UserName !='' AND StudentId in (" + text + ")");
				list2.Tables[0].Columns["TelPhone"].ColumnName = "Phone";
				string text2 = sms_send.PrepareSend(CodeTable.PaymentModule.StudentInfos, "班务日志", base.modelAreaUser, base.UserId, list2.Tables[0], "尊敬的用户，您的孩子有条班务日志：" + ((this.txtContent.Text.Length > 47) ? (this.txtContent.Text.Substring(0, 44) + "...") : this.txtContent.Text), false);
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "loading", string.Concat(new string[]
				{
					"<script>$('#divLoading').hide();viewSmsSend('",
					base.Request.QueryString["MenuId"],
					"','",
					text2,
					"');</script>"
				}));
				return;
			}
			if (!string.IsNullOrEmpty(this._t) && !string.IsNullOrEmpty(this._ctlId))
			{
				MessageBox.ShowAndRedirect(this, "添加成功", string.Concat(new string[]
				{
					"JC_ClassLogs_list.ASPX?t=",
					base.Request.QueryString["t"],
					"&ctlId=",
					this._ctlId,
					"&MenuId=",
					base.Request.QueryString["MenuId"]
				}));
				return;
			}
			MessageBox.ShowAndRedirect(this, "添加成功", "JC_ClassLogs_list.ASPX?MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x000BF2E8 File Offset: 0x000BD4E8
		protected void UC_GetAreaList_ClassSelectIndexChanged(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(this.UC_GetAreaList.ClassValue))
			{
				this.cblistStudent.Items.Clear();
				return;
			}
			DataSet list = new YunEdu.BLL.JC_StudentInfos().GetList(string.Format("ClassID='{0}'", this.UC_GetAreaList.ClassValue));
			if (list.Tables[0].Rows.Count > 0)
			{
				this.cblistStudent.DataSource = list;
				this.cblistStudent.DataBind();
				return;
			}
			this.cblistStudent.Items.Clear();
			this.CustomValidator2.Text = "你选择的“班级”，没有学生！";
			this.CustomValidator2.IsValid = false;
		}

		// Token: 0x04001052 RID: 4178
		private string id = string.Empty;

		// Token: 0x04001053 RID: 4179
		protected string _t = string.Empty;

		// Token: 0x04001054 RID: 4180
		protected string _ctlId = string.Empty;

		// Token: 0x04001055 RID: 4181
		protected HtmlForm form1;

		// Token: 0x04001056 RID: 4182
		protected UC_GetAreaList UC_GetAreaList;

		// Token: 0x04001057 RID: 4183
		protected CustomValidator CustomValidator1;

		// Token: 0x04001058 RID: 4184
		protected DropDownList ddlType;

		// Token: 0x04001059 RID: 4185
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x0400105A RID: 4186
		protected CheckBox cbAll;

		// Token: 0x0400105B RID: 4187
		protected CheckBoxList cblistStudent;

		// Token: 0x0400105C RID: 4188
		protected CustomValidator CustomValidator2;

		// Token: 0x0400105D RID: 4189
		protected TextBox txtDate;

		// Token: 0x0400105E RID: 4190
		protected RequiredFieldValidator RequiredFieldValidator8;

		// Token: 0x0400105F RID: 4191
		protected TextBox txtContent;

		// Token: 0x04001060 RID: 4192
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04001061 RID: 4193
		protected RadioButtonList rblSms;

		// Token: 0x04001062 RID: 4194
		protected RequiredFieldValidator RequiredFieldValidator2;

		// Token: 0x04001063 RID: 4195
		protected Button btnSubmit;
	}
}
