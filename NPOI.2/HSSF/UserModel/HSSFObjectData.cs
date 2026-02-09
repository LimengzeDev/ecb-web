using System;
using System.IO;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003BC RID: 956
	public class HSSFObjectData
	{
		// Token: 0x060022C4 RID: 8900 RVA: 0x000662A2 File Offset: 0x000644A2
		public HSSFObjectData(ObjRecord record, POIFSFileSystem poifs)
		{
			this.record = record;
			this.poifs = poifs;
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x000662B8 File Offset: 0x000644B8
		public string OLE2ClassName
		{
			get
			{
				return this.FindObjectRecord().OLEClassName;
			}
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000662C8 File Offset: 0x000644C8
		public DirectoryEntry GetDirectory()
		{
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord = this.FindObjectRecord();
			int streamId = embeddedObjectRefSubRecord.StreamId;
			string text = "MBD" + HexDump.ToHex(streamId);
			Entry entry = this.poifs.Root.GetEntry(text);
			if (entry is DirectoryEntry)
			{
				return (DirectoryEntry)entry;
			}
			throw new IOException("Stream " + text + " was not an OLE2 directory");
		}

		// Token: 0x060022C7 RID: 8903 RVA: 0x0006632A File Offset: 0x0006452A
		public byte[] GetObjectData()
		{
			return this.FindObjectRecord().ObjectData;
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x00066338 File Offset: 0x00064538
		public bool HasDirectoryEntry()
		{
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord = this.FindObjectRecord();
			int streamId = embeddedObjectRefSubRecord.StreamId;
			return streamId != 0;
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x0006635C File Offset: 0x0006455C
		public EmbeddedObjectRefSubRecord FindObjectRecord()
		{
			foreach (object obj in this.record.GetSubRecords())
			{
				if (obj is EmbeddedObjectRefSubRecord)
				{
					return (EmbeddedObjectRefSubRecord)obj;
				}
			}
			throw new InvalidOperationException("Object data does not contain a reference to an embedded object OLE2 directory");
		}

		// Token: 0x04001068 RID: 4200
		private ObjRecord record;

		// Token: 0x04001069 RID: 4201
		private POIFSFileSystem poifs;
	}
}
