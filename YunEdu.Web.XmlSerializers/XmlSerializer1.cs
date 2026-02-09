using System;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000004 RID: 4
	public abstract class XmlSerializer1 : XmlSerializer
	{
		// Token: 0x06000181 RID: 385 RVA: 0x00015262 File Offset: 0x00013462
		protected override XmlSerializationReader CreateReader()
		{
			return new XmlSerializationReader1();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00015269 File Offset: 0x00013469
		protected override XmlSerializationWriter CreateWriter()
		{
			return new XmlSerializationWriter1();
		}
	}
}
