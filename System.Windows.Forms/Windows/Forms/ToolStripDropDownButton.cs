using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003AF RID: 943
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
	public class ToolStripDropDownButton : ToolStripDropDownItem
	{
		// Token: 0x06003DF8 RID: 15864 RVA: 0x0010E08E File Offset: 0x0010C28E
		public ToolStripDropDownButton()
		{
			this.Initialize();
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x0010E0A3 File Offset: 0x0010C2A3
		public ToolStripDropDownButton(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		// Token: 0x06003DFA RID: 15866 RVA: 0x0010E0BB File Offset: 0x0010C2BB
		public ToolStripDropDownButton(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06003DFB RID: 15867 RVA: 0x0010E0D3 File Offset: 0x0010C2D3
		public ToolStripDropDownButton(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06003DFC RID: 15868 RVA: 0x0010E0EB File Offset: 0x0010C2EB
		public ToolStripDropDownButton(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x0010E103 File Offset: 0x0010C303
		public ToolStripDropDownButton(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x0010E11D File Offset: 0x0010C31D
		public ToolStripDropDownButton(string text, Image image, params ToolStripItem[] dropDownItems) : base(text, image, dropDownItems)
		{
			this.Initialize();
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x0010E135 File Offset: 0x0010C335
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			if (AccessibilityImprovements.Level1)
			{
				return new ToolStripDropDownButton.ToolStripDropDownButtonAccessibleObject(this);
			}
			return base.CreateAccessibilityInstance();
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06003E00 RID: 15872 RVA: 0x0010A720 File Offset: 0x00108920
		// (set) Token: 0x06003E01 RID: 15873 RVA: 0x0010A728 File Offset: 0x00108928
		[DefaultValue(true)]
		public new bool AutoToolTip
		{
			get
			{
				return base.AutoToolTip;
			}
			set
			{
				base.AutoToolTip = value;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06003E02 RID: 15874 RVA: 0x0000E244 File Offset: 0x0000C444
		protected override bool DefaultAutoToolTip
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06003E03 RID: 15875 RVA: 0x0010E14B File Offset: 0x0010C34B
		// (set) Token: 0x06003E04 RID: 15876 RVA: 0x0010E153 File Offset: 0x0010C353
		[DefaultValue(true)]
		[SRDescription("ToolStripDropDownButtonShowDropDownArrowDescr")]
		[SRCategory("CatAppearance")]
		public bool ShowDropDownArrow
		{
			get
			{
				return this.showDropDownArrow;
			}
			set
			{
				if (this.showDropDownArrow != value)
				{
					this.showDropDownArrow = value;
					base.InvalidateItemLayout(PropertyNames.ShowDropDownArrow);
				}
			}
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x0010E170 File Offset: 0x0010C370
		internal override ToolStripItemInternalLayout CreateInternalLayout()
		{
			return new ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout(this);
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x0010E178 File Offset: 0x0010C378
		protected override ToolStripDropDown CreateDefaultDropDown()
		{
			return new ToolStripDropDownMenu(this, true);
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x0010E181 File Offset: 0x0010C381
		private void Initialize()
		{
			base.SupportsSpaceKey = true;
		}

		// Token: 0x06003E08 RID: 15880 RVA: 0x0010E18C File Offset: 0x0010C38C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (Control.ModifierKeys != Keys.Alt && e.Button == MouseButtons.Left)
			{
				if (base.DropDown.Visible)
				{
					ToolStripManager.ModalMenuFilter.CloseActiveDropDown(base.DropDown, ToolStripDropDownCloseReason.AppClicked);
				}
				else
				{
					this.openMouseId = ((base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId());
					base.ShowDropDown(true);
				}
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x0010E1F8 File Offset: 0x0010C3F8
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (Control.ModifierKeys != Keys.Alt && e.Button == MouseButtons.Left)
			{
				byte b = (base.ParentInternal == null) ? 0 : base.ParentInternal.GetMouseId();
				if (b != this.openMouseId)
				{
					this.openMouseId = 0;
					ToolStripManager.ModalMenuFilter.CloseActiveDropDown(base.DropDown, ToolStripDropDownCloseReason.AppClicked);
					base.Select();
				}
			}
			base.OnMouseUp(e);
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x0010E25E File Offset: 0x0010C45E
		protected override void OnMouseLeave(EventArgs e)
		{
			this.openMouseId = 0;
			base.OnMouseLeave(e);
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x0010E270 File Offset: 0x0010C470
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				Graphics graphics = e.Graphics;
				renderer.DrawDropDownButtonBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(graphics, this, base.InternalLayout.ImageRectangle));
				}
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
				{
					renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(graphics, this, this.Text, base.InternalLayout.TextRectangle, this.ForeColor, this.Font, base.InternalLayout.TextFormat));
				}
				if (this.ShowDropDownArrow)
				{
					ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout toolStripDropDownButtonInternalLayout = base.InternalLayout as ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout;
					Rectangle arrowRectangle = (toolStripDropDownButtonInternalLayout != null) ? toolStripDropDownButtonInternalLayout.DropDownArrowRect : Rectangle.Empty;
					Color arrowColor;
					if (this.Selected && !this.Pressed && AccessibilityImprovements.Level2 && SystemInformation.HighContrast)
					{
						arrowColor = (this.Enabled ? SystemColors.HighlightText : SystemColors.ControlDark);
					}
					else
					{
						arrowColor = (this.Enabled ? SystemColors.ControlText : SystemColors.ControlDark);
					}
					renderer.DrawArrow(new ToolStripArrowRenderEventArgs(graphics, this, arrowRectangle, arrowColor, ArrowDirection.Down));
				}
			}
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x0010E38E File Offset: 0x0010C58E
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			if (this.HasDropDownItems)
			{
				base.Select();
				base.ShowDropDown();
				return true;
			}
			return false;
		}

		// Token: 0x040023E3 RID: 9187
		private bool showDropDownArrow = true;

		// Token: 0x040023E4 RID: 9188
		private byte openMouseId;

		// Token: 0x02000734 RID: 1844
		[ComVisible(true)]
		internal class ToolStripDropDownButtonAccessibleObject : ToolStripDropDownItemAccessibleObject
		{
			// Token: 0x0600611F RID: 24863 RVA: 0x0018DB25 File Offset: 0x0018BD25
			public ToolStripDropDownButtonAccessibleObject(ToolStripDropDownButton ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x06006120 RID: 24864 RVA: 0x0018DB35 File Offset: 0x0018BD35
			internal override object GetPropertyValue(int propertyID)
			{
				if (propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x04004175 RID: 16757
			private ToolStripDropDownButton ownerItem;
		}

		// Token: 0x02000735 RID: 1845
		internal class ToolStripDropDownButtonInternalLayout : ToolStripItemInternalLayout
		{
			// Token: 0x06006121 RID: 24865 RVA: 0x0018DB54 File Offset: 0x0018BD54
			public ToolStripDropDownButtonInternalLayout(ToolStripDropDownButton ownerItem) : base(ownerItem)
			{
				if (DpiHelper.EnableToolStripPerMonitorV2HighDpiImprovements)
				{
					ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize = DpiHelper.LogicalToDeviceUnits(ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSizeUnscaled, ownerItem.DeviceDpi);
					this.scaledDropDownArrowPadding = DpiHelper.LogicalToDeviceUnits(ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowPadding, ownerItem.DeviceDpi);
				}
				else if (DpiHelper.IsScalingRequired)
				{
					ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize = DpiHelper.LogicalToDeviceUnits(ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSizeUnscaled, 0);
					this.scaledDropDownArrowPadding = DpiHelper.LogicalToDeviceUnits(ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowPadding, 0);
				}
				this.ownerItem = ownerItem;
			}

			// Token: 0x06006122 RID: 24866 RVA: 0x0018DBE4 File Offset: 0x0018BDE4
			public override Size GetPreferredSize(Size constrainingSize)
			{
				Size preferredSize = base.GetPreferredSize(constrainingSize);
				if (this.ownerItem.ShowDropDownArrow)
				{
					if (this.ownerItem.TextDirection == ToolStripTextDirection.Horizontal)
					{
						preferredSize.Width += this.DropDownArrowRect.Width + this.scaledDropDownArrowPadding.Horizontal;
					}
					else
					{
						preferredSize.Height += this.DropDownArrowRect.Height + this.scaledDropDownArrowPadding.Vertical;
					}
				}
				return preferredSize;
			}

			// Token: 0x06006123 RID: 24867 RVA: 0x0018DC68 File Offset: 0x0018BE68
			protected override ToolStripItemInternalLayout.ToolStripItemLayoutOptions CommonLayoutOptions()
			{
				ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions = base.CommonLayoutOptions();
				if (this.ownerItem.ShowDropDownArrow)
				{
					if (this.ownerItem.TextDirection == ToolStripTextDirection.Horizontal)
					{
						int num = ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize.Width + this.scaledDropDownArrowPadding.Horizontal;
						ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions2 = toolStripItemLayoutOptions;
						toolStripItemLayoutOptions2.client.Width = toolStripItemLayoutOptions2.client.Width - num;
						if (this.ownerItem.RightToLeft == RightToLeft.Yes)
						{
							toolStripItemLayoutOptions.client.Offset(num, 0);
							this.dropDownArrowRect = new Rectangle(this.scaledDropDownArrowPadding.Left, 0, ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize.Width, this.ownerItem.Bounds.Height);
						}
						else
						{
							this.dropDownArrowRect = new Rectangle(toolStripItemLayoutOptions.client.Right, 0, ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize.Width, this.ownerItem.Bounds.Height);
						}
					}
					else
					{
						int num2 = ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize.Height + this.scaledDropDownArrowPadding.Vertical;
						ToolStripItemInternalLayout.ToolStripItemLayoutOptions toolStripItemLayoutOptions3 = toolStripItemLayoutOptions;
						toolStripItemLayoutOptions3.client.Height = toolStripItemLayoutOptions3.client.Height - num2;
						this.dropDownArrowRect = new Rectangle(0, toolStripItemLayoutOptions.client.Bottom + this.scaledDropDownArrowPadding.Top, this.ownerItem.Bounds.Width - 1, ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSize.Height);
					}
				}
				return toolStripItemLayoutOptions;
			}

			// Token: 0x17001733 RID: 5939
			// (get) Token: 0x06006124 RID: 24868 RVA: 0x0018DDBE File Offset: 0x0018BFBE
			public Rectangle DropDownArrowRect
			{
				get
				{
					return this.dropDownArrowRect;
				}
			}

			// Token: 0x04004176 RID: 16758
			private ToolStripDropDownButton ownerItem;

			// Token: 0x04004177 RID: 16759
			private static readonly Size dropDownArrowSizeUnscaled = new Size(5, 3);

			// Token: 0x04004178 RID: 16760
			private static Size dropDownArrowSize = ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowSizeUnscaled;

			// Token: 0x04004179 RID: 16761
			private const int DROP_DOWN_ARROW_PADDING = 2;

			// Token: 0x0400417A RID: 16762
			private static Padding dropDownArrowPadding = new Padding(2);

			// Token: 0x0400417B RID: 16763
			private Padding scaledDropDownArrowPadding = ToolStripDropDownButton.ToolStripDropDownButtonInternalLayout.dropDownArrowPadding;

			// Token: 0x0400417C RID: 16764
			private Rectangle dropDownArrowRect = Rectangle.Empty;
		}
	}
}
