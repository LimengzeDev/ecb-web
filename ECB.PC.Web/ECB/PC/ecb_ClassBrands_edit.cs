using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000009 RID: 9
	public class ecb_ClassBrands_edit : AdminCommonJC
	{
		// Token: 0x0600002A RID: 42 RVA: 0x00005308 File Offset: 0x00003508
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				this.Id = Guid.Parse(base.Request.QueryString["Id"]);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.ddlGradeBind();
				this.Show();
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00005374 File Offset: 0x00003574
		private void Show()
		{
			this.model_ClassBrands = this.bll_ClassBrands.GetModel(this.Id);
			bool flag = this.model_ClassBrands != null;
			if (flag)
			{
				bool flag2 = this.bll_ClassBrands.ExistsClass(this.model_ClassBrands.Name, base.modelAreaUser.ColumnPath);
				if (flag2)
				{
					this.txtSerialNo.Text = this.model_ClassBrands.SeriaNo;
					this.isManual.Checked = false;
					DataTable dataTable = this.echbll.showGC(this.model_ClassBrands.ClassId, base.modelAreaUser.ColumnPath).Tables[0];
					bool flag3 = dataTable != null;
					if (flag3)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.ddlGrade.SelectedValue = dataRow["GradeId"].ToString();
							this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
							this.ddlClass.SelectedValue = this.model_ClassBrands.ClassId.ToString();
						}
					}
				}
				else
				{
					this.txtSerialNo.Text = this.model_ClassBrands.SeriaNo;
					this.txtClassName.Text = this.model_ClassBrands.Name;
					this.isManual.Checked = true;
					this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
			else
			{
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00005564 File Offset: 0x00003764
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model_ClassBrands = this.bll_ClassBrands.GetModel(this.Id);
				this.model_ClassBrands.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_ClassBrands.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_ClassBrands.SeriaNo = this.txtSerialNo.Text.Trim();
				bool @checked = this.isManual.Checked;
				if (@checked)
				{
					this.model_ClassBrands.Name = StringHelper.FilterIllegalWords(this.txtClassName.Text.Trim());
					this.model_ClassBrands.ClassId = Guid.NewGuid();
				}
				else
				{
					this.model_ClassBrands.Name = this.ddlClass.SelectedItem.Text;
					this.model_ClassBrands.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				}
				bool flag2 = this.bll_ClassBrands.GetRecordCount(string.Concat(new string[]
				{
					"Id!='",
					this.model_ClassBrands.Id.ToString(),
					"' and SeriaNo='",
					this.txtSerialNo.Text.Trim(),
					"'"
				})) > 0;
				if (flag2)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtSerialNo.Text.Trim() + "已存在！');</script>");
				}
				else
				{
					bool flag3 = this.bll_ClassBrands.GetRecordCount(string.Concat(new string[]
					{
						"Id!='",
						this.model_ClassBrands.Id.ToString(),
						"' and ClassId='",
						this.ddlClass.SelectedValue,
						"'"
					})) > 0;
					if (flag3)
					{
						base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该班级已存在班牌！');</script>");
					}
					else
					{
						bool flag4 = this.bll_ClassBrands.Update(this.model_ClassBrands);
						if (flag4)
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
				}
			}
			else
			{
				this.model_ClassBrands = new ECB.PC.Model.ecb_ClassBrands();
				this.model_ClassBrands.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_ClassBrands.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_ClassBrands.SeriaNo = this.txtSerialNo.Text.Trim();
				bool checked2 = this.isManual.Checked;
				if (checked2)
				{
					this.model_ClassBrands.Name = StringHelper.FilterIllegalWords(this.txtClassName.Text.Trim());
					this.model_ClassBrands.ClassId = Guid.NewGuid();
				}
				else
				{
					this.model_ClassBrands.Name = this.ddlClass.SelectedItem.Text;
					this.model_ClassBrands.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				}
				bool flag5 = !this.bll_ClassBrands.IsExistsClass(this.model_ClassBrands.ClassId);
				if (flag5)
				{
					bool flag6 = !this.bll_ClassBrands.IsExistsSerialNo(this.txtSerialNo.Text.Trim());
					if (flag6)
					{
						bool flag7 = this.bll_ClassBrands.Add(this.model_ClassBrands);
						if (flag7)
						{
							MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('false','添加失败！',0)");
						}
					}
					else
					{
						MessageBox.ResponseScript(this, "showMessage('false','添加失败！存在相同班牌机器序号',0)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','添加失败！该班级已添加班牌',0)");
				}
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00005948 File Offset: 0x00003B48
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_ClassBrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000059D4 File Offset: 0x00003BD4
		private void ddlClassBind(Guid GradeId)
		{
			DataTable dataSource = this.bll_ClassBrands.GetClassList(base.modelAreaUser.ColumnPath, GradeId).Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataBind();
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00005A64 File Offset: 0x00003C64
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			Guid gradeId = Guid.NewGuid();
			bool flag = this.ddlGrade.SelectedItem.Value != "-1";
			if (flag)
			{
				this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
			}
			else
			{
				this.ddlClassBind(gradeId);
			}
		}

		// Token: 0x04000066 RID: 102
		private ECB.PC.Model.ecb_ClassBrands model_ClassBrands = new ECB.PC.Model.ecb_ClassBrands();

		// Token: 0x04000067 RID: 103
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000068 RID: 104
		private ECB.PC.BLL.ecb_class_honor echbll = new ECB.PC.BLL.ecb_class_honor();

		// Token: 0x04000069 RID: 105
		private Guid Id = Guid.Empty;

		// Token: 0x0400006A RID: 106
		protected HtmlForm form1;

		// Token: 0x0400006B RID: 107
		protected TextBox txtSerialNo;

		// Token: 0x0400006C RID: 108
		protected ScriptManager ScriptManager1;

		// Token: 0x0400006D RID: 109
		protected UpdatePanel UpdatePanel2;

		// Token: 0x0400006E RID: 110
		protected DropDownList ddlGrade;

		// Token: 0x0400006F RID: 111
		protected DropDownList ddlClass;

		// Token: 0x04000070 RID: 112
		protected TextBox txtClassName;

		// Token: 0x04000071 RID: 113
		protected CheckBox isManual;

		// Token: 0x04000072 RID: 114
		protected Button btnsubmit;

		// Token: 0x04000073 RID: 115
		protected Button btncancel;
	}
}
