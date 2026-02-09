using System;
using System.Data;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using DBSX.BLL;
using DBSX.Model;
using XYArea.Basic;
using YunEdu.Authority;
using YunEdu.BLL;

namespace DBSX.Web.dbsx
{
	// Token: 0x02000004 RID: 4
	public class DBSX_Config_Edit : AdminCommonJC
	{
		// Token: 0x06000008 RID: 8 RVA: 0x00002CF8 File Offset: 0x00000EF8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				this.Area_Basic1.DefaultColumnPath = base.modelAreaUser.ColumnPath;
				this.BindWx();
				if (base.Request.QueryString["Id"] != null)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002D48 File Offset: 0x00000F48
		private void BindWx()
		{
			DataSet list = new wx_config().GetList("");
			DataRow dataRow = list.Tables[0].NewRow();
			dataRow["ConfigName"] = "==微信==";
			dataRow["ConfigId"] = default(Guid);
			list.Tables[0].Rows.InsertAt(dataRow, 0);
			this.ddlWxId.DataSource = list;
			this.ddlWxId.DataValueField = "ConfigId";
			this.ddlWxId.DataTextField = "ConfigName";
			this.ddlWxId.DataBind();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002DF0 File Offset: 0x00000FF0
		private void Bind()
		{
			base.CheckIsHistory(false);
			this.model_config = this.bll_config.GetModel(int.Parse(base.Request.QueryString["Id"].ToString()));
			if (this.model_config != null)
			{
				this.Area_Basic1.CurrentColumnPath = this.model_config.ColumnPath;
				this.ddlWxId.SelectedValue = this.model_config.WxConfigId.ToString();
				this.txtRemindTimeSpan.Text = this.model_config.RemindTimeSpan.ToString();
				this.txtIssued_bg.Text = this.model_config.XFBackGroudColor;
				this.txtIssued_ft.Text = this.model_config.XFFontColor;
				this.txtPerson_bg.Text = this.model_config.GRBackGroudColor;
				this.txtPerson_ft.Text = this.model_config.GRFontColor;
				this.txtSystem_bg.Text = this.model_config.SysBackGroudColor;
				this.txtSystem_ft.Text = this.model_config.SysFontColor;
				if (this.model_config.IsRemindEnable)
				{
					this.rbnYes.Checked = true;
					this.rbnNo.Checked = false;
					return;
				}
				this.rbnYes.Checked = false;
				this.rbnNo.Checked = true;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002F60 File Offset: 0x00001160
		private void Edit()
		{
			this.model_config = this.bll_config.GetModel(int.Parse(base.Request.QueryString["Id"].ToString()));
			this.model_config.IsRemindEnable = this.rbnYes.Checked;
			this.model_config.RemindTimeSpan = new int?(Convert.ToInt32(this.txtRemindTimeSpan.Text));
			this.model_config.XFBackGroudColor = this.txtIssued_bg.Text;
			this.model_config.XFFontColor = this.txtIssued_ft.Text;
			this.model_config.GRBackGroudColor = this.txtPerson_bg.Text;
			this.model_config.GRFontColor = this.txtPerson_ft.Text;
			this.model_config.SysBackGroudColor = this.txtSystem_bg.Text;
			this.model_config.SysFontColor = this.txtSystem_ft.Text;
			this.model_config.WxConfigId = new Guid(this.ddlWxId.SelectedValue);
			this.model_config.ColumnId = this.Area_Basic1.CurrentColumnId;
			this.model_config.ColumnPath = this.Area_Basic1.CurrentColumnPath;
			if (this.bll_config.Update(this.model_config))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('修改成功');CloseBox(1);</script>");
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000030CC File Offset: 0x000012CC
		private void Add()
		{
			this.model_config.IsRemindEnable = this.rbnYes.Checked;
			this.model_config.WxConfigId = new Guid(this.ddlWxId.SelectedValue);
			this.model_config.XFBackGroudColor = this.txtIssued_bg.Text;
			this.model_config.XFFontColor = this.txtIssued_ft.Text;
			this.model_config.GRBackGroudColor = this.txtPerson_bg.Text;
			this.model_config.GRFontColor = this.txtPerson_ft.Text;
			this.model_config.SysBackGroudColor = this.txtSystem_bg.Text;
			this.model_config.SysFontColor = this.txtSystem_ft.Text;
			this.model_config.RemindTimeSpan = new int?(Convert.ToInt32(this.txtRemindTimeSpan.Text));
			this.model_config.ColumnId = this.Area_Basic1.CurrentColumnId;
			this.model_config.ColumnPath = this.Area_Basic1.CurrentColumnPath;
			if (this.bll_config.Add(this.model_config) > 0)
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('添加成功');CloseBox(1);</script>");
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00003209 File Offset: 0x00001409
		protected void btnSave_Click(object sender, EventArgs e)
		{
			base.CheckIsHistory(false);
			if (base.Request.QueryString["Id"] != null)
			{
				this.Edit();
				return;
			}
			this.Add();
		}

		// Token: 0x0400000D RID: 13
		private DBSX.BLL.DBSX_Config bll_config = new DBSX.BLL.DBSX_Config();

		// Token: 0x0400000E RID: 14
		private DBSX.Model.DBSX_Config model_config = new DBSX.Model.DBSX_Config();

		// Token: 0x0400000F RID: 15
		protected HtmlForm form1;

		// Token: 0x04000010 RID: 16
		protected Area_Basic Area_Basic1;

		// Token: 0x04000011 RID: 17
		protected Label lblAreas;

		// Token: 0x04000012 RID: 18
		protected RadioButton rbnYes;

		// Token: 0x04000013 RID: 19
		protected RadioButton rbnNo;

		// Token: 0x04000014 RID: 20
		protected TextBox txtRemindTimeSpan;

		// Token: 0x04000015 RID: 21
		protected Label lblRemindTimeSpan;

		// Token: 0x04000016 RID: 22
		protected DropDownList ddlWxId;

		// Token: 0x04000017 RID: 23
		protected Label lblWxId;

		// Token: 0x04000018 RID: 24
		protected TextBox txtIssued_bg;

		// Token: 0x04000019 RID: 25
		protected TextBox txtIssued_bg_Select;

		// Token: 0x0400001A RID: 26
		protected Label lblIssued_bg;

		// Token: 0x0400001B RID: 27
		protected TextBox txtIssued_See;

		// Token: 0x0400001C RID: 28
		protected TextBox txtIssued_ft;

		// Token: 0x0400001D RID: 29
		protected TextBox txtIssued_ft_Select;

		// Token: 0x0400001E RID: 30
		protected Label lblIssued_ft;

		// Token: 0x0400001F RID: 31
		protected TextBox txtPerson_bg;

		// Token: 0x04000020 RID: 32
		protected TextBox txtPerson_bg_Select;

		// Token: 0x04000021 RID: 33
		protected Label lblPerson_bg;

		// Token: 0x04000022 RID: 34
		protected TextBox txtPerson_See;

		// Token: 0x04000023 RID: 35
		protected TextBox txtPerson_ft;

		// Token: 0x04000024 RID: 36
		protected TextBox txtPerson_ft_Select;

		// Token: 0x04000025 RID: 37
		protected Label lblPerson_ft;

		// Token: 0x04000026 RID: 38
		protected TextBox txtSystem_bg;

		// Token: 0x04000027 RID: 39
		protected TextBox txtSystem_bg_Select;

		// Token: 0x04000028 RID: 40
		protected Label lblSystem_bg;

		// Token: 0x04000029 RID: 41
		protected TextBox txtSystem_See;

		// Token: 0x0400002A RID: 42
		protected TextBox txtSystem_ft;

		// Token: 0x0400002B RID: 43
		protected TextBox txtSystem_ft_Select;

		// Token: 0x0400002C RID: 44
		protected Label lblSystem_ft;

		// Token: 0x0400002D RID: 45
		protected Button btnSave;

		// Token: 0x0400002E RID: 46
		protected Button btnCancel;
	}
}
