using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WXZB.BLL;
using WXZB.Model;
using YunEdu.Authority;

namespace WXZB.Web.wxzb.QRcode
{
	// Token: 0x02000015 RID: 21
	public class ZB_Funding_Sources_Edit : AdminCommonJC
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00007A1C File Offset: 0x00005C1C
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				base.CheckIsHistory(false);
				if (!base.IsPostBack)
				{
					this.Bind();
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00007A68 File Offset: 0x00005C68
		private void Bind()
		{
			int id = Convert.ToInt32(base.Request.QueryString["id"].ToString());
			this.modelFunding = this.bllFunding.GetModel(id);
			if (this.modelFunding != null)
			{
				this.txtDict.Text = this.modelFunding.DictText;
				this.txtValue.Text = this.modelFunding.DictValue;
				if (!this.modelFunding.IsSubmitCountry)
				{
					this.btnYes.Checked = false;
					this.btnNo.Checked = true;
				}
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00007B10 File Offset: 0x00005D10
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			this.CheckData();
			if (this.bllFunding.ExistsByDictValue(Convert.ToInt32(this.txtValue.Text), Convert.ToInt32(base.modelAreaUser.ColumnID)))
			{
				base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('字典值已存在!'); ColseWindow();</script>");
			}
			else if (!string.IsNullOrEmpty(base.Request.QueryString["id"]))
			{
				this.modelFunding = this.bllFunding.GetModel(Convert.ToInt32(base.Request.QueryString["id"].ToString()));
				this.modelFunding.DictText = this.txtDict.Text;
				this.modelFunding.DictValue = this.txtValue.Text;
				if (this.btnYes.Checked)
				{
					this.modelFunding.IsSubmitCountry = true;
				}
				else
				{
					this.modelFunding.IsSubmitCountry = false;
				}
				if (this.bllFunding.Update(this.modelFunding))
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
			}
			else
			{
				this.modelFunding.ColumnId = base.modelAreaUser.ColumnID;
				this.modelFunding.ColumnPath = base.modelAreaUser.ColumnPath;
				this.modelFunding.DictText = this.txtDict.Text;
				this.modelFunding.DictValue = this.txtValue.Text;
				if (this.btnYes.Checked)
				{
					this.modelFunding.IsSubmitCountry = true;
				}
				else
				{
					this.modelFunding.IsSubmitCountry = false;
				}
				this.modelFunding.Creator = new Guid(base.UserId);
				this.modelFunding.CreateTime = new DateTime?(DateTime.Now);
				if (this.bllFunding.Add(this.modelFunding) > 0)
				{
					base.ClientScript.RegisterClientScriptBlock(base.GetType(), "msg", "<script>alert('保存成功!'); ColseWindow();</script>");
				}
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00007D60 File Offset: 0x00005F60
		private void CheckData()
		{
			if (string.IsNullOrEmpty(this.txtDict.Text))
			{
				ScriptManager.RegisterStartupScript(this, base.GetType(), "message", "<script>alert('字典描述不能为空')</script>", true);
			}
			if (string.IsNullOrEmpty(this.txtValue.Text))
			{
				ScriptManager.RegisterStartupScript(this, base.GetType(), "message", "<script>alert('字典值不能为空')</script>", true);
			}
			if (this.txtValue.Text.Length > 2)
			{
				ScriptManager.RegisterStartupScript(this, base.GetType(), "message", "<script>alert('字典值长度不能大于2')</script>", true);
			}
		}

		// Token: 0x040000A3 RID: 163
		private WXZB.BLL.ZB_Funding_Sources bllFunding = new WXZB.BLL.ZB_Funding_Sources();

		// Token: 0x040000A4 RID: 164
		private WXZB.Model.ZB_Funding_Sources modelFunding = new WXZB.Model.ZB_Funding_Sources();

		// Token: 0x040000A5 RID: 165
		protected HtmlForm form2;

		// Token: 0x040000A6 RID: 166
		protected TextBox txtDict;

		// Token: 0x040000A7 RID: 167
		protected TextBox txtValue;

		// Token: 0x040000A8 RID: 168
		protected RadioButton btnYes;

		// Token: 0x040000A9 RID: 169
		protected RadioButton btnNo;

		// Token: 0x040000AA RID: 170
		protected Button btnSubmit;

		// Token: 0x040000AB RID: 171
		protected Button btnExit;
	}
}
