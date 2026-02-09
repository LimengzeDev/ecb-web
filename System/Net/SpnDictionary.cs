using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x0200020C RID: 524
	internal class SpnDictionary : StringDictionary
	{
		// Token: 0x0600137A RID: 4986 RVA: 0x0006692F File Offset: 0x00064B2F
		internal SpnDictionary()
		{
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00066947 File Offset: 0x00064B47
		public override int Count
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable.Count;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x0006695E File Offset: 0x00064B5E
		public override bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x00066964 File Offset: 0x00064B64
		internal SpnToken InternalGet(string canonicalKey)
		{
			int num = 0;
			string text = null;
			object syncRoot = this.m_SyncTable.SyncRoot;
			lock (syncRoot)
			{
				foreach (object obj in this.m_SyncTable.Keys)
				{
					string text2 = (string)obj;
					if (text2 != null && text2.Length > num && string.Compare(text2, 0, canonicalKey, 0, text2.Length, StringComparison.OrdinalIgnoreCase) == 0)
					{
						num = text2.Length;
						text = text2;
					}
				}
			}
			if (text == null)
			{
				return null;
			}
			return (SpnToken)this.m_SyncTable[text];
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x00066A3C File Offset: 0x00064C3C
		internal void InternalSet(string canonicalKey, SpnToken spnToken)
		{
			this.m_SyncTable[canonicalKey] = spnToken;
		}

		// Token: 0x1700041A RID: 1050
		public override string this[string key]
		{
			get
			{
				key = SpnDictionary.GetCanonicalKey(key);
				SpnToken spnToken = this.InternalGet(key);
				if (spnToken != null)
				{
					return spnToken.Spn;
				}
				return null;
			}
			set
			{
				key = SpnDictionary.GetCanonicalKey(key);
				this.InternalSet(key, new SpnToken(value));
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00066A8B File Offset: 0x00064C8B
		public override ICollection Keys
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable.Keys;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x00066AA2 File Offset: 0x00064CA2
		public override object SyncRoot
		{
			[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				return this.m_SyncTable;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00066AB4 File Offset: 0x00064CB4
		public override ICollection Values
		{
			get
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
				if (this.m_ValuesWrapper == null)
				{
					this.m_ValuesWrapper = new SpnDictionary.ValueCollection(this);
				}
				return this.m_ValuesWrapper;
			}
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00066ADA File Offset: 0x00064CDA
		public override void Add(string key, string value)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			this.m_SyncTable.Add(key, new SpnToken(value));
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00066AF6 File Offset: 0x00064CF6
		public override void Clear()
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			this.m_SyncTable.Clear();
		}

		// Token: 0x06001386 RID: 4998 RVA: 0x00066B0D File Offset: 0x00064D0D
		public override bool ContainsKey(string key)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			return this.m_SyncTable.ContainsKey(key);
		}

		// Token: 0x06001387 RID: 4999 RVA: 0x00066B24 File Offset: 0x00064D24
		public override bool ContainsValue(string value)
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			foreach (object obj in this.m_SyncTable.Values)
			{
				SpnToken spnToken = (SpnToken)obj;
				if (spnToken.Spn == value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x00066B9C File Offset: 0x00064D9C
		public override void CopyTo(Array array, int index)
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			SpnDictionary.CheckCopyToArguments(array, index, this.Count);
			int num = 0;
			foreach (object value in this)
			{
				array.SetValue(value, num + index);
				num++;
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00066C0C File Offset: 0x00064E0C
		public override IEnumerator GetEnumerator()
		{
			ExceptionHelper.WebPermissionUnrestricted.Demand();
			foreach (object obj in this.m_SyncTable.Keys)
			{
				string key = (string)obj;
				SpnToken spnToken = (SpnToken)this.m_SyncTable[key];
				yield return new DictionaryEntry(key, spnToken.Spn);
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00066C1B File Offset: 0x00064E1B
		public override void Remove(string key)
		{
			key = SpnDictionary.GetCanonicalKey(key);
			this.m_SyncTable.Remove(key);
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x00066C34 File Offset: 0x00064E34
		private static string GetCanonicalKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			try
			{
				Uri uri = new Uri(key);
				key = uri.GetParts(UriComponents.Scheme | UriComponents.Host | UriComponents.Port | UriComponents.Path, UriFormat.SafeUnescaped);
				new WebPermission(NetworkAccess.Connect, new Uri(key)).Demand();
			}
			catch (UriFormatException innerException)
			{
				throw new ArgumentException(SR.GetString("net_mustbeuri", new object[]
				{
					"key"
				}), "key", innerException);
			}
			return key;
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00066CAC File Offset: 0x00064EAC
		private static void CheckCopyToArguments(Array array, int index, int count)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.GetString("Arg_RankMultiDimNotSupported"));
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", SR.GetString("ArgumentOutOfRange_NeedNonNegNum"));
			}
			if (array.Length - index < count)
			{
				throw new ArgumentException(SR.GetString("Arg_ArrayPlusOffTooSmall"));
			}
		}

		// Token: 0x0400154E RID: 5454
		private Hashtable m_SyncTable = Hashtable.Synchronized(new Hashtable());

		// Token: 0x0400154F RID: 5455
		private SpnDictionary.ValueCollection m_ValuesWrapper;

		// Token: 0x02000758 RID: 1880
		private class ValueCollection : ICollection, IEnumerable
		{
			// Token: 0x060041EE RID: 16878 RVA: 0x001117A7 File Offset: 0x0010F9A7
			internal ValueCollection(SpnDictionary spnDictionary)
			{
				this.spnDictionary = spnDictionary;
			}

			// Token: 0x060041EF RID: 16879 RVA: 0x001117B8 File Offset: 0x0010F9B8
			public void CopyTo(Array array, int index)
			{
				SpnDictionary.CheckCopyToArguments(array, index, this.Count);
				int num = 0;
				foreach (object value in this)
				{
					array.SetValue(value, num + index);
					num++;
				}
			}

			// Token: 0x17000F0F RID: 3855
			// (get) Token: 0x060041F0 RID: 16880 RVA: 0x00111820 File Offset: 0x0010FA20
			public int Count
			{
				get
				{
					return this.spnDictionary.m_SyncTable.Values.Count;
				}
			}

			// Token: 0x17000F10 RID: 3856
			// (get) Token: 0x060041F1 RID: 16881 RVA: 0x00111837 File Offset: 0x0010FA37
			public bool IsSynchronized
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000F11 RID: 3857
			// (get) Token: 0x060041F2 RID: 16882 RVA: 0x0011183A File Offset: 0x0010FA3A
			public object SyncRoot
			{
				get
				{
					return this.spnDictionary.m_SyncTable.SyncRoot;
				}
			}

			// Token: 0x060041F3 RID: 16883 RVA: 0x0011184C File Offset: 0x0010FA4C
			public IEnumerator GetEnumerator()
			{
				foreach (object obj in this.spnDictionary.m_SyncTable.Values)
				{
					SpnToken spnToken = (SpnToken)obj;
					yield return (spnToken != null) ? spnToken.Spn : null;
				}
				IEnumerator enumerator = null;
				yield break;
				yield break;
			}

			// Token: 0x04003202 RID: 12802
			private SpnDictionary spnDictionary;
		}
	}
}
