using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200055F RID: 1375
	[Serializable]
	public sealed class PersonalizationStateInfoCollection : ICollection, IEnumerable
	{
		// Token: 0x060045D7 RID: 17879 RVA: 0x000E626B File Offset: 0x000E446B
		public PersonalizationStateInfoCollection()
		{
			this._indices = new Dictionary<PersonalizationStateInfoCollection.Key, int>(PersonalizationStateInfoCollection.KeyComparer.Default);
			this._values = new ArrayList();
		}

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x060045D8 RID: 17880 RVA: 0x000E628E File Offset: 0x000E448E
		public int Count
		{
			get
			{
				return this._values.Count;
			}
		}

		// Token: 0x17001492 RID: 5266
		public PersonalizationStateInfo this[string path, string username]
		{
			get
			{
				if (path == null)
				{
					throw new ArgumentNullException("path");
				}
				PersonalizationStateInfoCollection.Key key = new PersonalizationStateInfoCollection.Key(path, username);
				int index;
				if (!this._indices.TryGetValue(key, out index))
				{
					return null;
				}
				return (PersonalizationStateInfo)this._values[index];
			}
		}

		// Token: 0x17001493 RID: 5267
		public PersonalizationStateInfo this[int index]
		{
			get
			{
				return (PersonalizationStateInfo)this._values[index];
			}
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x000E62F8 File Offset: 0x000E44F8
		public void Add(PersonalizationStateInfo data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			UserPersonalizationStateInfo userPersonalizationStateInfo = data as UserPersonalizationStateInfo;
			PersonalizationStateInfoCollection.Key key;
			if (userPersonalizationStateInfo != null)
			{
				key = new PersonalizationStateInfoCollection.Key(userPersonalizationStateInfo.Path, userPersonalizationStateInfo.Username);
			}
			else
			{
				key = new PersonalizationStateInfoCollection.Key(data.Path, null);
			}
			if (!this._indices.ContainsKey(key))
			{
				int num = this._values.Add(data);
				try
				{
					this._indices.Add(key, num);
				}
				catch
				{
					this._values.RemoveAt(num);
					throw;
				}
				return;
			}
			if (userPersonalizationStateInfo != null)
			{
				throw new ArgumentException(SR.GetString("PersonalizationStateInfoCollection_CouldNotAddUserStateInfo", new object[]
				{
					key.Path,
					key.Username
				}));
			}
			throw new ArgumentException(SR.GetString("PersonalizationStateInfoCollection_CouldNotAddSharedStateInfo", new object[]
			{
				key.Path
			}));
		}

		// Token: 0x060045DC RID: 17884 RVA: 0x000E63D4 File Offset: 0x000E45D4
		public void Clear()
		{
			this._values.Clear();
			this._indices.Clear();
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x000E63EC File Offset: 0x000E45EC
		public void CopyTo(PersonalizationStateInfo[] array, int index)
		{
			this._values.CopyTo(array, index);
		}

		// Token: 0x060045DE RID: 17886 RVA: 0x000E63FB File Offset: 0x000E45FB
		public IEnumerator GetEnumerator()
		{
			return this._values.GetEnumerator();
		}

		// Token: 0x17001494 RID: 5268
		// (get) Token: 0x060045DF RID: 17887 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x000E6408 File Offset: 0x000E4608
		public void Remove(string path, string username)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			PersonalizationStateInfoCollection.Key key = new PersonalizationStateInfoCollection.Key(path, username);
			int num;
			if (!this._indices.TryGetValue(key, out num))
			{
				return;
			}
			this._indices.Remove(key);
			try
			{
				this._values.RemoveAt(num);
			}
			catch
			{
				this._indices.Add(key, num);
				throw;
			}
			ArrayList arrayList = new ArrayList();
			foreach (KeyValuePair<PersonalizationStateInfoCollection.Key, int> keyValuePair in this._indices)
			{
				if (keyValuePair.Value > num)
				{
					arrayList.Add(keyValuePair.Key);
				}
			}
			foreach (object obj in arrayList)
			{
				PersonalizationStateInfoCollection.Key key2 = (PersonalizationStateInfoCollection.Key)obj;
				this._indices[key2] = this._indices[key2] - 1;
			}
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x000E6534 File Offset: 0x000E4734
		public void SetReadOnly()
		{
			if (this._readOnly)
			{
				return;
			}
			this._readOnly = true;
			this._values = ArrayList.ReadOnly(this._values);
		}

		// Token: 0x17001495 RID: 5269
		// (get) Token: 0x060045E2 RID: 17890 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x000E63EC File Offset: 0x000E45EC
		void ICollection.CopyTo(Array array, int index)
		{
			this._values.CopyTo(array, index);
		}

		// Token: 0x0400267F RID: 9855
		private Dictionary<PersonalizationStateInfoCollection.Key, int> _indices;

		// Token: 0x04002680 RID: 9856
		private bool _readOnly;

		// Token: 0x04002681 RID: 9857
		private ArrayList _values;

		// Token: 0x020009EF RID: 2543
		[Serializable]
		private sealed class Key
		{
			// Token: 0x06006D1A RID: 27930 RVA: 0x00186594 File Offset: 0x00184794
			internal Key(string path, string username)
			{
				this.Path = path;
				this.Username = username;
			}

			// Token: 0x04003A20 RID: 14880
			public string Path;

			// Token: 0x04003A21 RID: 14881
			public string Username;
		}

		// Token: 0x020009F0 RID: 2544
		[Serializable]
		private sealed class KeyComparer : IEqualityComparer<PersonalizationStateInfoCollection.Key>
		{
			// Token: 0x06006D1B RID: 27931 RVA: 0x001865AA File Offset: 0x001847AA
			bool IEqualityComparer<PersonalizationStateInfoCollection.Key>.Equals(PersonalizationStateInfoCollection.Key x, PersonalizationStateInfoCollection.Key y)
			{
				return this.Compare(x, y) == 0;
			}

			// Token: 0x06006D1C RID: 27932 RVA: 0x001865B8 File Offset: 0x001847B8
			int IEqualityComparer<PersonalizationStateInfoCollection.Key>.GetHashCode(PersonalizationStateInfoCollection.Key key)
			{
				if (key == null)
				{
					return 0;
				}
				int hashCode = key.Path.ToLowerInvariant().GetHashCode();
				int h = 0;
				if (key.Username != null)
				{
					h = key.Username.ToLowerInvariant().GetHashCode();
				}
				return HashCodeCombiner.CombineHashCodes(hashCode, h);
			}

			// Token: 0x06006D1D RID: 27933 RVA: 0x00186600 File Offset: 0x00184800
			private int Compare(PersonalizationStateInfoCollection.Key x, PersonalizationStateInfoCollection.Key y)
			{
				if (x == null && y == null)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				int num = string.Compare(x.Path, y.Path, StringComparison.OrdinalIgnoreCase);
				if (num != 0)
				{
					return num;
				}
				return string.Compare(x.Username, y.Username, StringComparison.OrdinalIgnoreCase);
			}

			// Token: 0x04003A22 RID: 14882
			internal static readonly IEqualityComparer<PersonalizationStateInfoCollection.Key> Default = new PersonalizationStateInfoCollection.KeyComparer();
		}
	}
}
