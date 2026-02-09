using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016E RID: 366
	public sealed class ArrayOfObjectSerializer361 : XmlSerializer1
	{
		// Token: 0x060005BF RID: 1471 RVA: 0x00018DB5 File Offset: 0x00016FB5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00018DC7 File Offset: 0x00016FC7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read185_GetDataCountResponse();
		}
	}
}
