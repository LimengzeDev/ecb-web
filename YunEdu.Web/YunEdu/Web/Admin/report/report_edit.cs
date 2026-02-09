using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.report
{
	// Token: 0x02000082 RID: 130
	public class report_edit : AdminCommonJC
	{
		// Token: 0x06000319 RID: 793 RVA: 0x0003835C File Offset: 0x0003655C
		protected void Page_Load(object sender, EventArgs e)
		{
			this._UserColumnId = base.modelAreaUser.ColumnID;
			this._UserColumnDepth = base.modelAreaUser.ColumnDepth;
			this._UserColumnPath = base.modelAreaUser.ColumnPath;
			this.hid_UserColumnDepth.Value = this._UserColumnDepth.ToString();
			this.hid_UserColumnId.Value = this._UserColumnId.ToString();
			this.hid_UserColumnPath.Value = this._UserColumnPath;
			if (!string.IsNullOrEmpty(base.Request.QueryString["AppId"]))
			{
				this._appId = new Guid(base.Request.QueryString["AppId"]);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ReportCode"]))
			{
				this._ReportCode = int.Parse(base.Request.QueryString["ReportCode"]);
				this.hidReportCode.Value = this._ReportCode.ToString();
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ModuleId"]))
			{
				this._ModuleId = base.Request.QueryString["ModuleId"];
				this.hidModuleId.Value = this._ModuleId;
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ColumnId"]))
			{
				this._cloumnId = int.Parse(base.Request.QueryString["ColumnId"]);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["act"]))
			{
				this._act = base.Request.QueryString["act"];
			}
			if (!base.IsPostBack && this._act == CodeTable.ActionType.Edit.ToString() && !string.IsNullOrEmpty(this._ReportCode.ToString()))
			{
				this.InitData();
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0003855C File Offset: 0x0003675C
		private void InitData()
		{
			this.model_report_subsys = this.bll_report_subsys.GetModel(this._appId, this._cloumnId, this._ReportCode);
			if (this.model_report_subsys != null)
			{
				this.txtReportName.Text = this.model_report_subsys.ReportName;
				this.hidModuleId.Value = this.model_report_subsys.ModuleId;
				this.hid_select_columnId.Value = this.model_report_subsys.ColumnId.ToString();
				this.hid_select_columnPath.Value = this.model_report_subsys.ColumnPath;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x000385F4 File Offset: 0x000367F4
		private int GenerateReportCode()
		{
			return 0;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00038604 File Offset: 0x00036804
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			string value = this.hidModuleId.Value;
			int columnId = int.Parse(this.hid_select_columnId.Value);
			string value2 = this.hid_select_columnPath.Value;
			string text = this.txtReportName.Text;
			int reportCode = 0;
			int value3 = 0;
			string[] array = value2.Split(new char[]
			{
				'|'
			});
			if (array.Length == 2)
			{
				reportCode = 3;
			}
			else if (array.Length == 3)
			{
				reportCode = 2;
			}
			else if (array.Length == 4 || array.Length == 5)
			{
				reportCode = 1;
			}
			this.model_report_subsys.AppId = this._appId;
			this.model_report_subsys.ModuleId = value;
			this.model_report_subsys.ColumnId = columnId;
			this.model_report_subsys.ColumnPath = value2;
			this.model_report_subsys.ReportCode = reportCode;
			this.model_report_subsys.ReportName = text;
			this.model_report_subsys.SortId = new int?(value3);
			if (!string.IsNullOrEmpty(this.hidReportCode.Value))
			{
				this.model_report_subsys = this.bll_report_subsys.GetModel(this._appId, columnId, this._ReportCode);
				this.model_report_subsys.ReportName = text;
				this.bll_report_subsys.Update(this.model_report_subsys);
			}
			else
			{
				this.bll_report_subsys.Add(this.model_report_subsys);
			}
			MessageBox.Show(this, "保存成功");
			MessageBox.ResponseScript(this, "Close();");
		}

		// Token: 0x04000631 RID: 1585
		private YunEdu.Model.rt_report_subsys model_report_subsys = new YunEdu.Model.rt_report_subsys();

		// Token: 0x04000632 RID: 1586
		private YunEdu.BLL.rt_report_subsys bll_report_subsys = new YunEdu.BLL.rt_report_subsys();

		// Token: 0x04000633 RID: 1587
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000634 RID: 1588
		public string _className = "show";

		// Token: 0x04000635 RID: 1589
		private Guid _appId;

		// Token: 0x04000636 RID: 1590
		private int _cloumnId;

		// Token: 0x04000637 RID: 1591
		private int _ReportCode;

		// Token: 0x04000638 RID: 1592
		private string _ModuleId = "";

		// Token: 0x04000639 RID: 1593
		protected int _UserColumnId;

		// Token: 0x0400063A RID: 1594
		protected int _UserColumnDepth;

		// Token: 0x0400063B RID: 1595
		protected string _UserColumnPath = "";

		// Token: 0x0400063C RID: 1596
		protected HtmlForm form1;

		// Token: 0x0400063D RID: 1597
		protected DropDownList ddlA2;

		// Token: 0x0400063E RID: 1598
		protected DropDownList ddlA3;

		// Token: 0x0400063F RID: 1599
		protected DropDownList ddlA4;

		// Token: 0x04000640 RID: 1600
		protected DropDownList ddlA5;

		// Token: 0x04000641 RID: 1601
		protected CustomValidator CustomValidator1;

		// Token: 0x04000642 RID: 1602
		protected TextBox txtReportName;

		// Token: 0x04000643 RID: 1603
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000644 RID: 1604
		protected Button btnSubmit;

		// Token: 0x04000645 RID: 1605
		protected HiddenField hidModuleId;

		// Token: 0x04000646 RID: 1606
		protected HiddenField hidReportCode;

		// Token: 0x04000647 RID: 1607
		protected HiddenField hid_select_columnId;

		// Token: 0x04000648 RID: 1608
		protected HiddenField hid_select_columnPath;

		// Token: 0x04000649 RID: 1609
		protected HiddenField hid_UserColumnId;

		// Token: 0x0400064A RID: 1610
		protected HiddenField hid_UserColumnDepth;

		// Token: 0x0400064B RID: 1611
		protected HiddenField hid_UserColumnPath;
	}
}
