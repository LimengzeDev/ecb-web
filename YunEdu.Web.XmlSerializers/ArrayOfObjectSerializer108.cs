using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000071 RID: 113
	public sealed class ArrayOfObjectSerializer108 : XmlSerializer1
	{
		// Token: 0x060002C8 RID: 712 RVA: 0x00016430 File Offset: 0x00014630
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_g", "http://tempuri.org/");
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00016442 File Offset: 0x00014642
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write59_mdSmsSend_g((object[])objectToSerialize);
		}
	}
}
