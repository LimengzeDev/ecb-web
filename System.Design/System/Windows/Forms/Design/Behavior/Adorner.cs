using System;
using System.Drawing;

namespace System.Windows.Forms.Design.Behavior
{
	// Token: 0x0200036F RID: 879
	public sealed class Adorner
	{
		// Token: 0x060023F9 RID: 9209 RVA: 0x000E04A1 File Offset: 0x000DE6A1
		public Adorner()
		{
			this.glyphs = new GlyphCollection();
			this.enabled = true;
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060023FA RID: 9210 RVA: 0x000E04BB File Offset: 0x000DE6BB
		// (set) Token: 0x060023FB RID: 9211 RVA: 0x000E04C3 File Offset: 0x000DE6C3
		public BehaviorService BehaviorService
		{
			get
			{
				return this.behaviorService;
			}
			set
			{
				this.behaviorService = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x000E04CC File Offset: 0x000DE6CC
		// (set) Token: 0x060023FD RID: 9213 RVA: 0x000E04D4 File Offset: 0x000DE6D4
		public bool Enabled
		{
			get
			{
				return this.EnabledInternal;
			}
			set
			{
				if (value != this.EnabledInternal)
				{
					this.EnabledInternal = value;
					this.Invalidate();
				}
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060023FE RID: 9214 RVA: 0x000E04EC File Offset: 0x000DE6EC
		// (set) Token: 0x060023FF RID: 9215 RVA: 0x000E04F4 File Offset: 0x000DE6F4
		internal bool EnabledInternal
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x000E04FD File Offset: 0x000DE6FD
		public GlyphCollection Glyphs
		{
			get
			{
				return this.glyphs;
			}
		}

		// Token: 0x06002401 RID: 9217 RVA: 0x000E0505 File Offset: 0x000DE705
		public void Invalidate()
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate();
			}
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x000E051A File Offset: 0x000DE71A
		public void Invalidate(Rectangle rectangle)
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate(rectangle);
			}
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x000E0530 File Offset: 0x000DE730
		public void Invalidate(Region region)
		{
			if (this.behaviorService != null)
			{
				this.behaviorService.Invalidate(region);
			}
		}

		// Token: 0x04001A46 RID: 6726
		private BehaviorService behaviorService;

		// Token: 0x04001A47 RID: 6727
		private GlyphCollection glyphs;

		// Token: 0x04001A48 RID: 6728
		private bool enabled;
	}
}
