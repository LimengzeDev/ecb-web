using System;
using System.Collections.Generic;
using System.Globalization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x020000C4 RID: 196
	internal class BidirectionalDictionary<TFirst, TSecond>
	{
		// Token: 0x06000938 RID: 2360 RVA: 0x00022164 File Offset: 0x00020364
		public BidirectionalDictionary() : this(EqualityComparer<TFirst>.Default, EqualityComparer<TSecond>.Default)
		{
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00022176 File Offset: 0x00020376
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer) : this(firstEqualityComparer, secondEqualityComparer, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0002218A File Offset: 0x0002038A
		public BidirectionalDictionary(IEqualityComparer<TFirst> firstEqualityComparer, IEqualityComparer<TSecond> secondEqualityComparer, string duplicateFirstErrorMessage, string duplicateSecondErrorMessage)
		{
			this._firstToSecond = new Dictionary<TFirst, TSecond>(firstEqualityComparer);
			this._secondToFirst = new Dictionary<TSecond, TFirst>(secondEqualityComparer);
			this._duplicateFirstErrorMessage = duplicateFirstErrorMessage;
			this._duplicateSecondErrorMessage = duplicateSecondErrorMessage;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x000221BC File Offset: 0x000203BC
		public void Set(TFirst first, TSecond second)
		{
			TSecond tsecond;
			if (this._firstToSecond.TryGetValue(first, out tsecond) && !tsecond.Equals(second))
			{
				throw new ArgumentException(this._duplicateFirstErrorMessage.FormatWith(CultureInfo.InvariantCulture, first));
			}
			TFirst tfirst;
			if (this._secondToFirst.TryGetValue(second, out tfirst) && !tfirst.Equals(first))
			{
				throw new ArgumentException(this._duplicateSecondErrorMessage.FormatWith(CultureInfo.InvariantCulture, second));
			}
			this._firstToSecond.Add(first, second);
			this._secondToFirst.Add(second, first);
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00022265 File Offset: 0x00020465
		public bool TryGetByFirst(TFirst first, out TSecond second)
		{
			return this._firstToSecond.TryGetValue(first, out second);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00022274 File Offset: 0x00020474
		public bool TryGetBySecond(TSecond second, out TFirst first)
		{
			return this._secondToFirst.TryGetValue(second, out first);
		}

		// Token: 0x040002FE RID: 766
		private readonly IDictionary<TFirst, TSecond> _firstToSecond;

		// Token: 0x040002FF RID: 767
		private readonly IDictionary<TSecond, TFirst> _secondToFirst;

		// Token: 0x04000300 RID: 768
		private readonly string _duplicateFirstErrorMessage;

		// Token: 0x04000301 RID: 769
		private readonly string _duplicateSecondErrorMessage;
	}
}
