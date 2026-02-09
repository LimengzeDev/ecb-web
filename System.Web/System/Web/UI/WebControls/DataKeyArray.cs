using System;
using System.Collections;

namespace System.Web.UI.WebControls
{
	// Token: 0x020003C9 RID: 969
	public sealed class DataKeyArray : ICollection, IEnumerable, IStateManager
	{
		// Token: 0x06002EA3 RID: 11939 RVA: 0x00098A23 File Offset: 0x00096C23
		public DataKeyArray(ArrayList keys)
		{
			this._keys = keys;
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x00098A32 File Offset: 0x00096C32
		public int Count
		{
			get
			{
				return this._keys.Count;
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06002EA5 RID: 11941 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06002EA6 RID: 11942 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06002EA7 RID: 11943 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000D57 RID: 3415
		public DataKey this[int index]
		{
			get
			{
				return this._keys[index] as DataKey;
			}
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(DataKey[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x06002EAA RID: 11946 RVA: 0x00098A54 File Offset: 0x00096C54
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x00098A84 File Offset: 0x00096C84
		public IEnumerator GetEnumerator()
		{
			return this._keys.GetEnumerator();
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x00098A91 File Offset: 0x00096C91
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTracking;
			}
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x00098A9C File Offset: 0x00096C9C
		void IStateManager.LoadViewState(object state)
		{
			if (state != null)
			{
				object[] array = (object[])state;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i] != null)
					{
						((IStateManager)this._keys[i]).LoadViewState(array[i]);
					}
				}
			}
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x00098AE0 File Offset: 0x00096CE0
		object IStateManager.SaveViewState()
		{
			int count = this._keys.Count;
			object[] array = new object[count];
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				array[i] = ((IStateManager)this._keys[i]).SaveViewState();
				if (array[i] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return array;
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x00098B34 File Offset: 0x00096D34
		void IStateManager.TrackViewState()
		{
			this._isTracking = true;
			int count = this._keys.Count;
			for (int i = 0; i < count; i++)
			{
				((IStateManager)this._keys[i]).TrackViewState();
			}
		}

		// Token: 0x04001FFD RID: 8189
		private ArrayList _keys;

		// Token: 0x04001FFE RID: 8190
		private bool _isTracking;
	}
}
