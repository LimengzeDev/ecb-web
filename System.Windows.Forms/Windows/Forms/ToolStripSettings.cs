using System;
using System.Configuration;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003F1 RID: 1009
	internal partial class ToolStripSettings : ApplicationSettingsBase
	{
		// Token: 0x060043ED RID: 17389 RVA: 0x001224B2 File Offset: 0x001206B2
		internal ToolStripSettings(string settingsKey) : base(settingsKey)
		{
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x060043F0 RID: 17392 RVA: 0x001224E0 File Offset: 0x001206E0
		// (set) Token: 0x060043F1 RID: 17393 RVA: 0x001224F2 File Offset: 0x001206F2
		[UserScopedSetting]
		public string ItemOrder
		{
			get
			{
				return this["ItemOrder"] as string;
			}
			set
			{
				this["ItemOrder"] = value;
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x060043F2 RID: 17394 RVA: 0x00122500 File Offset: 0x00120700
		// (set) Token: 0x060043F3 RID: 17395 RVA: 0x00122512 File Offset: 0x00120712
		[UserScopedSetting]
		public string Name
		{
			get
			{
				return this["Name"] as string;
			}
			set
			{
				this["Name"] = value;
			}
		}

		// Token: 0x1700110E RID: 4366
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x0012256A File Offset: 0x0012076A
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x0012257C File Offset: 0x0012077C
		[UserScopedSetting]
		public string ToolStripPanelName
		{
			get
			{
				return this["ToolStripPanelName"] as string;
			}
			set
			{
				this["ToolStripPanelName"] = value;
			}
		}

		// Token: 0x060043FC RID: 17404 RVA: 0x001225AF File Offset: 0x001207AF
		public override void Save()
		{
			this.IsDefault = false;
			base.Save();
		}
	}
}
