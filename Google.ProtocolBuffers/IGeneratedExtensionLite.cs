using System;

namespace Google.ProtocolBuffers
{
	// Token: 0x02000090 RID: 144
	public interface IGeneratedExtensionLite
	{
		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000ACD RID: 2765
		int Number { get; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000ACE RID: 2766
		object ContainingType { get; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000ACF RID: 2767
		IMessageLite MessageDefaultInstance { get; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000AD0 RID: 2768
		IFieldDescriptorLite Descriptor { get; }
	}
}
