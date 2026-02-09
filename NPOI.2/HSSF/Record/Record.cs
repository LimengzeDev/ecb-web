using System;

namespace NPOI.HSSF.Record
{
	// Token: 0x0200001C RID: 28
	[Serializable]
	public abstract class Record : RecordBase
	{
		// Token: 0x060000EC RID: 236 RVA: 0x0000399A File Offset: 0x00001B9A
		public Record()
		{
		}

		// Token: 0x060000ED RID: 237
		public abstract int Serialize(int offset, byte[] data);

		// Token: 0x060000EE RID: 238 RVA: 0x000039A4 File Offset: 0x00001BA4
		public virtual byte[] Serialize()
		{
			byte[] array = new byte[this.RecordSize];
			this.Serialize(0, array);
			return array;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000039C7 File Offset: 0x00001BC7
		public virtual int RecordSize
		{
			get
			{
				return this.Serialize().Length;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000F0 RID: 240
		public abstract short Sid { get; }

		// Token: 0x060000F1 RID: 241 RVA: 0x000039D1 File Offset: 0x00001BD1
		public virtual object Clone()
		{
			throw new Exception("The class " + base.GetType().Name + " needs to define a Clone method");
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000039F2 File Offset: 0x00001BF2
		public virtual Record CloneViaReserialise()
		{
			throw new NotImplementedException("Please implement it in subclass");
		}
	}
}
