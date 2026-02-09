using System;
using System.Collections.Generic;

namespace System.Data.Design
{
	// Token: 0x02000268 RID: 616
	internal class TableAdapterManagerHelper
	{
		// Token: 0x060017AC RID: 6060 RVA: 0x00081E54 File Offset: 0x00080054
		internal static DataRelation[] GetSelfRefRelations(DataTable dataTable)
		{
			List<DataRelation> list = new List<DataRelation>();
			List<DataRelation> list2 = new List<DataRelation>();
			foreach (object obj in dataTable.ParentRelations)
			{
				DataRelation dataRelation = (DataRelation)obj;
				if (dataRelation.ChildTable == dataRelation.ParentTable)
				{
					list.Add(dataRelation);
					if (dataRelation.ChildKeyConstraint != null)
					{
						list2.Add(dataRelation);
					}
				}
			}
			if (list2.Count > 0)
			{
				return list2.ToArray();
			}
			return list.ToArray();
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00081EF0 File Offset: 0x000800F0
		internal static DataTable[] GetUpdateOrder(DataSet ds)
		{
			TableAdapterManagerHelper.HierarchicalObject[] array = new TableAdapterManagerHelper.HierarchicalObject[ds.Tables.Count];
			for (int i = 0; i < ds.Tables.Count; i++)
			{
				DataTable theObject = ds.Tables[i];
				TableAdapterManagerHelper.HierarchicalObject hierarchicalObject = new TableAdapterManagerHelper.HierarchicalObject(theObject);
				array[i] = hierarchicalObject;
			}
			for (int j = 0; j < array.Length; j++)
			{
				DataTable dataTable = array[j].TheObject as DataTable;
				foreach (object obj in dataTable.Constraints)
				{
					Constraint constraint = (Constraint)obj;
					ForeignKeyConstraint foreignKeyConstraint = constraint as ForeignKeyConstraint;
					if (foreignKeyConstraint != null && foreignKeyConstraint.RelatedTable != dataTable)
					{
						int num = ds.Tables.IndexOf(foreignKeyConstraint.RelatedTable);
						array[j].AddUniqueParent(array[num]);
					}
				}
				foreach (object obj2 in dataTable.ParentRelations)
				{
					DataRelation dataRelation = (DataRelation)obj2;
					if (dataRelation.ParentTable != dataTable)
					{
						int num2 = ds.Tables.IndexOf(dataRelation.ParentTable);
						array[j].AddUniqueParent(array[num2]);
					}
				}
			}
			foreach (TableAdapterManagerHelper.HierarchicalObject hierarchicalObject2 in array)
			{
				if (hierarchicalObject2.HasParent)
				{
					hierarchicalObject2.CheckParents();
				}
			}
			DataTable[] array2 = new DataTable[array.Length];
			Array.Sort<TableAdapterManagerHelper.HierarchicalObject>(array);
			for (int l = 0; l < array.Length; l++)
			{
				TableAdapterManagerHelper.HierarchicalObject hierarchicalObject3 = array[l];
				array2[l] = (DataTable)hierarchicalObject3.TheObject;
			}
			return array2;
		}

		// Token: 0x020004C2 RID: 1218
		internal class HierarchicalObject : IComparable<TableAdapterManagerHelper.HierarchicalObject>
		{
			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06002C46 RID: 11334 RVA: 0x0010728D File Offset: 0x0010548D
			internal List<TableAdapterManagerHelper.HierarchicalObject> Parents
			{
				get
				{
					if (this.parents == null)
					{
						this.parents = new List<TableAdapterManagerHelper.HierarchicalObject>();
					}
					return this.parents;
				}
			}

			// Token: 0x17000959 RID: 2393
			// (get) Token: 0x06002C47 RID: 11335 RVA: 0x001072A8 File Offset: 0x001054A8
			internal bool HasParent
			{
				get
				{
					return this.parents != null && this.parents.Count > 0;
				}
			}

			// Token: 0x06002C48 RID: 11336 RVA: 0x001072C2 File Offset: 0x001054C2
			internal HierarchicalObject(object theObject)
			{
				this.TheObject = theObject;
			}

			// Token: 0x06002C49 RID: 11337 RVA: 0x001072D1 File Offset: 0x001054D1
			internal void AddUniqueParent(TableAdapterManagerHelper.HierarchicalObject parent)
			{
				if (!this.Parents.Contains(parent))
				{
					this.Parents.Add(parent);
				}
			}

			// Token: 0x06002C4A RID: 11338 RVA: 0x001072F0 File Offset: 0x001054F0
			internal void CheckParents()
			{
				if (this.HasParent)
				{
					Stack<TableAdapterManagerHelper.HierarchicalObject> stack = new Stack<TableAdapterManagerHelper.HierarchicalObject>();
					Stack<TableAdapterManagerHelper.HierarchicalObject> stack2 = new Stack<TableAdapterManagerHelper.HierarchicalObject>();
					stack2.Push(this);
					stack.Push(this);
					this.CheckParents(stack2, stack);
				}
			}

			// Token: 0x06002C4B RID: 11339 RVA: 0x00107328 File Offset: 0x00105528
			internal void CheckParents(Stack<TableAdapterManagerHelper.HierarchicalObject> work, Stack<TableAdapterManagerHelper.HierarchicalObject> path)
			{
				if (!this.HasParent || (this != path.Peek() && path.Contains(this)))
				{
					TableAdapterManagerHelper.HierarchicalObject hierarchicalObject = path.Pop();
					TableAdapterManagerHelper.HierarchicalObject hierarchicalObject2 = work.Pop();
					while (work.Count > 0 && path.Count > 0 && hierarchicalObject == hierarchicalObject2)
					{
						hierarchicalObject = path.Pop();
						hierarchicalObject2 = work.Pop();
					}
					if (hierarchicalObject2 != hierarchicalObject)
					{
						path.Push(hierarchicalObject2);
						hierarchicalObject2.CheckParents(work, path);
					}
					return;
				}
				if (this.HasParent)
				{
					TableAdapterManagerHelper.HierarchicalObject hierarchicalObject3 = null;
					for (int i = this.Parents.Count - 1; i >= 0; i--)
					{
						TableAdapterManagerHelper.HierarchicalObject hierarchicalObject4 = this.Parents[i];
						if (!path.Contains(hierarchicalObject4) && hierarchicalObject4.Height <= this.Height)
						{
							hierarchicalObject4.Height = this.Height + 1;
							if (hierarchicalObject4.Height > 1000)
							{
								return;
							}
							work.Push(hierarchicalObject4);
							hierarchicalObject3 = hierarchicalObject4;
						}
					}
					if (hierarchicalObject3 != null)
					{
						path.Push(hierarchicalObject3);
						hierarchicalObject3.CheckParents(work, path);
					}
				}
			}

			// Token: 0x06002C4C RID: 11340 RVA: 0x0010741B File Offset: 0x0010561B
			int IComparable<TableAdapterManagerHelper.HierarchicalObject>.CompareTo(TableAdapterManagerHelper.HierarchicalObject other)
			{
				return other.Height - this.Height;
			}

			// Token: 0x04001EB5 RID: 7861
			internal int Height;

			// Token: 0x04001EB6 RID: 7862
			internal object TheObject;

			// Token: 0x04001EB7 RID: 7863
			private List<TableAdapterManagerHelper.HierarchicalObject> parents;
		}
	}
}
