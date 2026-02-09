using System;
using System.Collections;
using System.Collections.Generic;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200000B RID: 11
	internal class BsonArray : BsonToken, IEnumerable<BsonToken>, IEnumerable
	{
		// Token: 0x06000075 RID: 117 RVA: 0x0000434E File Offset: 0x0000254E
		public void Add(BsonToken token)
		{
			this._children.Add(token);
			token.Parent = this;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00004363 File Offset: 0x00002563
		public override BsonType Type
		{
			get
			{
				return BsonType.Array;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004366 File Offset: 0x00002566
		public IEnumerator<BsonToken> GetEnumerator()
		{
			return this._children.GetEnumerator();
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004378 File Offset: 0x00002578
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000046 RID: 70
		private readonly List<BsonToken> _children = new List<BsonToken>();
	}
}
