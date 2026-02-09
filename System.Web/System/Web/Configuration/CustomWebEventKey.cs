using System;

namespace System.Web.Configuration
{
	// Token: 0x020006D0 RID: 1744
	internal class CustomWebEventKey
	{
		// Token: 0x0600540D RID: 21517 RVA: 0x00126D64 File Offset: 0x00124F64
		internal CustomWebEventKey(Type eventType, int eventCode)
		{
			this._type = eventType;
			this._eventCode = eventCode;
		}

		// Token: 0x04002C32 RID: 11314
		internal Type _type;

		// Token: 0x04002C33 RID: 11315
		internal int _eventCode;
	}
}
