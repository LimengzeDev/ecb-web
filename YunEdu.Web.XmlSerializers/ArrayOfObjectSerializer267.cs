using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000110 RID: 272
	public sealed class ArrayOfObjectSerializer267 : XmlSerializer1
	{
		// Token: 0x060004A5 RID: 1189 RVA: 0x00017E49 File Offset: 0x00016049
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCountryCountyResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00017E5B File Offset: 0x0001605B
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read138_Item();
		}
	}
}
