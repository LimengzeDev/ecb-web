using System;
using System.IO;
using NPOI.DDF;
using NPOI.HSSF.Record;
using NPOI.POIFS.FileSystem;
using NPOI.Util;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x02000371 RID: 881
	public class HSSFObjectData : HSSFPicture
	{
		// Token: 0x060022AD RID: 8877 RVA: 0x00072C33 File Offset: 0x00070E33
		public HSSFObjectData(EscherContainerRecord spContainer, ObjRecord objRecord, DirectoryEntry _root) : base(spContainer, objRecord)
		{
			this._root = _root;
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x00072C44 File Offset: 0x00070E44
		public string OLE2ClassName
		{
			get
			{
				return this.FindObjectRecord().OLEClassName;
			}
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00072C54 File Offset: 0x00070E54
		public DirectoryEntry GetDirectory()
		{
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord = this.FindObjectRecord();
			string text = "MBD" + HexDump.ToHex(embeddedObjectRefSubRecord.StreamId.Value);
			Entry entry = this._root.GetEntry(text);
			if (entry is DirectoryEntry)
			{
				return (DirectoryEntry)entry;
			}
			throw new IOException("Stream " + text + " was not an OLE2 directory");
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x00072CB7 File Offset: 0x00070EB7
		public byte[] GetObjectData()
		{
			return this.FindObjectRecord().ObjectData;
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x00072CC4 File Offset: 0x00070EC4
		public bool HasDirectoryEntry()
		{
			EmbeddedObjectRefSubRecord embeddedObjectRefSubRecord = this.FindObjectRecord();
			int? streamId = embeddedObjectRefSubRecord.StreamId;
			return streamId != null && streamId != 0;
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x00072D04 File Offset: 0x00070F04
		public EmbeddedObjectRefSubRecord FindObjectRecord()
		{
			foreach (object obj in base.GetObjRecord().SubRecords)
			{
				if (obj is EmbeddedObjectRefSubRecord)
				{
					return (EmbeddedObjectRefSubRecord)obj;
				}
			}
			throw new InvalidOperationException("Object data does not contain a reference to an embedded object OLE2 directory");
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x00072D51 File Offset: 0x00070F51
		protected override EscherContainerRecord CreateSpContainer()
		{
			throw new InvalidOperationException("HSSFObjectData cannot be created from scratch");
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x00072D5D File Offset: 0x00070F5D
		protected override ObjRecord CreateObjRecord()
		{
			throw new InvalidOperationException("HSSFObjectData cannot be created from scratch");
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00072D69 File Offset: 0x00070F69
		internal override void AfterRemove(HSSFPatriarch patriarch)
		{
			throw new InvalidOperationException("HSSFObjectData cannot be created from scratch");
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x00072D78 File Offset: 0x00070F78
		internal override void AfterInsert(HSSFPatriarch patriarch)
		{
			EscherAggregate boundAggregate = patriarch.GetBoundAggregate();
			boundAggregate.AssociateShapeToObjRecord(base.GetEscherContainer().GetChildById(-4079), base.GetObjRecord());
			EscherBSERecord bserecord = ((HSSFWorkbook)patriarch.Sheet.Workbook).Workbook.GetBSERecord(base.PictureIndex);
			bserecord.Ref++;
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x00072DD8 File Offset: 0x00070FD8
		internal override HSSFShape CloneShape()
		{
			EscherContainerRecord escherContainerRecord = new EscherContainerRecord();
			byte[] data = base.GetEscherContainer().Serialize();
			escherContainerRecord.FillFields(data, 0, new DefaultEscherRecordFactory());
			ObjRecord objRecord = (ObjRecord)base.GetObjRecord().CloneViaReserialise();
			return new HSSFObjectData(escherContainerRecord, objRecord, this._root);
		}

		// Token: 0x040011BB RID: 4539
		private DirectoryEntry _root;
	}
}
