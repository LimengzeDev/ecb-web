using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms.Design;

namespace System.Windows.Forms
{
	// Token: 0x020003A5 RID: 933
	[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip)]
	public class ToolStripButton : ToolStripItem
	{
		// Token: 0x06003C16 RID: 15382 RVA: 0x0010A68B File Offset: 0x0010888B
		public ToolStripButton()
		{
			this.Initialize();
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x0010A6A1 File Offset: 0x001088A1
		public ToolStripButton(string text) : base(text, null, null)
		{
			this.Initialize();
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x0010A6BA File Offset: 0x001088BA
		public ToolStripButton(Image image) : base(null, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x0010A6D3 File Offset: 0x001088D3
		public ToolStripButton(string text, Image image) : base(text, image, null)
		{
			this.Initialize();
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x0010A6EC File Offset: 0x001088EC
		public ToolStripButton(string text, Image image, EventHandler onClick) : base(text, image, onClick)
		{
			this.Initialize();
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x0010A705 File Offset: 0x00108905
		public ToolStripButton(string text, Image image, EventHandler onClick, string name) : base(text, image, onClick, name)
		{
			this.Initialize();
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003C1C RID: 15388 RVA: 0x0010A720 File Offset: 0x00108920
		// (set) Token: 0x06003C1D RID: 15389 RVA: 0x0010A728 File Offset: 0x00108928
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

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003C1E RID: 15390 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool CanSelect
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003C1F RID: 15391 RVA: 0x0010A731 File Offset: 0x00108931
		// (set) Token: 0x06003C20 RID: 15392 RVA: 0x0010A739 File Offset: 0x00108939
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("ToolStripButtonCheckOnClickDescr")]
		public bool CheckOnClick
		{
			get
			{
				return this.checkOnClick;
			}
			set
			{
				this.checkOnClick = value;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003C21 RID: 15393 RVA: 0x0010A742 File Offset: 0x00108942
		// (set) Token: 0x06003C22 RID: 15394 RVA: 0x0010A74D File Offset: 0x0010894D
		[DefaultValue(false)]
		[SRCategory("CatAppearance")]
		[SRDescription("ToolStripButtonCheckedDescr")]
		public bool Checked
		{
			get
			{
				return this.checkState > CheckState.Unchecked;
			}
			set
			{
				if (value != this.Checked)
				{
					this.CheckState = (value ? CheckState.Checked : CheckState.Unchecked);
					base.InvokePaint();
				}
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003C23 RID: 15395 RVA: 0x0010A76B File Offset: 0x0010896B
		// (set) Token: 0x06003C24 RID: 15396 RVA: 0x0010A774 File Offset: 0x00108974
		[SRCategory("CatAppearance")]
		[DefaultValue(CheckState.Unchecked)]
		[SRDescription("CheckBoxCheckStateDescr")]
		public CheckState CheckState
		{
			get
			{
				return this.checkState;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(CheckState));
				}
				if (value != this.checkState)
				{
					this.checkState = value;
					base.Invalidate();
					this.OnCheckedChanged(EventArgs.Empty);
					this.OnCheckStateChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x140002F5 RID: 757
		// (add) Token: 0x06003C25 RID: 15397 RVA: 0x0010A7D3 File Offset: 0x001089D3
		// (remove) Token: 0x06003C26 RID: 15398 RVA: 0x0010A7E6 File Offset: 0x001089E6
		[SRDescription("CheckBoxOnCheckedChangedDescr")]
		public event EventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripButton.EventCheckedChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripButton.EventCheckedChanged, value);
			}
		}

		// Token: 0x140002F6 RID: 758
		// (add) Token: 0x06003C27 RID: 15399 RVA: 0x0010A7F9 File Offset: 0x001089F9
		// (remove) Token: 0x06003C28 RID: 15400 RVA: 0x0010A80C File Offset: 0x00108A0C
		[SRDescription("CheckBoxOnCheckStateChangedDescr")]
		public event EventHandler CheckStateChanged
		{
			add
			{
				base.Events.AddHandler(ToolStripButton.EventCheckStateChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(ToolStripButton.EventCheckStateChanged, value);
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003C29 RID: 15401 RVA: 0x0000E244 File Offset: 0x0000C444
		protected override bool DefaultAutoToolTip
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003C2A RID: 15402 RVA: 0x0010A81F File Offset: 0x00108A1F
		// (set) Token: 0x06003C2B RID: 15403 RVA: 0x0010A827 File Offset: 0x00108A27
		internal override int DeviceDpi
		{
			get
			{
				return base.DeviceDpi;
			}
			set
			{
				if (base.DeviceDpi != value)
				{
					base.DeviceDpi = value;
					this.standardButtonWidth = DpiHelper.LogicalToDeviceUnits(23, this.DeviceDpi);
				}
			}
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x0010A84C File Offset: 0x00108A4C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new ToolStripButton.ToolStripButtonAccessibleObject(this);
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x0010A854 File Offset: 0x00108A54
		public override Size GetPreferredSize(Size constrainingSize)
		{
			Size preferredSize = base.GetPreferredSize(constrainingSize);
			preferredSize.Width = Math.Max(preferredSize.Width, this.standardButtonWidth);
			return preferredSize;
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x0010A883 File Offset: 0x00108A83
		private void Initialize()
		{
			base.SupportsSpaceKey = true;
			if (DpiHelper.EnableToolStripHighDpiImprovements)
			{
				this.standardButtonWidth = DpiHelper.LogicalToDeviceUnitsX(23);
			}
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x0010A8A0 File Offset: 0x00108AA0
		protected virtual void OnCheckedChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripButton.EventCheckedChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x0010A8D0 File Offset: 0x00108AD0
		protected virtual void OnCheckStateChanged(EventArgs e)
		{
			base.AccessibilityNotifyClients(AccessibleEvents.StateChange);
			EventHandler eventHandler = (EventHandler)base.Events[ToolStripButton.EventCheckStateChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x0010A90C File Offset: 0x00108B0C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Owner != null)
			{
				ToolStripRenderer renderer = base.Renderer;
				renderer.DrawButtonBackground(new ToolStripItemRenderEventArgs(e.Graphics, this));
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Image) == ToolStripItemDisplayStyle.Image)
				{
					renderer.DrawItemImage(new ToolStripItemImageRenderEventArgs(e.Graphics, this, base.InternalLayout.ImageRectangle)
					{
						ShiftOnPress = true
					});
				}
				if ((this.DisplayStyle & ToolStripItemDisplayStyle.Text) == ToolStripItemDisplayStyle.Text)
				{
					renderer.DrawItemText(new ToolStripItemTextRenderEventArgs(e.Graphics, this, this.Text, base.InternalLayout.TextRectangle, this.ForeColor, this.Font, base.InternalLayout.TextFormat));
				}
			}
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x0010A9B3 File Offset: 0x00108BB3
		protected override void OnClick(EventArgs e)
		{
			if (this.checkOnClick)
			{
				this.Checked = !this.Checked;
			}
			base.OnClick(e);
		}

		// Token: 0x04002397 RID: 9111
		private CheckState checkState;

		// Token: 0x04002398 RID: 9112
		private bool checkOnClick;

		// Token: 0x04002399 RID: 9113
		private const int STANDARD_BUTTON_WIDTH = 23;

		// Token: 0x0400239A RID: 9114
		private int standardButtonWidth = 23;

		// Token: 0x0400239B RID: 9115
		private static readonly object EventCheckedChanged = new object();

		// Token: 0x0400239C RID: 9116
		private static readonly object EventCheckStateChanged = new object();

		// Token: 0x0200072F RID: 1839
		[ComVisible(true)]
		internal class ToolStripButtonAccessibleObject : ToolStripItem.ToolStripItemAccessibleObject
		{
			// Token: 0x060060FE RID: 24830 RVA: 0x0018D719 File Offset: 0x0018B919
			public ToolStripButtonAccessibleObject(ToolStripButton ownerItem) : base(ownerItem)
			{
				this.ownerItem = ownerItem;
			}

			// Token: 0x060060FF RID: 24831 RVA: 0x0018D729 File Offset: 0x0018B929
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level3 && propertyID == 30003)
				{
					return 50000;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x17001725 RID: 5925
			// (get) Token: 0x06006100 RID: 24832 RVA: 0x0018D74C File Offset: 0x0018B94C
			public override AccessibleRole Role
			{
				get
				{
					if (this.ownerItem.CheckOnClick && AccessibilityImprovements.Level1)
					{
						return AccessibleRole.CheckButton;
					}
					return base.Role;
				}
			}

			// Token: 0x17001726 RID: 5926
			// (get) Token: 0x06006101 RID: 24833 RVA: 0x0018D76C File Offset: 0x0018B96C
			public override AccessibleStates State
			{
				get
				{
					if (this.ownerItem.Enabled && this.ownerItem.Checked)
					{
						return base.State | AccessibleStates.Checked;
					}
					if (AccessibilityImprovements.Level1 && !this.ownerItem.Enabled && this.ownerItem.Selected)
					{
						return base.State | AccessibleStates.Focused;
					}
					return base.State;
				}
			}

			// Token: 0x0400416E RID: 16750
			private ToolStripButton ownerItem;
		}
	}
}
