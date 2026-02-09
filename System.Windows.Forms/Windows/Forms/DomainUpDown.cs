using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000222 RID: 546
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Items")]
	[DefaultEvent("SelectedItemChanged")]
	[DefaultBindingProperty("SelectedItem")]
	[SRDescription("DescriptionDomainUpDown")]
	public class DomainUpDown : UpDownBase
	{
		// Token: 0x06002128 RID: 8488 RVA: 0x000A41AD File Offset: 0x000A23AD
		public DomainUpDown()
		{
			base.SetState2(2048, true);
			this.Text = string.Empty;
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002129 RID: 8489 RVA: 0x000A41E9 File Offset: 0x000A23E9
		[SRCategory("CatData")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SRDescription("DomainUpDownItemsDescr")]
		[Localizable(true)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		public DomainUpDown.DomainUpDownItemCollection Items
		{
			get
			{
				if (this.domainItems == null)
				{
					this.domainItems = new DomainUpDown.DomainUpDownItemCollection(this);
				}
				return this.domainItems;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x0002057A File Offset: 0x0001E77A
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x00020582 File Offset: 0x0001E782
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

		// Token: 0x1400017C RID: 380
		// (add) Token: 0x0600212C RID: 8492 RVA: 0x0002058B File Offset: 0x0001E78B
		// (remove) Token: 0x0600212D RID: 8493 RVA: 0x00020594 File Offset: 0x0001E794
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler PaddingChanged
		{
			add
			{
				base.PaddingChanged += value;
			}
			remove
			{
				base.PaddingChanged -= value;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x000A4205 File Offset: 0x000A2405
		// (set) Token: 0x0600212F RID: 8495 RVA: 0x000A4218 File Offset: 0x000A2418
		[Browsable(false)]
		[DefaultValue(-1)]
		[SRCategory("CatAppearance")]
		[SRDescription("DomainUpDownSelectedIndexDescr")]
		public int SelectedIndex
		{
			get
			{
				if (base.UserEdit)
				{
					return -1;
				}
				return this.domainIndex;
			}
			set
			{
				if (value < -1 || value >= this.Items.Count)
				{
					throw new ArgumentOutOfRangeException("SelectedIndex", SR.GetString("InvalidArgument", new object[]
					{
						"SelectedIndex",
						value.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (value != this.SelectedIndex)
				{
					this.SelectIndex(value);
				}
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x000A427C File Offset: 0x000A247C
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x000A42A4 File Offset: 0x000A24A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("DomainUpDownSelectedItemDescr")]
		public object SelectedItem
		{
			get
			{
				int selectedIndex = this.SelectedIndex;
				if (selectedIndex != -1)
				{
					return this.Items[selectedIndex];
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.SelectedIndex = -1;
					return;
				}
				for (int i = 0; i < this.Items.Count; i++)
				{
					if (value != null && value.Equals(this.Items[i]))
					{
						this.SelectedIndex = i;
						return;
					}
				}
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x000A42F1 File Offset: 0x000A24F1
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x000A42F9 File Offset: 0x000A24F9
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("DomainUpDownSortedDescr")]
		public bool Sorted
		{
			get
			{
				return this.sorted;
			}
			set
			{
				this.sorted = value;
				if (this.sorted)
				{
					this.SortDomainItems();
				}
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x000A4310 File Offset: 0x000A2510
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x000A4318 File Offset: 0x000A2518
		[SRCategory("CatBehavior")]
		[Localizable(true)]
		[DefaultValue(false)]
		[SRDescription("DomainUpDownWrapDescr")]
		public bool Wrap
		{
			get
			{
				return this.wrap;
			}
			set
			{
				this.wrap = value;
			}
		}

		// Token: 0x1400017D RID: 381
		// (add) Token: 0x06002136 RID: 8502 RVA: 0x000A4321 File Offset: 0x000A2521
		// (remove) Token: 0x06002137 RID: 8503 RVA: 0x000A433A File Offset: 0x000A253A
		[SRCategory("CatBehavior")]
		[SRDescription("DomainUpDownOnSelectedItemChangedDescr")]
		public event EventHandler SelectedItemChanged
		{
			add
			{
				this.onSelectedItemChanged = (EventHandler)Delegate.Combine(this.onSelectedItemChanged, value);
			}
			remove
			{
				this.onSelectedItemChanged = (EventHandler)Delegate.Remove(this.onSelectedItemChanged, value);
			}
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000A4353 File Offset: 0x000A2553
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DomainUpDown.DomainUpDownAccessibleObject(this);
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000A435C File Offset: 0x000A255C
		public override void DownButton()
		{
			if (this.domainItems == null)
			{
				return;
			}
			if (this.domainItems.Count <= 0)
			{
				return;
			}
			int num = -1;
			if (base.UserEdit)
			{
				num = this.MatchIndex(this.Text, false, this.domainIndex);
			}
			if (num != -1)
			{
				if (LocalAppContextSwitches.UseLegacyDomainUpDownControlScrolling)
				{
					this.SelectIndex(num);
					return;
				}
				this.domainIndex = num;
			}
			if (this.domainIndex < this.domainItems.Count - 1)
			{
				this.SelectIndex(this.domainIndex + 1);
				return;
			}
			if (this.Wrap)
			{
				this.SelectIndex(0);
			}
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000A43EE File Offset: 0x000A25EE
		internal int MatchIndex(string text, bool complete)
		{
			return this.MatchIndex(text, complete, this.domainIndex);
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000A4400 File Offset: 0x000A2600
		internal int MatchIndex(string text, bool complete, int startPosition)
		{
			if (this.domainItems == null)
			{
				return -1;
			}
			if (text.Length < 1)
			{
				return -1;
			}
			if (this.domainItems.Count <= 0)
			{
				return -1;
			}
			if (startPosition < 0)
			{
				startPosition = this.domainItems.Count - 1;
			}
			if (startPosition >= this.domainItems.Count)
			{
				startPosition = 0;
			}
			int num = startPosition;
			int result = -1;
			if (!complete)
			{
				text = text.ToUpper(CultureInfo.InvariantCulture);
			}
			bool flag;
			do
			{
				if (complete)
				{
					flag = this.Items[num].ToString().Equals(text);
				}
				else
				{
					flag = this.Items[num].ToString().ToUpper(CultureInfo.InvariantCulture).StartsWith(text);
				}
				if (flag)
				{
					result = num;
				}
				num++;
				if (num >= this.domainItems.Count)
				{
					num = 0;
				}
			}
			while (!flag && num != startPosition);
			return result;
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x000A44CC File Offset: 0x000A26CC
		protected override void OnChanged(object source, EventArgs e)
		{
			this.OnSelectedItemChanged(source, e);
		}

		// Token: 0x0600213D RID: 8509 RVA: 0x000A44D8 File Offset: 0x000A26D8
		protected override void OnTextBoxKeyPress(object source, KeyPressEventArgs e)
		{
			if (base.ReadOnly)
			{
				char[] array = new char[]
				{
					e.KeyChar
				};
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(array[0]);
				if (unicodeCategory == UnicodeCategory.LetterNumber || unicodeCategory == UnicodeCategory.LowercaseLetter || unicodeCategory == UnicodeCategory.DecimalDigitNumber || unicodeCategory == UnicodeCategory.MathSymbol || unicodeCategory == UnicodeCategory.OtherLetter || unicodeCategory == UnicodeCategory.OtherNumber || unicodeCategory == UnicodeCategory.UppercaseLetter)
				{
					int num = this.MatchIndex(new string(array), false, this.domainIndex + 1);
					if (num != -1)
					{
						this.SelectIndex(num);
					}
					e.Handled = true;
				}
			}
			base.OnTextBoxKeyPress(source, e);
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x000A4554 File Offset: 0x000A2754
		protected void OnSelectedItemChanged(object source, EventArgs e)
		{
			if (this.onSelectedItemChanged != null)
			{
				this.onSelectedItemChanged(this, e);
			}
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x000A456C File Offset: 0x000A276C
		private void SelectIndex(int index)
		{
			if (this.domainItems == null || index < -1 || index >= this.domainItems.Count)
			{
				index = -1;
				return;
			}
			this.domainIndex = index;
			if (this.domainIndex >= 0)
			{
				this.stringValue = this.domainItems[this.domainIndex].ToString();
				base.UserEdit = false;
				this.UpdateEditText();
				return;
			}
			base.UserEdit = true;
		}

		// Token: 0x06002140 RID: 8512 RVA: 0x000A45D8 File Offset: 0x000A27D8
		private void SortDomainItems()
		{
			if (this.inSort)
			{
				return;
			}
			this.inSort = true;
			try
			{
				if (this.sorted)
				{
					if (this.domainItems != null)
					{
						ArrayList.Adapter(this.domainItems).Sort(new DomainUpDown.DomainUpDownItemCompare());
						if (!base.UserEdit)
						{
							int num = this.MatchIndex(this.stringValue, true);
							if (num != -1)
							{
								this.SelectIndex(num);
							}
						}
					}
				}
			}
			finally
			{
				this.inSort = false;
			}
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x000A4658 File Offset: 0x000A2858
		public override string ToString()
		{
			string text = base.ToString();
			if (this.Items != null)
			{
				text = text + ", Items.Count: " + this.Items.Count.ToString(CultureInfo.CurrentCulture);
				text = text + ", SelectedIndex: " + this.SelectedIndex.ToString(CultureInfo.CurrentCulture);
			}
			return text;
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x000A46B8 File Offset: 0x000A28B8
		public override void UpButton()
		{
			if (this.domainItems == null)
			{
				return;
			}
			if (this.domainItems.Count <= 0)
			{
				return;
			}
			if (this.domainIndex == -1 && LocalAppContextSwitches.UseLegacyDomainUpDownControlScrolling)
			{
				return;
			}
			int num = -1;
			if (base.UserEdit)
			{
				num = this.MatchIndex(this.Text, false, this.domainIndex);
			}
			if (num != -1)
			{
				if (LocalAppContextSwitches.UseLegacyDomainUpDownControlScrolling)
				{
					this.SelectIndex(num);
					return;
				}
				this.domainIndex = num;
			}
			if (this.domainIndex > 0)
			{
				this.SelectIndex(this.domainIndex - 1);
				return;
			}
			if (this.Wrap)
			{
				this.SelectIndex(this.domainItems.Count - 1);
			}
		}

		// Token: 0x06002143 RID: 8515 RVA: 0x000A475B File Offset: 0x000A295B
		protected override void UpdateEditText()
		{
			base.UserEdit = false;
			base.ChangingText = true;
			this.Text = this.stringValue;
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000A4778 File Offset: 0x000A2978
		internal override Size GetPreferredSizeCore(Size proposedConstraints)
		{
			int preferredHeight = base.PreferredHeight;
			int width = LayoutUtils.OldGetLargestStringSizeInCollection(this.Font, this.Items).Width;
			width = base.SizeFromClientSize(width, preferredHeight).Width + this.upDownButtons.Width;
			return new Size(width, preferredHeight) + this.Padding.Size;
		}

		// Token: 0x04000E51 RID: 3665
		private static readonly string DefaultValue = "";

		// Token: 0x04000E52 RID: 3666
		private static readonly bool DefaultWrap = false;

		// Token: 0x04000E53 RID: 3667
		private DomainUpDown.DomainUpDownItemCollection domainItems;

		// Token: 0x04000E54 RID: 3668
		private string stringValue = DomainUpDown.DefaultValue;

		// Token: 0x04000E55 RID: 3669
		private int domainIndex = -1;

		// Token: 0x04000E56 RID: 3670
		private bool sorted;

		// Token: 0x04000E57 RID: 3671
		private bool wrap = DomainUpDown.DefaultWrap;

		// Token: 0x04000E58 RID: 3672
		private EventHandler onSelectedItemChanged;

		// Token: 0x04000E59 RID: 3673
		private bool inSort;

		// Token: 0x020005C7 RID: 1479
		public class DomainUpDownItemCollection : ArrayList
		{
			// Token: 0x06005A35 RID: 23093 RVA: 0x0017C604 File Offset: 0x0017A804
			internal DomainUpDownItemCollection(DomainUpDown owner)
			{
				this.owner = owner;
			}

			// Token: 0x170015D4 RID: 5588
			[Browsable(false)]
			[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
			public override object this[int index]
			{
				get
				{
					return base[index];
				}
				set
				{
					base[index] = value;
					if (this.owner.SelectedIndex == index)
					{
						this.owner.SelectIndex(index);
					}
					if (this.owner.Sorted)
					{
						this.owner.SortDomainItems();
					}
				}
			}

			// Token: 0x06005A38 RID: 23096 RVA: 0x0017C658 File Offset: 0x0017A858
			public override int Add(object item)
			{
				int result = base.Add(item);
				if (this.owner.Sorted)
				{
					this.owner.SortDomainItems();
				}
				return result;
			}

			// Token: 0x06005A39 RID: 23097 RVA: 0x0017C688 File Offset: 0x0017A888
			public override void Remove(object item)
			{
				int num = this.IndexOf(item);
				if (num == -1)
				{
					throw new ArgumentOutOfRangeException("item", SR.GetString("InvalidArgument", new object[]
					{
						"item",
						item.ToString()
					}));
				}
				this.RemoveAt(num);
			}

			// Token: 0x06005A3A RID: 23098 RVA: 0x0017C6D4 File Offset: 0x0017A8D4
			public override void RemoveAt(int item)
			{
				base.RemoveAt(item);
				if (item < this.owner.domainIndex)
				{
					this.owner.SelectIndex(this.owner.domainIndex - 1);
					return;
				}
				if (item == this.owner.domainIndex)
				{
					this.owner.SelectIndex(-1);
				}
			}

			// Token: 0x06005A3B RID: 23099 RVA: 0x0017C729 File Offset: 0x0017A929
			public override void Insert(int index, object item)
			{
				base.Insert(index, item);
				if (this.owner.Sorted)
				{
					this.owner.SortDomainItems();
				}
			}

			// Token: 0x04003952 RID: 14674
			private DomainUpDown owner;
		}

		// Token: 0x020005C8 RID: 1480
		private sealed class DomainUpDownItemCompare : IComparer
		{
			// Token: 0x06005A3C RID: 23100 RVA: 0x0017C74B File Offset: 0x0017A94B
			public int Compare(object p, object q)
			{
				if (p == q)
				{
					return 0;
				}
				if (p == null || q == null)
				{
					return 0;
				}
				return string.Compare(p.ToString(), q.ToString(), false, CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x020005C9 RID: 1481
		[ComVisible(true)]
		public class DomainUpDownAccessibleObject : Control.ControlAccessibleObject
		{
			// Token: 0x06005A3E RID: 23102 RVA: 0x000937C2 File Offset: 0x000919C2
			public DomainUpDownAccessibleObject(Control owner) : base(owner)
			{
			}

			// Token: 0x170015D5 RID: 5589
			// (get) Token: 0x06005A3F RID: 23103 RVA: 0x0017C774 File Offset: 0x0017A974
			// (set) Token: 0x06005A40 RID: 23104 RVA: 0x000A0754 File Offset: 0x0009E954
			public override string Name
			{
				get
				{
					string name = base.Name;
					return ((DomainUpDown)base.Owner).GetAccessibleName(name);
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x170015D6 RID: 5590
			// (get) Token: 0x06005A41 RID: 23105 RVA: 0x0017C799 File Offset: 0x0017A999
			private DomainUpDown.DomainItemListAccessibleObject ItemList
			{
				get
				{
					if (this.itemList == null)
					{
						this.itemList = new DomainUpDown.DomainItemListAccessibleObject(this);
					}
					return this.itemList;
				}
			}

			// Token: 0x170015D7 RID: 5591
			// (get) Token: 0x06005A42 RID: 23106 RVA: 0x0017C7B8 File Offset: 0x0017A9B8
			public override AccessibleRole Role
			{
				get
				{
					AccessibleRole accessibleRole = base.Owner.AccessibleRole;
					if (accessibleRole != AccessibleRole.Default)
					{
						return accessibleRole;
					}
					if (AccessibilityImprovements.Level1)
					{
						return AccessibleRole.SpinButton;
					}
					return AccessibleRole.ComboBox;
				}
			}

			// Token: 0x06005A43 RID: 23107 RVA: 0x0017C7E4 File Offset: 0x0017A9E4
			public override AccessibleObject GetChild(int index)
			{
				switch (index)
				{
				case 0:
					return ((UpDownBase)base.Owner).TextBox.AccessibilityObject.Parent;
				case 1:
					return ((UpDownBase)base.Owner).UpDownButtonsInternal.AccessibilityObject.Parent;
				case 2:
					return this.ItemList;
				default:
					return null;
				}
			}

			// Token: 0x06005A44 RID: 23108 RVA: 0x0001BC73 File Offset: 0x00019E73
			public override int GetChildCount()
			{
				return 3;
			}

			// Token: 0x04003953 RID: 14675
			private DomainUpDown.DomainItemListAccessibleObject itemList;
		}

		// Token: 0x020005CA RID: 1482
		internal class DomainItemListAccessibleObject : AccessibleObject
		{
			// Token: 0x06005A45 RID: 23109 RVA: 0x0017C843 File Offset: 0x0017AA43
			public DomainItemListAccessibleObject(DomainUpDown.DomainUpDownAccessibleObject parent)
			{
				this.parent = parent;
			}

			// Token: 0x170015D8 RID: 5592
			// (get) Token: 0x06005A46 RID: 23110 RVA: 0x0017C854 File Offset: 0x0017AA54
			// (set) Token: 0x06005A47 RID: 23111 RVA: 0x0016B474 File Offset: 0x00169674
			public override string Name
			{
				get
				{
					string name = base.Name;
					if (name == null || name.Length == 0)
					{
						return "Items";
					}
					return name;
				}
				set
				{
					base.Name = value;
				}
			}

			// Token: 0x170015D9 RID: 5593
			// (get) Token: 0x06005A48 RID: 23112 RVA: 0x0017C87A File Offset: 0x0017AA7A
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.parent;
				}
			}

			// Token: 0x170015DA RID: 5594
			// (get) Token: 0x06005A49 RID: 23113 RVA: 0x00172DED File Offset: 0x00170FED
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.List;
				}
			}

			// Token: 0x170015DB RID: 5595
			// (get) Token: 0x06005A4A RID: 23114 RVA: 0x0017C882 File Offset: 0x0017AA82
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.Invisible | AccessibleStates.Offscreen;
				}
			}

			// Token: 0x06005A4B RID: 23115 RVA: 0x0017C889 File Offset: 0x0017AA89
			public override AccessibleObject GetChild(int index)
			{
				if (index >= 0 && index < this.GetChildCount())
				{
					return new DomainUpDown.DomainItemAccessibleObject(((DomainUpDown)this.parent.Owner).Items[index].ToString(), this);
				}
				return null;
			}

			// Token: 0x06005A4C RID: 23116 RVA: 0x0017C8C0 File Offset: 0x0017AAC0
			public override int GetChildCount()
			{
				return ((DomainUpDown)this.parent.Owner).Items.Count;
			}

			// Token: 0x04003954 RID: 14676
			private DomainUpDown.DomainUpDownAccessibleObject parent;
		}

		// Token: 0x020005CB RID: 1483
		[ComVisible(true)]
		public class DomainItemAccessibleObject : AccessibleObject
		{
			// Token: 0x06005A4D RID: 23117 RVA: 0x0017C8DC File Offset: 0x0017AADC
			public DomainItemAccessibleObject(string name, AccessibleObject parent)
			{
				this.name = name;
				this.parent = (DomainUpDown.DomainItemListAccessibleObject)parent;
			}

			// Token: 0x170015DC RID: 5596
			// (get) Token: 0x06005A4E RID: 23118 RVA: 0x0017C8F7 File Offset: 0x0017AAF7
			// (set) Token: 0x06005A4F RID: 23119 RVA: 0x0017C8FF File Offset: 0x0017AAFF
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

			// Token: 0x170015DD RID: 5597
			// (get) Token: 0x06005A50 RID: 23120 RVA: 0x0017C908 File Offset: 0x0017AB08
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.parent;
				}
			}

			// Token: 0x170015DE RID: 5598
			// (get) Token: 0x06005A51 RID: 23121 RVA: 0x0000E0F0 File Offset: 0x0000C2F0
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ListItem;
				}
			}

			// Token: 0x170015DF RID: 5599
			// (get) Token: 0x06005A52 RID: 23122 RVA: 0x0017C910 File Offset: 0x0017AB10
			public override AccessibleStates State
			{
				get
				{
					return AccessibleStates.Selectable;
				}
			}

			// Token: 0x170015E0 RID: 5600
			// (get) Token: 0x06005A53 RID: 23123 RVA: 0x0017C8F7 File Offset: 0x0017AAF7
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.name;
				}
			}

			// Token: 0x04003955 RID: 14677
			private string name;

			// Token: 0x04003956 RID: 14678
			private DomainUpDown.DomainItemListAccessibleObject parent;
		}
	}
}
