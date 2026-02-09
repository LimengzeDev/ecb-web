using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using NXWRZ.BLL;
using NXWRZ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;
using YunEdu.Weixin;
using YunEdu.Weixin.Apis;
using YunEdu.Weixin.Entities.Json;
using YunEdu.Weixin.Entities.SendMessage;

namespace NXWRZ.Web.nxwrz
{
	// Token: 0x0200001C RID: 28
	public class nxwrz_reports : AdminCommonJC
	{
		// Token: 0x060000AB RID: 171 RVA: 0x000109BA File Offset: 0x0000EBBA
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindGrade();
				this.BindDuty();
				this.BindBrackets();
				this.Bind();
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000109DC File Offset: 0x0000EBDC
		public void Bind()
		{
			string where = this.GetWhere();
			string text = "nxwrz_reports  ";
			string showField = " *";
			string orderField = " AddTime DESC ";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			this.gvInfo.DataSource = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataBind();
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00010A4C File Offset: 0x0000EC4C
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder("1=1 and ColumnId='" + base.modelAreaUser.ColumnID + "'");
			if (this.ddlGrade.SelectedValue != "")
			{
				stringBuilder.AppendFormat(" and  GradeId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlGrade.SelectedValue));
			}
			if (this.ddlDutyMonth.Value.Trim() != "")
			{
				stringBuilder.AppendFormat(" and  DutyMonthId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlDutyMonth.Value.Trim()));
			}
			if (this.ddlBrackets.SelectedValue.Trim() != "")
			{
				stringBuilder.AppendFormat(" and  BracketId='{0}' ", DataSecurity.FilteSQLStrAll(this.ddlBrackets.SelectedValue.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00010B34 File Offset: 0x0000ED34
		public void BindGrade()
		{
			YunEdu.Model.JC_TermInfos jc_TermInfos = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString());
			if (jc_TermInfos != null)
			{
				string schoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
				if (!string.IsNullOrEmpty(schoolYear))
				{
					DataTable dt = new YunEdu.BLL.JC_GradeInfos().GetList(0, string.Concat(new object[]
					{
						" SchoolColumnId='",
						base.modelAreaUser.ColumnID,
						"' AND SchoolYear='",
						schoolYear,
						"'"
					}), "OrderId").Tables[0];
					GetRecordByPageOrder.BindDropDownList(this.ddlGrade, dt, "", "GradeName", "ID", "请选择", "");
				}
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00010C10 File Offset: 0x0000EE10
		public void BindDuty()
		{
			DataTable dataTable = this.bll_months.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY StartTime").Tables[0];
			if (dataTable.Rows.Count > 0 && dataTable != null)
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					string text = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["StartTime"].ToString()));
					text = text.Substring(2, 8);
					string text2 = string.Format("{0:yyyy-MM-dd}", Convert.ToDateTime(dataRow["EndTime"].ToString()));
					text2 = text2.Substring(2, 8);
					this.ddlDutyMonth.Items.Add(new ListItem(text + "至" + text2, string.Concat(dataRow["Id"])));
				}
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00010D4C File Offset: 0x0000EF4C
		public void BindBrackets()
		{
			DataTable dt = this.bll_bracket.GetList(" ColumnId='" + base.modelAreaUser.ColumnID + "' ORDER BY CreateTime").Tables[0];
			GetRecordByPageOrder.BindDropDownList(this.ddlBrackets, dt, "", "Name", "Id", "请选择", "");
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00010DBC File Offset: 0x0000EFBC
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_reports = this.bll_reports.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_reports != null)
				{
					Label label = (Label)e.Row.FindControl("lblGrade");
					this.model_grade = this.bll_grade.GetModel(this.model_reports.GradeId);
					if (this.model_grade != null)
					{
						label.Text = this.model_grade.GradeName.ToString();
					}
					this.model_months = this.bll_months.GetModel(this.model_reports.DutyMonthId);
					if (this.model_months != null)
					{
						string str = string.Format("{0:yyyy-MM-dd}", this.model_months.StartTime);
						string str2 = string.Format("{0:yyyy-MM-dd}", this.model_months.EndTime);
						Label label2 = (Label)e.Row.FindControl("lblDutyMonth");
						label2.Text = str + "至" + str2;
					}
					this.model_bracket = this.bll_bracket.GetModel(this.model_reports.BracketId);
					if (this.model_bracket != null)
					{
						Label label3 = (Label)e.Row.FindControl("lblBracket");
						label3.Text = this.model_bracket.Name.ToString();
					}
					this.model_membership = this.bll_membership.GetModel(this.model_reports.UserId);
					if (this.model_membership != null)
					{
						Label label4 = (Label)e.Row.FindControl("lblUser");
						label4.Text = this.model_membership.CName.ToString();
					}
					Label label5 = (Label)e.Row.FindControl("lblAddTime");
					label5.Text = string.Format("{0:yyyy-MM-dd}", this.model_reports.AddTime);
				}
				LinkButton linkButton = (LinkButton)e.Row.FindControl("btnPush");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				linkButton.Attributes.Add("onclick", "return confirm('确定推送校务日志、宿舍日志月考核报表、班主任考核报表?');");
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00011014 File Offset: 0x0000F214
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0001101C File Offset: 0x0000F21C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					Guid guid = new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString());
					this.bll_reports.Delete(guid);
					this.bll_File.Delete("FileId='" + guid + "'");
				}
			}
			this.Bind();
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000110F4 File Offset: 0x0000F2F4
		protected override void OnLoadComplete(EventArgs e)
		{
			base.OnLoadComplete(e);
			base.InitControlAuthority(this);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00011104 File Offset: 0x0000F304
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "btnPush")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				string g = this.gvInfo.DataKeys[index][0].ToString();
				this.model_reports = this.bll_reports.GetModel(new Guid(g));
				if (this.model_reports == null)
				{
					return;
				}
				YunEdu.BLL.JC_GradeInfos jc_GradeInfos = new YunEdu.BLL.JC_GradeInfos();
				new NXWRZ.BLL.nxwrz_dutys();
				NXWRZ.BLL.nxwrz_push_users nxwrz_push_users = new NXWRZ.BLL.nxwrz_push_users();
				QySendMessageApi qySendMessageApi = new QySendMessageApi();
				YunEdu.Model.JC_GradeInfos model = jc_GradeInfos.GetModel(this.model_reports.GradeId);
				NXWRZ.Model.nxwrz_months model2 = this.bll_months.GetModel(this.model_reports.DutyMonthId);
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					string url = string.Concat(new object[]
					{
						HttpContext.Current.Request.Url.Authority,
						"/m/nxwrz/m_nxwrz_stat_month.html?GradeID=",
						model.ID,
						"&DutyMonth=",
						model2.Id.ToString(),
						"&Bracket=",
						this.model_reports.BracketId,
						"&FileId=",
						this.model_reports.Id
					});
					int num = 0;
					DataSet pushUsers = nxwrz_push_users.GetPushUsers(base.modelAreaUser.ColumnID, 0.ToString(), 3.ToString());
					int num2 = pushUsers.Tables[0].Rows.Count;
					foreach (object obj in pushUsers.Tables[0].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string roleLevel = new YunEdu.BLL.aspnet_Roles().GetRoleLevel(AdminCommonJC.ApplicationId, new Guid(dataRow["UserId"].ToString()));
						string text = dataRow["UserName"].ToString();
						DataSet gradeByTeacher = this.bll_subject.GetGradeByTeacher(base.modelAreaUser.ColumnID, text);
						if ((gradeByTeacher != null && gradeByTeacher.Tables[0].Rows.Count > 0 && gradeByTeacher.Tables[0].Select("ID='" + model.ID + "'").Count<DataRow>() > 0) || roleLevel.Contains(4.ToString()))
						{
							num++;
							stringBuilder.Append(text);
							stringBuilder.Append("|");
						}
						else
						{
							num2--;
						}
						if (num != 0 && (num % 100 == 0 || num == num2))
						{
							QyNewsMessage qyNewsMessage = new QyNewsMessage();
							QyArticlesNews qyArticlesNews = new QyArticlesNews();
							qyArticlesNews.title = model.GradeName + "校务日志月统计报表";
							qyArticlesNews.description = string.Concat(new object[]
							{
								"第",
								Convert.ToDateTime(model2.StartTime).AddDays(7.0).Month,
								"月份[",
								model2.StartTime.Value.ToString("yyyy-MM-dd"),
								"至",
								model2.EndTime.Value.ToString("yyyy-MM-dd"),
								"] 点击查看详情"
							});
							qyArticlesNews.picurl = "http://" + HttpContext.Current.Request.Url.Authority + "/m/images/classlog.jpg";
							qyArticlesNews.url = url;
							qyNewsMessage.news.articles.Add(qyArticlesNews);
							qyNewsMessage.agentid = CommonApi.GetAgentId(AgentList.新闻公告, "");
							qyNewsMessage.touser = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
							qyNewsMessage.toparty = null;
							qyNewsMessage.totag = null;
							qySendMessageApi.SendMessage(qyNewsMessage);
							stringBuilder.Clear();
						}
					}
					if (num > 0)
					{
						MessageBox.ResponseScript(this, "layer.msg('推送成功！');");
					}
					else
					{
						MessageBox.ResponseScript(this, "layer.msg('未找到需要推送的用户，请确认是否有相关配置！');");
					}
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "layer.msg('推送失败！');");
				}
			}
		}

		// Token: 0x04000129 RID: 297
		private NXWRZ.BLL.nxwrz_months bll_months = new NXWRZ.BLL.nxwrz_months();

		// Token: 0x0400012A RID: 298
		private NXWRZ.Model.nxwrz_months model_months = new NXWRZ.Model.nxwrz_months();

		// Token: 0x0400012B RID: 299
		private YunEdu.BLL.JC_Subjects bll_subject = new YunEdu.BLL.JC_Subjects();

		// Token: 0x0400012C RID: 300
		private NXWRZ.BLL.nxwrz_bracket bll_bracket = new NXWRZ.BLL.nxwrz_bracket();

		// Token: 0x0400012D RID: 301
		private NXWRZ.Model.nxwrz_bracket model_bracket = new NXWRZ.Model.nxwrz_bracket();

		// Token: 0x0400012E RID: 302
		private NXWRZ.BLL.nxwrz_reports bll_reports = new NXWRZ.BLL.nxwrz_reports();

		// Token: 0x0400012F RID: 303
		private NXWRZ.Model.nxwrz_reports model_reports = new NXWRZ.Model.nxwrz_reports();

		// Token: 0x04000130 RID: 304
		private NXWRZ.BLL.nxwrz_File bll_File = new NXWRZ.BLL.nxwrz_File();

		// Token: 0x04000131 RID: 305
		private YunEdu.BLL.aspnet_Membership bll_membership = new YunEdu.BLL.aspnet_Membership();

		// Token: 0x04000132 RID: 306
		private YunEdu.Model.aspnet_Membership model_membership = new YunEdu.Model.aspnet_Membership();

		// Token: 0x04000133 RID: 307
		private YunEdu.BLL.JC_GradeInfos bll_grade = new YunEdu.BLL.JC_GradeInfos();

		// Token: 0x04000134 RID: 308
		private YunEdu.Model.JC_GradeInfos model_grade = new YunEdu.Model.JC_GradeInfos();

		// Token: 0x04000135 RID: 309
		protected HtmlForm form1;

		// Token: 0x04000136 RID: 310
		protected Panel PnlButtons;

		// Token: 0x04000137 RID: 311
		protected DropDownList ddlGrade;

		// Token: 0x04000138 RID: 312
		protected HtmlSelect ddlDutyMonth;

		// Token: 0x04000139 RID: 313
		protected DropDownList ddlBrackets;

		// Token: 0x0400013A RID: 314
		protected Button btnSearch;

		// Token: 0x0400013B RID: 315
		protected Button btnDel;

		// Token: 0x0400013C RID: 316
		protected GridView gvInfo;

		// Token: 0x0400013D RID: 317
		protected AspNetPager AspNetPager1;
	}
}
