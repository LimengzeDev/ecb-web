using System;
using System.Collections;

namespace System.Configuration
{
	// Token: 0x020000AA RID: 170
	public class SettingsPropertyCollection : IEnumerable, ICloneable, ICollection
	{
		// Token: 0x060005CD RID: 1485 RVA: 0x00023140 File Offset: 0x00021340
		public SettingsPropertyCollection()
		{
			this._Hashtable = new Hashtable(10, StringComparer.CurrentCultureIgnoreCase);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0002315C File Offset: 0x0002135C
		public void Add(SettingsProperty property)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			this.OnAdd(property);
			this._Hashtable.Add(property.Name, property);
			try
			{
				this.OnAddComplete(property);
			}
			catch
			{
				this._Hashtable.Remove(property.Name);
				throw;
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000231C0 File Offset: 0x000213C0
		public void Remove(string name)
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			SettingsProperty settingsProperty = (SettingsProperty)this._Hashtable[name];
			if (settingsProperty == null)
			{
				return;
			}
			this.OnRemove(settingsProperty);
			this._Hashtable.Remove(name);
			try
			{
				this.OnRemoveComplete(settingsProperty);
			}
			catch
			{
				this._Hashtable.Add(name, settingsProperty);
				throw;
			}
		}

		// Token: 0x170000EB RID: 235
		public SettingsProperty this[string name]
		{
			get
			{
				return this._Hashtable[name] as SettingsProperty;
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00023243 File Offset: 0x00021443
		public IEnumerator GetEnumerator()
		{
			return this._Hashtable.Values.GetEnumerator();
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00023255 File Offset: 0x00021455
		public object Clone()
		{
			return new SettingsPropertyCollection(this._Hashtable);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00023262 File Offset: 0x00021462
		public void SetReadOnly()
		{
			if (this._ReadOnly)
			{
				return;
			}
			this._ReadOnly = true;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00023274 File Offset: 0x00021474
		public void Clear()
		{
			if (this._ReadOnly)
			{
				throw new NotSupportedException();
			}
			this.OnClear();
			this._Hashtable.Clear();
			this.OnClearComplete();
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002329B File Offset: 0x0002149B
		protected virtual void OnAdd(SettingsProperty property)
		{
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0002329D File Offset: 0x0002149D
		protected virtual void OnAddComplete(SettingsProperty property)
		{
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002329F File Offset: 0x0002149F
		protected virtual void OnClear()
		{
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000232A1 File Offset: 0x000214A1
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000232A3 File Offset: 0x000214A3
		protected virtual void OnRemove(SettingsProperty property)
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x000232A5 File Offset: 0x000214A5
		protected virtual void OnRemoveComplete(SettingsProperty property)
		{
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x000232A7 File Offset: 0x000214A7
		public int Count
		{
			get
			{
				return this._Hashtable.Count;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x000232B4 File Offset: 0x000214B4
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x000232B7 File Offset: 0x000214B7
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x000232BA File Offset: 0x000214BA
		public void CopyTo(Array array, int index)
		{
			this._Hashtable.Values.CopyTo(array, index);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000232CE File Offset: 0x000214CE
		private SettingsPropertyCollection(Hashtable h)
		{
			this._Hashtable = (Hashtable)h.Clone();
		}

		// Token: 0x04000C4C RID: 3148
		private Hashtable _Hashtable;

		// Token: 0x04000C4D RID: 3149
		private bool _ReadOnly;
	}
}
