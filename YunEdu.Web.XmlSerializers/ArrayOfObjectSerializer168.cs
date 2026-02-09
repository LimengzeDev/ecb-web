using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000AD RID: 173
	public sealed class ArrayOfObjectSerializer168 : XmlSerializer1
	{
		// Token: 0x0600037C RID: 892 RVA: 0x00016E08 File Offset: 0x00015008
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatus", "http://tempuri.org/");
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00016E1A File Offset: 0x0001501A
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write89_GetStatus((object[])objectToSerialize);
		}
	}
}
