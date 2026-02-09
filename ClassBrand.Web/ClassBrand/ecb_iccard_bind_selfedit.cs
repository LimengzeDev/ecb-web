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
	// Token: 0x0200000F RID: 15
	public class ecb_iccard_bind_selfedit : AdminCommonJC
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00007A84 File Offset: 0x00005C84
		protected void Page_Load(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			if (!base.IsPostBack)
			{
				try
				{
					if (!string.IsNullOrEmpty(cardNo))
					{
						this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(cardNo);
						this.btnsubmit.Visible = false;
						this.btnRemove.Visible = true;
						this.removeNo.Visible = true;
						this.txtRemoveCardNo.Enabled = false;
						this.txtRemoveCardNo.Text = this.ecb_iccard_bindmodel.CardNo;
					}
					else
					{
						this.btnRemove.Visible = false;
						this.btnsubmit.Visible = true;
						this.removeNo.Visible = false;
					}
				}
				catch (Exception ex)
				{
					throw ex;
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00007B54 File Offset: 0x00005D54
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			if (!string.IsNullOrEmpty(cardNo))
			{
				this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(cardNo);
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text.Trim();
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				if (!this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo, this.ecb_iccard_bindmodel.Id))
				{
					this.ecb_iccard_bindbll.Update(this.ecb_iccard_bindmodel);
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('flase','添加失败！该卡号已存在',1)");
				}
			}
			else
			{
				this.ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.UserId = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
				if (!this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo))
				{
					if (this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel))
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('false','该卡号已存在 请勿重复添加',0)");
				}
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00007D54 File Offset: 0x00005F54
		public static string getCardNo()
		{
			ClassBrand.BLL.ecb_iccard_bind ecb_iccard_bind = new ClassBrand.BLL.ecb_iccard_bind();
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			string result = "";
			DataTable dataTable = ecb_iccard_bind.GetList("UserId='" + adminCommonJC.UserId + "'").Tables[0];
			if (dataTable != null || dataTable.Rows.Count > 0)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					result = dataTable.Rows[i]["CardNo"].ToString();
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00007E08 File Offset: 0x00006008
		protected void btnRemove_Click(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			if (!string.IsNullOrEmpty(cardNo))
			{
				if (!this.ecb_iccard_bindbll.Exists(this.txtNewCardNo.Text.Trim()))
				{
					this.ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();
					this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
					this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
					this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
					this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
					this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
					this.ecb_iccard_bindmodel.UserId = new Guid(base.UserId);
					this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
					if (this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel))
					{
						if (this.ecb_iccard_bindbll.Delete(this.txtRemoveCardNo.Text.ToString()))
						{
							MessageBox.ResponseScript(this, "showMessage('true','解绑成功！',1)");
						}
						else
						{
							MessageBox.ResponseScript(this, "showMessage('flase','解绑失败！',0)");
						}
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('flase','解绑失败！新绑定的卡号已存在',0)");
				}
			}
		}

		// Token: 0x040000A6 RID: 166
		private ClassBrand.Model.ecb_iccard_bind ecb_iccard_bindmodel = new ClassBrand.Model.ecb_iccard_bind();

		// Token: 0x040000A7 RID: 167
		private ClassBrand.BLL.ecb_iccard_bind ecb_iccard_bindbll = new ClassBrand.BLL.ecb_iccard_bind();

		// Token: 0x040000A8 RID: 168
		protected HtmlForm form1;

		// Token: 0x040000A9 RID: 169
		protected HtmlTableRow removeNo;

		// Token: 0x040000AA RID: 170
		protected TextBox txtRemoveCardNo;

		// Token: 0x040000AB RID: 171
		protected TextBox txtNewCardNo;

		// Token: 0x040000AC RID: 172
		protected Button btnsubmit;

		// Token: 0x040000AD RID: 173
		protected Button btnRemove;
	}
}
