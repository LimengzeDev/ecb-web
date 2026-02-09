using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000200 RID: 512
	public class DataGridViewRowHeightInfoNeededEventArgs : EventArgs
	{
		// Token: 0x06001F4D RID: 8013 RVA: 0x0009E52B File Offset: 0x0009C72B
		internal DataGridViewRowHeightInfoNeededEventArgs()
		{
			this.rowIndex = -1;
			this.height = -1;
			this.minimumHeight = -1;
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x0009E548 File Offset: 0x0009C748
		// (set) Token: 0x06001F4F RID: 8015 RVA: 0x0009E550 File Offset: 0x0009C750
		public int Height
		{
			get
			{
				return this.height;
			}
			set
			{
				if (value < this.minimumHeight)
				{
					value = this.minimumHeight;
				}
				if (value > 65536)
				{
					throw new ArgumentOutOfRangeException("Height", SR.GetString("InvalidHighBoundArgumentEx", new object[]
					{
						"Height",
						value.ToString(CultureInfo.CurrentCulture),
						65536.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.height = value;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x0009E5C4 File Offset: 0x0009C7C4
		// (set) Token: 0x06001F51 RID: 8017 RVA: 0x0009E5CC File Offset: 0x0009C7CC
		public int MinimumHeight
		{
			get
			{
				return this.minimumHeight;
			}
			set
			{
				if (value < 2)
				{
					throw new ArgumentOutOfRangeException("MinimumHeight", value, SR.GetString("DataGridViewBand_MinimumHeightSmallerThanOne", new object[]
					{
						2.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.height < value)
				{
					this.height = value;
				}
				this.minimumHeight = value;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0009E626 File Offset: 0x0009C826
		public int RowIndex
		{
			get
			{
				return this.rowIndex;
			}
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x0009E62E File Offset: 0x0009C82E
		internal void SetProperties(int rowIndex, int height, int minimumHeight)
		{
			this.rowIndex = rowIndex;
			this.height = height;
			this.minimumHeight = minimumHeight;
		}

		// Token: 0x04000D90 RID: 3472
		private int rowIndex;

		// Token: 0x04000D91 RID: 3473
		private int height;

		// Token: 0x04000D92 RID: 3474
		private int minimumHeight;
	}
}
