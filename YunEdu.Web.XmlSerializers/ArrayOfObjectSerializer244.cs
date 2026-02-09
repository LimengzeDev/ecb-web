using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000F9 RID: 249
	public sealed class ArrayOfObjectSerializer244 : XmlSerializer1
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x00017A80 File Offset: 0x00015C80
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSet", "http://www.jxteacher.com/");
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00017A92 File Offset: 0x00015C92
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write127_GetDataSet((object[])objectToSerialize);
		}
	}
}
