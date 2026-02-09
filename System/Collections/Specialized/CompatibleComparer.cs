using System;
using System.Globalization;

namespace System.Collections.Specialized
{
	// Token: 0x020003AE RID: 942
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x06002343 RID: 9027 RVA: 0x000A71D5 File Offset: 0x000A53D5
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
			this._comparer = comparer;
			this._hcp = hashCodeProvider;
		}

		// Token: 0x06002344 RID: 9028 RVA: 0x000A71EC File Offset: 0x000A53EC
		public bool Equals(object a, object b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			try
			{
				if (this._comparer != null)
				{
					return this._comparer.Compare(a, b) == 0;
				}
				IComparable comparable = a as IComparable;
				if (comparable != null)
				{
					return comparable.CompareTo(b) == 0;
				}
			}
			catch (ArgumentException)
			{
				return false;
			}
			return a.Equals(b);
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x000A725C File Offset: 0x000A545C
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._hcp != null)
			{
				return this._hcp.GetHashCode(obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06002346 RID: 9030 RVA: 0x000A7287 File Offset: 0x000A5487
		public IComparer Comparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x000A728F File Offset: 0x000A548F
		public IHashCodeProvider HashCodeProvider
		{
			get
			{
				return this._hcp;
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x000A7297 File Offset: 0x000A5497
		public static IComparer DefaultComparer
		{
			get
			{
				if (CompatibleComparer.defaultComparer == null)
				{
					CompatibleComparer.defaultComparer = new CaseInsensitiveComparer(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultComparer;
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x000A72BA File Offset: 0x000A54BA
		public static IHashCodeProvider DefaultHashCodeProvider
		{
			get
			{
				if (CompatibleComparer.defaultHashProvider == null)
				{
					CompatibleComparer.defaultHashProvider = new CaseInsensitiveHashCodeProvider(CultureInfo.InvariantCulture);
				}
				return CompatibleComparer.defaultHashProvider;
			}
		}

		// Token: 0x04001FB7 RID: 8119
		private IComparer _comparer;

		// Token: 0x04001FB8 RID: 8120
		private static volatile IComparer defaultComparer;

		// Token: 0x04001FB9 RID: 8121
		private IHashCodeProvider _hcp;

		// Token: 0x04001FBA RID: 8122
		private static volatile IHashCodeProvider defaultHashProvider;
	}
}
