using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Leave.BLL;
using Leave.Common;
using Leave.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Leave.Web.TeacherLeave
{
	// Token: 0x0200000D RID: 13
	public class Leave_Manage_Edit : AdminCommonJC
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00008998 File Offset: 0x00006B98
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.Show();
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000089F8 File Offset: 0x00006BF8
		public void Show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_Leave = this.bll_Leave.GetModel(this.Id);
				if (this.model_Leave != null)
				{
					if (!string.IsNullOrEmpty(this.model_Leave.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.Proposer);
						if (this.model_UserInfo != null)
						{
							this.lblUserName.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Leave.SubjectNum.ToString()))
					{
						this.lblNum.Text = this.model_Leave.SubjectNum.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveBegin.ToString()))
					{
						this.lblBeginTime.Text = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Leave.LeaveEnd.ToString()))
					{
						this.lblEndTime.Text = string.Format("{0:yyyy-MM-dd }", this.model_Leave.LeaveEnd);
					}
					if (!string.IsNullOrEmpty(this.model_Leave.Reason.ToString()))
					{
						this.lblReason.Text = this.model_Leave.Reason.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_Leave.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Leave.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							this.txtSubstituteTeacher.Text = this.model_UserInfo.TName;
						}
					}
					this.txtCheckStatus.Text = CommonEnum.GetStatusCode(this.model_Leave.StatusCode.ToString());
					if (this.model_Leave.StatusCode == Convert.ToString(5))
					{
						this.selectTeacher.Visible = false;
						this.rbtnNot.Visible = false;
					}
					int num = Convert.ToDateTime(this.lblEndTime.Text).Subtract(Convert.ToDateTime(this.lblBeginTime.Text)).Days + 1;
					this.lbldays.Text = num.ToString();
				}
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00008CD0 File Offset: 0x00006ED0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_Leave = this.bll_Leave.GetModel(this.Id);
				if (this.model_Leave != null)
				{
					this.model_LeaveCheck = new Leave.Model.Leave_check_record();
					this.model_LeaveCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_LeaveCheck.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_LeaveCheck.LeaveId = this.model_Leave.Id;
					this.model_LeaveCheck.LastEditor = new Guid(base.UserId);
					this.model_LeaveCheck.LastEditTime = new DateTime?(DateTime.Now);
					this.model_LeaveCheck.FlowCode = this.model_Leave.CheckFlowCode;
					if (this.rbtnOK.Checked)
					{
						if (!this.bll_FlowList.Exists(this.model_Leave.FlowGroupId, this.model_Leave.CheckFlowCode))
						{
							if (this.model_Leave.StatusCode == Convert.ToString(5))
							{
								this.model_Leave.StatusCode = Convert.ToString(6);
							}
							else
							{
								this.model_Leave.StatusCode = Convert.ToString(3);
							}
						}
						else
						{
							this.model_Leave.CheckFlowCode = Convert.ToString(Convert.ToInt32(this.model_Leave.CheckFlowCode) + 1);
						}
						this.model_LeaveCheck.CheckResult = true;
					}
					else if (this.rbtnNot.Checked)
					{
						this.model_Leave.StatusCode = Convert.ToString(4);
						this.model_LeaveCheck.CheckResult = false;
					}
					if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserNo(this.hidTeacherNo.Value);
						if (this.model_UserInfo != null)
						{
							this.model_Leave.SubstituteTeacher = this.model_UserInfo.UserID;
						}
					}
					if (!string.IsNullOrEmpty(this.txtDesc.Text.Trim()))
					{
						this.model_LeaveCheck.Reason = this.txtDesc.Text.Trim();
					}
					if (this.bll_LeaveCheck.Add(this.model_LeaveCheck) && this.bll_Leave.Update(this.model_Leave))
					{
						string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.model_Leave.Proposer);
						List<string> list = new List<string>();
						DataSet list2 = this.bll_flow_checker.GetList(this.model_Leave.FlowGroupId, this.model_Leave.CheckFlowCode);
						if (list2 != null && list2.Tables[0].Rows.Count > 0)
						{
							foreach (object obj in list2.Tables[0].Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list.Add(dataRow["UserName"].ToString());
							}
							QySendMessageApi qySendMessageApi = new QySendMessageApi();
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = cname + "申请请假";
							qyArticlesNews.description = string.Concat(new string[]
							{
								cname,
								"申请请假，请假时间为：",
								this.model_Leave.LeaveBegin.Value.ToString("yyyy-MM-dd "),
								"至",
								this.model_Leave.LeaveEnd.Value.ToString("yyyy-MM-dd ")
							});
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								HttpContext.Current.Request.Url.Authority,
								"/m/teacherleave/m_leave_check_edit.html?id=",
								this.model_Leave.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
							qyNewsMessage.touser = string.Join(",", list);
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
						}
						string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_Leave.Proposer);
						QySendMessageApi qySendMessageApi2 = new QySendMessageApi();
						QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
						QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
						qyArticlesNews2.title = cname + "申请请假";
						qyArticlesNews2.description = string.Concat(new string[]
						{
							cname,
							"申请请假，请假时间为：",
							this.model_Leave.LeaveBegin.Value.ToString("yyyy-MM-dd "),
							"至",
							this.model_Leave.LeaveEnd.Value.ToString("yyyy-MM-dd ")
						});
						qyArticlesNews2.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/leave.png";
						qyArticlesNews2.url = string.Concat(new object[]
						{
							"http://",
							HttpContext.Current.Request.Url.Authority,
							"/m/teacherleave/Present_Flow.html?id=",
							this.model_Leave.Id
						});
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
						qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.我的请假, "");
						qyNewsMessage2.touser = userName;
						QySendMessageResult qySendMessageResult2 = qySendMessageApi2.SendMessage(qyNewsMessage2);
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('审核成功!'); ColseWindow();</script>");
					}
					else
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>alert('审核失败!');</script>");
					}
				}
			}
		}

		// Token: 0x0400007B RID: 123
		public Guid Id = Guid.Empty;

		// Token: 0x0400007C RID: 124
		private Leave.BLL.Leave_list bll_Leave = new Leave.BLL.Leave_list();

		// Token: 0x0400007D RID: 125
		private Leave.Model.Leave_list model_Leave = new Leave.Model.Leave_list();

		// Token: 0x0400007E RID: 126
		private Leave.BLL.Leave_check_record bll_LeaveCheck = new Leave.BLL.Leave_check_record();

		// Token: 0x0400007F RID: 127
		private Leave.Model.Leave_check_record model_LeaveCheck = new Leave.Model.Leave_check_record();

		// Token: 0x04000080 RID: 128
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000081 RID: 129
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000082 RID: 130
		private Leave.BLL.Leave_Flow_list bll_FlowList = new Leave.BLL.Leave_Flow_list();

		// Token: 0x04000083 RID: 131
		private Leave.BLL.Leave_check_user bll_flow_checker = new Leave.BLL.Leave_check_user();

		// Token: 0x04000084 RID: 132
		protected HtmlForm form1;

		// Token: 0x04000085 RID: 133
		protected Label lblUserName;

		// Token: 0x04000086 RID: 134
		protected Label lblNum;

		// Token: 0x04000087 RID: 135
		protected Label lblBeginTime;

		// Token: 0x04000088 RID: 136
		protected Label lblEndTime;

		// Token: 0x04000089 RID: 137
		protected Label lbldays;

		// Token: 0x0400008A RID: 138
		protected Label lblReason;

		// Token: 0x0400008B RID: 139
		protected TextBox txtSubstituteTeacher;

		// Token: 0x0400008C RID: 140
		protected HtmlAnchor selectTeacher;

		// Token: 0x0400008D RID: 141
		protected HiddenField hidTeacherNo;

		// Token: 0x0400008E RID: 142
		protected TextBox txtCheckStatus;

		// Token: 0x0400008F RID: 143
		protected RadioButton rbtnOK;

		// Token: 0x04000090 RID: 144
		protected RadioButton rbtnNot;

		// Token: 0x04000091 RID: 145
		protected TextBox txtDesc;

		// Token: 0x04000092 RID: 146
		protected Button btnSubmit;

		// Token: 0x04000093 RID: 147
		protected Button btncancel;
	}
}
