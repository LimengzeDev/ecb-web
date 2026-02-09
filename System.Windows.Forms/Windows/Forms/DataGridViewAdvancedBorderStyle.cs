using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000180 RID: 384
	public sealed class DataGridViewAdvancedBorderStyle : ICloneable
	{
		// Token: 0x06001957 RID: 6487 RVA: 0x0007E2CF File Offset: 0x0007C4CF
		public DataGridViewAdvancedBorderStyle() : this(null, DataGridViewAdvancedCellBorderStyle.NotSet, DataGridViewAdvancedCellBorderStyle.NotSet, DataGridViewAdvancedCellBorderStyle.NotSet)
		{
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0007E2DB File Offset: 0x0007C4DB
		internal DataGridViewAdvancedBorderStyle(DataGridView owner) : this(owner, DataGridViewAdvancedCellBorderStyle.NotSet, DataGridViewAdvancedCellBorderStyle.NotSet, DataGridViewAdvancedCellBorderStyle.NotSet)
		{
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x0007E2E8 File Offset: 0x0007C4E8
		internal DataGridViewAdvancedBorderStyle(DataGridView owner, DataGridViewAdvancedCellBorderStyle banned1, DataGridViewAdvancedCellBorderStyle banned2, DataGridViewAdvancedCellBorderStyle banned3)
		{
			this.owner = owner;
			this.banned1 = banned1;
			this.banned2 = banned2;
			this.banned3 = banned3;
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x0600195A RID: 6490 RVA: 0x0007E33B File Offset: 0x0007C53B
		// (set) Token: 0x0600195B RID: 6491 RVA: 0x0007E350 File Offset: 0x0007C550
		public DataGridViewAdvancedCellBorderStyle All
		{
			get
			{
				if (!this.all)
				{
					return DataGridViewAdvancedCellBorderStyle.NotSet;
				}
				return this.top;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAdvancedCellBorderStyle));
				}
				if (value == DataGridViewAdvancedCellBorderStyle.NotSet || value == this.banned1 || value == this.banned2 || value == this.banned3)
				{
					throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
					{
						"All"
					}));
				}
				if (!this.all || this.top != value)
				{
					this.all = true;
					this.bottom = value;
					this.right = value;
					this.left = value;
					this.top = value;
					if (this.owner != null)
					{
						this.owner.OnAdvancedBorderStyleChanged(this);
					}
				}
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x0600195C RID: 6492 RVA: 0x0007E40D File Offset: 0x0007C60D
		// (set) Token: 0x0600195D RID: 6493 RVA: 0x0007E424 File Offset: 0x0007C624
		public DataGridViewAdvancedCellBorderStyle Bottom
		{
			get
			{
				if (this.all)
				{
					return this.top;
				}
				return this.bottom;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAdvancedCellBorderStyle));
				}
				if (value == DataGridViewAdvancedCellBorderStyle.NotSet)
				{
					throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
					{
						"Bottom"
					}));
				}
				this.BottomInternal = value;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (set) Token: 0x0600195E RID: 6494 RVA: 0x0007E480 File Offset: 0x0007C680
		internal DataGridViewAdvancedCellBorderStyle BottomInternal
		{
			set
			{
				if ((this.all && this.top != value) || (!this.all && this.bottom != value))
				{
					if (this.all && this.right == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
					{
						this.right = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					this.all = false;
					this.bottom = value;
					if (this.owner != null)
					{
						this.owner.OnAdvancedBorderStyleChanged(this);
					}
				}
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x0600195F RID: 6495 RVA: 0x0007E4E9 File Offset: 0x0007C6E9
		// (set) Token: 0x06001960 RID: 6496 RVA: 0x0007E500 File Offset: 0x0007C700
		public DataGridViewAdvancedCellBorderStyle Left
		{
			get
			{
				if (this.all)
				{
					return this.top;
				}
				return this.left;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAdvancedCellBorderStyle));
				}
				if (value == DataGridViewAdvancedCellBorderStyle.NotSet)
				{
					throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
					{
						"Left"
					}));
				}
				this.LeftInternal = value;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (set) Token: 0x06001961 RID: 6497 RVA: 0x0007E55C File Offset: 0x0007C75C
		internal DataGridViewAdvancedCellBorderStyle LeftInternal
		{
			set
			{
				if ((this.all && this.top != value) || (!this.all && this.left != value))
				{
					if (this.owner != null && this.owner.RightToLeftInternal && (value == DataGridViewAdvancedCellBorderStyle.InsetDouble || value == DataGridViewAdvancedCellBorderStyle.OutsetDouble))
					{
						throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
						{
							"Left"
						}));
					}
					if (this.all)
					{
						if (this.right == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
						{
							this.right = DataGridViewAdvancedCellBorderStyle.Outset;
						}
						if (this.bottom == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
						{
							this.bottom = DataGridViewAdvancedCellBorderStyle.Outset;
						}
					}
					this.all = false;
					this.left = value;
					if (this.owner != null)
					{
						this.owner.OnAdvancedBorderStyleChanged(this);
					}
				}
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001962 RID: 6498 RVA: 0x0007E616 File Offset: 0x0007C816
		// (set) Token: 0x06001963 RID: 6499 RVA: 0x0007E630 File Offset: 0x0007C830
		public DataGridViewAdvancedCellBorderStyle Right
		{
			get
			{
				if (this.all)
				{
					return this.top;
				}
				return this.right;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAdvancedCellBorderStyle));
				}
				if (value == DataGridViewAdvancedCellBorderStyle.NotSet)
				{
					throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
					{
						"Right"
					}));
				}
				this.RightInternal = value;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (set) Token: 0x06001964 RID: 6500 RVA: 0x0007E68C File Offset: 0x0007C88C
		internal DataGridViewAdvancedCellBorderStyle RightInternal
		{
			set
			{
				if ((this.all && this.top != value) || (!this.all && this.right != value))
				{
					if (this.owner != null && !this.owner.RightToLeftInternal && (value == DataGridViewAdvancedCellBorderStyle.InsetDouble || value == DataGridViewAdvancedCellBorderStyle.OutsetDouble))
					{
						throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
						{
							"Right"
						}));
					}
					if (this.all && this.bottom == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
					{
						this.bottom = DataGridViewAdvancedCellBorderStyle.Outset;
					}
					this.all = false;
					this.right = value;
					if (this.owner != null)
					{
						this.owner.OnAdvancedBorderStyleChanged(this);
					}
				}
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001965 RID: 6501 RVA: 0x0007E730 File Offset: 0x0007C930
		// (set) Token: 0x06001966 RID: 6502 RVA: 0x0007E738 File Offset: 0x0007C938
		public DataGridViewAdvancedCellBorderStyle Top
		{
			get
			{
				return this.top;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 7))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(DataGridViewAdvancedCellBorderStyle));
				}
				if (value == DataGridViewAdvancedCellBorderStyle.NotSet)
				{
					throw new ArgumentException(SR.GetString("DataGridView_AdvancedCellBorderStyleInvalid", new object[]
					{
						"Top"
					}));
				}
				this.TopInternal = value;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (set) Token: 0x06001967 RID: 6503 RVA: 0x0007E794 File Offset: 0x0007C994
		internal DataGridViewAdvancedCellBorderStyle TopInternal
		{
			set
			{
				if ((this.all && this.top != value) || (!this.all && this.top != value))
				{
					if (this.all)
					{
						if (this.right == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
						{
							this.right = DataGridViewAdvancedCellBorderStyle.Outset;
						}
						if (this.bottom == DataGridViewAdvancedCellBorderStyle.OutsetDouble)
						{
							this.bottom = DataGridViewAdvancedCellBorderStyle.Outset;
						}
					}
					this.all = false;
					this.top = value;
					if (this.owner != null)
					{
						this.owner.OnAdvancedBorderStyleChanged(this);
					}
				}
			}
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x0007E810 File Offset: 0x0007CA10
		public override bool Equals(object other)
		{
			DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStyle = other as DataGridViewAdvancedBorderStyle;
			return dataGridViewAdvancedBorderStyle != null && (dataGridViewAdvancedBorderStyle.all == this.all && dataGridViewAdvancedBorderStyle.top == this.top && dataGridViewAdvancedBorderStyle.left == this.left && dataGridViewAdvancedBorderStyle.bottom == this.bottom) && dataGridViewAdvancedBorderStyle.right == this.right;
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x0007E871 File Offset: 0x0007CA71
		public override int GetHashCode()
		{
			return WindowsFormsUtils.GetCombinedHashCodes(new int[]
			{
				(int)this.top,
				(int)this.left,
				(int)this.bottom,
				(int)this.right
			});
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x0007E8A4 File Offset: 0x0007CAA4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"DataGridViewAdvancedBorderStyle { All=",
				this.All.ToString(),
				", Left=",
				this.Left.ToString(),
				", Right=",
				this.Right.ToString(),
				", Top=",
				this.Top.ToString(),
				", Bottom=",
				this.Bottom.ToString(),
				" }"
			});
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x0007E964 File Offset: 0x0007CB64
		object ICloneable.Clone()
		{
			return new DataGridViewAdvancedBorderStyle(this.owner, this.banned1, this.banned2, this.banned3)
			{
				all = this.all,
				top = this.top,
				right = this.right,
				bottom = this.bottom,
				left = this.left
			};
		}

		// Token: 0x04000B6E RID: 2926
		private DataGridView owner;

		// Token: 0x04000B6F RID: 2927
		private bool all = true;

		// Token: 0x04000B70 RID: 2928
		private DataGridViewAdvancedCellBorderStyle banned1;

		// Token: 0x04000B71 RID: 2929
		private DataGridViewAdvancedCellBorderStyle banned2;

		// Token: 0x04000B72 RID: 2930
		private DataGridViewAdvancedCellBorderStyle banned3;

		// Token: 0x04000B73 RID: 2931
		private DataGridViewAdvancedCellBorderStyle top = DataGridViewAdvancedCellBorderStyle.None;

		// Token: 0x04000B74 RID: 2932
		private DataGridViewAdvancedCellBorderStyle left = DataGridViewAdvancedCellBorderStyle.None;

		// Token: 0x04000B75 RID: 2933
		private DataGridViewAdvancedCellBorderStyle right = DataGridViewAdvancedCellBorderStyle.None;

		// Token: 0x04000B76 RID: 2934
		private DataGridViewAdvancedCellBorderStyle bottom = DataGridViewAdvancedCellBorderStyle.None;
	}
}
