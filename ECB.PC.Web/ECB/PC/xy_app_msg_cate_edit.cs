using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Common;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200009F RID: 159
	public class xy_app_msg_cate_edit : Page
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x000539E4 File Offset: 0x00051BE4
		protected void Page_Load(object sender, EventArgs e)
		{
			bool flag = !string.IsNullOrEmpty(base.Request.QueryString["Id"]);
			if (flag)
			{
				this.Id = base.Request.QueryString["Id"].ToString();
			}
			bool flag2 = !string.IsNullOrEmpty(base.Request.QueryString["type"]);
			if (flag2)
			{
				this.Type = base.Request.QueryString["type"].ToString();
			}
			bool flag3 = !base.IsPostBack;
			if (flag3)
			{
				this.Bind();
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00053A8C File Offset: 0x00051C8C
		private void Bind()
		{
			bool flag = this.Type != "Add";
			if (flag)
			{
				this.model_msgcate = this.bll_msgcate.GetModel(this.Id);
				bool flag2 = this.model_msgcate != null;
				if (flag2)
				{
					bool flag3 = this.Type == "Edit";
					if (flag3)
					{
						bool flag4 = this.model_msgcate.pId == "0";
						if (flag4)
						{
							this.trParent.Attributes.Add("style", "display:none");
						}
						else
						{
							this.lblParentId.Text = this.bll_msgcate.GetModel(this.model_msgcate.pId).name;
						}
						this.txtMid_bgcolor.Value = this.model_msgcate.color;
						this.txtcateName.Text = this.model_msgcate.name;
						this.texticon.Text = this.model_msgcate.icon;
						this.texttmp.InnerText = this.model_msgcate.template;
						this.textset.InnerText = this.model_msgcate.setting;
						this.cbshow.SelectedValue = this.model_msgcate.isShow.ToString();
						this.Texturl.Text = this.model_msgcate.pageUrl;
						this.msgpcurl.Value = this.model_msgcate.msgPcUrl;
						this.msgAppurl.Value = this.model_msgcate.msgAppUrl;
					}
					else
					{
						bool flag5 = this.Type == "AddChild";
						if (flag5)
						{
							this.lblParentId.Text = this.model_msgcate.name;
						}
					}
				}
			}
			else
			{
				this.trParent.Attributes.Add("style", "display:none");
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00053C84 File Offset: 0x00051E84
		protected void btnsubmit_Click(object sender, EventArgs e)
		{
			bool flag = this.Type == "Edit";
			if (flag)
			{
				this.model_msgcate = this.bll_msgcate.GetModel(this.Id);
				this.model_msgcate.color = this.txtMid_bgcolor.Value.Trim();
				this.model_msgcate.icon = this.texticon.Text.Trim();
				this.model_msgcate.isShow = new int?(int.Parse(this.cbshow.SelectedValue));
				this.model_msgcate.name = this.txtcateName.Text.Trim();
				this.model_msgcate.pageUrl = this.Texturl.Text.Trim();
				this.model_msgcate.setting = this.textset.InnerText;
				this.model_msgcate.template = this.texttmp.InnerText;
				this.model_msgcate.msgPcUrl = this.msgpcurl.Value.Trim();
				this.model_msgcate.msgAppUrl = this.msgAppurl.Value.Trim();
				bool flag2 = this.bll_msgcate.Update(this.model_msgcate);
				if (flag2)
				{
					MessageBox.ResponseScript(this, "showMessage('true','修改成功！',1)");
				}
			}
			bool flag3 = this.Type == "AddChild";
			if (flag3)
			{
				try
				{
					this.model_msgcate = new ECB.PC.Model.xy_app_msg_cate();
					string text = this.bll_msgcate.GetMaxModuleId(this.Id);
					bool flag4 = text == "";
					if (flag4)
					{
						text = "00";
					}
					int num = 0;
					bool flag5 = int.TryParse(text.Substring(text.Length - 2, 2), out num);
					if (!flag5)
					{
						MessageBox.ResponseScript(this, "layer.msg('参数错误！')");
						return;
					}
					num++;
					bool flag6 = num < 9;
					if (flag6)
					{
						bool flag7 = num == 0;
						if (flag7)
						{
							this.model_msgcate.id = this.Id + "01";
						}
						else
						{
							this.model_msgcate.id = this.Id + "0" + num.ToString();
						}
					}
					else
					{
						bool flag8 = num >= 9 && num <= 98;
						if (!flag8)
						{
							MessageBox.ResponseScript(this, "layer.msg('子节点数量已满！')");
							return;
						}
						text += 1.ToString();
						this.model_msgcate.id = this.Id + num.ToString();
					}
					this.model_msgcate.pId = this.Id;
					this.model_msgcate.color = this.txtMid_bgcolor.Value.Trim();
					this.model_msgcate.icon = this.texticon.Text.Trim();
					this.model_msgcate.isShow = new int?(int.Parse(this.cbshow.SelectedValue));
					this.model_msgcate.name = this.txtcateName.Text.Trim();
					this.model_msgcate.pageUrl = this.Texturl.Text.Trim();
					this.model_msgcate.setting = this.textset.InnerText;
					this.model_msgcate.template = this.texttmp.InnerText;
					this.model_msgcate.msgPcUrl = this.msgpcurl.Value.Trim();
					this.model_msgcate.msgAppUrl = this.msgAppurl.Value.Trim();
					bool flag9 = this.bll_msgcate.Add(this.model_msgcate);
					if (flag9)
					{
						MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
					}
				}
				catch (Exception ex)
				{
					MessageBox.ResponseScript(this, "layer.msg('" + ex.StackTrace + "')");
				}
			}
			bool flag10 = this.Type == "Add";
			if (flag10)
			{
				this.model_msgcate = new ECB.PC.Model.xy_app_msg_cate();
				int num2 = int.Parse(this.bll_msgcate.GetMaxModuleId("0"));
				bool flag11 = num2 < 9;
				if (flag11)
				{
					bool flag12 = num2 == 0;
					if (flag12)
					{
						this.model_msgcate.id = this.Id + "01";
					}
					else
					{
						num2++;
						this.model_msgcate.id = this.Id + "0" + Convert.ToString(num2);
					}
				}
				else
				{
					bool flag13 = num2 >= 9 && num2 <= 98;
					if (!flag13)
					{
						MessageBox.ResponseScript(this, "layer.msg('顶节点数量已满！')");
						return;
					}
					num2++;
					this.model_msgcate.id = this.Id + Convert.ToString(num2);
				}
				this.model_msgcate.pId = "0";
				this.model_msgcate.color = this.txtMid_bgcolor.Value.Trim();
				this.model_msgcate.icon = this.texticon.Text.Trim();
				this.model_msgcate.isShow = new int?(int.Parse(this.cbshow.SelectedValue));
				this.model_msgcate.name = this.txtcateName.Text.Trim();
				this.model_msgcate.pageUrl = this.Texturl.Text.Trim();
				this.model_msgcate.setting = this.textset.InnerText;
				this.model_msgcate.template = this.texttmp.InnerText;
				this.model_msgcate.msgPcUrl = this.msgpcurl.Value.Trim();
				this.model_msgcate.msgAppUrl = this.msgAppurl.Value.Trim();
				bool flag14 = this.bll_msgcate.Add(this.model_msgcate);
				if (flag14)
				{
					MessageBox.ResponseScript(this, "showMessage('true','添加成功！',1)");
				}
			}
		}

		// Token: 0x0400091D RID: 2333
		private ECB.PC.Model.xy_app_msg_cate model_msgcate = new ECB.PC.Model.xy_app_msg_cate();

		// Token: 0x0400091E RID: 2334
		private ECB.PC.BLL.xy_app_msg_cate bll_msgcate = new ECB.PC.BLL.xy_app_msg_cate();

		// Token: 0x0400091F RID: 2335
		private string Id = string.Empty;

		// Token: 0x04000920 RID: 2336
		private string Type = string.Empty;

		// Token: 0x04000921 RID: 2337
		protected HtmlForm form1;

		// Token: 0x04000922 RID: 2338
		protected HtmlTableRow trParent;

		// Token: 0x04000923 RID: 2339
		protected Label lblParentId;

		// Token: 0x04000924 RID: 2340
		protected TextBox txtcateName;

		// Token: 0x04000925 RID: 2341
		protected RequiredFieldValidator RequiredFieldValidator1;

		// Token: 0x04000926 RID: 2342
		protected HiddenField hid_tag;

		// Token: 0x04000927 RID: 2343
		protected HtmlTextArea texttmp;

		// Token: 0x04000928 RID: 2344
		protected TextBox texticon;

		// Token: 0x04000929 RID: 2345
		protected HtmlInputText txtMid_bgcolor;

		// Token: 0x0400092A RID: 2346
		protected TextBox Texturl;

		// Token: 0x0400092B RID: 2347
		protected HiddenField hidpcmsg;

		// Token: 0x0400092C RID: 2348
		protected HtmlInputText msgpcurl;

		// Token: 0x0400092D RID: 2349
		protected HiddenField hidAppmsg;

		// Token: 0x0400092E RID: 2350
		protected HtmlInputText msgAppurl;

		// Token: 0x0400092F RID: 2351
		protected CheckBoxList cbshow;

		// Token: 0x04000930 RID: 2352
		protected HtmlTextArea textset;

		// Token: 0x04000931 RID: 2353
		protected Button btnsubmit;

		// Token: 0x04000932 RID: 2354
		protected Button btncancel;
	}
}
