using System;

namespace NPOI.DDF
{
	// Token: 0x020003DC RID: 988
	public class EscherBoolProperty : EscherSimpleProperty
	{
		// Token: 0x060023BE RID: 9150 RVA: 0x0006AFBC File Offset: 0x000691BC
		public EscherBoolProperty(short propertyNumber, int value) : base(propertyNumber, value)
		{
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x0006AFC6 File Offset: 0x000691C6
		public bool IsTrue
		{
			get
			{
				return this.propertyValue != 0;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x0006AFD4 File Offset: 0x000691D4
		public bool IsFalse
		{
			get
			{
				return this.propertyValue == 0;
			}
		}
	}
}
