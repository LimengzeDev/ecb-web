using System;
using System.Linq;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace WeiXin.Web.weixin.account
{
	// Token: 0x02000005 RID: 5
	public class module_list_m : AdminCommonJC
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002DEC File Offset: 0x00000FEC
		protected void Page_Load(object sender, EventArgs e)
		{
			if (base.RoleLevel.Contains(1.ToString()))
			{
				return;
			}
			throw new Exception("只有超级管理员才有此权限!");
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002E1A File Offset: 0x0000101A
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002E23 File Offset: 0x00001023
		protected void btnReSort_Click(object sender, EventArgs e)
		{
			GetRecordByPageOrder.ExeSql(" update a set a.SortId =b.rank from aspnet_Modules_m a,(select  Row_Number() OVER (ORDER BY x.ModuleId  ) rank,x.ModuleId from aspnet_Modules_m x ) b where a.ModuleId=b.ModuleId and a.AppId='" + this.hid_AppId.Value + "'", null);
			MessageBox.Show(this, "重新计算排序成功！");
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002E54 File Offset: 0x00001054
		public string GetPlaceChar(int num)
		{
			StringBuilder stringBuilder = new StringBuilder("");
			for (int i = 1; i < num; i++)
			{
				stringBuilder.Append("&nbsp;&nbsp;");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002E8A File Offset: 0x0000108A
		protected void btnQuery_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000043 RID: 67
		protected HtmlForm form1;

		// Token: 0x04000044 RID: 68
		protected Panel pnlButtons;

		// Token: 0x04000045 RID: 69
		protected HiddenField hidIsUpdate;

		// Token: 0x04000046 RID: 70
		protected Button btnQuery;

		// Token: 0x04000047 RID: 71
		protected HiddenField hid_AppId;

		// Token: 0x04000048 RID: 72
		protected HiddenField hid_AppName;
	}
}
