using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x0200025F RID: 607
	internal sealed class OleDbReferenceCollection : DbReferenceCollection
	{
		// Token: 0x0600265A RID: 9818 RVA: 0x001050D4 File Offset: 0x001044D4
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x0600265B RID: 9819 RVA: 0x001050EC File Offset: 0x001044EC
		protected override void NotifyItem(int message, int tag, object value)
		{
			bool canceling = -1 == message;
			if (1 == tag)
			{
				((OleDbCommand)value).CloseCommandFromConnection(canceling);
				return;
			}
			if (2 == tag)
			{
				((OleDbDataReader)value).CloseReaderFromConnection(canceling);
			}
		}

		// Token: 0x0600265C RID: 9820 RVA: 0x00105120 File Offset: 0x00104520
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x04001788 RID: 6024
		internal const int Closing = 0;

		// Token: 0x04001789 RID: 6025
		internal const int Canceling = -1;

		// Token: 0x0400178A RID: 6026
		internal const int CommandTag = 1;

		// Token: 0x0400178B RID: 6027
		internal const int DataReaderTag = 2;
	}
}
