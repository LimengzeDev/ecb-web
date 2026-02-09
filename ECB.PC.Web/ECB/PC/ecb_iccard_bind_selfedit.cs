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
	// Token: 0x0200002D RID: 45
	public class ecb_iccard_bind_selfedit : AdminCommonJC
	{
		// Token: 0x060000FC RID: 252 RVA: 0x000159DC File Offset: 0x00013BDC
		protected void Page_Load(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			bool flag = !base.IsPostBack;
			if (flag)
			{
				try
				{
					bool flag2 = !string.IsNullOrEmpty(cardNo);
					if (flag2)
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
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00015AB4 File Offset: 0x00013CB4
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			bool flag = !string.IsNullOrEmpty(cardNo);
			if (flag)
			{
				this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(cardNo);
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text.Trim();
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				bool flag2 = !this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo, this.ecb_iccard_bindmodel.Id);
				if (flag2)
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
				this.ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.UserId = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
				bool flag3 = !this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo);
				if (flag3)
				{
					bool flag4 = this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel);
					if (flag4)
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

		// Token: 0x060000FE RID: 254 RVA: 0x00015CBC File Offset: 0x00013EBC
		public static string getCardNo()
		{
			ECB.PC.BLL.ecb_iccard_bind ecb_iccard_bind = new ECB.PC.BLL.ecb_iccard_bind();
			AdminCommonJC adminCommonJC = new AdminCommonJC();
			string result = "";
			DataTable dataTable = ecb_iccard_bind.GetList("UserId='" + adminCommonJC.UserId + "'").Tables[0];
			bool flag = dataTable != null || dataTable.Rows.Count > 0;
			if (flag)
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

		// Token: 0x060000FF RID: 255 RVA: 0x00015D6C File Offset: 0x00013F6C
		protected void btnRemove_Click(object sender, EventArgs e)
		{
			string cardNo = ecb_iccard_bind_selfedit.getCardNo();
			bool flag = !string.IsNullOrEmpty(cardNo);
			if (flag)
			{
				bool flag2 = !this.ecb_iccard_bindbll.Exists(this.txtNewCardNo.Text.Trim());
				if (flag2)
				{
					this.ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();
					this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
					this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
					this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
					this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
					this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
					this.ecb_iccard_bindmodel.UserId = new Guid(base.UserId);
					this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
					bool flag3 = this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel);
					if (flag3)
					{
						bool flag4 = this.ecb_iccard_bindbll.Delete(this.txtRemoveCardNo.Text.ToString());
						if (flag4)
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

		// Token: 0x04000288 RID: 648
		private ECB.PC.Model.ecb_iccard_bind ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();

		// Token: 0x04000289 RID: 649
		private ECB.PC.BLL.ecb_iccard_bind ecb_iccard_bindbll = new ECB.PC.BLL.ecb_iccard_bind();

		// Token: 0x0400028A RID: 650
		protected HtmlForm form1;

		// Token: 0x0400028B RID: 651
		protected HtmlTableRow removeNo;

		// Token: 0x0400028C RID: 652
		protected TextBox txtRemoveCardNo;

		// Token: 0x0400028D RID: 653
		protected TextBox txtNewCardNo;

		// Token: 0x0400028E RID: 654
		protected Button btnsubmit;

		// Token: 0x0400028F RID: 655
		protected Button btnRemove;
	}
}
