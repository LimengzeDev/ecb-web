using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000003 RID: 3
	public class BrowserLevel
	{
		// Token: 0x0600000B RID: 11 RVA: 0x0000240C File Offset: 0x0000140C
		public BrowserLevel(int majorversion, double minorversion, bool requireWindows)
		{
			this.MajorVersion = majorversion;
			this.MinorVersion = minorversion;
			this.RequireWindows = requireWindows;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002434 File Offset: 0x00001434
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002448 File Offset: 0x00001448
		public int MajorVersion
		{
			get
			{
				return this._MajorVersion;
			}
			set
			{
				this._MajorVersion = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000245C File Offset: 0x0000145C
		// (set) Token: 0x0600000F RID: 15 RVA: 0x00002470 File Offset: 0x00001470
		public double MinorVersion
		{
			get
			{
				return this._MinorVersion;
			}
			set
			{
				this._MinorVersion = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002484 File Offset: 0x00001484
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002498 File Offset: 0x00001498
		public bool RequireWindows
		{
			get
			{
				return this._RequireWindows;
			}
			set
			{
				this._RequireWindows = value;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000024AC File Offset: 0x000014AC
		public static bool operator ==(BrowserLevel bl1, BrowserLevel bl2)
		{
			return bl1.MajorVersion == bl2.MajorVersion && bl1.MinorVersion == bl2.MinorVersion && bl1.RequireWindows == bl2.RequireWindows;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024E8 File Offset: 0x000014E8
		public override bool Equals(object obj)
		{
			return obj is BrowserLevel && (BrowserLevel)obj == this;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000250C File Offset: 0x0000150C
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002520 File Offset: 0x00001520
		public static bool operator !=(BrowserLevel bl1, BrowserLevel bl2)
		{
			return !(bl1 == bl2);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002538 File Offset: 0x00001538
		public static bool operator >(BrowserLevel bl1, BrowserLevel bl2)
		{
			return bl1.RequireWindows == bl2.RequireWindows && (bl1.MajorVersion > bl2.MajorVersion || (bl1.MajorVersion == bl2.MajorVersion && bl1.MinorVersion > bl2.MinorVersion));
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002584 File Offset: 0x00001584
		public static bool operator <(BrowserLevel bl1, BrowserLevel bl2)
		{
			return bl1.RequireWindows == bl2.RequireWindows && (bl1.MajorVersion < bl2.MajorVersion || (bl1.MajorVersion == bl2.MajorVersion && bl1.MinorVersion < bl2.MinorVersion));
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000025D0 File Offset: 0x000015D0
		public static bool operator >=(BrowserLevel bl1, BrowserLevel bl2)
		{
			return bl1 == bl2 || bl1 > bl2;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000025F0 File Offset: 0x000015F0
		public static bool operator <=(BrowserLevel bl1, BrowserLevel bl2)
		{
			return bl1 == bl2 || bl1 < bl2;
		}

		// Token: 0x04000002 RID: 2
		private int _MajorVersion;

		// Token: 0x04000003 RID: 3
		private double _MinorVersion;

		// Token: 0x04000004 RID: 4
		private bool _RequireWindows;
	}
}
