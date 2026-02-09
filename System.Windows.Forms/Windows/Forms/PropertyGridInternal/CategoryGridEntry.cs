using System;
using System.Collections;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x0200047B RID: 1147
	internal class CategoryGridEntry : GridEntry
	{
		// Token: 0x06004D35 RID: 19765 RVA: 0x0013CA74 File Offset: 0x0013AC74
		public CategoryGridEntry(PropertyGrid ownerGrid, GridEntry peParent, string name, GridEntry[] childGridEntries) : base(ownerGrid, peParent)
		{
			this.name = name;
			if (CategoryGridEntry.categoryStates == null)
			{
				CategoryGridEntry.categoryStates = new Hashtable();
			}
			Hashtable obj = CategoryGridEntry.categoryStates;
			lock (obj)
			{
				if (!CategoryGridEntry.categoryStates.ContainsKey(name))
				{
					CategoryGridEntry.categoryStates.Add(name, true);
				}
			}
			this.IsExpandable = true;
			for (int i = 0; i < childGridEntries.Length; i++)
			{
				childGridEntries[i].ParentGridEntry = this;
			}
			base.ChildCollection = new GridEntryCollection(this, childGridEntries);
			Hashtable obj2 = CategoryGridEntry.categoryStates;
			lock (obj2)
			{
				this.InternalExpanded = (bool)CategoryGridEntry.categoryStates[name];
			}
			this.SetFlag(64, true);
		}

		// Token: 0x1700130F RID: 4879
		// (get) Token: 0x06004D36 RID: 19766 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool HasValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x0013CB64 File Offset: 0x0013AD64
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.backBrush != null)
				{
					this.backBrush.Dispose();
					this.backBrush = null;
				}
				if (base.ChildCollection != null)
				{
					base.ChildCollection = null;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06004D38 RID: 19768 RVA: 0x0000704A File Offset: 0x0000524A
		public override void DisposeChildren()
		{
		}

		// Token: 0x17001310 RID: 4880
		// (get) Token: 0x06004D39 RID: 19769 RVA: 0x0013CB99 File Offset: 0x0013AD99
		public override int PropertyDepth
		{
			get
			{
				return base.PropertyDepth - 1;
			}
		}

		// Token: 0x06004D3A RID: 19770 RVA: 0x0013CBA3 File Offset: 0x0013ADA3
		protected override GridEntry.GridEntryAccessibleObject GetAccessibilityObject()
		{
			if (AccessibilityImprovements.Level3)
			{
				return new CategoryGridEntry.CategoryGridEntryAccessibleObject(this);
			}
			return base.GetAccessibilityObject();
		}

		// Token: 0x06004D3B RID: 19771 RVA: 0x0013CBB9 File Offset: 0x0013ADB9
		protected override Brush GetBackgroundBrush(Graphics g)
		{
			return this.GridEntryHost.GetLineBrush(g);
		}

		// Token: 0x17001311 RID: 4881
		// (get) Token: 0x06004D3C RID: 19772 RVA: 0x0013CBC7 File Offset: 0x0013ADC7
		protected override Color LabelTextColor
		{
			get
			{
				return this.ownerGrid.CategoryForeColor;
			}
		}

		// Token: 0x17001312 RID: 4882
		// (get) Token: 0x06004D3D RID: 19773 RVA: 0x0013CBD4 File Offset: 0x0013ADD4
		public override bool Expandable
		{
			get
			{
				return !this.GetFlagSet(524288);
			}
		}

		// Token: 0x17001313 RID: 4883
		// (set) Token: 0x06004D3E RID: 19774 RVA: 0x0013CBE4 File Offset: 0x0013ADE4
		internal override bool InternalExpanded
		{
			set
			{
				base.InternalExpanded = value;
				Hashtable obj = CategoryGridEntry.categoryStates;
				lock (obj)
				{
					CategoryGridEntry.categoryStates[this.name] = value;
				}
			}
		}

		// Token: 0x17001314 RID: 4884
		// (get) Token: 0x06004D3F RID: 19775 RVA: 0x0000E244 File Offset: 0x0000C444
		public override GridItemType GridItemType
		{
			get
			{
				return GridItemType.Category;
			}
		}

		// Token: 0x17001315 RID: 4885
		// (get) Token: 0x06004D40 RID: 19776 RVA: 0x0000DE8C File Offset: 0x0000C08C
		public override string HelpKeyword
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001316 RID: 4886
		// (get) Token: 0x06004D41 RID: 19777 RVA: 0x0013CC3C File Offset: 0x0013AE3C
		public override string PropertyLabel
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17001317 RID: 4887
		// (get) Token: 0x06004D42 RID: 19778 RVA: 0x0013CC44 File Offset: 0x0013AE44
		internal override int PropertyLabelIndent
		{
			get
			{
				PropertyGridView gridEntryHost = this.GridEntryHost;
				return 1 + gridEntryHost.GetOutlineIconSize() + 5 + base.PropertyDepth * gridEntryHost.GetDefaultOutlineIndent();
			}
		}

		// Token: 0x06004D43 RID: 19779 RVA: 0x000E93BC File Offset: 0x000E75BC
		public override string GetPropertyTextValue(object o)
		{
			return "";
		}

		// Token: 0x17001318 RID: 4888
		// (get) Token: 0x06004D44 RID: 19780 RVA: 0x0013CC70 File Offset: 0x0013AE70
		public override Type PropertyType
		{
			get
			{
				return typeof(void);
			}
		}

		// Token: 0x06004D45 RID: 19781 RVA: 0x0013CC7C File Offset: 0x0013AE7C
		public override object GetChildValueOwner(GridEntry childEntry)
		{
			return this.ParentGridEntry.GetChildValueOwner(childEntry);
		}

		// Token: 0x06004D46 RID: 19782 RVA: 0x0000E244 File Offset: 0x0000C444
		protected override bool CreateChildren(bool diffOldChildren)
		{
			return true;
		}

		// Token: 0x06004D47 RID: 19783 RVA: 0x0013CC8C File Offset: 0x0013AE8C
		public override string GetTestingInfo()
		{
			string str = "object = (";
			str += base.FullLabel;
			return str + "), Category = (" + this.PropertyLabel + ")";
		}

		// Token: 0x06004D48 RID: 19784 RVA: 0x0013CCC4 File Offset: 0x0013AEC4
		public override void PaintLabel(Graphics g, Rectangle rect, Rectangle clipRect, bool selected, bool paintFullLabel)
		{
			base.PaintLabel(g, rect, clipRect, false, true);
			if (selected && this.hasFocus)
			{
				bool boldFont = (this.Flags & 64) != 0;
				Font font = base.GetFont(boldFont);
				int labelTextWidth = base.GetLabelTextWidth(this.PropertyLabel, g, font);
				int x = this.PropertyLabelIndent - 2;
				Rectangle rectangle = new Rectangle(x, rect.Y, labelTextWidth + 3, rect.Height - 1);
				if (SystemInformation.HighContrast && !base.OwnerGrid.developerOverride && AccessibilityImprovements.Level1)
				{
					ControlPaint.DrawFocusRectangle(g, rectangle, SystemColors.ControlText, base.OwnerGrid.LineColor);
				}
				else
				{
					ControlPaint.DrawFocusRectangle(g, rectangle);
				}
			}
			if (this.parentPE.GetChildIndex(this) > 0)
			{
				using (Pen pen = new Pen(this.ownerGrid.CategorySplitterColor, 1f))
				{
					g.DrawLine(pen, rect.X - 1, rect.Y - 1, rect.Width + 2, rect.Y - 1);
				}
			}
		}

		// Token: 0x06004D49 RID: 19785 RVA: 0x0013CDE4 File Offset: 0x0013AFE4
		public override void PaintValue(object val, Graphics g, Rectangle rect, Rectangle clipRect, GridEntry.PaintValueFlags paintFlags)
		{
			base.PaintValue(val, g, rect, clipRect, paintFlags & ~GridEntry.PaintValueFlags.DrawSelected);
			if (this.parentPE.GetChildIndex(this) > 0)
			{
				using (Pen pen = new Pen(this.ownerGrid.CategorySplitterColor, 1f))
				{
					g.DrawLine(pen, rect.X - 2, rect.Y - 1, rect.Width + 1, rect.Y - 1);
				}
			}
		}

		// Token: 0x06004D4A RID: 19786 RVA: 0x0013CE70 File Offset: 0x0013B070
		internal override bool NotifyChildValue(GridEntry pe, int type)
		{
			return this.parentPE.NotifyChildValue(pe, type);
		}

		// Token: 0x040032E8 RID: 13032
		internal string name;

		// Token: 0x040032E9 RID: 13033
		private Brush backBrush;

		// Token: 0x040032EA RID: 13034
		private static Hashtable categoryStates;

		// Token: 0x02000824 RID: 2084
		[ComVisible(true)]
		internal class CategoryGridEntryAccessibleObject : GridEntry.GridEntryAccessibleObject
		{
			// Token: 0x06006E89 RID: 28297 RVA: 0x00194BB0 File Offset: 0x00192DB0
			public CategoryGridEntryAccessibleObject(CategoryGridEntry owningCategoryGridEntry) : base(owningCategoryGridEntry)
			{
				this._owningCategoryGridEntry = owningCategoryGridEntry;
			}

			// Token: 0x06006E8A RID: 28298 RVA: 0x00194BC0 File Offset: 0x00192DC0
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				PropertyGridView.PropertyGridViewAccessibleObject propertyGridViewAccessibleObject = (PropertyGridView.PropertyGridViewAccessibleObject)this.Parent;
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return this.Parent;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					return propertyGridViewAccessibleObject.GetNextCategory(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.PreviousSibling:
					return propertyGridViewAccessibleObject.GetPreviousCategory(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.FirstChild:
					return propertyGridViewAccessibleObject.GetFirstChildProperty(this._owningCategoryGridEntry);
				case UnsafeNativeMethods.NavigateDirection.LastChild:
					return propertyGridViewAccessibleObject.GetLastChildProperty(this._owningCategoryGridEntry);
				default:
					return base.FragmentNavigate(direction);
				}
			}

			// Token: 0x06006E8B RID: 28299 RVA: 0x00194C37 File Offset: 0x00192E37
			internal override bool IsPatternSupported(int patternId)
			{
				return (AccessibilityImprovements.Level4 && (patternId == 10007 || patternId == 10013)) || base.IsPatternSupported(patternId);
			}

			// Token: 0x06006E8C RID: 28300 RVA: 0x00194C59 File Offset: 0x00192E59
			internal override object GetPropertyValue(int propertyID)
			{
				if (AccessibilityImprovements.Level4 && propertyID == 30003)
				{
					return 50024;
				}
				return base.GetPropertyValue(propertyID);
			}

			// Token: 0x170017DC RID: 6108
			// (get) Token: 0x06006E8D RID: 28301 RVA: 0x00194C7C File Offset: 0x00192E7C
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.ButtonDropDownGrid;
				}
			}

			// Token: 0x170017DD RID: 6109
			// (get) Token: 0x06006E8E RID: 28302 RVA: 0x00194C80 File Offset: 0x00192E80
			internal override int Row
			{
				get
				{
					if (!AccessibilityImprovements.Level4)
					{
						return base.Row;
					}
					PropertyGridView.PropertyGridViewAccessibleObject propertyGridViewAccessibleObject = this.Parent as PropertyGridView.PropertyGridViewAccessibleObject;
					if (propertyGridViewAccessibleObject == null)
					{
						return -1;
					}
					PropertyGridView propertyGridView = propertyGridViewAccessibleObject.Owner as PropertyGridView;
					if (propertyGridView == null || propertyGridView.OwnerGrid == null || !propertyGridView.OwnerGrid.SortedByCategories)
					{
						return -1;
					}
					GridEntryCollection topLevelGridEntries = propertyGridView.TopLevelGridEntries;
					if (topLevelGridEntries == null)
					{
						return -1;
					}
					int num = 0;
					foreach (object obj in topLevelGridEntries)
					{
						if (this._owningCategoryGridEntry == obj)
						{
							return num;
						}
						if (obj is CategoryGridEntry)
						{
							num++;
						}
					}
					return -1;
				}
			}

			// Token: 0x04004268 RID: 17000
			private CategoryGridEntry _owningCategoryGridEntry;
		}
	}
}
