using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;

namespace System.Windows.Forms
{
	// Token: 0x0200037D RID: 893
	[ListBindable(false)]
	[DesignerSerializer("System.Windows.Forms.Design.TableLayoutControlCollectionCodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class TableLayoutControlCollection : Control.ControlCollection
	{
		// Token: 0x0600387D RID: 14461 RVA: 0x000FD998 File Offset: 0x000FBB98
		public TableLayoutControlCollection(TableLayoutPanel container) : base(container)
		{
			this._container = container;
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x000FD9A8 File Offset: 0x000FBBA8
		public TableLayoutPanel Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000FD9B0 File Offset: 0x000FBBB0
		public virtual void Add(Control control, int column, int row)
		{
			base.Add(control);
			this._container.SetColumn(control, column);
			this._container.SetRow(control, row);
		}

		// Token: 0x04002262 RID: 8802
		private TableLayoutPanel _container;
	}
}
