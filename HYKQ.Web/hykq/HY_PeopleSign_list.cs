using System;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HYKQ.BLL;
using HYKQ.Common;
using HYKQ.Model;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace HYKQ.Web.hykq
{
	// Token: 0x02000006 RID: 6
	public class HY_PeopleSign_list : AdminCommonJC
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00005734 File Offset: 0x00003934
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["ID"]))
			{
				Guid.TryParse(base.Request.QueryString["ID"], out this.ID);
			}
			if (!base.IsPostBack)
			{
				CommonEnum.DropDownList(this.ddlSignStatus, typeof(CommonEnum.SignInStatus));
				CommonEnum.DropDownList(this.ddlSignOutStatus, typeof(CommonEnum.SignOutStatus));
				this.Bind();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000057C0 File Offset: 0x000039C0
		public void Bind()
		{
			string where = this.GetWhere();
			string text = " HY_PeopleAttend ";
			string showField = " * ";
			string orderField = " Name";
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(text, where, null);
			DataSet list = GetRecordByPageOrder.GetList(text, this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, showField, where, orderField, null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00005838 File Offset: 0x00003A38
		private string GetWhere()
		{
			StringBuilder stringBuilder = new StringBuilder(" MeetingId ='" + this.ID + "'");
			if (this.ddlSignStatus.SelectedValue != "-1")
			{
				if (this.ddlSignStatus.SelectedValue == Convert.ToString(3))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and ( UserId NOT IN (SELECT UserId FROM HY_PeopleSign WHERE  MeetingId ='",
						this.ID,
						"') OR UserId IN (SELECT UserId FROM HY_PeopleSign WHERE SignInStatus='",
						this.ddlSignStatus.SelectedValue,
						"' and  MeetingId ='",
						this.ID,
						"')) "
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and UserId IN (SELECT UserId FROM HY_PeopleSign WHERE SignInStatus='",
						this.ddlSignStatus.SelectedValue,
						"' and  MeetingId ='",
						this.ID,
						"') "
					}));
				}
			}
			if (this.ddlSignOutStatus.SelectedValue != "-1")
			{
				if (this.ddlSignOutStatus.SelectedValue == Convert.ToString(3))
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and ( UserId NOT IN (SELECT UserId FROM HY_PeopleSign WHERE  MeetingId ='",
						this.ID,
						"') OR UserId IN (SELECT UserId FROM HY_PeopleSign WHERE SignOutStatus='",
						this.ddlSignOutStatus.SelectedValue,
						"' and  MeetingId ='",
						this.ID,
						"')) "
					}));
				}
				else
				{
					stringBuilder.Append(string.Concat(new object[]
					{
						" and UserId IN (SELECT UserId FROM HY_PeopleSign WHERE SignOutStatus='",
						this.ddlSignOutStatus.SelectedValue,
						"' and  MeetingId ='",
						this.ID,
						"') "
					}));
				}
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				stringBuilder.AppendFormat(" AND UserId in (SELECT UserId FROM dbo.HY_PeopleAttend where CHARINDEX('{0}',Name)>0)  ", DataSecurity.FilteSQLStrAll(this.txtKeywords.Text.Trim()));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00005A80 File Offset: 0x00003C80
		public string getSignIn(string MeetingId, string UserId)
		{
			string result = "false";
			this.model_PeopleSign = this.bll_PeopleSign.GetModel(new Guid(MeetingId), new Guid(UserId));
			if (this.model_PeopleSign != null)
			{
				if (this.model_PeopleSign.SignIn == 1)
				{
					result = "true";
				}
			}
			return result;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00005AF8 File Offset: 0x00003CF8
		public string getSignOut(string MeetingId, string UserId)
		{
			string result = "false";
			this.model_PeopleSign = this.bll_PeopleSign.GetModel(new Guid(MeetingId), new Guid(UserId));
			if (this.model_PeopleSign != null)
			{
				if (this.model_PeopleSign.SignOut == 1)
				{
					result = "true";
				}
			}
			return result;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00005B70 File Offset: 0x00003D70
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				DataRowView dataRowView = e.Row.DataItem as DataRowView;
				this.model_PeopleAttend = this.bll_PeopleAttend.GetModel(new Guid(dataRowView["Id"].ToString()));
				if (this.model_PeopleAttend != null)
				{
					HYKQ.Model.HY_MeetingInfo model = new HYKQ.BLL.HY_MeetingInfo().GetModel(this.model_PeopleAttend.MeetingId);
					if (model != null)
					{
						if (model.Publish == 1 && DateTime.Now > model.EndTime)
						{
							if (model.SignIn == 1 && model.SignOut == 1)
							{
								if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
								{
									"MeetingId='",
									model.Id,
									"' and UserId='",
									this.model_PeopleAttend.UserId,
									"'"
								})) <= 0)
								{
									this.model_PeopleSign = new HYKQ.Model.HY_PeopleSign();
									this.model_PeopleSign.MeetingId = model.Id;
									this.model_PeopleSign.UserId = this.model_PeopleAttend.UserId;
									this.model_PeopleSign.SignIn = new int?(0);
									this.model_PeopleSign.SignInStatus = new int?(3);
									this.model_PeopleSign.SignOut = new int?(0);
									this.model_PeopleSign.SignOutStatus = new int?(3);
									this.bll_PeopleSign.Add(this.model_PeopleSign);
								}
								else
								{
									if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
									{
										"MeetingId='",
										model.Id,
										"' and UserId='",
										this.model_PeopleAttend.UserId,
										"' and SignIn IS NOT NULL"
									})) <= 0)
									{
										this.model_PeopleSign = this.bll_PeopleSign.GetModel(this.model_PeopleAttend.MeetingId, this.model_PeopleAttend.UserId);
										if (this.model_PeopleSign != null)
										{
											this.model_PeopleSign.SignIn = new int?(0);
											this.model_PeopleSign.SignInStatus = new int?(3);
											this.bll_PeopleSign.Update(this.model_PeopleSign);
										}
									}
									if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
									{
										"MeetingId='",
										model.Id,
										"' and UserId='",
										this.model_PeopleAttend.UserId,
										"' and SignOut IS NOT NULL "
									})) <= 0)
									{
										this.model_PeopleSign = this.bll_PeopleSign.GetModel(this.model_PeopleAttend.MeetingId, this.model_PeopleAttend.UserId);
										if (this.model_PeopleSign != null)
										{
											this.model_PeopleSign.SignOut = new int?(0);
											this.model_PeopleSign.SignOutStatus = new int?(3);
											this.bll_PeopleSign.Update(this.model_PeopleSign);
										}
									}
								}
							}
							else if (model.SignIn == 1 && model.SignOut != 1)
							{
								if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
								{
									"MeetingId='",
									model.Id,
									"' and UserId='",
									this.model_PeopleAttend.UserId,
									"'"
								})) <= 0)
								{
									this.model_PeopleSign = new HYKQ.Model.HY_PeopleSign();
									this.model_PeopleSign.MeetingId = model.Id;
									this.model_PeopleSign.UserId = this.model_PeopleAttend.UserId;
									this.model_PeopleSign.SignIn = new int?(0);
									this.model_PeopleSign.SignInStatus = new int?(3);
									this.bll_PeopleSign.Add(this.model_PeopleSign);
								}
								else if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
								{
									"MeetingId='",
									model.Id,
									"' and UserId='",
									this.model_PeopleAttend.UserId,
									"' and SignIn IS NOT NULL"
								})) <= 0)
								{
									this.model_PeopleSign = this.bll_PeopleSign.GetModel(this.model_PeopleAttend.MeetingId, this.model_PeopleAttend.UserId);
									if (this.model_PeopleSign != null)
									{
										this.model_PeopleSign.SignIn = new int?(0);
										this.model_PeopleSign.SignInStatus = new int?(3);
										this.bll_PeopleSign.Update(this.model_PeopleSign);
									}
								}
							}
							else if (model.SignIn != 1 && model.SignOut == 1)
							{
								if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
								{
									"MeetingId='",
									model.Id,
									"' and UserId='",
									this.model_PeopleAttend.UserId,
									"'"
								})) <= 0)
								{
									this.model_PeopleSign = new HYKQ.Model.HY_PeopleSign();
									this.model_PeopleSign.MeetingId = model.Id;
									this.model_PeopleSign.UserId = this.model_PeopleAttend.UserId;
									this.model_PeopleSign.SignOut = new int?(0);
									this.model_PeopleSign.SignOutStatus = new int?(3);
									this.bll_PeopleSign.Add(this.model_PeopleSign);
								}
								else if (this.bll_PeopleSign.GetRecordCount(string.Concat(new object[]
								{
									"MeetingId='",
									model.Id,
									"' and UserId='",
									this.model_PeopleAttend.UserId,
									"' and SignOut IS NOT NULL "
								})) <= 0)
								{
									this.model_PeopleSign = this.bll_PeopleSign.GetModel(this.model_PeopleAttend.MeetingId, this.model_PeopleAttend.UserId);
									if (this.model_PeopleSign != null)
									{
										this.model_PeopleSign.SignOut = new int?(0);
										this.model_PeopleSign.SignOutStatus = new int?(3);
										this.bll_PeopleSign.Update(this.model_PeopleSign);
									}
								}
							}
						}
					}
					YunEdu.Model.aspnet_Membership model2 = new YunEdu.BLL.aspnet_Membership().GetModel(this.model_PeopleAttend.UserId);
					if (model2 != null)
					{
						Label label = (Label)e.Row.FindControl("lblUser");
						label.Text = model2.CName;
					}
					this.model_PeopleSign = this.bll_PeopleSign.GetModel(this.model_PeopleAttend.MeetingId, this.model_PeopleAttend.UserId);
					if (this.model_PeopleSign != null)
					{
						Label label2 = (Label)e.Row.FindControl("lblSignInStatus");
						label2.Text = CommonEnum.GetSignInStatus_Description(this.model_PeopleSign.SignInStatus.ToString());
						Label label3 = (Label)e.Row.FindControl("lblSignOutStatus");
						label3.Text = CommonEnum.GetSignOutStatus_Description(this.model_PeopleSign.SignOutStatus.ToString());
						if (!string.IsNullOrEmpty(this.model_PeopleSign.SignInTime.ToString()))
						{
							Label label4 = (Label)e.Row.FindControl("lblSignInTime");
							label4.Text = this.model_PeopleSign.SignInTime.Value.ToString("yyyy-MM-dd HH:mm");
						}
						if (!string.IsNullOrEmpty(this.model_PeopleSign.SignOutTime.ToString()))
						{
							Label label5 = (Label)e.Row.FindControl("lblSignOutTime");
							label5.Text = this.model_PeopleSign.SignOutTime.Value.ToString("yyyy-MM-dd HH:mm");
						}
					}
				}
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x0000645B File Offset: 0x0000465B
		protected void ddlMeeting_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00006465 File Offset: 0x00004665
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000646F File Offset: 0x0000466F
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.Bind();
		}

		// Token: 0x04000038 RID: 56
		private HYKQ.Model.HY_PeopleSign model_PeopleSign = new HYKQ.Model.HY_PeopleSign();

		// Token: 0x04000039 RID: 57
		private HYKQ.BLL.HY_PeopleSign bll_PeopleSign = new HYKQ.BLL.HY_PeopleSign();

		// Token: 0x0400003A RID: 58
		private HYKQ.Model.HY_PeopleAttend model_PeopleAttend = new HYKQ.Model.HY_PeopleAttend();

		// Token: 0x0400003B RID: 59
		private HYKQ.BLL.HY_PeopleAttend bll_PeopleAttend = new HYKQ.BLL.HY_PeopleAttend();

		// Token: 0x0400003C RID: 60
		public new Guid ID = Guid.Empty;

		// Token: 0x0400003D RID: 61
		protected HtmlForm form1;

		// Token: 0x0400003E RID: 62
		protected Panel pnlSearch;

		// Token: 0x0400003F RID: 63
		protected DropDownList ddlSignStatus;

		// Token: 0x04000040 RID: 64
		protected DropDownList ddlSignOutStatus;

		// Token: 0x04000041 RID: 65
		protected TextBox txtKeywords;

		// Token: 0x04000042 RID: 66
		protected Button btnSearch;

		// Token: 0x04000043 RID: 67
		protected GridView gvInfo;

		// Token: 0x04000044 RID: 68
		protected Panel pnlPage;

		// Token: 0x04000045 RID: 69
		protected AspNetPager AspNetPager1;
	}
}
