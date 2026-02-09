using System;

namespace System.Web.Configuration
{
	// Token: 0x020006B2 RID: 1714
	internal abstract class CapabilitiesRule
	{
		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x06005317 RID: 21271 RVA: 0x00124467 File Offset: 0x00122667
		internal virtual int Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x06005318 RID: 21272
		internal abstract void Evaluate(CapabilitiesState state);

		// Token: 0x04002B90 RID: 11152
		internal const int Use = 0;

		// Token: 0x04002B91 RID: 11153
		internal const int Assign = 1;

		// Token: 0x04002B92 RID: 11154
		internal const int Filter = 2;

		// Token: 0x04002B93 RID: 11155
		internal const int Case = 3;

		// Token: 0x04002B94 RID: 11156
		internal int _type;
	}
}
