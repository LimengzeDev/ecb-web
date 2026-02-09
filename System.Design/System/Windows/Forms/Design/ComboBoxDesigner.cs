using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002A3 RID: 675
	internal class ComboBoxDesigner : ControlDesigner
	{
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x00094750 File Offset: 0x00092950
		public override IList SnapLines
		{
			get
			{
				ArrayList arrayList = base.SnapLines as ArrayList;
				int num = DesignerUtils.GetTextBaseline(this.Control, ContentAlignment.TopLeft);
				num += 3;
				arrayList.Add(new SnapLine(SnapLineType.Baseline, num, SnapLinePriority.Medium));
				return arrayList;
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0009478A File Offset: 0x0009298A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.propChanged != null)
			{
				((ComboBox)this.Control).StyleChanged -= this.propChanged;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x000947B4 File Offset: 0x000929B4
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			base.AutoResizeHandles = true;
			this.propChanged = new EventHandler(this.OnControlPropertyChanged);
			((ComboBox)this.Control).StyleChanged += this.propChanged;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x000947EC File Offset: 0x000929EC
		public override void InitializeNewComponent(IDictionary defaultValues)
		{
			base.InitializeNewComponent(defaultValues);
			((ComboBox)base.Component).FormattingEnabled = true;
			PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(base.Component)["Text"];
			if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(string) && !propertyDescriptor.IsReadOnly && propertyDescriptor.IsBrowsable)
			{
				propertyDescriptor.SetValue(base.Component, "");
			}
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x00094862 File Offset: 0x00092A62
		private void OnControlPropertyChanged(object sender, EventArgs e)
		{
			if (base.BehaviorService != null)
			{
				base.BehaviorService.SyncSelection();
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x00094878 File Offset: 0x00092A78
		public override SelectionRules SelectionRules
		{
			get
			{
				SelectionRules selectionRules = base.SelectionRules;
				object component = base.Component;
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(component)["DropDownStyle"];
				if (propertyDescriptor != null)
				{
					ComboBoxStyle comboBoxStyle = (ComboBoxStyle)propertyDescriptor.GetValue(component);
					if (comboBoxStyle == ComboBoxStyle.DropDown || comboBoxStyle == ComboBoxStyle.DropDownList)
					{
						selectionRules &= ~(SelectionRules.TopSizeable | SelectionRules.BottomSizeable);
					}
				}
				return selectionRules;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x000948C2 File Offset: 0x00092AC2
		public override DesignerActionListCollection ActionLists
		{
			get
			{
				if (this._actionLists == null)
				{
					this._actionLists = new DesignerActionListCollection();
					this._actionLists.Add(new ListControlBoundActionList(this));
				}
				return this._actionLists;
			}
		}

		// Token: 0x040015C7 RID: 5575
		private EventHandler propChanged;

		// Token: 0x040015C8 RID: 5576
		private DesignerActionListCollection _actionLists;
	}
}
