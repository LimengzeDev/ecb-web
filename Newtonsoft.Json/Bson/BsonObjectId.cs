using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Bson
{
	// Token: 0x02000014 RID: 20
	public class BsonObjectId
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00005C17 File Offset: 0x00003E17
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00005C1F File Offset: 0x00003E1F
		public byte[] Value { get; private set; }

		// Token: 0x0600011D RID: 285 RVA: 0x00005C28 File Offset: 0x00003E28
		public BsonObjectId(byte[] value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value.Length != 12)
			{
				throw new ArgumentException("An ObjectId must be 12 bytes", "value");
			}
			this.Value = value;
		}
	}
}
