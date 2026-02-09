using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021E RID: 542
	internal class Datatype_month : Datatype_dateTimeBase
	{
		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000B73B6 File Offset: 0x000B55B6
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonth;
			}
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x000B73BA File Offset: 0x000B55BA
		internal Datatype_month() : base(XsdDateTimeFlags.GMonth)
		{
		}
	}
}
