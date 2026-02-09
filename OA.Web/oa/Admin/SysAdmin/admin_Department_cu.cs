using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using OA.BLL;
using OA.Common;
using OA.Model;
using YunEdu.Authority;

namespace OA.Web.oa.Admin.SysAdmin
{
	// Token: 0x020000A1 RID: 161
	public class admin_Department_cu : AdminCommonJC
	{
		// Token: 0x06000354 RID: 852 RVA: 0x00040B31 File Offset: 0x0003ED31
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.DefaultDataBound();
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00040B44 File Offset: 0x0003ED44
		private void DefaultDataBound()
		{
			this.dropBumen.DataSource = this.blldept.GetList("ParentID=0");
			this.dropBumen.DataTextField = "DeptName";
			this.dropBumen.DataValueField = "DeptID";
			this.dropBumen.DataBind();
			this.dropBumen.Items.Insert(0, new ListItem("作为顶级部门", "0"));
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modeldept = this.blldept.GetModel(int.Parse(base.Request.QueryString["id"]));
				this.dropBumen.Value = this.modeldept.ParentID.ToString();
				this.dropBumen.Attributes["disabled"] = "disabled";
				this.txtDeptName.Value = this.modeldept.DeptName;
				this.txtLeader.Value = this.modeldept.LeaderName;
				this.txtPhone.Value = this.modeldept.DeptPhone;
				this.txtFax.Value = this.modeldept.DeptFax;
				this.txtSummary.Value = this.modeldept.Description;
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00040CB0 File Offset: 0x0003EEB0
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modeldept = this.blldept.GetModel(int.Parse(base.Request.QueryString["id"]));
			}
			else
			{
				this.modeldept = new OA.Model.OA_Department();
				this.modeldept.AreaID = new int?(base.modelAreaUser.ColumnID);
				this.modeldept.AreaPath = base.modelAreaUser.ColumnPath;
			}
			this.modeldept.ParentID = new int?(int.Parse(this.dropBumen.Value));
			this.modeldept.DeptName = this.txtDeptName.Value;
			this.modeldept.LeaderName = this.txtLeader.Value;
			this.modeldept.DeptPhone = this.txtPhone.Value;
			this.modeldept.DeptFax = this.txtFax.Value;
			this.modeldept.Description = this.txtSummary.Value;
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.blldept.Update(this.modeldept);
				MessageBox.ShowAndRedirect(this, "修改成功", "admin_Department.aspx");
				return;
			}
			this.blldept.Add(this.modeldept);
			MessageBox.ShowAndRedirect(this, "添加成功", "admin_Department.aspx");
		}

		// Token: 0x040007EB RID: 2027
		private OA.BLL.OA_Department blldept = new OA.BLL.OA_Department();

		// Token: 0x040007EC RID: 2028
		private OA.Model.OA_Department modeldept = new OA.Model.OA_Department();

		// Token: 0x040007ED RID: 2029
		protected HtmlForm form1;

		// Token: 0x040007EE RID: 2030
		protected HtmlSelect dropBumen;

		// Token: 0x040007EF RID: 2031
		protected HtmlInputText txtDeptName;

		// Token: 0x040007F0 RID: 2032
		protected HtmlInputText txtLeader;

		// Token: 0x040007F1 RID: 2033
		protected HtmlInputText txtPhone;

		// Token: 0x040007F2 RID: 2034
		protected HtmlInputText txtFax;

		// Token: 0x040007F3 RID: 2035
		protected HtmlTextArea txtSummary;

		// Token: 0x040007F4 RID: 2036
		protected Button btnSubmit;
	}
}
