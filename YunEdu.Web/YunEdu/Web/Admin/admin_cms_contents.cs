using System;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001EF RID: 495
	public class admin_cms_contents : AdminCommonJC
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x0012EBE0 File Offset: 0x0012CDE0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._MenuId = base.Request.QueryString["MenuId"].ToString();
			GetRecordByPageOrder.BindDropDownList(this.ddlParentId, null, "", "", "", "请选择", "");
			GetRecordByPageOrder.BindDropDownList(this.ddlColumnId, null, "", "", "", "请选择", "");
			this.GetArea();
			if (!this.Page.IsPostBack)
			{
				this.BindContents();
			}
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x0012EC70 File Offset: 0x0012CE70
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x0012EC7C File Offset: 0x0012CE7C
		private void BindColumns(string schoolId)
		{
			if (!string.IsNullOrEmpty(schoolId))
			{
				Guid siteId = this.bllColumn.GetSiteId(int.Parse(schoolId));
				if (siteId != Guid.Empty)
				{
					string strWhere = "ApplicationId='" + siteId + "'";
					this.bllColumn.BindColumnList(strWhere, this.ddlParentId, "", true);
					this.bllColumn.BindColumnList(strWhere, this.ddlColumnId, this.hidColumnId.Value, true);
				}
			}
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x0012ECFC File Offset: 0x0012CEFC
		private void GetArea()
		{
			string columnPath;
			if (!base.IsPostBack)
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else if (string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				columnPath = base.modelAreaUser.ColumnPath;
				this.hidSchoolId.Value = base.modelAreaUser.ColumnID.ToString();
			}
			else
			{
				this.modelArea = this.bllArea.GetModel(int.Parse(this.hidSchoolId.Value));
				if (this.modelArea == null)
				{
					return;
				}
				columnPath = this.modelArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(columnPath))
			{
				return;
			}
			string[] array = columnPath.Split(new char[]
			{
				'|'
			});
			this.bllArea.BindAreaDropDown(this.S1, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S2, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.S3, "", base.IsPostBack, "", "请选择市", "", false);
			this.bllArea.BindAreaDropDown(this.ddlChildSchool, "", base.IsPostBack, "", "请选择市", "", false);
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
					if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
					{
						this.ddlChildSchool.SelectedValue = this.hidChildSchool.Value;
					}
				}
				this.BindColumns(array[3]);
				return;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				this.BindColumns(array[4]);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x0012F188 File Offset: 0x0012D388
		private void BindContents()
		{
			this.GetWhere();
			if (string.IsNullOrEmpty(this._strWhere))
			{
				this.gvContents.DataSource = null;
			}
			else
			{
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount("cms_contents", this._strWhere, null);
				this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
				this.gvContents.DataSource = GetRecordByPageOrder.GetList("cms_contents", "contentId", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "ContentId,ContentTitle,UserId,ContentPostDate,ContentFrom,ColumnID,ContentType,IsPublished,IsPrivate,IsDeleted,IsTop,ContentViews,ApplicationId,IsElite,IsPicture,PictureUrl,IsNews,IsLink,ContentAgrees,ContentAgainsts,ColorIndex", this._strWhere, this._strOrderCondition, null);
			}
			this.gvContents.DataBind();
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x0012F23C File Offset: 0x0012D43C
		private void GetWhere()
		{
			this._strWhere = "";
			int num = 0;
			if (!string.IsNullOrEmpty(this.hidChildSchool.Value))
			{
				int.TryParse(this.hidChildSchool.Value, out num);
			}
			else if (!string.IsNullOrEmpty(this.hidSchoolId.Value))
			{
				int.TryParse(this.hidSchoolId.Value, out num);
			}
			if (num != 0)
			{
				Guid siteId = this.bllColumn.GetSiteId(num);
				if (siteId != Guid.Empty)
				{
					object strWhere = this._strWhere;
					this._strWhere = string.Concat(new object[]
					{
						strWhere,
						" ApplicationId='",
						siteId,
						"'"
					});
					if (this.ddlSearchOption.SelectedValue.Equals("0"))
					{
						if (!this.txtSearch.Text.Trim().Equals(""))
						{
							this._strWhere = this._strWhere + " and ContentTitle like '%" + this.txtSearch.Text.Trim() + "%' ";
						}
					}
					else if (!this.txtSearch.Text.Trim().Equals(""))
					{
						this._strWhere = this._strWhere + " and  userid in (select userid from aspnet_users where username='" + this.txtSearch.Text.Trim() + "')";
					}
					if (!string.IsNullOrEmpty(this.hidColumnId.Value))
					{
						this.modelColumn = this.bllColumn.GetModel(int.Parse(this.hidColumnId.Value));
						if (this.modelColumn != null)
						{
							string strWhere2 = this._strWhere;
							this._strWhere = string.Concat(new string[]
							{
								strWhere2,
								" and (columnid=",
								this.ddlColumnId.SelectedValue,
								" or columnPath like '",
								this.modelColumn.ColumnPath,
								"|%')"
							});
						}
					}
					string selectedValue;
					switch (selectedValue = this.ddlTopicsOptions.SelectedValue)
					{
					case "1":
						this._strWhere += " and IsPrivate=1";
						return;
					case "2":
						this._strWhere += " and IsPrivate=0";
						return;
					case "3":
						this._strWhere += " and IsPublished=1 and isdeleted=0";
						return;
					case "4":
						this._strWhere += " and IsPublished=0 and isdeleted=0";
						return;
					case "5":
						this._strWhere += " and IsElite=1 and isdeleted=0";
						return;
					case "6":
						this._strWhere += " and IsElite=0";
						return;
					case "7":
						this._strWhere += " and IsNews=1";
						return;
					case "8":
						this._strWhere += " and IsNews=0";
						return;
					case "9":
						this._strWhere += " and IsDeleted=0";
						return;
					case "10":
						this._strWhere += " and IsDeleted=1";
						return;
					case "11":
						this._strWhere += " and IsPicture=1";
						return;
					case "12":
						this._strWhere += " and IsPicture=0";
						return;
					case "13":
						this._strWhere += " and IsElite=1 and IsNews=1  and IsPicture=1";
						return;
					case "14":
						this._strWhere += " and IsDeleted=1";
						return;
					case "15":
						this._strWhere += " and columnId=0";
						break;

						return;
					}
					return;
				}
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x0012F6D4 File Offset: 0x0012D8D4
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new string[]
			{
				"/cms/admin_cms_content_cu.aspx?MenuId=",
				this._MenuId,
				"&id=",
				this._columnId,
				"&siteId=",
				this._siteId
			}));
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x0012F72C File Offset: 0x0012D92C
		protected void btnDelAll_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsDeleted = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0012F834 File Offset: 0x0012DA34
		protected void btnChange_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.hidParentId.Value))
			{
				this.modelColumn = this.bllColumn.GetModel(int.Parse(this.hidParentId.Value));
				int num = 0;
				foreach (object obj in this.gvContents.Rows)
				{
					GridViewRow gridViewRow = (GridViewRow)obj;
					CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
					if (checkBox != null && checkBox.Checked)
					{
						num++;
						YunEdu.Model.Cms_Contents model = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
						if (model != null)
						{
							model.ColumnID = this.modelColumn.ColumnID;
							model.ColumnPath = this.modelColumn.ColumnPath;
							this.bllContent.Update(model);
						}
					}
				}
				if (num == 0)
				{
					Type type = base.GetType();
					base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
				}
				this.BindContents();
				return;
			}
			MessageBox.Show(this.Page, "请选择目标分类！");
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0012F990 File Offset: 0x0012DB90
		protected void btnIsTop_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsTop = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0012FA98 File Offset: 0x0012DC98
		protected void btnNoIsTop_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsTop = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0012FBA0 File Offset: 0x0012DDA0
		protected void btnIsPublished_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsPublished = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0012FCA8 File Offset: 0x0012DEA8
		protected void btnNoIsPublished_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsPublished = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0012FDB0 File Offset: 0x0012DFB0
		protected void btnIsPrivate_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsPrivate = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0012FEB8 File Offset: 0x0012E0B8
		protected void btnNoIsPrivate_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsPrivate = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0012FFC0 File Offset: 0x0012E1C0
		protected void btnIsNews_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsNews = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x001300C8 File Offset: 0x0012E2C8
		protected void btnNoIsNews_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsNews = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x001301D0 File Offset: 0x0012E3D0
		protected void btnIsElite_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsElite = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x001302D8 File Offset: 0x0012E4D8
		protected void btnNoIsElite_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsElite = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x001303E0 File Offset: 0x0012E5E0
		protected void gvContents_RowDataBound(object sender, GridViewRowEventArgs e)
		{
			if (e.Row.RowType == DataControlRowType.DataRow)
			{
				CheckBox checkBox = (CheckBox)e.Row.FindControl("chkItem1");
				HyperLink hyperLink = (HyperLink)e.Row.FindControl("hlEdit");
				Label label = (Label)e.Row.FindControl("lblColumnName");
				Label label2 = (Label)e.Row.FindControl("lblUserName");
				this.modelContent = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[e.Row.RowIndex][0].ToString()));
				if (this.modelContent != null)
				{
					if (!this.modelContent.UserId.ToString().ToLower().Equals(base.UserId.ToLower()))
					{
						if (checkBox != null)
						{
							checkBox.Enabled = false;
						}
						if (hyperLink != null)
						{
							hyperLink.Enabled = false;
						}
					}
					this.modelColumn = this.bllColumn.GetModel(this.modelContent.ColumnID);
					if (this.modelColumn != null)
					{
						label.Text = this.modelColumn.ColumnName;
					}
					MembershipUser user = Membership.GetUser(this.modelContent.UserId);
					if (user != null)
					{
						label2.Text = user.UserName;
					}
				}
			}
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00130540 File Offset: 0x0012E740
		protected void btnNoIsLink_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsLink = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00130648 File Offset: 0x0012E848
		protected void btnIsLink_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsLink = true;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00130750 File Offset: 0x0012E950
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindContents();
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00130758 File Offset: 0x0012E958
		protected void btnUnDelete_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.IsDeleted = false;
					cms_Contents.contentUpdateDate = DateTime.Now;
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00130860 File Offset: 0x0012EA60
		protected void ddlTopicsOptions_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.btnUnDelete.Visible = false;
			this.btnDelForever.Visible = false;
			string selectedValue;
			switch (selectedValue = this.ddlTopicsOptions.SelectedValue)
			{
			case "0":
				this._strWhere = (this._strWhere ?? "");
				goto IL_5D6;
			case "1":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPrivate=1";
					goto IL_5D6;
				}
				this._strWhere += "IsPrivate=1";
				goto IL_5D6;
			case "2":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPrivate=0";
					goto IL_5D6;
				}
				this._strWhere += "IsPrivate=0";
				goto IL_5D6;
			case "3":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPublished=1 and isdeleted=0";
					goto IL_5D6;
				}
				this._strWhere += "IsPublished=1 and isdeleted=0";
				goto IL_5D6;
			case "4":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPublished=0 and isdeleted=0";
					goto IL_5D6;
				}
				this._strWhere += "IsPublished=0 and isdeleted=0";
				goto IL_5D6;
			case "5":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsElite=1 and isdeleted=0";
					goto IL_5D6;
				}
				this._strWhere += "IsElite=1 and isdeleted=0";
				goto IL_5D6;
			case "6":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsElite=0";
					goto IL_5D6;
				}
				this._strWhere += "IsElite=0";
				goto IL_5D6;
			case "7":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsNews=1";
					goto IL_5D6;
				}
				this._strWhere += "IsNews=1";
				goto IL_5D6;
			case "8":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsNews=0";
					goto IL_5D6;
				}
				this._strWhere += "IsNews=0";
				goto IL_5D6;
			case "9":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsDeleted=0";
					goto IL_5D6;
				}
				this._strWhere += "IsDeleted=0";
				goto IL_5D6;
			case "10":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsDeleted=1";
					goto IL_5D6;
				}
				this._strWhere += "IsDeleted=1";
				goto IL_5D6;
			case "11":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPicture=1";
					goto IL_5D6;
				}
				this._strWhere += "IsPicture=1";
				goto IL_5D6;
			case "12":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += " and IsPicture=0";
					goto IL_5D6;
				}
				this._strWhere += "IsPicture=0";
				goto IL_5D6;
			case "13":
				if (!this._strWhere.Equals(""))
				{
					this._strWhere += "and IsElite=1 and IsNews=1  and IsPicture=1";
					goto IL_5D6;
				}
				this._strWhere += "IsElite=1 and IsNews=1 and IsPicture=1 ";
				goto IL_5D6;
			case "14":
				if (!this._strWhere.Replace("and IsDeleted=0", "").Equals(""))
				{
					this._strWhere = this._strWhere.Replace("and IsDeleted=0", "") + " and IsDeleted=1";
				}
				else
				{
					this._strWhere += "IsDeleted=1";
				}
				this.btnUnDelete.Visible = true;
				this.btnDelForever.Visible = true;
				goto IL_5D6;
			case "15":
				this._strWhere = "applicationid='" + this._siteId + "' and columnId=0";
				goto IL_5D6;
			}
			this._strWhere = (this._strWhere ?? "");
			IL_5D6:
			this.Session["admin_cms_contents_where"] = this._strWhere;
			this.Session["admin_cms_contents_ddlTopicsOptions"] = this.ddlTopicsOptions.SelectedValue;
			this.BindContents();
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00130E7C File Offset: 0x0012F07C
		protected void btnUpdateTime_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					YunEdu.Model.Cms_Contents cms_Contents = new YunEdu.Model.Cms_Contents();
					cms_Contents = this.bllContent.GetModel(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
					cms_Contents.ContentPostDate = DateTime.Parse(this.txtAddDate.Text + " " + cms_Contents.ContentPostDate.ToShortTimeString());
					this.bllContent.Update(cms_Contents);
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00130FA4 File Offset: 0x0012F1A4
		protected void ddlColumnId_SelectedIndexChanged(object sender, EventArgs e)
		{
			string selectedValue;
			if ((selectedValue = this.ddlColumnId.SelectedValue) != null && selectedValue == "0")
			{
				this._strWhere = "applicationId='" + this._siteId + "'";
			}
			else
			{
				this._columnId = this.ddlColumnId.SelectedValue;
				this.modelColumn = this.bllColumn.GetModel(int.Parse(this._columnId));
				string text;
				if (this.modelColumn != null)
				{
					text = this.modelColumn.ColumnPath + "|%";
				}
				else
				{
					text = "%";
				}
				this._strWhere = string.Concat(new string[]
				{
					"applicationId='",
					this._siteId,
					"'  and (columnId=",
					this._columnId,
					" or columnPath like '",
					text,
					"') "
				});
			}
			this.Session["admin_cms_contents_where"] = this._strWhere;
			this.Session["admin_cms_contents_ddlColumnId"] = this.ddlColumnId.SelectedValue;
			this.BindContents();
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x001310C2 File Offset: 0x0012F2C2
		protected void ddlPageSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.AspNetPager1.PageSize = int.Parse(this.ddlPageSize.SelectedValue);
			this.Session["admin_cms_contents_pageSize"] = this.ddlPageSize.SelectedValue;
			this.BindContents();
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00131100 File Offset: 0x0012F300
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindContents();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00131108 File Offset: 0x0012F308
		protected void btnDelForever_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvContents.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.bllContent.Delete(new Guid(this.gvContents.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindContents();
		}

		// Token: 0x04001E80 RID: 7808
		public string _siteId = Guid.Empty.ToString();

		// Token: 0x04001E81 RID: 7809
		public string _columnId;

		// Token: 0x04001E82 RID: 7810
		private YunEdu.BLL.Cms_Contents bllContent = new YunEdu.BLL.Cms_Contents();

		// Token: 0x04001E83 RID: 7811
		private YunEdu.Model.Cms_Contents modelContent = new YunEdu.Model.Cms_Contents();

		// Token: 0x04001E84 RID: 7812
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x04001E85 RID: 7813
		private YunEdu.Model.BM_Areas modelArea = new YunEdu.Model.BM_Areas();

		// Token: 0x04001E86 RID: 7814
		private YunEdu.BLL.Cms_Columns bllColumn = new YunEdu.BLL.Cms_Columns();

		// Token: 0x04001E87 RID: 7815
		private YunEdu.Model.Cms_Columns modelColumn = new YunEdu.Model.Cms_Columns();

		// Token: 0x04001E88 RID: 7816
		private string _strWhere = "";

		// Token: 0x04001E89 RID: 7817
		private string _strOrderCondition = "ContentPostDate desc";

		// Token: 0x04001E8A RID: 7818
		public string _MenuId = string.Empty;

		// Token: 0x04001E8B RID: 7819
		protected HtmlForm form1;

		// Token: 0x04001E8C RID: 7820
		protected Panel pnlAdminTop;

		// Token: 0x04001E8D RID: 7821
		protected Panel Panel1;

		// Token: 0x04001E8E RID: 7822
		protected Panel pnlSchool;

		// Token: 0x04001E8F RID: 7823
		protected DropDownList S1;

		// Token: 0x04001E90 RID: 7824
		protected DropDownList S2;

		// Token: 0x04001E91 RID: 7825
		protected DropDownList S3;

		// Token: 0x04001E92 RID: 7826
		protected DropDownList ddlChildSchool;

		// Token: 0x04001E93 RID: 7827
		protected DropDownList ddlPageSize;

		// Token: 0x04001E94 RID: 7828
		protected DropDownList ddlTopicsOptions;

		// Token: 0x04001E95 RID: 7829
		protected DropDownList ddlColumnId;

		// Token: 0x04001E96 RID: 7830
		protected DropDownList ddlSearchOption;

		// Token: 0x04001E97 RID: 7831
		protected TextBox txtSearch;

		// Token: 0x04001E98 RID: 7832
		protected Button btnSearch;

		// Token: 0x04001E99 RID: 7833
		protected GridView gvContents;

		// Token: 0x04001E9A RID: 7834
		protected AspNetPager AspNetPager1;

		// Token: 0x04001E9B RID: 7835
		protected Label lbInfo;

		// Token: 0x04001E9C RID: 7836
		protected Panel pnlButtons;

		// Token: 0x04001E9D RID: 7837
		protected CheckBox chkAll1;

		// Token: 0x04001E9E RID: 7838
		protected Button btnAdd;

		// Token: 0x04001E9F RID: 7839
		protected Button btnDelAll;

		// Token: 0x04001EA0 RID: 7840
		protected Button btnDelForever;

		// Token: 0x04001EA1 RID: 7841
		protected Button btnUnDelete;

		// Token: 0x04001EA2 RID: 7842
		protected Panel pnlChangeColumn;

		// Token: 0x04001EA3 RID: 7843
		protected Button btnChange;

		// Token: 0x04001EA4 RID: 7844
		protected DropDownList ddlParentId;

		// Token: 0x04001EA5 RID: 7845
		protected Panel PanelSiteRoles;

		// Token: 0x04001EA6 RID: 7846
		protected Button btnUpdateTime;

		// Token: 0x04001EA7 RID: 7847
		protected TextBox txtAddDate;

		// Token: 0x04001EA8 RID: 7848
		protected Label lblMessage;

		// Token: 0x04001EA9 RID: 7849
		protected Button btnIsTop;

		// Token: 0x04001EAA RID: 7850
		protected Button btnNoIsTop;

		// Token: 0x04001EAB RID: 7851
		protected Button btnIsPublished;

		// Token: 0x04001EAC RID: 7852
		protected Button btnNoIsPublished;

		// Token: 0x04001EAD RID: 7853
		protected Button btnIsPrivate;

		// Token: 0x04001EAE RID: 7854
		protected Button btnNoIsPrivate;

		// Token: 0x04001EAF RID: 7855
		protected Button btnIsNews;

		// Token: 0x04001EB0 RID: 7856
		protected Button btnNoIsNews;

		// Token: 0x04001EB1 RID: 7857
		protected Button btnIsElite;

		// Token: 0x04001EB2 RID: 7858
		protected Button btnNoIsElite;

		// Token: 0x04001EB3 RID: 7859
		protected Button btnIsLink;

		// Token: 0x04001EB4 RID: 7860
		protected Button btnNoIsLink;

		// Token: 0x04001EB5 RID: 7861
		protected HiddenField hidSchoolId;

		// Token: 0x04001EB6 RID: 7862
		protected HiddenField hidChildSchool;

		// Token: 0x04001EB7 RID: 7863
		protected HiddenField hidColumnId;

		// Token: 0x04001EB8 RID: 7864
		protected HiddenField hidParentId;
	}
}
