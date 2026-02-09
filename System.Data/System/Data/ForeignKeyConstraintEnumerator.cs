using System;

namespace System.Data
{
	// Token: 0x020000A1 RID: 161
	internal class ForeignKeyConstraintEnumerator : ConstraintEnumerator
	{
		// Token: 0x0600082B RID: 2091 RVA: 0x000593AC File Offset: 0x000587AC
		public ForeignKeyConstraintEnumerator(DataSet dataSet) : base(dataSet)
		{
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x000593C0 File Offset: 0x000587C0
		protected override bool IsValidCandidate(Constraint constraint)
		{
			return constraint is ForeignKeyConstraint;
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x000593D8 File Offset: 0x000587D8
		public ForeignKeyConstraint GetForeignKeyConstraint()
		{
			return (ForeignKeyConstraint)base.CurrentObject;
		}
	}
}
