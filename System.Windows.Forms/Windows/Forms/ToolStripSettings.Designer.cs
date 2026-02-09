using System;
using System.Configuration;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x020003F1 RID: 1009
	internal partial class ToolStripSettings : ApplicationSettingsBase
	{
		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x060043EE RID: 17390 RVA: 0x001224BB File Offset: 0x001206BB
		// (set) Token: 0x060043EF RID: 17391 RVA: 0x001224CD File Offset: 0x001206CD
		[UserScopedSetting]
		[DefaultSettingValue("true")]
		public bool IsDefault
		{
			get
			{
				return (bool)this["IsDefault"];
			}
			set
			{
				this["IsDefault"] = value;
			}
		}

		// Token: 0x1700110C RID: 4364
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x00122520 File Offset: 0x00120720
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x00122532 File Offset: 0x00120732
		[UserScopedSetting]
		[DefaultSettingValue("0,0")]
		public Point Location
		{
			get
			{
				return (Point)this["Location"];
			}
			set
			{
				this["Location"] = value;
			}
		}

		// Token: 0x1700110D RID: 4365
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x00122545 File Offset: 0x00120745
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x00122557 File Offset: 0x00120757
		[UserScopedSetting]
		[DefaultSettingValue("0,0")]
		public Size Size
		{
			get
			{
				return (Size)this["Size"];
			}
			set
			{
				this["Size"] = value;
			}
		}

		// Token: 0x1700110F RID: 4367
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x0012258A File Offset: 0x0012078A
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x0012259C File Offset: 0x0012079C
		[UserScopedSetting]
		[DefaultSettingValue("true")]
		public bool Visible
		{
			get
			{
				return (bool)this["Visible"];
			}
			set
			{
				this["Visible"] = value;
			}
		}
	}
}
