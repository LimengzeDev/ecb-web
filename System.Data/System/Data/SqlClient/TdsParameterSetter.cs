using System;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000233 RID: 563
	internal class TdsParameterSetter : SmiTypedGetterSetter
	{
		// Token: 0x060022EB RID: 8939 RVA: 0x000F2DF4 File Offset: 0x000F21F4
		internal TdsParameterSetter(TdsParserStateObject stateObj, SmiMetaData md)
		{
			this._target = new TdsRecordBufferSetter(stateObj, md);
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x000F2E14 File Offset: 0x000F2214
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x000F2E24 File Offset: 0x000F2224
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000F2E34 File Offset: 0x000F2234
		internal override SmiTypedGetterSetter GetTypedGetterSetter(SmiEventSink sink, int ordinal)
		{
			return this._target;
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000F2E48 File Offset: 0x000F2248
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._target.EndElements(sink);
		}

		// Token: 0x0400152A RID: 5418
		private TdsRecordBufferSetter _target;
	}
}
