using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Automation;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003F5 RID: 1013
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.StatusStrip)]
	public class ToolStripStatusLabel : ToolStripLabel, IAutomationLiveRegion
	{
		// Token: 0x06004458 RID: 17496 RVA: 0x00124604 File Offset: 0x00122804
		public ToolStripStatusLabel()
		{
			this.Initialize();
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x00124628 File Offset: 0x00122828
		public ToolStripStatusLabel(string text) : base(text, null, false, null)
		{
			this.Initialize();
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x00124650 File Offset: 0x00122850
		public ToolStripStatusLabel(Image image) : base(null, image, false, null)
		{
			this.Initialize();
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x00124678 File Offset: 0x00122878
		public ToolStripStatusLabel(string text, Image image) : base(text, image, false, null)
		{
			this.Initialize();
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x001246A0 File Offset: 0x001228A0
		public ToolStripStatusLabel(string text, Image image, EventHandler onClick) : base(text, image, false, onClick, null)
		{
			this.Initialize();
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x001246C9 File Offset: 0x001228C9
		public ToolStripStatusLabel(string text, Image image, EventHandler onClick, string name) : base(text, image, false, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x001246F3 File Offset: 0x001228F3
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new ToolStripStatusLabel.ToolStripStatusLabelAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x00124709 File Offset: 0x00122909
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			return new ToolStripStatusLabel.ToolStripStatusLabelLayout(this);
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06004460 RID: 17504 RVA: 0x00124711 File Offset: 0x00122911
		// (set) Token: 0x06004461 RID: 17505 RVA: 0x00124719 File Offset: 0x00122919
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public new ToolStripItemAlignment Alignment
		{
			get
			{
				return base.Alignment;
			}
			set
			{
				base.Alignment = value;
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06004462 RID: 17506 RVA: 0x00124722 File Offset: 0x00122922
		// (set) Token: 0x06004463 RID: 17507 RVA: 0x0012472C File Offset: 0x0012292C
		[DefaultValue(Border3DStyle.Flat)]
		[SRDescription("ToolStripStatusLabelBorderStyleDescr")]
		[SRCategory("CatAppearance")]
		public Border3DStyle BorderStyle
		{
			get
			{
				return this.borderStyle;
			}
			set
			{
				if (!ClientUtils.IsEnumValid_NotSequential(value, (int)value, new int[]
				{
					8192,
					9,
					6,
					16394,
					5,
					4,
					1,
					10,
					8,
					2
				}))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Border3DStyle));
				}
				if (this.borderStyle != value)
				{
					this.borderStyle = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06004464 RID: 17508 RVA: 0x00124785 File Offset: 0x00122985
		// (set) Token: 0x06004465 RID: 17509 RVA: 0x0012478D File Offset: 0x0012298D
		[DefaultValue(ToolStripStatusLabelBorderSides.None)]
		[SRDescription("ToolStripStatusLabelBorderSidesDescr")]
		[SRCategory("CatAppearance")]
		public ToolStripStatusLabelBorderSides BorderSides
		{
			get
			{
				return this.borderSides;
			}
			set
			{
				if (this.borderSides != value)
				{
					this.borderSides = value;
					LayoutTransaction.DoLayout(base.Owner, this, PropertyNames.BorderStyle);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x001247B6 File Offset: 0x001229B6
		private void Initialize()
		{
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.scaledDefaultMargin = DpiHelper.LogicalToDeviceUnits(ToolStripStatusLabel.defaultMargin, 0);
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06004467 RID: 17511 RVA: 0x001247D0 File Offset: 0x001229D0
		protected internal override Padding DefaultMargin
		{
			get
			{
				return this.scaledDefaultMargin;
			}
		}

		// Token: 0x1700112B RID: 4395
		// (get) Token: 0x06004468 RID: 17512 RVA: 0x001247D8 File Offset: 0x001229D8
		// (set) Token: 0x06004469 RID: 17513 RVA: 0x001247E0 File Offset: 0x001229E0
		[DefaultValue(false)]
		[SRDescription("ToolStripStatusLabelSpringDescr")]
		[SRCategory("CatAppearance")]
		public bool Spring
		{
			get
			{
				return this.spring;
			}
			set
			{
				if (this.spring != value)
				{
					this.spring = value;
					if (base.ParentInternal != null)
					{
						LayoutTransaction.DoLayout(base.ParentInternal, this, PropertyNames.Spring);
					}
				}
			}
		}

		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x0600446A RID: 17514 RVA: 0x0012480B File Offset: 0x00122A0B
		// (set) Token: 0x0600446B RID: 17515 RVA: 0x00124813 File Offset: 0x00122A13
		[SRCategory("CatAccessibility")]
		[DefaultValue(AutomationLiveSetting.Off)]
		[SRDescription("LiveRegionAutomationLiveSettingDescr")]
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public AutomationLiveSetting LiveSetting
		{
			get
			{
				return this.liveSetting;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(AutomationLiveSetting));
				}
				this.liveSetting = value;
			}
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x00124842 File Offset: 0x00122A42
		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			if (AccessibilityImprovements.Level3 && this.LiveSetting != AutomationLiveSetting.Off)
			{
				base.AccessibilityObject.RaiseLiveRegionChanged();
			}
		}

		// Token: 0x0600446D RID: 17517 RVA: 0x00124866 File Offset: 0x00122A66
		public override Size GetPreferredSize(Size constrainingSize)
		{
			if (this.BorderSides != ToolStripStatusLabelBorderSides.None)
			{
				return base.GetPreferredSize(constrainingSize) + new Size(4, 4);
			}
			return base.GetPreferredSize(constrainingSize);
		}

		// Token: 0x0600446E RID: 17518 RVA: 0x0012488C File Offset: 0x00122A8C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				renderer.DrawToolStripStatusLabelBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this, base.InternalLayout.ImageRectangle));
				}
				base.PaintText(e.Graphics);
			}
		}

		// Token: 0x040025D0 RID: 9680
		private static readonly Padding defaultMargin = new Padding(0, 3, 0, 2);

		// Token: 0x040025D1 RID: 9681
		private Padding scaledDefaultMargin = ToolStripStatusLabel.defaultMargin;

		// Token: 0x040025D2 RID: 9682
		private Border3DStyle borderStyle = Border3DStyle.Flat;

		// Token: 0x040025D3 RID: 9683
		private ToolStripStatusLabelBorderSides borderSides;

		// Token: 0x040025D4 RID: 9684
		private bool spring;

		// Token: 0x040025D5 RID: 9685
		private AutomationLiveSetting liveSetting;

		// Token: 0x02000754 RID: 1876
		[ComVisible(true)]
		internal class ToolStripStatusLabelAccessibleObject : ToolStripLabel.ToolStripLabelAccessibleObject
		{
			// Token: 0x0600622D RID: 25133 RVA: 0x0019212A File Offset: 0x0019032A
			public ToolStripStatusLabelAccessibleObject(ToolStripStatusLabel ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x0600622E RID: 25134 RVA: 0x0019213A File Offset: 0x0019033A
			public override bool RaiseLiveRegionChanged()
			{
				return base.RaiseAutomationEvent(20024);
			}

			// Token: 0x0600622F RID: 25135 RVA: 0x00192147 File Offset: 0x00190347
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50020;
				}
				if (propertyID == 30135)
				{
					return this.ownerItem.LiveSetting;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x040041B5 RID: 16821
			private ToolStripStatusLabel ownerItem;
		}

		// Token: 0x02000755 RID: 1877
		private class ToolStripStatusLabelLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006230 RID: 25136 RVA: 0x0019217C File Offset: 0x0019037C
			public ToolStripStatusLabelLayout(ToolStripStatusLabel owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x06006231 RID: 25137 RVA: 0x0019218C File Offset: 0x0019038C
			protected override ToolStripItemInternalLayout.ToolStripItemLayoutOptions CommonLayoutOptions()
			{
				ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions = base.CommonLayoutOptions();
				toolStripItemLayoutOptions.borderSize = 0;
				return toolStripItemLayoutOptions;
			}

			// Token: 0x040041B6 RID: 16822
			private ToolStripStatusLabel owner;
		}
	}
}
