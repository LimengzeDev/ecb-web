using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x02000387 RID: 903
	[Editor("System.Windows.Forms.Design.StyleCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public abstract class TableLayoutStyleCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060038C8 RID: 14536 RVA: 0x000FE7C0 File Offset: 0x000FC9C0
		internal TableLayoutStyleCollection(IArrangedElement owner)
		{
			this._owner = owner;
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x000FE7DA File Offset: 0x000FC9DA
		internal IArrangedElement Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x060038CA RID: 14538 RVA: 0x0000DE8C File Offset: 0x0000C08C
		internal virtual string PropertyName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x000FE7E4 File Offset: 0x000FC9E4
		int IList.Add(object style)
		{
			this.EnsureNotOwned((TableLayoutStyle)style);
			((TableLayoutStyle)style).Owner = this.Owner;
			int result = this._innerList.Add(style);
			this.PerformLayoutIfOwned();
			return result;
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x000FE822 File Offset: 0x000FCA22
		public int Add(TableLayoutStyle style)
		{
			return ((IList)this).Add(style);
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x000FE82B File Offset: 0x000FCA2B
		void IList.Insert(int index, object style)
		{
			this.EnsureNotOwned((TableLayoutStyle)style);
			((TableLayoutStyle)style).Owner = this.Owner;
			this._innerList.Insert(index, style);
			this.PerformLayoutIfOwned();
		}

		// Token: 0x17000E2F RID: 3631
		object IList.this[int index]
		{
			get
			{
				return this._innerList[index];
			}
			set
			{
				TableLayoutStyle tableLayoutStyle = (TableLayoutStyle)value;
				this.EnsureNotOwned(tableLayoutStyle);
				tableLayoutStyle.Owner = this.Owner;
				this._innerList[index] = tableLayoutStyle;
				this.PerformLayoutIfOwned();
			}
		}

		// Token: 0x17000E30 RID: 3632
		public TableLayoutStyle this[int index]
		{
			get
			{
				return (TableLayoutStyle)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x060038D2 RID: 14546 RVA: 0x000FE8BE File Offset: 0x000FCABE
		void IList.Remove(object style)
		{
			((TableLayoutStyle)style).Owner = null;
			this._innerList.Remove(style);
			this.PerformLayoutIfOwned();
		}

		// Token: 0x060038D3 RID: 14547 RVA: 0x000FE8E0 File Offset: 0x000FCAE0
		public void Clear()
		{
			foreach (object obj in this._innerList)
			{
				TableLayoutStyle tableLayoutStyle = (TableLayoutStyle)obj;
				tableLayoutStyle.Owner = null;
			}
			this._innerList.Clear();
			this.PerformLayoutIfOwned();
		}

		// Token: 0x060038D4 RID: 14548 RVA: 0x000FE94C File Offset: 0x000FCB4C
		public void RemoveAt(int index)
		{
			TableLayoutStyle tableLayoutStyle = (TableLayoutStyle)this._innerList[index];
			tableLayoutStyle.Owner = null;
			this._innerList.RemoveAt(index);
			this.PerformLayoutIfOwned();
		}

		// Token: 0x060038D5 RID: 14549 RVA: 0x000FE984 File Offset: 0x000FCB84
		bool IList.Contains(object style)
		{
			return this._innerList.Contains(style);
		}

		// Token: 0x060038D6 RID: 14550 RVA: 0x000FE992 File Offset: 0x000FCB92
		int IList.IndexOf(object style)
		{
			return this._innerList.IndexOf(style);
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x060038D7 RID: 14551 RVA: 0x000FE9A0 File Offset: 0x000FCBA0
		bool IList.IsFixedSize
		{
			get
			{
				return this._innerList.IsFixedSize;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x060038D8 RID: 14552 RVA: 0x000FE9AD File Offset: 0x000FCBAD
		bool IList.IsReadOnly
		{
			get
			{
				return this._innerList.IsReadOnly;
			}
		}

		// Token: 0x060038D9 RID: 14553 RVA: 0x000FE9BA File Offset: 0x000FCBBA
		void ICollection.CopyTo(Array array, int startIndex)
		{
			this._innerList.CopyTo(array, startIndex);
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x060038DA RID: 14554 RVA: 0x000FE9C9 File Offset: 0x000FCBC9
		public int Count
		{
			get
			{
				return this._innerList.Count;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x060038DB RID: 14555 RVA: 0x000FE9D6 File Offset: 0x000FCBD6
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._innerList.IsSynchronized;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060038DC RID: 14556 RVA: 0x000FE9E3 File Offset: 0x000FCBE3
		object ICollection.SyncRoot
		{
			get
			{
				return this._innerList.SyncRoot;
			}
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000FE9F0 File Offset: 0x000FCBF0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._innerList.GetEnumerator();
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x000FE9FD File Offset: 0x000FCBFD
		private void EnsureNotOwned(TableLayoutStyle style)
		{
			if (style.Owner != null)
			{
				throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
				{
					style.GetType().Name
				}), "style");
			}
		}

		// Token: 0x060038DF RID: 14559 RVA: 0x000FEA30 File Offset: 0x000FCC30
		internal void EnsureOwnership(IArrangedElement owner)
		{
			this._owner = owner;
			for (int i = 0; i < this.Count; i++)
			{
				this[i].Owner = owner;
			}
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000FEA62 File Offset: 0x000FCC62
		private void PerformLayoutIfOwned()
		{
			if (this.Owner != null)
			{
				LayoutTransaction.DoLayout(this.Owner, this.Owner, this.PropertyName);
			}
		}

		// Token: 0x0400227B RID: 8827
		private IArrangedElement _owner;

		// Token: 0x0400227C RID: 8828
		private ArrayList _innerList = new ArrayList();
	}
}
