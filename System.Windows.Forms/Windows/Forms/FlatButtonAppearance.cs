using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000243 RID: 579
	[TypeConverter(typeof(FlatButtonAppearanceConverter))]
	public class FlatButtonAppearance
	{
		// Token: 0x0600225D RID: 8797 RVA: 0x000A76E0 File Offset: 0x000A58E0
		internal FlatButtonAppearance(ButtonBase owner)
		{
			this.owner = owner;
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x0600225E RID: 8798 RVA: 0x000A772D File Offset: 0x000A592D
		// (set) Token: 0x0600225F RID: 8799 RVA: 0x000A7738 File Offset: 0x000A5938
		[Browsable(true)]
		[ApplicableToButton]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonBorderSizeDescr")]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(1)]
		public int BorderSize
		{
			get
			{
				return this.borderSize;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("BorderSize", value, SR.GetString("InvalidLowBoundArgumentEx", new object[]
					{
						"BorderSize",
						value.ToString(CultureInfo.CurrentCulture),
						0.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.borderSize != value)
				{
					this.borderSize = value;
					if (this.owner != null && this.owner.ParentInternal != null)
					{
						LayoutTransaction.DoLayoutIf(this.owner.AutoSize, this.owner.ParentInternal, this.owner, PropertyNames.FlatAppearanceBorderSize);
					}
					this.owner.Invalidate();
				}
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06002260 RID: 8800 RVA: 0x000A77E8 File Offset: 0x000A59E8
		// (set) Token: 0x06002261 RID: 8801 RVA: 0x000A77F0 File Offset: 0x000A59F0
		[Browsable(true)]
		[ApplicableToButton]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonBorderColorDescr")]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(typeof(Color), "")]
		public Color BorderColor
		{
			get
			{
				return this.borderColor;
			}
			set
			{
				if (value.Equals(Color.Transparent))
				{
					throw new NotSupportedException(SR.GetString("ButtonFlatAppearanceInvalidBorderColor"));
				}
				if (this.borderColor != value)
				{
					this.borderColor = value;
					this.owner.Invalidate();
				}
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002262 RID: 8802 RVA: 0x000A7846 File Offset: 0x000A5A46
		// (set) Token: 0x06002263 RID: 8803 RVA: 0x000A784E File Offset: 0x000A5A4E
		[Browsable(true)]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonCheckedBackColorDescr")]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(typeof(Color), "")]
		public Color CheckedBackColor
		{
			get
			{
				return this.checkedBackColor;
			}
			set
			{
				if (this.checkedBackColor != value)
				{
					this.checkedBackColor = value;
					this.owner.Invalidate();
				}
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06002264 RID: 8804 RVA: 0x000A7870 File Offset: 0x000A5A70
		// (set) Token: 0x06002265 RID: 8805 RVA: 0x000A7878 File Offset: 0x000A5A78
		[Browsable(true)]
		[ApplicableToButton]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonMouseDownBackColorDescr")]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(typeof(Color), "")]
		public Color MouseDownBackColor
		{
			get
			{
				return this.mouseDownBackColor;
			}
			set
			{
				if (this.mouseDownBackColor != value)
				{
					this.mouseDownBackColor = value;
					this.owner.Invalidate();
				}
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002266 RID: 8806 RVA: 0x000A789A File Offset: 0x000A5A9A
		// (set) Token: 0x06002267 RID: 8807 RVA: 0x000A78A2 File Offset: 0x000A5AA2
		[Browsable(true)]
		[ApplicableToButton]
		[NotifyParentProperty(true)]
		[SRCategory("CatAppearance")]
		[SRDescription("ButtonMouseOverBackColorDescr")]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DefaultValue(typeof(Color), "")]
		public Color MouseOverBackColor
		{
			get
			{
				return this.mouseOverBackColor;
			}
			set
			{
				if (this.mouseOverBackColor != value)
				{
					this.mouseOverBackColor = value;
					this.owner.Invalidate();
				}
			}
		}

		// Token: 0x04000EEF RID: 3823
		private ButtonBase owner;

		// Token: 0x04000EF0 RID: 3824
		private int borderSize = 1;

		// Token: 0x04000EF1 RID: 3825
		private Color borderColor = Color.Empty;

		// Token: 0x04000EF2 RID: 3826
		private Color checkedBackColor = Color.Empty;

		// Token: 0x04000EF3 RID: 3827
		private Color mouseDownBackColor = Color.Empty;

		// Token: 0x04000EF4 RID: 3828
		private Color mouseOverBackColor = Color.Empty;
	}
}
