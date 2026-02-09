using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000151 RID: 337
	public sealed class ArrayOfObjectSerializer332 : XmlSerializer1
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x000188F0 File Offset: 0x00016AF0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSet", "http://www.jxteacher.com/");
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00018902 File Offset: 0x00016B02
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write171_GetDataSet((object[])objectToSerialize);
		}
	}
}
