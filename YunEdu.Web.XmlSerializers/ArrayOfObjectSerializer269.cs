using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000112 RID: 274
	public sealed class ArrayOfObjectSerializer269 : XmlSerializer1
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x00017E9D File Offset: 0x0001609D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00017EAF File Offset: 0x000160AF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read139_GetDataResponse();
		}
	}
}
