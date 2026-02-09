using System;
using System.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public abstract class Record : RecordBase
	{
		// Token: 0x0600010C RID: 268 RVA: 0x000079AC File Offset: 0x00005BAC
		public Record()
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000079B4 File Offset: 0x00005BB4
		public byte[] Serialize()
		{
			byte[] array = new byte[this.RecordSize];
			this.Serialize(0, array);
			return array;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600010E RID: 270
		public abstract short Sid { get; }

		// Token: 0x0600010F RID: 271 RVA: 0x000079D7 File Offset: 0x00005BD7
		public virtual object Clone()
		{
			throw new Exception("The class " + base.GetType().Name + " needs to define a Clone method");
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000079F8 File Offset: 0x00005BF8
		public Record CloneViaReserialise()
		{
			byte[] buffer = this.Serialize();
			Record result;
			using (MemoryStream memoryStream = new MemoryStream(buffer))
			{
				RecordInputStream recordInputStream = new RecordInputStream(memoryStream);
				recordInputStream.NextRecord();
				Record[] array = RecordFactory.CreateRecord(recordInputStream);
				if (array.Length != 1)
				{
					throw new InvalidOperationException("Re-serialised a record to clone it, but got " + array.Length + " records back!");
				}
				result = array[0];
			}
			return result;
		}
	}
}
