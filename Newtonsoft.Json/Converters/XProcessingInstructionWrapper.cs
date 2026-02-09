using System;
using System.Xml.Linq;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x02000065 RID: 101
	internal class XProcessingInstructionWrapper : XObjectWrapper
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0000D6B5 File Offset: 0x0000B8B5
		private XProcessingInstruction ProcessingInstruction
		{
			get
			{
				return (XProcessingInstruction)base.WrappedNode;
			}
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000D6C2 File Offset: 0x0000B8C2
		public XProcessingInstructionWrapper(XProcessingInstruction processingInstruction) : base(processingInstruction)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000D6CB File Offset: 0x0000B8CB
		public override string LocalName
		{
			get
			{
				return this.ProcessingInstruction.Target;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000D6D8 File Offset: 0x0000B8D8
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000D6E5 File Offset: 0x0000B8E5
		public override string Value
		{
			get
			{
				return this.ProcessingInstruction.Data;
			}
			set
			{
				this.ProcessingInstruction.Data = value;
			}
		}
	}
}
