using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Drawing.Printing
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class PrinterResolution
	{
		// Token: 0x06000795 RID: 1941 RVA: 0x0001EA0E File Offset: 0x0001CC0E
		public PrinterResolution()
		{
			this.kind = PrinterResolutionKind.Custom;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0001EA1D File Offset: 0x0001CC1D
		internal PrinterResolution(PrinterResolutionKind kind, int x, int y)
		{
			this.kind = kind;
			this.x = x;
			this.y = y;
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0001EA3A File Offset: 0x0001CC3A
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0001EA42 File Offset: 0x0001CC42
		public PrinterResolutionKind Kind
		{
			get
			{
				return this.kind;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, -4, 0))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PrinterResolutionKind));
				}
				this.kind = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x0001EA72 File Offset: 0x0001CC72
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x0001EA7A File Offset: 0x0001CC7A
		public int X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x0001EA83 File Offset: 0x0001CC83
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x0001EA8B File Offset: 0x0001CC8B
		public int Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x0001EA94 File Offset: 0x0001CC94
		public override string ToString()
		{
			if (this.kind != PrinterResolutionKind.Custom)
			{
				return "[PrinterResolution " + TypeDescriptor.GetConverter(typeof(PrinterResolutionKind)).ConvertToString((int)this.Kind) + "]";
			}
			return string.Concat(new string[]
			{
				"[PrinterResolution X=",
				this.X.ToString(CultureInfo.InvariantCulture),
				" Y=",
				this.Y.ToString(CultureInfo.InvariantCulture),
				"]"
			});
		}

		// Token: 0x040006C9 RID: 1737
		private int x;

		// Token: 0x040006CA RID: 1738
		private int y;

		// Token: 0x040006CB RID: 1739
		private PrinterResolutionKind kind;
	}
}
