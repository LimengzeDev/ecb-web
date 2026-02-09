using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200016F RID: 367
	public sealed class ArrayOfObjectSerializer362 : XmlSerializer1
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00018DDC File Offset: 0x00016FDC
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00018DEE File Offset: 0x00016FEE
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write186_GetDataCountInHeaders((object[])objectToSerialize);
		}
	}
}
