using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Drawing.Printing
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class PaperSize
	{
		// Token: 0x0600074C RID: 1868 RVA: 0x0001DDA3 File Offset: 0x0001BFA3
		public PaperSize()
		{
			this.kind = PaperKind.Custom;
			this.name = string.Empty;
			this.createdByDefaultConstructor = true;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0001DDC4 File Offset: 0x0001BFC4
		internal PaperSize(PaperKind kind, string name, int width, int height)
		{
			this.kind = kind;
			this.name = name;
			this.width = width;
			this.height = height;
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0001DDE9 File Offset: 0x0001BFE9
		public PaperSize(string name, int width, int height)
		{
			this.kind = PaperKind.Custom;
			this.name = name;
			this.width = width;
			this.height = height;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0001DE0D File Offset: 0x0001C00D
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x0001DE15 File Offset: 0x0001C015
		public int Height
		{
			get
			{
				return this.height;
			}
			set
			{
				if (this.kind != PaperKind.Custom && !this.createdByDefaultConstructor)
				{
					throw new ArgumentException(SR.GetString("PSizeNotCustom"));
				}
				this.height = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0001DE3E File Offset: 0x0001C03E
		public PaperKind Kind
		{
			get
			{
				if (this.kind <= PaperKind.PrcEnvelopeNumber10Rotated && this.kind != (PaperKind)48 && this.kind != (PaperKind)49)
				{
					return this.kind;
				}
				return PaperKind.Custom;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0001DE66 File Offset: 0x0001C066
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x0001DE6E File Offset: 0x0001C06E
		public string PaperName
		{
			get
			{
				return this.name;
			}
			set
			{
				if (this.kind != PaperKind.Custom && !this.createdByDefaultConstructor)
				{
					throw new ArgumentException(SR.GetString("PSizeNotCustom"));
				}
				this.name = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x0001DE97 File Offset: 0x0001C097
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x0001DE9F File Offset: 0x0001C09F
		public int RawKind
		{
			get
			{
				return (int)this.kind;
			}
			set
			{
				this.kind = (PaperKind)value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001DEA8 File Offset: 0x0001C0A8
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x0001DEB0 File Offset: 0x0001C0B0
		public int Width
		{
			get
			{
				return this.width;
			}
			set
			{
				if (this.kind != PaperKind.Custom && !this.createdByDefaultConstructor)
				{
					throw new ArgumentException(SR.GetString("PSizeNotCustom"));
				}
				this.width = value;
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x0001DEDC File Offset: 0x0001C0DC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[PaperSize ",
				this.PaperName,
				" Kind=",
				TypeDescriptor.GetConverter(typeof(PaperKind)).ConvertToString((int)this.Kind),
				" Height=",
				this.Height.ToString(CultureInfo.InvariantCulture),
				" Width=",
				this.Width.ToString(CultureInfo.InvariantCulture),
				"]"
			});
		}

		// Token: 0x0400069E RID: 1694
		private PaperKind kind;

		// Token: 0x0400069F RID: 1695
		private string name;

		// Token: 0x040006A0 RID: 1696
		private int width;

		// Token: 0x040006A1 RID: 1697
		private int height;

		// Token: 0x040006A2 RID: 1698
		private bool createdByDefaultConstructor;
	}
}
