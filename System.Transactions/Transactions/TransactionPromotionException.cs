using System;
using System.Runtime.Serialization;

namespace System.Transactions
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class TransactionPromotionException : TransactionException
	{
		// Token: 0x0600034D RID: 845 RVA: 0x00011100 File Offset: 0x00010500
		public TransactionPromotionException() : this(SR.GetString("PromotionFailed"))
		{
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00011120 File Offset: 0x00010520
		public TransactionPromotionException(string message) : base(message)
		{
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00011134 File Offset: 0x00010534
		public TransactionPromotionException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0001114C File Offset: 0x0001054C
		protected TransactionPromotionException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
