using System;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000025 RID: 37
	public class WelcomeMenu_left : AdminCommonJC
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x0000BEA8 File Offset: 0x0000A0A8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.BindDDL();
				this.BindgvData();
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000BEC0 File Offset: 0x0000A0C0
		private void BindDDL()
		{
			string strWhere = "ColumnDepth=2";
			this.ddl_city.DataSource = this.bll_area.GetList(0, strWhere, "ColumnOrder");
			this.ddl_city.DataTextField = "AreaName";
			this.ddl_city.DataValueField = "ColumnPath";
			this.ddl_city.DataBind();
			this.ddl_city.Items.Insert(0, new ListItem("==所有地市==", ""));
			this.ddl_welcome_type.Items.Add(new ListItem("==引导菜单类型==", ""));
			int num = 2;
			this.ddl_welcome_type.Items.Add(new ListItem(EnumDescription.GetFieldText((CodeTable.ModuleType)num), num.ToString()));
			num = 3;
			this.ddl_welcome_type.Items.Add(new ListItem(EnumDescription.GetFieldText((CodeTable.ModuleType)num), num.ToString()));
			this.hid_WelcomeType.Value = this.ddl_welcome_type.SelectedValue;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		private void BindgvData()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ModuleType in (2,3) and ParentModuleId='0'");
			if (!string.IsNullOrWhiteSpace(this.ddl_welcome_type.SelectedValue))
			{
				stringBuilder.AppendFormat(" and ModuleType = {0} ", this.ddl_welcome_type.SelectedValue);
			}
			if (!string.IsNullOrWhiteSpace(this.ddl_city.SelectedValue))
			{
				stringBuilder.AppendFormat(" and ColumnPath like '{0}%' ", this.ddl_city.SelectedValue);
			}
			this.gvData.DataSource = this.bll_Welcome.GetList(0, stringBuilder.ToString(), "ModuleType,ColumnId");
			this.gvData.DataBind();
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C062 File Offset: 0x0000A262
		protected void ddl_city_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindgvData();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000C06A File Offset: 0x0000A26A
		protected void ddl_welcome_type_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.hid_WelcomeType.Value = this.ddl_welcome_type.SelectedValue;
			this.BindgvData();
		}

		// Token: 0x0400023D RID: 573
		private aspnet_Welcome bll_Welcome = new aspnet_Welcome();

		// Token: 0x0400023E RID: 574
		private BM_Areas bll_area = new BM_Areas();

		// Token: 0x0400023F RID: 575
		protected HtmlForm form1;

		// Token: 0x04000240 RID: 576
		protected DropDownList ddl_welcome_type;

		// Token: 0x04000241 RID: 577
		protected DropDownList ddl_city;

		// Token: 0x04000242 RID: 578
		protected GridView gvData;

		// Token: 0x04000243 RID: 579
		protected HiddenField hid_AppName;

		// Token: 0x04000244 RID: 580
		protected HiddenField hid_WelcomeType;
	}
}
