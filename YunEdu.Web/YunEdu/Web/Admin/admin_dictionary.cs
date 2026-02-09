using System;
using System.Linq;
using System.Web.UI.WebControls;
using Wuqi.Webdiyer;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001C7 RID: 455
	public class admin_dictionary : AdminCommonJC
	{
		// Token: 0x06000D39 RID: 3385 RVA: 0x0011F6EC File Offset: 0x0011D8EC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (!this.Page.IsPostBack)
			{
				this.bllDictType.BindDropdownList(this.ddlDictTypeId, "", true);
				this.BindDictionary();
				return;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0011F748 File Offset: 0x0011D948
		private void BindDictionary()
		{
			this.GetWhere();
			this.AspNetPager1.RecordCount = this.bll.GetListCount(this._strWhere);
			this.lblRecordCount.Text = "记录数：" + this.AspNetPager1.RecordCount.ToString();
			this.gvDictionary.DataSource = this.bll.GetList(this.AspNetPager1.PageSize, this.AspNetPager1.CurrentPageIndex, this._strWhere);
			this.gvDictionary.DataBind();
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0011F7DC File Offset: 0x0011D9DC
		private void GetWhere()
		{
			this._strWhere = "1=1";
			if (this.ddlDictTypeId.SelectedValue.Equals("0"))
			{
				this._strWhere = "";
			}
			else
			{
				this._strWhere = this._strWhere + " and dictTypeId=" + this.ddlDictTypeId.SelectedValue;
			}
			if (!string.IsNullOrEmpty(this.txtKeywords.Text.Trim()))
			{
				this._strWhere += string.Format(" and (DictText like '{0}%' or DictValue like '{0}%')", DataSecurity.FilteSQLStr(this.txtKeywords.Text.Trim()));
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0011F880 File Offset: 0x0011DA80
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvDictionary.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkDictionaryId");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					this.bll.Delete(int.Parse(this.gvDictionary.DataKeys[gridViewRow.RowIndex][0].ToString()));
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.BindDictionary();
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0011F958 File Offset: 0x0011DB58
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("admin_dictionary_cu.aspx?act=add&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0011F984 File Offset: 0x0011DB84
		protected void btnDictTypeAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("admin_dicttype.aspx?CtlId=btnDictTypeAdd&Menuid=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0011F9B0 File Offset: 0x0011DBB0
		protected void ddlDictTypeId_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindDictionary();
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0011F9B8 File Offset: 0x0011DBB8
		protected void AspNetPager1_PageChanged(object sender, EventArgs e)
		{
			this.BindDictionary();
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0011F9C0 File Offset: 0x0011DBC0
		protected void btnSearch_Click(object sender, EventArgs e)
		{
			this.BindDictionary();
		}

		// Token: 0x04001C6A RID: 7274
		private Site_Dictionary bll = new Site_Dictionary();

		// Token: 0x04001C6B RID: 7275
		private Site_DictType bllDictType = new Site_DictType();

		// Token: 0x04001C6C RID: 7276
		private string _strWhere = "";

		// Token: 0x04001C6D RID: 7277
		private string _strOrderCondition = "DictValue desc";

		// Token: 0x04001C6E RID: 7278
		protected DropDownList ddlDictTypeId;

		// Token: 0x04001C6F RID: 7279
		protected Button btnDictTypeAdd;

		// Token: 0x04001C70 RID: 7280
		protected TextBox txtKeywords;

		// Token: 0x04001C71 RID: 7281
		protected Button btnSearch;

		// Token: 0x04001C72 RID: 7282
		protected GridView gvDictionary;

		// Token: 0x04001C73 RID: 7283
		protected Label lblRecordCount;

		// Token: 0x04001C74 RID: 7284
		protected AspNetPager AspNetPager1;

		// Token: 0x04001C75 RID: 7285
		protected Button btnDel;

		// Token: 0x04001C76 RID: 7286
		protected Button btnAdd;
	}
}
