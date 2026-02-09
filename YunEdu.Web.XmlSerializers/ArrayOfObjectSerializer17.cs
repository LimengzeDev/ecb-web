using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000016 RID: 22
	public sealed class ArrayOfObjectSerializer17 : XmlSerializer1
	{
		// Token: 0x060001B7 RID: 439 RVA: 0x00015545 File Offset: 0x00013745
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdMmsSend_exResponse", "http://tempuri.org/");
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00015557 File Offset: 0x00013757
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read13_mdMmsSend_exResponse();
		}
	}
}
