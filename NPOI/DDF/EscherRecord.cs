using System;
using System.Collections.Generic;
using System.Text;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000002 RID: 2
	public abstract class EscherRecord : ICloneable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public EscherRecord()
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		public int FillFields(byte[] data, IEscherRecordFactory f)
		{
			return this.FillFields(data, 0, f);
		}

		// Token: 0x06000003 RID: 3
		public abstract int FillFields(byte[] data, int offset, IEscherRecordFactory recordFactory);

		// Token: 0x06000004 RID: 4 RVA: 0x000020E4 File Offset: 0x000002E4
		protected int ReadHeader(byte[] data, int offset)
		{
			this._options = LittleEndian.GetShort(data, offset);
			this._recordId = LittleEndian.GetShort(data, offset + 2);
			return LittleEndian.GetInt(data, offset + 4);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002118 File Offset: 0x00000318
		protected static short ReadInstance(byte[] data, int offset)
		{
			short @short = LittleEndian.GetShort(data, offset);
			return EscherRecord.fInstance.GetShortValue(@short);
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002138 File Offset: 0x00000338
		public bool IsContainerRecord
		{
			get
			{
				return this.Version == 15;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002144 File Offset: 0x00000344
		// (set) Token: 0x06000008 RID: 8 RVA: 0x0000214C File Offset: 0x0000034C
		internal virtual short Options
		{
			get
			{
				return this._options;
			}
			set
			{
				this.Version = EscherRecord.fVersion.GetShortValue(value);
				this.Instance = EscherRecord.fInstance.GetShortValue(value);
				this._options = value;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002178 File Offset: 0x00000378
		public byte[] Serialize()
		{
			byte[] array = new byte[this.RecordSize];
			this.Serialize(0, array);
			return array;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000219B File Offset: 0x0000039B
		public int Serialize(int offset, byte[] data)
		{
			return this.Serialize(offset, data, new NullEscherSerializationListener());
		}

		// Token: 0x0600000B RID: 11
		public abstract int Serialize(int offset, byte[] data, EscherSerializationListener listener);

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12
		public abstract int RecordSize { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000021AA File Offset: 0x000003AA
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000021B2 File Offset: 0x000003B2
		public virtual short RecordId
		{
			get
			{
				return this._recordId;
			}
			set
			{
				this._recordId = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000021BB File Offset: 0x000003BB
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000021C2 File Offset: 0x000003C2
		public virtual List<EscherRecord> ChildRecords
		{
			get
			{
				return new List<EscherRecord>();
			}
			set
			{
				throw new ArgumentException("This record does not support child records.");
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000021CE File Offset: 0x000003CE
		public object Clone()
		{
			throw new Exception("The class " + base.GetType().Name + " needs to define a clone method");
		}

		// Token: 0x06000012 RID: 18 RVA: 0x000021EF File Offset: 0x000003EF
		public EscherRecord GetChild(int index)
		{
			return this.ChildRecords[index];
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002200 File Offset: 0x00000400
		public virtual void Display(int indent)
		{
			for (int i = 0; i < indent * 4; i++)
			{
				Console.Write(' ');
			}
			Console.WriteLine(this.RecordName);
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20
		public abstract string RecordName { get; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000222D File Offset: 0x0000042D
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000223F File Offset: 0x0000043F
		public virtual short Instance
		{
			get
			{
				return EscherRecord.fInstance.GetShortValue(this._options);
			}
			set
			{
				this._options = EscherRecord.fInstance.SetShortValue(this._options, value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002258 File Offset: 0x00000458
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000226A File Offset: 0x0000046A
		public virtual short Version
		{
			get
			{
				return EscherRecord.fVersion.GetShortValue(this._options);
			}
			set
			{
				this._options = EscherRecord.fVersion.SetShortValue(this._options, value);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002284 File Offset: 0x00000484
		public virtual string ToXml(string tab)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(tab).Append("<").Append(base.GetType().Name).Append(">\n").Append(tab).Append("\t").Append("<RecordId>0x").Append(HexDump.ToHex(this._recordId)).Append("</RecordId>\n").Append(tab).Append("\t").Append("<Options>").Append(this._options).Append("</Options>\n").Append(tab).Append("</").Append(base.GetType().Name).Append(">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002358 File Offset: 0x00000558
		protected string FormatXmlRecordHeader(string className, string recordId, string version, string instance)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<").Append(className).Append(" recordId=\"0x").Append(recordId).Append("\" version=\"0x").Append(version).Append("\" instance=\"0x").Append(instance).Append("\" size=\"").Append(this.RecordSize).Append("\">\n");
			return stringBuilder.ToString();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023D3 File Offset: 0x000005D3
		public string ToXml()
		{
			return this.ToXml("");
		}

		// Token: 0x04000001 RID: 1
		private static BitField fInstance = BitFieldFactory.GetInstance(65520);

		// Token: 0x04000002 RID: 2
		private static BitField fVersion = BitFieldFactory.GetInstance(15);

		// Token: 0x04000003 RID: 3
		private short _options;

		// Token: 0x04000004 RID: 4
		private short _recordId;

		// Token: 0x02000003 RID: 3
		internal class DeleteEscherRecordHeader
		{
			// Token: 0x0600001D RID: 29 RVA: 0x000023FD File Offset: 0x000005FD
			private DeleteEscherRecordHeader()
			{
			}

			// Token: 0x0600001E RID: 30 RVA: 0x00002408 File Offset: 0x00000608
			public static EscherRecord.DeleteEscherRecordHeader ReadHeader(byte[] data, int offset)
			{
				return new EscherRecord.DeleteEscherRecordHeader
				{
					options = LittleEndian.GetShort(data, offset),
					recordId = LittleEndian.GetShort(data, offset + 2),
					remainingBytes = LittleEndian.GetInt(data, offset + 4)
				};
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x0600001F RID: 31 RVA: 0x00002447 File Offset: 0x00000647
			public short Options
			{
				get
				{
					return this.options;
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000020 RID: 32 RVA: 0x0000244F File Offset: 0x0000064F
			public virtual short RecordId
			{
				get
				{
					return this.recordId;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000021 RID: 33 RVA: 0x00002457 File Offset: 0x00000657
			public int RemainingBytes
			{
				get
				{
					return this.remainingBytes;
				}
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002460 File Offset: 0x00000660
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"EscherRecordHeader{options=",
					this.options,
					", recordId=",
					this.recordId,
					", remainingBytes=",
					this.remainingBytes,
					"}"
				});
			}

			// Token: 0x04000005 RID: 5
			private short options;

			// Token: 0x04000006 RID: 6
			private short recordId;

			// Token: 0x04000007 RID: 7
			private int remainingBytes;
		}
	}
}
