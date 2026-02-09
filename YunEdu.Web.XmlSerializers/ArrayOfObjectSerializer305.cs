using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000136 RID: 310
	public sealed class ArrayOfObjectSerializer305 : XmlSerializer1
	{
		// Token: 0x06000517 RID: 1303 RVA: 0x00018485 File Offset: 0x00016685
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSexCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00018497 File Offset: 0x00016697
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read157_GetSexCountResponse();
		}
	}
}
