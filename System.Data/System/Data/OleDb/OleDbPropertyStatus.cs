using System;

namespace System.Data.OleDb
{
	// Token: 0x0200025E RID: 606
	internal enum OleDbPropertyStatus
	{
		// Token: 0x0400177E RID: 6014
		Ok,
		// Token: 0x0400177F RID: 6015
		NotSupported,
		// Token: 0x04001780 RID: 6016
		BadValue,
		// Token: 0x04001781 RID: 6017
		BadOption,
		// Token: 0x04001782 RID: 6018
		BadColumn,
		// Token: 0x04001783 RID: 6019
		NotAllSettable,
		// Token: 0x04001784 RID: 6020
		NotSettable,
		// Token: 0x04001785 RID: 6021
		NotSet,
		// Token: 0x04001786 RID: 6022
		Conflicting,
		// Token: 0x04001787 RID: 6023
		NotAvailable
	}
}
