using System;

namespace System.Web.Caching
{
	// Token: 0x0200087E RID: 2174
	internal class CacheKey
	{
		// Token: 0x06006660 RID: 26208 RVA: 0x00168B10 File Offset: 0x00166D10
		internal CacheKey(string key, bool isPublic)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this._key = key;
			if (isPublic)
			{
				this._bits = 32;
				return;
			}
			if (key[0] == "a"[0])
			{
				this._bits |= 64;
			}
		}

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x06006661 RID: 26209 RVA: 0x00168B68 File Offset: 0x00166D68
		internal string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x06006662 RID: 26210 RVA: 0x00168B70 File Offset: 0x00166D70
		internal bool IsOutputCache
		{
			get
			{
				return (this._bits & 64) > 0;
			}
		}

		// Token: 0x17001C9D RID: 7325
		// (get) Token: 0x06006663 RID: 26211 RVA: 0x00168B7E File Offset: 0x00166D7E
		internal bool IsPublic
		{
			get
			{
				return (this._bits & 32) > 0;
			}
		}

		// Token: 0x06006664 RID: 26212 RVA: 0x00168B8C File Offset: 0x00166D8C
		public override int GetHashCode()
		{
			if (this._hashCode == 0)
			{
				this._hashCode = this._key.GetHashCode();
			}
			return this._hashCode;
		}

		// Token: 0x040034B6 RID: 13494
		protected const byte BitPublic = 32;

		// Token: 0x040034B7 RID: 13495
		protected const byte BitOutputCache = 64;

		// Token: 0x040034B8 RID: 13496
		protected string _key;

		// Token: 0x040034B9 RID: 13497
		protected byte _bits;

		// Token: 0x040034BA RID: 13498
		private int _hashCode;
	}
}
