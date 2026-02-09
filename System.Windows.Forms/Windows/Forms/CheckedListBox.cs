using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200013D RID: 317
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[LookupBindingProperties]
	[SRDescription("DescriptionCheckedListBox")]
	public class CheckedListBox : ListBox
	{
		// Token: 0x060009D4 RID: 2516 RVA: 0x0001D9AE File Offset: 0x0001BBAE
		public CheckedListBox()
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x0001D9D5 File Offset: 0x0001BBD5
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x0001D9DD File Offset: 0x0001BBDD
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("CheckedListBoxCheckOnClickDescr")]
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0001D9E6 File Offset: 0x0001BBE6
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CheckedListBox.CheckedIndexCollection CheckedIndices
		{
			get
			{
				if (this.checkedIndexCollection == null)
				{
					this.checkedIndexCollection = new CheckedListBox.CheckedIndexCollection(this);
				}
				return this.checkedIndexCollection;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0001DA02 File Offset: 0x0001BC02
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CheckedListBox.CheckedItemCollection CheckedItems
		{
			get
			{
				if (this.checkedItemCollection == null)
				{
					this.checkedItemCollection = new CheckedListBox.CheckedItemCollection(this);
				}
				return this.checkedItemCollection;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0001DA20 File Offset: 0x0001BC20
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style |= 1040;
				return createParams;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0001DA47 File Offset: 0x0001BC47
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0001DA4F File Offset: 0x0001BC4F
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new object DataSource
		{
			get
			{
				return base.DataSource;
			}
			set
			{
				base.DataSource = value;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0001DA58 File Offset: 0x0001BC58
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0001DA60 File Offset: 0x0001BC60
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new string DisplayMember
		{
			get
			{
				return base.DisplayMember;
			}
			set
			{
				base.DisplayMember = value;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override DrawMode DrawMode
		{
			get
			{
				return DrawMode.Normal;
			}
			set
			{
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x0001DA69 File Offset: 0x0001BC69
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override int ItemHeight
		{
			get
			{
				return this.Font.Height + this.scaledListItemBordersHeight;
			}
			set
			{
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0001DA7D File Offset: 0x0001BC7D
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Localizable(true)]
		[SRDescription("ListBoxItemsDescr")]
		[Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public new CheckedListBox.ObjectCollection Items
		{
			get
			{
				return (CheckedListBox.ObjectCollection)base.Items;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0001DA8A File Offset: 0x0001BC8A
		internal override int MaxItemWidth
		{
			get
			{
				return base.MaxItemWidth + this.idealCheckSize + this.scaledListItemPaddingBuffer;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0001DAA0 File Offset: 0x0001BCA0
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0001DAA8 File Offset: 0x0001BCA8
		public override SelectionMode SelectionMode
		{
			get
			{
				return base.SelectionMode;
			}
			set
			{
				if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(SelectionMode));
				}
				if (value != SelectionMode.One && value != SelectionMode.None)
				{
					throw new ArgumentException(SR.GetString("CheckedListBoxInvalidSelectionMode"));
				}
				if (value != this.SelectionMode)
				{
					base.SelectionMode = value;
					base.RecreateHandle();
				}
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0001DB08 File Offset: 0x0001BD08
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x0001DB14 File Offset: 0x0001BD14
		[SRCategory("CatAppearance")]
		[DefaultValue(false)]
		[SRDescription("CheckedListBoxThreeDCheckBoxesDescr")]
		public bool ThreeDCheckBoxes
		{
			get
			{
				return !this.flat;
			}
			set
			{
				if (this.flat == value)
				{
					this.flat = !value;
					CheckedListBox.ObjectCollection items = this.Items;
					if (items != null && items.Count > 0)
					{
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0001C8AB File Offset: 0x0001AAAB
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x0001C8B3 File Offset: 0x0001AAB3
		[DefaultValue(false)]
		[SRCategory("CatBehavior")]
		[SRDescription("UseCompatibleTextRenderingDescr")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				return base.UseCompatibleTextRenderingInt;
			}
			set
			{
				base.UseCompatibleTextRenderingInt = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0000E244 File Offset: 0x0000C444
		internal override bool SupportsUseCompatibleTextRendering
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0001DB4D File Offset: 0x0001BD4D
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x0001DB55 File Offset: 0x0001BD55
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new string ValueMember
		{
			get
			{
				return base.ValueMember;
			}
			set
			{
				base.ValueMember = value;
			}
		}

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x060009ED RID: 2541 RVA: 0x0001DB5E File Offset: 0x0001BD5E
		// (remove) Token: 0x060009EE RID: 2542 RVA: 0x0001DB67 File Offset: 0x0001BD67
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DataSourceChanged
		{
			add
			{
				base.DataSourceChanged += value;
			}
			remove
			{
				base.DataSourceChanged -= value;
			}
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x060009EF RID: 2543 RVA: 0x0001DB70 File Offset: 0x0001BD70
		// (remove) Token: 0x060009F0 RID: 2544 RVA: 0x0001DB79 File Offset: 0x0001BD79
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DisplayMemberChanged
		{
			add
			{
				base.DisplayMemberChanged += value;
			}
			remove
			{
				base.DisplayMemberChanged -= value;
			}
		}

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x060009F1 RID: 2545 RVA: 0x0001DB82 File Offset: 0x0001BD82
		// (remove) Token: 0x060009F2 RID: 2546 RVA: 0x0001DB9B File Offset: 0x0001BD9B
		[SRCategory("CatBehavior")]
		[SRDescription("CheckedListBoxItemCheckDescr")]
		public event ItemCheckEventHandler ItemCheck
		{
			add
			{
				this.onItemCheck = (ItemCheckEventHandler)Delegate.Combine(this.onItemCheck, value);
			}
			remove
			{
				this.onItemCheck = (ItemCheckEventHandler)Delegate.Remove(this.onItemCheck, value);
			}
		}

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x060009F3 RID: 2547 RVA: 0x0001DBB4 File Offset: 0x0001BDB4
		// (remove) Token: 0x060009F4 RID: 2548 RVA: 0x0001DBBD File Offset: 0x0001BDBD
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public new event EventHandler Click
		{
			add
			{
				base.Click += value;
			}
			remove
			{
				base.Click -= value;
			}
		}

		// Token: 0x14000054 RID: 84
		// (add) Token: 0x060009F5 RID: 2549 RVA: 0x0001DBC6 File Offset: 0x0001BDC6
		// (remove) Token: 0x060009F6 RID: 2550 RVA: 0x0001DBCF File Offset: 0x0001BDCF
		[Browsable(true)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				base.MouseClick += value;
			}
			remove
			{
				base.MouseClick -= value;
			}
		}

		// Token: 0x14000055 RID: 85
		// (add) Token: 0x060009F7 RID: 2551 RVA: 0x0001DBD8 File Offset: 0x0001BDD8
		// (remove) Token: 0x060009F8 RID: 2552 RVA: 0x0001DBE1 File Offset: 0x0001BDE1
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event DrawItemEventHandler DrawItem
		{
			add
			{
				base.DrawItem += value;
			}
			remove
			{
				base.DrawItem -= value;
			}
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060009F9 RID: 2553 RVA: 0x0001DBEA File Offset: 0x0001BDEA
		// (remove) Token: 0x060009FA RID: 2554 RVA: 0x0001DBF3 File Offset: 0x0001BDF3
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MeasureItemEventHandler MeasureItem
		{
			add
			{
				base.MeasureItem += value;
			}
			remove
			{
				base.MeasureItem -= value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x0001DC04 File Offset: 0x0001BE04
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		// Token: 0x14000057 RID: 87
		// (add) Token: 0x060009FD RID: 2557 RVA: 0x0001DC0D File Offset: 0x0001BE0D
		// (remove) Token: 0x060009FE RID: 2558 RVA: 0x0001DC16 File Offset: 0x0001BE16
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ValueMemberChanged
		{
			add
			{
				base.ValueMemberChanged += value;
			}
			remove
			{
				base.ValueMemberChanged -= value;
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0001DC1F File Offset: 0x0001BE1F
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new CheckedListBox.CheckedListBoxAccessibleObject(this);
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0001DC27 File Offset: 0x0001BE27
		protected override ListBox.ObjectCollection CreateItemCollection()
		{
			return new CheckedListBox.ObjectCollection(this);
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0001DC30 File Offset: 0x0001BE30
		public CheckState GetItemCheckState(int index)
		{
			if (index < 0 || index >= this.Items.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			return this.CheckedItems.GetCheckedState(index);
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0001DC8D File Offset: 0x0001BE8D
		public bool GetItemChecked(int index)
		{
			return this.GetItemCheckState(index) > CheckState.Unchecked;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0001DC9C File Offset: 0x0001BE9C
		private void InvalidateItem(int index)
		{
			if (base.IsHandleCreated)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				base.SendMessage(408, index, ref rect);
				SafeNativeMethods.InvalidateRect(new HandleRef(this, base.Handle), ref rect, false);
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0001DCE0 File Offset: 0x0001BEE0
		private void LbnSelChange()
		{
			int selectedIndex = this.SelectedIndex;
			if (selectedIndex < 0 || selectedIndex >= this.Items.Count)
			{
				return;
			}
			base.AccessibilityNotifyClients(AccessibleEvents.Focus, selectedIndex);
			base.AccessibilityNotifyClients(AccessibleEvents.Selection, selectedIndex);
			if (!this.killnextselect && (selectedIndex == this.lastSelected || this.checkOnClick))
			{
				CheckState checkedState = this.CheckedItems.GetCheckedState(selectedIndex);
				CheckState newCheckValue = (checkedState != CheckState.Unchecked) ? CheckState.Unchecked : CheckState.Checked;
				ItemCheckEventArgs itemCheckEventArgs = new ItemCheckEventArgs(selectedIndex, newCheckValue, checkedState);
				this.OnItemCheck(itemCheckEventArgs);
				this.CheckedItems.SetCheckedState(selectedIndex, itemCheckEventArgs.NewValue);
				if (AccessibilityImprovements.Level1)
				{
					base.AccessibilityNotifyClients(AccessibleEvents.StateChange, selectedIndex);
					base.AccessibilityNotifyClients(AccessibleEvents.NameChange, selectedIndex);
				}
			}
			this.lastSelected = selectedIndex;
			this.InvalidateItem(selectedIndex);
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		protected override void OnClick(EventArgs e)
		{
			this.killnextselect = false;
			base.OnClick(e);
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			base.SendMessage(416, 0, this.ItemHeight);
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0001DDC8 File Offset: 0x0001BFC8
		protected override void OnDrawItem(DrawItemEventArgs e)
		{
			if (this.Font.Height < 0)
			{
				this.Font = Control.DefaultFont;
			}
			if (e.Index >= 0)
			{
				object item;
				if (e.Index < this.Items.Count)
				{
					item = this.Items[e.Index];
				}
				else
				{
					item = base.NativeGetItemText(e.Index);
				}
				Rectangle bounds = e.Bounds;
				int itemHeight = this.ItemHeight;
				ButtonState buttonState = ButtonState.Normal;
				if (this.flat)
				{
					buttonState |= ButtonState.Flat;
				}
				if (e.Index < this.Items.Count)
				{
					CheckState checkedState = this.CheckedItems.GetCheckedState(e.Index);
					if (checkedState != CheckState.Checked)
					{
						if (checkedState == CheckState.Indeterminate)
						{
							buttonState |= (ButtonState.Checked | ButtonState.Inactive);
						}
					}
					else
					{
						buttonState |= ButtonState.Checked;
					}
				}
				if (Application.RenderWithVisualStyles)
				{
					CheckBoxState state = CheckBoxRenderer.ConvertFromButtonState(buttonState, false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
					this.idealCheckSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, state, base.HandleInternal).Width;
				}
				int num = Math.Max((itemHeight - this.idealCheckSize) / 2, 0);
				if (num + this.idealCheckSize > bounds.Height)
				{
					num = bounds.Height - this.idealCheckSize;
				}
				Rectangle rectangle = new Rectangle(bounds.X + this.scaledListItemStartPosition, bounds.Y + num, this.idealCheckSize, this.idealCheckSize);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					rectangle.X = bounds.X + bounds.Width - this.idealCheckSize - this.scaledListItemStartPosition;
				}
				if (Application.RenderWithVisualStyles)
				{
					CheckBoxState state2 = CheckBoxRenderer.ConvertFromButtonState(buttonState, false, (e.State & DrawItemState.HotLight) == DrawItemState.HotLight);
					CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.X, rectangle.Y), state2, base.HandleInternal);
				}
				else
				{
					ControlPaint.DrawCheckBox(e.Graphics, rectangle, buttonState);
				}
				Rectangle rectangle2 = new Rectangle(bounds.X + this.idealCheckSize + this.scaledListItemStartPosition * 2, bounds.Y, bounds.Width - (this.idealCheckSize + this.scaledListItemStartPosition * 2), bounds.Height);
				if (this.RightToLeft == RightToLeft.Yes)
				{
					rectangle2.X = bounds.X;
				}
				string text = "";
				Color color = (this.SelectionMode != SelectionMode.None) ? e.BackColor : this.BackColor;
				Color color2 = (this.SelectionMode != SelectionMode.None) ? e.ForeColor : this.ForeColor;
				if (!base.Enabled)
				{
					color2 = SystemColors.GrayText;
				}
				Font font = this.Font;
				text = base.GetItemText(item);
				if (this.SelectionMode != SelectionMode.None && (e.State & DrawItemState.Selected) == DrawItemState.Selected)
				{
					if (base.Enabled)
					{
						color = SystemColors.Highlight;
						color2 = SystemColors.HighlightText;
					}
					else
					{
						color = SystemColors.InactiveBorder;
						color2 = SystemColors.GrayText;
					}
				}
				using (Brush brush = new SolidBrush(color))
				{
					e.Graphics.FillRectangle(brush, rectangle2);
				}
				Rectangle rectangle3 = new Rectangle(rectangle2.X + 1, rectangle2.Y, rectangle2.Width - 1, rectangle2.Height - 2);
				if (this.UseCompatibleTextRendering)
				{
					using (StringFormat stringFormat = new StringFormat())
					{
						if (base.UseTabStops)
						{
							float num2 = 3.6f * (float)this.Font.Height;
							float[] array = new float[15];
							float num3 = (float)(-(float)(this.idealCheckSize + this.scaledListItemStartPosition * 2));
							for (int i = 1; i < array.Length; i++)
							{
								array[i] = num2;
							}
							if (Math.Abs(num3) < num2)
							{
								array[0] = num2 + num3;
							}
							else
							{
								array[0] = num2;
							}
							stringFormat.SetTabStops(0f, array);
						}
						else if (base.UseCustomTabOffsets)
						{
							int count = base.CustomTabOffsets.Count;
							float[] array2 = new float[count];
							base.CustomTabOffsets.CopyTo(array2, 0);
							stringFormat.SetTabStops(0f, array2);
						}
						if (this.RightToLeft == RightToLeft.Yes)
						{
							stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
						}
						stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
						stringFormat.Trimming = StringTrimming.None;
						using (SolidBrush solidBrush = new SolidBrush(color2))
						{
							e.Graphics.DrawString(text, font, solidBrush, rectangle3, stringFormat);
							goto IL_4A0;
						}
					}
				}
				TextFormatFlags textFormatFlags = TextFormatFlags.Default;
				textFormatFlags |= TextFormatFlags.NoPrefix;
				if (base.UseTabStops || base.UseCustomTabOffsets)
				{
					textFormatFlags |= TextFormatFlags.ExpandTabs;
				}
				if (this.RightToLeft == RightToLeft.Yes)
				{
					textFormatFlags |= TextFormatFlags.RightToLeft;
					textFormatFlags |= TextFormatFlags.Right;
				}
				TextRenderer.DrawText(e.Graphics, text, font, rectangle3, color2, textFormatFlags);
				IL_4A0:
				if ((e.State & DrawItemState.Focus) == DrawItemState.Focus && (e.State & DrawItemState.NoFocusRect) != DrawItemState.NoFocusRect)
				{
					ControlPaint.DrawFocusRectangle(e.Graphics, rectangle2, color2, color);
				}
			}
			if (this.Items.Count == 0 && AccessibilityImprovements.Level3 && e.Bounds.Width > 2 && e.Bounds.Height > 2)
			{
				Color color3 = (this.SelectionMode != SelectionMode.None) ? e.BackColor : this.BackColor;
				Rectangle bounds2 = e.Bounds;
				Rectangle rectangle4 = new Rectangle(bounds2.X + 1, bounds2.Y, bounds2.Width - 1, bounds2.Height - 2);
				if (this.Focused)
				{
					Color foreColor = (this.SelectionMode != SelectionMode.None) ? e.ForeColor : this.ForeColor;
					if (!base.Enabled)
					{
						foreColor = SystemColors.GrayText;
					}
					ControlPaint.DrawFocusRectangle(e.Graphics, rectangle4, foreColor, color3);
					return;
				}
				if (!Application.RenderWithVisualStyles)
				{
					using (Brush brush2 = new SolidBrush(color3))
					{
						e.Graphics.FillRectangle(brush2, rectangle4);
					}
				}
			}
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0001E408 File Offset: 0x0001C608
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			if (base.IsHandleCreated)
			{
				SafeNativeMethods.InvalidateRect(new HandleRef(this, base.Handle), null, true);
			}
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0001E42D File Offset: 0x0001C62D
		protected override void OnFontChanged(EventArgs e)
		{
			if (base.IsHandleCreated)
			{
				base.SendMessage(416, 0, this.ItemHeight);
			}
			base.OnFontChanged(e);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0001E451 File Offset: 0x0001C651
		protected override void OnKeyPress(KeyPressEventArgs e)
		{
			if (e.KeyChar == ' ' && this.SelectionMode != SelectionMode.None)
			{
				this.LbnSelChange();
			}
			if (base.FormattingEnabled)
			{
				base.OnKeyPress(e);
			}
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0001E47A File Offset: 0x0001C67A
		protected virtual void OnItemCheck(ItemCheckEventArgs ice)
		{
			if (this.onItemCheck != null)
			{
				this.onItemCheck(this, ice);
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0001E491 File Offset: 0x0001C691
		protected override void OnMeasureItem(MeasureItemEventArgs e)
		{
			base.OnMeasureItem(e);
			if (e.ItemHeight < this.idealCheckSize + 2)
			{
				e.ItemHeight = this.idealCheckSize + 2;
			}
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0001E4B8 File Offset: 0x0001C6B8
		protected override void OnSelectedIndexChanged(EventArgs e)
		{
			base.OnSelectedIndexChanged(e);
			this.lastSelected = this.SelectedIndex;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0001E4D0 File Offset: 0x0001C6D0
		protected override void RefreshItems()
		{
			Hashtable hashtable = new Hashtable();
			for (int i = 0; i < this.Items.Count; i++)
			{
				hashtable[i] = this.CheckedItems.GetCheckedState(i);
			}
			base.RefreshItems();
			for (int j = 0; j < this.Items.Count; j++)
			{
				this.CheckedItems.SetCheckedState(j, (CheckState)hashtable[j]);
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0001E550 File Offset: 0x0001C750
		public void SetItemCheckState(int index, CheckState value)
		{
			if (index < 0 || index >= this.Items.Count)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
				{
					"index",
					index.ToString(CultureInfo.CurrentCulture)
				}));
			}
			if (!ClientUtils.IsEnumValid(value, (int)value, 0, 2))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(CheckState));
			}
			CheckState checkedState = this.CheckedItems.GetCheckedState(index);
			if (value != checkedState)
			{
				ItemCheckEventArgs itemCheckEventArgs = new ItemCheckEventArgs(index, value, checkedState);
				this.OnItemCheck(itemCheckEventArgs);
				if (itemCheckEventArgs.NewValue != checkedState)
				{
					this.CheckedItems.SetCheckedState(index, itemCheckEventArgs.NewValue);
					this.InvalidateItem(index);
				}
			}
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0001E60A File Offset: 0x0001C80A
		public void SetItemChecked(int index, bool value)
		{
			this.SetItemCheckState(index, value ? CheckState.Checked : CheckState.Unchecked);
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0001E61C File Offset: 0x0001C81C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WmReflectCommand(ref Message m)
		{
			int num = NativeMethods.Util.HIWORD(m.WParam);
			if (num == 1)
			{
				this.LbnSelChange();
				base.WmReflectCommand(ref m);
				return;
			}
			if (num != 2)
			{
				base.WmReflectCommand(ref m);
				return;
			}
			this.LbnSelChange();
			base.WmReflectCommand(ref m);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0001E664 File Offset: 0x0001C864
		private void WmReflectVKeyToItem(ref Message m)
		{
			int num = NativeMethods.Util.LOWORD(m.WParam);
			Keys keys = (Keys)num;
			if (keys - Keys.Prior <= 7)
			{
				this.killnextselect = true;
			}
			else
			{
				this.killnextselect = false;
			}
			m.Result = NativeMethods.InvalidIntPtr;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0001E6A4 File Offset: 0x0001C8A4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg == 8238)
			{
				this.WmReflectVKeyToItem(ref m);
				return;
			}
			if (msg == 8239)
			{
				m.Result = NativeMethods.InvalidIntPtr;
				return;
			}
			if (m.Msg == CheckedListBox.LBC_GETCHECKSTATE)
			{
				int num = (int)((long)m.WParam);
				if (num < 0 || num >= this.Items.Count)
				{
					m.Result = (IntPtr)(-1);
					return;
				}
				m.Result = (IntPtr)(this.GetItemChecked(num) ? 1 : 0);
				return;
			}
			else
			{
				if (m.Msg != CheckedListBox.LBC_SETCHECKSTATE)
				{
					base.WndProc(ref m);
					return;
				}
				int num2 = (int)((long)m.WParam);
				int num3 = (int)((long)m.LParam);
				if (num2 < 0 || num2 >= this.Items.Count || (num3 != 1 && num3 != 0))
				{
					m.Result = IntPtr.Zero;
					return;
				}
				this.SetItemChecked(num2, num3 == 1);
				m.Result = (IntPtr)1;
				return;
			}
		}

		// Token: 0x040006BC RID: 1724
		private int idealCheckSize = 13;

		// Token: 0x040006BD RID: 1725
		private const int LB_CHECKED = 1;

		// Token: 0x040006BE RID: 1726
		private const int LB_UNCHECKED = 0;

		// Token: 0x040006BF RID: 1727
		private const int LB_ERROR = -1;

		// Token: 0x040006C0 RID: 1728
		private const int BORDER_SIZE = 1;

		// Token: 0x040006C1 RID: 1729
		private bool killnextselect;

		// Token: 0x040006C2 RID: 1730
		private ItemCheckEventHandler onItemCheck;

		// Token: 0x040006C3 RID: 1731
		private bool checkOnClick;

		// Token: 0x040006C4 RID: 1732
		private bool flat = true;

		// Token: 0x040006C5 RID: 1733
		private int lastSelected = -1;

		// Token: 0x040006C6 RID: 1734
		private CheckedListBox.CheckedItemCollection checkedItemCollection;

		// Token: 0x040006C7 RID: 1735
		private CheckedListBox.CheckedIndexCollection checkedIndexCollection;

		// Token: 0x040006C8 RID: 1736
		private static int LBC_GETCHECKSTATE = SafeNativeMethods.RegisterWindowMessage("LBC_GETCHECKSTATE");

		// Token: 0x040006C9 RID: 1737
		private static int LBC_SETCHECKSTATE = SafeNativeMethods.RegisterWindowMessage("LBC_SETCHECKSTATE");

		// Token: 0x02000561 RID: 1377
		public new class ObjectCollection : ListBox.ObjectCollection
		{
			// Token: 0x0600563A RID: 22074 RVA: 0x00169BF0 File Offset: 0x00167DF0
			public ObjectCollection(CheckedListBox owner) : base(owner)
			{
				this.owner = owner;
			}

			// Token: 0x0600563B RID: 22075 RVA: 0x00169C00 File Offset: 0x00167E00
			public int Add(object item, bool isChecked)
			{
				return this.Add(item, isChecked ? CheckState.Checked : CheckState.Unchecked);
			}

			// Token: 0x0600563C RID: 22076 RVA: 0x00169C10 File Offset: 0x00167E10
			public int Add(object item, CheckState check)
			{
				if (!ClientUtils.IsEnumValid(check, (int)check, 0, 2))
				{
					throw new InvalidEnumArgumentException("value", (int)check, typeof(CheckState));
				}
				int num = base.Add(item);
				this.owner.SetItemCheckState(num, check);
				return num;
			}

			// Token: 0x040037E8 RID: 14312
			private CheckedListBox owner;
		}

		// Token: 0x02000562 RID: 1378
		public class CheckedIndexCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x0600563D RID: 22077 RVA: 0x00169C59 File Offset: 0x00167E59
			internal CheckedIndexCollection(CheckedListBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001480 RID: 5248
			// (get) Token: 0x0600563E RID: 22078 RVA: 0x00169C68 File Offset: 0x00167E68
			public int Count
			{
				get
				{
					return this.owner.CheckedItems.Count;
				}
			}

			// Token: 0x17001481 RID: 5249
			// (get) Token: 0x0600563F RID: 22079 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x17001482 RID: 5250
			// (get) Token: 0x06005640 RID: 22080 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001483 RID: 5251
			// (get) Token: 0x06005641 RID: 22081 RVA: 0x0000E244 File Offset: 0x0000C444
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001484 RID: 5252
			// (get) Token: 0x06005642 RID: 22082 RVA: 0x0000E244 File Offset: 0x0000C444
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17001485 RID: 5253
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public int this[int index]
			{
				get
				{
					object entryObject = this.InnerArray.GetEntryObject(index, CheckedListBox.CheckedItemCollection.AnyMask);
					return this.InnerArray.IndexOfIdentifier(entryObject, 0);
				}
			}

			// Token: 0x17001486 RID: 5254
			object IList.this[int index]
			{
				get
				{
					return this[index];
				}
				set
				{
					throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
				}
			}

			// Token: 0x06005646 RID: 22086 RVA: 0x00169CB6 File Offset: 0x00167EB6
			int IList.Add(object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005647 RID: 22087 RVA: 0x00169CB6 File Offset: 0x00167EB6
			void IList.Clear()
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005648 RID: 22088 RVA: 0x00169CB6 File Offset: 0x00167EB6
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
			}

			// Token: 0x06005649 RID: 22089 RVA: 0x00169CB6 File Offset: 0x00167EB6
			void IList.Remove(object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
			}

			// Token: 0x0600564A RID: 22090 RVA: 0x00169CB6 File Offset: 0x00167EB6
			void IList.RemoveAt(int index)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedIndexCollectionIsReadOnly"));
			}

			// Token: 0x0600564B RID: 22091 RVA: 0x00169CC7 File Offset: 0x00167EC7
			public bool Contains(int index)
			{
				return this.IndexOf(index) != -1;
			}

			// Token: 0x0600564C RID: 22092 RVA: 0x00169CD6 File Offset: 0x00167ED6
			bool IList.Contains(object index)
			{
				return index is int && this.Contains((int)index);
			}

			// Token: 0x0600564D RID: 22093 RVA: 0x00169CF0 File Offset: 0x00167EF0
			public void CopyTo(Array dest, int index)
			{
				int count = this.owner.CheckedItems.Count;
				for (int i = 0; i < count; i++)
				{
					dest.SetValue(this[i], i + index);
				}
			}

			// Token: 0x17001487 RID: 5255
			// (get) Token: 0x0600564E RID: 22094 RVA: 0x00169D2F File Offset: 0x00167F2F
			private ListBox.ItemArray InnerArray
			{
				get
				{
					return this.owner.Items.InnerArray;
				}
			}

			// Token: 0x0600564F RID: 22095 RVA: 0x00169D44 File Offset: 0x00167F44
			public IEnumerator GetEnumerator()
			{
				int[] array = new int[this.Count];
				this.CopyTo(array, 0);
				return array.GetEnumerator();
			}

			// Token: 0x06005650 RID: 22096 RVA: 0x00169D6C File Offset: 0x00167F6C
			public int IndexOf(int index)
			{
				if (index >= 0 && index < this.owner.Items.Count)
				{
					object entryObject = this.InnerArray.GetEntryObject(index, 0);
					return this.owner.CheckedItems.IndexOfIdentifier(entryObject);
				}
				return -1;
			}

			// Token: 0x06005651 RID: 22097 RVA: 0x00169DB1 File Offset: 0x00167FB1
			int IList.IndexOf(object index)
			{
				if (index is int)
				{
					return this.IndexOf((int)index);
				}
				return -1;
			}

			// Token: 0x040037E9 RID: 14313
			private CheckedListBox owner;
		}

		// Token: 0x02000563 RID: 1379
		public class CheckedItemCollection : IList, ICollection, IEnumerable
		{
			// Token: 0x06005652 RID: 22098 RVA: 0x00169DC9 File Offset: 0x00167FC9
			internal CheckedItemCollection(CheckedListBox owner)
			{
				this.owner = owner;
			}

			// Token: 0x17001488 RID: 5256
			// (get) Token: 0x06005653 RID: 22099 RVA: 0x00169DD8 File Offset: 0x00167FD8
			public int Count
			{
				get
				{
					return this.InnerArray.GetCount(CheckedListBox.CheckedItemCollection.AnyMask);
				}
			}

			// Token: 0x17001489 RID: 5257
			// (get) Token: 0x06005654 RID: 22100 RVA: 0x00169DEA File Offset: 0x00167FEA
			private ListBox.ItemArray InnerArray
			{
				get
				{
					return this.owner.Items.InnerArray;
				}
			}

			// Token: 0x1700148A RID: 5258
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public object this[int index]
			{
				get
				{
					return this.InnerArray.GetItem(index, CheckedListBox.CheckedItemCollection.AnyMask);
				}
				set
				{
					throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
				}
			}

			// Token: 0x1700148B RID: 5259
			// (get) Token: 0x06005657 RID: 22103 RVA: 0x000069ED File Offset: 0x00004BED
			object ICollection.SyncRoot
			{
				get
				{
					return this;
				}
			}

			// Token: 0x1700148C RID: 5260
			// (get) Token: 0x06005658 RID: 22104 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700148D RID: 5261
			// (get) Token: 0x06005659 RID: 22105 RVA: 0x0000E244 File Offset: 0x0000C444
			bool IList.IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700148E RID: 5262
			// (get) Token: 0x0600565A RID: 22106 RVA: 0x0000E244 File Offset: 0x0000C444
			public bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600565B RID: 22107 RVA: 0x00169E20 File Offset: 0x00168020
			public bool Contains(object item)
			{
				return this.IndexOf(item) != -1;
			}

			// Token: 0x0600565C RID: 22108 RVA: 0x00169E2F File Offset: 0x0016802F
			public int IndexOf(object item)
			{
				return this.InnerArray.IndexOf(item, CheckedListBox.CheckedItemCollection.AnyMask);
			}

			// Token: 0x0600565D RID: 22109 RVA: 0x00169E42 File Offset: 0x00168042
			internal int IndexOfIdentifier(object item)
			{
				return this.InnerArray.IndexOfIdentifier(item, CheckedListBox.CheckedItemCollection.AnyMask);
			}

			// Token: 0x0600565E RID: 22110 RVA: 0x00169E0F File Offset: 0x0016800F
			int IList.Add(object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
			}

			// Token: 0x0600565F RID: 22111 RVA: 0x00169E0F File Offset: 0x0016800F
			void IList.Clear()
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
			}

			// Token: 0x06005660 RID: 22112 RVA: 0x00169E0F File Offset: 0x0016800F
			void IList.Insert(int index, object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
			}

			// Token: 0x06005661 RID: 22113 RVA: 0x00169E0F File Offset: 0x0016800F
			void IList.Remove(object value)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
			}

			// Token: 0x06005662 RID: 22114 RVA: 0x00169E0F File Offset: 0x0016800F
			void IList.RemoveAt(int index)
			{
				throw new NotSupportedException(SR.GetString("CheckedListBoxCheckedItemCollectionIsReadOnly"));
			}

			// Token: 0x06005663 RID: 22115 RVA: 0x00169E58 File Offset: 0x00168058
			public void CopyTo(Array dest, int index)
			{
				int count = this.InnerArray.GetCount(CheckedListBox.CheckedItemCollection.AnyMask);
				for (int i = 0; i < count; i++)
				{
					dest.SetValue(this.InnerArray.GetItem(i, CheckedListBox.CheckedItemCollection.AnyMask), i + index);
				}
			}

			// Token: 0x06005664 RID: 22116 RVA: 0x00169E9C File Offset: 0x0016809C
			internal CheckState GetCheckedState(int index)
			{
				bool state = this.InnerArray.GetState(index, CheckedListBox.CheckedItemCollection.CheckedItemMask);
				bool state2 = this.InnerArray.GetState(index, CheckedListBox.CheckedItemCollection.IndeterminateItemMask);
				if (state2)
				{
					return CheckState.Indeterminate;
				}
				if (state)
				{
					return CheckState.Checked;
				}
				return CheckState.Unchecked;
			}

			// Token: 0x06005665 RID: 22117 RVA: 0x00169ED8 File Offset: 0x001680D8
			public IEnumerator GetEnumerator()
			{
				return this.InnerArray.GetEnumerator(CheckedListBox.CheckedItemCollection.AnyMask, true);
			}

			// Token: 0x06005666 RID: 22118 RVA: 0x00169EEC File Offset: 0x001680EC
			internal void SetCheckedState(int index, CheckState value)
			{
				bool flag;
				bool flag2;
				if (value != CheckState.Checked)
				{
					if (value != CheckState.Indeterminate)
					{
						flag = false;
						flag2 = false;
					}
					else
					{
						flag = false;
						flag2 = true;
					}
				}
				else
				{
					flag = true;
					flag2 = false;
				}
				bool state = this.InnerArray.GetState(index, CheckedListBox.CheckedItemCollection.CheckedItemMask);
				bool state2 = this.InnerArray.GetState(index, CheckedListBox.CheckedItemCollection.IndeterminateItemMask);
				this.InnerArray.SetState(index, CheckedListBox.CheckedItemCollection.CheckedItemMask, flag);
				this.InnerArray.SetState(index, CheckedListBox.CheckedItemCollection.IndeterminateItemMask, flag2);
				if (state != flag || state2 != flag2)
				{
					this.owner.AccessibilityNotifyClients(AccessibleEvents.StateChange, index);
				}
			}

			// Token: 0x040037EA RID: 14314
			internal static int CheckedItemMask = ListBox.ItemArray.CreateMask();

			// Token: 0x040037EB RID: 14315
			internal static int IndeterminateItemMask = ListBox.ItemArray.CreateMask();

			// Token: 0x040037EC RID: 14316
			internal static int AnyMask = CheckedListBox.CheckedItemCollection.CheckedItemMask | CheckedListBox.CheckedItemCollection.IndeterminateItemMask;

			// Token: 0x040037ED RID: 14317
			private CheckedListBox owner;
		}

		// Token: 0x02000564 RID: 1380
		[ComVisible(true)]
		internal class CheckedListBoxAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005668 RID: 22120 RVA: 0x000937C2 File Offset: 0x000919C2
			public CheckedListBoxAccessibleObject(CheckedListBox owner) : base(owner)
			{
			}

			// Token: 0x1700148F RID: 5263
			// (get) Token: 0x06005669 RID: 22121 RVA: 0x00169F9A File Offset: 0x0016819A
			private CheckedListBox CheckedListBox
			{
				get
				{
					return (CheckedListBox)base.Owner;
				}
			}

			// Token: 0x0600566A RID: 22122 RVA: 0x00169FA7 File Offset: 0x001681A7
			public override AccessibleObject GetChild(int index)
			{
				if (index >= 0 && index < this.CheckedListBox.Items.Count)
				{
					return new CheckedListBox.CheckedListBoxItemAccessibleObject(this.CheckedListBox.GetItemText(this.CheckedListBox.Items[index]), index, this);
				}
				return null;
			}

			// Token: 0x0600566B RID: 22123 RVA: 0x00169FE5 File Offset: 0x001681E5
			public override int GetChildCount()
			{
				return this.CheckedListBox.Items.Count;
			}

			// Token: 0x0600566C RID: 22124 RVA: 0x00169FF8 File Offset: 0x001681F8
			public override AccessibleObject GetFocused()
			{
				int focusedIndex = this.CheckedListBox.FocusedIndex;
				if (focusedIndex >= 0)
				{
					return this.GetChild(focusedIndex);
				}
				return null;
			}

			// Token: 0x0600566D RID: 22125 RVA: 0x0016A020 File Offset: 0x00168220
			public override AccessibleObject GetSelected()
			{
				int selectedIndex = this.CheckedListBox.SelectedIndex;
				if (selectedIndex >= 0)
				{
					return this.GetChild(selectedIndex);
				}
				return null;
			}

			// Token: 0x0600566E RID: 22126 RVA: 0x0016A048 File Offset: 0x00168248
			public override AccessibleObject HitTest(int x, int y)
			{
				int childCount = this.GetChildCount();
				for (int i = 0; i < childCount; i++)
				{
					AccessibleObject child = this.GetChild(i);
					if (child.Bounds.Contains(x, y))
					{
						return child;
					}
				}
				if (this.Bounds.Contains(x, y))
				{
					return this;
				}
				return null;
			}

			// Token: 0x0600566F RID: 22127 RVA: 0x0016A099 File Offset: 0x00168299
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation direction)
			{
				if (this.GetChildCount() > 0)
				{
					if (direction == AccessibleNavigation.FirstChild)
					{
						return this.GetChild(0);
					}
					if (direction == AccessibleNavigation.LastChild)
					{
						return this.GetChild(this.GetChildCount() - 1);
					}
				}
				return base.Navigate(direction);
			}
		}

		// Token: 0x02000565 RID: 1381
		[ComVisible(true)]
		internal class CheckedListBoxItemAccessibleObject : AccessibleObject
		{
			// Token: 0x06005670 RID: 22128 RVA: 0x0016A0CA File Offset: 0x001682CA
			public CheckedListBoxItemAccessibleObject(string name, int index, CheckedListBox.CheckedListBoxAccessibleObject parent)
			{
				this.name = name;
				this.parent = parent;
				this.index = index;
			}

			// Token: 0x17001490 RID: 5264
			// (get) Token: 0x06005671 RID: 22129 RVA: 0x0016A0E8 File Offset: 0x001682E8
			public override Rectangle Bounds
			{
				get
				{
					Rectangle itemRectangle = this.ParentCheckedListBox.GetItemRectangle(this.index);
					NativeMethods.POINT point = new NativeMethods.POINT(itemRectangle.X, itemRectangle.Y);
					UnsafeNativeMethods.ClientToScreen(new HandleRef(this.ParentCheckedListBox, this.ParentCheckedListBox.Handle), point);
					return new Rectangle(point.x, point.y, itemRectangle.Width, itemRectangle.Height);
				}
			}

			// Token: 0x17001491 RID: 5265
			// (get) Token: 0x06005672 RID: 22130 RVA: 0x0016A157 File Offset: 0x00168357
			public override string DefaultAction
			{
				get
				{
					if (this.ParentCheckedListBox.GetItemChecked(this.index))
					{
						return SR.GetString("AccessibleActionUncheck");
					}
					return SR.GetString("AccessibleActionCheck");
				}
			}

			// Token: 0x17001492 RID: 5266
			// (get) Token: 0x06005673 RID: 22131 RVA: 0x0016A181 File Offset: 0x00168381
			private CheckedListBox ParentCheckedListBox
			{
				get
				{
					return (CheckedListBox)this.parent.Owner;
				}
			}

			// Token: 0x17001493 RID: 5267
			// (get) Token: 0x06005674 RID: 22132 RVA: 0x0016A193 File Offset: 0x00168393
			// (set) Token: 0x06005675 RID: 22133 RVA: 0x0016A19B File Offset: 0x0016839B
			public override string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					this.name = value;
				}
			}

			// Token: 0x17001494 RID: 5268
			// (get) Token: 0x06005676 RID: 22134 RVA: 0x0016A1A4 File Offset: 0x001683A4
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.parent;
				}
			}

			// Token: 0x17001495 RID: 5269
			// (get) Token: 0x06005677 RID: 22135 RVA: 0x0016A1AC File Offset: 0x001683AC
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.CheckButton;
				}
			}

			// Token: 0x17001496 RID: 5270
			// (get) Token: 0x06005678 RID: 22136 RVA: 0x0016A1B0 File Offset: 0x001683B0
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Focusable | AccessibleStates.Selectable;
					switch (this.ParentCheckedListBox.GetItemCheckState(this.index))
					{
					case CheckState.Checked:
						accessibleStates |= AccessibleStates.Checked;
						break;
					case CheckState.Indeterminate:
						accessibleStates |= AccessibleStates.Mixed;
						break;
					}
					if (this.ParentCheckedListBox.SelectedIndex == this.index)
					{
						accessibleStates |= (AccessibleStates.Selected | AccessibleStates.Focused);
					}
					if (AccessibilityImprovements.Level3 && this.ParentCheckedListBox.Focused && this.ParentCheckedListBox.SelectedIndex == -1)
					{
						accessibleStates |= AccessibleStates.Focused;
					}
					return accessibleStates;
				}
			}

			// Token: 0x17001497 RID: 5271
			// (get) Token: 0x06005679 RID: 22137 RVA: 0x0016A234 File Offset: 0x00168434
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.ParentCheckedListBox.GetItemChecked(this.index).ToString();
				}
			}

			// Token: 0x0600567A RID: 22138 RVA: 0x0016A25A File Offset: 0x0016845A
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				this.ParentCheckedListBox.SetItemChecked(this.index, !this.ParentCheckedListBox.GetItemChecked(this.index));
			}

			// Token: 0x0600567B RID: 22139 RVA: 0x0016A284 File Offset: 0x00168484
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation direction)
			{
				if ((direction == AccessibleNavigation.Down || direction == AccessibleNavigation.Next) && this.index < this.parent.GetChildCount() - 1)
				{
					return this.parent.GetChild(this.index + 1);
				}
				if ((direction == AccessibleNavigation.Up || direction == AccessibleNavigation.Previous) && this.index > 0)
				{
					return this.parent.GetChild(this.index - 1);
				}
				return base.Navigate(direction);
			}

			// Token: 0x0600567C RID: 22140 RVA: 0x0016A2F0 File Offset: 0x001684F0
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void Select(AccessibleSelection flags)
			{
				try
				{
					this.ParentCheckedListBox.AccessibilityObject.GetSystemIAccessibleInternal().accSelect((int)flags, this.index + 1);
				}
				catch (ArgumentException)
				{
				}
			}

			// Token: 0x040037EE RID: 14318
			private string name;

			// Token: 0x040037EF RID: 14319
			private int index;

			// Token: 0x040037F0 RID: 14320
			private CheckedListBox.CheckedListBoxAccessibleObject parent;
		}
	}
}
