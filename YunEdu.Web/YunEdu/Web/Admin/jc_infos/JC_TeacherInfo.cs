using System;
using System.Linq;
using System.Web.UI.HtmlControls;
using YunEdu.Authority;

namespace YunEdu.Web.Admin.jc_infos
{
	// Token: 0x0200019B RID: 411
	public class JC_TeacherInfo : AdminCommonJC
	{
		// Token: 0x06000BD2 RID: 3026 RVA: 0x001024C8 File Offset: 0x001006C8
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(6.ToString()))
			{
				base.Response.Redirect(string.Format("/Admin/teacher_infos/admin_userinfo_show.aspx?id={0}&myinfo=1", base.UserId));
				return;
			}
			throw new Exception("当前用户没有信息!");
		}

		// Token: 0x04001904 RID: 6404
		protected HtmlForm form1;
	}
}
