using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000162 RID: 354
	public sealed class ArrayOfObjectSerializer349 : XmlSerializer1
	{
		// Token: 0x0600059B RID: 1435 RVA: 0x00018BBD File Offset: 0x00016DBD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("DelUserInfoAndAddToHistoryResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00018BCF File Offset: 0x00016DCF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read179_Item();
		}
	}
}
