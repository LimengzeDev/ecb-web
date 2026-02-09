using System;
using System.Collections;
using System.IO;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000292 RID: 658
	public class DirectoryProperty : Property, Parent, Child
	{
		// Token: 0x060017C5 RID: 6085 RVA: 0x00042CC4 File Offset: 0x00040EC4
		public override void Dispose()
		{
			this._children = null;
			this._children_names = null;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x00042CD4 File Offset: 0x00040ED4
		public DirectoryProperty(string name)
		{
			this._children = new ArrayList();
			this._children_names = new ArrayList();
			base.Name = name;
			this.Size = 0;
			base.PropertyType = 1;
			base.StartBlock = 0;
			base.NodeColor = 1;
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x00042D20 File Offset: 0x00040F20
		public DirectoryProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
			this._children = new ArrayList();
			this._children_names = new ArrayList();
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x00042D44 File Offset: 0x00040F44
		public bool ChangeName(Property property, string newName)
		{
			string name = property.Name;
			property.Name = newName;
			string name2 = property.Name;
			bool result;
			if (this._children_names.Contains(name2))
			{
				property.Name = name;
				result = false;
			}
			else
			{
				this._children_names.Add(name2);
				this._children_names.Remove(name);
				result = true;
			}
			return result;
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x00042D9C File Offset: 0x00040F9C
		public bool DeleteChild(Property property)
		{
			bool flag = this._children.Contains(property);
			this._children.Remove(property);
			bool flag2 = flag;
			if (flag2)
			{
				this._children_names.Remove(property.Name);
			}
			return flag2;
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x00042DD9 File Offset: 0x00040FD9
		public override bool IsDirectory
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x00042DDC File Offset: 0x00040FDC
		public override void PreWrite()
		{
			if (this._children.Count > 0)
			{
				Property[] array = new Property[this._children.Count];
				this._children.CopyTo(array, 0);
				Array.Sort(array, new DirectoryProperty.PropertyComparator());
				int num = array.Length / 2;
				base.ChildProperty = array[num].Index;
				array[0].PreviousChild = null;
				array[0].NextChild = null;
				for (int i = 1; i < num; i++)
				{
					array[i].PreviousChild = array[i - 1];
					array[i].NextChild = null;
				}
				if (num != 0)
				{
					array[num].PreviousChild = array[num - 1];
				}
				if (num != array.Length - 1)
				{
					array[num].NextChild = array[num + 1];
					for (int j = num + 1; j < array.Length - 1; j++)
					{
						array[j].PreviousChild = null;
						array[j].NextChild = array[j + 1];
					}
					array[array.Length - 1].PreviousChild = null;
					array[array.Length - 1].NextChild = null;
					return;
				}
				array[num].NextChild = null;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060017CC RID: 6092 RVA: 0x00042EDC File Offset: 0x000410DC
		public IEnumerator Children
		{
			get
			{
				return this._children.GetEnumerator();
			}
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x00042EEC File Offset: 0x000410EC
		public void AddChild(Property property)
		{
			string name = property.Name;
			if (this._children_names.Contains(name))
			{
				throw new IOException("Duplicate name \"" + name + "\"");
			}
			this._children_names.Add(name);
			this._children.Add(property);
		}

		// Token: 0x04000B5C RID: 2908
		private IList _children;

		// Token: 0x04000B5D RID: 2909
		private IList _children_names;

		// Token: 0x02000293 RID: 659
		public class PropertyComparator : IComparer
		{
			// Token: 0x060017CE RID: 6094 RVA: 0x00042F3E File Offset: 0x0004113E
			public override bool Equals(object o)
			{
				return this == o;
			}

			// Token: 0x060017CF RID: 6095 RVA: 0x00042F44 File Offset: 0x00041144
			public int Compare(object o1, object o2)
			{
				string strB = "_VBA_PROJECT";
				string name = ((Property)o1).Name;
				string name2 = ((Property)o2).Name;
				int num = name.Length - name2.Length;
				if (num == 0)
				{
					if (name.CompareTo(strB) == 0)
					{
						num = 1;
					}
					else if (name2.CompareTo(strB) == 0)
					{
						num = -1;
					}
					else
					{
						num = string.Compare(name, name2, true);
					}
				}
				return num;
			}
		}
	}
}
