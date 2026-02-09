using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x02000010 RID: 16
	public class module_list_m : AdminCommonJC
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00004B10 File Offset: 0x00002D10
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004B3E File Offset: 0x00002D3E
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004B47 File Offset: 0x00002D47
		protected void btnReSort_Click(object sender, EventArgs e)
		{
			GetRecordByPageOrder.ExeSql(" update a set a.SortId =b.rank from aspnet_Modules_m a,(select  Row_Number() OVER (ORDER BY x.ModuleId  ) rank,x.ModuleId from aspnet_Modules_m x ) b where a.ModuleId=b.ModuleId and a.AppId='" + this.hid_AppId.Value + "'", null);
			MessageBox.Show(this, "重新计算排序成功！");
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004B78 File Offset: 0x00002D78
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004BAE File Offset: 0x00002DAE
		protected void btnQuery_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x040000C4 RID: 196
		protected HtmlForm form1;

		// Token: 0x040000C5 RID: 197
		protected Panel pnlButtons;

		// Token: 0x040000C6 RID: 198
		protected HiddenField hidIsUpdate;

		// Token: 0x040000C7 RID: 199
		protected Button btnQuery;

		// Token: 0x040000C8 RID: 200
		protected HiddenField hid_AppId;

		// Token: 0x040000C9 RID: 201
		protected HiddenField hid_AppName;
	}
}
