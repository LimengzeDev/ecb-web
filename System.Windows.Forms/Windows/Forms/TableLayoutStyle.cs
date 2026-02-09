using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000386 RID: 902
	[TypeConverter(typeof(TableLayoutSettings.StyleConverter))]
	public abstract class TableLayoutStyle
	{
		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x000FE6A0 File Offset: 0x000FC8A0
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x000FE6A8 File Offset: 0x000FC8A8
		[DefaultValue(SizeType.AutoSize)]
		public SizeType SizeType
		{
			get
			{
				return this._sizeType;
			}
			set
			{
				if (this._sizeType != value)
				{
					this._sizeType = value;
					if (this.Owner != null)
					{
						LayoutTransaction.DoLayout(this.Owner, this.Owner, PropertyNames.Style);
						Control control = this.Owner as Control;
						if (control != null)
						{
							control.Invalidate();
						}
					}
				}
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x000FE6F8 File Offset: 0x000FC8F8
		// (set) Token: 0x060038C2 RID: 14530 RVA: 0x000FE700 File Offset: 0x000FC900
		internal float Size
		{
			get
			{
				return this._size;
			}
			set
			{
				if (value < 0f)
				{
					throw new ArgumentOutOfRangeException("Size", SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"Size",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this._size != value)
				{
					this._size = value;
					if (this.Owner != null)
					{
						LayoutTransaction.DoLayout(this.Owner, this.Owner, PropertyNames.Style);
						Control control = this.Owner as Control;
						if (control != null)
						{
							control.Invalidate();
						}
					}
				}
			}
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000FE79B File Offset: 0x000FC99B
		private bool ShouldSerializeSize()
		{
			return this.SizeType > SizeType.AutoSize;
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060038C4 RID: 14532 RVA: 0x000FE7A6 File Offset: 0x000FC9A6
		// (set) Token: 0x060038C5 RID: 14533 RVA: 0x000FE7AE File Offset: 0x000FC9AE
		internal IArrangedElement Owner
		{
			get
			{
				return this._owner;
			}
			set
			{
				this._owner = value;
			}
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000FE7B7 File Offset: 0x000FC9B7
		internal void SetSize(float size)
		{
			this._size = size;
		}

		// Token: 0x04002278 RID: 8824
		private IArrangedElement _owner;

		// Token: 0x04002279 RID: 8825
		private SizeType _sizeType;

		// Token: 0x0400227A RID: 8826
		private float _size;
	}
}
