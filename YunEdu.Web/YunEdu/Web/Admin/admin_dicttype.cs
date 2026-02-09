using System;
using System.Linq;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;

namespace YunEdu.Web.Admin
{
	// Token: 0x020001C9 RID: 457
	public class admin_dicttype : AdminCommonJC
	{
		// Token: 0x06000D46 RID: 3398 RVA: 0x0011FCE4 File Offset: 0x0011DEE4
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.RoleLevel.Contains(1.ToString()))
			{
				throw new Exception("只有省级以上管理员才有此权限!");
			}
			if (!this.Page.IsPostBack)
			{
				this.bindDictType();
				return;
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0011FD26 File Offset: 0x0011DF26
		private void bindDictType()
		{
			this.gvDictType.DataSource = this.bll.GetList("");
			this.gvDictType.DataBind();
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0011FD4E File Offset: 0x0011DF4E
		protected void btnAdd_Click(object sender, EventArgs e)
		{
			base.Response.Redirect("admin_dicttype_cu.aspx?act=add&MenuId=" + base.Request.QueryString["MenuId"]);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0011FD7C File Offset: 0x0011DF7C
		protected void btnDel_Click(object sender, EventArgs e)
		{
			int num = 0;
			foreach (object obj in this.gvDictType.Rows)
			{
				GridViewRow gridViewRow = (GridViewRow)obj;
				CheckBox checkBox = (CheckBox)gridViewRow.FindControl("chkDictTypeId");
				if (checkBox != null && checkBox.Checked)
				{
					num++;
					string s = this.gvDictType.DataKeys[gridViewRow.RowIndex][0].ToString();
					if (!base.User.IsInRole("Admin"))
					{
						this.bll.Delete(int.Parse(s));
					}
					else
					{
						this.bll.Delete(int.Parse(s));
					}
				}
			}
			if (num == 0)
			{
				Type type = base.GetType();
				base.ClientScript.RegisterStartupScript(type, "No choose Error", "<script language=JavaScript>alert('请选择要操作的项目!');</script>");
			}
			this.bindDictType();
		}

		// Token: 0x04001C80 RID: 7296
		private Site_DictType bll = new Site_DictType();

		// Token: 0x04001C81 RID: 7297
		protected GridView gvDictType;

		// Token: 0x04001C82 RID: 7298
		protected Button btnDel;

		// Token: 0x04001C83 RID: 7299
		protected Button btnAdd;
	}
}
