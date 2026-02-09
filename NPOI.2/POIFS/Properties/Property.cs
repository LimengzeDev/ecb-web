using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.Dev;
using NPOI.Util;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000206 RID: 518
	public abstract class Property : Child, POIFSViewable, IDisposable
	{
		// Token: 0x0600128F RID: 4751
		public abstract void Dispose();

		// Token: 0x06001290 RID: 4752 RVA: 0x00030030 File Offset: 0x0002E230
		protected Property()
		{
			this._raw_data = new byte[128];
			for (int i = 0; i < this._raw_data.Length; i++)
			{
				this._raw_data[i] = 0;
			}
			this._name_size = new ShortField(64);
			this._property_type = new ByteField(66);
			this._node_color = new ByteField(67);
			this._previous_property = new IntegerField(68, -1, this._raw_data);
			this._next_property = new IntegerField(72, -1, this._raw_data);
			this._child_property = new IntegerField(76, -1, this._raw_data);
			this._storage_clsid = new ClassID(this._raw_data, 80);
			this._user_flags = new IntegerField(96, 0, this._raw_data);
			this._seconds_1 = new IntegerField(100, 0, this._raw_data);
			this._days_1 = new IntegerField(104, 0, this._raw_data);
			this._seconds_2 = new IntegerField(108, 0, this._raw_data);
			this._days_2 = new IntegerField(112, 0, this._raw_data);
			this._start_block = new IntegerField(116);
			this._size = new IntegerField(120, 0, this._raw_data);
			this._index = -1;
			this.Name = "";
			this.NextChild = null;
			this.PreviousChild = null;
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x0003018C File Offset: 0x0002E38C
		protected Property(int index, byte[] array, int offset)
		{
			this._raw_data = new byte[128];
			Array.Copy(array, offset, this._raw_data, 0, 128);
			this._name_size = new ShortField(64, this._raw_data);
			this._property_type = new ByteField(66, this._raw_data);
			this._node_color = new ByteField(67, this._raw_data);
			this._previous_property = new IntegerField(68, this._raw_data);
			this._next_property = new IntegerField(72, this._raw_data);
			this._child_property = new IntegerField(76, this._raw_data);
			this._storage_clsid = new ClassID(this._raw_data, 80);
			this._user_flags = new IntegerField(96, 0, this._raw_data);
			this._seconds_1 = new IntegerField(100, this._raw_data);
			this._days_1 = new IntegerField(104, this._raw_data);
			this._seconds_2 = new IntegerField(108, this._raw_data);
			this._days_2 = new IntegerField(112, this._raw_data);
			this._start_block = new IntegerField(116, this._raw_data);
			this._size = new IntegerField(120, this._raw_data);
			this._index = index;
			int num = (int)(this._name_size.Value / 2 - 1);
			if (num < 1)
			{
				this._name = "";
			}
			else
			{
				char[] array2 = new char[num];
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					array2[i] = (char)new ShortField(num2, this._raw_data).Value;
					num2 += 2;
				}
				this._name = new string(array2, 0, num);
			}
			this._next_child = null;
			this._previous_child = null;
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x0003033F File Offset: 0x0002E53F
		public void WriteData(Stream stream)
		{
			stream.Write(this._raw_data, 0, this._raw_data.Length);
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x0003036A File Offset: 0x0002E56A
		// (set) Token: 0x06001293 RID: 4755 RVA: 0x00030356 File Offset: 0x0002E556
		public int StartBlock
		{
			get
			{
				return this._start_block.Value;
			}
			set
			{
				this._start_block.Set(value, this._raw_data);
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x00030377 File Offset: 0x0002E577
		public bool ShouldUseSmallBlocks
		{
			get
			{
				return Property.IsSmall(this._size.Value);
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00030389 File Offset: 0x0002E589
		public static bool IsSmall(int length)
		{
			return length < 4096;
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x00030393 File Offset: 0x0002E593
		// (set) Token: 0x06001298 RID: 4760 RVA: 0x0003039C File Offset: 0x0002E59C
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				char[] array = value.ToCharArray();
				int num = Math.Min(array.Length, 31);
				this._name = new string(array, 0, num);
				short num2 = 0;
				int i;
				for (i = 0; i < num; i++)
				{
					new ShortField((int)num2, (short)array[i], ref this._raw_data);
					num2 += 2;
				}
				while (i < 32)
				{
					new ShortField((int)num2, 0, ref this._raw_data);
					num2 += 2;
					i++;
				}
				this._name_size.Set((short)((num + 1) * 2), ref this._raw_data);
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x00030422 File Offset: 0x0002E622
		public virtual bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00030425 File Offset: 0x0002E625
		// (set) Token: 0x0600129B RID: 4763 RVA: 0x00030430 File Offset: 0x0002E630
		public ClassID StorageClsid
		{
			get
			{
				return this._storage_clsid;
			}
			set
			{
				this._storage_clsid = value;
				if (value == null)
				{
					for (int i = 79; i < 96; i++)
					{
						this._raw_data[i] = 0;
					}
					return;
				}
				value.Write(this._raw_data, 80);
			}
		}

		// Token: 0x17000553 RID: 1363
		// (set) Token: 0x0600129C RID: 4764 RVA: 0x0003046D File Offset: 0x0002E66D
		public byte PropertyType
		{
			set
			{
				this._property_type.Set(value, this._raw_data);
			}
		}

		// Token: 0x17000554 RID: 1364
		// (set) Token: 0x0600129D RID: 4765 RVA: 0x00030481 File Offset: 0x0002E681
		public byte NodeColor
		{
			set
			{
				this._node_color.Set(value, this._raw_data);
			}
		}

		// Token: 0x17000555 RID: 1365
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x00030495 File Offset: 0x0002E695
		public int ChildProperty
		{
			set
			{
				this._child_property.Set(value, this._raw_data);
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x000304A9 File Offset: 0x0002E6A9
		public int ChildIndex
		{
			get
			{
				return this._child_property.Value;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x000304CA File Offset: 0x0002E6CA
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x000304B6 File Offset: 0x0002E6B6
		public virtual int Size
		{
			get
			{
				return this._size.Value;
			}
			set
			{
				this._size.Set(value, this._raw_data);
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x000304D7 File Offset: 0x0002E6D7
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x000304DF File Offset: 0x0002E6DF
		public int Index
		{
			get
			{
				return this._index;
			}
			set
			{
				this._index = value;
			}
		}

		// Token: 0x060012A4 RID: 4772
		public abstract void PreWrite();

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060012A5 RID: 4773 RVA: 0x000304E8 File Offset: 0x0002E6E8
		public int NextChildIndex
		{
			get
			{
				return this._next_property.Value;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x000304F5 File Offset: 0x0002E6F5
		public int PreviousChildIndex
		{
			get
			{
				return this._previous_property.Value;
			}
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00030502 File Offset: 0x0002E702
		public static bool IsValidIndex(int index)
		{
			return index != -1;
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060012A9 RID: 4777 RVA: 0x00030536 File Offset: 0x0002E736
		// (set) Token: 0x060012A8 RID: 4776 RVA: 0x0003050B File Offset: 0x0002E70B
		public Child PreviousChild
		{
			get
			{
				return this._previous_child;
			}
			set
			{
				this._previous_child = value;
				this._previous_property.Set((value == null) ? -1 : ((Property)value).Index, this._raw_data);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060012AB RID: 4779 RVA: 0x00030569 File Offset: 0x0002E769
		// (set) Token: 0x060012AA RID: 4778 RVA: 0x0003053E File Offset: 0x0002E73E
		public Child NextChild
		{
			get
			{
				return this._next_child;
			}
			set
			{
				this._next_child = value;
				this._next_property.Set((value == null) ? -1 : ((Property)value).Index, this._raw_data);
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x00030574 File Offset: 0x0002E774
		public Array ViewableArray
		{
			get
			{
				Array array = new string[5];
				array.SetValue("Name          = \"" + this.Name + "\"", 0);
				array.SetValue("Property Type = " + this._property_type.Value, 1);
				array.SetValue("Node Color    = " + this._node_color.Value, 2);
				long num = (long)this._days_1.Value;
				num <<= 32;
				num += ((long)this._seconds_1.Value & 65535L);
				array.SetValue("Time 1        = " + num, 3);
				num = (long)this._days_2.Value;
				num <<= 32;
				num += ((long)this._seconds_2.Value & 65535L);
				array.SetValue("Time 2        = " + num, 4);
				return array;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060012AD RID: 4781 RVA: 0x00030665 File Offset: 0x0002E865
		public IEnumerator ViewableIterator
		{
			get
			{
				return ArrayList.ReadOnly(new ArrayList()).GetEnumerator();
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00030676 File Offset: 0x0002E876
		public bool PreferArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060012AF RID: 4783 RVA: 0x0003067C File Offset: 0x0002E87C
		public string ShortDescription
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Property: \"").Append(this.Name).Append("\"");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x04000830 RID: 2096
		private const byte _default_fill = 0;

		// Token: 0x04000831 RID: 2097
		private const int _name_size_offset = 64;

		// Token: 0x04000832 RID: 2098
		private const int _max_name_length = 31;

		// Token: 0x04000833 RID: 2099
		protected const int _NO_INDEX = -1;

		// Token: 0x04000834 RID: 2100
		private const int _node_color_offset = 67;

		// Token: 0x04000835 RID: 2101
		private const int _previous_property_offset = 68;

		// Token: 0x04000836 RID: 2102
		private const int _next_property_offset = 72;

		// Token: 0x04000837 RID: 2103
		private const int _child_property_offset = 76;

		// Token: 0x04000838 RID: 2104
		private const int _storage_clsid_offset = 80;

		// Token: 0x04000839 RID: 2105
		private const int _user_flags_offset = 96;

		// Token: 0x0400083A RID: 2106
		private const int _seconds_1_offset = 100;

		// Token: 0x0400083B RID: 2107
		private const int _days_1_offset = 104;

		// Token: 0x0400083C RID: 2108
		private const int _seconds_2_offset = 108;

		// Token: 0x0400083D RID: 2109
		private const int _days_2_offset = 112;

		// Token: 0x0400083E RID: 2110
		private const int _start_block_offset = 116;

		// Token: 0x0400083F RID: 2111
		private const int _size_offset = 120;

		// Token: 0x04000840 RID: 2112
		protected const byte _NODE_BLACK = 1;

		// Token: 0x04000841 RID: 2113
		protected const byte _NODE_RED = 0;

		// Token: 0x04000842 RID: 2114
		private const int _big_block_minimum_bytes = 4096;

		// Token: 0x04000843 RID: 2115
		private string _name;

		// Token: 0x04000844 RID: 2116
		private ShortField _name_size;

		// Token: 0x04000845 RID: 2117
		private ByteField _property_type;

		// Token: 0x04000846 RID: 2118
		private ByteField _node_color;

		// Token: 0x04000847 RID: 2119
		private IntegerField _previous_property;

		// Token: 0x04000848 RID: 2120
		private IntegerField _next_property;

		// Token: 0x04000849 RID: 2121
		private IntegerField _child_property;

		// Token: 0x0400084A RID: 2122
		private ClassID _storage_clsid;

		// Token: 0x0400084B RID: 2123
		private IntegerField _user_flags;

		// Token: 0x0400084C RID: 2124
		private IntegerField _seconds_1;

		// Token: 0x0400084D RID: 2125
		private IntegerField _days_1;

		// Token: 0x0400084E RID: 2126
		private IntegerField _seconds_2;

		// Token: 0x0400084F RID: 2127
		private IntegerField _days_2;

		// Token: 0x04000850 RID: 2128
		private IntegerField _start_block;

		// Token: 0x04000851 RID: 2129
		private IntegerField _size;

		// Token: 0x04000852 RID: 2130
		private byte[] _raw_data;

		// Token: 0x04000853 RID: 2131
		private int _index;

		// Token: 0x04000854 RID: 2132
		private Child _next_child;

		// Token: 0x04000855 RID: 2133
		private Child _previous_child;
	}
}
