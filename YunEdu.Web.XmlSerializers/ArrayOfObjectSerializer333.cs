using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000152 RID: 338
	public sealed class ArrayOfObjectSerializer333 : XmlSerializer1
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x0001891D File Offset: 0x00016B1D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001892F File Offset: 0x00016B2F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read171_GetDataSetResponse();
		}
	}
}
