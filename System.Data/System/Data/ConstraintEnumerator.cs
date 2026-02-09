using System;
using System.Collections;

namespace System.Data
{
	// Token: 0x020000A0 RID: 160
	internal class ConstraintEnumerator
	{
		// Token: 0x06000826 RID: 2086 RVA: 0x000592A4 File Offset: 0x000586A4
		public ConstraintEnumerator(DataSet dataSet)
		{
			this.tables = ((dataSet != null) ? dataSet.Tables.GetEnumerator() : null);
			this.currentObject = null;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x000592D8 File Offset: 0x000586D8
		public bool GetNext()
		{
			this.currentObject = null;
			while (this.tables != null)
			{
				if (this.constraints == null)
				{
					if (!this.tables.MoveNext())
					{
						this.tables = null;
						return false;
					}
					this.constraints = ((DataTable)this.tables.Current).Constraints.GetEnumerator();
				}
				if (!this.constraints.MoveNext())
				{
					this.constraints = null;
				}
				else
				{
					Constraint constraint = (Constraint)this.constraints.Current;
					if (this.IsValidCandidate(constraint))
					{
						this.currentObject = constraint;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00059374 File Offset: 0x00058774
		public Constraint GetConstraint()
		{
			return this.currentObject;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00059388 File Offset: 0x00058788
		protected virtual bool IsValidCandidate(Constraint constraint)
		{
			return true;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x00059398 File Offset: 0x00058798
		protected Constraint CurrentObject
		{
			get
			{
				return this.currentObject;
			}
		}

		// Token: 0x040002E8 RID: 744
		private IEnumerator tables;

		// Token: 0x040002E9 RID: 745
		private IEnumerator constraints;

		// Token: 0x040002EA RID: 746
		private Constraint currentObject;
	}
}
