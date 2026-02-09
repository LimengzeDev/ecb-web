using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F4 RID: 244
	public sealed class ArrayOfObjectSerializer239 : XmlSerializer1
	{
		// Token: 0x06000451 RID: 1105 RVA: 0x000179B1 File Offset: 0x00015BB1
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCardResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000179C3 File Offset: 0x00015BC3
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read124_CheckIdCardResponseOutHeaders();
		}
	}
}
