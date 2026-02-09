using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x020002AA RID: 682
	internal sealed class OdbcReferenceCollection : DbReferenceCollection
	{
		// Token: 0x060029AD RID: 10669 RVA: 0x00115DD8 File Offset: 0x001151D8
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x00115DF0 File Offset: 0x001151F0
		protected override void NotifyItem(int message, int tag, object value)
		{
			if (message != 0)
			{
				if (message == 1 && 1 == tag)
				{
					((OdbcCommand)value).RecoverFromConnection();
					return;
				}
			}
			else if (1 == tag)
			{
				((OdbcCommand)value).CloseFromConnection();
			}
		}

		// Token: 0x060029AF RID: 10671 RVA: 0x00115E24 File Offset: 0x00115224
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x04001ADE RID: 6878
		internal const int Closing = 0;

		// Token: 0x04001ADF RID: 6879
		internal const int Recover = 1;

		// Token: 0x04001AE0 RID: 6880
		internal const int CommandTag = 1;
	}
}
