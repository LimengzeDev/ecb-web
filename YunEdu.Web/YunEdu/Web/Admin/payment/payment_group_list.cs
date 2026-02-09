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

namespace YunEdu.Web.Admin.payment
{
	// Token: 0x02000087 RID: 135
	public class payment_group_list : AdminCommonJC
	{
		// Token: 0x0600032E RID: 814 RVA: 0x000393B0 File Offset: 0x000375B0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["MenuId"]))
			{
				this.strMenuId = base.Request.QueryString["MenuId"];
			}
			if (!base.IsPostBack)
			{
				this.InitData();
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00039402 File Offset: 0x00037602
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0003940C File Offset: 0x0003760C
		private void InitData()
		{
			try
			{
				string where = this.GetWhere();
				this.AspNetPager1.RecordCount = GetRecordByPageOrder.GetCount(" Payment_GroupModule ", where, null);
				DataSet list = GetRecordByPageOrder.GetList("Payment_GroupModule ", this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, "*", where, " Sortid", null);
				this.gvInfo.DataSource = list;
				this.gvInfo.DataBind();
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message);
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0003949C File Offset: 0x0003769C
		private string GetWhere()
		{
			return "1=1 ";
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000394B0 File Offset: 0x000376B0
		private void GetArea()
		{
			if (!base.IsPostBack)
			{
				this.strColumnPath = base.modelAreaUser.ColumnPath;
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
				this.strColumnPath = this.modeArea.ColumnPath;
			}
			if (string.IsNullOrEmpty(this.strColumnPath))
			{
				return;
			}
			string[] array = this.strColumnPath.Split(new char[]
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
				else if (!base.IsPostBack)
				{
					this.PnlSchool.Visible = false;
					return;
				}
				break;
			case 5:
				this.bllArea.BindAreaDropDown(this.S1, array[0], base.IsPostBack, array[1], "请选择市", "", false);
				this.bllArea.BindAreaDropDown(this.S2, array[1], base.IsPostBack, array[2], "请选择县区", "", false);
				this.bllArea.BindAreaDropDown(this.S3, array[2], base.IsPostBack, array[3], "请选择学校", "", false);
				this.bllArea.BindAreaDropDown(this.ddlChildSchool, array[3], base.IsPostBack, array[4], "请选择附属学校", "", false);
				this.ddlChildSchool.Items.Insert(1, new ListItem(this.S3.SelectedItem.Text, array[3]));
				if (!base.IsPostBack)
				{
					this.PnlSchool.Visible = false;
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00039884 File Offset: 0x00037A84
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

		// Token: 0x06000334 RID: 820 RVA: 0x0003990C File Offset: 0x00037B0C
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect(string.Concat(new object[]
			{
				"payment_group_edit.aspx?CtlId=btnAdd&MenuId=",
				base.Request.QueryString["MenuId"],
				"&action=",
				CodeTable.ActionType.Add
			}));
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00039962 File Offset: 0x00037B62
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0003996C File Offset: 0x00037B6C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked && this.bllPayGroup.GetRecordCount("ID='" + this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString() + "'") != 0)
				{
					this.bllPayGroup.Delete(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			this.InitData();
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00039A5C File Offset: 0x00037C5C
		protected void btnSort_Click(object sender, EventArgs e)
		{
			if (this.gvInfo.Rows.Count < 1)
			{
				return;
			}
			bool flag = false;
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				string str = this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString();
				int num;
				if (((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim() == string.Empty)
				{
					num = 0;
				}
				else if (!int.TryParse(((TextBox)gridViewRow.FindControl("txtSort")).Text.Trim(), out num))
				{
					num = 99;
				}
				flag = this.bllPayGroup.Update("Sortid=" + num, "Id='" + str + "'");
			}
			if (flag)
			{
				MessageBox.Show(this, "保存排序成功！");
				this.InitData();
				return;
			}
			MessageBox.Show(this, "保存排序失败！");
			base.Response.Redirect("Payment_Group_list.ASPX?MenuId=" + this.strMenuId);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00039BB0 File Offset: 0x00037DB0
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.InitData();
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00039BB8 File Offset: 0x00037DB8
		protected void btnEnable_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelPayGroup = this.bllPayGroup.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelPayGroup != null)
					{
						this.modelPayGroup.IsEnable = true;
						this.bllPayGroup.Update(this.modelPayGroup);
					}
				}
			}
			this.InitData();
			MessageBox.Show(this, "启用成功！");
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00039CA0 File Offset: 0x00037EA0
		protected void btnCancel_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.gvInfo.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkItem1");
				if (checkBox != null && checkBox.Checked)
				{
					this.modelPayGroup = this.bllPayGroup.GetModel(new Guid(this.gvInfo.DataKeys[gridViewRow.RowIndex][0].ToString()));
					if (this.modelPayGroup != null)
					{
						this.modelPayGroup.IsEnable = false;
						this.bllPayGroup.Update(this.modelPayGroup);
					}
				}
			}
			this.InitData();
			MessageBox.Show(this, "取消成功！");
		}

		// Token: 0x0400067B RID: 1659
		private YunEdu.BLL.BM_Areas bllArea = new YunEdu.BLL.BM_Areas();

		// Token: 0x0400067C RID: 1660
		private YunEdu.Model.BM_Areas modeArea = new YunEdu.Model.BM_Areas();

		// Token: 0x0400067D RID: 1661
		private YunEdu.BLL.Payment_GroupModule bllPayGroup = new YunEdu.BLL.Payment_GroupModule();

		// Token: 0x0400067E RID: 1662
		private YunEdu.Model.Payment_GroupModule modelPayGroup = new YunEdu.Model.Payment_GroupModule();

		// Token: 0x0400067F RID: 1663
		private string strMenuId;

		// Token: 0x04000680 RID: 1664
		private string strColumnPath = "";

		// Token: 0x04000681 RID: 1665
		protected HtmlForm form1;

		// Token: 0x04000682 RID: 1666
		protected Panel pnlButtons;

		// Token: 0x04000683 RID: 1667
		protected Button btnSort;

		// Token: 0x04000684 RID: 1668
		protected Button btnDel;

		// Token: 0x04000685 RID: 1669
		protected Button btnAdd;

		// Token: 0x04000686 RID: 1670
		protected Button btnEnable;

		// Token: 0x04000687 RID: 1671
		protected Button btnCancel;

		// Token: 0x04000688 RID: 1672
		protected Panel pnlAdminTop;

		// Token: 0x04000689 RID: 1673
		protected Panel PnlSchool;

		// Token: 0x0400068A RID: 1674
		protected DropDownList S1;

		// Token: 0x0400068B RID: 1675
		protected DropDownList S2;

		// Token: 0x0400068C RID: 1676
		protected DropDownList S3;

		// Token: 0x0400068D RID: 1677
		protected DropDownList ddlChildSchool;

		// Token: 0x0400068E RID: 1678
		protected HiddenField hidSchoolId;

		// Token: 0x0400068F RID: 1679
		protected Button btnSearch;

		// Token: 0x04000690 RID: 1680
		protected GridView gvInfo;

		// Token: 0x04000691 RID: 1681
		protected Panel pnlPage;

		// Token: 0x04000692 RID: 1682
		protected AspNetPager AspNetPager1;
	}
}
