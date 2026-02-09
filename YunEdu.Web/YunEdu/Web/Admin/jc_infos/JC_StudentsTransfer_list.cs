using System;
using System.Data;
using System.Drawing;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000192 RID: 402
	public class JC_StudentsTransfer_list : AdminCommonJC
	{
		// Token: 0x06000B81 RID: 2945 RVA: 0x000FCCE4 File Offset: 0x000FAEE4
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				if (base.modelAreaUser.ColumnDepth > 3)
				{
					this.InitData();
					return;
				}
				this.gvInfo.DataBind();
			}
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x000FCD14 File Offset: 0x000FAF14
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				if (string.IsNullOrEmpty(this.hidSchoolId.Value))
				{
					return;
				}
				this.modeArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modeArea == null)
				{
					return;
				}
				columnPath = this.modeArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			switch (array.Length)
			{
			case 1:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, "", "请选择市", "", false);
				return;
			case 2:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, "", "请选择县区", "", false);
				return;
			case 3:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, "", "请选择学校", "", false);
				return;
			case 4:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, "", "请选择学校", "", false);
				if (this.ddlChildSchool.Items.Count > 1)
				{
					this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
					if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidSchoolId.Value;
						return;
					}
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				break;
			default:
				return;
			}
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x000FD0B4 File Offset: 0x000FB2B4
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_Students_Exchanges a", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList(" JC_Students_Exchanges a  left join BM_Areas b on a.ColumnId=b.ColumnID left join\r\n                               BM_Areas c on c.ColumnId=a.NewColumnID left join \r\n                               JC_GradeInfos d on a.GradeId=d.ID left join\r\n                                JC_ClassInfos e on a.ClassId=e.ID left join\r\n                                JC_StudentInfos f on a.UserId=f.ID", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "a.*,b.AreaName,c.AreaName NewAreaName,d.GradeName,e.ClassName,f.StudentName,f.StudentCode", this._strWhere, "a.IsConfirm,a.ConfirmDate DESC,a.ExChangeDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x000FD12C File Offset: 0x000FB32C
		private void GetWhere()
		{
			if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				if (this.hidType.Value == "0")
				{
					this._strWhere = string.Format("a.ColumnId={0} or a.NewColumnId={0}", this.hidSchoolId.Value);
					return;
				}
				if (this.hidType.Value == "1")
				{
					this._strWhere = string.Format("a.NewColumnId={0}", this.hidSchoolId.Value);
					return;
				}
				this._strWhere = string.Format("a.ColumnId={0}", this.hidSchoolId.Value);
			}
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x000FD1CF File Offset: 0x000FB3CF
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x000FD1D7 File Offset: 0x000FB3D7
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.hidType.Value = this.ddlType.SelectedValue;
			this.InitData();
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x000FD1F8 File Offset: 0x000FB3F8
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
			YunEdu.Model.BM_Areas bm_Areas = new YunEdu.Model.BM_Areas();
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				if (gridViewRow.RowType == DataControlRowType.DataRow)
				{
					LinkButton linkButton = (LinkButton)gridViewRow.FindControl("lbnReset");
					LinkButton linkButton2 = (LinkButton)gridViewRow.FindControl("lbnConfirm");
					Label label = (Label)gridViewRow.FindControl("lblColumnId");
					bm_Areas = this.bllArea.GetModel(Convert.ToInt32(this.hidSchoolId.Value));
					if (bm_Areas != null)
					{
						if (bm_Areas.ColumnID.ToString() == label.Text)
						{
							linkButton.Visible = true;
							linkButton2.Visible = false;
						}
					}
					else
					{
						linkButton.Visible = false;
						linkButton2.Visible = false;
					}
				}
			}
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000FD304 File Offset: 0x000FB504
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				LinkButton linkButton = (LinkButton)e.Row.FindControl("lbnReset");
				linkButton.CommandArgument = e.Row.RowIndex.ToString();
				LinkButton linkButton2 = (LinkButton)e.Row.FindControl("lbnConfirm");
				linkButton2.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Confirm('",
					linkButton2.ClientID,
					"','",
					this.gvInfo.DataKeys[e.Row.RowIndex].Value,
					"')"
				}));
				if (Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsConfirm")))
				{
					linkButton2.Text = "分班";
				}
				else
				{
					linkButton2.Text = "通过";
				}
				Label label = (Label)e.Row.FindControl("lblType");
				if (DataBinder.Eval(e.Row.DataItem, "ColumnId").ToString() == this.hidSchoolId.Value)
				{
					label.Text = "转出";
					label.ForeColor = Color.Red;
					return;
				}
				label.Text = "转入";
				label.ForeColor = Color.FromArgb(74, 203, 181);
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x000FD480 File Offset: 0x000FB680
		protected void gvInfo_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "lbnReset")
			{
				int index = Convert.ToInt32(e.CommandArgument);
				int exChangeId = Convert.ToInt32(this.gvInfo.DataKeys[index].Value);
				this.modelExchanges = this.bllExchanges.GetModel(exChangeId);
				if (this.modelExchanges.IsConfirm && DateTime.Now.Subtract(this.modelExchanges.ConfirmDate.Value).TotalDays > 7.0)
				{
					MessageBox.Show(this, "确认时间超过7天,不可撤销！");
					return;
				}
				if (this.bllExchanges.TransferStudent(this.modelExchanges.ColumnId.Value, this.modelExchanges.UserId, this.modelExchanges.GradeId, this.modelExchanges.ClassId))
				{
					this.bllExchanges.Delete(this.modelExchanges.ExChangeId);
					this.InitData();
					MessageBox.Show(this, "撤销成功！");
					return;
				}
				MessageBox.Show(this, "撤销失败！");
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000FD5A0 File Offset: 0x000FB7A0
		public string GetCName(object id)
		{
			string text = string.Empty;
			if (id != null && !string.IsNullOrEmpty(id.ToString()))
			{
				text = new YunEdu.BLL.aspnet_Users().GetCName((Guid)id);
				MembershipUser user = Membership.GetUser((Guid)id);
				if (user != null)
				{
					text += string.Format("【{0}】", new YunEdu.BLL.aspnet_Roles().GetRoleDesciption(AdminCommonJC.ApplicationId, (Guid)id));
				}
			}
			return text;
		}

		// Token: 0x04001849 RID: 6217
		private string _strWhere = "";

		// Token: 0x0400184A RID: 6218
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400184B RID: 6219
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400184C RID: 6220
		private YunEdu.BLL.JC_Students_Exchanges bllExchanges = new YunEdu.BLL.JC_Students_Exchanges();

		// Token: 0x0400184D RID: 6221
		private YunEdu.Model.JC_Students_Exchanges modelExchanges = new YunEdu.Model.JC_Students_Exchanges();

		// Token: 0x0400184E RID: 6222
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x0400184F RID: 6223
		protected HtmlForm form1;

		// Token: 0x04001850 RID: 6224
		protected Panel pnlButtons;

		// Token: 0x04001851 RID: 6225
		protected Button btnOpen;

		// Token: 0x04001852 RID: 6226
		protected HiddenField hidSchoolId;

		// Token: 0x04001853 RID: 6227
		protected HiddenField hidType;

		// Token: 0x04001854 RID: 6228
		protected Panel pnlSearch;

		// Token: 0x04001855 RID: 6229
		protected DropDownList S1;

		// Token: 0x04001856 RID: 6230
		protected DropDownList S2;

		// Token: 0x04001857 RID: 6231
		protected DropDownList S3;

		// Token: 0x04001858 RID: 6232
		protected DropDownList ddlChildSchool;

		// Token: 0x04001859 RID: 6233
		protected DropDownList ddlType;

		// Token: 0x0400185A RID: 6234
		protected Button btnSearch;

		// Token: 0x0400185B RID: 6235
		protected CustomValidator CustomValidator;

		// Token: 0x0400185C RID: 6236
		protected GridView gvInfo;

		// Token: 0x0400185D RID: 6237
		protected Panel pnlPage;

		// Token: 0x0400185E RID: 6238
		protected AspNetPager AspNetPager1;
	}
}
