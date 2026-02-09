using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E0 RID: 224
	public sealed class ArrayOfObjectSerializer219 : XmlSerializer1
	{
		// Token: 0x06000415 RID: 1045 RVA: 0x00017669 File Offset: 0x00015869
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0001767B File Offset: 0x0001587B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read114_GetSexCountResponseOutHeaders();
		}
	}
}
