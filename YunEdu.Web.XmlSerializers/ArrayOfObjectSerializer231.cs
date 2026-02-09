using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000EC RID: 236
	public sealed class ArrayOfObjectSerializer231 : XmlSerializer1
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x00017861 File Offset: 0x00015A61
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetEliteTeaCountResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00017873 File Offset: 0x00015A73
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read120_Item();
		}
	}
}
