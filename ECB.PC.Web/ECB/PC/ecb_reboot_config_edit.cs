using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200004F RID: 79
	public class ecb_reboot_config_edit : AdminCommonJC
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00025BBC File Offset: 0x00023DBC
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				this.ddlGradeBind();
				CommonEnum.DropDownList(this.ddlWeek, typeof(CommonEnum.WeekDay));
				this.showEdit();
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00025C40 File Offset: 0x00023E40
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_ClassBrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00025CCC File Offset: 0x00023ECC
		private void showEdit()
		{
			this.model_reboot = this.bll_reboot.GetModel(this.Id);
			bool flag = this.model_reboot != null;
			if (flag)
			{
				this.ddlGrade.Enabled = false;
				this.ddlWeek.Enabled = false;
				this.ddlGrade.SelectedValue = this.model_reboot.GradeId.ToString();
				this.ddlWeek.SelectedValue = this.model_reboot.WeekId.ToString();
				this.txtBootTime.Text = this.model_reboot.BootTime.Value.ToShortTimeString();
				this.txtOffTime.Text = this.model_reboot.OffTime.Value.ToShortTimeString();
				bool flag2 = this.model_reboot.IsEnable == 1;
				if (flag2)
				{
					this.cb_IsEnable.Checked = true;
				}
				else
				{
					this.cb_IsEnable.Checked = false;
				}
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00025DE8 File Offset: 0x00023FE8
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Id != Guid.Empty;
			if (flag)
			{
				this.model_reboot = this.bll_reboot.GetModel(this.Id);
				this.model_reboot.BootTime = new DateTime?(DateTime.Parse(this.txtBootTime.Text));
				this.model_reboot.OffTime = new DateTime?(DateTime.Parse(this.txtOffTime.Text));
				bool @checked = this.cb_IsEnable.Checked;
				if (@checked)
				{
					this.model_reboot.IsEnable = 1;
				}
				else
				{
					this.model_reboot.IsEnable = 0;
				}
				bool flag2 = this.bll_reboot.Update(this.model_reboot);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','编辑成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','编辑失败！',0)");
				}
			}
			else
			{
				this.model_reboot = new ECB.PC.Model.ecb_reboot_config();
				this.model_reboot.Id = Guid.NewGuid();
				this.model_reboot.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_reboot.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_reboot.GradeId = Guid.Parse(this.ddlGrade.SelectedValue);
				this.model_reboot.BootTime = new DateTime?(DateTime.Parse(this.txtBootTime.Text));
				this.model_reboot.OffTime = new DateTime?(DateTime.Parse(this.txtOffTime.Text));
				this.model_reboot.WeekId = int.Parse(this.ddlWeek.SelectedValue);
				bool checked2 = this.cb_IsEnable.Checked;
				if (checked2)
				{
					this.model_reboot.IsEnable = 1;
				}
				else
				{
					this.model_reboot.IsEnable = 0;
				}
				bool flag3 = !this.bll_reboot.Exists(base.modelAreaUser.ColumnID, int.Parse(this.ddlWeek.SelectedValue), Guid.Parse(this.ddlGrade.SelectedValue));
				if (flag3)
				{
					bool flag4 = this.bll_reboot.Add(this.model_reboot);
					if (flag4)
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
					string selectedValue = this.ddlWeek.SelectedValue;
					string a = selectedValue;
					string str;
					if (!(a == "1"))
					{
						if (!(a == "2"))
						{
							if (!(a == "3"))
							{
								if (!(a == "4"))
								{
									if (!(a == "5"))
									{
										if (!(a == "6"))
										{
											str = "星期天";
										}
										else
										{
											str = "星期六";
										}
									}
									else
									{
										str = "星期五";
									}
								}
								else
								{
									str = "星期四";
								}
							}
							else
							{
								str = "星期三";
							}
						}
						else
						{
							str = "星期二";
						}
					}
					else
					{
						str = "星期一";
					}
					MessageBox.ResponseScript(this, "showMessage('false','当前年级" + str + "已设置重启时间 请勿重复设置！',0)");
				}
			}
		}

		// Token: 0x04000452 RID: 1106
		private ECB.PC.BLL.ecb_reboot_config bll_reboot = new ECB.PC.BLL.ecb_reboot_config();

		// Token: 0x04000453 RID: 1107
		private ECB.PC.Model.ecb_reboot_config model_reboot = new ECB.PC.Model.ecb_reboot_config();

		// Token: 0x04000454 RID: 1108
		private ECB.PC.BLL.ecb_ClassBrands bll_ClassBrands = new ECB.PC.BLL.ecb_ClassBrands();

		// Token: 0x04000455 RID: 1109
		private Guid Id = Guid.Empty;

		// Token: 0x04000456 RID: 1110
		protected HtmlForm form1;

		// Token: 0x04000457 RID: 1111
		protected DropDownList ddlGrade;

		// Token: 0x04000458 RID: 1112
		protected DropDownList ddlWeek;

		// Token: 0x04000459 RID: 1113
		protected TextBox txtBootTime;

		// Token: 0x0400045A RID: 1114
		protected TextBox txtOffTime;

		// Token: 0x0400045B RID: 1115
		protected CheckBox cb_IsEnable;

		// Token: 0x0400045C RID: 1116
		protected Button btnsubmit;

		// Token: 0x0400045D RID: 1117
		protected Button btncancel;
	}
}
