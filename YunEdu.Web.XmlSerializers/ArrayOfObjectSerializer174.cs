using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B3 RID: 179
	public sealed class ArrayOfObjectSerializer174 : XmlSerializer1
	{
		// Token: 0x0600038E RID: 910 RVA: 0x00016F04 File Offset: 0x00015104
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCodeInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00016F16 File Offset: 0x00015116
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write92_GetCodeInHeaders((object[])objectToSerialize);
		}
	}
}
