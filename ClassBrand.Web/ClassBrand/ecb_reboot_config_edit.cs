using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ClassBrand.BLL;
using ClassBrand.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ClassBrand.Web.ClassBrand
{
	// Token: 0x0200001F RID: 31
	public class ecb_reboot_config_edit : AdminCommonJC
	{
		// Token: 0x060000CA RID: 202 RVA: 0x0000C248 File Offset: 0x0000A448
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["Id"]))
			{
				Guid.TryParse(base.Request.QueryString["Id"], out this.Id);
			}
			if (!base.IsPostBack)
			{
				this.ddlGradeBind();
				CommonEnum.DropDownList(this.ddlWeek, typeof(CommonEnum.WeekDay));
				this.showEdit();
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0000C2C8 File Offset: 0x0000A4C8
		private void ddlGradeBind()
		{
			DataTable dataSource = this.bll_classbrands.GetGradeList(base.modelAreaUser.ColumnPath).Tables[0];
			this.ddlGrade.DataSource = dataSource;
			this.ddlGrade.DataValueField = "ID";
			this.ddlGrade.DataTextField = "GradeName";
			this.ddlGrade.DataBind();
			this.ddlGrade.Items.Insert(0, new ListItem("==请选择==", "-1"));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000C354 File Offset: 0x0000A554
		private void showEdit()
		{
			this.model_reboot = this.bll_reboot.GetModel(this.Id);
			if (this.model_reboot != null)
			{
				this.ddlGrade.Enabled = false;
				this.ddlWeek.Enabled = false;
				this.ddlGrade.SelectedValue = this.model_reboot.GradeId.ToString();
				this.ddlWeek.SelectedValue = this.model_reboot.WeekId.ToString();
				this.txtBootTime.Text = this.model_reboot.BootTime.Value.ToShortTimeString();
				this.txtOffTime.Text = this.model_reboot.OffTime.Value.ToShortTimeString();
				if (this.model_reboot.IsEnable == 1)
				{
					this.cb_IsEnable.Checked = true;
				}
				else
				{
					this.cb_IsEnable.Checked = false;
				}
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000C470 File Offset: 0x0000A670
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			if (this.Id != Guid.Empty)
			{
				this.model_reboot = this.bll_reboot.GetModel(this.Id);
				this.model_reboot.BootTime = new DateTime?(DateTime.Parse(this.txtBootTime.Text));
				this.model_reboot.OffTime = new DateTime?(DateTime.Parse(this.txtOffTime.Text));
				if (this.cb_IsEnable.Checked)
				{
					this.model_reboot.IsEnable = 1;
				}
				else
				{
					this.model_reboot.IsEnable = 0;
				}
				if (this.bll_reboot.Update(this.model_reboot))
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
				this.model_reboot = new ClassBrand.Model.ecb_reboot_config();
				this.model_reboot.Id = Guid.NewGuid();
				this.model_reboot.ColumnId = new int?(base.modelAreaUser.ColumnID);
				this.model_reboot.ColumnPath = base.modelAreaUser.ColumnPath;
				this.model_reboot.GradeId = Guid.Parse(this.ddlGrade.SelectedValue);
				this.model_reboot.BootTime = new DateTime?(DateTime.Parse(this.txtBootTime.Text));
				this.model_reboot.OffTime = new DateTime?(DateTime.Parse(this.txtOffTime.Text));
				this.model_reboot.WeekId = int.Parse(this.ddlWeek.SelectedValue);
				if (this.cb_IsEnable.Checked)
				{
					this.model_reboot.IsEnable = 1;
				}
				else
				{
					this.model_reboot.IsEnable = 0;
				}
				if (!this.bll_reboot.Exists(base.modelAreaUser.ColumnID, int.Parse(this.ddlWeek.SelectedValue), Guid.Parse(this.ddlGrade.SelectedValue)))
				{
					if (this.bll_reboot.Add(this.model_reboot))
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
					string str;
					switch (selectedValue)
					{
					case "1":
						str = "星期一";
						goto IL_336;
					case "2":
						str = "星期二";
						goto IL_336;
					case "3":
						str = "星期三";
						goto IL_336;
					case "4":
						str = "星期四";
						goto IL_336;
					case "5":
						str = "星期五";
						goto IL_336;
					case "6":
						str = "星期六";
						goto IL_336;
					}
					str = "星期天";
					IL_336:
					MessageBox.ResponseScript(this, "showMessage('false','当前年级" + str + "已设置重启时间 请勿重复设置！',0)");
				}
			}
		}

		// Token: 0x04000165 RID: 357
		private ClassBrand.BLL.ecb_reboot_config bll_reboot = new ClassBrand.BLL.ecb_reboot_config();

		// Token: 0x04000166 RID: 358
		private ClassBrand.Model.ecb_reboot_config model_reboot = new ClassBrand.Model.ecb_reboot_config();

		// Token: 0x04000167 RID: 359
		private ClassBrand.BLL.ecb_classbrands bll_classbrands = new ClassBrand.BLL.ecb_classbrands();

		// Token: 0x04000168 RID: 360
		private Guid Id = Guid.Empty;

		// Token: 0x04000169 RID: 361
		protected HtmlForm form1;

		// Token: 0x0400016A RID: 362
		protected DropDownList ddlGrade;

		// Token: 0x0400016B RID: 363
		protected DropDownList ddlWeek;

		// Token: 0x0400016C RID: 364
		protected TextBox txtBootTime;

		// Token: 0x0400016D RID: 365
		protected TextBox txtOffTime;

		// Token: 0x0400016E RID: 366
		protected CheckBox cb_IsEnable;

		// Token: 0x0400016F RID: 367
		protected Button btnsubmit;

		// Token: 0x04000170 RID: 368
		protected Button btncancel;
	}
}
