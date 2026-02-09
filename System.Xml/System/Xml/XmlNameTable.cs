using System;

namespace System.Xml
{
	// Token: 0x02000091 RID: 145
	[__DynamicallyInvokable]
	public abstract class XmlNameTable
	{
		// Token: 0x06000532 RID: 1330
		[__DynamicallyInvokable]
		public abstract string Get(char[] array, int offset, int length);

		// Token: 0x06000533 RID: 1331
		[__DynamicallyInvokable]
		public abstract string Get(string array);

		// Token: 0x06000534 RID: 1332
		[__DynamicallyInvokable]
		public abstract string Add(char[] array, int offset, int length);

		// Token: 0x06000535 RID: 1333
		[__DynamicallyInvokable]
		public abstract string Add(string array);

		// Token: 0x06000536 RID: 1334 RVA: 0x00013B28 File Offset: 0x00011D28
		[__DynamicallyInvokable]
		protected XmlNameTable()
		{
		}
	}
}
