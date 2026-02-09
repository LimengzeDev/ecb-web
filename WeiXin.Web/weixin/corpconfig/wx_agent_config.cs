using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using WeiXin.BLL;
using WeiXin.Model;
using YunEdu.Authority;
using YunEdu.Common;

namespace WeiXin.Web.weixin.corpconfig
{
	// Token: 0x02000017 RID: 23
	public class wx_agent_config : AdminCommonJC
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00006C40 File Offset: 0x00004E40
		protected void Page_Load(object sender, EventArgs e)
		{
			Guid.TryParse(base.Request.QueryString["configId"], out this._configId);
			Guid.TryParse(base.Request.QueryString["id"], out this._id);
			if (!base.IsPostBack)
			{
				this.ShowInfo();
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00006CA0 File Offset: 0x00004EA0
		private void ShowInfo()
		{
			if (this._id != Guid.Empty)
			{
				this.model_wx_agent = this.bll_wx_agent.GetModel(this._id);
				if (this.model_wx_agent != null)
				{
					this.txtAgentName.Text = this.model_wx_agent.AgentName;
					this.txtAgentId.Text = this.model_wx_agent.AgentId.ToString();
					this.txtSecret.Text = this.model_wx_agent.Secret;
					this.txtToken.Text = this.model_wx_agent.Token;
					this.txtEncodingAESKey.Text = this.model_wx_agent.EncodingAESKey;
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00006D58 File Offset: 0x00004F58
		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (this._configId == Guid.Empty)
			{
				MessageBox.ResponseScript(this, "showMessage('非法参数！')");
				return;
			}
			if (string.IsNullOrEmpty(this.txtAgentName.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "showMessage('请填写应用名称！')");
				return;
			}
			if (string.IsNullOrEmpty(this.txtAgentId.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "showMessage('请填写应用Id！')");
				return;
			}
			if (string.IsNullOrEmpty(this.txtSecret.Text.Trim()))
			{
				MessageBox.ResponseScript(this, "showMessage('请填写应用Secret！')");
				return;
			}
			int agentId = int.Parse(this.txtAgentId.Text.Trim());
			WeiXin.Model.wx_agent_config model = this.bll_wx_agent.GetModel(this._configId, agentId);
			if (model != null && !model.Id.Equals(this._id))
			{
				MessageBox.ResponseScript(this, "showMessage('该应用已经存在！')");
				return;
			}
			this.model_wx_agent = new WeiXin.Model.wx_agent_config();
			this.model_wx_agent.ConfigId = this._configId;
			this.model_wx_agent.AgentName = this.txtAgentName.Text.Trim();
			this.model_wx_agent.AgentId = agentId;
			this.model_wx_agent.Secret = this.txtSecret.Text.Trim();
			this.model_wx_agent.Token = this.txtToken.Text.Trim();
			this.model_wx_agent.EncodingAESKey = this.txtEncodingAESKey.Text.Trim();
			bool flag;
			if (this._id != Guid.Empty)
			{
				this.model_wx_agent.Id = this._id;
				flag = this.bll_wx_agent.Update(this.model_wx_agent);
			}
			else
			{
				flag = this.bll_wx_agent.Add(this.model_wx_agent);
			}
			if (flag)
			{
				MessageBox.ResponseScript(this, "showMessageAndClose('保存成功！')");
				return;
			}
			MessageBox.ResponseScript(this, "showMessage('保存失败！')");
		}

		// Token: 0x040000AC RID: 172
		private WeiXin.BLL.wx_agent_config bll_wx_agent = new WeiXin.BLL.wx_agent_config();

		// Token: 0x040000AD RID: 173
		private WeiXin.Model.wx_agent_config model_wx_agent = new WeiXin.Model.wx_agent_config();

		// Token: 0x040000AE RID: 174
		private Guid _configId = Guid.Empty;

		// Token: 0x040000AF RID: 175
		private Guid _id = Guid.Empty;

		// Token: 0x040000B0 RID: 176
		protected HtmlForm form1;

		// Token: 0x040000B1 RID: 177
		protected TextBox txtAgentName;

		// Token: 0x040000B2 RID: 178
		protected RequiredFieldValidator RequiredFieldValidator6;

		// Token: 0x040000B3 RID: 179
		protected TextBox txtAgentId;

		// Token: 0x040000B4 RID: 180
		protected RequiredFieldValidator RequiredFieldValidator4;

		// Token: 0x040000B5 RID: 181
		protected TextBox txtSecret;

		// Token: 0x040000B6 RID: 182
		protected RequiredFieldValidator RequiredFieldValidator3;

		// Token: 0x040000B7 RID: 183
		protected TextBox txtToken;

		// Token: 0x040000B8 RID: 184
		protected TextBox txtEncodingAESKey;

		// Token: 0x040000B9 RID: 185
		protected HiddenField hidAgentConfigId;

		// Token: 0x040000BA RID: 186
		protected Button btnSubmit;
	}
}
