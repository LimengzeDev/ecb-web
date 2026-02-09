using System;

namespace System.Xml.Schema
{
	// Token: 0x0200021C RID: 540
	internal class Datatype_monthDay : Datatype_dateTimeBase
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000B739A File Offset: 0x000B559A
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.GMonthDay;
			}
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x000B739E File Offset: 0x000B559E
		internal Datatype_monthDay() : base(XsdDateTimeFlags.GMonthDay)
		{
		}
	}
}
