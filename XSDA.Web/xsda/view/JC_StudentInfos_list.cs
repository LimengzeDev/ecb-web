using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common.DEncrypt;

namespace XSDA.Web.xsda.view
{
	// Token: 0x0200003A RID: 58
	public class JC_StudentInfos_list : AdminCommonJC
	{
		// Token: 0x0600016A RID: 362 RVA: 0x00016AA0 File Offset: 0x00014CA0
		protected void Page_Load(object sender, EventArgs e)
		{
			this._purl = DESEncrypt.Encrypt(base.Request.Url.PathAndQuery);
			string text = string.Concat(new string[]
			{
				"/xsda/view/xsda_view.aspx?t=",
				DESEncrypt.Decrypt(base.Request.QueryString["MenuId"]),
				"&purl=",
				this._purl,
				"&MenuId=",
				base.Request.QueryString["MenuId"],
				"&ctlId=hlViewDA&id="
			});
			if (base.RoleLevel.Contains(7.ToString()))
			{
				text += base.UserId;
				base.Response.Redirect(text);
				return;
			}
			if (base.RoleLevel.Contains(8.ToString()))
			{
				text += base.StudentId;
				base.Response.Redirect(text);
			}
		}

		// Token: 0x040002F3 RID: 755
		public string _purl = string.Empty;

		// Token: 0x040002F4 RID: 756
		protected HtmlForm form1;

		// Token: 0x040002F5 RID: 757
		protected HiddenField hidNodeName;

		// Token: 0x040002F6 RID: 758
		protected HiddenField hidNodeId;
	}
}
