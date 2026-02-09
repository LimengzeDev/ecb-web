using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000173 RID: 371
	[AttributeUsage(AttributeTargets.Field)]
	public class SoapEnumAttribute : Attribute
	{
		// Token: 0x060018B5 RID: 6325 RVA: 0x0006CEAF File Offset: 0x0006B0AF
		public SoapEnumAttribute()
		{
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x0006CEB7 File Offset: 0x0006B0B7
		public SoapEnumAttribute(string name)
		{
			this.name = name;
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0006CEC6 File Offset: 0x0006B0C6
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0006CEDC File Offset: 0x0006B0DC
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x04000B4F RID: 2895
		private string name;
	}
}
