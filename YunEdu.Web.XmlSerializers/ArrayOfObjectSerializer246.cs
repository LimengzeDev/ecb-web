using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000FB RID: 251
	public sealed class ArrayOfObjectSerializer246 : XmlSerializer1
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x00017AD4 File Offset: 0x00015CD4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetDataSetInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00017AE6 File Offset: 0x00015CE6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write128_GetDataSetInHeaders((object[])objectToSerialize);
		}
	}
}
