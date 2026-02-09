using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x02000004 RID: 4
	public class ecb_classbrands_edit : AdminCommonJC
	{
		// Token: 0x0600000D RID: 13 RVA: 0x00003090 File Offset: 0x00001290
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				this.Id = Guid.Parse(base.Request.QueryString["Id"]);
			}
			if (!base.IsPostBack)
			{
				this.ddlGradeBind();
				this.Show();
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000030F8 File Offset: 0x000012F8
		private void Show()
		{
			this.model_classbrands = this.bll_classbrands.GetModel(this.Id);
			if (this.model_classbrands != null)
			{
				if (this.bll_classbrands.ExistsClass(this.model_classbrands.Name, base.modelAreaUser.ColumnPath))
				{
					this.txtSerialNo.Text = this.model_classbrands.SeriaNo;
					this.isManual.Checked = false;
					DataTable dataTable = this.echbll.showGC(this.model_classbrands.ClassId, base.modelAreaUser.ColumnPath).Tables[0];
					if (dataTable != null)
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							this.ddlGrade.SelectedValue = dataRow["GradeId"].ToString();
							this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
							this.ddlClass.SelectedValue = this.model_classbrands.ClassId.ToString();
						}
					}
				}
				else
				{
					this.txtSerialNo.Text = this.model_classbrands.SeriaNo;
					this.txtClassName.Text = this.model_classbrands.Name;
					this.isManual.Checked = true;
					this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
				}
			}
			else
			{
				this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000032EC File Offset: 0x000014EC
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_classbrands = this.bll_classbrands.GetModel(this.Id);
				this.model_classbrands.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_classbrands.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_classbrands.SeriaNo = this.txtSerialNo.Text.Trim();
				if (this.isManual.Checked)
				{
					this.model_classbrands.Name = this.txtClassName.Text.Trim();
					this.model_classbrands.ClassId = Guid.NewGuid();
				}
				else
				{
					this.model_classbrands.Name = this.ddlClass.SelectedItem.Text;
					this.model_classbrands.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				}
				if (this.bll_classbrands.GetRecordCount(string.Concat(new object[]
				{
					"Id!='",
					this.model_classbrands.Id,
					"' and SeriaNo='",
					this.txtSerialNo.Text.Trim(),
					"'"
				})) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('" + this.txtSerialNo.Text.Trim() + "已存在！');</script>");
				}
				else if (this.bll_classbrands.GetRecordCount(string.Concat(new object[]
				{
					"Id!='",
					this.model_classbrands.Id,
					"' and ClassId='",
					this.ddlClass.SelectedValue,
					"'"
				})) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "close", "<script>layer.msg('该班级已存在班牌！');</script>");
				}
				else if (this.bll_classbrands.Update(this.model_classbrands))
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
				this.model_classbrands = new ClassBrand.Model.ecb_classbrands();
				this.model_classbrands.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_classbrands.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_classbrands.SeriaNo = this.txtSerialNo.Text.Trim();
				if (this.isManual.Checked)
				{
					this.model_classbrands.Name = this.txtClassName.Text.Trim();
					this.model_classbrands.ClassId = Guid.NewGuid();
				}
				else
				{
					this.model_classbrands.Name = this.ddlClass.SelectedItem.Text;
					this.model_classbrands.ClassId = Guid.Parse(this.ddlClass.SelectedValue);
				}
				if (!this.bll_classbrands.IsExistsClass(this.model_classbrands.ClassId))
				{
					if (!this.bll_classbrands.IsExistsSerialNo(this.txtSerialNo.Text.Trim()))
					{
						if (this.bll_classbrands.Add(this.model_classbrands))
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

		// Token: 0x06000010 RID: 16 RVA: 0x000036BC File Offset: 0x000018BC
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_classbrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00003748 File Offset: 0x00001948
		private void ddlClassBind(Guid GradeId)
		{
			DataTable dataSource = this.bll_classbrands.GetClassList(base.modelAreaUser.ColumnPath, GradeId).Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataBind();
			this.ddlClass.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000037D8 File Offset: 0x000019D8
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			Guid gradeId = Guid.NewGuid();
			if (this.ddlGrade.SelectedItem.Value != "-1")
			{
				this.ddlClassBind(Guid.Parse(this.ddlGrade.SelectedValue));
			}
			else
			{
				this.ddlClassBind(gradeId);
			}
		}

		// Token: 0x04000009 RID: 9
		private ClassBrand.Model.ecb_classbrands model_classbrands = new ClassBrand.Model.ecb_classbrands();

		// Token: 0x0400000A RID: 10
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x0400000B RID: 11
		private ClassBrand.BLL.ecb_class_honor echbll = new ClassBrand.BLL.ecb_class_honor();

		// Token: 0x0400000C RID: 12
		private Guid Id = Guid.Empty;

		// Token: 0x0400000D RID: 13
		protected HtmlForm form1;

		// Token: 0x0400000E RID: 14
		protected TextBox txtSerialNo;

		// Token: 0x0400000F RID: 15
		protected ScriptManager ScriptManager1;

		// Token: 0x04000010 RID: 16
		protected UpdatePanel UpdatePanel2;

		// Token: 0x04000011 RID: 17
		protected DropDownList ddlGrade;

		// Token: 0x04000012 RID: 18
		protected DropDownList ddlClass;

		// Token: 0x04000013 RID: 19
		protected TextBox txtClassName;

		// Token: 0x04000014 RID: 20
		protected CheckBox isManual;

		// Token: 0x04000015 RID: 21
		protected Button btnsubmit;

		// Token: 0x04000016 RID: 22
		protected Button btncancel;
	}
}
