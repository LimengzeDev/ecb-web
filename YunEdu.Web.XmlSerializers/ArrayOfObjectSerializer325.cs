using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200014A RID: 330
	public sealed class ArrayOfObjectSerializer325 : XmlSerializer1
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x000187CD File Offset: 0x000169CD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000187DF File Offset: 0x000169DF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read167_CheckIdCardResponse();
		}
	}
}
