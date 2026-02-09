using System;
using System.Collections;
using NPOI.Util;

namespace NPOI.DDF
{
	// Token: 0x02000050 RID: 80
	public abstract class EscherRecord : ICloneable
	{
		// Token: 0x0600027A RID: 634 RVA: 0x00007385 File Offset: 0x00005585
		public EscherRecord()
		{
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000738D File Offset: 0x0000558D
		public int FillFields(byte[] data, EscherRecordFactory f)
		{
			return this.FillFields(data, 0, f);
		}

		// Token: 0x0600027C RID: 636
		public abstract int FillFields(byte[] data, int offset, EscherRecordFactory recordFactory);

		// Token: 0x0600027D RID: 637 RVA: 0x00007398 File Offset: 0x00005598
		protected int ReadHeader(byte[] data, int offset)
		{
			EscherRecord.EscherRecordHeader escherRecordHeader = EscherRecord.EscherRecordHeader.ReadHeader(data, offset);
			this.options = escherRecordHeader.Options;
			this.recordId = escherRecordHeader.RecordId;
			return escherRecordHeader.RemainingBytes;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600027E RID: 638 RVA: 0x000073CB File Offset: 0x000055CB
		public bool IsContainerRecord
		{
			get
			{
				return (this.options & 15) == 15;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600027F RID: 639 RVA: 0x000073DA File Offset: 0x000055DA
		// (set) Token: 0x06000280 RID: 640 RVA: 0x000073E2 File Offset: 0x000055E2
		public virtual short Options
		{
			get
			{
				return this.options;
			}
			set
			{
				this.options = value;
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000073EC File Offset: 0x000055EC
		public byte[] Serialize()
		{
			byte[] array = new byte[this.RecordSize];
			this.Serialize(0, array);
			return array;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000740F File Offset: 0x0000560F
		public int Serialize(int offset, byte[] data)
		{
			return this.Serialize(offset, data, new NullEscherSerializationListener());
		}

		// Token: 0x06000283 RID: 643
		public abstract int Serialize(int offset, byte[] data, EscherSerializationListener listener);

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000284 RID: 644
		public abstract int RecordSize { get; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000741E File Offset: 0x0000561E
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00007426 File Offset: 0x00005626
		public virtual short RecordId
		{
			get
			{
				return this.recordId;
			}
			set
			{
				this.recordId = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000742F File Offset: 0x0000562F
		// (set) Token: 0x06000288 RID: 648 RVA: 0x00007436 File Offset: 0x00005636
		public virtual IList ChildRecords
		{
			get
			{
				return new ArrayList();
			}
			set
			{
				throw new ArgumentException("This record does not support child records.");
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00007442 File Offset: 0x00005642
		public object Clone()
		{
			throw new Exception("The class " + base.GetType().Name + " needs to define a clone method");
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00007463 File Offset: 0x00005663
		public EscherRecord GetChild(int index)
		{
			return (EscherRecord)this.ChildRecords[index];
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00007478 File Offset: 0x00005678
		public virtual void Display(int indent)
		{
			for (int i = 0; i < indent * 4; i++)
			{
				Console.Write(' ');
			}
			Console.WriteLine(this.RecordName);
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600028C RID: 652
		public abstract string RecordName { get; }

		// Token: 0x0600028D RID: 653 RVA: 0x000074A5 File Offset: 0x000056A5
		public short GetInstance()
		{
			return (short)(this.options >> 4);
		}

		// Token: 0x0400012F RID: 303
		private short options;

		// Token: 0x04000130 RID: 304
		private short recordId;

		// Token: 0x02000051 RID: 81
		internal class EscherRecordHeader
		{
			// Token: 0x0600028E RID: 654 RVA: 0x000074B0 File Offset: 0x000056B0
			private EscherRecordHeader()
			{
			}

			// Token: 0x0600028F RID: 655 RVA: 0x000074B8 File Offset: 0x000056B8
			public static EscherRecord.EscherRecordHeader ReadHeader(byte[] data, int offset)
			{
				return new EscherRecord.EscherRecordHeader
				{
					options = LittleEndian.GetShort(data, offset),
					recordId = LittleEndian.GetShort(data, offset + 2),
					remainingBytes = LittleEndian.GetInt(data, offset + 4)
				};
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000290 RID: 656 RVA: 0x000074F7 File Offset: 0x000056F7
			public short Options
			{
				get
				{
					return this.options;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x06000291 RID: 657 RVA: 0x000074FF File Offset: 0x000056FF
			public virtual short RecordId
			{
				get
				{
					return this.recordId;
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x06000292 RID: 658 RVA: 0x00007507 File Offset: 0x00005707
			public int RemainingBytes
			{
				get
				{
					return this.remainingBytes;
				}
			}

			// Token: 0x06000293 RID: 659 RVA: 0x00007510 File Offset: 0x00005710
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

			// Token: 0x04000131 RID: 305
			private short options;

			// Token: 0x04000132 RID: 306
			private short recordId;

			// Token: 0x04000133 RID: 307
			private int remainingBytes;
		}
	}
}
