using System;
using System.Collections;
using System.IO;
using System.Text;
using NPOI.POIFS.Dev;
using NPOI.Util;

namespace NPOI.POIFS.Properties
{
	// Token: 0x02000318 RID: 792
	public abstract class Property : Child, POIFSViewable
	{
		// Token: 0x06001E09 RID: 7689 RVA: 0x00068850 File Offset: 0x00066A50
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

		// Token: 0x06001E0A RID: 7690 RVA: 0x000689AC File Offset: 0x00066BAC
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

		// Token: 0x06001E0B RID: 7691 RVA: 0x00068B5F File Offset: 0x00066D5F
		public void WriteData(Stream stream)
		{
			stream.Write(this._raw_data, 0, this._raw_data.Length);
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001E0D RID: 7693 RVA: 0x00068B8A File Offset: 0x00066D8A
		// (set) Token: 0x06001E0C RID: 7692 RVA: 0x00068B76 File Offset: 0x00066D76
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

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001E0E RID: 7694 RVA: 0x00068B97 File Offset: 0x00066D97
		public bool ShouldUseSmallBlocks
		{
			get
			{
				return Property.IsSmall(this._size.Value);
			}
		}

		// Token: 0x06001E0F RID: 7695 RVA: 0x00068BA9 File Offset: 0x00066DA9
		public static bool IsSmall(int length)
		{
			return length < 4096;
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001E10 RID: 7696 RVA: 0x00068BB3 File Offset: 0x00066DB3
		// (set) Token: 0x06001E11 RID: 7697 RVA: 0x00068BBC File Offset: 0x00066DBC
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
					ShortField.Write((int)num2, (short)array[i], ref this._raw_data);
					num2 += 2;
				}
				while (i < 32)
				{
					ShortField.Write((int)num2, 0, ref this._raw_data);
					num2 += 2;
					i++;
				}
				this._name_size.Set((short)((num + 1) * 2), ref this._raw_data);
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001E12 RID: 7698 RVA: 0x00068C40 File Offset: 0x00066E40
		public virtual bool IsDirectory
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x00068C43 File Offset: 0x00066E43
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x00068C4C File Offset: 0x00066E4C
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
					for (int i = 80; i < 96; i++)
					{
						this._raw_data[i] = 0;
					}
					return;
				}
				value.Write(this._raw_data, 80);
			}
		}

		// Token: 0x170008CE RID: 2254
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x00068C89 File Offset: 0x00066E89
		public byte PropertyType
		{
			set
			{
				this._property_type.Set(value, this._raw_data);
			}
		}

		// Token: 0x170008CF RID: 2255
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x00068C9D File Offset: 0x00066E9D
		public byte NodeColor
		{
			set
			{
				this._node_color.Set(value, this._raw_data);
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x00068CB1 File Offset: 0x00066EB1
		public int ChildProperty
		{
			set
			{
				this._child_property.Set(value, this._raw_data);
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x00068CC5 File Offset: 0x00066EC5
		public int ChildIndex
		{
			get
			{
				return this._child_property.Value;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00068CE6 File Offset: 0x00066EE6
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x00068CD2 File Offset: 0x00066ED2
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

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00068CF3 File Offset: 0x00066EF3
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x00068CFB File Offset: 0x00066EFB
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

		// Token: 0x06001E1D RID: 7709
		public abstract void PreWrite();

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x00068D04 File Offset: 0x00066F04
		public int NextChildIndex
		{
			get
			{
				return this._next_property.Value;
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x00068D11 File Offset: 0x00066F11
		public int PreviousChildIndex
		{
			get
			{
				return this._previous_property.Value;
			}
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x00068D1E File Offset: 0x00066F1E
		public static bool IsValidIndex(int index)
		{
			return index != -1;
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x00068D52 File Offset: 0x00066F52
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x00068D27 File Offset: 0x00066F27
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

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x00068D85 File Offset: 0x00066F85
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x00068D5A File Offset: 0x00066F5A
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

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x00068D90 File Offset: 0x00066F90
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

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x00068E81 File Offset: 0x00067081
		public IEnumerator ViewableIterator
		{
			get
			{
				return ArrayList.ReadOnly(new ArrayList()).GetEnumerator();
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x00068E92 File Offset: 0x00067092
		public bool PreferArray
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001E28 RID: 7720 RVA: 0x00068E98 File Offset: 0x00067098
		public string ShortDescription
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Property: \"").Append(this.Name).Append("\"");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x040010C9 RID: 4297
		private const byte _default_fill = 0;

		// Token: 0x040010CA RID: 4298
		private const int _name_size_offset = 64;

		// Token: 0x040010CB RID: 4299
		private const int _max_name_length = 31;

		// Token: 0x040010CC RID: 4300
		protected const int _NO_INDEX = -1;

		// Token: 0x040010CD RID: 4301
		private const int _node_color_offset = 67;

		// Token: 0x040010CE RID: 4302
		private const int _previous_property_offset = 68;

		// Token: 0x040010CF RID: 4303
		private const int _next_property_offset = 72;

		// Token: 0x040010D0 RID: 4304
		private const int _child_property_offset = 76;

		// Token: 0x040010D1 RID: 4305
		private const int _storage_clsid_offset = 80;

		// Token: 0x040010D2 RID: 4306
		private const int _user_flags_offset = 96;

		// Token: 0x040010D3 RID: 4307
		private const int _seconds_1_offset = 100;

		// Token: 0x040010D4 RID: 4308
		private const int _days_1_offset = 104;

		// Token: 0x040010D5 RID: 4309
		private const int _seconds_2_offset = 108;

		// Token: 0x040010D6 RID: 4310
		private const int _days_2_offset = 112;

		// Token: 0x040010D7 RID: 4311
		private const int _start_block_offset = 116;

		// Token: 0x040010D8 RID: 4312
		private const int _size_offset = 120;

		// Token: 0x040010D9 RID: 4313
		protected const byte _NODE_BLACK = 1;

		// Token: 0x040010DA RID: 4314
		protected const byte _NODE_RED = 0;

		// Token: 0x040010DB RID: 4315
		private const int _big_block_minimum_bytes = 4096;

		// Token: 0x040010DC RID: 4316
		private string _name;

		// Token: 0x040010DD RID: 4317
		private ShortField _name_size;

		// Token: 0x040010DE RID: 4318
		private ByteField _property_type;

		// Token: 0x040010DF RID: 4319
		private ByteField _node_color;

		// Token: 0x040010E0 RID: 4320
		private IntegerField _previous_property;

		// Token: 0x040010E1 RID: 4321
		private IntegerField _next_property;

		// Token: 0x040010E2 RID: 4322
		private IntegerField _child_property;

		// Token: 0x040010E3 RID: 4323
		private ClassID _storage_clsid;

		// Token: 0x040010E4 RID: 4324
		private IntegerField _user_flags;

		// Token: 0x040010E5 RID: 4325
		private IntegerField _seconds_1;

		// Token: 0x040010E6 RID: 4326
		private IntegerField _days_1;

		// Token: 0x040010E7 RID: 4327
		private IntegerField _seconds_2;

		// Token: 0x040010E8 RID: 4328
		private IntegerField _days_2;

		// Token: 0x040010E9 RID: 4329
		private IntegerField _start_block;

		// Token: 0x040010EA RID: 4330
		private IntegerField _size;

		// Token: 0x040010EB RID: 4331
		private byte[] _raw_data;

		// Token: 0x040010EC RID: 4332
		private int _index;

		// Token: 0x040010ED RID: 4333
		private Child _next_child;

		// Token: 0x040010EE RID: 4334
		private Child _previous_child;
	}
}
