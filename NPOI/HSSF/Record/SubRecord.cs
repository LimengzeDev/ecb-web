using System;
using System.IO;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000071 RID: 113
	public abstract class SubRecord : ICloneable
	{
		// Token: 0x06000286 RID: 646 RVA: 0x0000AB28 File Offset: 0x00008D28
		public static SubRecord CreateSubRecord(ILittleEndianInput in1, CommonObjectType cmoOt)
		{
			int num = in1.ReadUShort();
			int num2 = in1.ReadUShort();
			int num3 = num;
			if (num3 != 0)
			{
				switch (num3)
				{
				case 6:
					return new GroupMarkerSubRecord(in1, num2);
				case 7:
					return new FtCfSubRecord(in1, num2);
				case 8:
					return new FtPioGrbitSubRecord(in1, num2);
				case 9:
					return new EmbeddedObjectRefSubRecord(in1, num2);
				case 10:
				case 11:
					break;
				case 12:
					return new FtCblsSubRecord(in1, num2);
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
				return new UnknownSubRecord(in1, num, num2);
			}
			return new EndSubRecord(in1, num2);
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000287 RID: 647
		public abstract short Sid { get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000288 RID: 648
		public abstract int DataSize { get; }

		// Token: 0x06000289 RID: 649
		public abstract void Serialize(ILittleEndianOutput out1);

		// Token: 0x0600028A RID: 650 RVA: 0x0000ABDC File Offset: 0x00008DDC
		public byte[] Serialize()
		{
			int num = this.DataSize + 4;
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(num))
			{
				this.Serialize(new LittleEndianOutputStream(memoryStream));
				if (memoryStream.Length != (long)num)
				{
					throw new Exception("write size mismatch");
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000AC40 File Offset: 0x00008E40
		public virtual bool IsTerminating
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600028C RID: 652
		public abstract object Clone();
	}
}
