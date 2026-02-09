using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x02000135 RID: 309
	public class JC_Salarys_edit : AdminCommonJC
	{
		// Token: 0x06000872 RID: 2162 RVA: 0x000B93F0 File Offset: 0x000B75F0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				if (this._act == CodeTable.ActionType.Add.ToString())
				{
					this.txtYear.Text = DateTime.Now.Year.ToString();
					string text = DateTime.Now.Month.ToString();
					if (text.Length == 1)
					{
						text = "0" + text;
					}
					this.txtMonth.Text = text;
				}
				this.GetDepts();
			}
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x000B947C File Offset: 0x000B767C
		private void GetDepts()
		{
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			DataSet list = jc_Department.GetList("ColumnId=" + base.modelAreaUser.ColumnID);
			GetRecordByPageOrder.BindDropDownList(this.ddlDepts, list.Tables[0], "", "DeptName", "ID", "全部", "");
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x000B94E0 File Offset: 0x000B76E0
		protected void btnSave_Click(object sender, EventArgs e)
		{
			YunEdu.Model.JC_Salarys jc_Salarys = new YunEdu.Model.JC_Salarys();
			YunEdu.BLL.JC_Department jc_Department = new YunEdu.BLL.JC_Department();
			bool flag = false;
			jc_Salarys.SchoolColumnID = new int?(base.modelAreaUser.ColumnID);
			jc_Salarys.SchoolColumnPath = base.modelAreaUser.ColumnPath;
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				int id = int.Parse(this.ddlDepts.SelectedValue);
				YunEdu.Model.JC_Department model = jc_Department.GetModel(id);
				if (model != null)
				{
					jc_Salarys.DeptId = new int?(model.ID);
					jc_Salarys.DeptPath = model.DeptPath;
				}
			}
			jc_Salarys.SalaryYear = this.txtYear.Text.Trim();
			jc_Salarys.SalaryMonth = this.txtMonth.Text.Trim();
			jc_Salarys.SalaryTitle = this.txtTitle.Text.Trim();
			jc_Salarys.LastEditDate = new DateTime?(DateTime.Now);
			jc_Salarys.LastEditByUserId = new Guid(base.UserId);
			jc_Salarys.SchoolYear = base.ModelTermInfos(base.modelAreaUser.ColumnID.ToString()).SchoolYear;
			string str = string.Concat(new object[]
			{
				"SchoolColumnID=",
				base.modelAreaUser.ColumnID,
				" and SalaryYear=",
				this.txtYear.Text.Trim(),
				" and SalaryMonth=",
				this.txtMonth.Text.Trim()
			});
			if (!string.IsNullOrEmpty(this.ddlDepts.SelectedValue))
			{
				str = str + " and DeptId=" + this.ddlDepts.SelectedValue;
			}
			else
			{
				str += " and DeptId is null";
			}
			if (this._act == CodeTable.ActionType.Add.ToString())
			{
				jc_Salarys.CreatByUserId = new Guid(base.UserId);
				jc_Salarys.CreatDate = new DateTime?(DateTime.Now);
				flag = this.bllSalarys.Add(jc_Salarys);
			}
			else if (this._act == CodeTable.ActionType.Edit.ToString())
			{
				jc_Salarys.Id = new Guid(this.hidSalarysId.Value);
				flag = this.bllSalarys.Update(jc_Salarys);
			}
			if (flag)
			{
				MessageBox.Show(this, "保存成功！");
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>Close('refresh');</script>");
				return;
			}
			MessageBox.Show(this, "保存失败！");
		}

		// Token: 0x04000FEA RID: 4074
		private YunEdu.BLL.JC_Salarys bllSalarys = new YunEdu.BLL.JC_Salarys();

		// Token: 0x04000FEB RID: 4075
		private string _act = CodeTable.ActionType.Add.ToString();

		// Token: 0x04000FEC RID: 4076
		protected HtmlForm form1;

		// Token: 0x04000FED RID: 4077
		protected DropDownList ddlDepts;

		// Token: 0x04000FEE RID: 4078
		protected TextBox txtYear;

		// Token: 0x04000FEF RID: 4079
		protected TextBox txtMonth;

		// Token: 0x04000FF0 RID: 4080
		protected TextBox txtTitle;

		// Token: 0x04000FF1 RID: 4081
		protected Button btnSave;

		// Token: 0x04000FF2 RID: 4082
		protected HiddenField hidSalarysId;
	}
}
