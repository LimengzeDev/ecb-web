using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021B RID: 539
	internal class Datatype_year : Datatype_dateTimeBase
	{
		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000B738C File Offset: 0x000B558C
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GYear;
			}
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x000B7390 File Offset: 0x000B5590
		internal Datatype_year() : base(XsdDateTimeFlags.GYear)
		{
		}
	}
}
