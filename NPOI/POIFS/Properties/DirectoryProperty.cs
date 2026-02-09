using System;
using System.Collections.Generic;
using System.IO;

namespace NPOI.POIFS.Properties
{
	// Token: 0x0200031A RID: 794
	public class DirectoryProperty : Property, Parent, Child
	{
		// Token: 0x06001E2F RID: 7727 RVA: 0x00068ED4 File Offset: 0x000670D4
		public DirectoryProperty(string name)
		{
			this._children = new List<Property>();
			this._children_names = new List<string>();
			base.Name = name;
			this.Size = 0;
			base.PropertyType = 1;
			base.StartBlock = 0;
			base.NodeColor = 1;
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x00068F20 File Offset: 0x00067120
		public DirectoryProperty(int index, byte[] array, int offset) : base(index, array, offset)
		{
			this._children = new List<Property>();
			this._children_names = new List<string>();
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x00068F44 File Offset: 0x00067144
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

		// Token: 0x06001E32 RID: 7730 RVA: 0x00068F9C File Offset: 0x0006719C
		public bool DeleteChild(Property property)
		{
			bool flag = this._children.Remove(property);
			if (flag)
			{
				this._children_names.Remove(property.Name);
			}
			return flag;
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x00068FCC File Offset: 0x000671CC
		public override bool IsDirectory
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00068FD0 File Offset: 0x000671D0
		public override void PreWrite()
		{
			if (this._children.Count > 0)
			{
				Property[] array = new Property[this._children.Count];
				this._children.CopyTo(array, 0);
				Array.Sort<Property>(array, new DirectoryProperty.PropertyComparator());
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

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x000690D0 File Offset: 0x000672D0
		public IEnumerator<Property> Children
		{
			get
			{
				return this._children.GetEnumerator();
			}
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x000690E4 File Offset: 0x000672E4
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

		// Token: 0x040010EF RID: 4335
		private List<Property> _children;

		// Token: 0x040010F0 RID: 4336
		private List<string> _children_names;

		// Token: 0x0200031B RID: 795
		public class PropertyComparator : IComparer<Property>
		{
			// Token: 0x06001E37 RID: 7735 RVA: 0x00069134 File Offset: 0x00067334
			public override bool Equals(object o)
			{
				return this == o;
			}

			// Token: 0x06001E38 RID: 7736 RVA: 0x0006913A File Offset: 0x0006733A
			public override int GetHashCode()
			{
				return base.GetHashCode();
			}

			// Token: 0x06001E39 RID: 7737 RVA: 0x00069144 File Offset: 0x00067344
			public int Compare(Property o1, Property o2)
			{
				string value = "_VBA_PROJECT";
				string name = o1.Name;
				string name2 = o2.Name;
				int num = name.Length - name2.Length;
				if (num == 0)
				{
					if (name.Equals(value, StringComparison.CurrentCulture))
					{
						num = 1;
					}
					else if (name2.Equals(value, StringComparison.CurrentCulture))
					{
						num = -1;
					}
					else if (name.StartsWith("__", StringComparison.Ordinal) && name2.StartsWith("__", StringComparison.Ordinal))
					{
						num = string.Compare(name, name2, StringComparison.OrdinalIgnoreCase);
					}
					else if (name.StartsWith("__", StringComparison.Ordinal))
					{
						num = 1;
					}
					else if (name2.StartsWith("__", StringComparison.Ordinal))
					{
						num = -1;
					}
					else
					{
						num = string.Compare(name, name2, StringComparison.OrdinalIgnoreCase);
					}
				}
				return num;
			}
		}
	}
}
