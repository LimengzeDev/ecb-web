using System;
using System.IO;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020000FF RID: 255
	public abstract class SubRecord : ICloneable
	{
		// Token: 0x06000920 RID: 2336 RVA: 0x00015C88 File Offset: 0x00013E88
		public static SubRecord CreateSubRecord(LittleEndianInput in1, CommonObjectType cmoOt)
		{
			int num = in1.ReadUShort();
			int num2 = in1.ReadUShort();
			int num3 = num;
			if (num3 <= 6)
			{
				if (num3 == 0)
				{
					return new EndSubRecord(in1, num2);
				}
				if (num3 == 6)
				{
					return new GroupMarkerSubRecord(in1, num2);
				}
			}
			else
			{
				switch (num3)
				{
				case 9:
					return new EmbeddedObjectRefSubRecord(in1, num2);
				case 10:
				case 11:
					break;
				case 12:
					return new ScrollableObjectSubRecord(in1, num2);
				case 13:
					return new NoteStructureSubRecord(in1, num2);
				default:
					switch (num3)
					{
					case 19:
						return new LbsDataSubRecord(in1, num2, (int)cmoOt);
					case 21:
						return new CommonObjectDataSubRecord(in1, num2);
					}
					break;
				}
			}
			return new UnknownSubRecord(in1, num, num2);
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000921 RID: 2337
		public abstract short Sid { get; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000922 RID: 2338
		public abstract int DataSize { get; }

		// Token: 0x06000923 RID: 2339
		public abstract void Serialize(LittleEndianOutput out1);

		// Token: 0x06000924 RID: 2340 RVA: 0x00015D28 File Offset: 0x00013F28
		public byte[] Serialize()
		{
			int num = this.DataSize + 4;
			MemoryStream memoryStream = new MemoryStream(num);
			this.Serialize(new LittleEndianOutputStream(memoryStream));
			if (memoryStream.Length != (long)num)
			{
				throw new Exception("write size mismatch");
			}
			return memoryStream.ToArray();
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x00015D6C File Offset: 0x00013F6C
		public virtual bool IsTerminating
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000926 RID: 2342
		public abstract object Clone();
	}
}
