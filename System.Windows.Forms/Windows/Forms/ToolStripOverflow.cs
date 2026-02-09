using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003D9 RID: 985
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class ToolStripOverflow : ToolStripDropDown, IArrangedElement, IComponent, IDisposable
	{
		// Token: 0x06004167 RID: 16743 RVA: 0x0011A44F File Offset: 0x0011864F
		public ToolStripOverflow(ToolStripItem parentItem) : base(parentItem)
		{
			if (parentItem == null)
			{
				throw new ArgumentNullException("parentItem");
			}
			this.ownerItem = (parentItem as ToolStripOverflowButton);
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06004168 RID: 16744 RVA: 0x0011A474 File Offset: 0x00118674
		protected internal override ToolStripItemCollection DisplayedItems
		{
			get
			{
				if (this.ParentToolStrip != null)
				{
					return this.ParentToolStrip.OverflowItems;
				}
				return new ToolStripItemCollection(null, false);
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06004169 RID: 16745 RVA: 0x0011A49E File Offset: 0x0011869E
		public override ToolStripItemCollection Items
		{
			get
			{
				return new ToolStripItemCollection(null, false, true);
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x0600416A RID: 16746 RVA: 0x0011A4A8 File Offset: 0x001186A8
		private ToolStrip ParentToolStrip
		{
			get
			{
				if (this.ownerItem != null)
				{
					return this.ownerItem.ParentToolStrip;
				}
				return null;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x0600416B RID: 16747 RVA: 0x0011A4BF File Offset: 0x001186BF
		ArrangedElementCollection IArrangedElement.Children
		{
			get
			{
				return this.DisplayedItems;
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x0600416C RID: 16748 RVA: 0x00033A29 File Offset: 0x00031C29
		IArrangedElement IArrangedElement.Container
		{
			get
			{
				return this.ParentInternal;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x00033A31 File Offset: 0x00031C31
		bool IArrangedElement.ParticipatesInLayout
		{
			get
			{
				return base.GetState(2);
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x0600416E RID: 16750 RVA: 0x00033A49 File Offset: 0x00031C49
		PropertyStore IArrangedElement.Properties
		{
			get
			{
				return base.Properties;
			}
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x00109ADB File Offset: 0x00107CDB
		void IArrangedElement.SetBounds(Rectangle bounds, BoundsSpecified specified)
		{
			this.SetBoundsCore(bounds.X, bounds.Y, bounds.Width, bounds.Height, specified);
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06004170 RID: 16752 RVA: 0x000A7944 File Offset: 0x000A5B44
		public override LayoutEngine LayoutEngine
		{
			get
			{
				return FlowLayout.Instance;
			}
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x0011A4C7 File Offset: 0x001186C7
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripOverflow.ToolStripOverflowAccessibleObject(this);
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x0011A4CF File Offset: 0x001186CF
		public override Size GetPreferredSize(Size constrainingSize)
		{
			constrainingSize.Width = 200;
			return base.GetPreferredSize(constrainingSize);
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x0011A4E4 File Offset: 0x001186E4
		protected override void OnLayout(LayoutEventArgs e)
		{
			if (this.ParentToolStrip != null && this.ParentToolStrip.IsInDesignMode)
			{
				if (FlowLayout.GetFlowDirection(this) != FlowDirection.TopDown)
				{
					FlowLayout.SetFlowDirection(this, FlowDirection.TopDown);
				}
				if (FlowLayout.GetWrapContents(this))
				{
					FlowLayout.SetWrapContents(this, false);
				}
			}
			else
			{
				if (FlowLayout.GetFlowDirection(this) != FlowDirection.LeftToRight)
				{
					FlowLayout.SetFlowDirection(this, FlowDirection.LeftToRight);
				}
				if (!FlowLayout.GetWrapContents(this))
				{
					FlowLayout.SetWrapContents(this, true);
				}
			}
			base.OnLayout(e);
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x0011A54C File Offset: 0x0011874C
		protected override void SetDisplayedItems()
		{
			Size size = Size.Empty;
			for (int i = 0; i < this.DisplayedItems.Count; i++)
			{
				ToolStripItem toolStripItem = this.DisplayedItems[i];
				if (((IArrangedElement)toolStripItem).ParticipatesInLayout)
				{
					base.HasVisibleItems = true;
					size = LayoutUtils.UnionSizes(size, toolStripItem.Bounds.Size);
				}
			}
			base.SetLargestItemSize(size);
		}

		// Token: 0x04002518 RID: 9496
		internal static readonly TraceSwitch PopupLayoutDebug;

		// Token: 0x04002519 RID: 9497
		private ToolStripOverflowButton ownerItem;

		// Token: 0x0200073F RID: 1855
		internal class ToolStripOverflowAccessibleObject : ToolStrip.ToolStripAccessibleObject
		{
			// Token: 0x0600617A RID: 24954 RVA: 0x00186FAC File Offset: 0x001851AC
			public ToolStripOverflowAccessibleObject(ToolStripOverflow owner) : base(owner)
			{
			}

			// Token: 0x0600617B RID: 24955 RVA: 0x0018F449 File Offset: 0x0018D649
			public override AccessibleObject GetChild(int index)
			{
				return ((ToolStripOverflow)base.Owner).DisplayedItems[index].AccessibilityObject;
			}

			// Token: 0x0600617C RID: 24956 RVA: 0x0018F466 File Offset: 0x0018D666
			public override int GetChildCount()
			{
				return ((ToolStripOverflow)base.Owner).DisplayedItems.Count;
			}
		}
	}
}
