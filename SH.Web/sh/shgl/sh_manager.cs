using System;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using YunEdu.Authority;
using YunEdu.Common;

namespace SH.Web.sh.shgl
{
	// Token: 0x0200000C RID: 12
	public class sh_manager : AdminCommonJC
	{
		// Token: 0x0600003B RID: 59 RVA: 0x0000A5F0 File Offset: 0x000087F0
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!base.IsPostBack)
			{
				CodeTable.BindDropDownList(this.ddlBuildingCharacter, typeof(SHEnum.BuildingCharacter));
				CodeTable.BindDropDownList(this.ddlRoomCharacter, typeof(SHEnum.RoomCharacter));
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000A636 File Offset: 0x00008836
		protected override void OnLoadComplete(EventArgs e)
		{
			base.InitControlAuthority(this);
		}

		// Token: 0x0400002F RID: 47
		protected HtmlForm form1;

		// Token: 0x04000030 RID: 48
		protected FileUpload fufile;

		// Token: 0x04000031 RID: 49
		protected TextBox txtBuildingName;

		// Token: 0x04000032 RID: 50
		protected DropDownList ddlBuildingCharacter;

		// Token: 0x04000033 RID: 51
		protected HiddenField hidBuildingId;

		// Token: 0x04000034 RID: 52
		protected Label lblBuildingName1;

		// Token: 0x04000035 RID: 53
		protected TextBox txtFloorName;

		// Token: 0x04000036 RID: 54
		protected HiddenField hidFloorId;

		// Token: 0x04000037 RID: 55
		protected Label lblBuildingName2;

		// Token: 0x04000038 RID: 56
		protected Label lblFloorName;

		// Token: 0x04000039 RID: 57
		protected TextBox txtRoomName;

		// Token: 0x0400003A RID: 58
		protected DropDownList ddlRoomCharacter;

		// Token: 0x0400003B RID: 59
		protected HiddenField hidUsers;

		// Token: 0x0400003C RID: 60
		protected HiddenField hidRoomId;
	}
}
