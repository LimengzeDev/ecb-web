using System;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x0200000C RID: 12
	internal class BsonValue : BsonToken
	{
		// Token: 0x0600007A RID: 122 RVA: 0x00004393 File Offset: 0x00002593
		public BsonValue(object value, BsonType type)
		{
			this._value = value;
			this._type = type;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000043A9 File Offset: 0x000025A9
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007C RID: 124 RVA: 0x000043B1 File Offset: 0x000025B1
		public override BsonType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x04000047 RID: 71
		private readonly object _value;

		// Token: 0x04000048 RID: 72
		private readonly BsonType _type;
	}
}
