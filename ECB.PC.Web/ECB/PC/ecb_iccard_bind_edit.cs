using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200002B RID: 43
	public class ecb_iccard_bind_edit : AdminCommonJC
	{
		// Token: 0x060000EB RID: 235 RVA: 0x000146F0 File Offset: 0x000128F0
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["id"]);
			if (flag)
			{
				this.CardNo = base.Request.QueryString["id"].ToString();
			}
			this.ecb_iccard_bindmodel = this.ecb_iccard_bindbll.GetModel(this.CardNo);
			string a = base.Request.QueryString["remove"].ToString();
			bool flag2 = !base.IsPostBack;
			if (flag2)
			{
				bool flag3 = !string.IsNullOrEmpty(this.CardNo);
				if (flag3)
				{
					bool flag4 = a == "remove";
					if (flag4)
					{
						this.trUsers.Style.Add("display", "none");
						this.hidSelect.Visible = false;
						this.txtRemoveCardNo.Enabled = false;
						this.btnRemove.Visible = true;
						this.btnsubmit.Visible = false;
						this.removeNo.Visible = true;
						this.txtRemoveCardNo.Text = this.ecb_iccard_bindmodel.CardNo;
						this.hidMaster.Value = this.ecb_iccard_bindmodel.UserId.ToString();
					}
					else
					{
						this.txtNewCardNo.Text = this.ecb_iccard_bindmodel.CardNo;
					}
				}
				else
				{
					this.btnRemove.Visible = false;
					this.btnsubmit.Visible = true;
					this.removeNo.Visible = false;
				}
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00014890 File Offset: 0x00012A90
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			string value = this.hidMaster.Value;
			this.ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();
			bool @checked = this.cboxQF.Checked;
			if (@checked)
			{
				string text = this.txtNewCardNo.Text;
				long num;
				bool flag = long.TryParse(this.txtNewCardNo.Text, out num);
				if (flag)
				{
					text = num.ToString("X");
				}
				bool flag2 = text.Length % 2 != 0;
				if (flag2)
				{
					text = "0" + text;
				}
				string text2 = "";
				for (int i = text.Length / 2; i > 0; i--)
				{
					text2 += text.Substring(i * 2 - 2, 2);
				}
				this.ecb_iccard_bindmodel.CardNo = Convert.ToInt64(text2, 16).ToString();
			}
			else
			{
				long num2;
				bool flag3 = long.TryParse(this.txtNewCardNo.Text, out num2);
				if (flag3)
				{
					this.ecb_iccard_bindmodel.CardNo = num2.ToString();
				}
				else
				{
					this.ecb_iccard_bindmodel.CardNo = Convert.ToInt64(this.txtNewCardNo.Text, 16).ToString();
				}
			}
			this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
			this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
			this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
			this.ecb_iccard_bindmodel.UpdateUser = Guid.Empty;
			this.ecb_iccard_bindmodel.UserId = new Guid(value);
			this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
			bool flag4 = !this.ecb_iccard_bindbll.ExistsUser(Guid.Parse(value));
			if (flag4)
			{
				bool flag5 = !this.ecb_iccard_bindbll.Exists(this.ecb_iccard_bindmodel.CardNo);
				if (flag5)
				{
					bool flag6 = this.ecb_iccard_bindbll.Add(this.ecb_iccard_bindmodel);
					if (flag6)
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
					MessageBox.ResponseScript(this, "showMessage('false','该卡号已存在 请勿重复添加',0)");
				}
			}
			else
			{
				MessageBox.ResponseScript(this, "showMessage('false','该用户已存在卡号 请勿重复添加',0)");
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00014ADC File Offset: 0x00012CDC
		protected void btnRemove_Click(object sender, EventArgs e)
		{
			string value = this.hidMaster.Value;
			bool flag = !string.IsNullOrEmpty(this.CardNo);
			if (flag)
			{
				this.ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();
				this.ecb_iccard_bindmodel.CardNo = this.txtNewCardNo.Text;
				this.ecb_iccard_bindmodel.ColumnId = base.modelAreaUser.ColumnID;
				this.ecb_iccard_bindmodel.ColumnPath = base.modelAreaUser.ColumnPath;
				this.ecb_iccard_bindmodel.UpdateTime = new DateTime?(DateTime.Now);
				this.ecb_iccard_bindmodel.UpdateUser = new Guid(base.UserId);
				this.ecb_iccard_bindmodel.UserId = new Guid(value);
				this.ecb_iccard_bindmodel.Id = Guid.NewGuid();
				bool flag2 = !this.ecb_iccard_bindbll.Exists(this.txtNewCardNo.Text);
				if (flag2)
				{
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
							MessageBox.ResponseScript(this, "showMessage('false','解绑失败！',0)");
						}
					}
				}
				else
				{
					MessageBox.ResponseScript(this, "showMessage('flase','解绑失败！新绑定卡号已存在',0)");
				}
			}
		}

		// Token: 0x0400025D RID: 605
		private ECB.PC.Model.ecb_iccard_bind ecb_iccard_bindmodel = new ECB.PC.Model.ecb_iccard_bind();

		// Token: 0x0400025E RID: 606
		private ECB.PC.BLL.ecb_iccard_bind ecb_iccard_bindbll = new ECB.PC.BLL.ecb_iccard_bind();

		// Token: 0x0400025F RID: 607
		private string CardNo = "";

		// Token: 0x04000260 RID: 608
		protected HtmlForm form1;

		// Token: 0x04000261 RID: 609
		protected HtmlTableRow trUsers;

		// Token: 0x04000262 RID: 610
		protected HtmlGenericControl txtMaster;

		// Token: 0x04000263 RID: 611
		protected HiddenField hidMaster;

		// Token: 0x04000264 RID: 612
		protected HtmlGenericControl hidSelect;

		// Token: 0x04000265 RID: 613
		protected HtmlInputButton btnSelMaster;

		// Token: 0x04000266 RID: 614
		protected HtmlInputButton btnClearMaster;

		// Token: 0x04000267 RID: 615
		protected HtmlTableRow removeNo;

		// Token: 0x04000268 RID: 616
		protected TextBox txtRemoveCardNo;

		// Token: 0x04000269 RID: 617
		protected TextBox txtNewCardNo;

		// Token: 0x0400026A RID: 618
		protected CheckBox cboxQF;

		// Token: 0x0400026B RID: 619
		protected Button btnsubmit;

		// Token: 0x0400026C RID: 620
		protected Button btnRemove;

		// Token: 0x0400026D RID: 621
		protected Button btncancel;
	}
}
