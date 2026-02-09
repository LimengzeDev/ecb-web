using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace YunEdu.Web.Admin.Account
{
	// Token: 0x0200000F RID: 15
	public class module_list : AdminCommonJC
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00004A54 File Offset: 0x00002C54
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				this.hid_ColumnPath.Value = base.modelAreaUser.ColumnPath;
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004A98 File Offset: 0x00002C98
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004AA1 File Offset: 0x00002CA1
		protected void btnReSort_Click(object sender, EventArgs e)
		{
			GetRecordByPageOrder.ExeSql(" update a set a.SortId =b.rank from aspnet_Modules a,(select  Row_Number() OVER (ORDER BY x.ModuleId  ) rank,x.ModuleId from aspnet_Modules x ) b where a.ModuleId=b.ModuleId and a.AppId='" + this.hid_AppId.Value + "'", null);
			MessageBox.Show(this, "重新计算排序成功！");
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00004AD0 File Offset: 0x00002CD0
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000BE RID: 190
		protected HtmlForm form1;

		// Token: 0x040000BF RID: 191
		protected Panel pnlButtons;

		// Token: 0x040000C0 RID: 192
		protected HiddenField hidIsUpdate;

		// Token: 0x040000C1 RID: 193
		protected HiddenField hid_AppId;

		// Token: 0x040000C2 RID: 194
		protected HiddenField hid_ColumnId;

		// Token: 0x040000C3 RID: 195
		protected HiddenField hid_ColumnPath;
	}
}
