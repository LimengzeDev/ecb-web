using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000144 RID: 324
	public sealed class ArrayOfObjectSerializer319 : XmlSerializer1
	{
		// Token: 0x06000541 RID: 1345 RVA: 0x000186D1 File Offset: 0x000168D1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000186E3 File Offset: 0x000168E3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read164_Item();
		}
	}
}
