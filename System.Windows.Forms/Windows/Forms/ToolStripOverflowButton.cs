using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x020003DA RID: 986
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.None)]
	public class ToolStripOverflowButton : ToolStripDropDownButton
	{
		// Token: 0x06004175 RID: 16757 RVA: 0x0011A5B0 File Offset: 0x001187B0
		internal ToolStripOverflowButton(ToolStrip parentToolStrip)
		{
			if (!ToolStripOverflowButton.isScalingInitialized)
			{
				if (DpiHelper.IsScalingRequired)
				{
					ToolStripOverflowButton.maxWidth = DpiHelper.LogicalToDeviceUnitsX(16);
					ToolStripOverflowButton.maxHeight = DpiHelper.LogicalToDeviceUnitsY(16);
				}
				ToolStripOverflowButton.isScalingInitialized = true;
			}
			base.SupportsItemClick = false;
			this.parentToolStrip = parentToolStrip;
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x0011A5FD File Offset: 0x001187FD
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.HasDropDownItems)
			{
				base.DropDown.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x00011AA9 File Offset: 0x0000FCA9
		protected internal override Padding DefaultMargin
		{
			get
			{
				return Padding.Empty;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x0011A61C File Offset: 0x0011881C
		public override bool HasDropDownItems
		{
			get
			{
				return base.ParentInternal.OverflowItems.Count > 0;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06004179 RID: 16761 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool OppositeDropDownAlign
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x0011A631 File Offset: 0x00118831
		internal ToolStrip ParentToolStrip
		{
			get
			{
				return this.parentToolStrip;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x0010B4D4 File Offset: 0x001096D4
		// (set) Token: 0x0600417C RID: 16764 RVA: 0x0010B4DC File Offset: 0x001096DC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool RightToLeftAutoMirrorImage
		{
			get
			{
				return base.RightToLeftAutoMirrorImage;
			}
			set
			{
				base.RightToLeftAutoMirrorImage = value;
			}
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x0011A639 File Offset: 0x00118839
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripOverflowButton.ToolStripOverflowButtonAccessibleObject(this);
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x0011A641 File Offset: 0x00118841
		protected override ToolStripDropDown CreateDefaultDropDown()
		{
			return new ToolStripOverflow(this);
		}

		// Token: 0x0600417F RID: 16767 RVA: 0x0011A64C File Offset: 0x0011884C
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size sz = constrainingSize;
			if (base.ParentInternal != null)
			{
				if (base.ParentInternal.Orientation == Orientation.Horizontal)
				{
					sz.Width = Math.Min(constrainingSize.Width, ToolStripOverflowButton.maxWidth);
				}
				else
				{
					sz.Height = Math.Min(constrainingSize.Height, ToolStripOverflowButton.maxHeight);
				}
			}
			return sz + this.Padding.Size;
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x0011A6B8 File Offset: 0x001188B8
		protected internal override void SetBounds(Rectangle bounds)
		{
			if (base.ParentInternal != null && base.ParentInternal.LayoutEngine is ToolStripSplitStackLayout)
			{
				if (base.ParentInternal.Orientation == Orientation.Horizontal)
				{
					bounds.Height = base.ParentInternal.Height;
					bounds.Y = 0;
				}
				else
				{
					bounds.Width = base.ParentInternal.Width;
					bounds.X = 0;
				}
			}
			base.SetBounds(bounds);
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x0011A72C File Offset: 0x0011892C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.ParentInternal != null)
			{
				ToolStripRenderer renderer = base.ParentInternal.Renderer;
				renderer.DrawOverflowButtonBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
			}
		}

		// Token: 0x0400251A RID: 9498
		private ToolStrip parentToolStrip;

		// Token: 0x0400251B RID: 9499
		private static bool isScalingInitialized = false;

		// Token: 0x0400251C RID: 9500
		private const int MAX_WIDTH = 16;

		// Token: 0x0400251D RID: 9501
		private const int MAX_HEIGHT = 16;

		// Token: 0x0400251E RID: 9502
		private static int maxWidth = 16;

		// Token: 0x0400251F RID: 9503
		private static int maxHeight = 16;

		// Token: 0x02000740 RID: 1856
		internal class ToolStripOverflowButtonAccessibleObject : ToolStripDropDownItemAccessibleObject
		{
			// Token: 0x0600617D RID: 24957 RVA: 0x0018F47D File Offset: 0x0018D67D
			public ToolStripOverflowButtonAccessibleObject(ToolStripOverflowButton owner) : base(owner)
			{
			}

			// Token: 0x1700174D RID: 5965
			// (get) Token: 0x0600617E RID: 24958 RVA: 0x0018F488 File Offset: 0x0018D688
			// (set) Token: 0x0600617F RID: 24959 RVA: 0x0018DE89 File Offset: 0x0018C089
			public override string Name
			{
				get
				{
					string accessibleName = base.Owner.AccessibleName;
					if (accessibleName != null)
					{
						return accessibleName;
					}
					if (string.IsNullOrEmpty(this.stockName))
					{
						this.stockName = SR.GetString("ToolStripOptions");
					}
					return this.stockName;
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x06006180 RID: 24960 RVA: 0x0018F4C9 File Offset: 0x0018D6C9
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50011;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x04004198 RID: 16792
			private string stockName;
		}
	}
}
