using System;

namespace System.Drawing.Imaging
{
	// Token: 0x0200009D RID: 157
	public sealed class FrameDimension
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x00023BBE File Offset: 0x00021DBE
		public FrameDimension(Guid guid)
		{
			this.guid = guid;
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00023BCD File Offset: 0x00021DCD
		public Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00023BD5 File Offset: 0x00021DD5
		public static FrameDimension Time
		{
			get
			{
				return FrameDimension.time;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00023BDC File Offset: 0x00021DDC
		public static FrameDimension Resolution
		{
			get
			{
				return FrameDimension.resolution;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00023BE3 File Offset: 0x00021DE3
		public static FrameDimension Page
		{
			get
			{
				return FrameDimension.page;
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x00023BEC File Offset: 0x00021DEC
		public override bool Equals(object o)
		{
			FrameDimension frameDimension = o as FrameDimension;
			return frameDimension != null && this.guid == frameDimension.guid;
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x00023C16 File Offset: 0x00021E16
		public override int GetHashCode()
		{
			return this.guid.GetHashCode();
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00023C2C File Offset: 0x00021E2C
		public override string ToString()
		{
			if (this == FrameDimension.time)
			{
				return "Time";
			}
			if (this == FrameDimension.resolution)
			{
				return "Resolution";
			}
			if (this == FrameDimension.page)
			{
				return "Page";
			}
			return "[FrameDimension: " + this.guid + "]";
		}

		// Token: 0x040008A6 RID: 2214
		private static FrameDimension time = new FrameDimension(new Guid("{6aedbd6d-3fb5-418a-83a6-7f45229dc872}"));

		// Token: 0x040008A7 RID: 2215
		private static FrameDimension resolution = new FrameDimension(new Guid("{84236f7b-3bd3-428f-8dab-4ea1439ca315}"));

		// Token: 0x040008A8 RID: 2216
		private static FrameDimension page = new FrameDimension(new Guid("{7462dc86-6180-4c7e-8e3f-ee7333a7a483}"));

		// Token: 0x040008A9 RID: 2217
		private Guid guid;
	}
}
