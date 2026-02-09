using System;
using System.Data;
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
	// Token: 0x02000172 RID: 370
	public class JC_SchoolMessages_list : AdminCommonJC
	{
		// Token: 0x06000A83 RID: 2691 RVA: 0x000E5CB0 File Offset: 0x000E3EB0
		protected void Page_Load(object sender, EventArgs e)
		{
			this.GetArea();
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x000E5CC8 File Offset: 0x000E3EC8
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

		// Token: 0x06000A85 RID: 2693 RVA: 0x000E6068 File Offset: 0x000E4268
		private void InitData()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("JC_SchoolNotes", this._strWhere, null);
			DataSet list = GetRecordByPageOrder.GetList("JC_SchoolNotes", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", this._strWhere, "IsEnabled DESC, NoteDate DESC ", null);
			this.gvInfo.DataSource = list;
			this.gvInfo.DataBind();
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000E60E0 File Offset: 0x000E42E0
		public string GetCName(string strUserId)
		{
			string result = string.Empty;
			if (!string.IsNullOrEmpty(strUserId))
			{
				Guid userId = new Guid(strUserId);
				result = this.bllUser.GetCName(userId);
			}
			return result;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x000E6111 File Offset: 0x000E4311
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x000E6119 File Offset: 0x000E4319
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000E6121 File Offset: 0x000E4321
		private void GetWhere()
		{
			this._strWhere = string.Format("NoteType=1 and SchoolColumnID='{0}'", this.hidSchoolId.Value);
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x000E6140 File Offset: 0x000E4340
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllSchoolNotes.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllSchoolNotes.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000E6230 File Offset: 0x000E4430
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"JC_SchoolMessages_edit.aspx?CtlId=btnAdd&MenuId=",
				base.Request.QueryString["MenuId"],
				"&action=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x000E6286 File Offset: 0x000E4486
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x000E6290 File Offset: 0x000E4490
		protected void gvInfo_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				Button button = (Button)e.Row.FindControl("btnEdit");
				button.Attributes.Add("onclick", string.Concat(new object[]
				{
					"javascript:Edit('",
					button.ClientID,
					"','",
					DataBinder.Eval(e.Row.DataItem, "ID"),
					"')"
				}));
			}
		}

		// Token: 0x04001583 RID: 5507
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001584 RID: 5508
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001585 RID: 5509
		private YunEdu.BLL.JC_SchoolNotes bllSchoolNotes = new YunEdu.BLL.JC_SchoolNotes();

		// Token: 0x04001586 RID: 5510
		private YunEdu.BLL.aspnet_Users bllUser = new YunEdu.BLL.aspnet_Users();

		// Token: 0x04001587 RID: 5511
		private string _strWhere = string.Empty;

		// Token: 0x04001588 RID: 5512
		protected HtmlForm form1;

		// Token: 0x04001589 RID: 5513
		protected Panel pnlButtons;

		// Token: 0x0400158A RID: 5514
		protected Button btnOpen;

		// Token: 0x0400158B RID: 5515
		protected Button btnDel;

		// Token: 0x0400158C RID: 5516
		protected Button btnAdd;

		// Token: 0x0400158D RID: 5517
		protected Panel pnlSearch;

		// Token: 0x0400158E RID: 5518
		protected DropDownList S1;

		// Token: 0x0400158F RID: 5519
		protected DropDownList S2;

		// Token: 0x04001590 RID: 5520
		protected DropDownList S3;

		// Token: 0x04001591 RID: 5521
		protected DropDownList ddlChildSchool;

		// Token: 0x04001592 RID: 5522
		protected CustomValidator CustomValidator2;

		// Token: 0x04001593 RID: 5523
		protected HiddenField hidSchoolId;

		// Token: 0x04001594 RID: 5524
		protected Button btnSearch;

		// Token: 0x04001595 RID: 5525
		protected GridView gvInfo;

		// Token: 0x04001596 RID: 5526
		protected Panel pnlPage;

		// Token: 0x04001597 RID: 5527
		protected AspNetPager AspNetPager1;
	}
}
