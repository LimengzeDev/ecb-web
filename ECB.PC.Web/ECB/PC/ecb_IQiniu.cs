using System;
using ECB.PC.BLL;
using ECB.PC.Model;
using YunEdu.Authority;
using YunEdu.BLL;
using YunEdu.Common.DEncrypt;
using YunEdu.Model;

namespace ECB.PC.Web.ECB.PC
{
	// Token: 0x0200002E RID: 46
	public class ecb_IQiniu : AdminCommonJC
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00015EE4 File Offset: 0x000140E4
		protected void Page_Load(object sender, EventArgs e)
		{
			YunEdu.Model.JC_Config model = new YunEdu.BLL.JC_Config().GetModel(base.modelAreaUser.ColumnPath, DESEncrypt.Encrypt(base.Request.Url.Authority, "Xue@Yun%66"));
			bool flag = model != null;
			if (flag)
			{
				this.pcServiceApiUrl = model.ApiUrl;
				bool flag2 = !this.pcServiceApiUrl.Contains("http");
				if (flag2)
				{
					this.pcServiceApiUrl = "http://" + this.pcServiceApiUrl;
				}
			}
			ECB.PC.Model.ecb_config model2 = new ECB.PC.BLL.ecb_config().GetModel(base.modelAreaUser.ColumnPath);
			bool flag3 = model2 != null;
			if (flag3)
			{
				this.pcServiceDomain = model2.QiniuDomain;
			}
		}

		// Token: 0x04000290 RID: 656
		public string pcServiceApiUrl = "";

		// Token: 0x04000291 RID: 657
		public string pcServiceDomain = "";
	}
}
