using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x02000019 RID: 25
	public class ecb_duty_edit : AdminCommonJC
	{
		// Token: 0x06000081 RID: 129 RVA: 0x0000B99C File Offset: 0x00009B9C
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Time"]);
			if (flag)
			{
				DateTime.TryParse(base.Request.QueryString["Time"], out this.Time);
			}
			bool flag2 = !string.IsNullOrEmpty(base.Request.QueryString["ClassId"]);
			if (flag2)
			{
				Guid.TryParse(base.Request.QueryString["ClassId"], out this.ClassId);
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.BindSelect();
				this.BindChkBox();
				this.Show();
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000BA54 File Offset: 0x00009C54
		public void BindSelect()
		{
			YunEdu.Model.JC_TermInfos curTerm = new YunEdu.BLL.JC_TermInfos().GetCurTerm(base.modelAreaUser.ColumnID);
			bool flag = curTerm != null;
			if (flag)
			{
				DataTable dataSource = new YunEdu.BLL.JC_GradeInfos().GetList(string.Concat(new string[]
				{
					" ID IN (SELECT GradeId FROM dbo.JC_ClassInfos WHERE TeacherNo='",
					base.UserName,
					"' and SchoolYear='",
					curTerm.SchoolYear,
					"') ORDER BY OrderId"
				})).Tables[0];
				this.ddlGrade.DataSource = dataSource;
				this.ddlGrade.DataValueField = "ID";
				this.ddlGrade.DataTextField = "GradeName";
				this.ddlGrade.DataBind();
			}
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

		// Token: 0x06000083 RID: 131 RVA: 0x0000BBA0 File Offset: 0x00009DA0
		public void BindChkBox()
		{
			bool flag = new YunEdu.BLL.JC_ClassInfos().GetList("TeacherNo='" + base.UserName + "'", "*", "OrderId").Tables[0].Rows.Count > 0;
			if (flag)
			{
				DataTable dataTable = new YunEdu.BLL.JC_StudentInfos().GetList(0, "ClassID ='" + this.ddlClass.SelectedValue + "'", "StudentName").Tables[0];
				bool flag2 = dataTable != null && dataTable.Rows.Count > 0;
				if (flag2)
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

		// Token: 0x06000084 RID: 132 RVA: 0x0000BE6C File Offset: 0x0000A06C
		public void Show()
		{
			ECB.PC.BLL.ecb_Duty ecb_Duty = this.bll_Duty;
			string[] array = new string[5];
			array[0] = "DutyTime='";
			array[1] = this.Time.ToString();
			array[2] = "' and  ClassId='";
			int num = 3;
			Guid classId = this.ClassId;
			array[num] = classId.ToString();
			array[4] = "'";
			DataTable dataTable = ecb_Duty.GetList(string.Concat(array)).Tables[0];
			bool flag = dataTable != null && dataTable.Rows.Count > 0;
			if (flag)
			{
				this.txtDate.Text = this.Time.ToString("yyyy-MM-dd");
				this.txtDate.Enabled = false;
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					foreach (object obj2 in this.chkStudent.Items)
					{
						ListItem listItem = (ListItem)obj2;
						bool flag2 = dataRow["StudentId"].ToString() == listItem.Value;
						if (flag2)
						{
							listItem.Selected = true;
						}
					}
				}
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(this.txtDate.Text.Trim());
			if (flag)
			{
				try
				{
					string str = "新增";
					bool flag2 = this.ClassId != Guid.Empty;
					if (flag2)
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
						bool flag3 = dataTable.Rows.Count > 0;
						if (flag3)
						{
							MessageBox.ResponseScript(this, "showMessage('false','" + this.txtDate.Text.Trim() + " 已存在值日安排',0)");
							return;
						}
					}
					DateTime now = DateTime.Now;
					foreach (object obj in this.chkStudent.Items)
					{
						ListItem listItem = (ListItem)obj;
						bool selected = listItem.Selected;
						if (selected)
						{
							YunEdu.Model.JC_StudentInfos model = new YunEdu.BLL.JC_StudentInfos().GetModel(new Guid(listItem.Value));
							bool flag4 = model != null;
							if (flag4)
							{
								this.model_Duty = new ECB.PC.Model.ecb_Duty();
								this.model_Duty.ColumnId = base.modelAreaUser.ColumnID;
								this.model_Duty.ColumnPath = base.modelAreaUser.ColumnPath;
								this.model_Duty.GradeId = model.GradeID;
								this.model_Duty.ClassId = model.ClassID;
								this.model_Duty.StudentId = model.ID;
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

		// Token: 0x06000086 RID: 134 RVA: 0x0000C290 File Offset: 0x0000A490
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

		// Token: 0x06000087 RID: 135 RVA: 0x0000C33A File Offset: 0x0000A53A
		protected void ddlClass_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.BindChkBox();
		}

		// Token: 0x04000158 RID: 344
		public DateTime Time = Convert.ToDateTime("1991-1-1");

		// Token: 0x04000159 RID: 345
		public Guid ClassId = Guid.Empty;

		// Token: 0x0400015A RID: 346
		private ECB.PC.Model.ecb_Duty model_Duty = new ECB.PC.Model.ecb_Duty();

		// Token: 0x0400015B RID: 347
		private ECB.PC.BLL.ecb_Duty bll_Duty = new ECB.PC.BLL.ecb_Duty();

		// Token: 0x0400015C RID: 348
		protected HtmlForm form1;

		// Token: 0x0400015D RID: 349
		protected HtmlGenericControl container;

		// Token: 0x0400015E RID: 350
		protected DropDownList ddlGrade;

		// Token: 0x0400015F RID: 351
		protected DropDownList ddlClass;

		// Token: 0x04000160 RID: 352
		protected TextBox txtDate;

		// Token: 0x04000161 RID: 353
		protected HtmlGenericControl cgkBox;

		// Token: 0x04000162 RID: 354
		protected CheckBoxList chkStudent;

		// Token: 0x04000163 RID: 355
		protected CheckBox chkAll;

		// Token: 0x04000164 RID: 356
		protected HtmlGenericControl Msg;

		// Token: 0x04000165 RID: 357
		protected Button btnsubmit;

		// Token: 0x04000166 RID: 358
		protected Button btncancel;

		// Token: 0x04000167 RID: 359
		protected HtmlGenericControl container1;
	}
}
