using System;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using YunEdu.Authority;
using YunEdu.SSO;

namespace YunEdu.Web.ThirdParty
{
	// Token: 0x02000233 RID: 563
	public class NengLongLogin : AdminCommonJC
	{
		// Token: 0x06001082 RID: 4226 RVA: 0x00151480 File Offset: 0x0014F680
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				string a;
				if (string.IsNullOrEmpty(base.Request.QueryString["type"]))
				{
					if (NengLongOAService.Exists(base.UserId))
					{
						string userName;
						string passWord;
						NengLongOAService.GetModel(base.UserId, out userName, out passWord);
						NengLongOAService.ResponseModel responseModel = NengLongOAService.Login(userName, passWord);
						if (responseModel.isLogin)
						{
							NengLongOAService.BindUser(base.UserId, userName, passWord);
							string url = NengLongOAService.Domain + responseModel.redirectUrl;
							base.Response.Redirect(url);
							base.Response.End();
							return;
						}
					}
				}
				else if ((a = base.Request.QueryString["type"]) != null)
				{
					if (!(a == "bd"))
					{
						return;
					}
					this.BangDing();
				}
			}
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00151548 File Offset: 0x0014F748
		private void BangDing()
		{
			string userName = base.Request.Form["logonId"];
			string passWord = base.Request.Form["logonPwd"];
			NengLongLogin.OperateResult operateResult = new NengLongLogin.OperateResult();
			NengLongOAService.ResponseModel responseModel = NengLongOAService.Login(userName, passWord);
			if (responseModel.isLogin)
			{
				NengLongOAService.BindUser(base.UserId, userName, passWord);
				string returnUrl = NengLongOAService.Domain + responseModel.redirectUrl;
				operateResult.status = true;
				operateResult.returnUrl = returnUrl;
			}
			else
			{
				operateResult.status = false;
				operateResult.message = responseModel.resultMsg;
			}
			base.Response.Write(JsonConvert.SerializeObject(operateResult));
			base.Response.End();
		}

		// Token: 0x04002019 RID: 8217
		protected Panel Panel1;

		// Token: 0x02000234 RID: 564
		public class OperateResult
		{
			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06001085 RID: 4229 RVA: 0x001515FE File Offset: 0x0014F7FE
			// (set) Token: 0x06001086 RID: 4230 RVA: 0x00151606 File Offset: 0x0014F806
			public bool status { get; set; }

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06001087 RID: 4231 RVA: 0x0015160F File Offset: 0x0014F80F
			// (set) Token: 0x06001088 RID: 4232 RVA: 0x00151617 File Offset: 0x0014F817
			public string returnUrl { get; set; }

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x06001089 RID: 4233 RVA: 0x00151620 File Offset: 0x0014F820
			// (set) Token: 0x0600108A RID: 4234 RVA: 0x00151628 File Offset: 0x0014F828
			public string message { get; set; }
		}
	}
}
