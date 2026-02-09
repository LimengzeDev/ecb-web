using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Trip.BLL;
using Trip.Common;
using Trip.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Call;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace Trip.Web.TeacherTrip
{
	// Token: 0x0200000E RID: 14
	public class Trip_Manage_Edit : AdminCommonJC
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00008C1C File Offset: 0x00006E1C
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

		// Token: 0x06000044 RID: 68 RVA: 0x00008C7C File Offset: 0x00006E7C
		public void Show()
		{
			if (this.Id != Guid.Empty)
			{
				this.model_Trip = this.bll_Trip.GetModel(this.Id);
				if (this.model_Trip != null)
				{
					if (!string.IsNullOrEmpty(this.model_Trip.Proposer.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.Proposer);
						if (this.model_UserInfo != null)
						{
							this.lblUserName.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.SubjectNum.ToString()))
					{
						this.lblNum.Text = this.model_Trip.SubjectNum.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripBegin.ToString()))
					{
						this.lblBeginTime.Text = string.Format("{0:yyyy-MM-dd }", this.model_Trip.TripBegin);
					}
					if (!string.IsNullOrEmpty(this.model_Trip.TripEnd.ToString()))
					{
						this.lblEndTime.Text = string.Format("{0:yyyy-MM-dd }", this.model_Trip.TripEnd);
					}
					if (!string.IsNullOrEmpty(this.model_Trip.Reason))
					{
						this.lblReason.Text = this.model_Trip.Reason.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_Trip.Address))
					{
						this.lblAddress.Text = this.model_Trip.Address.ToString();
					}
					if (!string.IsNullOrEmpty(this.model_Trip.SubstituteTeacher.ToString()))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserId(this.model_Trip.SubstituteTeacher);
						if (this.model_UserInfo != null)
						{
							this.txtSubstituteTeacher.Text = this.model_UserInfo.TName;
						}
					}
					if (!string.IsNullOrEmpty(this.model_Trip.Photo))
					{
						this.hidImgList.Value = this.model_Trip.Photo;
					}
					this.txtCheckStatus.Text = CommonEnum.GetStatusCode(this.model_Trip.StatusCode.ToString());
					int num = Convert.ToDateTime(this.model_Trip.TripEnd).Subtract(Convert.ToDateTime(this.model_Trip.TripBegin)).Days + 1;
					this.lbldays.Text = num.ToString();
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00008F80 File Offset: 0x00007180
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_Trip = this.bll_Trip.GetModel(this.Id);
				if (this.model_Trip != null)
				{
					this.model_TripCheck = new Trip.Model.Trip_check_record();
					this.model_TripCheck.ColumnId = new int?(base.modelAreaUser.ColumnID);
					this.model_TripCheck.ColumnPath = base.modelAreaUser.ColumnPath;
					this.model_TripCheck.TripId = this.model_Trip.Id;
					this.model_TripCheck.LastEditor = new Guid(base.UserId);
					this.model_TripCheck.LastEditTime = new DateTime?(DateTime.Now);
					this.model_TripCheck.FlowCode = this.model_Trip.CheckFlowCode;
					if (this.rbtnOK.Checked)
					{
						if (!this.bll_FlowList.Exists(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode))
						{
							this.model_Trip.StatusCode = Convert.ToString(3);
						}
						else
						{
							this.model_Trip.CheckFlowCode = Convert.ToString(Convert.ToInt32(this.model_Trip.CheckFlowCode) + 1);
						}
						this.model_TripCheck.CheckResult = true;
						if (string.IsNullOrEmpty(this.txtDesc.Text.Trim()))
						{
							this.model_TripCheck.Reason = "通过";
						}
						else
						{
							this.model_TripCheck.Reason = this.txtDesc.Text.Trim();
						}
					}
					else if (this.rbtnNot.Checked)
					{
						this.model_Trip.StatusCode = Convert.ToString(4);
						this.model_TripCheck.CheckResult = false;
						this.model_TripCheck.Reason = this.txtDesc.Text.Trim();
					}
					if (!string.IsNullOrEmpty(this.hidTeacherNo.Value))
					{
						this.model_UserInfo = this.bll_UserInfo.GetModelByUserNo(this.hidTeacherNo.Value);
						if (this.model_UserInfo != null)
						{
							this.model_Trip.SubstituteTeacher = this.model_UserInfo.UserID;
						}
					}
					if (this.bll_TripCheck.Add(this.model_TripCheck) && this.bll_Trip.Update(this.model_Trip))
					{
						string cname = new YunEdu.BLL.aspnet_Users().GetCName(this.model_Trip.Proposer);
						List<string> list = new List<string>();
						DataSet list2 = this.bll_flow_checker.GetList(this.model_Trip.FlowGroupId, this.model_Trip.CheckFlowCode);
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
							qyArticlesNews.title = cname + "申请出差";
							qyArticlesNews.description = string.Concat(new string[]
							{
								cname,
								"申请出差，出差时间为：",
								this.model_Trip.TripBegin.Value.ToString("yyyy-MM-dd "),
								"至",
								this.model_Trip.TripEnd.Value.ToString("yyyy-MM-dd ")
							});
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/Trip.png";
							qyArticlesNews.url = string.Concat(new object[]
							{
								"http://",
								HttpContext.Current.Request.Url.Authority,
								"/m/teachertrip/m_Trip_check_edit.html?id=",
								this.model_Trip.Id
							});
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
							qyNewsMessage.touser = string.Join("|", list);
							QySendMessageResult qySendMessageResult = qySendMessageApi.SendMessage(qyNewsMessage);
						}
						string userName = new YunEdu.BLL.aspnet_Users().GetUserName(this.model_Trip.Proposer);
						QySendMessageApi qySendMessageApi2 = new QySendMessageApi();
						QyNewsMessage qyNewsMessage2 = new QyNewsMessage();
						QyArticlesNews qyArticlesNews2 = new QyArticlesNews();
						qyArticlesNews2.title = cname + "申请出差";
						qyArticlesNews2.description = string.Concat(new string[]
						{
							cname,
							"申请出差，出差时间为：",
							this.model_Trip.TripBegin.Value.ToString("yyyy-MM-dd "),
							"至",
							this.model_Trip.TripEnd.Value.ToString("yyyy-MM-dd ")
						});
						qyArticlesNews2.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/Trip.png";
						qyArticlesNews2.url = string.Concat(new object[]
						{
							"http://",
							HttpContext.Current.Request.Url.Authority,
							"/m/teacherTrip/Present_Flow.html?id=",
							this.model_Trip.Id
						});
						qyNewsMessage2.news.articles.Add(qyArticlesNews2);
						qyNewsMessage2.agentid = CommonApi.GetAgentId(AgentList.孩子的教师, "");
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

		// Token: 0x0400008F RID: 143
		public Guid Id = Guid.Empty;

		// Token: 0x04000090 RID: 144
		private Trip.BLL.Trip_list bll_Trip = new Trip.BLL.Trip_list();

		// Token: 0x04000091 RID: 145
		private Trip.Model.Trip_list model_Trip = new Trip.Model.Trip_list();

		// Token: 0x04000092 RID: 146
		private Trip.BLL.Trip_check_record bll_TripCheck = new Trip.BLL.Trip_check_record();

		// Token: 0x04000093 RID: 147
		private Trip.Model.Trip_check_record model_TripCheck = new Trip.Model.Trip_check_record();

		// Token: 0x04000094 RID: 148
		private YunEdu.BLL.UserInfos bll_UserInfo = new YunEdu.BLL.UserInfos();

		// Token: 0x04000095 RID: 149
		private YunEdu.Model.UserInfos model_UserInfo = new YunEdu.Model.UserInfos();

		// Token: 0x04000096 RID: 150
		private Trip.BLL.Trip_Flow_list bll_FlowList = new Trip.BLL.Trip_Flow_list();

		// Token: 0x04000097 RID: 151
		private Trip.BLL.Trip_check_user bll_flow_checker = new Trip.BLL.Trip_check_user();

		// Token: 0x04000098 RID: 152
		protected HtmlForm form1;

		// Token: 0x04000099 RID: 153
		protected Label lblUserName;

		// Token: 0x0400009A RID: 154
		protected Label lblNum;

		// Token: 0x0400009B RID: 155
		protected Label lblBeginTime;

		// Token: 0x0400009C RID: 156
		protected Label lblEndTime;

		// Token: 0x0400009D RID: 157
		protected Label lbldays;

		// Token: 0x0400009E RID: 158
		protected Label lblReason;

		// Token: 0x0400009F RID: 159
		protected Label lblAddress;

		// Token: 0x040000A0 RID: 160
		protected TextBox txtSubstituteTeacher;

		// Token: 0x040000A1 RID: 161
		protected HtmlAnchor selectTeacher;

		// Token: 0x040000A2 RID: 162
		protected HiddenField hidTeacherNo;

		// Token: 0x040000A3 RID: 163
		protected HiddenField hidImgList;

		// Token: 0x040000A4 RID: 164
		protected TextBox txtCheckStatus;

		// Token: 0x040000A5 RID: 165
		protected RadioButton rbtnOK;

		// Token: 0x040000A6 RID: 166
		protected RadioButton rbtnNot;

		// Token: 0x040000A7 RID: 167
		protected TextBox txtDesc;

		// Token: 0x040000A8 RID: 168
		protected Button btnSubmit;

		// Token: 0x040000A9 RID: 169
		protected Button btncancel;
	}
}
