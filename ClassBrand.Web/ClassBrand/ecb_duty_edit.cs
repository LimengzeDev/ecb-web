using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200000A RID: 10
	public class ecb_duty_edit : AdminCommonJC
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000054F0 File Offset: 0x000036F0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Time"]))
			{
				DateTime.TryParse(base.Request.QueryString["Time"], out this.Time);
			}
			if (!string.IsNullOrEmpty(base.Request.QueryString["ClassId"]))
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			if (!base.IsPostBack)
			{
				this.BindSelect();
				this.BindChkBox();
				this.Show();
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000055A0 File Offset: 0x000037A0
		public void BindSelect()
		{
			DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(" ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='" + base.UserName + "') ORDER BY OrderId").Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			DataTable dataSource2 = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
			{
				"TeacherNo='",
				base.UserName,
				"' AND GradeId='",
				this.ddlGrade.SelectedValue,
				"'"
			}), "*", "OrderId").Tables[0];
			this.ddlClass.DataSource = dataSource2;
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataBind();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000056AC File Offset: 0x000038AC
		public void BindChkBox()
		{
			if (new YunEdu.BLL.JC_ClassInfos().GetList("TeacherNo='" + base.UserName + "'", "*", "OrderId").Tables[0].Rows.Count > 0)
			{
				DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(0, "ClassID ='" + this.ddlClass.SelectedValue + "'", "StudentName").Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					int num = 0;
					this.chkStudent.Items.Clear();
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						this.chkStudent.Items.Insert(num, new ListItem(dataRow["StudentName"].ToString(), dataRow["ID"].ToString()));
						num++;
					}
					this.cgkBox.Attributes.Add("isshow", "1");
					this.cgkBox.Style.Add("display", "block");
					this.Msg.Style.Add("display", "none");
					this.cgkBox.Visible = true;
					this.Msg.Visible = false;
				}
				else
				{
					this.cgkBox.Attributes.Add("isshow", "0");
					this.cgkBox.Style.Add("display", "none");
					this.Msg.Style.Add("display", "block");
					this.cgkBox.Visible = false;
					this.Msg.Visible = true;
				}
				this.container1.Style.Add("display", "none");
				this.container.Style.Add("display", "block");
				this.container1.Visible = false;
				this.container.Visible = true;
			}
			else
			{
				this.container1.Style.Add("display", "block");
				this.container.Style.Add("display", "none");
				this.container1.Visible = true;
				this.container.Visible = false;
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00005984 File Offset: 0x00003B84
		public void Show()
		{
			DataTable dataTable = this.bll_Duty.GetList(string.Concat(new object[]
			{
				"DutyTime='",
				this.Time,
				"' and  ClassId='",
				this.ClassId,
				"'"
			})).Tables[0];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				this.txtDate.Text = this.Time.ToString("yyyy-MM-dd");
				this.txtDate.Enabled = false;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					foreach (object obj2 in this.chkStudent.Items)
					{
						ListItem listItem = (ListItem)obj2;
						if (dataRow["StudentId"].ToString() == listItem.Value)
						{
							listItem.Selected = true;
						}
					}
				}
			}
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00005B24 File Offset: 0x00003D24
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(this.txtDate.Text.Trim()))
			{
				try
				{
					string str = "新增";
					if (this.ClassId != Guid.Empty)
					{
						str = "编辑";
						this.bll_Duty.Delete(Convert.ToDateTime(this.txtDate.Text.Trim()), this.ClassId);
					}
					else
					{
						DataTable dataTable = this.bll_Duty.GetList(string.Concat(new string[]
						{
							"DutyTime='",
							this.txtDate.Text.Trim(),
							"' and  ClassId='",
							this.ddlClass.SelectedValue,
							"'"
						})).Tables[0];
						if (dataTable.Rows.Count > 0)
						{
							MessageBox.ResponseScript(this, "showMessage('false','" + this.txtDate.Text.Trim() + " 已存在值日安排',0)");
							return;
						}
					}
					DateTime now = DateTime.Now;
					foreach (object obj in this.chkStudent.Items)
					{
						ListItem listItem = (ListItem)obj;
						if (listItem.Selected)
						{
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(listItem.Value));
							if (model != null)
							{
								this.model_Duty = new ClassBrand.Model.ecb_Duty();
								this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
								this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_Duty.GradeId = model.GradeID;
								this.model_Duty.ClassId = model.ClassID;
								this.model_Duty.StudentId = model.ID;
								this.model_Duty.DutyTime = Convert.ToDateTime(this.txtDate.Text.Trim());
								this.model_Duty.Arrange = new Guid(base.UserId);
								this.model_Duty.ArrangeTime = now;
								this.bll_Duty.Add(this.model_Duty);
							}
						}
					}
					MessageBox.ResponseScript(this, "showMessage('true','" + str + "成功！',1)");
				}
				catch (Exception)
				{
					MessageBox.ResponseScript(this, "showMessage('false','失败！操作有误,请重试',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','请填写值日时间和选择值日人员',0)");
			}
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00005E24 File Offset: 0x00004024
		protected void ddlGrade_SelectedIndexChanged(object sender, EventArgs e)
		{
			DataTable dataSource = new YunEdu.BLL.JC_ClassInfos().GetList(string.Concat(new string[]
			{
				"TeacherNo='",
				base.UserName,
				"' AND GradeId='",
				this.ddlGrade.SelectedValue,
				"'"
			}), "*", "OrderId").Tables[0];
			this.ddlClass.DataSource = dataSource;
			this.ddlClass.DataValueField = "ID";
			this.ddlClass.DataTextField = "ClassName";
			this.ddlClass.DataBind();
			this.BindChkBox();
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00005ED0 File Offset: 0x000040D0
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindChkBox();
		}

		// Token: 0x04000064 RID: 100
		public DateTime Time = Convert.ToDateTime("1991-1-1");

		// Token: 0x04000065 RID: 101
		public Guid ClassId = Guid.Empty;

		// Token: 0x04000066 RID: 102
		private ClassBrand.Model.ecb_Duty model_Duty = new ClassBrand.Model.ecb_Duty();

		// Token: 0x04000067 RID: 103
		private ClassBrand.BLL.ecb_Duty bll_Duty = new ClassBrand.BLL.ecb_Duty();

		// Token: 0x04000068 RID: 104
		protected HtmlForm form1;

		// Token: 0x04000069 RID: 105
		protected HtmlGenericControl container;

		// Token: 0x0400006A RID: 106
		protected DropDownList ddlGrade;

		// Token: 0x0400006B RID: 107
		protected DropDownList ddlClass;

		// Token: 0x0400006C RID: 108
		protected TextBox txtDate;

		// Token: 0x0400006D RID: 109
		protected HtmlGenericControl cgkBox;

		// Token: 0x0400006E RID: 110
		protected CheckBoxList chkStudent;

		// Token: 0x0400006F RID: 111
		protected CheckBox chkAll;

		// Token: 0x04000070 RID: 112
		protected HtmlGenericControl Msg;

		// Token: 0x04000071 RID: 113
		protected Button btnsubmit;

		// Token: 0x04000072 RID: 114
		protected Button btncancel;

		// Token: 0x04000073 RID: 115
		protected HtmlGenericControl container1;
	}
}
